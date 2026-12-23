--!strict
-- How a part of what is lit on the visor powers on and off, and how a change comes: quick at first and slow at its end.
local Optics = {}

local DOT, OPENS, LINE = 0.07, 0.13, 0.04
local CLOSES, SHRINKS = 0.05, 0.04

-- How long a part takes to power off, in seconds.
Optics.CLOSE = CLOSES + SHRINKS

-- How far a change has come at t of it, slow at its beginning and its end.
function Optics.smooth(t: number): number
	local come = math.clamp(t, 0, 1)
	return come * come * (3 - 2 * come)
end

-- How far a change has come at t of it.
function Optics.ease_out(t: number): number
	return 1 - (1 - math.clamp(t, 0, 1)) ^ 3
end

-- How far open a part is across and down so many seconds after it began to power on, and how bright: a dot stretches to a line, and
-- the line opens, with a flare as it settles. Nothing before it begins.
function Optics.opening(seconds: number): (number, number, number)
	if seconds < 0 then
		return 0, 0, 1
	end
	local down = if seconds < DOT then LINE else math.max(LINE, Optics.ease_out((seconds - DOT) / OPENS))
	local open = DOT + OPENS
	return Optics.ease_out(seconds / DOT), down, if seconds > open then 1 + 1.1 * math.exp(-(seconds - open) * 9) else 1
end

-- How far open a part is so many seconds after it began to power off: it closes to a line, the line to a dot, and it is gone.
function Optics.closing(seconds: number): (number, number, number)
	if seconds <= 0 then
		return 1, 1, 1
	elseif seconds >= CLOSES + SHRINKS then
		return 0, 0, 1
	end
	return 1 - math.clamp((seconds - CLOSES) / SHRINKS, 0, 1), math.max(LINE, 1 - math.clamp(seconds / CLOSES, 0, 1)), 1
end

return Optics
