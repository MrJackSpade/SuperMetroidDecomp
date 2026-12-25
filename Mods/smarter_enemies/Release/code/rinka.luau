--!strict
-- A Rinka flies where Samus is going.
local samus = require("code/samus.luau")

local Rinka = {}

function Rinka.behave(self)
	local before = self:doing()
	self:base_behave()
	if before == "aiming" and self:doing() == "flying" then
		local across, down = self:velocity()
		self:set_velocity(samus.velocity_to(self, math.sqrt(across * across + down * down)))
	end
end

return Rinka
