--!strict
-- A Waver coming toward Samus turns its wave back on itself whenever that takes it away from her height, as it does of itself on
-- meeting a floor or a ceiling, and so comes at her.
local Waver = {}

-- How far off it sees her, and how far above or below her its wave may take it.
local SIGHT, STRAYS = 176, 24
-- Half a turn of its wave.
local HALF_TURN = 128

function Waver.behave(self)
	local _, before = self:position()
	self:base_behave()
	local _, after = self:position()
	local down = self:player_down()
	if self:player_ahead_within(SIGHT) and math.abs(down) > STRAYS and (after - before) * down < 0 then
		self:set_angle((self:angle() + HALF_TURN) % (2 * HALF_TURN))
	end
end

return Waver
