--!strict
-- A Geega flies at the height from which its dip meets Samus.
local samus = require("code/samus.luau")

local Geega = {}

-- How far its dip takes it down, how fast it changes its height, and how far from its pipe's at most.
local DIP, CHANGES, FURTHEST = 41, 1, 48

function Geega.behave(self)
	if self:doing() == "flying" then
		local x, y = self:position()
		local _, pipe = self:pipe()
		local player = self:room():player()
		local wanted = math.clamp(samus.down_in(player, 16) - DIP, pipe - FURTHEST, pipe + FURTHEST)
		self:set_position(x, y + math.clamp(wanted - y, -CHANGES, CHANGES))
	end
	self:base_behave()
end

return Geega
