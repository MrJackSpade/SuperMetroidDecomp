--!strict
-- She is let out of a shinespark's crash, at rest where it held her: falling from her next update.
local Dropped = {}

function Dropped.enter(self: State)
	self:set_look("falling")
	local samus = self:player()
	samus:set_spark_glow(1)
	samus:set_spark_glow_counts(true)
end

function Dropped.move(self: State)
	self:finish()
end

return Dropped
