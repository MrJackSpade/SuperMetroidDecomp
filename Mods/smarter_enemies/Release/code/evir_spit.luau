--!strict
-- The spine ball an Evir throws goes where Samus is going. The game's own is aimed roughly, and passes beside her.
local samus = require("code/samus.luau")

local EvirSpit = {}

-- How fast it flies, as its data has it.
local SPEED = 4

function EvirSpit.behave(self)
	local before = self:doing()
	self:base_behave()
	if before == "held" and self:doing() == "flying" then
		self:set_velocity(samus.velocity_to(self, SPEED))
	end
end

return EvirSpit
