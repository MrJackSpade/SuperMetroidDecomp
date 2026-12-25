--!strict
-- An Oum lunges at Samus when she turns her back on it, and at no other time.
local Oum = {}

function Oum.behave(self)
	if self:doing() == "rolling" then
		if self:player_faces_it() then
			self:set_cooldown(math.max(2, self:cooldown()))
		elseif self:cooldown() <= 60 then
			self:set_cooldown(1)
		end
	end
	self:base_behave()
end

return Oum
