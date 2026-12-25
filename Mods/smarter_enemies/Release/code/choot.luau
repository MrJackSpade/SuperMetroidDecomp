--!strict
-- A Choot springs under Samus's jump, or as she comes over it, and floats down toward her.
local samus = require("code/samus.luau")

local Choot = {}

-- How near across it springs at her in the air, how near on the ground, and how far ahead it looks, in updates.
local UNDER_JUMP, OVER, AHEAD = 64, 20, 16
-- How far from its place it floats at most, for how high it still is, and how fast it is carried there.
local FURTHEST, FOR_HEIGHT, CARRIED = 48, 0.75, 1

function Choot.player_within_across(self, _reach)
	local player = self:room():player()
	local x = self:position()
	local near = if player:is_on_ground() then OVER else UNDER_JUMP
	return self:player_down() < 48 and math.abs(samus.across_in(player, AHEAD) - x) < near
end

function Choot.behave(self)
	local before = self:doing()
	self:base_behave()
	if before == "resting" and self:doing() == "poised" then
		self:set_wait(1)
	elseif self:doing() == "floating" then
		-- What it swings about goes toward her, and is back over its place as it comes down.
		local home_x, home_y = self:home()
		local _, y = self:position()
		local from_x, from_y = self:swing_from()
		local most = math.clamp((home_y - y) * FOR_HEIGHT, 0, FURTHEST)
		local wanted = math.clamp(from_x + math.clamp(self:room():player():position() - from_x, -CARRIED, CARRIED), home_x - most, home_x + most)
		self:set_swing_from(wanted, from_y)
	end
end

return Choot
