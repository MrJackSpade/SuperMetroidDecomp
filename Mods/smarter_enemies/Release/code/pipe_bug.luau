--!strict
-- A Zeb or a Zebbo rises out of its pipe to the height Samus will be at.
local samus = require("code/samus.luau")

local PipeBug = {}

-- How far ahead it reckons at most, in updates, and how fast it flies.
local FURTHEST, FLIES = 24, 2

function PipeBug.target(self)
	local player = self:room():player()
	local x, y = player:position()
	if self:now() == "emerging" then
		y = math.round(samus.down_in(player, math.min(FURTHEST, math.abs(self:player_across()) / FLIES)))
	end
	return x, y
end

return PipeBug
