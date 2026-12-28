--!strict
-- How Maridia's glass tube breaks: the pieces its pane is of, splinters between the cracks that run out from where it is hit, each
-- broken across here and there, worked out beforehand (pattern.luau) and handed to the look's pass pattern; how
-- far the cracks have run; and where each piece is as they fly from the burst, slowed by the water, and sink, turning over.
local pattern = require("looks/glass/pattern.luau")

local Breaking = {}

export type Piece = {
	x: number, y: number, across: number, down: number, of: number, splinter: number, ahead: number, chance: number, other: number,
}

Breaking.pieces = pattern.pieces :: { Piece }

-- Where the crack begins, from the pane's top left.
local CRACK_X, CRACK_Y = 75, 37
-- How many pixels across the picture of the runs is, as pattern.gdshader has it.
local ACROSS = 64
-- The crack runs in starts, each as its sound is heard to (CrackSteps in Tools/bake-glass-tube-sounds.cs): the update each begins, and
-- how far it has run by its end, a few updates on.
local STARTS = { { 0, 13 }, { 12, 28 }, { 22, 44 }, { 30, 62 }, { 36, 86 }, { 42, 127 } }
local START_LASTS = 5
-- How much of its speed a piece keeps each update in the water, and how long the last of them are drawn.
local KEPT = 0.94
Breaking.LAST = 250
-- How narrow a piece is seen edge on, a share of its breadth, as pieces.gdshader has it.
local NARROWEST = 0.30

-- Hands the pass that lays the pieces out what it does so from.
function Breaking.hand_over(look, pass)
	local pixels = {}
	local function add(red: number, green: number, blue: number)
		table.insert(pixels, { red = red / 255, green = green / 255, blue = blue / 255 })
	end
	local function fill_row()
		while #pixels % ACROSS ~= 0 do
			add(0, 0, 0)
		end
	end
	local ends = 0
	for at = 1, #pattern.runs, 4 do
		ends += tonumber(string.sub(pattern.runs, at + 2, at + 3), 16) :: number
		add(tonumber(string.sub(pattern.runs, at, at + 1), 16) :: number, ends // 256, ends % 256)
	end
	fill_row()
	pass:set("runs", #pattern.runs // 4)
	pass:set("pieces_from", #pixels // ACROSS)
	for _, piece in Breaking.pieces do
		add(piece.x, piece.y, math.round(piece.ahead * 128))
		add(math.ceil(piece.across), math.ceil(piece.down), piece.splinter)
	end
	fill_row()
	pass:set_picture("pattern", look:make_picture(ACROSS, #pixels // ACROSS, pixels))
end

-- How far the crack has run so many updates after it began, in pixels.
function Breaking.run(since: number): number
	local run = 0
	for _, start in STARTS do
		if since >= start[1] then
			run += (start[2] - run) * math.min(1, (since - start[1] + 1) / START_LASTS)
		end
	end
	return run
end

-- Where a piece is so many updates after the burst, from the pane's top left; how far it has turned; and how broad it is seen as it
-- turns over, one flat on and nought edge on.
function Breaking.place(piece: Piece, since: number): (number, number, number, number)
	local away_x, away_y = piece.x - CRACK_X, piece.y - CRACK_Y
	local out = math.max(1, math.sqrt(away_x * away_x + away_y * away_y))
	local speed = 1.1 + 1.6 * piece.chance
	local gone = (1 - KEPT ^ since) / (1 - KEPT)
	local sink = 0.35 + 0.5 * piece.other
	local settled = 1 - KEPT ^ since
	local x = piece.x + away_x / out * speed * gone + settled * 7 * math.sin(since * 0.045 + piece.chance * 6)
	local y = piece.y + (away_y / out * speed - 0.4) * gone + sink * (since - gone)
	local way = if piece.other < 0.5 then -1 else 1
	return x, y, way * (gone * 0.05 + since * 0.008) * (0.4 + piece.chance), math.cos((gone * 0.08 + since * 0.025) * (0.5 + piece.other))
end

-- How far from its middle a piece reaches across and down, turned so far and seen so broad, with a pixel to spare: pieces.gdshader
-- works out the same from the same numbers, to know where in the rectangle it is.
function Breaking.reach(piece: Piece, turn: number, broad: number): (number, number)
	local across, down = math.ceil(piece.across) * math.max(math.abs(broad), NARROWEST), math.ceil(piece.down)
	local cos, sin = math.abs(math.cos(turn)), math.abs(math.sin(turn))
	return across * cos + down * sin + 1, across * sin + down * cos + 1
end

return Breaking
