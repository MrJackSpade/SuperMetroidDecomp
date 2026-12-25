--!strict
-- A Boulder drops so that it comes down just in front of Samus as she comes.
local samus = require("code/samus.luau")

local Boulder = {}

-- How many updates it takes to fall from most of the heights it hangs at, and how far in front of her it means to land.
local FALLS, IN_FRONT = 57, 16
-- How near that place must be to where it hangs over.
local NEAR = 12
-- How far ahead of her it reckons at most, in pixels: it falls for long.
local AHEAD = 200

function Boulder.behave(self)
	if self:doing() ~= "waiting" or self:drop_height() == 0 then
		self:base_behave()
		return
	end
	local down = self:player_down()
	if down < 0 or down >= self:trigger_height() then
		return
	end
	local player = self:room():player()
	local x = self:position()
	local speed = player:speed()
	local lands_for = samus.across_in(player, FALLS, AHEAD) + math.sign(speed) * IN_FRONT
	if math.abs(lands_for - x) <= NEAR or (self:player_within_across(NEAR) and speed == 0) then
		self:set_doing("first_drop")
	end
end

return Boulder
