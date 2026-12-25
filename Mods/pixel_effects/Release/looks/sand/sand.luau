--!strict
-- Maridia's falling sand, as benwolfram's pull request #5256 draws it (its RealSand): the cartridge's falling sand, a still
-- dither, drawn solid and set falling straight down, slower than it pulls Samus, round, churning where it lands, a lip where it
-- pours over an edge, its sides wavering, breaking over Samus's head and an enemy's and thinner below them (falls.gdshader), who
-- are seen over it in their own colours, the enemies drawn again (in_falls.gdshader) and she by the fall itself;
-- silt clouding the water or air where it lands, and puffing up where Samus lands in sand or wades through it (silt.gdshader);
-- and grains splashing up where it lands, off the heads it breaks over, and where Samus lands in sand, wades through it or sinks
-- in it, which the engine moves. Still and sinking sand is drawn solid (bed.gdshader), laid by the passes from the room's tiles
-- and the picture behind it as the game draws them, its top heaped up about what stands in it (the pass lift), what is in it
-- showing through it evenly where the cartridge checks it, and puffs of silt and grains thrown up where an enemy drops into it.
-- Which tiles are sand, and how hard each pulls, are the room's blocks' (room:pull_at). It is laid the first time it steps in a
-- room, from the room's sand and the pictures its tiles show, and moves by the look clock.
local Sand = {}

type Colour = { red: number, green: number, blue: number }

-- A tile of sand: falling (its pace, half its pull, from a tenth to a pixel an update), sinking (how fast it sinks), or holding
-- up what stands in it (a pit's bottom).
type Kind = { falls: number, sinks: number, holds: boolean }

-- A tile of falling sand as the look draws it: where its top left corner lies, the picture it shows (the last it showed where it
-- shows none now), how it falls, how many tiles of falling sand lie beside it each way and below it, up to eight, and whether it
-- pours over an edge, lands, and lies at the fall's left or right side.
type Fall = { x: number, y: number, picture: string, pace: number, left_of: number, right_of: number, below: number, top: boolean, lands: boolean, left: boolean, right: boolean }

-- The one enemy that both meets falling sand and is drawn in front of Samus.
local MOCHTROID = "enemies/mochtroid.json"

-- A tile's size, in the room's pixels.
local TILE = 16

-- How far past its body an enemy's pictures may reach, for those about the falling sand shown to be drawn again.
local PICTURED = 64

-- How far past her body Samus's pictures may reach: to her sides, above and below.
local HER_SIDE, HER_ABOVE, HER_BELOW = 24, 14, 4

-- How bright the colour laid behind her is, of the sand's middle shade.
local LAID = 0.3

-- The updates in a second: how the pull request's grains and puffs, counted in seconds, are counted in updates.
local PACE = 60

-- How fast a grain thrown up falls back, gathering speed, in pixels a second each second.
local GRAVITY = 320

-- How many stretches of landing sand, bodies in falling sand and puffs of silt its shaders take, as the pull request's do.
local MOST_SPANS, MOST_BODIES, MOST_PUFFS = 16, 8, 8

-- How long a puff of silt lasts, in updates.
local PUFF_LASTS = PACE * 1.5

-- How many places of still sand the pass bed takes, each a rectangle of tiles of one kind, and how many bodies press on its top
-- in the pass lift: as many as the room's still sand and the bodies about the view need, the look failing where a room needs more.
local MOST_PLACES, MOST_PRESSING = 48, 16

-- The most the still sand's top is raised over where it lies, in pixels: its pens draw that far over it.
local MOST_LIFT = 4

-- How far about what is in falling sand its shader draws the room without its tiles in front: to its sides and above, and below.
local VEILED_SIDE, VEILED_BELOW = 8, 21

-- The passes worked out once, as the look is laid, and kept after.
local LAID_PASSES = { "palette", "bed", "source", "lift" }

-- The look's own state for the room it was laid in, and that room: none until it is laid; laid again in another room.
local laid: any = nil
local laid_room: any = nil
local laid_columns, laid_rows = 0, 0

-- The tile at a column and a row of the room, or that past its edge nearest it, as the pull request's shader reads its sand.
local function clamped(kinds, column: number, row: number): Kind?
	return kinds[math.clamp(row, 0, laid_rows - 1) * laid_columns + math.clamp(column, 0, laid_columns - 1)]
end

-- The room's sand at a place, by tile; none outside the room.
local function kind_at(x: number, y: number): Kind?
	if laid == nil then
		return nil
	end
	local column, row = math.floor(x / TILE), math.floor(y / TILE)
	if column < 0 or row < 0 or column >= laid.columns or row >= laid.rows then
		return nil
	end
	return laid.kinds[row * laid.columns + column]
end

local function is_fall(x: number, y: number): boolean
	local kind = kind_at(x, y)
	return kind ~= nil and kind.falls > 0
end

local function is_pit(x: number, y: number): boolean
	local kind = kind_at(x, y)
	return kind ~= nil and kind.holds
end

local function is_body(x: number, y: number): boolean
	local kind = kind_at(x, y)
	return kind ~= nil and kind.sinks > 0
end

-- A picture's own colour, as the pull request takes it from a tile's picture: the average of its pixels drawn, brightened to its
-- brightest part, at eight tenths; none where it has none drawn.
local function own_colour(room, x: number, y: number): Colour?
	local red, green, blue, count = 0, 0, 0, 0
	for down = y, y + TILE - 1 do
		for across = x, x + TILE - 1 do
			local colour = room:colour_at(across, down)
			if colour ~= nil then
				red, green, blue, count = red + colour.red, green + colour.green, blue + colour.blue, count + 1
			end
		end
	end
	if count == 0 then
		return nil
	end
	red, green, blue = red / count, green / count, blue / count
	local brightest = math.max(red, green, blue)
	if brightest <= 0 then
		return { red = red, green = green, blue = blue }
	end
	return { red = red / brightest * 0.8, green = green / brightest * 0.8, blue = blue / brightest * 0.8 }
end

-- A tile picture's dark and middle shades, as the tile at a place shows it: its pixels drawn about a third and two thirds of the
-- way from its darkest to its brightest; with none, the sand's own colour.
local function shades_of(room, x: number, y: number, clear: Colour): { Colour }
	local colours = {}
	for down = y, y + TILE - 1 do
		for across = x, x + TILE - 1 do
			local colour = room:colour_at(across, down)
			if colour ~= nil then
				table.insert(colours, colour)
			end
		end
	end
	if #colours == 0 then
		table.insert(colours, clear)
	end
	local function luminance(c: Colour): number
		return 0.2126 * c.red + 0.7152 * c.green + 0.0722 * c.blue
	end
	table.sort(colours, function(a, b)
		return luminance(a) < luminance(b)
	end)
	return { colours[math.floor(0.35 * (#colours - 1)) + 1], colours[math.floor(0.65 * (#colours - 1)) + 1] }
end

-- The still and sinking sand, as #5256 lays it (its LayBeds), by the room's tiles: its places, the tiles of still sand and the open
-- tile over each of its tops a body could pass through, which its top may rise into, gathered into rectangles of one kind; the
-- first tile of it, down each column from the left, with still sand all about it, whose colours are the sand's own; where its
-- top meets the open down each column of the room's pixels, the first place of each run of places down it; and all of it, in the
-- room's pixels. The passes lay it pixel by pixel from the pictures the game draws; its code, which cannot see them, works out
-- where an enemy drops into it from its places. None where the room has no still sand, or none with still sand all about.
local function lay_bed(room, kinds: { [number]: Kind }, columns: number, rows: number, closed: (number, number) -> boolean)
	local function still_at(column: number, row: number): boolean
		if column < 0 or row < 0 or column >= columns or row >= rows then
			return true
		end
		local kind = kinds[row * columns + column]
		return kind ~= nil and kind.falls == 0
	end
	local function passable(column: number, row: number): boolean
		return column >= 0 and row >= 0 and column < columns and row < rows and not closed(column, row)
	end
	-- Each place: its kind (1 still sand that sinks, 2 still sand that holds up what stands in it, 3 an open tile over its top with a
	-- tile a body could pass through over it, 4 one with none) and how fast it sinks.
	local places: { [number]: { kind: number, sinks: number } } = {}
	local reference = nil
	for column = 0, columns - 1 do
		for row = 0, rows - 1 do
			local kind = kinds[row * columns + column]
			if kind ~= nil and kind.falls == 0 then
				places[row * columns + column] = { kind = if kind.holds then 2 else 1, sinks = kind.sinks }
				if reference == nil and still_at(column - 1, row) and still_at(column + 1, row) and still_at(column, row - 1) and still_at(column, row + 1) then
					reference = { x = column * TILE, y = row * TILE }
				end
			end
		end
	end
	if reference == nil then
		return nil
	end
	for column = 0, columns - 1 do
		for row = 1, rows - 1 do
			local kind = kinds[row * columns + column]
			if kind ~= nil and kind.falls == 0 and not still_at(column, row - 1) and passable(column, row - 1) then
				places[(row - 1) * columns + column] = { kind = if passable(column, row - 2) then 3 else 4, sinks = 0 }
			end
		end
	end

	-- Gathered into rectangles: runs along each row of one kind, and runs alike on the rows below put with them.
	local runs = {}
	for row = 0, rows - 1 do
		local column = 0
		while column < columns do
			local place = places[row * columns + column]
			if place == nil then
				column += 1
			else
				local right = column + 1
				while right < columns and places[row * columns + right] ~= nil and places[row * columns + right].kind == place.kind
					and places[row * columns + right].sinks == place.sinks do
					right += 1
				end
				table.insert(runs, { left = column, right = right, top = row, bottom = row + 1, kind = place.kind, sinks = place.sinks })
				column = right
			end
		end
	end
	local rects = {}
	for _, run in runs do
		local merged = false
		for _, rect in rects do
			if rect.bottom == run.top and rect.left == run.left and rect.right == run.right and rect.kind == run.kind and rect.sinks == run.sinks then
				rect.bottom = run.bottom
				merged = true
				break
			end
		end
		if not merged then
			table.insert(rects, run)
		end
	end
	if #rects > MOST_PLACES then
		error(room:name() .. " has " .. #rects .. " places of still sand, and the pass bed takes " .. MOST_PLACES)
	end

	local left, top, right, bottom = math.huge, math.huge, -math.huge, -math.huge
	for _, rect in rects do
		left, top = math.min(left, rect.left * TILE), math.min(top, rect.top * TILE)
		right, bottom = math.max(right, rect.right * TILE), math.max(bottom, rect.bottom * TILE)
	end
	local tops: { [number]: { number } } = {}
	for column = 0, columns - 1 do
		local starts = {}
		for row = 0, rows - 1 do
			if places[row * columns + column] ~= nil and (row == 0 or places[(row - 1) * columns + column] == nil) then
				table.insert(starts, row * TILE)
			end
		end
		if #starts > 0 then
			for x = column * TILE, column * TILE + TILE - 1 do
				tops[x] = starts
			end
		end
	end
	return {
		rects = rects, reference = reference, tops = tops,
		bounds = { x = left, y = top - MOST_LIFT, width = right - left, height = bottom - top + MOST_LIFT },
	}
end

-- Lays the look for the room, once: which of its tiles are sand and how, its falls, where they land, the sand's colours and the
-- stretches its silt clouds. None where the room shows none of the sand's colour.
local function lay(look)
	local room = look:room()
	laid_room = room
	local columns, rows = math.floor(room:width() / TILE), math.floor(room:height() / TILE)
	laid_columns, laid_rows = columns, rows
	local kinds: { [number]: Kind } = {}
	for row = 0, rows - 1 do
		for column = 0, columns - 1 do
			local pull = room:pull_at(column * TILE, row * TILE)
			if pull ~= nil then
				kinds[row * columns + column] = if pull.holds_up then { falls = 0, sinks = 0, holds = true }
					elseif pull.stops_vertical_speed then { falls = 0, sinks = math.max(pull.speed, 0.01), holds = false }
					else { falls = math.clamp(pull.speed / 2, 0.1, 1), sinks = 0, holds = false }
			end
		end
	end
	local function falls_at(column: number, row: number): boolean
		local kind = clamped(kinds, column, row)
		return kind ~= nil and kind.falls > 0
	end
	-- Whether the tile at a column and a row is one no body could pass through: solid at every corner and its middle.
	local function closed(column: number, row: number): boolean
		local x, y = column * TILE, row * TILE
		return room:solid_at(x, y) and room:solid_at(x + TILE - 1, y) and room:solid_at(x, y + TILE - 1)
			and room:solid_at(x + TILE - 1, y + TILE - 1) and room:solid_at(x + TILE / 2, y + TILE / 2)
	end

	local falls: { Fall } = {}
	local landings = {}
	local used, numbered, order = {}, {}, {}
	local own: Colour? = nil
	local fall_own: Colour? = nil
	for column = 0, columns - 1 do
		for row = 0, rows - 1 do
			local kind = kinds[row * columns + column]
			if kind ~= nil then
				local x, y = column * TILE, row * TILE
				local picture = room:tile_picture_at(x, y)
				if kind.falls == 0 then
					-- The grains' colour is a pit's or a sinking body's picture's, which is all sand; falling sand is half air.
					if own == nil and picture ~= "" then
						own = own_colour(room, x, y)
					end
				elseif picture ~= "" then
					if fall_own == nil then
						fall_own = own_colour(room, x, y)
					end
					if numbered[picture] == nil then
						numbered[picture] = { x = x, y = y }
						table.insert(order, picture)
						used[picture] = 0
					end
					used[picture] += 1
					local left_of, right_of, below_it = 0, 0, 0
					for i = 1, 8 do
						if not falls_at(column - i, row) then
							break
						end
						left_of = i
					end
					for i = 1, 8 do
						if not falls_at(column + i, row) then
							break
						end
						right_of = i
					end
					for i = 1, 8 do
						if not falls_at(column, row + i) then
							break
						end
						below_it = i
					end
					table.insert(falls, {
						x = x, y = y, picture = picture, pace = kind.falls, left_of = left_of, right_of = right_of, below = below_it,
						top = not falls_at(column, row - 1), lands = not falls_at(column, row + 1),
						left = not falls_at(column - 1, row), right = not falls_at(column + 1, row),
					})
					-- It lands where the tile below it is no falling sand: on sand, or on rock.
					local below = if row + 1 < rows then kinds[(row + 1) * columns + column] else nil
					if row + 1 < rows and (below == nil or below.falls == 0) and (below ~= nil or closed(column, row + 1)) then
						table.insert(landings, { x = x, y = (row + 1) * TILE, fall = kind.falls })
					end
				end
			end
		end
	end
	local colour = own or fall_own
	if colour == nil then
		laid = { columns = columns, rows = rows, kinds = kinds, falls = {}, shown = false }
		return
	end

	-- The still sand: its passes are handed its places and the tile its colours are read from, and are worked out afresh.
	local bed = lay_bed(room, kinds, columns, rows, closed)
	if bed ~= nil then
		local pass = look:pass("bed")
		for at, rect in bed.rects do
			pass:set("place" .. (at - 1), rect.left * TILE, rect.top * TILE, rect.right * TILE, rect.bottom * TILE)
			pass:set("place_kind" .. (at - 1), rect.kind, rect.sinks)
		end
		pass:set("place_count", #bed.rects)
		look:pass("candidates"):set("reference", bed.reference.x, bed.reference.y)
	end
	for _, name in LAID_PASSES do
		look:pass(name):set("fresh", 1)
	end

	-- The fall's shades are its most used picture's: the others are where it meets rock.
	local most = order[1]
	for _, picture in order do
		if used[picture] > used[most] then
			most = picture
		end
	end
	local shades = if most ~= nil then shades_of(room, numbered[most].x, numbered[most].y, colour) else { colour, colour }

	-- Where falling sand lands, gathered into stretches a tile's run side by side at one height, for its silt.
	table.sort(landings, function(a, b)
		if a.y ~= b.y then
			return a.y < b.y
		end
		return a.x < b.x
	end)
	local spans = {}
	for _, landing in landings do
		local last = spans[#spans]
		if last ~= nil and last.top == landing.y and last.right == landing.x then
			last.right = landing.x + TILE
			last.fall = math.max(last.fall, landing.fall)
		elseif #spans < MOST_SPANS then
			table.insert(spans, { left = landing.x, right = landing.x + TILE, top = landing.y, fall = landing.fall })
		end
	end

	laid = {
		columns = columns, rows = rows, kinds = kinds, falls = falls, landings = landings, spans = spans, shown = true,
		colour = colour, shades = shades, puffs = {}, feet_before = nil, was_in_sand = false,
		bed = bed, fresh = true, drawn_fresh = false, steps_undrawn = 0, enemy_feet = {},
		grain_light = { red = colour.red * 0.7, green = colour.green * 0.7, blue = colour.blue * 0.7 },
		grain_middle = { red = colour.red * 0.55, green = colour.green * 0.55, blue = colour.blue * 0.55 },
	}
end

-- A number from low to just under high, by the look's own chance.
local function between(look, low: number, high: number): number
	return low + look:random() * (high - low)
end

-- Throws a grain up from a place, moving so many pixels a second across and down, lasting so many seconds: a pixel of the sand's
-- own colour, darker once half its time is gone, falling back as it goes.
local function throw(look, x: number, y: number, across: number, down: number, lasts: number)
	local life = math.ceil(lasts * PACE)
	local colours = {}
	for age = 0, life do
		colours[age + 1] = if age < lasts * PACE / 2 then laid.grain_light else laid.grain_middle
	end
	look:throw("grain", x, y, across / PACE, down / PACE, { colours = colours, life = life })
end

-- Throws up a puff of silt at a place, from 0 to 1 big; the oldest goes where there are too many.
local function puff(look, x: number, y: number, big: number)
	if #laid.puffs >= MOST_PUFFS then
		table.remove(laid.puffs, 1)
	end
	table.insert(laid.puffs, { x = x, y = y, born = look:updates(), big = big })
end

-- Each body whose head is in falling sand, Samus first, the most the shader takes.
local function in_falls(look): { { number } }
	local bodies: { { number } } = {}
	if #laid.falls == 0 then
		return bodies
	end
	local room = look:room()
	local samus = room:player():body()
	if is_fall(samus.x + samus.width / 2, samus.y) then
		table.insert(bodies, { samus.x, samus.y, samus.x + samus.width, samus.y + samus.height })
	end
	for _, enemy in room:enemies() do
		if #bodies == MOST_BODIES then
			break
		end
		local body = enemy:body()
		if body ~= nil and body.width > 0 and body.height > 0 and is_fall(body.x + body.width / 2, body.y) then
			table.insert(bodies, { body.x, body.y, body.x + body.width, body.y + body.height })
		end
	end
	return bodies
end

-- An update of play: its puffs age, and grains are thrown where falling sand lands, off the heads it breaks over, and where
-- Samus lands in sand, wades through it or sinks in it.
-- The top of the still sand down a column of the room's pixels that lies from above down to below, as its places have it; none
-- where none does.
local function top_at(x: number, above: number, below: number): number?
	local tops = laid.bed.tops[math.floor(x)]
	if tops == nil then
		return nil
	end
	for _, top in tops do
		if top >= above and top <= below + 1 then
			return top
		end
	end
	return nil
end

-- Moves the still sand's top on by an update, as #5256 does (its StirSurface): Samus and the enemies about the view press on it in
-- the pass lift, which heaps it up about them and lets it settle; and an enemy dropping into it throws up grains and a puff of
-- silt. With REDUCED MOTION its top lies level, and nothing is pressed or thrown.
local function stir(look, room, view, update: number)
	local pass = look:pass("lift")
	local steady = look:shows("reduced_motion")
	pass:set("steady", if steady then 1 else 0)
	local pressing = {}
	if not steady then
		local samus = room:player():body()
		table.insert(pressing, { samus.x, samus.y, samus.x + samus.width, samus.y + samus.height })
		local seen = {}
		for _, enemy in room:enemies() do
			local x, y = enemy:position()
			if x < view.x - 32 or x > view.x + view.width + 32 or y < view.y - 32 or y > view.y + view.height + 32 then
				laid.enemy_feet[enemy] = nil
				continue
			end
			seen[enemy] = true
			local body = enemy:body()
			if body == nil or body.width <= 0 or body.height <= 0 then
				continue
			end
			table.insert(pressing, { body.x, body.y, body.x + body.width, body.y + body.height })
			local feet, middle = body.y + body.height, body.x + body.width / 2
			local were = laid.enemy_feet[enemy]
			if were ~= nil and feet > were + 0.5 then
				local top = top_at(middle, were, feet)
				if top ~= nil then
					for _ = 1, 6 do
						local x_at = middle + between(look, -body.width / 2, body.width / 2)
						local across = between(look, -40, 40)
						local up = between(look, 25, 80)
						throw(look, x_at, top - 1, across, -up, between(look, 0.25, 0.45))
					end
					puff(look, middle, top, math.clamp(body.width / 32, 0.4, 1))
				end
			end
			laid.enemy_feet[enemy] = feet
		end
		-- An enemy that left the room is forgotten too.
		for enemy in laid.enemy_feet do
			if not seen[enemy] then
				laid.enemy_feet[enemy] = nil
			end
		end
	end
	if #pressing > MOST_PRESSING then
		error(#pressing .. " bodies press on the sand's top, and the pass lift takes " .. MOST_PRESSING)
	end
	for at = 1, MOST_PRESSING do
		local box = pressing[at] or { 0, 0, 0, 0 }
		pass:set("press" .. (at - 1), box[1], box[2], box[3], box[4])
	end
	pass:set("press_count", #pressing)
end

function Sand.step(self)
	if laid == nil or laid_room ~= self:room() then
		lay(self)
	elseif laid.fresh and laid.drawn_fresh then
		-- The passes laid as the look was laid have been drawn: they are kept from now.
		for _, name in LAID_PASSES do
			self:pass(name):set("fresh", 0)
		end
		laid.fresh = false
	end
	if not laid.shown then
		return
	end
	laid.steps_undrawn += 1
	local update = self:updates()
	local puffs = {}
	for _, each in laid.puffs do
		if update - each.born <= PUFF_LASTS then
			table.insert(puffs, each)
		end
	end
	laid.puffs = puffs
	local room = self:room()
	local view = room:view()
	if laid.bed ~= nil then
		stir(self, room, view, update)
	end

	-- Falling sand splashes up a little where it lands, only where the display shows it.
	for _, landing in laid.landings do
		if not (landing.x + TILE < view.x or landing.x > view.x + view.width or landing.y < view.y or landing.y > view.y + view.height + 8) then
			if self:random() < 0.1 * landing.fall then
				local x = landing.x + self:random() * TILE
				local across = between(self, -25, 25)
				local up = between(self, 15, 45)
				throw(self, x, landing.y - 1, across, -up, between(self, 0.2, 0.4))
			end
		end
	end

	-- Falling sand breaking over Samus or an enemy throws grains off their head to either side; with REDUCED MOTION, none.
	if update % 3 == 0 and not self:shows("reduced_motion") then
		for _, box in in_falls(self) do
			if not (box[3] < view.x or box[1] > view.x + view.width or box[4] < view.y or box[2] > view.y + view.height) then
				local side = if self:random_below(2) == 0 then -1 else 1
				local edge = if side < 0 then box[1] + between(self, 0, 3) else box[3] - between(self, 0, 3)
				local across = side * between(self, 20, 55)
				local up = between(self, 5, 25)
				throw(self, edge, box[2] - 1, across, -up, between(self, 0.25, 0.45))
			end
		end
	end

	local body = room:player():body()
	local feet_x, feet_y = body.x + body.width / 2, body.y + body.height
	local moved_x, moved_y = 0, 0
	if laid.feet_before ~= nil then
		moved_x, moved_y = feet_x - laid.feet_before.x, feet_y - laid.feet_before.y
	end
	laid.feet_before = { x = feet_x, y = feet_y }
	local in_pit = is_pit(feet_x, feet_y - 1) or is_pit(feet_x, feet_y + 2)
	local in_sand = in_pit or is_body(feet_x, body.y + body.height / 2)
	if in_sand and not laid.was_in_sand and moved_y > 0.5 and moved_x * moved_x + moved_y * moved_y < 400 then
		-- Landing in sand throws up a puff of it.
		for _ = 1, 8 + self:random_below(5) do
			local x = between(self, -6, 6)
			local across = between(self, -50, 50)
			local up = between(self, 30, 100)
			throw(self, feet_x + x, feet_y - 1, across, -up, between(self, 0.25, 0.5))
		end
		puff(self, feet_x, feet_y, math.clamp(moved_y / 4, 0.5, 1))
	elseif in_sand and math.abs(moved_x) >= 0.5 and update % 4 == 0 then
		-- Wading through it leaves grains behind her, and stirs a little silt up behind her now and then.
		local behind = if moved_x > 0 then -1 else 1
		local x = behind * between(self, 2, 7)
		local across = behind * between(self, 10, 35)
		local up = between(self, 20, 55)
		throw(self, feet_x + x, feet_y - 1, across, -up, between(self, 0.2, 0.4))
		if update % 16 == 0 then
			puff(self, feet_x + behind * 6, feet_y, 0.35)
		end
	elseif in_pit and moved_y > 0.05 and update % 10 == 0 then
		-- Sinking in it, grains trickle in about her.
		local side = if self:random_below(2) == 0 then -1 else 1
		local x = side * between(self, 4, 9)
		local across = side * between(self, 5, 15)
		local up = between(self, 10, 30)
		throw(self, feet_x + x, feet_y - 1, across, -up, between(self, 0.2, 0.3))
	end
	laid.was_in_sand = in_sand
end

-- Samus and the enemies about the still sand, Samus first, the most its shader takes: left, top, right and bottom. Sinking sand
-- drags along with each where it touches them.
local function in_bed(look): { { number } }
	local room = look:room()
	local samus = room:player():body()
	local bodies = { { samus.x, samus.y, samus.x + samus.width, samus.y + samus.height } }
	local area = laid.bed.bounds
	for _, enemy in room:enemies() do
		if #bodies == MOST_BODIES then
			break
		end
		local body = enemy:body()
		if body ~= nil and body.width > 0 and body.height > 0 and body.x < area.x + area.width and body.x + body.width > area.x
			and body.y < area.y + area.height and body.y + body.height > area.y then
			table.insert(bodies, { body.x, body.y, body.x + body.width, body.y + body.height })
		end
	end
	return bodies
end

-- The still sand, as its three pens draw it: each given Samus and the bodies about the sand, and covering the display's part of
-- the sand and what may be heaped over it.
local function draw_bed(look, view)
	local samus = look:room():player():body()
	local bodies = in_bed(look)
	local area = laid.bed.bounds
	local left, top = math.max(area.x, view.x), math.max(area.y, view.y)
	local right, bottom = math.min(area.x + area.width, view.x + view.width), math.min(area.y + area.height, view.y + view.height)
	for _, name in { "bed_behind", "bed_veil", "bed_front" } do
		local pen = look:pen(name)
		pen:set("samus", samus.x, samus.y, samus.x + samus.width, samus.y + samus.height)
		for b = 1, MOST_BODIES do
			local box = bodies[b] or { 0, 0, 0, 0 }
			pen:set("body" .. (b - 1), box[1], box[2], box[3], box[4])
		end
		pen:set("body_count", #bodies)
		if right > left and bottom > top then
			pen:rect(left, top, right - left, bottom - top)
		end
	end
end

-- Where Samus is drawn again over the falling sand shown, however little of her is in it: left, top, right and bottom; nil where
-- none of her is.
local function about_her(samus, shown: { Fall }): { number }?
	local left, top, right, bottom = samus.x - HER_SIDE, samus.y - HER_ABOVE, samus.x + samus.width + HER_SIDE, samus.y + samus.height + HER_BELOW
	for _, fall in shown do
		if left < fall.x + TILE and right > fall.x and top < fall.y + TILE and bottom > fall.y then
			return { left, top, right, bottom }
		end
	end
	return nil
end

-- The enemies in falling sand, however little of them, drawn again over the fall in their own colours: each picture they show now,
-- the part of it in each tile of falling sand the display shows, seen through as much as it is; those the game draws in front of
-- Samus last.
local function draw_in_falls(look, shown: { Fall })
	local pen = look:pen("in_falls")
	local middle = laid.shades[2]
	pen:set("grain", middle.red, middle.green, middle.blue)
	pen:set("steady", if look:shows("reduced_motion") or look:shows("soft_flashes") then 1 else 0)
	local function draw(picture)
		pen:tint(1, 1, 1, picture:solidity())
		local left, top = picture:x(), picture:y()
		local right, bottom = left + picture:width(), top + picture:height()
		for _, fall in shown do
			local from_x, from_y = math.max(left, fall.x), math.max(top, fall.y)
			local to_x, to_y = math.min(right, fall.x + TILE), math.min(bottom, fall.y + TILE)
			if to_x > from_x and to_y > from_y then
				pen:carry("beside", fall.left_of, fall.right_of)
				pen:picture_seen_part(picture, from_x - left, from_y - top, to_x - from_x, to_y - from_y)
			end
		end
	end
	-- Where the falling sand shown lies: an enemy whose pictures cannot reach it is not asked for them.
	local first = shown[1]
	local from_x, from_y, to_x, to_y = first.x, first.y, first.x + TILE, first.y + TILE
	for _, fall in shown do
		from_x, from_y = math.min(from_x, fall.x), math.min(from_y, fall.y)
		to_x, to_y = math.max(to_x, fall.x + TILE), math.max(to_y, fall.y + TILE)
	end
	local function reaches(body): boolean
		return body.x - PICTURED < to_x and body.x + body.width + PICTURED > from_x
			and body.y - PICTURED < to_y and body.y + body.height + PICTURED > from_y
	end
	local room = look:room()
	local in_front = {}
	for _, enemy in room:enemies() do
		local body = enemy:body()
		if body == nil or reaches(body) then
			if enemy:definition() == MOCHTROID then
				table.insert(in_front, enemy)
			else
				for _, picture in enemy:pictures() do
					draw(picture)
				end
			end
		end
	end
	for _, enemy in in_front do
		for _, picture in enemy:pictures() do
			draw(picture)
		end
	end
end

-- A frame: the still sand; each tile of falling sand the display shows drawn by its pen's shader from the picture it shows now,
-- what is in it and about it drawn whole under it first, and what is in it again over it; and the silt over each stretch where it
-- lands and each puff, the display's part of each.
function Sand.draw(self)
	if laid == nil or laid_room ~= self:room() or not laid.shown then
		return
	end
	-- The passes are drawn this frame where play moved on since the last: those laid afresh are drawn as laid.
	if laid.fresh and laid.steps_undrawn > 0 then
		laid.drawn_fresh = true
	end
	laid.steps_undrawn = 0
	local room = self:room()
	local view = room:view()
	local samus = room:player():body()
	if laid.bed ~= nil then
		draw_bed(self, view)
	end

	local falls = self:pen("falls")
	if #laid.falls > 0 then
		local dark, middle = laid.shades[1], laid.shades[2]
		falls:set("shade_dark", dark.red, dark.green, dark.blue)
		falls:set("shade_middle", middle.red, middle.green, middle.blue)
		local bodies = in_falls(self)
		for b = 1, MOST_BODIES do
			local box = bodies[b] or { 0, 0, 0, 0 }
			falls:set("body" .. (b - 1), box[1], box[2], box[3], box[4])
		end
		falls:set("body_count", #bodies)
		falls:set("steady", if self:shows("reduced_motion") then 1 else 0)
		local veil = self:pen("fall_veil")
		for b = 1, MOST_BODIES do
			local box = bodies[b] or { 0, 0, 0, 0 }
			veil:set("body" .. (b - 1), box[1], box[2], box[3], box[4])
		end
		veil:set("body_count", #bodies)
		-- Water the sand lies in bends what lies in it as this mod's liquids draw it; drawn bent the other way, it falls straight.
		local surface = room:liquid_surface()
		falls:set("warble", if surface ~= nil then 1 else 0)
		if surface ~= nil then
			falls:set("surface", math.floor(surface))
			falls:set("surfaced", if math.floor(surface) > TILE then 1 else 0)
		end
		local shown: { Fall } = {}
		for _, fall: Fall in laid.falls do
			if fall.x + TILE > view.x and fall.x < view.x + view.width and fall.y + TILE > view.y and fall.y < view.y + view.height then
				table.insert(shown, fall)
			end
		end
		local her = about_her(samus, shown)
		local at = her or { 0, 0, 0, 0 }
		-- The fall's own colour, as lit as the darkness leaves it: were any of it seen, it would be sand.
		local hers_first = if her ~= nil and is_fall(samus.x + samus.width / 2, samus.y) then 1 else 0
		for _, pen in { falls, veil, self:pen("behind_her") } do
			pen:set("behind_her", middle.red * LAID, middle.green * LAID, middle.blue * LAID)
		end
		falls:set("her", at[1], at[2], at[3], at[4])
		falls:set("hers_first", hers_first)
		veil:set("hers_first", hers_first)
		falls:set("grains_still", if self:shows("reduced_motion") or self:shows("soft_flashes") then 1 else 0)
		veil:set("her", at[1], at[2], at[3], at[4])
		local behind_her = self:pen("behind_her")
		for _, fall in shown do
			local picture = room:tile_picture_at(fall.x, fall.y)
			if picture ~= "" then
				fall.picture = picture
			end
			falls:carry("fall", fall.pace, fall.left_of, fall.right_of, fall.below)
			falls:carry("sides", if fall.top then 1 else 0, if fall.lands then 1 else 0, if fall.left then 1 else 0, if fall.right then 1 else 0)
			falls:picture_part(fall.picture, fall.x, fall.y, 0, 0, TILE, TILE)
			local left, top = math.max(at[1], fall.x), math.max(at[2], fall.y)
			local right, bottom = math.min(at[3], fall.x + TILE), math.min(at[4], fall.y + TILE)
			local hers = right > left and bottom > top
			if hers then
				behind_her:rect(left, top, right - left, bottom - top)
				veil:rect(fall.x, fall.y, TILE, TILE)
			end
			for _, box in bodies do
				if hers then
					break
				end
				if box[1] - VEILED_SIDE < fall.x + TILE and box[3] + VEILED_SIDE > fall.x and box[2] - VEILED_SIDE < fall.y + TILE and box[4] + VEILED_BELOW > fall.y then
					veil:rect(fall.x, fall.y, TILE, TILE)
					break
				end
			end
		end
		if #shown > 0 then
			draw_in_falls(self, shown)
		end
	end

	local silt = self:pen("silt")
	silt:set("tint", laid.colour.red, laid.colour.green, laid.colour.blue)
	silt:set("samus", samus.x, samus.y, samus.x + samus.width, samus.y + samus.height)
	for s = 1, MOST_SPANS do
		local span = laid.spans[s]
		if span ~= nil then
			silt:set("span" .. (s - 1), span.left, span.right, span.top, span.fall)
		else
			silt:set("span" .. (s - 1), 0, 0, 0, 0)
		end
	end
	silt:set("span_count", #laid.spans)
	local update = self:updates()
	for p = 1, MOST_PUFFS do
		local each = laid.puffs[p]
		if each ~= nil then
			silt:set("puff" .. (p - 1), each.x, each.y, (update - each.born) / PACE, each.big)
		else
			silt:set("puff" .. (p - 1), 0, 0, 0, 0)
		end
	end
	silt:set("puff_count", #laid.puffs)
	local function cover(x: number, y: number, width: number, height: number)
		local left, top = math.max(x, view.x), math.max(y, view.y)
		local right, bottom = math.min(x + width, view.x + view.width), math.min(y + height, view.y + view.height)
		if right > left and bottom > top then
			silt:rect(left, top, right - left, bottom - top)
		end
	end
	for _, span in laid.spans do
		cover(span.left - 20, span.top - 64, span.right - span.left + 40, 68)
	end
	for _, each in laid.puffs do
		cover(each.x - 28, each.y - 36, 56, 44)
	end
end

return Sand
