--!strict
-- A wall Space Pirate climbs to Samus's height, and fires and leaps while she is in the air.
local laser = require("code/pirate_laser.luau")

local WallPirate = {}

-- How nearly level she must be, and how many updates it waits for her to jump before it goes anyway.
local LEVEL, WAITS = 32, 75

WallPirate.fire = laser.fire

function WallPirate.on_enter_room(self)
	self:base_on_enter_room()
	self.waited = 0
end

function WallPirate.on_cue(self, cue)
	self:base_on_cue(cue)
	if cue == "choose_climb" then
		self:set_climbs_up(self:player_down() < 0)
		self:play(self:climb_timeline(), true)
	end
end

function WallPirate.behave(self)
	if self:doing() == "climbing" and self:player_within_down(LEVEL) and self:room():player():is_on_ground() then
		self.waited += 1
		if self.waited < WAITS then
			return
		end
	end
	self.waited = 0
	self:base_behave()
end

return WallPirate
