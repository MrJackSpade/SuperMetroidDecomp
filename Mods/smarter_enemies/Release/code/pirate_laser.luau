--!strict
-- What the walking and the wall Space Pirates share: a laser that leaves at the height Samus will be at.
local samus = require("code/samus.luau")

local Laser = {}

-- How far above and below its claws one can hold it, in pixels.
local ABOVE, BELOW = 24, 24

function Laser.fire(self, shot, x, y, across, down, keeps_part_pixel)
	local player = self:room():player()
	local her_x = player:position()
	local wanted = samus.down_in(player, math.abs(her_x - x) / math.abs(across))
	return self:base_fire(shot, x, math.round(math.clamp(wanted, y - ABOVE, y + BELOW)), across, down, keeps_part_pixel)
end

return Laser
