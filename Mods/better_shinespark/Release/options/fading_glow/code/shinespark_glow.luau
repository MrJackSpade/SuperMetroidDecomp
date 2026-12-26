--!strict
-- A stored shine's glow goes out by turns through its last second, twice as fast in the last half of it.
local Samus = {}

local LAST_UPDATES, HURRIED_UPDATES = 64, 32

function Samus.stored_shine_glows(self): boolean
	local left = self:shine()
	return self:base_stored_shine_glows() and (left > LAST_UPDATES or left // (if left > HURRIED_UPDATES then 8 else 4) % 2 == 0)
end

return Samus
