--!strict
-- A Cacatac shuffles about until one of its five spikes will meet Samus, and then throws them.
local samus = require("code/samus.luau")

local Cacatac = {}

-- How many updates it takes to throw, how near a spike's line she must be, how far off, and how long it then waits.
local THROWS_IN, NEAR_LINE, FURTHEST, WAITS = 60, 14, 176, 90

function Cacatac.on_enter_room(self)
	self:base_on_enter_room()
	self.wait = 0
end

local function will_meet_her(self)
	local x, y = self:position()
	local player = self:room():player()
	local across = math.abs(samus.across_in(player, THROWS_IN) - x)
	local _, her_y = player:position()
	-- How far to the side its spikes go: up from a floor, down from a ceiling.
	local up = if self:on_ceiling() then her_y - y else y - her_y
	if up < -NEAR_LINE or across > FURTHEST or up > FURTHEST then
		return false
	end
	return math.abs(up) < NEAR_LINE or across < NEAR_LINE or math.abs(across - up) < NEAR_LINE
end

function Cacatac.behave(self)
	if self:stopped() then
		return
	end
	self.wait -= 1
	local x, y = self:position()
	local left = self:facing() == "left"
	x += if left then -self:speed() else self:speed()
	self:set_position(x, y)
	if (left and x < self:left()) or (not left and x >= self:right()) then
		self:turn_round()
	end
	if self.wait <= 0 and will_meet_her(self) then
		self.wait = WAITS
		self:set_stopped(true)
		self:play(if self:on_ceiling() then "attack_ceiling" else "attack", true)
	end
end

return Cacatac
