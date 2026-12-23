--!strict
-- Power bomb: a power bomb's blast drawn anew as a bleach of the whole room, after the later games, as benwolfram's pull
-- request #5267 draws it with EXPLOSIONS set to ENHANCED (its PowerBombBleachBlast), in place of the cartridge's oval
-- (draw_power_bomb_blast), the game's power bomb drawn in depth not made (load_power_bomb_in_depth). Until it goes off the bomb
-- sits pending, its glow pulsing quicker as the fuse runs down; over the fuse's last 20 updates the room is pinched in toward
-- it (in_depth.luau). Then, for the cartridge's 94 updates: the room's palette is swapped, each pixel's brightness picking one
-- of four tones of the room's own hue, so its tiles keep their shading and outlines; as it goes off the room is lit in its
-- hue, a white-hot heart flickering at the bomb, while the picture about the bomb swells, as a lens; the white-out grows from
-- the bomb as the cartridge's oval, the open air a near-white faintly of the hue, the solid ground a ramp of the hue that
-- darkens a step every eight updates to its near-black; the room's own colours come back in five steps, motes of light in the
-- hue rising as the white-out lifts. The picture bends on the game's pixels: pinched in over the fuse, swelling through a round
-- lens, rippling out like a pond once the white-out lets it go. Each block the blast breaks flies apart in four pieces of its
-- own picture, recoloured in the ground's ramp. With SOFT FLASHES the white is a pale grey and there is no flash. A crystal
-- flash's blast shows the cartridge's oval, lit. Its shaders do the work of each pixel; this code works out the blast's
-- numbers each frame, as the pull request's does.
local in_depth = require("looks/power_bomb/in_depth.luau")
local hue = require("looks/power_bomb/hue.luau")
local numbers = require("looks/blasts/numbers.luau")

local Bleach = {}

type Colour = hue.Colour

-- The updates of its steps: the bubble swelling, the white-out, colour back, gone; 94 in all, as long as the cartridge's blast.
local BURSTS, BACK, LASTS = 32, 74, 94

-- How many updates the ripple takes to die away once the white-out lets the pinch go.
local WAVE_UPDATES = 40

-- Over how many of the fuse's last updates the room is pinched in toward the bomb.
local PINCH_UPDATES = 20

-- How many updates before the room's colours start coming back the motes begin to show.
local MOTES_BEFORE = 10

-- How many of the game's pixels a tile of the room is across, and a cell of the ground's map: this game's blocks are 16.
local TILE, CELL = 16, 2

-- How far at most the picture is read from where it is drawn, in pixels, with its lens, its pinch and its ripple together:
-- what a tile mapped cell by cell is drawn out past its own square by.
local MOST_BENT = 18

-- A piece of a broken block: a quarter of one of its tiles' pictures, where it is and how it moves.
type Shard = { x: number, y: number, vx: number, vy: number, picture: string, from_x: number, from_y: number, age: number, lasts: number }

-- A tile of the ground about the bomb mapped cell by cell, a slope's or a part block's: its corner, and which of its 64 cells are
-- solid, a bit each, two rows of cells a number.
type Partial = { x: number, y: number, rows: { number } }

-- A bleach begun: the update of the look clock it began on, where its bomb lies, how far it reaches each way, the room's hue in
-- eight tones, the tiles of the ground mapped cell by cell, its pieces flying, whether its motes are thrown, and the frame it was
-- last drawn in.
type Blast = {
	began: number,
	x: number,
	y: number,
	half_x: number,
	half_y: number,
	tones: { Colour },
	partial: { [string]: Partial },
	shards: { Shard },
	motes_thrown: boolean,
	drawn: number,
}

local between, whole = numbers.between, numbers.whole

-- The look's own state, made the first time it is asked for: what it keeps of each bomb, the bleach now playing, and how many
-- frames it has drawn.
local function begin(look)
	in_depth.begin(look)
	if look.frames == nil then
		look.frames = 0
		look.bleach = nil
	end
end

-- Two whole numbers multiplied, and the low 32 bits of what they make, as the pull request's scatter of points takes them.
local times32 = numbers.times32

-- Up to <most> of the colours the room's tiles are drawn in over a rectangle, read from the pictures at points spread over it
-- in a fixed scatter, their clear pixels passed over, as the pull request's terrain gives them (Terrain.ColoursIn).
local function colours_in(look, left: number, top: number, width: number, height: number, most: number): { Colour }
	local colours: { Colour } = {}
	local room = look:room()
	for i = 0, most * 3 - 1 do
		if #colours >= most then
			break
		end
		local x = left + times32(i, 2654435761) % math.max(1, width)
		local y = top + (i * 40503 + 7) % 4294967296 % math.max(1, height)
		if x >= 0 and y >= 0 then
			local colour = room:colour_at(x, y)
			if colour ~= nil then
				table.insert(colours, colour)
			end
		end
	end
	return colours
end

-- The room's hue, from the most colourful of the tiles drawn about the bomb (blue in Brinstar's caves, red in Norfair), in
-- eight tones of it, palest first: the hue most of its colourful tiles share, found in twelve steps about the wheel and taken
-- as the mean of the colours in that step and those beside it; only colours drawn brightly count, and where too few are (the
-- Wrecked Ship's dim olive, Tourian's grey), the cartridge's blast's warm gold.
local function tones_about(look, x: number, y: number): { Colour }
	local colours = colours_in(look, math.floor(x) - 160, math.floor(y) - 128, 320, 256, 64)
	local bright: { Colour } = {}
	for _, colour in colours do
		if hue.value(colour) > 0.25 and hue.saturation(colour) > 0.3 then
			table.insert(bright, colour)
		end
	end
	local counts = table.create(12, 0)
	for _, colour in bright do
		local step = math.floor(hue.of(colour) * 12) % 12
		counts[step + 1] += 1
	end
	local near = table.create(12, 0)
	local most = 1
	for step = 0, 11 do
		near[step + 1] = counts[(step + 11) % 12 + 1] + counts[step + 1] + counts[(step + 1) % 12 + 1]
		if near[step + 1] > near[most] then
			most = step + 1
		end
	end
	local drawn = 0
	for _, colour in colours do
		if hue.value(colour) > 0.15 then
			drawn += 1
		end
	end
	local h = 0.1
	if near[most] > 0 and near[most] >= math.floor(drawn / 4) then
		local sum_x, sum_y = 0, 0
		for _, colour in bright do
			local step = math.floor(hue.of(colour) * 12) % 12
			if math.min((step - (most - 1) + 12) % 12, ((most - 1) - step + 12) % 12) <= 1 then
				local angle = hue.of(colour) * 2 * math.pi
				sum_x += math.cos(angle)
				sum_y += math.sin(angle)
			end
		end
		h = (math.atan2(sum_y, sum_x) / (2 * math.pi) + 1) % 1
	end
	return {
		hue.colour(h, 0.25, 0.98), hue.colour(h, 0.35, 0.9), hue.colour(h, 0.45, 0.78), hue.colour(h, 0.55, 0.64),
		hue.colour(h, 0.6, 0.5), hue.colour(h, 0.65, 0.36), hue.colour(h, 0.7, 0.24), hue.colour(h, 0.75, 0.12),
	}
end

-- Whether a cell of the ground's map is solid: any of its pixels is.
local function cell_solid(room, x: number, y: number): boolean
	return room:solid_at(x, y) or room:solid_at(x + 1, y) or room:solid_at(x, y + 1) or room:solid_at(x + 1, y + 1)
end

-- The tiles of the ground about the bomb that are mapped cell by cell, as the pull request maps the ground a tile at a time: a
-- tile solid at its four corners is solid through, and its shader is told so by where the room is solid, a tile at a time; a
-- tile with something solid in it but not at all four corners (a slope, a part block) is looked at cell by cell. A tile solid
-- at none of its corners is open: every slope and part block of this game's lies along an edge of its tile.
local function map_ground(look, x: number, y: number, half_x: number, half_y: number): { [string]: Partial }
	local room = look:room()
	local width, height = room:width(), room:height()
	local per = TILE / CELL
	local from_x = math.floor((math.floor(x) - half_x) / TILE) * TILE
	local from_y = math.floor((math.floor(y) - half_y) / TILE) * TILE
	local partial: { [string]: Partial } = {}
	local tile_y = from_y
	while tile_y < math.floor(y) + half_y do
		local tile_x = from_x
		while tile_x < math.floor(x) + half_x do
			if tile_x >= 0 and tile_y >= 0 and tile_x + TILE <= width and tile_y + TILE <= height then
				local last = TILE - CELL
				local corners = (if cell_solid(room, tile_x, tile_y) then 1 else 0) + (if cell_solid(room, tile_x + last, tile_y) then 1 else 0)
					+ (if cell_solid(room, tile_x, tile_y + last) then 1 else 0) + (if cell_solid(room, tile_x + last, tile_y + last) then 1 else 0)
				if corners > 0 and corners < 4 then
					local rows = { 0, 0, 0, 0 }
					for cy = 0, per - 1 do
						for cx = 0, per - 1 do
							if cell_solid(room, tile_x + cx * CELL, tile_y + cy * CELL) then
								local at = math.floor(cy / 2) + 1
								rows[at] += 2 ^ ((cy % 2) * per + cx)
							end
						end
					end
					partial[tile_x .. "," .. tile_y] = { x = tile_x, y = tile_y, rows = rows }
				end
			end
			tile_x += TILE
		end
		tile_y += TILE
	end
	return partial
end

-- A bleach begun as its bomb's blast shows its first step, <step> of them shown already: how far about the bomb it reaches
-- each way, as far as the screen is wide and tall past the bomb wherever on the screen it lies; the room's hue; the ground's
-- map.
local function bleach_of(look, bomb, step: number): Blast
	local x, y = bomb:position()
	local view = look:room():view()
	local half_x, half_y = math.floor(view.width) + 32, math.floor(view.height) + 32
	return {
		began = look:updates() - step,
		x = x,
		y = y,
		half_x = half_x,
		half_y = half_y,
		tones = tones_about(look, x, y),
		partial = map_ground(look, x, y, half_x, half_y),
		shards = {},
		motes_thrown = false,
		drawn = -1,
	}
end

-- Gives a pen's shader a ramp of four tones, as <name>0 to <name>3.
local function set_ramp(pen, name: string, tones: { Colour })
	for at, tone in tones do
		pen:set(name .. (at - 1), tone.red, tone.green, tone.blue)
	end
end

-- The blast's afterglow: motes of light in the room's hue scattered over the screen as the white-out lifts, each showing a
-- moment apart, rising slowly and swaying, fading down the hue's tones from palest to dark.
local function throw_motes(look, blast: Blast)
	local colours = { table.unpack(blast.tones, 1, 6) }
	for _ = 1, 35 do
		local x, y = blast.x + between(look, -150, 150), blast.y + between(look, -110, 90)
		local rising = between(look, 0.1, 0.35)
		look:throw("mote", x, y, 0, -rising, { colours = colours, life = whole(look, 60, 96), sway = 3, wait = whole(look, 0, 30) })
	end
end

-- Draws the bleach as it is now, once a frame; answers whether it plays on.
local function show(look, blast: Blast): boolean
	local u = look:updates() - blast.began
	if u > LASTS then
		return false
	end
	if blast.drawn == look.frames then
		return true
	end
	blast.drawn = look.frames
	if not blast.motes_thrown and u >= BACK - MOTES_BEFORE then
		blast.motes_thrown = true
		throw_motes(look, blast)
	end

	local tones = blast.tones
	local calm = look:shows("soft_flashes")
	-- A near-white faintly of the room's hue, so the white-out belongs to the room; with SOFT FLASHES a pale grey of it.
	local white = hue.colour(hue.of(tones[1]), if calm then 0.05 else 0.06, if calm then 0.8 else 0.97)
	local lit = { tones[6], tones[4], tones[2], tones[1] }
	local ground, air
	local bubble = 0
	if u < BURSTS then
		-- Lit in the hue, ground and air alike, the darkest a mid tone so the room is lit up, not dimmed.
		ground, air = lit, lit
		bubble = 6 + 74 * (1 - math.exp(-u / 16))
	else
		-- The ground a ramp of the hue a step darker every eight updates; the air white, what is drawn brightly in it darkening
		-- with the ground, so it stays seen; over the white-out's last updates the white dims a tone of the hue at a time.
		local k = math.clamp(numbers.toward_nought((u - BURSTS - 2) / 8), 0, 4)
		ground = { tones[math.min(7, k + 3) + 1], tones[k + 3], tones[k + 2], tones[k + 1] }
		local dim = math.clamp(numbers.toward_nought((u - BACK + 24) / 6), 0, 4)
		local open = if dim == 0 then white else tones[dim]
		air = { open, open, ground[2], ground[3] }
	end
	local flash = if calm then 0 elseif u < 2 then 1 elseif u == BURSTS then 0.4 else 0
	local back = math.clamp((u - BACK) / (LASTS - BACK), 0, 1)
	local waved = (u - BURSTS) / WAVE_UPDATES

	local pen = look:pen("blast")
	pen:set("middle", blast.x, blast.y)
	set_ramp(pen, "ground", ground)
	set_ramp(pen, "air", air)
	set_ramp(pen, "lit", lit)
	pen:set("white_reach", if u < BURSTS then 0 else 420 * math.min(1, (u - BURSTS + 1) / 6))
	pen:set("core", if u < BURSTS then 3 + 3 * math.min(1, u / 6) + (if not calm and u % 3 == 0 then 1.5 else 0) else 0)
	pen:set("white", white.red, white.green, white.blue)
	pen:set("bubble", bubble)
	pen:set("back", back)
	pen:set("flash", flash)
	pen:set("held", if u < BURSTS then 1 else 0)
	pen:set("wave_at", if waved >= 0 and waved < 1 then 80 + (u - BURSTS) * 9 else -1)
	pen:set("wave_push", 6 * (1 - waved))
	pen:rect(blast.x - blast.half_x, blast.y - blast.half_y, blast.half_x * 2, blast.half_y * 2)
	-- Each tile mapped cell by cell, drawn again where the picture is read from it.
	for _, tile in blast.partial do
		pen:carry("partial", 1)
		pen:carry("cells", tile.rows[1], tile.rows[2], tile.rows[3], tile.rows[4])
		pen:carry("cells_at", tile.x, tile.y)
		pen:rect(tile.x - MOST_BENT, tile.y - MOST_BENT, TILE + MOST_BENT * 2, TILE + MOST_BENT * 2)
	end

	-- The pieces of the broken blocks, on whole pixels, gone as the room's colours come back.
	local shards = look:pen("shards")
	set_ramp(shards, "ground", ground)
	if u < BACK then
		local half = TILE / 2
		for _, shard in blast.shards do
			shards:picture_part(shard.picture, math.round(shard.x), math.round(shard.y), shard.from_x, shard.from_y, half, half)
		end
	end
	return true
end

-- The game's own power bomb drawn in depth is not made: this look draws in its place.
function Bleach.load_power_bomb_in_depth(self, bomb) end

-- A power bomb, each frame while it is in the room: pending, pinching the room in, and from its blast's first step bleaching
-- the room; a crystal flash's blast, the cartridge's oval, lit.
function Bleach.draw_power_bomb_blast(self, bomb)
	begin(self)
	local kept = in_depth.kept(self, bomb)
	if bomb:crystal_flash() then
		in_depth.burn(self, bomb)
		return
	end
	in_depth.pend(self, bomb, kept, 0)
	local fuse_left = bomb:fuse_left()
	local step = bomb:step()
	if step == nil and (fuse_left > 0 or bomb:exploding()) and fuse_left <= PINCH_UPDATES then
		local pulled = 1 - math.clamp(fuse_left, 0, PINCH_UPDATES) / PINCH_UPDATES
		local x, y = bomb:position()
		in_depth.pinch(self, x, y, 130, 110, pulled * pulled, 120, 2, 0, 1)
	end
	if step ~= nil and kept.blast == nil then
		kept.blast = bleach_of(self, bomb, step)
		self.bleach = kept.blast
	end
	if self.bleach ~= nil and not show(self, self.bleach) then
		self.bleach = nil
	end
end

-- A frame begins: the bleach playing is drawn, as it plays on after its bomb has gone.
function Bleach.draw(self)
	begin(self)
	self.frames += 1
	if self.bleach ~= nil and not show(self, self.bleach) then
		self.bleach = nil
	end
end

-- An update of play: the pieces of the broken blocks move, falling, and each is gone at the end of its life.
function Bleach.step(self)
	begin(self)
	local blast: Blast? = self.bleach
	if blast == nil then
		return
	end
	local flying = {}
	for _, shard in blast.shards do
		shard.age += 1
		shard.vy += 0.12
		shard.x += shard.vx
		shard.y += shard.vy
		if shard.age < shard.lasts then
			table.insert(flying, shard)
		end
	end
	blast.shards = flying
end

-- A tile of a block broke while the room is bleached: its cells are open from now, and, broken by a power bomb's blast, it flies
-- apart in four pieces of its picture as it stood; broken by anything else it breaks as it would.
function Bleach.on_block_broke(self, x, y, breaking)
	begin(self)
	local blast: Blast? = self.bleach
	if blast == nil or self:updates() - blast.began > LASTS then
		return
	end
	local half = TILE / 2
	local left, top = x - half, y - half
	blast.partial[left .. "," .. top] = nil
	if breaking.picture == "" or not table.find(breaking.kinds, "power_bomb") then
		return
	end
	for part = 0, 3 do
		local from_x, from_y = part % 2 * half, math.floor(part / 2) * half
		local at_x, at_y = left + from_x - blast.x, top + from_y - blast.y
		local middle_x, middle_y = at_x + half / 2, at_y + half / 2
		local away_x, away_y = 0, -1
		local length = math.sqrt(middle_x * middle_x + middle_y * middle_y)
		if middle_x * middle_x + middle_y * middle_y > 1 then
			away_x, away_y = middle_x / length, middle_y / length
		end
		local speed = between(self, 1.5, 3.5)
		table.insert(blast.shards, {
			x = blast.x + at_x,
			y = blast.y + at_y,
			vx = away_x * speed + between(self, -0.8, 0.8),
			vy = away_y * speed + between(self, -2.5, -0.5),
			picture = breaking.picture,
			from_x = from_x,
			from_y = from_y,
			age = 0,
			lasts = whole(self, 50, 80),
		})
	end
end

return Bleach
