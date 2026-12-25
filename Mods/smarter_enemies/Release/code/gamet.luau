--!strict
-- The five Gamets spread further above and below Samus, and fly after her, turning as she gets past them, each keeping to its own
-- height about her.
local chase = require("code/chase.luau")

local Gamet = {}

-- Where each of the five spreads to for the height they rose to: twice as far as they would of themselves.
local SPREAD = { [0] = 0, -32, -64, 32, 64 }
-- How fast one goes there, and how much of that it keeps to about her as it flies.
local SPREADS, KEEPS = 1, 0.25

function Gamet.behave(self)
	local before = self:doing()
	local x, y = self:position()
	if before == "waiting_to_fly" then
		local wanted = self:rose_to() + SPREAD[self:place()]
		y += math.clamp(wanted - y, -SPREADS, SPREADS)
		self:set_position(x, y)
	end
	-- The game's own flies it straight on, and has it back in its pipe once it is out of view.
	self:base_behave()
	if self:doing() ~= "flying" then
		return
	end
	if before ~= "flying" then
		chase.begin(self, self:speed())
	elseif chase.fly(self, x, y, self:speed(), SPREAD[self:place()] * KEEPS) then
		self:play(`flying_{self:facing()}`)
	end
end

return Gamet
