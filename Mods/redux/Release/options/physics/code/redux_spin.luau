--!strict
-- A spin wholly under a liquid jumps again and hurts as out of any ($90:A445).
local Spin = {}

function Spin.is_swamped(_self, _samus)
	return false
end

-- Redux's lists of a spin's poses hold no entry for a shot held with a way to aim, and straighten her only for a shot pressed
-- afresh ($B8:AC4E, $B8:AC98, $B8:ACE2, $B8:AD2C, $B8:B3C6, $B8:B410), but for what Classic Moves gives back to the cartridge.
function Spin.held_shot_aims(_self, _samus)
	return option("classic_moves")
end

-- Facing right, Redux's list of a spin's poses takes up with AIM, and down with it, before the way ahead with jump that spins her on
-- ($B8:AC4E); facing left it takes the spin first ($B8:AC98).
function Spin.angles_come_before_spinning(_self, samus)
	return samus:facing() == "right"
end

return Spin
