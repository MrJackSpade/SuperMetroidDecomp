--!strict
-- What the Rio, the Holtz and the Geruta share: a swoop that meets Samus where she will be, and a climb back above her.
local samus = require("code/samus.luau")

local Swoop = {}

-- How fast the climb goes across.
local CLIMBS = 1.5
-- How far ahead of her it aims at most, in pixels.
local AHEAD = 160

-- Has a swoop just begun meet her: it goes down at its speed, slowing by its lift each update, and
-- across no faster than the fastest given.
function Swoop.aim(self, lift, fastest)
	local x = self:position()
	local _, down = self:velocity()
	local below = math.max(0, self:player_down())
	-- As it reaches her height, or its lowest where that is above her.
	local left = down * down - 2 * lift * below
	local updates = math.max(8, (down - math.sqrt(math.max(0, left))) / lift)
	local target = samus.across_in(self:room():player(), updates, AHEAD)
	self:set_velocity(math.clamp((target - x) / updates, -fastest, fastest), down)
end

-- Has it climb toward the ceiling above her.
function Swoop.climb(self)
	local _, up = self:velocity()
	local across = self:player_across()
	self:set_velocity(if math.abs(across) < 8 then 0 else math.sign(across) * CLIMBS, up)
end

return Swoop
