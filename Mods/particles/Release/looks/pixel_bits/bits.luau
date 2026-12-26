--!strict
-- Pixel bits: what is thrown about a room as play goes, as benwolfram's pull request #5303 throws it. Off Samus: dust where
-- she lands from a fall, behind her feet as she runs or rolls and off the wall she jumps from; sparks off her Speed Booster,
-- embers off her Shinespark and where it crashes, sparks off her Screw Attack and motes drawn in to her Crystal Flash; sand
-- churned about her feet in quicksand; blobs of lava where she goes in or out of it; smoke and embers while the room burns
-- her; and bubbles where she steps under water. Off the room: chips where a block breaks; grit from the ceiling while it
-- shakes; sparks, shell and embers where an enemy dies; glints on an enemy as it freezes and shards as it thaws; glints on
-- items lying in the open and sparkles off what she takes; dust falling from an enemy a power bomb kills as it crumbles; and
-- each big dust cloud drawn as one plume of smoke in the dust's colours, as #5304 draws it.
-- Off the bosses: Crocomire's bridge breaking, its flesh melting and its bones flying; Mother Brain's tank and its shards
-- bursting into slivers of glass, its shards drawn as glass as they fly and their sparkles as glints; Zebetites chipping and
-- falling; Kraid's rocks bursting up through the floor, shedding flecks and shattering. What it answers is told by the game after
-- the update it happened in, or seen then. This code only throws the bits, in the colours of what they came from where the
-- game gives them: the engine moves them, and they cool through the colours of their kind, bits/<kind>.json, or of their
-- throw. The plumes it draws with its pen, from the frames of smoke the mod carries.
local Bits = {}

type Colour = { red: number, green: number, blue: number }

-- White, what shows no colour of its own.
local WHITE: Colour = { red = 1, green = 1, blue = 1 }

-- The colours of fire an enemy's pieces are thrown in where it showed no colours of its own as it died.
local FIRE: { Colour } = {
	{ red = 0.973, green = 0.533, blue = 0.0 },
	{ red = 0.816, green = 0.251, blue = 0.0 },
	{ red = 0.565, green = 0.094, blue = 0.031 },
}

-- A number from low to just under high, by the look's own chance.
local function between(look, low: number, high: number): number
	return low + look:random() * (high - low)
end

-- A whole number from low to high, both included, by the look's own chance.
local function whole(look, low: number, high: number): number
	return low + look:random_below(high - low + 1)
end

-- A colour made lighter by a share of the way to white.
local function lightened(colour: Colour, share: number): Colour
	return {
		red = colour.red + (1 - colour.red) * share,
		green = colour.green + (1 - colour.green) * share,
		blue = colour.blue + (1 - colour.blue) * share,
	}
end

-- A colour made darker by a share of the way to black.
local function darkened(colour: Colour, share: number): Colour
	return { red = colour.red * (1 - share), green = colour.green * (1 - share), blue = colour.blue * (1 - share) }
end

-- How light a colour looks.
local function luminance(colour: Colour): number
	return 0.2126 * colour.red + 0.7152 * colour.green + 0.0722 * colour.blue
end

-- How many of a picture's colours, the most used, stand for what it is drawn in: the rest are a few pixels each.
local MOST_USED = 6

-- The first few of a list of colours given the most used first: those a picture is mostly drawn in.
local function most_used(colours: { Colour }, few: number): { Colour }
	local kept = {}
	for i = 1, math.min(few, #colours) do
		kept[i] = colours[i]
	end
	return kept
end

-- The colours of the given list, the lightest first.
local function lightest_first(colours: { Colour }): { Colour }
	local sorted = table.clone(colours)
	table.sort(sorted, function(a, b)
		return luminance(a) > luminance(b)
	end)
	return sorted
end

-- The lightest few of the colours of the tiles drawn over a rectangle of the room, at most the number given: what the ground
-- there shows of its top, worn fine.
local function lightest(look, x: number, y: number, width: number, height: number, most: number): { Colour }
	local seen, colours = {}, {}
	local room = look:room()
	for across = x, x + width - 1, 8 do
		for down = y, y + height - 1, 8 do
			for _, colour in most_used(room:colours_at(across, down), MOST_USED) do
				local key = string.format("%.4f %.4f %.4f", colour.red, colour.green, colour.blue)
				if not seen[key] then
					seen[key] = true
					table.insert(colours, colour)
				end
			end
		end
	end
	local sorted = lightest_first(colours)
	local kept = {}
	for i = 1, math.min(most, #sorted) do
		kept[i] = sorted[i]
	end
	return kept
end

-- The colours a fleck of the ground's dust cools through: the ground's, lightened as dust is, and then a step darker.
local function dust_of(ground: Colour): { Colour }
	local dust = lightened(ground, 0.45)
	return { dust, darkened(dust, 0.2) }
end

-- The colours a chip of something cools through: its own, and then a step darker as it settles.
local function chip_of(colour: Colour): { Colour }
	return { colour, darkened(colour, 0.3) }
end

-- The colours a piece of an enemy's shell cools through: lit a little, its own, darkened as it settles.
local function shell_of(colour: Colour): { Colour }
	return { lightened(colour, 0.15), colour, darkened(colour, 0.3) }
end

-- The colours a glint cools through: flaring white, then its colour lit, its colour, and darkened as it goes out.
local function glint_of(colour: Colour): { Colour }
	return { WHITE, lightened(colour, 0.3), colour, darkened(colour, 0.4) }
end

-- The colours a sparkle off what she takes cools through: its colour lit, as it is, and darkened.
local function sparkle_of(colour: Colour): { Colour }
	return { lightened(colour, 0.35), colour, darkened(colour, 0.35) }
end

-- The brighter half of the colours a picture is mostly drawn in: its darkest are outlines a pixel lost in the dark about it.
local function brighter(colours: { Colour }): { Colour }
	local mostly = lightest_first(most_used(colours, MOST_USED))
	return most_used(mostly, math.floor((#mostly + 1) / 2))
end

-- The vivid colours of the given list, given the most used first, at most the number given: none grey, dark or near white,
-- so that a light off a thing is the colour of what it is and not of its rim or outline. White where none is vivid.
local function vivid(colours: { Colour }, few: number): { Colour }
	local kept = {}
	for _, colour in colours do
		local high = math.max(colour.red, colour.green, colour.blue)
		local low = math.min(colour.red, colour.green, colour.blue)
		local saturation = if high > 0 then (high - low) / high else 0
		if saturation > 0.3 and high > 0.35 then
			table.insert(kept, colour)
			if #kept == few then
				break
			end
		end
	end
	return if #kept > 0 then kept else { WHITE }
end

-- The way from one point to another as a step of one pixel; none where they are the same.
local function way(from_x: number, from_y: number, to_x: number, to_y: number): (number, number)
	local across, down = to_x - from_x, to_y - from_y
	local length = math.sqrt(across * across + down * down)
	if length == 0 then
		return 0, 0
	end
	return across / length, down / length
end

type Side = { x: number, y: number, out_x: number, out_y: number, rock: { Colour } }

-- The room's solid ground just past each side of a body it touches, within the reach given: to its left, its right and
-- above it, each found out from the middle of that side. For each, where on it the ground's face is, the way out from the
-- ground, and the ground's lightest colours.
local function touching(look, body, reach: number): { Side }
	local room = look:room()
	local found: { Side } = {}
	local middle_x, middle_y = math.floor(body.x + body.width / 2), math.floor(body.y + body.height / 2)
	for _, side in {
		{ x = body.x - 1, y = middle_y, out_x = 1, out_y = 0 },
		{ x = body.x + body.width, y = middle_y, out_x = -1, out_y = 0 },
		{ x = middle_x, y = body.y - 1, out_x = 0, out_y = 1 },
	} do
		for d = 0, reach - 1 do
			local x, y = side.x - side.out_x * d, side.y - side.out_y * d
			if room:solid_at(x, y) then
				local rock = lightest(look, x - 4, y - 4, 8, 8, 3)
				if #rock > 0 then
					table.insert(found, { x = x + side.out_x, y = y + side.out_y, out_x = side.out_x, out_y = side.out_y, rock = rock })
				end
				break
			end
		end
	end
	return found
end

-- Dust thrown out low to both sides of her feet as she lands from a fall, more the harder she lands, in the lightest colours
-- of the ground she lands on.
function Bits.on_player_landed(self, x, y, landing)
	local falling = landing.speed
	if falling < 1.5 then
		return
	end
	local feet = math.floor(y) + 1
	local ground = lightest(self, math.floor(x) - 8, feet, 16, 4, 3)
	if #ground == 0 then
		return
	end
	local puffs = math.clamp(math.floor(falling * 3), 5, 14)
	for i = 0, puffs - 1 do
		local side = if i % 2 == 0 then -1 else 1
		self:throw("dust", math.floor(x) + side * between(self, 2, 6), feet - 1 - between(self, 0, 2),
			side * between(self, 0.4, 1.1 + falling * 0.2), -between(self, 0.1, 0.5),
			{ colours = dust_of(ground[i % #ground + 1]), size = if i % 3 == 0 then 2 else 1, life = whole(self, 26, 42) })
	end
end

-- Dust puffed off the wall she jumps from, drifting out a little and thinning, and a few flecks shaken loose to trickle down
-- its face, in the wall's own lightest colours, where her feet push off it.
function Bits.on_player_wall_jumped(self, x, y, jump)
	local body = jump.body
	for _, wall in touching(self, body, 10) do
		if wall.out_y == 0 then
			local feet = body.y + body.height - 3
			for i = 0, 5 do
				self:throw("dust", wall.x, feet + between(self, -4, 3), wall.out_x * between(self, 0.15, 0.55), between(self, -0.15, 0.1),
					{ colours = dust_of(wall.rock[i % #wall.rock + 1]), size = if i % 3 == 0 then 2 else 1, life = whole(self, 30, 46) })
			end
			for i = 0, 2 do
				self:throw("chip", wall.x, feet + between(self, -3, 2), wall.out_x * between(self, 0.05, 0.25), 0,
					{ colours = chip_of(wall.rock[i % #wall.rock + 1]), life = whole(self, 40, 60), wait = whole(self, 0, 10) })
			end
		end
	end
end

-- Chips of a block as it breaks, ten for each of its tiles, in the brighter half of the colours each stood in: a block's
-- darkest are its outlines, which a chip a pixel across loses in the dark about it. Flung up and out from the block's
-- middle, falling to rest on the ground about it.
function Bits.on_block_broke(self, x, y, breaking)
	local stood = brighter(breaking.colours)
	if #stood == 0 then
		return
	end
	local block = breaking.block
	local middle_x, middle_y = block.x + block.width / 2, block.y + block.height / 2
	for i = 0, 9 do
		local at_x = middle_x + between(self, -block.width / 2, block.width / 2)
		local at_y = middle_y + between(self, -block.height / 2, block.height / 2)
		self:throw("chip", at_x, at_y, (at_x - middle_x) * 0.07 + between(self, -0.55, 0.55), between(self, -1.6, -0.4),
			{ colours = chip_of(stood[i % #stood + 1]), size = if self:random() < 0.5 then 2 else 1, life = 80 + whole(self, 0, 30) })
	end
end

-- How big each of the deaths an enemy's definition gives is, a tile across being 1: its size where its body is not known, and
-- a few more embers the bigger. A death of any other kind, a boss's own among them, or none, bursts in nothing.
local BLASTS = {
	["effects/enemy_death_big.json"] = 1.5,
	["effects/enemy_death_normal.json"] = 1,
	["effects/enemy_death_samus_contact.json"] = 1,
	["effects/enemy_death_small.json"] = 0.6,
}

-- The colours an enemy's pieces are thrown in: the brighter half of the colours its pictures were mostly drawn in as it
-- died, at most four, as its darkest are outlines a pixel lost in the dark about it; fire where it showed none.
local function shell_colours(colours: { Colour }): { Colour }
	local own = brighter(colours)
	return if #own > 0 then most_used(own, 4) else FIRE
end

-- As an enemy dies: a white-hot flash of sparks flung out round it, pieces of it in its own colours bursting from its edge to
-- fall and settle, and embers let go over the blast's first moments, drifting down to glow on where they settle. More, and
-- further, the bigger it was.
function Bits.on_enemy_died(self, x, y, death)
	local blast = BLASTS[death.death]
	if blast == nil then
		return
	end
	local body = death.body
	local wide = if body then body.width else 16 * blast
	local high = if body then body.height else 16 * blast
	local scale = math.clamp(math.sqrt(wide * high) / 16, 0.6, 2)
	local reach_x, reach_y = wide / 2, high / 2

	local sparks = math.floor(6 + 4 * scale)
	for k = 0, sparks - 1 do
		local angle = 2 * math.pi * (k + self:random()) / sparks
		local way_x, way_y = math.cos(angle), math.sin(angle)
		local speed = between(self, 1.4, 2.4) * scale
		self:throw("spark", x + way_x * reach_x * 0.6, y + way_y * reach_y * 0.6, way_x * speed, way_y * speed, { life = whole(self, 6, 10) })
	end

	local shell = shell_colours(death.colours)
	local pieces = math.clamp(math.floor(wide * high / 28), 8, 20)
	for k = 0, pieces - 1 do
		local angle = between(self, 0, 2 * math.pi)
		local way_x, way_y = math.cos(angle), math.sin(angle)
		local speed = between(self, 0.8, 1.9) * math.sqrt(scale)
		self:throw("shell", x + way_x * reach_x * 0.8, y + way_y * reach_y * 0.8, way_x * speed, way_y * speed - 1.2, {
			colours = shell_of(shell[k % #shell + 1]),
			size = if self:random() < 0.7 then 2 else 1,
			life = whole(self, 100, 150),
			wait = whole(self, 0, 3),
		})
	end

	local embers = math.clamp(math.floor(wide * high / 50), 5, 14) + math.floor(blast * 5)
	for _ = 1, embers do
		local angle = between(self, 0, 2 * math.pi)
		local way_x, way_y = math.cos(angle), math.sin(angle)
		local speed = between(self, 0.3, 1.1) * math.sqrt(scale)
		local out = between(self, 0, 0.8)
		self:throw("ember", x + way_x * reach_x * out, y + way_y * reach_y * out, way_x * speed, way_y * speed - 0.4,
			{ life = whole(self, 110, 170), sway = between(self, 0.5, 1.5), wait = whole(self, 0, 18) })
	end
end

-- A few heavy blobs of lava heaved up where her feet cross its surface, gone as they fall back under it.
local function heave(look, x: number, y: number, kind: string)
	if kind ~= "liquids/lava.json" then
		return
	end
	for i = 0, 4 do
		local side = if i % 2 == 0 then -1 else 1
		look:throw("lava", math.floor(x) + side * between(look, 1, 6), math.floor(y) - 1, side * between(look, 0.1, 0.5), -between(look, 0.6, 1.4),
			{ size = if i < 4 then 2 else 1, life = whole(look, 30, 44) })
	end
end

function Bits.on_player_entered_liquid(self, x, y, liquid)
	heave(self, x, y, liquid.kind)
end

function Bits.on_player_left_liquid(self, x, y, liquid)
	heave(self, x, y, liquid.kind)
end

-- While heat or lava burns her: smoke rising off her, swaying, every third update, with embers, more in lava. Acid burns her
-- and gives off neither.
function Bits.on_player_burned(self, x, y, burn)
	if burn.source == "acid" then
		return
	end
	local body = self:room():player():body()
	local lava = burn.source == "lava"
	if self:updates() % 3 == 0 then
		self:throw("smoke", between(self, body.x, body.x + body.width), between(self, body.y, body.y + body.height), between(self, -0.2, 0.2), -between(self, 0.3, 0.6),
			{ size = 2, life = whole(self, 24, 34), sway = 1 })
	end
	if self:random() < (if lava then 0.5 else 0.2) then
		self:throw("ember_rising", between(self, body.x, body.x + body.width), between(self, body.y, body.y + body.height), between(self, -0.3, 0.3), -between(self, 0.4, 0.9),
			{ life = whole(self, 20, 40), sway = 1 })
	end
end

-- Each burst of bubbles where she steps running under water, in the game's place: three pale specks rising slowly from her
-- toe, where the picture of her stride puts her foot down, swaying a little, let go one after another.
function Bits.load_step_bubbles(self, toe)
	local x, y = toe:position()
	for _ = 1, 3 do
		self:throw("bubble", x + between(self, -3, 3), y, between(self, -0.05, 0.05), -between(self, 0.1, 0.23),
			{ size = 1, life = 54, sway = 0.4, wait = whole(self, 0, 8) })
	end
end

-- Sparks left streaming behind her while her Speed Booster runs, and embers off her as she flies in a Shinespark.
local function streak(look, player)
	local sparking = player:does("shinesparking") and player:does("showing_shinespark")
	if not sparking and not player:does("boosting") then
		return
	end
	local body = player:body()
	local behind = if player:facing() == "right" then -1 else 1
	for _ = 1, if sparking then 4 else 2 do
		local x, y = between(look, body.x, body.x + body.width), between(look, body.y, body.y + body.height)
		if sparking then
			look:throw("shine", x, y, between(look, -0.6, 0.6), between(look, -0.6, 0.6), { life = whole(look, 16, 28) })
		else
			look:throw("booster", x, y, behind * between(look, 0.3, 1.2), between(look, -0.7, 0.1), { life = whole(look, 10, 18) })
		end
	end
end

-- Sparks shed from her Screw Attack as she spins, flung out round her and left behind as she goes.
local function screw(look, player)
	if not player:does("screw_attacking") then
		return
	end
	local body = player:body()
	local middle_x, middle_y = body.x + body.width / 2, body.y + body.height / 2
	local reach = math.max(body.width, body.height) / 2
	local speed_x, speed_y = player:speed()
	for _ = 1, 2 do
		local angle = between(look, 0, 2 * math.pi)
		local out_x, out_y = math.cos(angle), math.sin(angle)
		local speed = between(look, 0.4, 1)
		look:throw("screw_spark", middle_x + out_x * reach, middle_y + out_y * reach, out_x * speed - speed_x * 0.3, out_y * speed - speed_y * 0.3,
			{ life = whole(look, 8, 14) })
	end
end

-- Sand churning about her feet while she stands or sinks in quicksand, in its lightest colours lightened: a grain is gone
-- once it falls back to the surface, as quicksand is not solid.
local function churn(look, player)
	local sand = player:pulling_block()
	if sand == nil or look:random() > 0.6 then
		return
	end
	local grains = lightest(look, sand.x, sand.y, sand.width, sand.height, 3)
	if #grains == 0 then
		return
	end
	local body = player:body()
	local side = if look:random() < 0.5 then -1 else 1
	local x = math.floor((player:position())) + side * between(look, body.width / 2, body.width / 2 + 5)
	look:throw("sand", x, math.min(body.y + body.height - 2, sand.y) - 1, side * between(look, 0.2, 0.7), -between(look, 1, 1.8), {
		colours = chip_of(lightened(grains[whole(look, 1, #grains)], 0.3)),
		life = whole(look, 14, 24),
		size = if look:random() < 0.3 then 2 else 1,
	})
end

-- Motes drawn in to her from all round while her Crystal Flash gathers, brightening as they come.
local function flash(look, player)
	if not player:does("crystal_flashing") then
		return
	end
	local body = player:body()
	local middle_x, middle_y = body.x + body.width / 2, body.y + body.height / 2
	for _ = 1, 2 do
		local angle = between(look, 0, 2 * math.pi)
		local out_x, out_y = math.cos(angle), math.sin(angle)
		local life = whole(look, 28, 40)
		local from = between(look, 40, 72)
		look:throw("mote", middle_x + out_x * from, middle_y + out_y * from, -out_x * from / life, -out_y * from / life, { life = life })
	end
end

-- Where she stood across the room the update before, in whole pixels: how far she has moved since is how hard her feet scuff.
local last_across = 0

-- A faint trail of the ground's dust kicked up behind her feet as she runs or rolls along it in the ball, more the faster
-- she goes; none in liquid.
local function scuff(look, player)
	local across = math.floor((player:position()))
	local moved = across - last_across
	last_across = across
	local rolling = player:does("rolling")
	if (not rolling and not player:does("running")) or moved == 0 or math.abs(moved) > 8 or player:feet_in_liquid() then
		return
	end
	local speed = math.abs(moved)
	if look:random() > (if rolling then 0.2 else 0.1) * speed then
		return
	end
	local body = player:body()
	local feet = body.y + body.height
	local ground = lightest(look, across - 6, feet, 12, 4, 3)
	if #ground == 0 then
		return
	end
	local back = if moved > 0 then -1 else 1
	look:throw("dust", across + back * between(look, 2, 5), feet - 1, back * between(look, 0.2, 0.4 + speed * 0.15), -between(look, 0.1, 0.4), {
		colours = dust_of(ground[whole(look, 1, #ground)]),
		life = whole(look, 20, 34),
		size = if look:random() < (if speed > 3 then 0.6 else 0.3) then 2 else 1,
	})
end

-- Grit shaken loose from the ceiling on the display while the room shakes, more the harder it shakes: each from the
-- underside of the rock over a place across the top half of the display, in the rock's lightest colours lightened.
local function shake(look, room)
	local strength = room:shake()
	if strength <= 0 then
		return
	end
	local view = room:view()
	for _ = 1, math.min(4, strength) do
		if look:random() <= 0.5 then
			local x = whole(look, view.x, view.x + view.width - 1)
			local y = room:ceiling_below(x, view.y, view.y + math.floor(view.height / 2))
			if y ~= nil then
				local rock = lightest(look, x - 4, y - 8, 8, 8, 3)
				if #rock > 0 then
					look:throw("chip", x, y, between(look, -0.15, 0.15), 0.2, {
						colours = chip_of(lightened(rock[whole(look, 1, #rock)], 0.4)),
						life = whole(look, 50, 80),
						size = if look:random() < 0.25 then 2 else 1,
					})
				end
			end
		end
	end
end

-- A colour an item has shown as it lay, and on how many updates it showed it.
type Counted = { colour: Colour, updates: number }

-- The vivid colours each item lying in the open has shown, by where it lies, the first shown first: an item flashes through
-- other colours as it lies, and the sparkles as it is taken are in those it showed most.
local shown_lying: { [string]: { Counted } } = {}

-- Where an item lies, as a key: the room it is in and the rectangle of it it takes up.
local function where_lying(look, body): string
	return string.format("%s %d %d %d %d", look:room():name(), body.x, body.y, body.width, body.height)
end

-- On each update an item lies in the open: its vivid colours as it shows them now, the four most used, are each counted once,
-- and now and then a white glint shows on it.
local function gleam(look, room)
	for _, item in room:items_lying() do
		local body = assert(item.body, "an item lying takes up a rectangle of the room")
		local key = where_lying(look, body)
		local counted = shown_lying[key]
		if counted == nil then
			counted = {}
			shown_lying[key] = counted
		end
		for _, colour in vivid(item.colours, 4) do
			local found = false
			for _, kept in counted do
				if kept.colour.red == colour.red and kept.colour.green == colour.green and kept.colour.blue == colour.blue then
					kept.updates += 1
					found = true
					break
				end
			end
			if not found then
				table.insert(counted, { colour = colour, updates = 1 })
			end
		end
		if look:random() < 0.04 then
			look:throw("glint", between(look, body.x, body.x + body.width), between(look, body.y, body.y + body.height), 0, -0.1,
				{ colours = glint_of(WHITE), life = whole(look, 10, 16) })
		end
	end
end

-- The three colours an item showed on the most updates as it lay where it lay, of those shown alike the first shown first;
-- white where it was never seen lying. What it showed is forgotten, as it is gone.
local function shown_most(look, body): { Colour }
	local key = where_lying(look, body)
	local counted = shown_lying[key]
	shown_lying[key] = nil
	if counted == nil or #counted == 0 then
		return { WHITE }
	end
	local order = {}
	for at = 1, #counted do
		order[at] = at
	end
	table.sort(order, function(a, b)
		if counted[a].updates ~= counted[b].updates then
			return counted[a].updates > counted[b].updates
		end
		return a < b
	end)
	local most = {}
	for at = 1, math.min(3, #order) do
		most[at] = counted[order[at]].colour
	end
	return most
end

type Crumbling = { x: number, y: number, wide: number, ends: number }

-- The pictures of the enemies a power bomb has killed that are still crumbling to dust.
local crumbling: { Crumbling } = {}

-- The dust falling from each picture of an enemy a power bomb kills as it crumbles, in the game's place: the grains this look
-- lets fall from the foot of the picture until its last row comes apart.
function Bits.load_crumble_dust(self, dust)
	local piece = dust:piece()
	table.insert(crumbling, { x = piece.x, y = piece.y, wide = piece.wide, ends = piece.ends })
end

-- Grains of dust falling from the foot of each picture of an enemy as it crumbles, on every update until the last of it comes
-- apart: one or two an update, thrown up and out a little from anywhere along its foot, falling to rest.
local function crumble(look)
	local now = look:updates()
	local kept = {}
	for _, piece in crumbling do
		if now < piece.ends then
			for _ = 1, if look:random() < 0.6 then 2 else 1 do
				local x = piece.x + between(look, -piece.wide, piece.wide)
				local angle = math.rad(between(look, -70, 70))
				local speed = between(look, 0.2, 0.6)
				look:throw("crumble_dust", x, piece.y, math.sin(angle) * speed, -math.cos(angle) * speed,
					{ life = 56, size = if look:random() < 0.5 then 1 else 2 })
			end
			table.insert(kept, piece)
		end
	end
	crumbling = kept
end

-- Once each update of play: what streams off her as she moves, and what the room throws as it is.
function Bits.step(self)
	local room = self:room()
	local player = room:player()
	streak(self, player)
	screw(self, player)
	churn(self, player)
	flash(self, player)
	scuff(self, player)
	shake(self, room)
	gleam(self, room)
	crumble(self)
end

-- Glints over an enemy as it freezes, let go one after another.
function Bits.on_enemy_frozen(self, x, y, enemy)
	local body = enemy.body
	if body == nil then
		return
	end
	for _ = 1, 6 do
		self:throw("ice_glint", between(self, body.x, body.x + body.width), between(self, body.y, body.y + body.height), 0, 0,
			{ life = whole(self, 8, 14), wait = whole(self, 0, 20) })
	end
end

-- Shards of ice breaking off an enemy as it thaws.
function Bits.on_enemy_thawed(self, x, y, enemy)
	local body = enemy.body
	if body == nil then
		return
	end
	for i = 0, 11 do
		self:throw("ice_shard", between(self, body.x, body.x + body.width), between(self, body.y, body.y + body.height), between(self, -1.2, 1.2),
			-between(self, 0.4, 1.8), { life = whole(self, 30, 50), size = if i % 3 == 0 then 2 else 1 })
	end
end

-- A burst of sparkles out from the middle of what she took, in its vivid colours.
local function sparkle(look, x: number, y: number, colours: { Colour }, many: number, fastest: number, shortest: number, longest: number)
	for i = 0, many - 1 do
		local angle = between(look, 0, 2 * math.pi)
		local out_x, out_y = math.cos(angle), math.sin(angle)
		local out = between(look, 0, 4)
		local speed = between(look, 0.3, fastest)
		look:throw("sparkle", x + out_x * out, y + out_y * out, out_x * speed, out_y * speed - 0.3,
			{ colours = sparkle_of(colours[i % #colours + 1]), life = whole(look, shortest, longest) })
	end
end

-- An item she took leaves the room in a burst of sparkles in the colours it showed most as it lay.
function Bits.on_item_taken(self, x, y, item)
	sparkle(self, x, y, shown_most(self, assert(item.body, "an item takes up a rectangle of the room")), 18, 1.4, 30, 50)
end

-- A drop she took leaves a few sparkles in its colours.
function Bits.on_drop_taken(self, x, y, drop)
	sparkle(self, x, y, vivid(drop.colours, 4), 6, 0.8, 16, 26)
end

-- As her Shinespark crashes: a burst of embers from her middle, and chips of what it struck off each side of her it struck.
local function crash(look)
	local body = look:room():player():body()
	local middle_x, middle_y = body.x + body.width / 2, body.y + body.height / 2
	for _ = 1, 24 do
		local angle = between(look, 0, 2 * math.pi)
		local speed = between(look, 0.8, 2.6)
		look:throw("shine", middle_x, middle_y, math.cos(angle) * speed, math.sin(angle) * speed, { life = whole(look, 18, 32) })
	end
	for _, side in touching(look, body, 4) do
		-- Along the ground's face, square to the way out from it.
		local along_x, along_y = side.out_y, -side.out_x
		for i = 0, 13 do
			local along = between(look, -5, 5)
			local out, aside = between(look, 0.6, 2), between(look, -1, 1)
			look:throw("chip", side.x + along_x * along, side.y + along_y * along, side.out_x * out + along_x * aside, side.out_y * out + along_y * aside - 0.6,
				{ colours = chip_of(side.rock[i % #side.rock + 1]), life = whole(look, 40, 64), size = if i % 3 == 0 then 2 else 1 })
		end
	end
end

-- The colours of Crocomire's bridge, as last read where it broke.
local bridge_colours: { Colour } = {}

-- Chips and dust of Crocomire's bridge breaking at a place, where its dust rises: more where a piece breaks under it than
-- at each place along it as it all gives way.
local function rubble(look, x: number, y: number, many: number)
	local stone = lightest(look, math.floor(x), math.floor(y), 16, 16, 4)
	if #stone > 0 then
		bridge_colours = stone
	end
	if #bridge_colours == 0 then
		return
	end
	for i = 0, many - 1 do
		local from_x, from_y = between(look, x, x + 16), between(look, y, y + 16)
		local colour = bridge_colours[i % #bridge_colours + 1]
		look:throw("chip", from_x, from_y, between(look, -0.6, 0.6), -between(look, 0, 1.2),
			{ colours = chip_of(colour), life = whole(look, 80, 110), size = if i % 3 == 0 then 2 else 1, wait = whole(look, 0, 6) })
		if i % 4 == 0 then
			look:throw("dust", from_x, from_y, between(look, -0.5, 0.5), -between(look, 0.1, 0.4), { colours = dust_of(colour), life = whole(look, 26, 40) })
		end
	end
end

-- Crocomire's own colours as a cue shows them: the brighter half of those it is mostly drawn in, or white where it shows none.
local function own_colours(thing): { Colour }
	local own = brighter(thing.colours)
	return if #own > 0 then own else { WHITE }
end

-- One sliver of Mother Brain's glass: a short straight line of two to five pixels at an angle, falling as one piece, its
-- body pale and seen through and one end glinting white as it turns in the light; a longer one two pixels thick down its
-- middle.
local function sliver(look, x: number, y: number, speed_x: number, speed_y: number, life: number, wait: number)
	local length = whole(look, 2, 5)
	local angle = between(look, 0, math.pi)
	local along_x, along_y = math.cos(angle), math.sin(angle)
	local across_x, across_y = math.round(along_y), math.round(-along_x)
	local glint = whole(look, 0, 1) * (length - 1)
	for k = 0, length - 1 do
		look:throw(if k == glint then "glass_glint" else "glass", math.floor(x + along_x * k), math.floor(y + along_y * k), speed_x, speed_y,
			{ life = life, wait = wait })
		if length > 3 and k > 0 and k < length - 1 then
			look:throw("glass_deep", math.floor(x + along_x * k + across_x), math.floor(y + along_y * k + across_y), speed_x, speed_y,
				{ life = life, wait = wait })
		end
	end
end

-- Chips of the floor flung up and dust puffed out where a rock of Kraid's comes up through it.
local function break_out(look, x: number, y: number)
	local floor = lightest(look, x - 6, y + 1, 12, 8, 4)
	if #floor == 0 then
		return
	end
	for i = 0, 13 do
		look:throw("chip", x + between(look, -4, 4), y, between(look, -1.1, 1.1), -between(look, 0.8, 2.6),
			{ colours = chip_of(floor[i % #floor + 1]), life = whole(look, 80, 110), size = if i % 3 == 0 then 2 else 1 })
	end
	for i = 0, 7 do
		local side = if i % 2 == 0 then -1 else 1
		look:throw("dust", x + side * between(look, 1, 5), y, side * between(look, 0.3, 1), -between(look, 0.1, 0.5),
			{ colours = dust_of(floor[i % #floor + 1]), life = whole(look, 26, 42), size = if i % 3 == 0 then 2 else 1 })
	end
end

-- What the game's bosses show of themselves, and her Shinespark's crash.
function Bits.on_cue(self, cue, x, y, thing)
	if cue == "shinespark_crashed" then
		crash(self)
	elseif cue == "crocomire_bridge_crumbling" then
		rubble(self, x, y, 10)
	elseif cue == "crocomire_bridge_collapsing" then
		rubble(self, x, y, 6)
	elseif cue == "crocomire_melting" then
		-- Flecks of its flesh dropping from the lower part of it as it melts, gone back under the acid.
		local body = thing.body
		if body ~= nil and self:random() < 0.4 then
			local own = own_colours(thing)
			self:throw("shell_melting", between(self, body.x, body.x + body.width), between(self, body.y + body.height / 3, body.y + body.height),
				between(self, -0.4, 0.4), -between(self, 0, 0.6),
				{ colours = shell_of(own[whole(self, 1, #own)]), life = whole(self, 30, 50), size = if self:random() < 0.4 then 2 else 1 })
		end
	elseif cue == "crocomire_skeleton_falls_apart" then
		-- Its bones flung out from its middle.
		local body = thing.body
		if body ~= nil then
			local own = own_colours(thing)
			local middle_x, middle_y = body.x + body.width / 2, body.y + body.height / 2
			for i = 0, 29 do
				local at_x, at_y = between(self, body.x, body.x + body.width), between(self, body.y, body.y + body.height)
				local out_x, out_y = way(middle_x, middle_y, at_x, at_y)
				local speed = between(self, 0.6, 2)
				self:throw("shell", at_x, at_y, out_x * speed, out_y * speed - 1,
					{ colours = shell_of(own[i % #own + 1]), life = whole(self, 90, 140), size = if i % 2 == 0 then 2 else 1 })
			end
		end
	elseif cue == "mother_brain_glass_shattered" then
		-- The tank bursting: a shower of slivers over its whole dome, flung out from its middle.
		for _ = 1, 70 do
			local at_x, at_y = between(self, math.floor(x) - 40, math.floor(x) + 40), between(self, math.floor(y) - 32, math.floor(y) + 32)
			local out_x, out_y = way(x, y, at_x, at_y)
			local speed = between(self, 0.8, 2.8)
			sliver(self, at_x, at_y, out_x * speed, out_y * speed - 0.8, whole(self, 90, 140), whole(self, 0, 6))
		end
	elseif cue == "mother_brain_glass_shard_thrown" then
		-- Slivers shed by a shard as it is thrown, flung up off it.
		for _ = 1, 6 do
			sliver(self, x + between(self, -6, 6), y + between(self, -6, 6), between(self, -1.4, 1.4), -between(self, 0.2, 1.6), whole(self, 80, 120), 0)
		end
	elseif cue == "zebetite_chipped" or cue == "zebetite_fell" then
		-- A Zebetite is light held in a column: flecks off it as a hit chips it, flung up off its face, and a burst of it as it
		-- falls, flung out from its middle; glints in its own colours, and a few pieces that fall.
		local body = thing.body
		if body == nil then
			return
		end
		local colours = vivid(thing.colours, 4)
		local fell = cue == "zebetite_fell"
		local middle_x, middle_y = body.x + body.width / 2, body.y + body.height / 2
		for i = 0, if fell then 89 else 15 do
			local at_x, at_y = between(self, body.x, body.x + body.width), between(self, body.y, body.y + body.height)
			local speed_x, speed_y = 0, 0
			if fell then
				local out_x, out_y = way(middle_x, middle_y, at_x, at_y)
				local speed = between(self, 0.8, 2.8)
				speed_x, speed_y = out_x * speed, out_y * speed - 0.8
			else
				speed_x, speed_y = between(self, -2, 2), -between(self, 0.4, 1.8)
			end
			local colour = colours[i % #colours + 1]
			local piece = if fell then i % 3 == 0 else i % 4 == 0
			local own = {
				colours = if piece then shell_of(colour) else glint_of(colour),
				life = if fell then whole(self, 40, 90) else whole(self, 24, 60),
				size = if (if fell then i % 2 == 0 else i % 3 == 0) then 2 else 1,
				wait = if fell then whole(self, 0, 6) else nil,
			}
			self:throw(if piece then "shell" else "glint", at_x, at_y, speed_x, speed_y, own)
		end
	elseif cue == "kraid_rock_thrown" then
		-- A rock thrown up out of the floor is first seen just above it: the floor bursts where it came through.
		local room = self:room()
		for below = 0, 15 do
			if room:solid_at(x, y + below) then
				break_out(self, math.floor(x), math.floor(y) + below - 1)
				break
			end
		end
	elseif cue == "kraid_rock_flying" then
		-- A fleck now and then shed as it flies, in its own colours.
		local own = brighter(thing.colours)
		if #own > 0 and not self:room():solid_at(x, y) and self:random() < 0.35 then
			self:throw("chip", math.floor(x) + between(self, -3, 3), math.floor(y) + between(self, -3, 3), between(self, -0.2, 0.2), 0,
				{ colours = chip_of(own[whole(self, 1, #own)]), life = whole(self, 30, 50), size = if self:random() < 0.3 then 2 else 1 })
		end
	elseif cue == "kraid_rock_shattered" then
		-- Gone out of the rock, it shatters into chips of its colours, with dust off the ground there.
		local own = brighter(thing.colours)
		local room = self:room()
		if #own == 0 or room:solid_at(x, y) then
			return
		end
		local at_x, at_y = math.floor(x), math.floor(y)
		for i = 0, 9 do
			self:throw("chip", at_x + between(self, -3, 3), at_y + between(self, -3, 3), between(self, -1.2, 1.2), -between(self, 0.4, 1.8),
				{ colours = chip_of(own[i % #own + 1]), life = whole(self, 80, 110), size = if i % 2 == 0 then 2 else 1 })
		end
		local ground = lightest(self, at_x - 6, at_y, 12, 12, 3)
		for i = 0, #ground * 2 - 1 do
			local side = if i % 2 == 0 then -1 else 1
			self:throw("dust", at_x + side * between(self, 1, 4), at_y + 2, side * between(self, 0.3, 0.9), -between(self, 0.1, 0.4),
				{ colours = dust_of(ground[i % #ground + 1]), life = whole(self, 24, 36) })
		end
	end
end

-- The picture of the frames of the plume a big dust cloud is drawn as, baked by the mod's tool (Tools/bake-smoke.cs) from the
-- smoke of the pull request's explosions: its three shapes one under another, each shape's frames side by side.
local SMOKE = "looks/pixel_bits/smoke.png"

-- How many pixels square each frame is, and how many shapes there are.
local SMOKE_SIZE, SMOKE_SHAPES = 40, 3

-- How many updates each frame of a shape is held, as the tool bakes them, and how many in all.
local SMOKE_HOLDS = { 2, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 3 }
local SMOKE_LASTS = 30

-- How many pixels the smoke rises by its last frame, as the tool bakes it.
local SMOKE_RISE = 16

-- How long the cartridge's big dust cloud plays, its eight pictures five updates each: the plume's frames are stretched over it.
local CLOUD_UPDATES = 40

-- The tint's alpha a plume is drawn mirrored by: the shader reads the tint as the cloud's colour, and its alpha as whether the
-- plume is mirrored.
local MIRRORED = 0.5

type Plume = { born: number, shape: number, mirrored: boolean, colour: Colour }

-- The big dust clouds drawn in the game's place: for each, the update of the look clock it was first drawn on, which of the
-- smoke's shapes it is, whether it is mirrored, and its colour.
local plumes = setmetatable({} :: { [any]: Plume }, { __mode = "k" })

-- Which frame of a shape shows so many updates into it, counted from nought; nil once it is done.
local function smoke_frame(updates: number): number?
	local left = updates
	for at, hold in SMOKE_HOLDS do
		if left < hold then
			return at - 1
		end
		left -= hold
	end
	return nil
end

-- A big dust cloud drawn in place of its pictures as one plume of the smoke, in four shades of its colour, the lightest of
-- those its picture is mostly drawn in as it is first drawn: the plume's frames stretched over the cloud's life, hanging low
-- and settling a little rather than rising, of one of the three shapes and mirrored or not, as it falls to the look's chance.
local function plume(look, cloud)
	local drawn = plumes[cloud]
	if drawn == nil then
		local colours = brighter(cloud:colours())
		if #colours == 0 then
			return
		end
		drawn = { born = look:updates(), shape = look:random_below(SMOKE_SHAPES), mirrored = look:random_below(2) == 0, colour = colours[1] }
		plumes[cloud] = drawn
	end
	local frame = smoke_frame(math.floor((look:updates() - drawn.born) * SMOKE_LASTS / CLOUD_UPDATES))
	if frame == nil then
		return
	end
	-- The smoke rises as it plays; the dust holds low, settling a little.
	local t = frame / (#SMOKE_HOLDS - 1)
	local x, y = cloud:middle()
	local pen = look:pen("plume")
	pen:tint(drawn.colour.red, drawn.colour.green, drawn.colour.blue, if drawn.mirrored then MIRRORED else 1)
	pen:picture_part(SMOKE, x - SMOKE_SIZE / 2, y + SMOKE_RISE * t * t - SMOKE_RISE / 2 + 2 * t - SMOKE_SIZE / 2,
		frame * SMOKE_SIZE, drawn.shape * SMOKE_SIZE, SMOKE_SIZE, SMOKE_SIZE)
end

-- Every effect drawn with the big dust cloud's pictures, by its data file's name: Crocomire's bridge breaking and its acid
-- smoking, a boss's rubble.
Bits.draw_big_dust_cloud = plume
Bits.draw_short_big_dust_cloud = plume
Bits.draw_dust_big_dust_cloud = plume
Bits.draw_dust_short_big_dust_cloud = plume

-- The update of the look clock each shard of Mother Brain's glass, and each sparkle off one, was last drawn on: what is drawn
-- of it is thrown once for each update, and lasts the update it is drawn on and the next.
local held = setmetatable({} :: { [any]: number }, { __mode = "k" })

-- Whether a thing drawn each frame shown is drawn anew: once for each update of the look clock.
local function anew(look, thing): boolean
	local now = look:updates()
	if held[thing] == now then
		return false
	end
	held[thing] = now
	return true
end

-- A flying shard of Mother Brain's glass drawn as glass in the game's place: a sliver turned as the cartridge's picture of it
-- turns, an eighth of a turn for each step of its timeline, two pixels thick, its length foreshortened as it turns edge on, an
-- end flashing white each time it turns square to the light.
function Bits.draw_mother_brain_glass_shard(self, shard)
	local step = shard:step()
	if step == nil or not anew(self, shard) then
		return
	end
	local turned = step * 45
	local x, y = shard:middle()
	x, y = math.floor(x), math.floor(y)
	local angle = math.rad(turned)
	local along_x, along_y = math.cos(angle), math.sin(angle)
	local across_x, across_y = math.round(along_y), math.round(-along_x)
	local reach = if turned % 90 == 0 then 3 else 2
	for k = -reach, reach do
		local at_x, at_y = math.floor(x + along_x * k), math.floor(y + along_y * k)
		self:throw(if k == reach and turned % 180 == 0 then "held_glint" else "held_glass", at_x, at_y, 0, 0, { life = 2 })
		if math.abs(k) < reach then
			self:throw("held_glass_deep", at_x + across_x, at_y + across_y, 0, 0, { life = 2 })
		end
	end
end

-- The ways a sparkle's arms reach: straight out, or slantwise.
local STRAIGHT = { { 1, 0 }, { -1, 0 }, { 0, -1 }, { 0, 1 } }
local SLANTWISE = { { 1, 1 }, { -1, 1 }, { 1, -1 }, { -1, -1 } }

-- A sparkle off a shard of Mother Brain's glass drawn in the game's place as a glint of glass: a white point with pale arms, by
-- the cartridge's own shape of it at each step of its timeline: a cross, a small cross, a slantwise cross, a faint one.
function Bits.draw_sparkle(self, sparkle)
	if not anew(self, sparkle) then
		return
	end
	local step = sparkle:step()
	local slantwise, faint, arm = step >= 2, step == 3, if step == 0 then 2 else 1
	local x, y = sparkle:middle()
	x, y = math.floor(x), math.floor(y)
	self:throw(if faint then "held_shine" else "held_glint", x, y, 0, 0, { life = 2 })
	for _, way in if slantwise then SLANTWISE else STRAIGHT do
		for k = 1, arm do
			self:throw(if faint or k > 1 then "held_shine_faint" else "held_shine", x + way[1] * k, y + way[2] * k, 0, 0, { life = 2 })
		end
	end
end

return Bits
