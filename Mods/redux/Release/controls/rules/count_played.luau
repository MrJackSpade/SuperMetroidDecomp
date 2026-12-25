--!strict
-- Counts the updates played, for the REDUX scheme (controls/played.luau). It asks for nothing.
local played = require("controls/played.luau")

local CountPlayed = {}

function CountPlayed.settle(_self, _intents, _situation)
	played.updates += 1
	return {}
end

return CountPlayed
