--!strict
-- An Atomic goes round Samus to her far side, and rushes her from there.
local samus = require("code/samus.luau")

local Atomic = {}

-- How near she is when it begins to go round her, how far from her it goes round, and how fast for its own speed.
local BEGINS, ROUND, ROUND_SPEED = 112, 72, 3
-- How fast it rushes for its own speed, for how many updates, and how many it then drifts before it goes round again.
local RUSH_SPEED, RUSHES, RESTS = 4, 60, 60

function Atomic.on_enter_room(self)
	self:base_on_enter_room()
	self.doing_now, self.left = "drifting", 0
end

-- Goes toward a place at a speed.
local function go(self, to_x, to_y, speed)
	local x, y = self:position()
	local across, down = to_x - x, to_y - y
	local away = math.max(speed, math.sqrt(across * across + down * down))
	self:set_position(x + across / away * speed, y + down / away * speed)
end

function Atomic.behave(self)
	local speed = self:speed()
	-- One without power hangs where it is.
	if speed == 0 then
		self:base_behave()
		return
	end
	local x, y = self:position()
	local her_x, her_y = self:room():player():position()
	self.left -= 1
	if self.doing_now == "drifting" then
		self:base_behave()
		if self.left <= 0 and samus.distance(self) < BEGINS then
			self.doing_now = "circling"
			self.angle = math.atan2(y - her_y, x - her_x)
			-- Over her, whichever side it is on.
			self.turn = if x < her_x then 1 else -1
			self.turned = 0
		end
	elseif self.doing_now == "circling" then
		local step = speed * ROUND_SPEED / ROUND
		self.angle += self.turn * step
		self.turned += step
		go(self, her_x + math.cos(self.angle) * ROUND, her_y + math.sin(self.angle) * ROUND, speed * (ROUND_SPEED + 1))
		if self.turned >= math.pi then
			self.doing_now, self.left = "rushing", RUSHES
			self.to_x, self.to_y = samus.place_in(self:room():player(), ROUND / (speed * RUSH_SPEED))
			local across, down = self.to_x - x, self.to_y - y
			local away = math.max(1, math.sqrt(across * across + down * down))
			self.rush_x, self.rush_y = across / away * speed * RUSH_SPEED, down / away * speed * RUSH_SPEED
		end
	else
		self:set_position(x + self.rush_x, y + self.rush_y)
		if self.left <= 0 then
			self.doing_now, self.left = "drifting", RESTS
		end
	end
end

return Atomic
