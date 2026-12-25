--!strict
-- The flame a Squeept trails goes across with it. The game's own only follows it up.
local Flame = {}

function Flame.on_step(self)
	self:base_on_step()
	local squeept = self:squeept()
	if squeept and not squeept:is_dead() then
		local x = squeept:position()
		local _, y = self:position()
		self:set_position(x, y)
	end
end

return Flame
