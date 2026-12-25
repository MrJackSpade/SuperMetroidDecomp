--!strict
-- Redux's moves that the player asks for by an intent of the mod's own (controls/intents.json): the game asks whether she makes
-- each, and she does while it is asked for. Which presses ask for one is a rule of the controls (controls/rules/).
local Moves = {}

-- Crouched, she is carried off backward in a damage boost.
function Moves.backflip(room: Room, _beneath: boolean): boolean
	return room:player():holds("backflip")
end

-- A bomb laid on the ground goes off on the next update, and does not throw her.
function Moves.instant_bomb(room: Room, _beneath: boolean): boolean
	return room:player():holds("instant_bomb")
end

return Moves
