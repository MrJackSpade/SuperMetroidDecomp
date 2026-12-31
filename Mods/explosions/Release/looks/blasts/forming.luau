--!strict
-- A drop forming of what was left of the death that left it, as benwolfram's pull request #5267 draws it with EXPLOSIONS set to
-- ENHANCED (its PickupForming): each piece of what the death showed and threw curves back to a pixel of the drop, taking that
-- pixel's colour along the way, the pieces to spare flying in with them and fading as they near, and a glint runs across the
-- drop as the last lands. Too few pieces, and some split on the way, two pixels of one; none, as a death long gone has, and they
-- gather in from about the spot in the death's colours. The drop lies where and when the game puts it, from its first update,
-- and is shown faintly beneath, from nothing, until it is formed, then settles to full. Its code works out once, as the drop is
-- left, where each piece sets off from, its colour, when it sets off, the pixel it flies to and how it bows, as the pull request
-- does, and draws each piece directly as a 1x1 pixel rectangle on the unshaded forming pen (batched into one draw call by Godot),
-- avoiding an O(screen_pixels * pieces) per-fragment shader loop.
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

-- A channel in the console's 5-bit colour, as a byte.
local function five(channel: number): number
	return math.round(math.floor(math.clamp(channel, 0, 1) * 31 + 0.5) / 31 * 255) / 255
end

-- A drop forming, begun now, of pieces, in the death's colours where there are none: its picture as it shows now, every pixel of
-- it taken round its middle, and each piece's way to one, as the pull request works them out; of the ball it is drawn as instead,
-- where it is one (orb.luau). Nil where it shows no picture.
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
	-- swirl in.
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

	-- Precompute each piece's trajectory vectors and 5-bit target colours once, so drawing each frame does only O(pieces) work.
	local entries = {}
	for i, piece in from do
		local way = ways[i]
		local target = pixels[way.to + 1]
		local to_x, to_y = if target then target.x else 0, if target then target.y else 0
		local tc = if target then target.colour else WHITE
		local way_x, way_y = to_x - piece.x, to_y - piece.y
		entries[i] = {
			from_x = piece.x, from_y = piece.y,
			way_x = way_x, way_y = way_y,
			perp_x = -way_y * way.bow, perp_y = way_x * way.bow,
			to_x = to_x, to_y = to_y,
			r = math.clamp(piece.colour.red, 0, 1), g = math.clamp(piece.colour.green, 0, 1), b = math.clamp(piece.colour.blue, 0, 1),
			alpha = math.clamp(piece.alpha, 0, 1),
			tr = tc.red, tg = tc.green, tb = tc.blue,
			tr5 = five(tc.red), tg5 = five(tc.green), tb5 = five(tc.blue),
			wait = way.wait, spare = way.spare,
		}
	end

	local drop_pixels = {}
	for j, p in pixels do
		local c = p.colour
		drop_pixels[j] = { x = p.x, y = p.y, sum = p.x + p.y, r = c.red, g = c.green, b = c.blue }
	end

	return {
		began = look:updates(), body = drop:body(), middle_x = middle_x, middle_y = middle_y, gathers = gathers,
		entries = entries, drop_pixels = drop_pixels,
		least = least, sums = if #pixels > 0 then most - least + 1 else 1, light = numbers.most_coloured(shown),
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
	forming.middle_x += across
	forming.middle_y += down
	forming.body = body
end

-- Draws a forming as it is now: its pieces or its glint as 1x1 pixel rectangles on the unshaded forming pen, and its light in
-- the drop's most coloured colour, faint as the pieces fly and fading with the glint; false once it is done.
function Forming.draw(look, forming): boolean
	local age = look:updates() - forming.began
	if age > Forming.LASTS + GLINT then
		return false
	end
	local pen = look:pen("forming")
	local mx, my = forming.middle_x, forming.middle_y
	if age >= Forming.LASTS then
		-- Formed: a glint runs across it, corner to corner.
		local band = (age - Forming.LASTS + 1) / GLINT * (forming.sums + 2) - 2
		local least = forming.least
		for _, p in forming.drop_pixels do
			local d = p.sum - least - band
			if d >= -1 and d < 1 then
				local blend = if d >= 0 then 0.85 else 0.45
				pen:rect(mx + p.x, my + p.y, 1, 1,
					five(p.r + (WHITE.red - p.r) * blend),
					five(p.g + (WHITE.green - p.g) * blend),
					five(p.b + (WHITE.blue - p.b) * blend), 1)
			end
		end
	else
		local gathers = forming.gathers
		local round_even = numbers.round_even
		local pi = math.pi
		local sin = math.sin
		for _, e in forming.entries do
			local s = math.clamp((age - e.wait) / FLIGHT, 0, 1)
			s = s * s * (3 - 2 * s)
			if s >= 1 then
				if not e.spare then
					pen:rect(mx + e.to_x, my + e.to_y, 1, 1, e.tr5, e.tg5, e.tb5, 1)
				end
			else
				local arc = sin(s * pi)
				local px = round_even(e.from_x + e.way_x * s + e.perp_x * arc)
				local py = round_even(e.from_y + e.way_y * s + e.perp_y * arc)
				if px >= -160 and px < 160 and py >= -128 and py < 128 then
					local a = e.alpha + (1 - e.alpha) * s
					if gathers then
						a = math.clamp(s * 3, 0, 1)
					end
					if e.spare then
						a *= 1 - s * s
					end
					if a > 0 then
						pen:rect(mx + px, my + py, 1, 1,
							five(e.r + (e.tr - e.r) * s),
							five(e.g + (e.tg - e.g) * s),
							five(e.b + (e.tb - e.b) * s), a)
					end
				end
			end
		end
	end
	local share = if age >= Forming.LASTS then 0.4 * (1 - (age - Forming.LASTS) / GLINT) else 0.25
	local colour = forming.light
	pen:light(mx, my, LIGHT_REACH, share * STRONGEST, colour.red, colour.green, colour.blue,
		{ shadows = true, air = true })
	return true
end

return Forming
