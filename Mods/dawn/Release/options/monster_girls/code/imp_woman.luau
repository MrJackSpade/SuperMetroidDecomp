--!strict
-- The imp-woman of HR & Legal: she paces back and forth, throws her pen at whoever comes level with her, and strikes with her
-- tail at whoever comes close.
local Imp = {}

-- How near across she strikes from and throws from, and how nearly level the player must be, in pixels.
local STRIKES, THROWS, LEVEL = 27, 110, 40
-- How many updates she waits between attacks, and how fast her pen flies.
local RESTS, PEN_SPEED = 45, 4
-- Where the pen leaves her hand, ahead of her middle and above it: a player who kneels is under it.
local HAND_AHEAD, HAND_UP = 30, 12

-- How far to either side of her place she paces, how fast, and how long she stands at each end before she turns.
local PACES, WALK_SPEED, STANDS = 56, 0.4, 50

local function side(self)
	return if self:player_across() < 0 then "left" else "right"
end

local function stand(self)
	self.acting = false
	self:set_facing(side(self))
	self:play("idle_" .. side(self))
end

-- Paces a step, or stands out her pause at the end of her stretch; a wall ends it early.
local function pace(self)
	if self.pause > 0 then
		self.pause -= 1
		if self.pause == 0 then
			self.way = -self.way
		else
			self:play("idle_" .. self:facing())
			return
		end
	end
	local facing = if self.way < 0 then "left" else "right"
	self:set_facing(facing)
	self:play("walking_" .. facing)
	local stopped = self:move_across_by(self.way * WALK_SPEED)
	local x = self:position()
	if stopped or (x - self.home) * self.way >= PACES then
		self.pause = STANDS
	end
end

function Imp.on_enter_room(self)
	self.home = self:position()
	self.way, self.pause = -1, 0
	self.rest = 0
	stand(self)
end

function Imp.on_cue(self, cue)
	if cue == "throw_pen" then
		local x, y = self:position()
		local way = if self:facing() == "left" then -1 else 1
		self:fire("pen", x + way * HAND_AHEAD, y - HAND_UP, way * PEN_SPEED, 0)
	elseif cue == "done" then
		self.rest = RESTS
		stand(self)
	else
		self:base_on_cue(cue)
	end
end

function Imp.behave(self)
	if self.acting then
		return
	end
	if self.rest > 0 then
		self.rest -= 1
		stand(self)
		return
	end
	local attack = if self:player_within(STRIKES, LEVEL) then "stab_" elseif self:player_within(THROWS, LEVEL) then "throw_" else nil
	if attack then
		self.acting = true
		self:set_facing(side(self))
		self:play(attack .. side(self), true)
	else
		pace(self)
	end
end

return Imp
