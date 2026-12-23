--!strict
-- A map station's map as the visor shows it under the station's bar, as pull request #5312 has it: the area's map on a faint grid of its
-- cells, what the player already has lit in the bar's colour, and what the station adds standing dark. As the bar fills, the cells added
-- light outward from the station's own: each one's walls trace on bright, then it fills bright, then it settles. A dot blinks where
-- Samus stands. It comes on with the bar a row at a time, and flashes as the bar does. With REDUCED MOTION it comes on whole, lights each
-- cell at once, does not flash, and its dot holds steady. Each cell is drawn by the shader download.gdshader, in whole pixels, as many
-- across and down as fit.
local Bar = require("looks/visor/bar.luau")

local Download = {}

-- How wide and how high it may be drawn; how many cells out from those last lit are still coming on; and how many updates the dot
-- shows for, and then hides for.
local WIDTH, HEIGHT, BRIGHT_EDGE, BLINK = 221, 86, 1.5, 16

-- The colour of its grid, and the dark behind it, as the bar's.
local GRID, EDGE = { 26 / 255, 18 / 255, 0 }, 0.6

-- What the shader is told of a cell in the red it is drawn in: whether the player has it, and each edge of it that is walled up, added.
local HAS, WALLED = 1, { left = 2, right = 4, top = 8, bottom = 16 }

type Cell = { column: number, row: number, picture: string, x: number, y: number, told: number, out: number, gap: number }

export type State = { cells: { Cell }, columns: number, rows: number, dot_x: number, dot_y: number, farthest: number, tile: number, size: number }

-- The map as the station begins to add to it; nil in a room on no map, or with no station that reveals one.
function Download.new(hud): State?
	local map, station = hud.map, nil
	for _, each in hud.stations do
		if station == nil and each.does == "reveals_map" then
			station = each
		end
	end
	if map == nil or station == nil then
		return nil
	end
	local here_x, here_y = map:room_column() + station.x // map:cell_width(), map:room_row() + station.y // map:cell_height()
	local all = map:cells()
	-- It shows all of the map the station charts, and the station's own cell.
	local first_x, first_y, last_x, last_y = here_x, here_y, here_x, here_y
	for _, cell in all do
		if not cell.secret then
			first_x, first_y = math.min(first_x, cell.column), math.min(first_y, cell.row)
			last_x, last_y = math.max(last_x, cell.column), math.max(last_y, cell.row)
		end
	end
	local cells: { Cell }, farthest = {}, 0
	for _, cell in all do
		local has = cell.explored or cell.revealed
		if (has or not cell.secret) and cell.column >= first_x and cell.column <= last_x and cell.row >= first_y and cell.row <= last_y then
			local out = math.sqrt((cell.column - here_x) ^ 2 + (cell.row - here_y) ^ 2)
			local told, gap = if has then HAS else 0, 0
			for _, walled in cell.walled do
				told += WALLED[walled.edge]
				gap = walled.from * 16 + walled.length
			end
			farthest = if has then farthest else math.max(farthest, out)
			table.insert(cells, {
				column = cell.column - first_x, row = cell.row - first_y, picture = cell.picture, x = cell.picture_x, y = cell.picture_y,
				told = told, out = out, gap = gap,
			})
		end
	end
	local columns, rows, tile = last_x - first_x + 1, last_y - first_y + 1, map:tile_size()
	return {
		cells = cells, columns = columns, rows = rows, dot_x = map:player_column() - first_x, dot_y = map:player_row() - first_y,
		farthest = farthest + 0.75, tile = tile, size = math.clamp(math.min(WIDTH // columns, HEIGHT // rows), 1, tile),
	}
end

-- What it covers across, and how high it is, about its middle.
function Download.covers(download: State, x: number): (number, number, number)
	local width = download.columns * download.size
	return x - width // 2, width, download.rows * download.size
end

-- Draws it with the bar as the bar is, from the middle of its top.
function Download.draw(download: State, look, bar: Bar.State, x: number, y: number)
	local size, tile = download.size, download.tile
	local left, width, height = Download.covers(download, x)
	local on, all = Bar.cells_on(bar)
	local shown = math.ceil(height * on / all)
	if shown <= 0 then
		return
	end
	local marks, map = look:pen("marks"), look:pen("map")
	marks:rect(left - 2, y - 2, width + 4, shown + 4, 0, 0, 0, EDGE)
	for column = 0, download.columns - 1 do
		marks:rect(left + column * size, y, 1, shown, GRID[1], GRID[2], GRID[3])
	end
	for row = 0, math.ceil(shown / size) - 1 do
		marks:rect(left, y + row * size, width, 1, GRID[1], GRID[2], GRID[3])
	end

	-- Its cells light as the bar's do, whole cells of the bar at a time: as far out as its percentage is of the farthest.
	local percent, moves = Bar.percent(bar), bar.moves
	map:set("reach", percent / 100 * (download.farthest + BRIGHT_EDGE) - (if percent >= 100 then 0 else BRIGHT_EDGE))
	map:set("bright_edge", if moves and not Bar.ending(bar) then BRIGHT_EDGE else 0)
	map:set("flashing", if Bar.flashes(bar) then 1 else 0)
	map:set("lies", left, y, size, tile)
	for _, cell in download.cells do
		local rows = math.min(size, shown - cell.row * size)
		if rows > 0 then
			map:tint(cell.told / 255, cell.out / 256, cell.gap / 255)
			map:picture_part(cell.picture, left + cell.column * tile, y + cell.row * tile, cell.x, cell.y, tile, rows * tile / size)
		end
	end

	-- The dot is the pixels nearest the middle of her cell.
	if not moves or bar.updates // BLINK % 2 == 0 then
		local middle_x, middle_y = (download.dot_x + 0.5) * size, (download.dot_y + 0.5) * size
		local from_x, from_y = math.ceil(middle_x - 2), math.ceil(middle_y - 2)
		local down = math.min(shown, math.floor(middle_y + 2)) - from_y
		if down > 0 then
			look:pen("words"):rect(left + from_x, y + from_y, math.floor(middle_x + 2) - from_x, down)
		end
	end
end

return Download
