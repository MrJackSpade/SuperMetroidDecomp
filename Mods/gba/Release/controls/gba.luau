--!strict
-- What the GBA scheme's inputs mean. Between updates it keeps the diagonal the AIM button has chosen.
local Gba = {}

function Gba.step(self, inputs)
	-- AIM aims up at first. Down, once pressed, has it aim down, and up has it aim up again, for as long as AIM is held.
	if not inputs.aim.held then
		self.diagonal = nil
	elseif inputs.down.held then
		self.diagonal = "down"
	elseif inputs.up.held or not self.diagonal then
		self.diagonal = "up"
	end

	-- She runs wherever she goes, unless WALK is held.
	local runs = (inputs.left.held or inputs.right.held) and not inputs.run.held

	return {
		up = inputs.up,
		down = inputs.down,
		left = inputs.left,
		right = inputs.right,
		use_in_hand = inputs.attack,
		jump = inputs.jump,

		angle_up = self.diagonal == "up",
		angle_down = self.diagonal == "down",

		ready_ammunition = inputs.ready,
		item_select = inputs.item_select,
		use_xray = inputs.xray,
		use_grapple = inputs.grapple,
		morph = inputs.morph,

		run = runs,
		toggle_run = inputs.toggle_run,
	}
end

return Gba
