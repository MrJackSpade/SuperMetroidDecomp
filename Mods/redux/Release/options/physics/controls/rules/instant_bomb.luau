--!strict
-- The instant bomb: down held in the ball.
local InstantBomb = {}

function InstantBomb.settle(_self, intents, situation)
	return { instant_bomb = situation.form == "crawling" and intents.down.held }
end

return InstantBomb
