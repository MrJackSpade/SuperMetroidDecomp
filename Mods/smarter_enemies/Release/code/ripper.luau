--!strict
-- A Ripper turns back once Samus has passed it. It keeps its height and its speed.
local Ripper = {}

-- How nearly level she must be, how far past it, and how many updates lie between one such turn and the next.
local LEVEL, PASSED, PAST, BETWEEN = 40, 32, 96, 120

function Ripper.on_enter_room(self)
	self:base_on_enter_room()
	self.wait = 0
end

function Ripper.behave(self)
	self:base_behave()
	self.wait -= 1
	local away = math.abs(self:player_across())
	if self.wait > 0 or self:latched_field() or self:player_is_ahead() or away < PASSED or away > PAST or not self:player_within_down(LEVEL) then
		return
	end
	self.wait = BETWEEN
	self:set_facing(self:toward_player())
	self:show_heading()
end

return Ripper
