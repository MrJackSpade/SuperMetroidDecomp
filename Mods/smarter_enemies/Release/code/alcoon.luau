--!strict
-- An Alcoon keeps hidden while Samus faces it and leaps out behind her, and its fireballs go at the height she is at.
local samus = require("code/samus.luau")

local Alcoon = {}

-- How much of the spread of its three fireballs is left, and how steeply one goes at most.
local SPREAD, STEEPEST = 0.25, 2

function Alcoon.behave(self)
	if self:doing() == "hidden" and self:player_faces_it() then
		return
	end
	self:base_behave()
end

function Alcoon.fire(self, shot, x, y, across, down, keeps_part_pixel)
	local player = self:room():player()
	local her_x = player:position()
	local updates = math.max(8, math.abs(her_x - x) / math.abs(across))
	local slope = (samus.down_in(player, updates) - y) / updates
	return self:base_fire(shot, x, y, across, math.clamp(slope + down * SPREAD, -STEEPEST, STEEPEST), keeps_part_pixel)
end

return Alcoon
