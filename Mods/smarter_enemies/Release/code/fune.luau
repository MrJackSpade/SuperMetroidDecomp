--!strict
-- A Fune or a Namihe keeps its fireball until it will meet Samus.
local samus = require("code/samus.luau")

local Fune = {}

-- How far off it spits at her, and how nearly in its line she must be.
local FURTHEST, IN_LINE = 256, 24

function Fune.behave(self)
	-- Ready to spit: a Fune by its beat, a Namihe always.
	if not self:spitting() and self:cooldown() <= 1 then
		local _, y = self:position()
		local updates = math.abs(self:player_across()) / self:launch_speed()
		local off = samus.down_in(self:room():player(), math.min(24, updates)) - y
		if not self:player_ahead_within(FURTHEST) or math.abs(off) > IN_LINE then
			return
		end
	end
	self:base_behave()
end

return Fune
