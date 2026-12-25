--!strict
-- A ninja Space Pirate throws its claws where Samus will land, and kicks her if she stays close.
local NinjaPirate = {}

-- How close she stays, how nearly level, and for how many updates, before it kicks.
local CLOSE, LEVEL, STAYS = 64, 40, 24
-- How far off it throws at one in the air, how many updates lie between throws, and how high above the floor one goes.
local FURTHEST, BETWEEN, ABOVE_FLOOR = 176, 48, 8

function NinjaPirate.on_enter_room(self)
	self:base_on_enter_room()
	self.stayed, self.wait, self.lands = 0, 0, false
end

function NinjaPirate.behave(self)
	local before = self:playing()
	self:base_behave()
	self.wait -= 1
	self.stayed = if self:player_within(CLOSE, LEVEL) then self.stayed + 1 else 0
	local doing = self:doing()
	if (doing ~= "active" and doing ~= "ready") or self:playing() ~= before then
		return
	end
	local side = self:facing_samus()
	if self.stayed >= STAYS then
		self.stayed = 0
		self:play(self:sided("kick", side), true)
	elseif doing == "active" and self.wait <= 0 and self:player_within_across(FURTHEST) and not self:room():player():is_on_ground() then
		self.wait, self.lands = BETWEEN, true
		self:play(self:sided("claw_attack", side), true)
	end
end

function NinjaPirate.fire(self, shot, x, y, across, down, keeps_part_pixel)
	if self.lands then
		y = math.max(y, self:floor_y() + ABOVE_FLOOR)
	end
	self.lands = false
	return self:base_fire(shot, x, y, across, down, keeps_part_pixel)
end

return NinjaPirate
