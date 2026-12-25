--!strict
-- An Owtch burrows when Samus shoots at it, and comes up as near her as its stretch of sand lets it.
local Owtch = {}

-- How near a shot of hers sends it under, and how fast it goes along under the sand.
local SHOT_NEAR, BURROWS = 56, 1.5

function Owtch.maybe_sink(self)
	if self:player_shot_within(SHOT_NEAR) then
		self:set_doing("sinking")
		self:set_burrow(16)
	end
end

function Owtch.behave(self)
	local before = self:doing()
	if before == "underground" then
		local x, y = self:position()
		local wanted = math.clamp(self:room():player():position(), self:left_end(), self:right_end())
		self:set_position(x + math.clamp(wanted - x, -BURROWS, BURROWS), y)
	end
	self:base_behave()
	if before == "rising" and self:doing() ~= "rising" then
		self:set_doing(if self:toward_player() == "left" then "moving_left" else "moving_right")
	end
end

return Owtch
