--!strict
-- A walking Space Pirate keeps its distance from Samus, and fires at the height she is at.
local laser = require("code/pirate_laser.luau")

local WalkingPirate = {}

-- How near her it backs off, for how many updates, and how far above or below it she may be for it to fire.
local TOO_NEAR, BACKS_OFF, LEVEL = 72, 60, 40

WalkingPirate.fire = laser.fire

function WalkingPirate.on_enter_room(self)
	self:base_on_enter_room()
	self.backing_off = 0
end

function WalkingPirate.is_level_with_samus(self)
	return self.backing_off <= 0 and self:player_within_down(LEVEL) and self:has_clear_line_to_player()
end

function WalkingPirate.on_cue(self, cue)
	-- As a volley ends and it chooses what to do next.
	if cue == "choose" and self:player_within_across(TOO_NEAR) then
		self.backing_off = BACKS_OFF
	end
	self:base_on_cue(cue)
end

function WalkingPirate.behave(self)
	self.backing_off -= 1
	self:base_behave()
end

return WalkingPirate
