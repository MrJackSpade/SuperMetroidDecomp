--!strict
-- The quick morph: item cancel and down held together roll her up out of standing, a run, a jump, a fall or a stop at a wall,
-- unless MORPH has a button, when nothing else rolls her up.
local QuickMorph = {}

function QuickMorph.settle(_self, intents, situation, scheme)
	if scheme.morph or not situation.may_crawl or not (intents.item_cancel.held and intents.down.held) then
		return {}
	end
	local state, aim = situation.state, situation.aim
	local fits = state == "falling"
		or (state == "standing" and aim == "forward")
		or (state == "running" and aim == "diagonal_down")
		or (state == "jumping" and (aim == "down" or aim == "diagonal_down" or (aim == "forward" and situation.arm == "out")))
		or (state == "wall_stopped" and situation.facing == "left" and aim == "diagonal_down")
	return { morph = { held = false, pressed = fits, x = 0, y = 0 } }
end

return QuickMorph
