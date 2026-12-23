--!strict
-- A station's work as the visor shows it, where the escape's countdown stands: what it does on a row of its own, and under it a bar
-- filling a whole cell at a time, its percentage just after it. Where it tells that the work is done, in place of the station's
-- message, the bar flashes, its other words stand at 100% a while, and then it powers off.
local Bar = {}

-- What it is called for each station, by the station's message that says its work is done.
local WORDS: { [string]: { working: string, finished: string } } = {
	save_completed = { working = "station_saving", finished = "station_save_complete" },
	energy_recharge_completed = { working = "station_recharging", finished = "station_energy_full" },
	missile_recharge_completed = { working = "station_reloading", finished = "station_missiles_full" },
	map_data_access_completed = { working = "station_downloading", finished = "station_map_updated" },
}

-- The lettering of its words, where both fit across it and where they do not, each with the letters of it they are scrambled in as
-- they are typed; that of its percentage; and those of the percent sign, the sign itself and the dark it lies on.
local LARGE, LARGE_SCRAMBLED = "lettering/cut_4.json", "ABCDEFXZ"
local SMALL, SMALL_SCRAMBLED = "lettering/cut_7.json", "ABCDEFXZ"
local FIGURES = "messages/lettering/text_font.json"
local SIGN, SIGN_DARK = "hud/readout/percent.json", "hud/readout/percent_dark.json"

-- Its half width, its cells and how large each is, a pixel between them; how far down its percentage, its bar and its foot lie; and
-- the updates it takes to power on, flashes for, holds for and powers off in.
local HALF, CELLS, CELL_WIDTH, CELL_HEIGHT = 52, 18, 3, 4
local FIGURES_Y, BAR_Y, FOOT = 10, 12, 18
local POWER_ON, FLASH, HOLD, OFF = 12, 4, 150, 6
local FIGURES_X = -HALF + CELLS * (CELL_WIDTH + 1) - 1 + 3

-- The colours of its words and the part done, and of its percentage and the part last done; and the dark about it.
local COLOUR = { 1, 181 / 255, 0 }
local BRIGHT = { 1, 226 / 255, 160 / 255 }
local EDGE = 0.6

export type State = {
	message: string, tells: boolean, working: string, finished: string, lettering: string, scrambled: string,
	updates: number, done: number, done_since: number, off_since: number, moves: boolean,
}

function Bar.knows(message: string): boolean
	return WORDS[message] ~= nil
end

function Bar.new(look, message: string, tells: boolean): State
	local working, finished = look:words(WORDS[message].working), look:words(WORDS[message].finished)
	local fits = look:width_of(working, LARGE) <= 2 * HALF and look:width_of(finished, LARGE) <= 2 * HALF
	return {
		message = message, tells = tells, working = working, finished = finished,
		lettering = if fits then LARGE else SMALL, scrambled = if fits then LARGE_SCRAMBLED else SMALL_SCRAMBLED,
		updates = 0, done = 0, done_since = -1, off_since = -1, moves = true,
	}
end

-- One update on: the station is so far along, 1 as it finishes, or nil at no work now.
function Bar.step(bar: State, done: number?, moves: boolean)
	bar.updates += 1
	bar.moves = moves
	if bar.off_since >= 0 then
		bar.off_since += 1
	elseif bar.done_since >= 0 then
		bar.done_since += 1
		if bar.done_since >= FLASH + HOLD then
			bar.off_since = 0
		end
	elseif done == nil then
		bar.off_since = 0
	elseif done < 1 then
		bar.done = done
	else
		bar.done = 1
		if bar.tells then
			bar.done_since = 0
		else
			bar.off_since = 0
		end
	end
end

-- Whether it tells that its work is done, or powers off: work that begins now has a new bar in its place.
function Bar.ending(bar: State): boolean
	return bar.done_since >= 0 or bar.off_since >= 0
end

-- Whether it has powered off, and is gone: at once where it does not move.
function Bar.gone(bar: State): boolean
	return bar.off_since >= (if bar.moves then OFF else 0)
end

-- The words as they are typed: each letter a scrambled one a moment, then itself, left to right. A space or a line's end is there from the first.
function Bar.typed(words: string, updates: number, scrambled: string): string
	local shown = {}
	local index = 0
	for _, code in utf8.codes(words) do
		local letter, at = utf8.char(code), index * 3
		if letter == " " or letter == "\n" or updates >= at + 4 then
			table.insert(shown, letter)
		elseif updates < at then
			table.insert(shown, " ")
		else
			local pick = (index * 374761393 + updates // 2 * 668265263) % 4294967296 % #scrambled
			table.insert(shown, string.sub(scrambled, pick + 1, pick + 1))
		end
		index += 1
	end
	return table.concat(shown)
end

-- What it covers, from its place, the middle of the top of its words.
function Bar.covers(x: number, y: number): (number, number, number, number)
	return x - HALF, y, 2 * HALF, FOOT
end

-- How many of its cells have come on, and how many there are: a few an update once it is powered on, or all at once where it does not move.
function Bar.cells_on(bar: State): (number, number)
	return if bar.moves then math.clamp((bar.updates - POWER_ON) * 3, 0, CELLS) else CELLS, CELLS
end

-- How much of the work it says is done, in hundredths, by whole cells of it.
function Bar.percent(bar: State): number
	return math.floor(bar.done * CELLS) * 100 // CELLS
end

-- Whether it flashes, as the work has just been done.
function Bar.flashes(bar: State): boolean
	return bar.moves and bar.done_since >= 0 and bar.done_since < FLASH
end

function Bar.draw(bar: State, look, x: number, y: number)
	local marks, words = look:pen("marks"), look:pen("words")
	marks:rect(x - HALF - 2, y - 2, 2 * HALF + 4, FOOT + 4, 0, 0, 0, EDGE)
	local shown, lit, flashes = Bar.cells_on(bar), math.floor(bar.done * CELLS), Bar.flashes(bar)
	for cell = 0, shown - 1 do
		local left, top = x - HALF + cell * (CELL_WIDTH + 1), y + BAR_Y
		if flashes then
			marks:rect(left, top, CELL_WIDTH, CELL_HEIGHT)
		elseif cell == lit - 1 and not Bar.ending(bar) then
			marks:rect(left, top, CELL_WIDTH, CELL_HEIGHT, BRIGHT[1], BRIGHT[2], BRIGHT[3])
		else
			local share = if cell < lit then 1 else 0.2
			marks:rect(left, top, CELL_WIDTH, CELL_HEIGHT, COLOUR[1] * share, COLOUR[2] * share, COLOUR[3] * share)
		end
		if cell % 5 == 0 then
			marks:rect(left, top + 5, 1, 1, COLOUR[1] * 0.4, COLOUR[2] * 0.4, COLOUR[3] * 0.4)
		end
	end

	words:tint(COLOUR[1], COLOUR[2], COLOUR[3])
	local text = if bar.done_since >= FLASH then bar.finished elseif bar.moves then Bar.typed(bar.working, bar.updates - 6, bar.scrambled) else bar.working
	words:words(text, x - HALF, y, bar.lettering)
	if not bar.moves or bar.updates >= POWER_ON + 2 then
		local percent = tostring(Bar.percent(bar))
		words:tint(BRIGHT[1], BRIGHT[2], BRIGHT[3])
		words:words(percent, x + FIGURES_X, y + FIGURES_Y, FIGURES)
		-- The dark the sign lies on, a pixel past it all round, and the sign over it.
		local left, top = x + FIGURES_X + look:width_of(percent, FIGURES), y + FIGURES_Y + 1
		marks:tint(1, 1, 1, EDGE)
		marks:words("%", left, top, SIGN_DARK)
		marks:tint(BRIGHT[1], BRIGHT[2], BRIGHT[3])
		marks:words("%", left, top, SIGN)
		marks:tint(1, 1, 1)
	end
end

return Bar
