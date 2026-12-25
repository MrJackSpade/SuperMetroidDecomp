--!strict
-- A Ki-Hunter swoops where Samus will be; without its wings it holds its spit until she lands.
local samus = require("code/samus.luau")

local KiHunter = {}

-- About how many updates its swoop takes to reach her, the least it swoops across, and how far off it spits.
local SWOOPS, LEAST, SPITS = 36, 12, 96

function KiHunter.behave(self)
	local before = self:doing()
	if before == "thinking" and self:wait() <= 1 and self:player_within_across(SPITS) and not self:room():player():is_on_ground() then
		self:step_wings()
		return
	end
	self:base_behave()
	if before == "patrolling" and self:doing() == "swooping" then
		local x = math.floor(self:position())
		local target = math.round(samus.across_in(self:room():player(), SWOOPS))
		local across = if self:heading() == "left" then x - target else target - x
		-- Not where she has run past it: its arc goes the way it set out.
		if across >= LEAST then
			self:set_swoop_target_x(target)
			self:set_swoop_across(across)
		end
	end
end

return KiHunter
