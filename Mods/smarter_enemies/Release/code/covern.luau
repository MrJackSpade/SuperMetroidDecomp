--!strict
-- A Covern appears behind Samus, and drifts at her for as long as it is there.
local Covern = {}

-- How far behind her it appears, and how fast it drifts.
local BEHIND, DRIFTS = 56, 0.75

function Covern.appear(self, samus_x, samus_y)
	self:base_appear(samus_x, samus_y)
	local behind = if self:room():player():facing() == "left" then BEHIND else -BEHIND
	self:set_position(samus_x + behind, samus_y)
end

function Covern.behave(self)
	self:base_behave()
	if self:doing() == "bobbing" then
		local x, y = self:position()
		self:set_position(x + math.clamp(self:player_across(), -DRIFTS, DRIFTS), y)
	end
end

return Covern
