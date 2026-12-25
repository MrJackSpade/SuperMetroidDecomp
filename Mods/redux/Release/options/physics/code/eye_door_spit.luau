--!strict
-- An eye door's spit bursts as its eye is destroyed ($86:B704). The cartridge's flies on until it meets terrain, its burst
-- written to another shot ($86:B6B9).
local Spit = {}

function Spit.before_travel(self, room)
	local flying = self:flying()
	self:base_before_travel(room)
	local eye = self:launcher()
	if flying and self:flying() and eye and eye:is_destroyed() then
		self:burst()
	end
end

return Spit
