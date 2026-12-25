--!strict
-- The grapple beam takes hold of any wall, ceiling or floor, and of everything else as the game has it.
local Grapple = {}

function Grapple.grapple_attaches(_room: Room, met: GrappleMet, beneath: boolean): boolean
	return beneath or met.type == "terrain"
end

return Grapple
