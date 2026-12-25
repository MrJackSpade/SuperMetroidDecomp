--!strict
-- A Geega flies out of its pipe after Samus, turning as she gets past it.
local chase = require("code/chase.luau")

local Geega = {}

function Geega.on_enter_room(self)
	self:base_on_enter_room()
	-- The way its pipe opens, which it watches for her by once it is back in it.
	self.opens = self:facing()
	self.chasing = false
end

function Geega.behave(self)
	if self.chasing then
		if self:gone_back_to_pipe() then
			self.chasing = false
			self:set_facing(self.opens)
			self:play(self:flying(), true)
			return
		end
		local x, y = self:position()
		if chase.fly(self, x, y, self:speed(), 0) then
			self:play(self:flying(), true)
		end
		return
	end
	self:base_behave()
	if self:doing() == "flying" then
		self.chasing = true
		chase.begin(self, self:speed())
	end
end

return Geega
