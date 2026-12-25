--!strict
-- A Rio swoops where Samus will be, from half as far again as the game's own (its reach, in enemies/rio.json), and settles
-- again above her.
local samus = require("code/samus.luau")
local swoop = require("code/swoop.luau")

local Rio = {}

-- What slows its swoop each update, as its data has it, and how far ahead of her it aims as it drifts, in updates.
local LIFT, AHEAD = 0.09375, 20
-- The fastest its swoop goes across: enough to come down at the end of its reach.
local FASTEST = 4.5

function Rio.target(self)
	return samus.place_in(self:room():player(), AHEAD)
end

function Rio.behave(self)
	local before = self:doing()
	if before == "climbing" then
		swoop.climb(self)
	end
	self:base_behave()
	if before == "waiting" and self:doing() == "swooping" then
		swoop.aim(self, LIFT, FASTEST)
	end
end

return Rio
