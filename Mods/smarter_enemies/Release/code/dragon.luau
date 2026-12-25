--!strict
-- A Dragon comes up where it can reach Samus, faces her before each fireball and throws it where she is going. Hit, it goes
-- back under at once.
local samus = require("code/samus.luau")

local Dragon = {}

-- How far to either side of its place it swims, and how fast, in pixels; and how far from her it likes to come up.
local SWIMS, SWIM_SPEED, LIKES = 80, 1.5, 88
-- How much room it keeps from another Dragon.
local APART = 40
-- How far it rises, as the game's own does, and a little more: high enough to feel along its pool clear of the bed.
local FEELS_AT = 57
-- What pulls a fireball down, how fast at least it is thrown up, and how fast at most it goes across.
local PULL, LEAST_UP, FASTEST_ACROSS = 0.125, 3.75, 4

function Dragon.on_enter_room(self)
	self:base_on_enter_room()
	local x, y = self:position()
	self.home_y = y
	-- How far its pool reaches each way at the height it comes up to.
	self:set_position(x, y - FEELS_AT)
	self:move_across(-SWIMS)
	self.left = self:position()
	self:set_position(x, y - FEELS_AT)
	self:move_across(SWIMS)
	self.right = self:position()
	self:set_position(x, y)
	self.goal = nil
end

-- Whether another Dragon is in the way at a place across, or is on its way there.
local function is_taken(self, x)
	for _, other in self:room():enemies() do
		if other ~= self and other:data_file() == self:data_file() then
			local at = other:position()
			if math.abs(at - x) < APART then
				return true
			end
		end
	end
	return false
end

-- Where in its pool it comes up next.
local function choose_goal(self)
	local here = self:position()
	local room = self:room()
	local her = room:player():position()
	local best, goal = math.huge, here
	for x = self.left, self.right, 8 do
		if not is_taken(self, x) then
			local worth = math.abs(math.abs(x - her) - LIKES) + room:random_below(32)
			-- Not where it was seen last, where there is anywhere else.
			if math.abs(x - here) < 24 then
				worth += 64
			end
			if worth < best then
				best, goal = worth, x
			end
		end
	end
	return goal
end

-- Turns to face her. The game's own turns, wings and all, only on the turn it begins to rise, so it is given that turn and
-- then put back to what it was doing.
local function face_her(self)
	if self:facing() == self:toward_player() then
		return
	end
	local doing, wait = self:doing(), self:wait()
	self:set_doing("waiting_to_rise")
	self:set_wait(0)
	self:base_behave()
	self:set_doing(doing)
	self:set_wait(wait)
end

function Dragon.behave(self)
	local doing = self:doing()
	if doing == "waiting_to_rise" then
		if self.goal == nil then
			self.goal = if self:updates() == 0 then self:position() else choose_goal(self)
		end
		local x, y = self:position()
		self:set_position(x + math.clamp(self.goal - x, -SWIM_SPEED, SWIM_SPEED), y)
	else
		self.goal = nil
		if doing == "reattacking" or (doing == "attacking" and self:playing() ~= self:named("attack")) then
			face_her(self)
		end
	end
	self:base_behave()
end

-- The fireball it spits, thrown to come down where she will be.
function Dragon.fire(self, shot, x, y, _across, _down, keeps_part_pixel)
	local player = self:room():player()
	local _, her_y = player:position()
	local drop = her_y - y
	-- High enough to come down on her, however far above it she is.
	local up = math.max(LEAST_UP, math.sqrt(2 * PULL * math.max(0, 16 - drop)))
	local updates = (up + math.sqrt(up * up + 2 * PULL * drop)) / PULL
	local across = (samus.across_in(player, updates) - x) / updates
	return self:base_fire(shot, x, y, math.clamp(across, -FASTEST_ACROSS, FASTEST_ACROSS), -up, keeps_part_pixel)
end

function Dragon.on_hurt(self, _damage, _kinds, _from_x, _from_y, _part)
	self:base_on_hurt()
	local doing = self:doing()
	if self:energy() <= 0 or doing == "waiting_to_rise" or doing == "sinking" then
		return
	end
	local _, y = self:position()
	local risen = math.floor(self.home_y - y)
	if risen > 0 then
		self:set_doing("sinking")
		self:set_wait(risen)
		self:play(self:named("idle"))
	end
end

return Dragon
