--!strict
-- How far across her energy is drawn on the visor. The game draws her energy, its figures and its tanks, at rest and as it rolls.
local Energy = {}

-- How far across her energy is drawn: with the weapon readout, as far as its figures, tanks, reserves and AUTO reach, and else as far as
-- the strip's part of it.
function Energy.reach(hud): number
	local part, energy = hud.parts[1], hud.energy
	if hud.top.under_map then
		return part.x + part.width
	end
	local reach = part.x
	for _, drawn in { energy.figures, energy.tanks, energy.reserves, { energy.auto } } do
		for _, each in drawn do
			reach = math.max(reach, each.x + each.width)
		end
	end
	return reach
end

return Energy
