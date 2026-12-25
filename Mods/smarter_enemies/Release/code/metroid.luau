--!strict
-- Metroids and Mochtroids that hunt together come at Samus from different sides, and close in as they get there.
local samus = require("code/samus.luau")
local pack = require("code/pack.luau")

local Metroid = {}

-- How far about her each goes for, and how near her it leaves off doing so.
local ABOUT, NEAR = 48, 64

function Metroid.target(self)
	local x, y = self:room():player():position()
	local place, count = pack.place(self)
	if count > 1 and samus.distance(self) > NEAR then
		-- Spread over her, from one side to the other.
		local angle = math.pi * place / (count - 1)
		x -= math.round(math.cos(angle) * ABOUT)
		y -= math.round(math.sin(angle) * ABOUT)
	end
	return x, y
end

return Metroid
