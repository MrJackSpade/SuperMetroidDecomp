--!strict
-- Maridia's glass tube as benwolfram's pull request #5266 draws it, in its room, as part of the look of the liquids, which draws
-- the water about it: the flash of the burst; the crack and the shards left undrawn, the look of the glass drawing its own in place
-- of the game's; the air the tube holds kept out of the water, and as it bursts its pressure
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
-- it the passes hold, as the pull request has them but for its height: the pull request ends it sixteen rows higher, over Samus's feet,
-- and this at the bottom of the tube's floor and of the pipes' flared ends, which is what is left to see once the floor is gone.
local LEFT, TOP, WIDTH, HEIGHT = 52, 345, 148, 79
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

-- When the last fleck of froth is gone, in updates after the burst: none is born once the water has come, and none lasts 40 updates.
local FROTH_RESTS = CLEAR_BY + 40

-- The passes the burst is worked out by, and those of them that start from what the pull request's chance drew. They rest until
-- the tube bursts: each sets itself out afresh on that update, so that nothing it would draw before is ever used. But what they are
-- drawn in is made as they are first drawn, so each is drawn for a few updates while the crack spreads, one after another, not all at once.
local PASSES = { "flow", "chips", "haze", "froth", "bubbles", "where", "picture" }
local STARTED = { "flow", "chips", "haze", "where", "picture" }
-- For how many updates each is drawn as the tube cracks: more than a frame plays but where the game runs under a quarter of its speed.
local READYING = 4
-- As the tube cracks, what the burst draws first is drawn unseen after the passes have had their turns, for its shader is made as it is
-- first drawn, and all of them at once would hold up the frame it bursts in: on one turn the flash, too weak to see, which has all it falls
-- on drawn as lit, and on the next what rides the water, of which there is none yet. A shader is made anew for what a light falls on, even
-- one that takes no light, so the flash stays on for both, and for the turn after, on which the look of the glass draws its pieces.
local FLASH_READY, RIDES_READY, PIECES_READY = #PASSES + 1, #PASSES + 2, #PASSES + 3
local UNSEEN = 0.001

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
		look.tube = { seen = false, seen_at = 0, cracked = false, cracked_at = nil, burst = nil, over = false, start = nil }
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
	-- One that burst while the look was not shown is told by its floor, which goes with it: the look never heard it burst.
	local unheard = since == nil and not look:room():solid_at(FLOOR_X, FLOOR_Y)
	if not tube.seen or unheard or (since ~= nil and since >= CLEAR_BY) then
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

-- Has only the pass whose turn it is drawn, so many updates after the tube cracked, and none once each has had its turn, nor on the
-- first turn, which has the glass's cracks to make ready.
local function make_ready(look, since: number)
	for at, name in PASSES do
		look:pass(name):set_resting(since // READYING ~= at)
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
	make_start(look)
	for _, name in PASSES do
		look:pass(name):set_resting(false)
	end
	look:pass("chips"):set("crack", x, y)
	look:pass("haze"):set("crack", x, y)
end

-- By when the last of the chips or of the puffs of powder is gone.
local function longest(pieces): number
	local lasts = 0
	for _, piece in pieces do
		lasts = math.max(lasts, piece.lasts)
	end
	return lasts
end

-- How many updates after the burst each pass is drawn for: the flow until the water has come, those that carry what rides it until the
-- last of theirs is gone, and the rest, not named here, until the last of all is.
local RESTS = { flow = FLOW_RESTS, froth = FROTH_RESTS, chips = longest(start.chips), haze = longest(start.haze) }

-- An update of the look clock has been played: each pass is told it. Each rests again once it has no more to work out, and once the
-- last of what rides the water is gone nothing more is told to any.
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
	if since == nil and tube.cracked_at ~= nil then
		make_ready(look, now - tube.cracked_at)
	end
	for _, name in PASSES do
		look:pass(name):set("updates_to", now)
		if since ~= nil and since > (RESTS[name] or LAST) then
			look:pass(name):set_resting(true)
		end
	end
end

-- What rides the water, over the view.
local function draw_rides(look, tube)
	local pen = look:pen("tube_pieces")
	local view = look:room():view()
	pen:set("over", view.x, view.y, view.width, view.height)
	local body = look:room():player():body()
	pen:set("player", body.x, body.y, body.x + body.width, body.y + body.height)
	pen:picture_made(tube.start, view.x, view.y)
end

-- The flash, so strong, from a place in the room.
local function shine(look, x: number, y: number, strength: number)
	look:pen("flash"):light(x, y, FLASH_REACH, strength, FLASH_RED, FLASH_GREEN, FLASH_BLUE)
end

-- A frame: the flash from the crack while it lasts, and what rides the water while any of it may be left; as the tube cracks, each
-- on its turn, unseen.
function GlassTube.draw(look)
	if not GlassTube.here(look) then
		return
	end
	GlassTube.tell_water(look)
	local tube = state(look)
	local since = since_burst(look)
	if since == nil then
		local turn = if tube.cracked_at then (look:updates() - tube.cracked_at) // READYING else 0
		if turn >= FLASH_READY and turn <= PIECES_READY then
			shine(look, LEFT + WIDTH / 2, TOP + HEIGHT / 2, UNSEEN)
		end
		if turn == RIDES_READY then
			draw_rides(look, tube)
		end
		return
	end
	if since < FLASH_UPDATES then
		shine(look, tube.burst.x, tube.burst.y, FLASH_STRENGTH * (1 - since / FLASH_UPDATES))
	end
	if since <= LAST and tube.start ~= nil then
		draw_rides(look, tube)
	end
end

-- The crack the tube leaves as it starts cracking: heard running, once, if it is drawn at its first step, and not where the look
-- comes to be shown later. It is not drawn: the look of the glass draws the tube's pieces, cracked and flying, in place of the game's.
function GlassTube.draw_crack(look, effect)
	if not GlassTube.here(look) then
		look:draw_base()
		return
	end
	local tube = state(look)
	if not tube.cracked and effect:step() == 0 then
		tube.cracked = true
		tube.cracked_at = look:updates()
		make_start(look)
		look:play_sound("glass_tube_crack")
	end
end

-- The tube, drawn by the game: seen with its floor whole, it holds its air, and a while after it is first seen what its burst
-- starts from is worked out and handed to the passes. One broken before the room was entered is drawn until the room's first update
-- takes it out, and is not seen. Its own shards and the six bubbles it lets
-- out are left undrawn: the look of the glass draws its pieces, and the pass bubbles the air it leaves as.
function GlassTube.draw_glass_tube(look, seen_tube)
	if not GlassTube.here(look) then
		look:draw_base()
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
end

return GlassTube
