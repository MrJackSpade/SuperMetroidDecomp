--!strict
-- The five Gamets spread further above and below Samus, and close on her height as they fly past.
local samus = require("code/samus.luau")

local Gamet = {}

-- Where each of the five spreads to for the height they rose to: twice as far as they would of themselves.
local SPREAD = { [0] = 0, -32, -64, 32, 64 }
-- How fast one goes there, and how near her across, and how fast, it closes on her height.
local SPREADS, NEAR, CLOSES = 1, 80, 1

function Gamet.behave(self)
	local doing = self:doing()
	local x, y = self:position()
	if doing == "waiting_to_fly" then
		local wanted = self:rose_to() + SPREAD[self:place()]
		self:set_position(x, y + math.clamp(wanted - y, -SPREADS, SPREADS))
	elseif doing == "flying" and self:player_ahead_within(NEAR) then
		local wanted = samus.down_in(self:room():player(), 12)
		self:set_position(x, y + math.clamp(wanted - y, -CLOSES, CLOSES))
	end
	self:base_behave()
end

return Gamet
