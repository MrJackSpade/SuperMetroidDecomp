--!strict
-- The shimmer of a hot room's air, in the game's place where the room places its own: its pens' shaders draw it, over all the
-- display shows, from the time the game would have made its own shimmer. With the effects in depth off this look is not
-- shown, and the game's own shimmer is made, which sways what lies behind the room as the cartridge does.
local Shimmer = {}

-- The room the look was last shown in, and whether the game would have made its shimmer there.
local kept: any = nil
local shimmers = false

-- Begins again where the look is shown in a room it was not shown in before.
local function begin(look)
	local room = look:room()
	if room == kept then
		return
	end
	kept = room
	shimmers = false
end

-- The game's own shimmer of the room's air, which this look takes the place of: it shimmers from now on.
function Shimmer.load_heat_shimmer(self, thing)
	begin(self)
	shimmers = true
end

-- Its pens draw over all the display shows where the room shimmers, and nothing where it does not.
function Shimmer.draw(self)
	begin(self)
	self:pen("near"):set_shown(shimmers)
	self:pen("far"):set_shown(shimmers)
end

return Shimmer
