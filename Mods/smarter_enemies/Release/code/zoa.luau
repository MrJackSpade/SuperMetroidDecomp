--!strict
-- A Zoa rises to the height Samus will be at as it reaches her.
local samus = require("code/samus.luau")

local Zoa = {}

-- How far ahead it reckons at most, in updates, and about how fast it shoots across.
local FURTHEST, SHOOTS = 24, 3

function Zoa.target(self)
	local player = self:room():player()
	local x = player:position()
	return x, math.round(samus.down_in(player, math.min(FURTHEST, math.abs(self:player_across()) / SHOOTS)))
end

return Zoa
