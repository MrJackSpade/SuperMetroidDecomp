--!strict
-- A Skultera that sees Samus in its water turns to her and swims at her, twice as fast as it swims by and up or down to where she is,
-- and goes back to its own depth once it has lost her.
local Skultera = {}

-- How far off it sees her, across and up or down, and how near is near enough not to turn about for, in pixels.
local SIGHT, DEPTH, NEAR = 176, 128, 24
-- How fast it rises or sinks to her, and back to its own depth, in pixels an update.
local DIVES, RETURNS = 1.25, 0.5
-- How far under her middle it aims while she stands out of the water, in pixels: at her legs, which are in it.
local LEGS = 16

function Skultera.on_enter_room(self)
	self:base_on_enter_room()
	local _, y = self:position()
	self.line = y
end

function Skultera.behave(self)
	local _, y = self:position()
	local player = self:room():player()
	-- She is hunted while she is in the water with it.
	if not self:player_within(SIGHT, DEPTH) or not player:feet_are_in_liquid() or not self:has_clear_line_to_player() then
		self:base_behave()
		local off = self.line + self:bob() - y
		if math.abs(off) > 2 then
			self:go_down(math.sign(off) * RETURNS)
		end
		return
	end
	local _, her_y = player:position()
	local down = math.clamp(her_y + (if player:is_wholly_in_liquid() then 0 else LEGS) - y, -DIVES, DIVES)
	if self:doing() == "turning" then
		self:base_behave()
		self:go_down(down)
		return
	end
	self:go_down(down)
	local toward = self:facing() == self:toward_player()
	if not toward and not self:player_within_across(NEAR) then
		self:begin_turn()
		return
	end
	local speed = if toward then self:speed() * 2 else self:speed()
	if self:go_across(if self:facing() == "left" then -speed else speed) then
		self:begin_turn()
	end
end

return Skultera
