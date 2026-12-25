--!strict
-- A Squeept waits in the lava until a leap can meet Samus, and leaps where she is going. The leap goes over the rock
-- between the pools and comes down in lava, in its own pool or another, from which it leaps next.
local samus = require("code/samus.luau")

local Squeept = {}

-- How far across it looks for her, in pixels, and how many updates lie between one look and the next.
local SIGHT, LOOK_EVERY = 176, 6
-- The leaps it can make: the least and the greatest speed up, which are the game's own, the step between, and the fastest across.
local SLOWEST, FASTEST, STEP, FASTEST_ACROSS = 5, 8, 0.5, 2.25
-- The gravity its data gives it.
local GRAVITY = 0.21875
-- How far from her middle it still touches her.
local TOUCHES = 10
-- How far its sides may brush the rock beside a pool.
local BRUSHES = 6
-- How far above its place there is only air, from which it feels down for the rock.
local ABOVE = 140

function Squeept.on_enter_room(self)
	self:base_on_enter_room()
	self.rock = {}
	self.pause = 0
	self.across = 0
end

-- It moves by its hurtbox, as it has no body of its own to meet the rock with.
function Squeept.moving_body(_self)
	return "Hurtbox"
end

-- Where the middle of it would stop, all of it coming down at a place across the room; nil where nothing stops it.
local function whole_at(self, x)
	local column = math.floor(x / 4)
	local known = self.rock[column]
	if known == nil then
		local at_x, at_y = self:position()
		local _, home = self:placed()
		self:set_position(column * 4 + 2, home - ABOVE)
		local stopped = self:move_down(ABOVE - 32)
		local _, rested = self:position()
		self:set_position(at_x, at_y)
		known = if stopped then rested else false
		self.rock[column] = known
	end
	return known or nil
end

-- The same but for its sides, which may brush the rock; nil over a pool.
local function rock_at(self, x)
	local left, right = whole_at(self, x - BRUSHES), whole_at(self, x + BRUSHES)
	return if left and right then math.max(left, right) else nil
end

-- Whether a leap from a place across at these speeds clears the rock and comes down in lava.
local function is_clear(self, from, speed_across, speed_up)
	local _, home = self:placed()
	local x, height, speed = from, 0, speed_up
	local width = self:room():size()
	repeat
		x += speed_across * 3
		height += speed * 3 - GRAVITY * 3
		speed -= GRAVITY * 3
		if x < 24 or x > width - 24 then
			return false
		end
		local rock = rock_at(self, x)
		if rock and home - height > rock then
			return false
		end
	until height <= 0 and speed < 0
	return rock_at(self, x) == nil
end

-- The leap that meets Samus soonest: where it begins and its speeds; nil where none does.
local function best_leap(self)
	local player = self:room():player()
	local home_x, home_y = self:placed()
	local _, her_y = player:position()
	local height = home_y - her_y
	if height < 24 then
		return nil
	end
	local soonest, found = math.huge, nil
	for speed = SLOWEST, FASTEST, STEP do
		local left = speed * speed - 2 * GRAVITY * height
		if left >= 0 then
			for _, turn in { -1, 1 } do
				-- As it passes her height going up, and again coming down.
				local updates = (speed + turn * math.sqrt(left)) / GRAVITY
				if updates < soonest then
					local target = samus.across_in(player, updates)
					-- Through her middle, or else just near enough to touch her on its own side.
					local near = target - math.sign(target - home_x) * TOUCHES
					for _, aim in { target, near } do
						for from = home_x - 20, home_x + 20, 10 do
							local across = (aim - from) / updates
							if updates < soonest and math.abs(across) <= FASTEST_ACROSS and rock_at(self, from) == nil and is_clear(self, from, across, speed) then
								soonest, found = updates, { from = from, across = across, up = speed }
							end
						end
					end
				end
			end
		end
	end
	return found
end

function Squeept.behave(self)
	if self:doing() == "begin_leap" then
		self.across = 0
		self.pause -= 1
		if self.pause > 0 or not self:player_within_across(SIGHT) then
			return
		end
		local leap = best_leap(self)
		if not leap then
			self.pause = LOOK_EVERY
			return
		end
		local _, y = self:position()
		self:set_position(leap.from, y)
		self:base_behave()
		self:set_velocity(0, -leap.up)
		self.across = leap.across
		return
	end
	self:base_behave()
	local x, y = self:position()
	if self:doing() == "begin_leap" then
		-- Back in the lava, where the game puts it at its place again: its place is now where it came down.
		local _, home = self:placed()
		self:set_placed(math.floor(self.came_down), home)
		self:set_position(self.came_down, y)
		self.pause = 20 + self:room():random_below(40)
	else
		self:set_position(x + self.across, y)
		self.came_down = x + self.across
	end
end

return Squeept
