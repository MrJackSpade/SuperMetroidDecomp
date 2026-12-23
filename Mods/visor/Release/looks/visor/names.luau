--!strict
-- The name of the area, the station or the boss she has come to, drawn on the visor as the game says it shows now: its lines, its letters
-- settling, its rules drawing outward, where it stands. Each letter has a dark edge and a shadow down and to the right, so that it reads over a bright
-- room; the glass lights it as a part of its own and closes it over its last updates; and the visor sounds as it reads whole.
local Names = {}

-- The sound that lands with the name of a place, the map's chime, and with a boss's, a heavy rumble, and how many times as loud as it is
-- each is heard.
local PLACE_SOUND, BOSS_SOUND = { sound = "samus_map_expand", gain = 2.4 }, { sound = "enemy_heavy_rumble", gain = 5.5 }

-- How many of the updates a name shows for it powers off in.
local OFF_UPDATES = 6

-- Where each dark copy behind a line lies from it, a pixel about it all round and a shadow two more down and right; and how dark each is.
local BACKING = {
	{ -1, -1 }, { 0, -1 }, { 1, -1 }, { -1, 0 }, { 1, 0 }, { -1, 1 }, { 0, 1 }, { 1, 1 },
	{ 2, 1 }, { 1, 2 }, { 2, 2 }, { 3, 2 }, { 2, 3 }, { 3, 3 },
}
local DARK = 0.6

export type State = { sounded: boolean }

function Names.new(): State
	return { sounded = false }
end

-- One update on, the name as it shows now, nil for none: its sound lands as it first reads whole, where the glass shows it. With the
-- option VISOR NAMES off, by which it shows none, there is none.
function Names.step(names: State, look, name)
	if name == nil then
		return
	elseif not name.reads then
		names.sounded = false
	elseif not names.sounded then
		names.sounded = true
		if look:pen("glass"):value("names") > 0 then
			local sound = if name.boss then BOSS_SOUND else PLACE_SOUND
			look:play_sound(sound.sound, sound.gain)
		end
	end
end

-- Draws the name as it shows now, and returns what it covers, with how long it has shown and since when it has powered off, in seconds.
function Names.draw(look, name): { x: number, y: number, width: number, height: number, on: number, off: number }
	local marks = look:pen("marks")
	-- Every line's dark lies under them all.
	marks:tint(0, 0, 0, DARK)
	for _, line in name.lines do
		for _, way in BACKING do
			marks:words(line.text, line.x + way[1], line.y + way[2], line.lettering)
		end
	end
	for _, line in name.lines do
		marks:tint(line.colour.red, line.colour.green, line.colour.blue)
		marks:words(line.text, line.x, line.y, line.lettering)
	end
	marks:tint(1, 1, 1)
	for _, rule in name.rules do
		marks:rect(rule.x, rule.y, rule.width, rule.height, name.rule_colour.red, name.rule_colour.green, name.rule_colour.blue)
	end

	local takes, off = name.takes, name.updates - (name.lasts - OFF_UPDATES)
	return {
		x = takes.x, y = takes.y, width = takes.width, height = takes.height,
		on = name.updates / 60, off = if off < 0 then -1 else off / 60,
	}
end

return Names
