--!strict
-- A bug a Kago lets out pounces on Samus: each of its jumps comes down where she will be, and it hardly rests between them.
local samus = require("code/samus.luau")

local KagoBug = {}

-- What pulls it down, as its data has it; the least and the most it jumps up by, and how far over her it means to go.
local GRAVITY, LEAST_UP, MOST_UP, OVER = 0.875, 8, 13, 12
-- The fastest it goes across, and the longest it rests, in updates.
local FASTEST, RESTS = 4.5, 1

function KagoBug.behave(self, room)
	if self:doing() == "waiting" and self:wait() > RESTS then
		self:set_wait(RESTS)
	end
	self:base_behave(room)
end

function KagoBug.jump(self, room)
	self:base_jump(room)
	local player = room:player()
	local x, y = self:position()
	local _, her_y = player:position()
	local up = math.clamp(math.sqrt(2 * GRAVITY * math.max(0, y - her_y + OVER)), LEAST_UP, MOST_UP)
	-- Up, and down again to her height or to where it jumped from, whichever is higher.
	local top = up * up / (2 * GRAVITY)
	local updates = up / GRAVITY + math.sqrt(2 * math.max(1, top - math.max(0, y - her_y)) / GRAVITY)
	local across = (samus.across_in(player, updates) - x) / updates
	self:set_velocity(math.clamp(across, -FASTEST, FASTEST), -up)
end

return KagoBug
