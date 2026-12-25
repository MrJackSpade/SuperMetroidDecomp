--!strict
-- Blasts: Samus's weapons' blasts drawn anew, as benwolfram's pull request #5267 draws them with EXPLOSIONS set to ENHANCED
-- (its FireBurst, EnergyBurst and DrawnBlast), in place of the cartridge's pictures. A missile's burst, a super missile's and
-- her bomb's are fire: fireballs of drawn frames that flash white-hot, roll upward and burn down into smoke, plumes of smoke
-- drifting up behind them, and sparks, hot chips, embers, wisps of smoke and chips of the ground about it thrown out. Each
-- beam's burst, a shot's spark on what it cannot hurt, and what an eye door's eye spits bursting is energy: a glint flashing white for an update, then a ring in the
-- beam's own colour widening and thinning about a core that shrinks away, and sparks of its colour flying out. Each lights the
-- room about it, its shadows cast by the room's blocks, steadied by SOFT FLASHES as every look's light is. A blast begins as
-- the game first shows its picture, which it draws in place of, stays where it last showed, and plays out after the picture
-- is gone until it is done. Its frames are drawn from the pictures the mod carries, baked by its tool (Tools/bake-blasts.cs)
-- from the pull request's own; its bits are thrown as the pull request throws them, and the engine moves them. An enemy's
-- death is drawn anew from its own pixels in place of its remains' (deaths.luau), from where the look kept it moving as it
-- stepped; and what an enemy leaves to be taken is drawn going (drops.luau), one a death drawn anew left forming of what was
-- left of the death (forming.luau).
local sheets = require("looks/blasts/sheets.luau")
local numbers = require("looks/blasts/numbers.luau")
local deaths = require("looks/blasts/deaths.luau")
local drops = require("looks/blasts/drops.luau")

local Blasts = {}

type Colour = { red: number, green: number, blue: number }

-- How a fiery blast is made, as the pull request's recipes have it: the kind of its fireballs, each laid at a place and
-- flying apart at a speed, how many plumes of smoke and from which update, how far they spread, how many of each bit it
-- throws, how far about it the ground gives chips, its canvas's size, its light's reach, and for how many updates it flashes.
type Recipe = {
	ball: string,
	balls: { { number } },
	flying: { { number } },
	plumes: number,
	plumes_from: number,
	spread: number,
	chips: number,
	sparks: number,
	floating: number,
	drifting: number,
	wisps: number,
	rock_chips: number,
	rock_reach: number,
	width: number,
	height: number,
	light_reach: number,
	flash: number,
}

-- Samus's missile's burst.
local MISSILE: Recipe = {
	ball = "fireball", balls = { { 0, 0 } }, flying = { { 0, 0 } }, plumes = 2, plumes_from = 10, spread = 1,
	chips = 8, sparks = 7, floating = 5, drifting = 6, wisps = 4, rock_chips = 6, rock_reach = 8,
	width = 128, height = 112, light_reach = 52, flash = 1,
}

-- Samus's super missile's burst: bigger and longer.
local SUPER_MISSILE: Recipe = {
	ball = "big", balls = { { 0, 0 } }, flying = { { 0, 0 } }, plumes = 3, plumes_from = 10, spread = 1.4,
	chips = 14, sparks = 12, floating = 10, drifting = 10, wisps = 7, rock_chips = 10, rock_reach = 12,
	width = 176, height = 160, light_reach = 100, flash = 2,
}

-- Samus's bomb: a small fireball low on the ground, chips of the floor, no plume.
local BOMB: Recipe = {
	ball = "small", balls = { { 0, 0 } }, flying = { { 0, 0 } }, plumes = 0, plumes_from = 8, spread = 0.8,
	chips = 3, sparks = 6, floating = 2, drifting = 4, wisps = 2, rock_chips = 4, rock_reach = 8,
	width = 96, height = 96, light_reach = 40, flash = 1,
}

-- A small explosion: a small enemy's death, a thing giving way, an explosion in a scene. One small fireball and a plume.
local SMALL: Recipe = {
	ball = "small", balls = { { 0, 0 } }, flying = { { 0, 0 } }, plumes = 1, plumes_from = 8, spread = 0.8,
	chips = 3, sparks = 5, floating = 3, drifting = 3, wisps = 2, rock_chips = 0, rock_reach = 0,
	width = 96, height = 96, light_reach = 36, flash = 1,
}

-- An enemy's usual death where it is not drawn from its own pixels: a fireball and two plumes, no chips of rock.
local DEATH: Recipe = {
	ball = "fireball", balls = { { 0, 0 } }, flying = { { 0, 0 } }, plumes = 2, plumes_from = 10, spread = 1,
	chips = 4, sparks = 7, floating = 5, drifting = 6, wisps = 4, rock_chips = 0, rock_reach = 8,
	width = 128, height = 112, light_reach = 52, flash = 1,
}

-- A cluster of fireballs bursting apart into four that fly outward: an enemy killed by Samus's touch.
local CLUSTER: Recipe = {
	ball = "small", balls = { { -2, -2 }, { 2, -2 }, { -2, 2 }, { 2, 2 } }, flying = { { -0.9, -0.8 }, { 0.9, -0.8 }, { -0.9, 0.7 }, { 0.9, 0.7 } },
	plumes = 1, plumes_from = 8, spread = 0.8, chips = 3, sparks = 8, floating = 4, drifting = 6, wisps = 3, rock_chips = 0, rock_reach = 0,
	width = 128, height = 112, light_reach = 52, flash = 1,
}

-- A puff of hot smoke a big death scatters, or a scene's dust: it rises, swells and cools from white-hot to nothing.
local PUFF: Recipe = {
	ball = "smoke", balls = {}, flying = {}, plumes = 1, plumes_from = 0, spread = 0,
	chips = 0, sparks = 0, floating = 2, drifting = 0, wisps = 2, rock_chips = 0, rock_reach = 0,
	width = 64, height = 80, light_reach = 16, flash = 0,
}

-- The fire an enemy's remains are drawn in where its death is not drawn from its own pixels, by the file of its death; none
-- where they show no picture of their own.
local REMAINS: { [string]: Recipe } = {
	["effects/enemy_death_small.json"] = SMALL, ["effects/enemy_death_normal.json"] = DEATH, ["effects/enemy_death_samus_contact.json"] = CLUSTER,
}

-- How long a death drawn anew keeps the cartridge's scattered explosions and smoke about it from being drawn, in updates: a big
-- death scatters them for 41 updates, each lasting up to 20 more.
local SCATTERS_HIDDEN = 64

-- The colour of a fiery blast's light.
local FIRE_LIGHT: Colour = { red = 1, green = 0.7, blue = 0.43 }

-- How strong a blast's light is at its strongest, as strong as the game's own lights are.
local STRONGEST = 1.6

-- How many updates a burst of energy lasts, how many pixels square its frames are, how long its sparks fly, and how far its
-- light reaches, for a shot's spark on what it cannot hurt and for a beam's burst.
local ENERGY_LASTS, ENERGY_SIZE, ENERGY_SPARKS_LAST = 12, 32, 14
local SPARK_REACH, BURST_REACH = 16, 24

-- One drawn sheet laid in a fiery blast: its kind, which of the kind's shapes, where it starts from the blast's middle, when,
-- how it drifts, and whether it is mirrored.
type Laid = { kind: string, shape: number, x: number, y: number, born: number, vx: number, vy: number, mirrored: boolean }

-- A blast begun: the update of the look clock it began on, where its middle last showed, and either its fire (its recipe,
-- what is laid in it, how many of those are fireballs, how many pixels its fireballs burn at most, how long it lasts) or its
-- energy (its colour, and whether it is a shot's small spark); and whether its bits are still to be thrown.
type Blast = {
	began: number,
	x: number,
	y: number,
	fire: Recipe?,
	laid: { Laid },
	balls: number,
	most_fire: number,
	lasts: number,
	colour: Colour,
	small: boolean,
	to_throw: boolean,
}

local between, whole, round_even, half, times32, flicker =
	numbers.between, numbers.whole, numbers.round_even, numbers.half, numbers.times32, numbers.flicker

-- How light a colour looks.
local function luminance(colour: Colour): number
	return 0.2126 * colour.red + 0.7152 * colour.green + 0.0722 * colour.blue
end

-- Which frame of a kind's shape shows so many updates into it, counted from one; nil before it starts or once it is done.
local function frame_at(holds: { number }, age: number): number?
	if age < 0 then
		return nil
	end
	local left = age
	for at, hold in holds do
		if left < hold then
			return at
		end
		left -= hold
	end
	return nil
end

-- How many updates a kind's shape is held in all, and how many of its pixels burn in its hottest frame.
local function lasts_of(kind: string): number
	local total = 0
	for _, hold in sheets[kind].holds do
		total += hold
	end
	return total
end

local function most_fire_of(kind: string, shape: number): number
	local most = 0
	for _, fire in sheets[kind].fire[shape + 1] do
		most = math.max(most, fire)
	end
	return most
end

-- The look's own state: the blasts drawn and still playing, in the order they began, and the blast begun for each thing the
-- game shows, kept while the thing is, so that its picture never begins another; each enemy where it stood as the look last
-- stepped and how far it had moved an update, by its handle; the deaths told whose remains are yet to be drawn, by where they
-- lie; the deaths drawn anew and still playing; what was settled for each enemy's remains as they were first drawn; and the
-- death drawn anew of each enemy, by its handle, kept until the drop its remains leave is told.
local function begin(look)
	if look.blasts == nil then
		look.blasts = {}
		look.begun = setmetatable({}, { __mode = "k" })
		look.kept = {}
		look.told = {}
		look.frames = 0
		look.deaths = {}
		look.remains = setmetatable({}, { __mode = "k" })
		look.hidden = {}
		look.death_of = setmetatable({}, { __mode = "k" })
	end
end

-- A fiery blast of a recipe, at a place, its shapes and bits chosen by the look's chance, as the pull request makes one.
local function fire_of(look, recipe: Recipe, x: number, y: number): Blast
	local laid: { Laid } = {}
	for i, at in recipe.balls do
		local flying = recipe.flying[i]
		table.insert(laid, { kind = recipe.ball, shape = look:random_below(3), x = at[1], y = at[2], born = 0, vx = flying[1], vy = flying[2],
			mirrored = look:random() < 0.5 })
	end
	local spread = recipe.spread
	for i = 0, recipe.plumes - 1 do
		table.insert(laid, {
			kind = "smoke", shape = look:random_below(3), x = between(look, -8, 8) * spread, y = between(look, -6, 8) * math.max(spread, 0.5),
			born = recipe.plumes_from + i * 3, vx = between(look, -0.12, 0.12), vy = -between(look, 0.1, 0.25), mirrored = look:random() < 0.5,
		})
	end
	local balls = #recipe.balls
	local most_fire = 0
	for i = 1, math.max(1, balls) do
		most_fire += most_fire_of(laid[i].kind, laid[i].shape)
	end
	local lasts = 0
	for _, sheet in laid do
		lasts = math.max(lasts, sheet.born + lasts_of(sheet.kind))
	end
	return {
		began = look:updates(), x = x, y = y, fire = recipe, laid = laid, balls = balls, most_fire = math.max(1, most_fire), lasts = lasts + 2,
		colour = FIRE_LIGHT, small = false, to_throw = true,
	}
end

-- The colour of a picture's most coloured pixel among its colours: a burst's colour, which its first picture shows.
local function most_coloured(colours: { Colour }): Colour
	local coloured: Colour = { red = 1, green = 1, blue = 1 }
	local most = -1
	for _, colour in colours do
		-- How vivid it is: its saturation times its value, which is its brightest channel less its darkest.
		local vividness = math.max(colour.red, colour.green, colour.blue) - math.min(colour.red, colour.green, colour.blue)
		if vividness > most then
			most, coloured = vividness, colour
		end
	end
	return coloured
end

-- A burst of energy at a place in a colour, small for a shot's spark on what it cannot hurt.
local function energy_of(look, colour: Colour, small: boolean, x: number, y: number): Blast
	return {
		began = look:updates(), x = x, y = y, fire = nil, laid = {}, balls = 0, most_fire = 1, lasts = ENERGY_LASTS,
		colour = colour, small = small, to_throw = true,
	}
end

-- The brighter half of the colours of the ground about a place, as the pull request reads them: up to eight pixels' colours,
-- from points spread over the square in a fixed scatter, the lightest first; none where nothing about it is solid.
local function rock_about(look, x: number, y: number, reach: number): { Colour }
	if reach <= 0 then
		return {}
	end
	local room = look:room()
	local left, top, size = x - reach, y - reach, reach * 2
	local solid = false
	for down = top, top + size - 1 do
		for across = left, left + size - 1 do
			if room:solid_at(across, down) then
				solid = true
				break
			end
		end
		if solid then
			break
		end
	end
	if not solid then
		return {}
	end
	local colours: { Colour } = {}
	for i = 0, 8 * 3 - 1 do
		if #colours >= 8 then
			break
		end
		local across = left + times32(i, 2654435761) % size
		local down = top + (i * 40503 + 7) % 4294967296 % size
		if across >= 0 and down >= 0 then
			local colour = room:colour_at(across, down)
			if colour ~= nil then
				table.insert(colours, colour)
			end
		end
	end
	-- The lightest first, those alike in the order they were read.
	local order = {}
	for i = 1, #colours do
		order[i] = i
	end
	table.sort(order, function(a, b)
		local la, lb = luminance(colours[a]), luminance(colours[b])
		if la ~= lb then
			return la > lb
		end
		return a < b
	end)
	local lightest: { Colour } = {}
	for i = 1, math.floor((#colours + 1) / 2) do
		lightest[i] = colours[order[i]]
	end
	return lightest
end

-- A colour darkened by a share of the way to black.
local function darkened(colour: Colour, share: number): Colour
	return { red = colour.red * (1 - share), green = colour.green * (1 - share), blue = colour.blue * (1 - share) }
end

-- Throws what a fiery blast throws as it is first shown, from its middle, a pixel at a time along their way: its hot chips,
-- sparks, floating and drifting embers, wisps of smoke, and chips of the ground about it.
local function throw_fire(look, blast: Blast, recipe: Recipe)
	local x, y = math.floor(blast.x), math.floor(blast.y)
	local spread = recipe.spread
	local big = recipe.ball == "big"
	for _ = 1, recipe.chips do
		local from_y = between(look, -3, 3)
		look:throw("chip", x, y + from_y, between(look, -2.2, 2.2), between(look, -2.8, -0.4),
			{ life = whole(look, 60, 90), size = if look:random() < 0.4 then 2 else 1, wait = 1 })
	end
	for _ = 1, recipe.sparks do
		local angle = between(look, 0, math.pi * 2)
		local speed = between(look, 2.2, 3.4) * (if big then 1.3 else 1)
		look:throw("spark", x, y, math.cos(angle) * speed, math.sin(angle) * speed, { life = whole(look, 12, 18), size = 1, wait = 1 })
	end
	for _ = 1, recipe.floating do
		local from_x, from_y = between(look, -6, 6) * spread, between(look, -8, 8) * spread
		look:throw("floating_ember", x + from_x, y + from_y, between(look, -0.5, 0.5), between(look, -1.2, -0.2),
			{ life = whole(look, 26, 40), size = 1, wait = whole(look, 4, 20) })
	end
	for _ = 1, recipe.drifting do
		local speed_x, speed_y = between(look, -1.4, 1.4) * spread, between(look, -1.8, 0) * spread
		look:throw("drifting_ember", x, y, speed_x, speed_y,
			{ life = whole(look, 50, 90), size = 1, wait = whole(look, 1, 8), sway = between(look, 0.5, 1.5) })
	end
	for _ = 1, recipe.wisps do
		local from_x, from_y = between(look, -8, 8) * spread, between(look, -6, 4) * spread
		look:throw("wisp", x + from_x, y + from_y, between(look, -0.2, 0.2), -between(look, 0.3, 0.6),
			{ life = whole(look, 30, 50), size = 2, wait = whole(look, recipe.plumes_from, recipe.plumes_from + 14) })
	end
	local rock = rock_about(look, x, y, recipe.rock_reach)
	if #rock > 0 then
		for i = 0, recipe.rock_chips - 1 do
			local colour = rock[i % #rock + 1]
			look:throw("rock_chip", x, y, between(look, -2, 2), between(look, -2.6, -0.6),
				{ colours = { colour, darkened(colour, 0.3) }, life = whole(look, 40, 64), size = if i % 3 == 0 then 2 else 1, wait = 1 })
		end
	end
end

-- Throws the sparks of a burst of energy as it is first shown, from its middle: white, cooling to its colour's darkest.
local function throw_energy(look, blast: Blast)
	local x, y = math.floor(blast.x), math.floor(blast.y)
	local own = blast.colour
	local colours = { { red = 1, green = 1, blue = 1 }, own, darkened(own, 0.3), darkened(own, 0.55) }
	for _ = 1, if blast.small then 3 else 6 do
		look:throw("energy_spark", x, y, between(look, -2.2, 2.2), between(look, -2.9, -0.5), { colours = colours, life = ENERGY_SPARKS_LAST, wait = 1 })
	end
end

-- Draws a fiery blast so many updates in: every sheet laid in it at its frame then, its smoke first and its fireballs over
-- it, within its canvas, and its light as strong as what burns, a flash at first, flickering.
local function show_fire(look, blast: Blast, recipe: Recipe, age: number)
	local pen = look:pen("fire")
	local x, y = math.floor(blast.x), math.floor(blast.y)
	local left, top = x - half(recipe.width), y - half(recipe.height)
	local right, bottom = left + recipe.width, top + recipe.height
	local fire = 0
	for i = #blast.laid, 1, -1 do
		local laid = blast.laid[i]
		local sheet = sheets[laid.kind]
		local frame = frame_at(sheet.holds, age - laid.born)
		if frame ~= nil then
			if i <= math.max(1, blast.balls) then
				fire += sheet.fire[laid.shape + 1][frame]
			end
			local size = sheet.size
			local drawn_x = x + round_even(laid.x + laid.vx * (age - laid.born)) - half(size)
			local drawn_y = y + round_even(laid.y + laid.vy * (age - laid.born)) - half(size) - math.floor(sheet.rise / 2)
			-- Within its canvas: what lies past it is not drawn.
			local from_x = math.max(drawn_x, left)
			local from_y = math.max(drawn_y, top)
			local to_x = math.min(drawn_x + size, right)
			local to_y = math.min(drawn_y + size, bottom)
			if to_x > from_x and to_y > from_y then
				local row = laid.shape * 2 + (if laid.mirrored then 1 else 0)
				pen:picture_part("looks/blasts/" .. laid.kind .. ".png", from_x, from_y,
					(frame - 1) * size + from_x - drawn_x, row * size + from_y - drawn_y, to_x - from_x, to_y - from_y)
			end
		end
	end
	local wanted = math.min(STRONGEST, (1.2 * fire / blast.most_fire + (if age < recipe.flash then 1.3 else 0)) * (0.88 + flicker(age) * 0.24))
	pen:light(x, y, recipe.light_reach, math.clamp(wanted / STRONGEST, 0, 1) * STRONGEST, FIRE_LIGHT.red, FIRE_LIGHT.green, FIRE_LIGHT.blue,
		{ shadows = true, air = true })
end

-- Draws a burst of energy so many updates in, its frame in its colour, and its light in its colour turned a little toward white.
local function show_energy(look, blast: Blast, age: number)
	local pen = look:pen("energy")
	local x, y = math.floor(blast.x), math.floor(blast.y)
	local own = blast.colour
	if age <= ENERGY_LASTS then
		pen:tint(own.red, own.green, own.blue, 1)
		pen:picture_part("looks/blasts/energy.png", x - ENERGY_SIZE / 2, y - ENERGY_SIZE / 2, age * ENERGY_SIZE,
			if look:shows("soft_flashes") then ENERGY_SIZE else 0, ENERGY_SIZE, ENERGY_SIZE)
	end
	local share = if age == 0 then 1 else math.max(0, 0.7 * (1 - age / ENERGY_LASTS))
	pen:light(x, y, if blast.small then SPARK_REACH else BURST_REACH, share * STRONGEST,
		own.red + (1 - own.red) * 0.3, own.green + (1 - own.green) * 0.3, own.blue + (1 - own.blue) * 0.3, { shadows = true, air = true })
end

-- Draws a blast as it is now, throwing its bits as it is first shown.
local function show(look, blast: Blast)
	local age = look:updates() - blast.began
	local recipe = blast.fire
	if blast.to_throw then
		blast.to_throw = false
		if recipe ~= nil then
			throw_fire(look, blast, recipe)
		else
			throw_energy(look, blast)
		end
	end
	if recipe ~= nil then
		show_fire(look, blast, recipe, age)
	else
		show_energy(look, blast, age)
	end
end

-- A thing the game shows a blast's picture of, and where its blast is now: begun the first time it is asked to draw it, and drawn
-- at once; after that, where it is now is kept for the blast to be drawn at.
local function blast_at(look, thing, x: number, y: number, make: (number, number) -> Blast)
	begin(look)
	local blast = look.begun[thing]
	if blast ~= nil then
		blast.x, blast.y = x, y
		return
	end
	blast = make(x, y)
	look.begun[thing] = blast
	table.insert(look.blasts, blast)
	show(look, blast)
end

-- The same, its blast where its picture's middle lies.
local function blast_of(look, thing, make: (number, number) -> Blast)
	local x, y = thing:middle()
	blast_at(look, thing, x, y, make)
end

-- A frame begins: each blast still playing is drawn, where its picture last showed, and each one done is let go of; and so each
-- death drawn anew. A death told whose remains were not drawn in the frame it was told in is forgotten.
function Blasts.draw(self)
	begin(self)
	self:pen("fire"):set("steady", if self:shows("soft_flashes") then 1 else 0)
	local playing = {}
	for _, blast in self.blasts do
		if self:updates() - blast.began <= blast.lasts then
			show(self, blast)
			table.insert(playing, blast)
		end
	end
	self.blasts = playing
	local dying = {}
	for _, death in self.deaths do
		if deaths.show(self, death) then
			table.insert(dying, death)
		end
	end
	self.deaths = dying
	local hidden = {}
	for _, area in self.hidden do
		if area.ends >= self:updates() then
			table.insert(hidden, area)
		end
	end
	self.hidden = hidden
	self.frames += 1
	for key, told in self.told do
		if told.frame < self.frames - 1 then
			self.told[key] = nil
		end
	end
	drops.draw(self)
end

-- An update of play: where each enemy stands is kept, and how far it moved since the last, by the handle the room hands for it,
-- as the pull request measured its speed, in whole pixels.
function Blasts.step(self)
	begin(self)
	local kept = {}
	for _, enemy in self:room():enemies() do
		local x, y = enemy:position()
		x, y = math.floor(x), math.floor(y)
		local was = self.kept[enemy]
		kept[enemy] = { x = x, y = y, moving_x = if was then x - was.x else 0, moving_y = if was then y - was.y else 0 }
	end
	self.kept = kept
end

-- Where a thing lies, as the game tells it: the same for an enemy as it dies and for the remains it leaves there.
local function place_of(x: number, y: number): string
	return x .. "," .. y
end

-- An enemy died: one that leaves remains is kept until its remains are first drawn, with where the look kept it as it stepped,
-- none where it never saw it.
function Blasts.on_enemy_died(self, x, y, death)
	begin(self)
	if death.death == "" then
		return
	end
	self.told[place_of(x, y)] = { facts = death, kept = self.kept[death.enemy], frame = self.frames }
end

-- An enemy's remains, as they are drawn: their death is drawn anew from the first frame it has been told in, where the look saw
-- the enemy and the game shows the death no other way, and the cartridge's scattered explosions and smoke about it are kept from
-- being drawn; where it is not drawn anew, the remains' own picture is drawn in fire, as the pull request draws a blast, by the
-- file of their death; the game's own are drawn where it shows the death crumbling to dust. Remains drawn before their death is
-- told, as where something outside the update killed the enemy, are drawn as the game's until it is.
--
-- The same explosion may also be left as an effect, which is no enemy's remains and has no death told of it, as each of Mother
-- Brain's Zebetites leaves one where it falls: it is drawn in fire by its file, where its picture is.
local function remains_of(look, remains, file: string)
	begin(look)
	if remains.crumbles == nil then
		local recipe = REMAINS[file]
		if recipe == nil then
			look:draw_base()
		else
			blast_of(look, remains, function(x, y)
				return fire_of(look, recipe, x, y)
			end)
		end
		return
	end
	local settled = look.remains[remains]
	if settled == nil then
		local x, y = remains:position()
		local key = place_of(x, y)
		local told = look.told[key]
		if told == nil and not remains:crumbles() then
			look:draw_base()
			return
		end
		look.told[key] = nil
		settled = {}
		look.remains[remains] = settled
		if remains:crumbles() then
			settled.crumbles = true
		else
			local death = nil
			if told.kept ~= nil then
				local player_x, player_y = look:room():player():position()
				death = deaths.begin(look, x, y, told.facts, told.kept.moving_x, told.kept.moving_y, player_x, player_y)
			end
			if death ~= nil then
				table.insert(look.deaths, death)
				look.death_of[death.enemy] = death
				settled.death = death
				local area = death.area
				local left, top = math.min(area.x, math.floor(x) - 24), math.min(area.y, math.floor(y) - 24)
				local right = math.max(area.x + area.width, math.floor(x) + 24)
				local bottom = math.max(area.y + area.height, math.floor(y) + 24)
				table.insert(look.hidden, { x = left, y = top, right = right, bottom = bottom, ends = look:updates() + SCATTERS_HIDDEN })
				deaths.show(look, death)
			end
		end
	end
	if settled.crumbles then
		look:draw_base()
	elseif settled.death == nil then
		local recipe = REMAINS[file]
		if recipe == nil then
			look:draw_base()
		else
			-- Where they lie, not at their picture's middle, which moves as what they show flies apart.
			local x, y = remains:position()
			blast_at(look, remains, x, y, function(at_x, at_y)
				return fire_of(look, recipe, at_x, at_y)
			end)
		end
	end
end

function Blasts.draw_enemy_death_small(self, remains)
	remains_of(self, remains, "effects/enemy_death_small.json")
end

function Blasts.draw_enemy_death_normal(self, remains)
	remains_of(self, remains, "effects/enemy_death_normal.json")
end

function Blasts.draw_enemy_death_samus_contact(self, remains)
	remains_of(self, remains, "effects/enemy_death_samus_contact.json")
end

function Blasts.draw_enemy_death_big(self, remains)
	remains_of(self, remains, "effects/enemy_death_big.json")
end

function Blasts.draw_enemy_death_fake_kraid(self, remains)
	remains_of(self, remains, "effects/enemy_death_fake_kraid.json")
end

-- Whether an effect beginning at a place lies where a death drawn anew keeps the cartridge's scattered explosions and smoke from
-- being drawn, as it does for so many updates after it began.
local function hidden_at(look, x: number, y: number): boolean
	local now = look:updates()
	for _, area in look.hidden do
		if area.ends >= now and x >= area.x and x < area.right and y >= area.y and y < area.bottom then
			return true
		end
	end
	return false
end

-- An effect the cartridge plays as a small explosion or a puff of smoke, drawn in fire as the pull request draws it, or nothing
-- where a big death drawn anew scattered it, as the pull request keeps those from being drawn.
local function scattered(look, effect, recipe: Recipe, hides: boolean)
	begin(look)
	if look.begun[effect] == nil and look.remains[effect] == nil and hides then
		local x, y = effect:middle()
		if hidden_at(look, x, y) then
			look.remains[effect] = { hidden = true }
		end
	end
	if look.remains[effect] ~= nil then
		return
	end
	blast_of(look, effect, function(x, y)
		return fire_of(look, recipe, x, y)
	end)
end

-- A small explosion, in a small fire.
function Blasts.draw_small_explosion(self, effect)
	scattered(self, effect, SMALL, true)
end

-- A puff of smoke, in hot smoke rising.
function Blasts.draw_smoke(self, effect)
	scattered(self, effect, PUFF, true)
end

-- A small explosion of dust and fire in a scene, in a small fire.
function Blasts.draw_dust_small_explosion(self, effect)
	scattered(self, effect, SMALL, false)
end

-- A cloud of dust and fire in a scene, in hot smoke rising.
function Blasts.draw_dust_smoke(self, effect)
	scattered(self, effect, PUFF, false)
end

-- Samus's missile's burst, in fire.
function Blasts.draw_missile_burst(self, effect)
	blast_of(self, effect, function(x, y)
		return fire_of(self, MISSILE, x, y)
	end)
end

-- Samus's super missile's burst, in bigger fire.
function Blasts.draw_super_missile_burst(self, effect)
	blast_of(self, effect, function(x, y)
		return fire_of(self, SUPER_MISSILE, x, y)
	end)
end

-- Samus's bomb's burst, in a small fire low on the ground.
function Blasts.draw_bomb_burst(self, shot)
	blast_of(self, shot, function(x, y)
		return fire_of(self, BOMB, x, y)
	end)
end

-- A beam's burst, in the beam's own energy: the colour its first picture shows most vividly.
function Blasts.draw_burst(self, effect)
	blast_of(self, effect, function(x, y)
		return energy_of(self, most_coloured(effect:colours()), false, x, y)
	end)
end

-- A shot's spark on what it cannot hurt, in a small burst of the colour its first picture shows most vividly.
function Blasts.draw_dud_shot(self, effect)
	blast_of(self, effect, function(x, y)
		return energy_of(self, most_coloured(effect:colours()), true, x, y)
	end)
end

-- The timelines an eye door's spit plays once it is done flying: as it bursts on the room, and as a shot strikes it; and the step
-- of the one it is spat with from which it is a ball: it is the fifth, as the fourth is counted from the last update of the third,
-- the last of the rings it forms in.
local SPIT_BURSTS, SPIT_SHOT, SPIT_FLIES = "enemies/eye_door_spit/burst.json", "enemies/eye_door_spit/shot.json", 4

-- An eye door's spit: in flight it is the game's; bursting on the room, a burst of its own energy, and struck by a shot, a small
-- fire. Forming, it shows the rings of its burst, and is drawn as one, as the pull request draws every picture of a burst's.
function Blasts.draw_eye_door_spit(self, spit)
	begin(self)
	local plays = spit:timeline()
	if plays == SPIT_SHOT then
		blast_of(self, spit, function(x, y)
			return fire_of(self, SMALL, x, y)
		end)
	elseif plays == SPIT_BURSTS or spit:step() < SPIT_FLIES then
		blast_of(self, spit, function(x, y)
			return energy_of(self, numbers.most_coloured(spit:picture_seen():pixels()), false, x, y)
		end)
	else
		-- Flying, what it burst in as it formed is done with: what it bursts in next is begun anew.
		self.begun[spit] = nil
		self:draw_base()
	end
end

-- A drop left: one an enemy whose death was drawn anew left forms of what is left of the death, as the pull request forms it,
-- of every pixel the death shows now and every bit it threw still lying or flying, which it gives up and shows no more; of
-- nothing, gathering in from about it, where nothing is left.
function Blasts.on_drop_made(self, x, y, made)
	begin(self)
	if made.enemy == nil then
		return
	end
	local death = self.death_of[made.enemy]
	if death == nil then
		return
	end
	self.death_of[made.enemy] = nil
	drops.form(self, made.drop, deaths.give_up(self, death), death.shell)
end

-- A drop lying, drawn as the game draws it but blinking, glowing and outlined in place of its flash; taken or run out, drawn going.
Blasts.draw_pickup = drops.draw_pickup
Blasts.load_spit_in_depth = drops.load_spit_in_depth
Blasts.on_drop_taken = drops.on_drop_taken
Blasts.on_drop_ran_out = drops.on_drop_ran_out

return Blasts
