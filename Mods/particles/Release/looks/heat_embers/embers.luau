--!strict
-- Embers rising through the air of a room whose heat burns: now and then one comes up from the bottom of the view, swaying
-- as it goes, each living a while of its own.
local Embers = {}

-- A number from low to just under high, by the look's own chance.
local function between(look, low: number, high: number): number
	return low + look:random() * (high - low)
end

function Embers.step(self)
	if self:random() >= 0.12 then
		return
	end
	local view = self:room():view()
	self:throw("ember", between(self, view.x, view.x + view.width), view.y + view.height - 1, between(self, -0.15, 0.15), -between(self, 0.4, 0.9),
		{ life = 90 + self:random_below(71), sway = between(self, 1, 3) })
end

return Embers
