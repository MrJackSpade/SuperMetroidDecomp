--!strict
-- What the walking and the wall Space Pirates share: a laser that leaves their claws, where the game's own does, and slants to
-- the height Samus will be at as it reaches her.
local samus = require("code/samus.luau")

local Laser = {}

-- How steeply one slants at most, for how fast it goes across, and the fewest updates it is reckoned to take to her.
local STEEPEST, LEAST = 0.6, 6

function Laser.fire(self, shot, x, y, across, _down, keeps_part_pixel)
	local player = self:room():player()
	local her_x = player:position()
	local speed = math.abs(across)
	local updates = math.max(LEAST, math.abs(her_x - x) / speed)
	local slant = math.clamp((samus.down_in(player, updates) - y) / updates, -speed * STEEPEST, speed * STEEPEST)
	local laser = self:base_fire(shot, x, y, across, slant, keeps_part_pixel)
	-- It is drawn level: it is turned to lie along the way it goes. A game from before a shot could be turned shows it level.
	if laser.set_lean then
		laser:set_lean(math.round(math.deg(math.atan(slant / across))))
	end
	return laser
end

return Laser
