--!strict
-- A Kzan waits until Samus is about to go beneath it, and then drops. One stood under and stepped back from can be baited.
-- One she stands on drops as the game's own does, and takes her down with it (#5915).
local samus = require("code/samus.luau")

local Kzan = {}

-- How nearly beneath it she must be going to be, and what its fall gains each update, as its data has it.
local BENEATH, GAINS = 20, 0.0625

-- How far above its top her feet may be and she still stands on it, as the game's own Kzan reckons it.
local STANDING = 5

local function will_hit_her(self)
	local x = self:position()
	local down = self:player_down()
	if down <= 0 then
		return false
	end
	local speed = self:fall_speed()
	local updates = (math.sqrt(speed * speed + 2 * GAINS * math.min(down, self:fall_distance())) - speed) / GAINS
	return math.abs(samus.across_in(self:room():player(), updates) - x) <= BENEATH
end

function Kzan.behave(self)
	-- One without power has nowhere to fall.
	if self:doing() == "waiting_to_fall" and self:fall_distance() > 0 and self:wait() <= 1
		and not self:is_ridden_by_player(STANDING) and not will_hit_her(self) then
		self:set_wait(1)
		return
	end
	self:base_behave()
end

return Kzan
