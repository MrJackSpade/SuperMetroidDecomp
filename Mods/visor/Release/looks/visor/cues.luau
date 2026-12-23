--!strict
-- The timings of the visor's answers to a hit and to low energy, as pull request #5097 has them, each by the update.
local Cues = {}

-- How many updates a hit's tear lasts, and the map's dropout after a hit at low energy, its power-on settled by its end.
Cues.TEAR = 3
Cues.DROPOUT = 3 + 2 + 36

-- How many updates apart the map dims to save power at low energy, and how long it stays dim; and how many updates the alarm holds at
-- its peak after a hit at low energy, and takes to settle back.
local RATION, RATION_DIM = 300, 5
local HOLD, HOLD_EASE = 30, 12
Cues.HELD = HOLD + HOLD_EASE

-- How hard a hit tears the HUD so many updates after it, given how hard it tears at first; nil once it is over.
function Cues.tear(updates: number?, strength: number): number
	return if updates and updates < Cues.TEAR then strength * (1 - updates / Cues.TEAR) else 0
end

-- How long ago the map began to power on, in seconds, so many updates after a hit at low energy, while it drops out: hidden for two
-- updates after the tear, then powered on again from nothing. Nil once it is back at rest.
function Cues.dropout(updates: number?): number?
	if updates == nil or updates < Cues.TEAR or updates >= Cues.DROPOUT then
		return nil
	end
	return if updates < Cues.TEAR + 2 then -1 else (updates - Cues.TEAR - 2) / 60
end

-- How bright the map is at low energy: now and then dimmed a moment, as if power were saved for life support.
function Cues.ration(updates: number): number
	return if updates % RATION < RATION_DIM then 0.45 else 1
end

-- Low energy's alarm so many updates after a hit at low energy, nil for none, given how it beats: held at its peak, then eased back.
function Cues.held(updates: number?, beat: number): number
	if updates == nil or updates >= Cues.HELD then
		return beat
	elseif updates < HOLD then
		return 1
	end
	local t = (updates - HOLD) / HOLD_EASE
	return 1 + (beat - 1) * t * t * (3 - 2 * t)
end

return Cues
