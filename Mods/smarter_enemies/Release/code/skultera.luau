--!strict
-- A Skultera that has Samus level with it turns to her and swims at her twice as fast.
local Skultera = {}

-- How far off it sees her, how nearly level she must be, and how near is near enough not to turn about for, in pixels.
local SIGHT, LEVEL, NEAR = 144, 24, 24

function Skultera.behave(self)
	self:base_behave()
	if self:turning() or not self:player_within(SIGHT, LEVEL) or not self:has_clear_line_to_player() then
		return
	end
	if self:facing() == self:toward_player() then
		if self:go_across(if self:facing() == "left" then -self:speed() else self:speed()) then
			self:begin_turn()
		end
	elseif not self:player_within_across(NEAR) then
		self:begin_turn()
	end
end

return Skultera
