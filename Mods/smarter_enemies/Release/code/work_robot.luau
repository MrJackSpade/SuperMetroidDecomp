--!strict
-- A Work Robot turns to Samus as it is about to fire, and fires the one of its lasers that goes at her.
local WorkRobot = {}

-- How far off it minds her, how nearly level she is for its level laser, and how many updates lie between turns.
local SIGHT, LEVEL, BETWEEN = 240, 24, 150
-- How far above its middle its laser leaves it.
local MUZZLE = 16

function WorkRobot.on_enter_room(self)
	self:base_on_enter_room()
	self.wait = 0
end

function WorkRobot.behave(self)
	self:base_behave()
	self.wait -= 1
end

function WorkRobot.on_cue(self, cue)
	if self:powered() and string.sub(cue, 1, 6) == "laser:" and self:player_within_across(SIGHT) then
		local side = self:toward_player()
		if self:facing() ~= side then
			if self.wait <= 0 then
				self.wait = BETWEEN
				self:set_facing(side)
				self:play(`facing_{side}_walking_forwards`, true)
			end
			return
		end
		local down = self:player_down() + MUZZLE
		local way = if math.abs(down) <= LEVEL then "level" elseif down < 0 then "up" else "down"
		if string.split(cue, ":")[2] ~= way then
			return
		end
	end
	self:base_on_cue(cue)
end

return WorkRobot
