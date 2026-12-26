--!strict
-- A refill from her reserves that takes from them only what she needs, and holds what is left of her safety from a hurt.
local Refill = {}

-- It sounds before it looks at the tanks, and ends only once it finds them empty or her full.
function Refill.as_update_begins(self, samus)
	samus:hold_invincible_an_update()
	self:sound_refill(samus)
	local given = math.min(self:most_given(samus), samus:capacity("energy") - samus:amount("energy"), samus:amount("reserve_energy"))
	if given <= 0 then
		self:finish(samus)
	else
		samus:spend("reserve_energy", given)
		samus:add("energy", given)
	end
	return nil
end

return Refill
