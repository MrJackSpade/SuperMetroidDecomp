--!strict
-- Deaths: an enemy's death drawn anew from its own pixels as it last showed, as benwolfram's pull request #5267 draws it with
-- EXPLOSIONS set to ENHANCED (its EnemyDeath), in place of the cartridge's burst, in the style the pull request picks for the
-- enemy (its DeathStyles). Each is laid on a canvas about the enemy's middle, as the pull request's is, which coasts on the way
-- the enemy was moving as it died; it changes once an update of the look clock, every update stepped through however many a
-- frame passes over. What is drawn of it is worked out by a pen's shader from the pictures the enemy showed as it died
-- (pen:picture_seen), the numbers of the death carried to the shader with each drawing (pen:carry); what it throws flies on in
-- the look's bits, which the engine moves, thrown with the death's own tag. Its light lights the room about it, steadied by SOFT
-- FLASHES as every look's light is. Where its remains leave a drop, the death gives up what it shows then and every bit it threw
-- still lying or flying, to the drop forming of them (give_up), and shows nothing more.
local numbers = require("looks/blasts/numbers.luau")

local Deaths = {}

type Colour = { red: number, green: number, blue: number }

-- One of the enemy's pixels as it last showed, on its canvas, from the canvas's corner.
type Pixel = { x: number, y: number, colour: Colour }

-- The style each enemy dies in that is not shattered, by its definition's file's name, as the pull request names them. Any enemy
-- killed while frozen is shattered in ice.
local STYLES: { [string]: string } = {
	mochtroid = "burst", puyo = "burst", boyon = "burst", ki_hunter_green = "burst", ki_hunter_red = "burst",
	ki_hunter_yellow = "burst", ki_hunter_acid = "burst", kago = "burst", kago_bug = "burst", choot = "burst", zoa = "burst",
	sidehopper = "burst", sidehopper_tourian = "burst",
	mellow = "burn_away", mella = "burn_away", metaree = "burn_away", maridia_fly = "burn_away", zeb = "burn_away",
	zebbo = "burn_away", bull = "burn_away", magdollite = "burn_away", polyp = "burn_away",
	rinka = "phase_out", atomic = "phase_out", spark = "phase_out", nuclear_waffle = "phase_out",
}

-- How far beyond the enemy's pixels its canvas reaches each way, by style.
local MARGINS: { [string]: number } = { shatter = 64, ice_shatter = 64, burst = 24, burn_away = 28, phase_out = 32 }

-- How far its light reaches beside a common enemy's 16 pixels, by style.
local REACHES: { [string]: number } = { shatter = 40, ice_shatter = 40, burst = 30, burn_away = 28, phase_out = 40 }

-- How strong a death's light is at its strongest, as strong as the game's own lights are.
local STRONGEST = 1.6

-- A death's light's colour, warm as fire's unless its style says otherwise.
local WARM: Colour = { red = 1, green = 0.7, blue = 0.43 }

-- A colour darkened by a share of the way to black.
local function darkened(colour: Colour, share: number): Colour
	return { red = colour.red * (1 - share), green = colour.green * (1 - share), blue = colour.blue * (1 - share) }
end

-- A list sorted, those alike kept in the order they were, by a number of each, the most first.
local function most_first<T>(list: { T }, by: (T) -> number): { T }
	local order = {}
	for at = 1, #list do
		order[at] = at
	end
	table.sort(order, function(a, b)
		local na, nb = by(list[a]), by(list[b])
		if na ~= nb then
			return na > nb
		end
		return a < b
	end)
	local sorted = {}
	for at, from in order do
		sorted[at] = list[from]
	end
	return sorted
end

-- The style an enemy of a definition dies in: shattered in ice if it was frozen, whatever it is; else by what it is, shattered if
-- nothing else is named for it.
local function style_of(definition: string, frozen: boolean): string
	if frozen then
		return "ice_shatter"
	end
	local file = string.match(definition, "([^/]*)$") or definition
	local name = string.match(file, "^(.*)%.[^%.]*$") or file
	return STYLES[name] or "shatter"
end

-- A way of so many pixels across and down, at most so long.
local function limited(x: number, y: number, most: number): (number, number)
	local length = math.sqrt(x * x + y * y)
	if length > most then
		return x / length * most, y / length * most
	end
	return x, y
end

-- Throws a bit from a place on a death's canvas into the look's bits, from where the canvas has coasted to, with the death's
-- tag, to be taken back by.
local function throw(look, death, kind: string, x: number, y: number, speed_x: number, speed_y: number, own)
	own.tag = death.tag
	look:throw(kind, death.corner_x + death.shift_x + x, death.corner_y + death.shift_y + y, speed_x, speed_y, own)
end

-- How far the canvas has coasted by an update on the way the enemy was moving as it died, slowing quickly, in whole pixels: what
-- burns is pushed a little on along the shot and starts to fall; a shattered body coasts only until it breaks.
local function shift_at(death, a: number): (number, number)
	local burns = death.style == "burn_away"
	local k = if death.style == "shatter" or death.style == "ice_shatter" then math.min(a, 3) else a
	local along = (1 - 0.85 ^ k) / 0.15
	local x = (death.moving_x + (if burns then death.hit_x * 0.8 else 0)) * along
	local y = (death.moving_y + (if burns then death.hit_y * 0.8 else 0)) * along + (if burns then 0.03 * k * k else 0)
	x, y = limited(x, y, 12)
	return numbers.round_even(x), numbers.round_even(y)
end

-- Carries what every style's shader takes of a death to the next drawing: its canvas where it has coasted to, its middle, its
-- size and its age, and whether the picture drawn was mirrored.
local function carry(pen, death, picture)
	pen:carry("canvas", death.corner_x + death.shift_x, death.corner_y + death.shift_y, death.width, death.height)
	pen:carry("centre", death.cx, death.cy, death.size, death.age)
	pen:carry("mirrored", if picture:mirrored() then 1 else 0)
end

-- ---- Burst: it swells and bursts into chunks and drops of its own colours ----

local BURST_LIGHT: Colour = { red = 230 / 255, green = 1, blue = 200 / 255 }

local Burst = { pen = "burst" }

function Burst.begin(look, death)
	death.lasts = 16
	death.light_colour = BURST_LIGHT
end

-- Its second update throws its chunks and drops, in its own brightest colours, flung up and out along the hit and on the way it
-- was moving.
function Burst.step(look, death, a: number): number
	if a == 1 then
		local shell = death.shell
		local cx, cy, w = death.cx, death.cy, death.w
		local chunks = numbers.round_even(8 * death.size)
		for k = 0, chunks - 1 do
			local colour = shell[k % #shell + 1]
			local x, y = cx + numbers.between(look, -w * 0.3, w * 0.3), cy + numbers.between(look, -2, 2)
			local vx = numbers.between(look, -2.2, 2.2) + death.hit_x * 0.6 + death.moving_x
			local vy = numbers.between(look, -3, -1) + death.hit_y * 0.6 + death.moving_y
			throw(look, death, "chunk", x, y, vx, vy,
				{ colours = { colour, darkened(colour, 0.2), darkened(colour, 0.4) }, life = 140, size = if death.size > 1.4 and k % 2 == 1 then 3 else 2 })
		end
		local all = {}
		for _, colour in shell do
			table.insert(all, colour)
		end
		for _, colour in shell do
			table.insert(all, colour)
		end
		local goo = { all[1], all[2], all[3] }
		for _ = 1, numbers.round_even(16 * death.size) do
			local x, y = cx + numbers.between(look, -2, 2), cy + numbers.between(look, -2, 2)
			local vx = numbers.between(look, -2.6, 2.6) + death.hit_x * 0.5 + death.moving_x
			local vy = numbers.between(look, -3.4, -0.8) + death.hit_y * 0.5 + death.moving_y
			throw(look, death, "goo", x, y, vx, vy, { colours = goo, life = numbers.whole(look, 120, 170), size = if look:random() < 0.4 then 2 else 1 })
		end
	end
	return if a < 3 then 0.6 - a * 0.2 else 0
end

-- Its first update each of its pictures swollen, then the cross and the cloud over them.
function Burst.draw(look, death)
	local a = death.age
	if a >= 16 then
		return
	end
	local pen = look:pen("burst")
	local shell = death.shell[1]
	if a == 0 then
		for _, picture in death.pictures do
			carry(pen, death, picture)
			pen:carry("shell", shell.red, shell.green, shell.blue, 0)
			pen:picture_seen(picture)
		end
	end
	carry(pen, death, death.pictures[1])
	pen:carry("shell", shell.red, shell.green, shell.blue, 1)
	pen:picture_seen(death.pictures[1])
end

-- ---- Phase out: its rows slide apart and wink out, it folds to a line and a point and goes with a flash ----

-- A colour's hue, saturation and value, each from 0 to 1, as Godot works them out.
local function hsv_of(c: Colour): (number, number, number)
	local most, least = math.max(c.red, c.green, c.blue), math.min(c.red, c.green, c.blue)
	local delta = most - least
	local h = 0
	if delta ~= 0 then
		if c.red == most then
			h = (c.green - c.blue) / delta
		elseif c.green == most then
			h = 2 + (c.blue - c.red) / delta
		else
			h = 4 + (c.red - c.green) / delta
		end
		h /= 6
		if h < 0 then
			h += 1
		end
	end
	return h, if most == 0 then 0 else delta / most, most
end

-- The colour of a hue, saturation and value, as Godot makes one.
local function from_hsv(h: number, s: number, v: number): Colour
	if s == 0 then
		return { red = v, green = v, blue = v }
	end
	h = (h * 6) % 6
	local i = math.floor(h)
	local f = h - i
	local p, q, t = v * (1 - s), v * (1 - s * f), v * (1 - s * (1 - f))
	if i == 0 then
		return { red = v, green = t, blue = p }
	elseif i == 1 then
		return { red = q, green = v, blue = p }
	elseif i == 2 then
		return { red = p, green = v, blue = t }
	elseif i == 3 then
		return { red = p, green = q, blue = v }
	elseif i == 4 then
		return { red = t, green = p, blue = v }
	end
	return { red = v, green = p, blue = q }
end

-- White turned a share of the way to a colour.
local function from_white(colour: Colour, share: number): Colour
	return { red = 1 + (colour.red - 1) * share, green = 1 + (colour.green - 1) * share, blue = 1 + (colour.blue - 1) * share }
end

-- The ramp of energy a body phases out in, from white through lighter shades of its own colour to darker ones: the hue most of
-- its coloured pixels share (a twelfth of the wheel each), its brightest shade of it.
local function energy_of(body: { Pixel }): { Colour }
	local groups, order = {}, {}
	for _, pixel in body do
		local h, s, v = hsv_of(pixel.colour)
		if s > 0.25 and v > 0.15 then
			local slot = math.floor(h * 12) % 12
			if groups[slot] == nil then
				groups[slot] = { sum = 0, pixels = {} }
				table.insert(order, slot)
			end
			groups[slot].sum += s
			table.insert(groups[slot].pixels, pixel.colour)
		end
	end
	local own = body[1].colour
	if #order > 0 then
		local most = order[1]
		for _, slot in order do
			if groups[slot].sum > groups[most].sum then
				most = slot
			end
		end
		local brightest = -1
		for _, colour in groups[most].pixels do
			local _, _, v = hsv_of(colour)
			if v > brightest then
				own, brightest = colour, v
			end
		end
	end
	local h, s = hsv_of(own)
	local bright = from_hsv(h, math.max(s, 0.45), 1)
	return { from_white(bright, 0.08), from_white(bright, 0.35), bright, from_hsv(h, math.max(s, 0.6), 0.8) }
end

-- Sparks thrown out all round from a little inside its edge, in the colours given, or their kind's.
local function sparks(look, death, kind: string, colours: { Colour }?, count: number, slowest: number, fastest: number, shortest: number, longest: number)
	for k = 0, count - 1 do
		local angle = 2 * math.pi * (k + look:random()) / count
		local way_x, way_y = math.cos(angle), math.sin(angle)
		local speed = numbers.between(look, slowest, fastest) * death.size
		throw(look, death, kind, death.cx + way_x * death.w * 0.3, death.cy + way_y * death.h * 0.3, way_x * speed, way_y * speed,
			{ colours = colours, life = numbers.whole(look, shortest, longest) })
	end
end

local Phase = { pen = "phase" }

function Phase.begin(look, death)
	death.lasts = 26
	death.energy = energy_of(death.body)
	death.light_colour = death.energy[3]
end

-- As its rows wink out each throws a bit of its energy rising; its flash throws sparks of it all round.
function Phase.step(look, death, a: number): number
	if a < 4 then
		return 0.3
	end
	if a < 14 then
		local k = (a - 4) / 10
		for row = 0, death.h - 1 do
			local lean = numbers.chance(row, 3, 17)
			if lean < k * 0.9 and lean > (k - 0.1) * 0.9 then
				throw(look, death, "energy_bit", death.x0 + numbers.between(look, 0, death.w), death.y0 + row, 0, -numbers.between(look, 0.4, 0.8),
					{ colours = death.energy, life = numbers.whole(look, 30, 50) })
			end
		end
		return 0.35
	end
	if a < 18 then
		return 0.5
	end
	local grow = math.clamp(1 / death.size, 1, 1.5)
	if a == 20 then
		local energy = death.energy
		sparks(look, death, "phase_spark", { energy[1], energy[2], energy[3] }, numbers.round_even(8 * grow), 2, 3 * grow, 6, 10)
	end
	return if a == 20 then 1 else math.max(0, 0.8 - (a - 18) * 0.1)
end

-- Its pictures while its body shows, and then its marks, its line and its point over them.
function Phase.draw(look, death)
	local a = death.age
	if a >= 26 then
		return
	end
	local pen = look:pen("phase")
	local energy = death.energy
	local function each(picture, decor: number)
		carry(pen, death, picture)
		pen:carry("box", death.x0, death.y0, death.w, death.h)
		pen:carry("decor", decor)
		pen:carry("energy_hot", energy[1].red, energy[1].green, energy[1].blue, 1)
		pen:carry("energy_bright", energy[3].red, energy[3].green, energy[3].blue, 1)
		pen:carry("energy_deep", energy[4].red, energy[4].green, energy[4].blue, 1)
		pen:picture_seen(picture)
	end
	if a < 14 then
		for _, picture in death.pictures do
			each(picture, 0)
		end
	end
	if a >= 4 then
		each(death.pictures[1], 1)
	end
end

-- ---- Shatter, and ice shatter: it cracks along seams and breaks into pieces of its own body ----

local FIRE: { Colour } = {
	{ red = 248 / 255, green = 248 / 255, blue = 224 / 255 }, { red = 248 / 255, green = 224 / 255, blue = 112 / 255 },
	{ red = 248 / 255, green = 176 / 255, blue = 48 / 255 }, { red = 224 / 255, green = 112 / 255, blue = 24 / 255 },
	{ red = 168 / 255, green = 56 / 255, blue = 16 / 255 }, { red = 104 / 255, green = 24 / 255, blue = 8 / 255 },
}
local COOL: Colour = { red = 170 / 255, green = 225 / 255, blue = 1 }

-- How much of its speed across a shattered piece keeps each update.
local AIR_DRAG = 0.94

-- A number as the graphics card holds it, in 32 bits, so that what the look works out of the pieces agrees with its shader.
local function single(value: number): number
	return (string.unpack("f", string.pack("f", value)))
end

-- Whether the room is solid at a place of a death's canvas, from where the canvas has coasted to; nothing is outside the room.
local function solid(look, death, x: number, y: number): boolean
	local room = look:room()
	local rx, ry = math.floor(death.corner_x + death.shift_x + x), math.floor(death.corner_y + death.shift_y + y)
	return rx >= 0 and ry >= 0 and rx < room:width() and ry < room:height() and room:solid_at(rx, ry)
end

local Shatter = { pen = "shatter" }

-- Breaks its body into pieces about a few points in it, each pixel the nearest point's, a piece of each point's pixels thrown away
-- from where it was hit, along the shot, up, and on the way it was moving.
function Shatter.begin(look, death)
	local body, size = death.body, death.size
	local ice = death.style == "ice_shatter"
	local count = numbers.round_even(4 + 3 * size)
	local seeds = {}
	for i = 1, count do
		local p = body[numbers.whole(look, 1, #body)]
		seeds[i] = { x = single(p.x + numbers.between(look, -0.5, 0.5)), y = single(p.y + numbers.between(look, -0.5, 0.5)) }
	end
	local owner, at = {}, {}
	for index, p in body do
		local best, nearest = 1, math.huge
		for i, seed in seeds do
			local dx, dy = seed.x - p.x, seed.y - p.y
			local d = dx * dx + dy * dy
			if d < nearest then
				best, nearest = i, d
			end
		end
		owner[index] = best
		at[p.x * 65536 + p.y] = best
	end
	local groups, order = {}, {}
	for index, p in body do
		local o = owner[index]
		if groups[o] == nil then
			groups[o] = {}
			table.insert(order, o)
		end
		table.insert(groups[o], p)
	end
	-- Whether a pixel of its body lies beside one of another piece's, above, below or to a side: along a seam.
	local function edge(p): boolean
		local own = at[p.x * 65536 + p.y]
		for _, around in { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } } do
			local other = at[(p.x + around[1]) * 65536 + p.y + around[2]]
			if other ~= nil and other ~= own then
				return true
			end
		end
		return false
	end
	local pieces = {}
	local most_fade = 0
	for _, o in order do
		local sum_x, sum_y = 0, 0
		for _, p in groups[o] do
			sum_x += p.x
			sum_y += p.y
		end
		local x, y = numbers.round_even(sum_x / #groups[o]), numbers.round_even(sum_y / #groups[o])
		local reach = 0
		-- Its pixels by where each lies from its middle, as it broke away: its colour, whether it lies along a seam, and its own
		-- chance, as the pull request keeps them, for what it shows to be given up to a drop.
		local own = {}
		for _, p in groups[o] do
			reach = math.max(reach, math.sqrt((p.x - x) ^ 2 + (p.y - y) ^ 2))
			own[(p.x - x + 4096) * 8192 + p.y - y + 4096] = { colour = p.colour, edge = edge(p), chance = numbers.chance(p.x, p.y, 3) }
		end
		local ax, ay = x - (death.cx - death.hit_x * death.w * 0.35), y - (death.cy - death.hit_y * death.h * 0.35) - 2
		local length = math.sqrt(ax * ax + ay * ay)
		if length > 0 then
			ax, ay = ax / length, ay / length
		end
		local speed = numbers.between(look, 0.9, 2)
		local piece = {
			owner = o, anchor_x = x, anchor_y = y, x = x, y = y, reach = reach, angle = 0,
			vx = ax * speed + 0.5 * death.hit_x + death.moving_x * 0.5,
			vy = ay * speed + 0.5 * death.hit_y + death.moving_y * 0.5 - numbers.between(look, 0.8, 1.8),
			spin = numbers.between(look, -0.25, 0.25), fade = numbers.between(look, 50, 70), pixels = own,
		}
		most_fade = math.max(most_fade, piece.fade)
		table.insert(pieces, piece)
	end
	death.seeds = seeds
	death.pieces = pieces
	death.body_edges = {}
	for index, p in body do
		death.body_edges[index] = edge(p)
	end
	death.lasts = math.floor(most_fade) + 26
	death.light_colour = if ice then COOL else WARM
end

-- Moves a piece one update on: it falls, the air slows it across, and it lands on the ground, bouncing if it fell fast, and
-- bounces back off a wall.
local function move(look, death, s)
	s.vy += 0.14
	s.vx *= AIR_DRAG
	local lo = s.reach * 0.6
	local nx, ny = s.x + s.vx, s.y + s.vy
	if s.vy > 0 and solid(look, death, nx, ny + lo) and not solid(look, death, s.x, s.y + lo) then
		ny = math.floor(ny + lo) - lo
		while solid(look, death, nx, ny + lo) and ny > s.y - 4 do
			ny -= 1
		end
		if s.vy > 1 then
			s.vy, s.vx, s.spin = s.vy * -0.3, s.vx * 0.55, s.spin * 0.5
		else
			s.vy, s.vx, s.spin = 0, s.vx * 0.75, s.spin * 0.6
		end
	end
	local way = if s.vx > 0 then 1 elseif s.vx < 0 then -1 else 0
	if solid(look, death, nx + way * lo, ny) and not solid(look, death, s.x + way * lo, s.y) then
		nx, s.vx = s.x, s.vx * -0.4
	end
	s.x, s.y = nx, ny
	s.angle += s.spin
end

-- Ice cracks white and throws sparks and frost as it breaks; fire flashes, its seams glow and it throws sparks; then its pieces fly.
function Shatter.step(look, death, a: number): number
	local ice = death.style == "ice_shatter"
	if ice and a < 4 then
		if a == 3 then
			sparks(look, death, "ice_spark", nil, numbers.round_even(8 + 4 * death.size), 1.2, 2.2, 8, 14)
			for _ = 1, numbers.round_even(10 * death.size) do
				local x = death.cx + numbers.between(look, -death.w / 2, death.w / 2)
				local y = death.cy + numbers.between(look, -death.h / 3, death.h / 3)
				throw(look, death, "frost", x, y, numbers.between(look, -0.5, 0.5), numbers.between(look, -0.6, 0.1),
					{ life = numbers.whole(look, 30, 60), wait = numbers.whole(look, 0, 20) })
			end
		end
		return 0.35 + a * 0.1
	end
	if a < 2 then
		return 1
	end
	if a < 4 then
		if a == 2 then
			sparks(look, death, "fire_spark", nil, numbers.round_even(6 + 4 * death.size), 1.4, 2.4, 6, 10)
		end
		return 0.85
	end
	for _, s in death.pieces do
		move(look, death, s)
	end
	return if a < 14 then (1 - (a - 2) / 12) ^ 2 * (if ice then 0.4 else 0.8) else 0
end

-- Carries where each of its points lies to the next drawing, and how many there are, which piece it draws and whether it is ice.
local function carry_seeds(pen, death, owner: number, ice: boolean, breaking: boolean)
	local seeds = death.seeds
	for i = 0, 4 do
		local a, b = seeds[i * 2 + 1], seeds[i * 2 + 2]
		pen:carry("seeds" .. i, if a then a.x else 0, if a then a.y else 0, if b then b.x else 0, if b then b.y else 0)
	end
	pen:carry("kind", #seeds, owner - 1, if ice then 1 else 0, if breaking then 1 else 0)
end

-- A colour in the console's 5-bit colour, as the pull request lays each on its canvas.
local function five(colour: Colour): Colour
	local function channel(c: number): number
		return math.round(math.floor(math.clamp(c, 0, 1) * 31 + 0.5) / 31 * 255) / 255
	end
	return { red = channel(colour.red), green = channel(colour.green), blue = channel(colour.blue) }
end

-- A colour turned a share of the way to another.
local function toward(colour: Colour, to: Colour, share: number): Colour
	return {
		red = colour.red + (to.red - colour.red) * share, green = colour.green + (to.green - colour.green) * share,
		blue = colour.blue + (to.blue - colour.blue) * share,
	}
end

local WHITE: Colour = { red = 248 / 255, green = 248 / 255, blue = 240 / 255 }
local ICE: { Colour } = {
	{ red = 232 / 255, green = 248 / 255, blue = 1 }, { red = 176 / 255, green = 224 / 255, blue = 248 / 255 },
	{ red = 120 / 255, green = 176 / 255, blue = 232 / 255 },
}

-- What it shows now, as the pull request paints it on its canvas, each pixel by its place on the canvas: its body whole before it
-- breaks, cracking; after, each piece where it has flown to, turned, the later over the earlier, each pixel fading out by its own
-- chance and its seams coloured as they cool; the same as its shader draws it (shatter.gdshader).
function Shatter.shown(look, death): { [number]: Colour }
	local a = death.age
	local ice = death.style == "ice_shatter"
	local width, height = death.width, death.height
	local shown: { [number]: Colour } = {}
	local function put(x: number, y: number, colour: Colour)
		if x >= 0 and y >= 0 and x < width and y < height then
			shown[y * width + x] = five(colour)
		end
	end
	if a < 4 then
		for index, p in death.body do
			local colour = p.colour
			if ice then
				if death.body_edges[index] and numbers.chance(p.x, p.y, 1) < a / 3 then
					colour = WHITE
				end
			elseif a < 2 then
				colour = if a == 0 then WHITE else toward(p.colour, { red = 1, green = 1, blue = 1 }, 0.6)
			elseif death.body_edges[index] then
				colour = if a == 2 then FIRE[1] else FIRE[2]
			else
				colour = toward(p.colour, FIRE[2], 0.25)
			end
			put(p.x, p.y, colour)
		end
		return shown
	end
	local e = a - 2
	for _, s in death.pieces do
		local co, si = math.cos(s.angle), math.sin(s.angle)
		local r = math.ceil(s.reach) + 1
		for dy = -r, r do
			for dx = -r, r do
				local q = s.pixels[(numbers.round_even(co * dx + si * dy) + 4096) * 8192 + numbers.round_even(-si * dx + co * dy) + 4096]
				if q ~= nil and not (a > s.fade and q.chance < (a - s.fade) / 25) then
					local colour = q.colour
					if ice then
						if q.edge then
							colour = if (a // 5 + q.chance * 7) % 4 < 1 then WHITE else ICE[1]
						end
						if a > s.fade and q.chance < (a - s.fade) / 25 + 0.15 then
							colour = ICE[3]
						end
					elseif q.edge then
						colour = if e < 3 then FIRE[1] elseif e < 7 then FIRE[2] elseif e < 11 then FIRE[3] elseif e < 15 then FIRE[4]
							elseif e < 19 then FIRE[5] else darkened(q.colour, 0.35)
					elseif e < 6 then
						colour = toward(q.colour, FIRE[2], 0.3 * (1 - e / 6))
					end
					put(numbers.round_even(s.x + dx), numbers.round_even(s.y + dy), colour)
				end
			end
		end
	end
	return shown
end

-- Before it breaks, each of its pictures cracking; after, each piece of each picture where it has flown to.
function Shatter.draw(look, death)
	local a = death.age
	local pen = look:pen("shatter")
	local ice = death.style == "ice_shatter"
	if a < 4 then
		for _, picture in death.pictures do
			carry(pen, death, picture)
			carry_seeds(pen, death, 0, ice, true)
			pen:picture_seen(picture)
		end
		return
	end
	for _, s in death.pieces do
		for _, picture in death.pictures do
			carry(pen, death, picture)
			carry_seeds(pen, death, s.owner, ice, false)
			pen:carry("piece", s.x, s.y, s.angle, s.reach)
			pen:carry("anchor", s.anchor_x, s.anchor_y, s.fade, 0)
			pen:picture_seen(picture)
		end
	end
end

-- ---- Burn away: a burning edge sweeps across it, leaving embers that rise ----

-- The least a burning enemy's ember lasts: past the update its remains leave their drop.
local EMBER_LEAST = 44

-- How much of its speed a rising ember keeps each update.
local EMBER_DRAG = 0.92

local Burn = { pen = "burn" }

function Burn.begin(look, death)
	death.burning = numbers.round_even(12 * (0.7 + 0.3 * death.size))
	death.lines = math.floor(death.w + death.h) + 2
	death.burnt = {}
	death.lasts = death.burning + 6
end

-- How far across the burning sweeps, how far its edge has come by an update, and where the shot went in, on the canvas.
local function sweep(death, a: number): (number, number, number, number)
	local across = math.abs(death.hit_x) * death.w + math.abs(death.hit_y) * death.h
	local front = -3 + a / death.burning * (across + 8)
	return across, front, numbers.round_even(death.cx - death.hit_x * across / 2), numbers.round_even(death.cy - death.hit_y * across / 2)
end

-- Its first update throws sparks back out of where the shot went in; each pixel the edge has burnt past throws an ember, drifting
-- to hang about where its drop will lie, or a wisp of smoke, the first update it is burnt.
function Burn.step(look, death, a: number): number
	local across, front, hit_x, hit_y = sweep(death, a)
	if a == 0 then
		for _ = 1, 5 do
			local speed = numbers.between(look, 0.5, 2)
			throw(look, death, "fire_spark", hit_x, hit_y, -death.hit_x * speed + numbers.between(look, -0.8, 0.8),
				-death.hit_y * speed + numbers.between(look, -1.2, 0.6), { life = 8 })
		end
	end
	local side_x, side_y = -death.hit_y, death.hit_x
	for index, p in death.body do
		local off_x, off_y = p.x - death.cx, p.y - death.cy
		local along = off_x * death.hit_x + off_y * death.hit_y + across / 2
		local line = math.clamp(numbers.round_even(off_x * side_x + off_y * side_y + death.lines / 2), 0, death.lines - 1)
		local d = front + (numbers.chance(line, 1, 11) - 0.5) * 5 - along
		if d > 4.5 and not death.burnt[index] then
			death.burnt[index] = true
			if look:random() < 0.55 then
				local hang_x, hang_y = (numbers.chance(p.x, p.y, 7) - 0.5) * 16, (numbers.chance(p.x, p.y, 8) - 0.7) * 12
				local to_x = (death.cx + death.drop_x + hang_x - p.x - death.shift_x) * (1 - EMBER_DRAG)
				local to_y = (death.cy + death.drop_y + hang_y - p.y - death.shift_y) * (1 - EMBER_DRAG)
				local vx = death.moving_x * 0.5 + numbers.between(look, -0.2, 0.5) + to_x
				local vy = death.moving_y * 0.5 + numbers.between(look, -0.7, -0.2) + to_y
				throw(look, death, "rising_ember", p.x, p.y, vx, vy, { life = numbers.whole(look, EMBER_LEAST, EMBER_LEAST + 25) })
			end
			if look:random() < 0.12 then
				throw(look, death, "rising_smoke", p.x, p.y, numbers.between(look, -0.1, 0.2), -numbers.between(look, 0.3, 0.5), { life = 30 })
			end
		end
	end
	return if a < death.burning + 2 then 0.45 + numbers.chance(a, 2, 5) * 0.15 else 0
end

-- Each of its pictures burning, and the white cross where the shot went in over them for its first three updates.
function Burn.draw(look, death)
	local a = death.age
	if a > death.lasts then
		return
	end
	local pen = look:pen("burn")
	local across, front, hit_x, hit_y = sweep(death, a)
	local function each(picture, decor: number)
		carry(pen, death, picture)
		pen:carry("hit", death.hit_x, death.hit_y, across, front)
		pen:carry("burn", death.lines, decor, hit_x, hit_y)
		pen:picture_seen(picture)
	end
	for _, picture in death.pictures do
		each(picture, 0)
	end
	if a < 3 then
		each(death.pictures[1], 1)
	end
end

-- Each style the look draws, by its name.
local HANDLERS = { burst = Burst, phase_out = Phase, shatter = Shatter, ice_shatter = Shatter, burn_away = Burn }

-- Its three most shown colours, brightest first: the four most shown, those shown alike in the order they were first laid,
-- the brightest three of them.
local function shell_of(body: { Pixel }): { Colour }
	local counts, colours, keys = {}, {}, {}
	for _, pixel in body do
		local c = pixel.colour
		local key = math.round(c.red * 255) * 65536 + math.round(c.green * 255) * 256 + math.round(c.blue * 255)
		if counts[key] == nil then
			counts[key] = 0
			colours[key] = c
			table.insert(keys, key)
		end
		counts[key] += 1
	end
	local most = most_first(keys, function(key)
		return counts[key]
	end)
	local four = {}
	for at = 1, math.min(4, #most) do
		four[at] = colours[most[at]]
	end
	local bright = most_first(four, function(c: Colour)
		return c.red + c.green + c.blue
	end)
	local shell = {}
	for at = 1, math.min(3, #bright) do
		shell[at] = bright[at]
	end
	return shell
end

-- How many deaths the look has begun, each one's tag the count as it began.
local begun = 0

-- The death of an enemy told dying at a place, as the look kept it moving, begun now; none where its style is not one the look
-- draws, or it showed no pixels as it died.
function Deaths.begin(look, x: number, y: number, facts, moving_x: number, moving_y: number, player_x: number, player_y: number)
	local style = style_of(facts.definition, facts.frozen)
	local handler = HANDLERS[style]
	if handler == nil then
		return nil
	end

	-- Its pixels as they showed, a later picture's over an earlier's, each where it was first laid.
	local order, at = {}, {}
	for _, picture in facts.pictures do
		for _, pixel in picture:pixels() do
			local key = pixel.x * 65536 + pixel.y
			if at[key] == nil then
				table.insert(order, key)
			end
			at[key] = pixel
		end
	end
	if #order == 0 then
		return nil
	end
	local left, top, right, bottom = math.huge, math.huge, -math.huge, -math.huge
	for _, key in order do
		local pixel = at[key]
		left, top = math.min(left, pixel.x), math.min(top, pixel.y)
		right, bottom = math.max(right, pixel.x), math.max(bottom, pixel.y)
	end
	local width, height = right - left + 1, bottom - top + 1
	local middle_x, middle_y = left + width // 2, top + height // 2
	local margin = MARGINS[style]
	local canvas_width, canvas_height = width + margin * 2, height + margin * 2
	local corner_x, corner_y = middle_x - canvas_width // 2, middle_y - canvas_height // 2
	local body: { Pixel } = {}
	for _, key in order do
		local pixel = at[key]
		table.insert(body, { x = pixel.x - corner_x, y = pixel.y - corner_y, colour = pixel.colour })
	end

	-- The way the hit that killed it went: the way it travelled; for one going no way, from whoever dealt it to the enemy; from
	-- the player where nothing dealt it.
	local hit_x, hit_y = 1, 0
	local hit = facts.hit
	if hit ~= nil and (hit.way_x ~= 0 or hit.way_y ~= 0) then
		hit_x, hit_y = hit.way_x, hit.way_y
	elseif hit ~= nil and hit.by_x ~= nil then
		hit_x, hit_y = math.floor(x) - math.floor(hit.by_x), math.floor(y) - math.floor(hit.by_y)
	else
		hit_x, hit_y = math.floor(x) - math.floor(player_x), math.floor(y) - math.floor(player_y)
	end
	local length = math.sqrt(hit_x * hit_x + hit_y * hit_y)
	if length == 0 then
		hit_x, hit_y = 1, 0
	else
		hit_x, hit_y = hit_x / length, hit_y / length
	end

	local x0, y0 = left - corner_x, top - corner_y
	local size = math.clamp(math.max(width, height) / 16, 0.6, 2)
	moving_x, moving_y = limited(moving_x, moving_y, 3)
	begun += 1
	local death = {
		style = style, handler = handler, began = look:updates(), age = -1, lasts = 0, pictures = facts.pictures,
		-- The tag what it throws is thrown with, the enemy it is the death of, and whether it has given up what was left of it.
		tag = "death" .. begun, enemy = facts.enemy, given = false,
		middle_x = middle_x, middle_y = middle_y, corner_x = corner_x, corner_y = corner_y, width = canvas_width, height = canvas_height,
		body = body, x0 = x0, y0 = y0, w = width, h = height, cx = x0 + width / 2, cy = y0 + height / 2, size = size,
		shell = shell_of(body), hit_x = hit_x, hit_y = hit_y, moving_x = moving_x, moving_y = moving_y, shift_x = 0, shift_y = 0,
		light = 0, light_colour = WARM, light_reach = REACHES[style] * size,
		-- Where its drop will lie, from its middle on the canvas: where it died.
		drop_x = math.floor(x) - middle_x, drop_y = math.floor(y) - middle_y,
		-- The rectangle about its pixels where the cartridge's scattered explosions and smoke are not shown.
		area = { x = left - 8, y = top - 8, width = width + 16, height = height + 16 },
	}
	handler.begin(look, death)
	return death
end

-- Steps a death through each update since it was last stepped.
local function advance(look, death)
	local age = look:updates() - death.began
	while death.age < age do
		death.age += 1
		death.shift_x, death.shift_y = shift_at(death, death.age)
		death.light = death.handler.step(look, death, death.age)
	end
end

-- Draws a death as it is now, stepping it through each update since it was last drawn; false once all of it is done, or it has
-- given up what was left of it.
function Deaths.show(look, death): boolean
	if death.given then
		return false
	end
	advance(look, death)
	if death.age > death.lasts then
		return false
	end
	death.handler.draw(look, death)
	local colour = death.light_colour
	look:pen(death.handler.pen):light(death.middle_x + death.shift_x, death.middle_y + death.shift_y, death.light_reach,
		math.clamp(death.light, 0, 1) * STRONGEST, colour.red, colour.green, colour.blue, { shadows = true, air = true })
	return true
end

-- The longest a death waits on, once all of it is shown, for what it threw to be gone: a drop may yet be formed of it.
local STILL_THROWN = 80

-- Gives up what is left of a death to a drop its remains left, as the pull request's EnemyDeath does: every pixel it shows now,
-- in the order its canvas holds them, row by row, and then every bit it threw still lying or flying, taken back from the look's
-- bits, each where it lies in the room and its colour and how much of it is drawn; it shows nothing more. None once it is done:
-- given up already, or all of it shown and what it threw gone, or that long past. Every style but shattering has shown all of it
-- before any remains leave their drop, 30 updates at the soonest, and so only shattering paints any pixel by then.
function Deaths.give_up(look, death): { { x: number, y: number, colour: Colour, alpha: number } }
	if death.given then
		return {}
	end
	advance(look, death)
	death.given = true
	local left = {}
	if death.age > death.lasts + STILL_THROWN then
		return left
	end
	if death.age <= death.lasts and death.handler.shown ~= nil then
		local shown = death.handler.shown(look, death)
		local places = {}
		for place in shown do
			table.insert(places, place)
		end
		table.sort(places)
		local corner_x, corner_y = death.corner_x + death.shift_x, death.corner_y + death.shift_y
		for _, place in places do
			table.insert(left, { x = corner_x + place % death.width, y = corner_y + place // death.width, colour = shown[place], alpha = 1 })
		end
	end
	for _, bit in look:take_back(death.tag) do
		table.insert(left, { x = bit.x, y = bit.y, colour = bit.colour, alpha = bit.alpha })
	end
	return left
end

return Deaths
