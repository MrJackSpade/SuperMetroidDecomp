--!strict
-- A drop forming of what was left of the death that left it, as benwolfram's pull request #5267 draws it with EXPLOSIONS set to
-- ENHANCED (its PickupForming): each piece of what the death showed and threw curves back to a pixel of the drop, taking that
-- pixel's colour along the way, the pieces to spare flying in with them and fading as they near, and a glint runs across the
-- drop as the last lands. Too few pieces, and some split on the way, two pixels of one; none, as a death long gone has, and they
-- gather in from about the spot in the death's colours. The drop lies where and when the game puts it, from its first update,
-- and is shown faintly beneath, from nothing, until it is formed, then settles to full. Its code works out once, as the drop is
-- left, where each piece sets off from, its colour, when it sets off, the pixel it flies to and how it bows, as the pull request
-- does, and makes a picture of those numbers that the pen's shader (forming.gdshader) draws every piece from as the forming goes.
local numbers = require("looks/blasts/numbers.luau")
local orb = require("looks/blasts/orb.luau")

local Forming = {}

type Colour = { red: number, green: number, blue: number }

-- What it is formed of: a piece of what the death left, where it lies in the room, its colour and how much of it is drawn.
type Piece = { x: number, y: number, colour: Colour, alpha: number }

-- How long each piece flies, and the longest one waits to set off; how long the glint takes once it is formed.
local FLIGHT, LONGEST_WAIT, GLINT = 24, 10, 6

-- How many updates it takes to form, how faint the drop shows beneath as the last piece lands, and how many updates it then
-- takes to settle to full.
Forming.LASTS = FLIGHT + LONGEST_WAIT
local FAINT_LAST, SETTLE = 0.5, 12

-- How far its light reaches and how strong it is at its strongest, as strong as the game's own lights are.
local LIGHT_REACH, STRONGEST = 28, 1.6

local WHITE: Colour = { red = 248 / 255, green = 248 / 255, blue = 240 / 255 }

-- A list sorted, those alike kept in the order they were, by a number of each, the least first.
local function least_first<T>(list: { T }, by: (T) -> number): { T }
	local order, keys = {}, {}
	for at = 1, #list do
		order[at] = at
		keys[at] = by(list[at])
	end
	table.sort(order, function(a, b)
		if keys[a] ~= keys[b] then
			return keys[a] < keys[b]
		end
		return a < b
	end)
	local sorted = {}
	for at, from in order do
		sorted[at] = list[from]
	end
	return sorted
end

-- How far round from the right a place lies about the middle.
local function angle_of(x: number, y: number): number
	return math.atan2(y, x)
end

-- A byte as a channel of a colour of the picture of numbers.
local function byte(value: number): number
	return value / 255
end

-- A number put into a pixel's three bytes, in 256ths, from 32768 below nought.
local function wide(value: number): Colour
	local held = math.round((value + 32768) * 256)
	return { red = byte(held // 65536), green = byte(held // 256 % 256), blue = byte(held % 256) }
end

-- A drop forming, begun now, of pieces, in the death's colours where there are none: its picture as it shows now, every pixel of
-- it taken round its middle, and each piece's way to one, as the pull request works them out; of the ball it is drawn as instead, where it is one (orb.luau). Nil where it shows no picture.
function Forming.begin(look, drop, pieces: { Piece }, colours: { Colour }, ball: orb.Ball?)
	local picture = drop:picture_seen()
	if picture == nil then
		return nil
	end
	local middle_x = picture:x() + picture:width() // 2
	local middle_y = picture:y() + picture:height() // 2
	local shown = {}
	if ball ~= nil then
		for _, pixel in ball.pixels do
			table.insert(shown, { x = pixel.x - ball.size // 2, y = pixel.y - ball.size // 2, colour = pixel.colour })
		end
	else
		for _, pixel in picture:pixels() do
			table.insert(shown, { x = pixel.x - middle_x, y = pixel.y - middle_y, colour = pixel.colour })
		end
	end
	local pixels = least_first(shown, function(p)
		return angle_of(p.x, p.y)
	end)
	local least, most = 0, 0
	if #pixels > 0 then
		least, most = math.huge, -math.huge
		for _, p in pixels do
			least, most = math.min(least, p.x + p.y), math.max(most, p.x + p.y)
		end
	end

	-- Where each piece sets off from, from the middle: none, and they gather in from about it; fewer than its pixels, and each,
	-- taken round the middle, sets off as many as it must.
	local gathers = #pieces == 0
	local from: { Piece } = {}
	if gathers then
		for i = 1, #pixels do
			local angle, reach = look:random() * math.pi * 2, numbers.between(look, 10, 18)
			from[i] = {
				x = math.cos(angle) * reach, y = math.sin(angle) * reach,
				colour = if #colours > 0 then colours[(i - 1) % #colours + 1] else WHITE, alpha = 1,
			}
		end
	else
		local relative: { Piece } = {}
		for i, piece in pieces do
			relative[i] = { x = piece.x - middle_x, y = piece.y - middle_y, colour = piece.colour, alpha = piece.alpha }
		end
		if #relative >= #pixels then
			from = relative
		else
			local by_angle = least_first(relative, function(p)
				return angle_of(p.x, p.y)
			end)
			for j = 0, #pixels - 1 do
				from[j + 1] = by_angle[j * #by_angle // #pixels + 1]
			end
		end
	end

	-- Pieces and pixels both taken round the middle, so that their paths seldom cross; several pieces to a pixel, the first of
	-- them filling it and the rest flying in with it to spare. Each path bows aside, all one way about the middle, so that they
	-- swirl in. Each number is held as the picture holds it, so that what the shader draws is what is worked out here.
	local indices = {}
	for i = 1, #from do
		indices[i] = i
	end
	local round = least_first(indices, function(i)
		return angle_of(from[i].x, from[i].y)
	end)
	local ways = {}
	local last = -1
	for rank = 0, #round - 1 do
		local i = round[rank + 1]
		local to = rank * #pixels // #round
		ways[i] = {
			to = math.min(to, math.max(#pixels - 1, 0)), spare = to == last,
			wait = math.floor(look:random() * LONGEST_WAIT * 256) / 256, bow = math.round(numbers.between(look, 0.15, 0.35) * 255) / 255,
		}
		last = to
	end

	-- The picture of numbers: a column for each piece and each of the drop's pixels, a row for each number of them.
	local width = math.max(#from, #pixels, 1)
	local rows = {}
	for row = 1, 8 do
		rows[row] = {}
		for column = 1, width do
			rows[row][column] = { red = 0, green = 0, blue = 0 }
		end
	end
	local left, top, right, bottom = math.huge, math.huge, -math.huge, -math.huge
	local longest = 0
	for i, piece in from do
		local way = ways[i]
		local target = pixels[way.to + 1]
		local to_x, to_y = if target then target.x else 0, if target then target.y else 0
		rows[1][i] = wide(piece.x)
		rows[2][i] = wide(piece.y)
		rows[3][i] = { red = math.clamp(piece.colour.red, 0, 1), green = math.clamp(piece.colour.green, 0, 1), blue = math.clamp(piece.colour.blue, 0, 1) }
		local wait = math.round(way.wait * 256)
		rows[4][i] = { red = byte(wait // 256), green = byte(wait % 256), blue = byte(math.round(math.clamp(piece.alpha, 0, 1) * 255)) }
		rows[5][i] = { red = byte(way.to // 256), green = byte(way.to % 256), blue = byte(if way.spare then 1 else 0) }
		rows[6][i] = { red = way.bow, green = 0, blue = 0 }
		left, top = math.min(left, piece.x, to_x), math.min(top, piece.y, to_y)
		right, bottom = math.max(right, piece.x, to_x), math.max(bottom, piece.y, to_y)
		longest = math.max(longest, math.sqrt((to_x - piece.x) ^ 2 + (to_y - piece.y) ^ 2))
	end
	for j, p in pixels do
		rows[7][j] = { red = byte(p.x + 128), green = byte(p.y + 128), blue = 0 }
		rows[8][j] = p.colour
		left, top = math.min(left, p.x), math.min(top, p.y)
		right, bottom = math.max(right, p.x), math.max(bottom, p.y)
	end
	local colours_of = {}
	for row = 1, 8 do
		for column = 1, width do
			table.insert(colours_of, rows[row][column])
		end
	end

	-- The part of its canvas the pieces cross: about every place they set off from and land on, as far again aside as the most
	-- a path bows, within the canvas.
	local aside = math.ceil(longest * 0.35) + 2
	left, top = math.max(math.floor(left) - aside, -160), math.max(math.floor(top) - aside, -128)
	right, bottom = math.min(math.ceil(right) + aside + 1, 160), math.min(math.ceil(bottom) + aside + 1, 128)
	if #from == 0 and #pixels == 0 then
		left, top, right, bottom = 0, 0, 1, 1
	end

	return {
		began = look:updates(), body = drop:body(), middle_x = middle_x, middle_y = middle_y, gathers = gathers, pieces = #from, pixels = #pixels,
		least = least, sums = if #pixels > 0 then most - least + 1 else 1, light = numbers.most_coloured(shown),
		numbers = look:make_picture(width, 8, colours_of),
		area = { x = middle_x + left, y = middle_y + top, width = right - left, height = bottom - top },
	}
end

-- How faint the drop shows beneath the forming now, from 0 to 1: from nothing, slowly at first, up to half as the last piece
-- lands, then settling to full; nil once it is settled.
function Forming.faint(look, forming): number?
	local update = look:updates()
	local formed_by = forming.began + Forming.LASTS
	if update < formed_by then
		return FAINT_LAST * (1 - (formed_by - update) / Forming.LASTS) ^ 2
	end
	if update < formed_by + SETTLE then
		return FAINT_LAST + (1 - FAINT_LAST) * (update - formed_by) / SETTLE
	end
	return nil
end

-- Moves a forming as far as its drop has moved, by what of the room the drop takes up now, as a drop drawn to her moves before
-- it has formed.
function Forming.follow(forming, body: { x: number, y: number })
	local across, down = body.x - forming.body.x, body.y - forming.body.y
	local area = forming.area
	area.x += across
	area.y += down
	forming.middle_x += across
	forming.middle_y += down
	forming.body = body
end

-- Draws a forming as it is now: its pieces or its glint, drawn by the pen's shader from its picture of numbers, and its light in
-- the drop's most coloured colour, faint as the pieces fly and fading with the glint; false once it is done.
function Forming.draw(look, forming): boolean
	local age = look:updates() - forming.began
	if age > Forming.LASTS + GLINT then
		return false
	end
	local pen = look:pen("forming")
	pen:carry("forming", forming.middle_x, forming.middle_y, age, if forming.gathers then 1 else 0)
	pen:carry("counts", forming.pieces, forming.pixels, forming.least, forming.sums)
	local area = forming.area
	pen:carry("area", area.x, area.y, area.width, area.height)
	pen:picture_made(forming.numbers, area.x, area.y)
	local share = if age >= Forming.LASTS then 0.4 * (1 - (age - Forming.LASTS) / GLINT) else 0.25
	local colour = forming.light
	pen:light(forming.middle_x, forming.middle_y, LIGHT_REACH, share * STRONGEST, colour.red, colour.green, colour.blue,
		{ shadows = true, air = true })
	return true
end

return Forming
