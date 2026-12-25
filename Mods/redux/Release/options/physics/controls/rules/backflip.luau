--!strict
-- The backflip: crouched and aiming up, the run and the jump held together, once nothing pressed afresh has turned, raised or
-- curled her.
local Backflip = {}

function Backflip.settle(_self, intents, situation)
	local behind = if situation.facing == "right" then intents.left else intents.right
	return {
		backflip = situation.state == "crouching"
			and situation.aim == "up"
			and intents.run.held
			and intents.jump.held
			and not (intents.up.pressed or intents.down.pressed or behind.pressed),
	}
end

return Backflip
