--!strict
-- Her energy as the visor draws it: its two figures between two values as it rolls from one to the next, as a counter's wheels turn, the
-- figure going risen out of its place as far as the one coming has risen into it; its tanks with them, each full while the value shown is
-- past its hundred, so that the two read as one value; and how far across it all is drawn. The game says what value it shows.
local Energy = {}

-- The pixels of a picture's own edge, and how far its glow reaches past it; and how bright a glow is at most.
local EDGE, GLOW_REACH, GLOW = 1, 2, 0.6

-- How dark the edge about a square is.
local DARK = 0.6

-- What of a numeral's rows, from one to before another, is drawn, its own top row at a place: first its edges, then what lies within.
local function draw_rows(marks, numeral, x: number, top: number, from: number, to: number, colour, edges: boolean)
	local width, height = numeral.width, numeral.height
	local inner_from, inner_to = math.max(from, EDGE), math.min(to, height - EDGE)
	if not edges then
		marks:tint(colour.red, colour.green, colour.blue)
		marks:picture_part(numeral.picture, x, top + inner_from, EDGE, inner_from, width - 2 * EDGE, inner_to - inner_from)
		marks:tint(1, 1, 1)
		return
	end
	if from == 0 then
		marks:picture_part(numeral.picture, x - EDGE, top, 0, 0, width, EDGE)
	end
	if to == height then
		marks:picture_part(numeral.picture, x - EDGE, top + height - EDGE, 0, height - EDGE, width, EDGE)
	end
	marks:picture_part(numeral.picture, x - EDGE, top + inner_from, 0, inner_from, EDGE, inner_to - inner_from)
	marks:picture_part(numeral.picture, x + width - 2 * EDGE, top + inner_from, width - EDGE, inner_from, EDGE, inner_to - inner_from)
end

-- Draws the tanks as a whole value has them: a picture, or a square, filled or its sides alone, with the light about it that the HUD
-- gives a rectangle of its own, four fainter copies of it lying aslant.
local function draw_tanks(energy, whole: number, marks, glow)
	local full, empty = energy:full_tank(), energy:empty_tank()
	for index, tank in energy:tanks() do
		local filled = index <= whole // 100
		local with = if filled then full else empty
		if with.picture then
			marks:picture(with.picture, tank.x - EDGE, tank.y - EDGE)
			if with.glow then
				glow:tint(GLOW, GLOW, GLOW)
				glow:picture(with.glow, tank.x - EDGE - GLOW_REACH, tank.y - EDGE - GLOW_REACH)
				glow:tint(1, 1, 1)
			end
			continue
		end
		local x, y, width, height, colour = tank.x, tank.y, with.width, with.height, with.colour
		marks:rect(x - EDGE, y - EDGE, width + 2 * EDGE, height + 2 * EDGE, 0, 0, 0, DARK)
		local drawn = if filled then { { x, y, width, height } }
			else { { x, y, width, 1 }, { x, y + height - 1, width, 1 }, { x, y + 1, 1, height - 2 }, { x + width - 1, y + 1, 1, height - 2 } }
		for _, rect in drawn do
			marks:rect(rect[1], rect[2], rect[3], rect[4], colour.red, colour.green, colour.blue)
			for across = -GLOW_REACH, GLOW_REACH, 2 * GLOW_REACH do
				for down = -GLOW_REACH, GLOW_REACH, 2 * GLOW_REACH do
					glow:rect(rect[1] + across, rect[2] + down, rect[3], rect[4], colour.red / 4, colour.green / 4, colour.blue / 4)
				end
			end
		end
	end
end

-- Draws the tanks and the figures of a value between two, given as the game hands them, on the pen of the HUD's marks, and their glows on
-- the pen of the glows, each figure's as much as it is in its place.
function Energy.draw(energy, value: number, marks, glow)
	local whole = math.floor(value)
	local share, over, coming_over = value - whole, math.max(0, whole) % 100, math.max(0, whole + 1) % 100
	draw_tanks(energy, whole, marks, glow)
	local figures, lettering = energy:figures(), energy:lettering()
	local colour = figures[2].colour
	for _, edges in { true, false } do
		for index, figure in figures do
			local place = if index == 1 then 10 else 1
			local going, coming = lettering[over // place % 10 + 1], lettering[coming_over // place % 10 + 1]
			local tinted = if index == 1 and over > 0 and over < 10 then energy:leading_nought_colour() else colour
			local height, top = going.height, figure.y - EDGE
			local within = height - 2 * EDGE
			local cut = math.round(share * within)
			if going == coming or going.picture == coming.picture or cut <= 0 or cut >= within then
				draw_rows(marks, if cut >= within then coming else going, figure.x, top, 0, height, tinted, edges)
			else
				draw_rows(marks, going, figure.x, top - cut, cut + 1, height, tinted, edges)
				draw_rows(marks, coming, figure.x, top + within - cut, 0, cut + 1, tinted, edges)
			end
			if edges then
				for _, lit in { { going, 1 - share }, { coming, share } } do
					local numeral, much = lit[1], lit[2] * GLOW
					if numeral.glow then
						glow:tint(tinted.red * much, tinted.green * much, tinted.blue * much)
						glow:picture(numeral.glow, figure.x - EDGE - GLOW_REACH, top - GLOW_REACH)
						glow:tint(1, 1, 1)
					end
				end
			end
		end
	end
end

-- How far across her energy is drawn: with the weapon readout, as far as its figures, tanks, reserves and AUTO reach, and else as far as
-- the strip's part of it.
function Energy.reach(hud): number
	local part, energy = hud.parts[1], hud.energy
	if hud.top.under_map then
		return part.x + part.width
	end
	local reach = part.x
	for _, drawn in { energy.figures, energy.tanks, energy.reserves, { energy.auto } } do
		for _, each in drawn do
			reach = math.max(reach, each.x + each.width)
		end
	end
	return reach
end

return Energy
