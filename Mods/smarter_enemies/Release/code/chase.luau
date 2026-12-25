--!strict
-- How the bugs that live in pipes fly after Samus once they are out: they bend toward where she is, so that one that has flown past
-- her comes round again.
local Chase = {}

-- How quickly one bends across, and up or down, in pixels an update an update.
local BENDS, LIFTS = 0.09, 0.07
-- How fast up or down one goes at most, for how fast it flies.
local CLIMBS = 0.75

-- Begins a chase, the way it faces and as fast as it flies.
function Chase.begin(self, speed)
	self.across = if self:facing() == "left" then -speed else speed
	self.down = 0
end

-- Flies on for an update from a place, toward her, some way above or below her. Gives whether it now goes the other way.
function Chase.fly(self, from_x, from_y, speed, aside)
	local her_x, her_y = self:room():player():position()
	self.across = math.clamp(self.across + math.sign(her_x - from_x) * BENDS, -speed, speed)
	local down = her_y + aside - from_y
	-- It slows as it comes level with her, and does not swing about her height.
	local wanted = math.clamp(down * 0.1, -speed * CLIMBS, speed * CLIMBS)
	self.down += math.clamp(wanted - self.down, -LIFTS, LIFTS)
	self:set_position(from_x + self.across, from_y + self.down)
	local side = if self.across < 0 then "left" else "right"
	if side ~= self:facing() then
		self:set_facing(side)
		return true
	end
	return false
end

return Chase
