--!strict
-- A Bull drifts where Samus is going, and several come at her from different sides.
local samus = require("code/samus.luau")
local pack = require("code/pack.luau")

local Bull = {}

-- How far ahead of her it aims, in updates; how far to its own side of her, and how far off it leaves off doing so.
local AHEAD, ASIDE, NEAR = 24, 48, 96

function Bull.target(self)
	local x, y = samus.place_in(self:room():player(), AHEAD)
	if samus.distance(self) > NEAR then
		x += pack.side(self) * ASIDE
	end
	return x, y
end

return Bull
