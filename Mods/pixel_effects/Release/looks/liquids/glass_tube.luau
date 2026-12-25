--!strict
-- Maridia's glass tube as benwolfram's pull request #5266 draws it, in its room, as part of the look of the liquids, which draws
-- the water about it: the crack glowing faintly until the tube bursts, the shards held dark with the lights on, and the flash of
-- the burst, each drawn over what the game draws; the air the tube holds kept out of the water, and as it bursts its pressure
-- wave running out through the water, the water rushing in as a fluid worked out by the look's pass flow, clouded and full of
-- light as it comes, its edge against the air silvered; and what rides it, the glass's chips and powder, the froth and the
-- bubbles the air leaves as, each worked out by a pass of its own, laid out over the room by the pass picture and drawn by the pen
-- tube_pieces. What the burst starts with is the pull request's own chance, baked (tube_start.luau). The look's code hands the
-- passes the updates of the look clock as they are played and the update the tube burst on, and the water's shader the tube's air.
-- The crack is heard running from its first picture, and the water from the burst; the glass shattering is the mod's file in place
-- of the game's sound of it (sounds/red_brinstar), and so is heard with the look not shown too.
local start = require("looks/liquids/tube_start.luau")

local GlassTube = {}

-- The room of the tube, the only one any of this is drawn in.
local ROOM = "rooms/maridia/glass_tunnel.room"

-- The flash as the tube bursts: as strong as the pull request's light (its energy 2.2), dying away to nothing over nine updates,
-- reaching 0.9 of its round light's 128 pixels, pale blue.
local FLASH_STRENGTH = 2.2
local FLASH_UPDATES = 9
local FLASH_REACH = 0.9 * 128
local FLASH_RED, FLASH_GREEN, FLASH_BLUE = 0.8, 0.9, 1.0

-- The tube's inside, in the room's pixels, how far over it the water and air are worked out, and how many columns and rows of
-- it the passes hold, as the pull request has them.
local LEFT, TOP, WIDTH, HEIGHT = 52, 345, 148, 63
local ABOVE = 52
local FLOW_TOP = TOP - ABOVE
local ROWS = HEIGHT + ABOVE

-- When the water has come and the tube's air is let go, in updates after the burst; and by when the last of what rides it is
-- gone: the last bubble, made as the water comes, lives 300 updates at the most.
local CLEAR_BY = 96
local LAST = CLEAR_BY + 304

-- How many updates after the water has come the flow is worked out: as many as one frame may play, so that the frame its last
-- update is played in still works it out.
local FLOW_RESTS = CLEAR_BY + 8

-- The passes the burst is worked out by, and those of them that start from what the pull request's chance drew. They rest until
-- the tube cracks: each sets itself out afresh on the update it bursts, so that nothing it would draw before is ever used, and
-- what they are drawn in is made while the crack spreads, not all at once as it bursts.
local PASSES = { "flow", "chips", "haze", "froth", "bubbles", "picture" }
local STARTED = { "flow", "chips", "haze", "picture" }

-- A pixel of the tube's floor, solid until the tube bursts.
local FLOOR_X, FLOOR_Y = 128, 424

-- The colour of the tube's glass where none of its pixels is drawn, as the pull request has it: 110, 118, 170.
local GLASS = { red = 110 / 255, green = 118 / 255, blue = 170 / 255 }

type Colour = { red: number, green: number, blue: number }

-- Whether the look is shown in the tube's room.
function GlassTube.here(look): boolean
	return look:room():name() == ROOM
end

-- How many updates after the tube is first seen what its burst starts from is worked out: not on the frame the room is entered
-- in, which has the most to do of any, and long before the tube can crack.
local START_AFTER = 30

-- The look's own of the tube, made the first time it is asked for in the tube's room: whether it has seen the tube, and on
-- which update, whether the crack has been heard, the burst, whether the last of it is gone, and what the passes start from.
local function state(look)
	if look.tube == nil then
		look.tube = { seen = false, seen_at = 0, cracked = false, burst = nil, over = false, start = nil }
	end
	return look.tube
end

-- The updates since the tube burst; nil before it does.
local function since_burst(look): number?
	local burst = state(look).burst
	if burst == nil then
		return nil
	end
	return look:updates() - burst.at
end

-- Up to twelve of the colours of the tube's glass as the room draws it, from points scattered over the tube's inside in the pull
-- request's fixed scatter (Terrain.ColoursIn), its clear pixels passed over: the brighter two thirds of them, the brightest first.
local function glass_colours(room): { Colour }
	local found: { Colour } = {}
	local i = 0
	while i < 36 and #found < 12 do
		local x = LEFT + ((i * 2654435761) % 4294967296) % WIDTH
		local y = TOP + ((i * 40503 + 7) % 4294967296) % HEIGHT
		local colour = room:colour_at(x, y)
		if colour ~= nil then
			table.insert(found, colour)
		end
		i += 1
	end
	if #found == 0 then
		return { GLASS }
	end
	local function luminance(c: Colour): number
		return 0.2126 * c.red + 0.7152 * c.green + 0.0722 * c.blue
	end
	-- Brightest first, those as bright kept in the order found, as the pull request's ordering keeps them.
	local order = {}
	for at = 1, #found do
		order[at] = at
	end
	table.sort(order, function(a, b)
		local la, lb = luminance(found[a]), luminance(found[b])
		if la ~= lb then
			return la > lb
		end
		return a < b
	end)
	local kept = {}
	for at = 1, math.max(1, (#found * 2 + 2) // 3) do
		kept[at] = found[order[at]]
	end
	return kept
end

-- A number from 0 to 1 put in two channels of a pixel, for a shader to read back as finely as a 16-bit number.
local function wide(value: number): Colour
	local q = math.clamp(math.round(value * 65535), 0, 65535)
	return { red = (q // 256) / 255, green = (q % 256) / 255, blue = 0 }
end

-- A pixel of a cell left part water: its air, out of a half, and that it is set.
local function left_air(value: number): Colour
	local made = wide(value / 0.5)
	made.blue = 1
	return made
end

-- The picture the burst starts from, 148 pixels by 27: how hard the water is pushed down at each column (row 0); the cells of
-- the floor's three rows left part water (rows 1 to 3) and of each end's four columns over them (rows 4 to 11, a column a row,
-- down it across); and for each chip where it starts, how hard it is thrown and what is added, its colour, how fast its faces
-- turn and from where, how long it lasts and how big it is (rows 12 to 21, a chip a column); and for each puff of the powder
-- where it starts from the crack, how big and strong it is and how long it lasts (rows 22 to 26).
local function start_picture(look)
	local glass = glass_colours(look:room())
	local rows = {}
	for row = 0, 26 do
		local pixels = {}
		for column = 1, WIDTH do
			pixels[column] = { red = 0, green = 0, blue = 0 }
		end
		rows[row] = pixels
	end
	for column, push in start.push do
		rows[0][column] = wide((push + 2) / 4)
	end
	for _, cell in start.air do
		local from_floor = ROWS - 1 - cell.row
		local column = cell.column
		if from_floor < 3 then
			rows[1 + (2 - from_floor)][column + 1] = left_air(cell.air)
		else
			local e = if column < 4 then column else column - WIDTH + 8
			rows[4 + e][cell.row - ABOVE + 1] = left_air(cell.air)
		end
	end
	for at, chip in start.chips do
		rows[12][at] = wide(chip.x / 512)
		rows[13][at] = wide(chip.y / 512)
		rows[14][at] = wide(chip.speed / 2)
		rows[15][at] = wide((chip.add_x + 1) / 2)
		rows[16][at] = wide((chip.add_y + 1) / 2)
		local colour = glass[math.floor(chip.colour * #glass) + 1]
		rows[17][at] = { red = colour.red, green = colour.green, blue = colour.blue }
		rows[18][at] = wide(chip.spin / 0.5)
		rows[19][at] = wide(chip.phase / 8)
		rows[20][at] = wide(chip.lasts / 512)
		rows[21][at] = { red = chip.size / 2, green = 0, blue = 0 }
	end
	for at, puff in start.haze do
		rows[22][at] = wide((puff.x + 64) / 128)
		rows[23][at] = wide((puff.y + 64) / 128)
		rows[24][at] = wide(puff.radius / 8)
		rows[25][at] = wide(puff.strength / 0.25)
		rows[26][at] = wide(puff.lasts / 512)
	end
	local pixels = {}
	for row = 0, 26 do
		for _, pixel in rows[row] do
			table.insert(pixels, pixel)
		end
	end
	return look:make_picture(WIDTH, 27, pixels)
end

-- Tells the water's shader of the tube's air: held in the tube as it stands until it bursts and on the update it does, then as
-- the pass flow works it out, clouding as it comes, until the water has come; the pressure wave from the crack as it burst.
function GlassTube.tell_water(look)
	if not GlassTube.here(look) then
		return
	end
	local tube = state(look)
	local pen = look:pen("liquid")
	local since = since_burst(look)
	if not tube.seen or (since ~= nil and since >= CLEAR_BY) then
		pen:set("tube_air", 0, 0, 0, 0)
	else
		pen:set("tube_air", LEFT, FLOW_TOP, LEFT + WIDTH, FLOW_TOP + ROWS)
		pen:set("tube_standing", if since == nil or since == 0 then 1 else 0)
		pen:set("tube_murk", if since == nil or since == 0 then 0 else math.clamp(1 - (since - 20) / (CLEAR_BY - 20), 0, 1))
	end
	local burst = tube.burst
	if burst ~= nil then
		pen:set("tube_shock", burst.x, burst.y, burst.time, 1)
	end
end

-- Has what the burst starts from worked out and handed to the passes, once.
local function make_start(look)
	local tube = state(look)
	if tube.start ~= nil then
		return
	end
	tube.start = start_picture(look)
	for _, name in STARTED do
		look:pass(name):set_picture("start", tube.start)
	end
end

-- Has every pass of the burst drawn from now on, from what it starts from.
local function wake(look)
	make_start(look)
	for _, name in PASSES do
		look:pass(name):set_resting(false)
	end
end

-- The tube bursts: where its crack is, and the update of the look clock and the time it burst at, as the look is told after it;
-- each pass woken and told the update, and those of the glass where the crack is. The water is heard from here, in
-- place of the crack, what is left ringing of the crack being in its sound.
function GlassTube.on_cue(look, cue, x, y)
	if cue ~= "glass_tube_shattered" or not GlassTube.here(look) then
		return
	end
	local at = look:updates()
	state(look).burst = { x = x, y = y, at = at, time = look:time() }
	look:play_sound("glass_tube_water")
	for _, name in PASSES do
		look:pass(name):set("burst_at", at)
	end
	wake(look)
	look:pass("chips"):set("crack", x, y)
	look:pass("haze"):set("crack", x, y)
end

-- An update of the look clock has been played: each pass is told it. The flow rests again once the water has come, and the others
-- once the last of what rides it is gone, when nothing more is told to any.
function GlassTube.step(look)
	if not GlassTube.here(look) then
		return
	end
	local tube = state(look)
	if tube.over then
		return
	end
	local now = look:updates()
	local since = since_burst(look)
	tube.over = since ~= nil and since > LAST
	for _, name in PASSES do
		look:pass(name):set("updates_to", now)
		if since ~= nil and since > (if name == "flow" then FLOW_RESTS else LAST) then
			look:pass(name):set_resting(true)
		end
	end
end

-- A frame: the flash from the crack while it lasts, and what rides the water while any of it may be left.
function GlassTube.draw(look)
	if not GlassTube.here(look) then
		return
	end
	GlassTube.tell_water(look)
	local since = since_burst(look)
	if since == nil then
		return
	end
	local burst = state(look).burst
	if since < FLASH_UPDATES then
		look:pen("glow"):light(burst.x, burst.y, FLASH_REACH, FLASH_STRENGTH * (1 - since / FLASH_UPDATES), FLASH_RED, FLASH_GREEN, FLASH_BLUE)
	end
	local tube = state(look)
	if since <= LAST and tube.start ~= nil then
		local pen = look:pen("tube_pieces")
		local view = look:room():view()
		pen:set("over", view.x, view.y, view.width, view.height)
		pen:picture_made(tube.start, view.x, view.y)
	end
end

-- The crack the tube leaves as it starts cracking, or one of the shards the crack flies apart in, drawn by the game: the
-- crack is heard running, once, if any of them is drawn at its first step, and not where the look comes to be shown later,
-- as the shards fall; with the lights on, it glows faintly until the tube bursts, not on the update it bursts, and from the
-- update after it is held dark as the tube's own shards are.
function GlassTube.draw_crack(look, effect)
	look:draw_base()
	if not GlassTube.here(look) then
		return
	end
	local tube = state(look)
	if not tube.cracked and effect:step() == 0 then
		tube.cracked = true
		wake(look)
		look:play_sound("glass_tube_crack")
	end
	if not look:shows("lighting") then
		return
	end
	local picture = effect:picture_seen()
	if picture == nil then
		return
	end
	local since = since_burst(look)
	if since == nil then
		look:pen("glow"):picture_seen(picture)
	elseif since >= 1 then
		look:pen("dull"):picture_seen(picture)
	end
end

-- The tube, drawn by the game: seen with its floor whole, it holds its air, and a while after it is first seen what its burst
-- starts from is worked out and handed to the passes. One broken before the room was entered is drawn until the room's first update
-- takes it out, and is not seen. With the lights on, each of its shards, and the mirror image of each shown at both, is held dark.
function GlassTube.draw_glass_tube(look, seen_tube)
	look:draw_base()
	if not GlassTube.here(look) then
		return
	end
	local tube = state(look)
	if not tube.seen then
		if not look:room():solid_at(FLOOR_X, FLOOR_Y) then
			return
		end
		tube.seen = true
		tube.seen_at = look:updates()
		GlassTube.tell_water(look)
	elseif look:updates() - tube.seen_at >= START_AFTER then
		make_start(look)
	end
	if not look:shows("lighting") then
		return
	end
	local pen = look:pen("dull")
	for _, shard in seen_tube:shards() do
		pen:picture_seen(shard)
	end
end

return GlassTube
