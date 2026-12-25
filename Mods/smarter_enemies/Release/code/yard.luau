--!strict
-- A Yard on Samus's floor turns to her and creeps up on her for as long as she looks the other way.
local Yard = {}

-- How far off it minds her, how nearly level she must be, how near is near enough not to turn about for, and how many updates
-- lie between turns.
local SIGHT, LEVEL, NEAR, BETWEEN = 176, 40, 16, 40

function Yard.on_enter_room(self)
	self:base_on_enter_room()
	self.wait = 0
end

function Yard.behave(self)
	self:base_behave()
	self.wait -= 1
	if self:mood() ~= "calm" or self:doing() ~= "crawling" or self:player_faces_it() or not self:player_within(SIGHT, LEVEL) then
		return
	end
	if string.sub(self:way(), 1, 5) ~= "floor" then
		return
	end
	if self:faces() == self:toward_player() then
		self:crawl()
	elseif self.wait <= 0 and not self:player_within_across(NEAR) then
		self.wait = BETWEEN
		self:turn_shell_round()
	end
end

return Yard
