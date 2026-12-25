--!strict
-- A Magdollite flings its lava where Samus is going.
local samus = require("code/samus.luau")

local Magdollite = {}

-- How steeply it flings at most.
local STEEPEST = 2

function Magdollite.fire(self, shot, x, y, across, _down, keeps_part_pixel)
	local player = self:room():player()
	local her_x = player:position()
	local updates = math.max(8, math.abs(her_x - x) / math.abs(across))
	local down = math.clamp((samus.down_in(player, updates) - y) / updates, -STEEPEST, STEEPEST)
	return self:base_fire(shot, x, y, across, down, keeps_part_pixel)
end

return Magdollite
