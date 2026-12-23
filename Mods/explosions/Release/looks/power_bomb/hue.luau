--!strict
-- The colour wheel as the pull request's code turns colours on it: a colour's hue, saturation and value, and the colour of
-- those, as Godot works them out (Color.H, Color.S, Color.V, Color.FromHsv).
local Hue = {}

export type Colour = { red: number, green: number, blue: number }

-- How far round the wheel a colour's hue lies, from 0 to just under 1.
function Hue.of(colour: Colour): number
	local r, g, b = colour.red, colour.green, colour.blue
	local most, least = math.max(r, g, b), math.min(r, g, b)
	local delta = most - least
	if delta == 0 then
		return 0
	end
	local h
	if r == most then
		h = (g - b) / delta
	elseif g == most then
		h = 2 + (b - r) / delta
	else
		h = 4 + (r - g) / delta
	end
	h /= 6
	if h < 0 then
		h += 1
	end
	return h
end

-- How strong a colour is, from 0 for a grey to 1.
function Hue.saturation(colour: Colour): number
	local most = math.max(colour.red, colour.green, colour.blue)
	if most == 0 then
		return 0
	end
	return (most - math.min(colour.red, colour.green, colour.blue)) / most
end

-- How bright a colour is: its brightest part.
function Hue.value(colour: Colour): number
	return math.max(colour.red, colour.green, colour.blue)
end

-- The colour of a hue, a saturation and a value.
function Hue.colour(h: number, s: number, v: number): Colour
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

return Hue
