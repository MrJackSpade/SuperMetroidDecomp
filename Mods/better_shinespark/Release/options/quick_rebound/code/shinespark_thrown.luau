--!strict
-- She is thrown back off the wall a shinespark struck, as a hit's knockback throws her but unhurt, and is then free.
local Thrown = {}

local THROWN_UPDATES = 8

-- Her speed back from the wall and up as she is thrown, and how much less each is an update later.
local BACK, BACK_LOST, UP, UP_LOST = 4, 0.375, 2, 0.25

function Thrown.enter(self: State)
	local samus = self:player()
	self.away = if samus:facing() == "right" then -1 else 1
	self.thrown = 0
	self:set_look("knocked_back")
	samus:set_spark_glow(1)
	samus:set_spark_glow_counts(true)
end

function Thrown.move(self: State)
	local samus = self:player()
	samus:move_across(self.away * (BACK - BACK_LOST * self.thrown))
	samus:move_down(-(UP - UP_LOST * self.thrown))
	self.thrown += 1
	if self.thrown >= THROWN_UPDATES then
		self:finish()
	end
end

return Thrown
