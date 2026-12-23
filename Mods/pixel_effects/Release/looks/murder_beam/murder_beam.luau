--!strict
-- The Murder Beam's charged shot, where it strikes, as benwolfram's pull request #5267 draws it: the game's own void, read by
-- whole pixels. The game's own look of the shot is not made (load_murder_beam); each shot handed is kept, and each frame its void
-- is drawn about the whole pixel it stands at, until the shot is gone.
local MurderBeam = {}

-- How far the void reaches from the shot's point, in pixels, as the game has it.
local REACH = 22

-- A shot of the beam as it comes into the room, its look made then: kept.
function MurderBeam.load_murder_beam(self, shot)
	if self.shots == nil then
		self.shots = {}
	end
	table.insert(self.shots, shot)
end

-- A frame: the void of each shot kept that is there, about the whole pixel it stands at; a shot gone is let go.
function MurderBeam.draw(self)
	local kept = self.shots
	if kept == nil then
		return
	end
	local pen = self:pen("void")
	local at = 1
	while at <= #kept do
		local shot = kept[at]
		if shot:gone() then
			table.remove(kept, at)
		else
			local x, y = shot:position()
			x, y = math.floor(x), math.floor(y)
			pen:carry("centre", x, y)
			pen:rect(x - REACH, y - REACH, REACH * 2, REACH * 2)
			at += 1
		end
	end
end

return MurderBeam
