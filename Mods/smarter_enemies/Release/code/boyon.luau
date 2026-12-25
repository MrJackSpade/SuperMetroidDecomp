--!strict
-- A Boyon bounces as Samus crosses it, so that it is in the air when she is over it.
local samus = require("code/samus.luau")

local Boyon = {}

-- About how many updates it takes to rise, and how near its middle she must then be.
local RISES, OVER = 14, 18

function Boyon.player_within_across(self, _reach)
	local x = self:position()
	return math.abs(samus.across_in(self:room():player(), RISES) - x) < OVER
end

return Boyon
