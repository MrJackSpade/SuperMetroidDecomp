--!strict
-- Samus's death on the visor, as pull request #5094 has it, by the update of it: the power browns out twice, then the parts power off
-- one after another, brightening as they close as a tube's picture does, her energy's red fading and its last dot lingering a moment, as
-- the glass darkens to a lens, quickly at first. With the suit off its climate control has stopped: fog creeps in from the lens's edge. As
-- her suit breaks up the visor comes away from her face, growing as it nears and rising off the top of the display, and the whiteout
-- shows bare. With REDUCED MOTION the power does not flicker, and the visor fades away.
local Optics = require("looks/visor/optics.luau")

local Death = {}

-- How long the power browns out before the parts power off, and when after that each begins to: the map and the countdown first, then
-- what is carried, and her energy last; how long the power-off takes to leave the glass dark, how long the energy's last dot
-- lingers, how long after the power-off begins fog comes on the lens, and how long the visor takes to come away; in updates.
local BROWNOUT, POWER_DOWN, DOT_UPDATES, FOG_AFTER, LIFT_UPDATES = 12, 22, 14, 38, 40
local OFF_FROM = { 10, 5 }

-- The moment a part powering off has closed to a dot, in seconds.
local DOT = Optics.CLOSE * 0.98

-- How much of the power is left so many updates into her death.
local function power_left(update: number): number
	return (1 - math.clamp((update - BROWNOUT) / POWER_DOWN, 0, 1)) ^ 2
end

-- The parts so many updates into her death, given them as they were last lit, each in its place.
function Death.parts(lit, update: number, moves: boolean)
	local dipped = moves and ((update >= 1 and update < 4) or (update >= 7 and update < 10))
	local parts = {}
	for index, part in lit do
		local seconds = (update - BROWNOUT - (OFF_FROM[index] or 0)) / 60
		parts[index] = table.clone(part)
		parts[index].off = if seconds < 0 then -1 else seconds
		parts[index].red = 0
		parts[index].moved = nil
		parts[index].bright = if dipped then 0.3 else 1 + 1.2 * math.clamp(seconds / Optics.CLOSE, 0, 1)
	end
	local energy = parts[1]
	energy.red = lit[1].red * power_left(update)
	local dot = (energy.off - Optics.CLOSE) * 60 / DOT_UPDATES
	if dot >= 0 and dot < 1 then
		energy.off, energy.bright = DOT, 2.2 * (1 - dot)
	end
	return parts
end

-- Draws the lens left of the glass so many updates into her death, coming away for so many, nil until it does.
function Death.draw_lens(lens, view, update: number, ending: number?, moves: boolean)
	local lift = if ending then math.clamp(ending / LIFT_UPDATES, 0, 1) else 0
	lens:set_shown(lift < 1)
	if lift >= 1 then
		return
	end
	local fogged, eased = update - BROWNOUT - FOG_AFTER, Optics.smooth(lift)
	lens:set("off", 1 - power_left(update))
	lens:set("fog", 0.6 * Optics.smooth(fogged / 90))
	lens:set("fog_reach", Optics.smooth(fogged / 120))
	lens:set("lift_scale", if moves then 1 + 0.3 * eased else 1)
	lens:set("lift_y", if moves then 0.55 * lift * lift else 0)
	lens:set("gone", eased)
	lens:rect(view.x, view.y, view.width, view.height)
end

return Death
