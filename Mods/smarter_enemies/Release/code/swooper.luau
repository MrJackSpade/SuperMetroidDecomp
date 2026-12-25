--!strict
-- A Holtz or a Geruta swoops where Samus will be, and perches again above her.
local swoop = require("code/swoop.luau")

local Swooper = {}

-- What slows its swoop each update, as its data has it.
local LIFT = 0.125

function Swooper.behave(self)
	local before = self:doing()
	if before == "climbing" then
		swoop.climb(self)
	end
	self:base_behave()
	if before == "taking_off" and self:doing() == "diving" then
		swoop.aim(self, LIFT)
	end
end

return Swooper
