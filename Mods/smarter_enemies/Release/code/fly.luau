--!strict
-- A fly dives where Samus is going, and only while no other near it is diving, so that one is always overhead.
local samus = require("code/samus.luau")
local pack = require("code/pack.luau")

local Fly = {}

-- How fast it dives, and how near another that dives holds it back.
local DIVES, NEAR = 4, 160

function Fly.target(self)
	return samus.place_in(self:room():player(), math.abs(self:player_down()) / DIVES)
end

-- What it asks before it dives.
function Fly.player_within_across(self, reach)
	return math.abs(self:player_across()) < reach and not pack.another_is(self, NEAR, "diving")
end

return Fly
