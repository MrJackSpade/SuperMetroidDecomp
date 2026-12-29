--!strict
-- A Zeb or a Zebbo rises out of its pipe to the height Samus will be at, and flies after her, turning as she gets past it.
local samus = require("code/samus.luau")
local chase = require("code/chase.luau")

local PipeBug = {}

-- How far ahead it reckons at most as it rises, in updates, and how fast it flies.
local FURTHEST, FLIES = 24, 2

function PipeBug.target(self)
	local player = self:room():player()
	local x, y = player:position()
	if self:doing() == "emerging" then
		y = math.round(samus.down_in(player, math.min(FURTHEST, math.abs(self:player_across()) / FLIES)))
	end
	return x, y
end

function PipeBug.behave(self)
	local before = self:doing()
	local x, y = self:position()
	-- The game's own flies it straight on, and has it back in its pipe once it is out of view.
	self:base_behave()
	if self:doing() ~= "flying" then
		return
	end
	if before ~= "flying" then
		chase.begin(self, FLIES)
	elseif chase.fly(self, x, y, FLIES, 0) then
		self:play(`shooting_{self:facing()}`)
	end
end

return PipeBug
