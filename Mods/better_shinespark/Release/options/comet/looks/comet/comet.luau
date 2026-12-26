--!strict
-- Her shinespark as a comet (draw_shinespark, in the game's place): what is counted of it and thrown about it. The shader draws
-- all that follows her picture; this moves each spark, ring and glint and draws it a pixel of the game at a time.
local Comet = {}

type Colour = { number }
type Point = { x: number, y: number }

local function colour(red: number, green: number, blue: number): Colour
	return { red / 255, green / 255, blue / 255 }
end

-- The comet's colours, darkest first.
local GOLD: { Colour } = { colour(136, 56, 8), colour(216, 128, 16), colour(248, 200, 56), colour(248, 240, 152), colour(248, 248, 248) }

-- The colours of a shine not yet let go, darkest first: the white it flashes her when stored, cooling to the blues of the run
-- that stored it.
local STORED: { Colour } = { colour(41, 41, 206), colour(66, 148, 231), colour(115, 189, 255), colour(148, 222, 255), colour(255, 255, 255) }

-- The light it gives off, waiting and flying.
local STORED_LIGHT, GOLD_LIGHT = STORED[4], colour(255, 226, 150)

-- How far its light reaches and how strong it is, as the game's own light of her shinespark.
local LIGHT_REACH, LIGHT_STRENGTH = 230, 3

-- How many updates it goes out over once the spark is over, and how long what is thrown back from where it left lasts.
local FADE_UPDATES, TAKE_OFF_UPDATES = 22, 18

-- How long the tail may grow, and how much longer each update.
local TAIL_REACH, TAIL_GROWTH = 104, 9

-- How long a warble of the stored shine's sound is, in updates: what the outline shimmers by.
local WARBLE_UPDATES = 12.868

-- A spark struck off her: it flies fast, slows, falls, bounces off the room's ground, cools through its colours, and may burst.
type Spark = { x: number, y: number, goes_x: number, goes_y: number, age: number, lasts: number, bursts: boolean, cools: { Colour } }

-- A star's glint, or with no arms a bit of light: where in the room, how it goes, how long it lasts and how far its arms reach.
type Glint = { x: number, y: number, goes_x: number, goes_y: number, age: number, lasts: number, arms: number }

local sparks: { Spark } = {}
local glints: { Glint } = {}

-- How many updates it has been shown, how many of them flying, and how many since the spark was over.
local updates, flying, ending = 0, 0, 0

-- Where she was launched from, the way it is aimed or flies, and what it struck, once it has struck something.
local launched_at: Point = { x = 0, y = 0 }
local way: Point = { x = 0, y = -1 }
local struck: Point? = nil

-- The ways it may be aimed, by the cue that says so on each update it is aimed: while code has her in the windup's place, she is in
-- no shinespark that says the way itself.
local AIMED: { [string]: { across: number, down: number } } = {
	spark_aimed_up = { across = 0, down = -1 },
	spark_aimed_left = { across = -1, down = 0 },
	spark_aimed_right = { across = 1, down = 0 },
	spark_aimed_up_left = { across = -1, down = -1 },
	spark_aimed_up_right = { across = 1, down = -1 },
}

-- The way last cued, until a step has seen it; and whether, as of that step, it waits to be launched.
local cued: { across: number, down: number }? = nil
local aiming = false

-- How brightly the outline is lit.
local lit = 0.45

-- The pixels of a picture of hers, from its top left, and which places of it are hers; kept for each picture she has shown.
type Mask = { pixels: { Point }, hers: { [number]: boolean }, wide: number, high: number, ends_for: Point?, front: number, back: number }
local masks: { [string]: Mask } = {}

local function mask_of(picture): Mask
	local wide = picture:width()
	local key = string.format("%s %s %d", picture:picture(), tostring(picture:mirrored()), wide)
	local mask = masks[key]
	if mask == nil then
		mask = { pixels = {}, hers = {}, wide = wide, high = picture:height(), ends_for = nil, front = 0, back = 0 }
		local left, top = picture:x(), picture:y()
		for _, pixel in picture:pixels() do
			local x, y = pixel.x - left, pixel.y - top
			table.insert(mask.pixels, { x = x, y = y })
			mask.hers[y * wide + x] = true
		end
		masks[key] = mask
	end
	return mask
end

-- How far along its way her foremost pixel and her last lie from where she is, worked out once for each picture and way.
local function ends_of(mask: Mask, off_x: number, off_y: number): (number, number)
	local known = mask.ends_for
	if known == nil or known.x ~= way.x or known.y ~= way.y then
		local front, back = -math.huge, math.huge
		for _, pixel in mask.pixels do
			local along = pixel.x * way.x + pixel.y * way.y
			front, back = math.max(front, along), math.min(back, along)
		end
		mask.ends_for, mask.front, mask.back = way, front, back
	end
	local off = off_x * way.x + off_y * way.y
	return mask.front + off, mask.back + off
end

-- Where she is, in whole pixels.
local function place_of(spark): (number, number)
	local x, y = spark:position()
	return math.floor(x), math.floor(y)
end

-- A chance from nought to one that is always the same for the same two numbers.
local function chance(one: number, other: number): number
	return math.sin(one * 12.9898 + other * 78.233) * 43758.5453 % 1
end

local function turned(x: number, y: number, by: number): (number, number)
	local across, down = math.cos(by), math.sin(by)
	return x * across - y * down, x * down + y * across
end

-- Whether it throws anything about: not with REDUCED MOTION on, which leaves the outline, the comet and its light.
local function throws(look): boolean
	return not look:shows("reduced_motion")
end

local function strike(look, cools: { Colour }, x: number, y: number, goes_x: number, goes_y: number, lasts: number)
	table.insert(sparks, { x = x, y = y, goes_x = goes_x, goes_y = goes_y, age = 0, lasts = lasts, bursts = look:random_below(5) == 0, cools = cools })
end

-- A way back from the way she goes, turned aside by up to a spread, seldom by the whole of it.
local function back_by(look, spread: number): (number, number)
	return turned(-way.x, -way.y, (look:random() + look:random() - 1) * spread)
end

-- Strikes sparks off the side of her away from the way it is aimed: a spurt as each warble is loudest, more the longer she waits.
local function strike_aiming(look, picture, x: number, y: number)
	local mask = mask_of(picture)
	if #mask.pixels == 0 then
		return
	end
	local off_x, off_y = picture:x() - x, picture:y() - y
	for _ = 1, 2 + math.min(updates // 60, 1) do
		local from = mask.pixels[look:random_below(#mask.pixels) + 1]
		local at_x, at_y = from.x, from.y
		while true do
			local across, down = math.floor(at_x + 0.5), math.floor(at_y + 0.5)
			if across < 0 or down < 0 or across >= mask.wide or down >= mask.high or not mask.hers[down * mask.wide + across] then
				break
			end
			at_x, at_y = at_x - way.x, at_y - way.y
		end
		local goes_x, goes_y = back_by(look, 0.9)
		local speed = 1.4 + 2.4 * look:random()
		strike(look, STORED, x + off_x + at_x, y + off_y + at_y, goes_x * speed, goes_y * speed, 12 + look:random_below(16))
	end
end

-- Sparks fanned back from where it struck, wide along it.
local function fan(look, from: Point, many: number, speed: number)
	for _ = 1, many do
		local side = look:random() * 2 - 1
		local goes_x, goes_y = turned(-way.x, -way.y, side * 1.45)
		local fast = (1.2 + 3.6 * look:random()) * speed
		strike(look, GOLD, from.x + way.y * side * 7, from.y - way.x * side * 7, goes_x * fast, goes_y * fast, 16 + look:random_below(28))
	end
end

-- Whether the room stopped her: whether it is solid right past the edge of her body the way she flew. Up and across she ends only
-- where she can rise no further.
local function stopped(look, body): boolean
	local room = look:room()
	if way.y ~= 0 then
		for x = body.x, body.x + body.width - 1 do
			if room:solid_at(x, body.y - 1) then
				return true
			end
		end
		return false
	end
	local x = if way.x > 0 then body.x + body.width else body.x - 1
	for y = body.y, body.y + body.height - 1 do
		if room:solid_at(x, y) then
			return true
		end
	end
	return false
end

-- As it crashes, a shower of sparks fans back off what it struck, from the edge of her body the way she flew.
local function strike_off(look, body, x: number, y: number)
	-- Up and across it ends only where she can rise no further: what it struck is above her.
	local reach = if way.y ~= 0 then (y - body.y) / math.abs(way.y) elseif way.x > 0 then body.x + body.width - x else x - body.x
	struck = { x = x + way.x * (reach - 2), y = y + way.y * (reach - 2) }
	fan(look, struck, 46, 1)
end

-- What is thrown as it flies: a great shower of sparks back out of where she left and a few more off her as she goes, bits
-- breaking from the blast, and glints left behind her, one great one as she is launched.
local function throw_flying(look, picture, x: number, y: number)
	local mask = mask_of(picture)
	if #mask.pixels == 0 then
		return
	end
	local off_x, off_y = picture:x() - x, picture:y() - y
	local _, back = ends_of(mask, off_x, off_y)
	local aside_x, aside_y = way.y, -way.x
	if flying == 2 then
		for _ = 1, 22 do
			local side, speed = look:random() * 2 - 1, 0.5 + 2.2 * look:random()
			table.insert(glints, {
				x = launched_at.x - way.x * 12 + aside_x * side * 8, y = launched_at.y - way.y * 12 + aside_y * side * 8,
				goes_x = -way.x * speed + aside_x * side * 1.6, goes_y = -way.y * speed + aside_y * side * 1.6,
				age = 0, lasts = 12 + look:random_below(14), arms = 0,
			})
		end
	end

	if flying <= 8 then
		for _ = 1, if flying == 1 then 34 else 4 do
			local from_x, from_y = x + way.x * back, y + way.y * back
			if flying == 1 then
				local side = look:random() * 16 - 8
				from_x, from_y = x - way.x * 10 + aside_x * side, y - way.y * 10 + aside_y * side
			end
			local goes_x, goes_y = back_by(look, 1.7)
			local speed = 1.6 + 4.2 * look:random()
			strike(look, GOLD, from_x, from_y, goes_x * speed, goes_y * speed, 14 + look:random_below(24))
		end
	end

	if flying == 1 then
		table.insert(glints, { x = x, y = y, goes_x = 0, goes_y = 0, age = 0, lasts = 16, arms = 22 })
	end
	if updates % 3 == 0 then
		local from, along = mask.pixels[look:random_below(#mask.pixels) + 1], back * look:random()
		table.insert(glints, {
			x = x + off_x + from.x + way.x * along, y = y + off_y + from.y + way.y * along,
			goes_x = 0, goes_y = 0, age = 0, lasts = 12 + look:random_below(8), arms = 2 + look:random_below(3),
		})
	end
end

-- Moves each spark: slowed, falling, and turned back where it meets the ground, and four small ones where one bursts.
local function step_sparks(look)
	local room = look:room()
	local kept: { Spark } = {}
	for _, spark in sparks do
		spark.age += 1
		if spark.age > spark.lasts then
			if spark.bursts then
				for bit = 0, 3 do
					local goes_x, goes_y = turned(1.3, 0, (bit + look:random()) * math.pi / 2)
					table.insert(kept, { x = spark.x, y = spark.y, goes_x = goes_x, goes_y = goes_y, age = 0, lasts = 6, bursts = false, cools = spark.cools })
				end
			end
			continue
		end

		spark.goes_x, spark.goes_y = spark.goes_x * 0.94, spark.goes_y * 0.94 + 0.07
		local next_x, next_y = spark.x + spark.goes_x, spark.y + spark.goes_y
		if not room:solid_at(math.floor(next_x), math.floor(next_y)) then
			spark.x, spark.y = next_x, next_y
		elseif room:solid_at(math.floor(spark.x), math.floor(next_y)) then
			spark.goes_x, spark.goes_y = spark.goes_x * 0.7, spark.goes_y * -0.45
		else
			spark.goes_x, spark.goes_y = spark.goes_x * -0.45, spark.goes_y * 0.7
		end
		table.insert(kept, spark)
	end
	sparks = kept
end

local function step_glints()
	local kept: { Glint } = {}
	for _, glint in glints do
		glint.age += 1
		if glint.age <= glint.lasts then
			table.insert(kept, glint)
		end
	end
	glints = kept
end

-- Whether light may flash on her at once: with FLASHING on, and not where SOFT FLASHES softens it.
local function flashes(look): boolean
	return look:shows("flashing") and not look:shows("soft_flashes")
end

local function clear()
	updates, flying, ending, struck, aiming = 0, 0, 0, nil, false
	sparks, glints = {}, {}
end

function Comet.on_cue(self, cue: string)
	cued = AIMED[cue] or cued
end

-- One update of play: what of the shinespark is so now is counted, and what it throws thrown and moved.
function Comet.step(self)
	local spark, aimed = self.spark, cued
	cued = nil
	if spark == nil or spark:gone() then
		return
	end
	local flies = spark:flying()
	aiming = not flies and (aimed ~= nil or spark:winding_up())
	if aiming and (flying > 0 or ending > 0) then
		updates, flying, struck = 0, 0, nil
	end
	ending = if aiming or flies then 0 else ending + 1
	if updates == 0 and not aiming and not flies then
		return
	end
	if ending > FADE_UPDATES and #sparks == 0 then
		clear()
		return
	end

	updates += 1
	local x, y = place_of(spark)
	if aiming or flies then
		local across, down = spark:across(), spark:down()
		if aiming and aimed ~= nil then
			across, down = aimed.across, aimed.down
		end
		local long = math.sqrt(across * across + down * down)
		way = { x = across / long, y = down / long }
	end
	if flies then
		flying += 1
		if flying == 1 then
			launched_at = { x = x, y = y }
		end
	end

	local picture = spark:picture()
	if flying == 0 then
		local warbles = updates / WARBLE_UPDATES
		lit = if flashes(self) then 0.45 + 0.3 * math.cos(warbles * 2 * math.pi) else 0.45
		if aiming and picture ~= nil and throws(self) and warbles % 1 < 0.16 then
			strike_aiming(self, picture, x, y)
		end
	elseif not throws(self) then
		struck = nil
	elseif flies then
		if picture ~= nil then
			throw_flying(self, picture, x, y)
		end
	elseif ending == 1 and spark:crashing() then
		if picture ~= nil then
			local front = ends_of(mask_of(picture), picture:x() - x, picture:y() - y)
			table.insert(glints, { x = x + way.x * (front - 12), y = y + way.y * (front - 12), goes_x = 0, goes_y = 0, age = 0, lasts = 14, arms = 24 })
		end
		if stopped(self, spark:body()) then
			strike_off(self, spark:body(), x, y)
		end
	elseif struck ~= nil and ending <= 10 then
		fan(self, struck, 2, 0.6)
	end

	step_sparks(self)
	step_glints()
end

-- Draws the pixel a place of the room lies in.
local function dot(pen, x: number, y: number, in_colour: Colour)
	pen:rect(math.floor(x + 0.5), math.floor(y + 0.5), 1, 1, in_colour[1], in_colour[2], in_colour[3])
end

-- The take-off, where she left from: two rings of light thrown out flat across her way, one after the other, and a blast back out
-- of them.
local function draw_take_off(behind, front)
	local since = flying + ending
	if flying == 0 or since > TAKE_OFF_UPDATES then
		return
	end
	local aside_x, aside_y = way.y, -way.x
	for ring = 0, 1 do
		local age = since - 1 - ring * 4
		if age < 0 or age > 13 then
			continue
		end
		local open = 1 - (1 - age / 13) ^ 2.5
		local across = 8 + open * (if ring == 0 then 38 else 24)
		local deep = 2 + open * (if ring == 0 then 9 else 6)
		local back = 10 + ring * 7 + age * 0.8
		local middle_x, middle_y = launched_at.x - way.x * back, launched_at.y - way.y * back
		local last_x, last_y = math.huge, math.huge
		for part = 0, math.floor(math.pi * 4 * across) do
			-- Its light goes out in dashes, the far side of it first.
			local turn = part * 0.5 / across
			local far = math.sin(turn) > 0
			if age > 6 and chance(math.floor(turn * 7), ring) < (age - 6) / (if far then 6 else 9) then
				continue
			end
			local x = math.floor(middle_x + aside_x * math.cos(turn) * across + way.x * math.sin(turn) * deep + 0.5)
			local y = math.floor(middle_y + aside_y * math.cos(turn) * across + way.y * math.sin(turn) * deep + 0.5)
			if x ~= last_x or y ~= last_y then
				last_x, last_y = x, y
				dot(if far then behind else front, x, y, GOLD[math.clamp(5 - age // 4 - (if far then 1 else 0), 1, 5)])
			end
		end
	end

	if since > 12 then
		return
	end
	for line = -9, 9 do
		local height = (30 - math.abs(line) * 2.4) * (0.5 + 0.5 * chance(line, 5))
		local step = since * since * 0.3
		while step < math.min(height, since * 7) do
			local aside = line * (1 + step / 26)
			dot(behind, launched_at.x - way.x * (12 + step) + aside_x * aside, launched_at.y - way.y * (12 + step) + aside_y * aside,
				GOLD[math.clamp(5 - math.floor(step / height * 3) - since // 5, 1, 5)])
			step += 1
		end
	end
end

-- Each spark as a short streak the way it goes, hottest at its head, drawn in to one pixel as it slows and cools.
local function draw_sparks(pen)
	for _, spark in sparks do
		local hot = math.clamp(4 - math.floor((spark.age / spark.lasts) ^ 1.5 * 4.9), 0, 4)
		local speed = math.sqrt(spark.goes_x * spark.goes_x + spark.goes_y * spark.goes_y)
		local back_x, back_y = 0, 0
		if speed > 0 then
			back_x, back_y = -spark.goes_x / speed, -spark.goes_y / speed
		end
		for step = math.min(math.floor(speed * 1.8), 5), 0, -1 do
			dot(pen, spark.x + back_x * step, spark.y + back_y * step, spark.cools[math.max(hot - (step + 1) // 2, 0) + 1])
		end
	end
end

local ARMS = { { 0, -1 }, { 0, 1 }, { -1, 0 }, { 1, 0 } }

-- Each glint: a star opens in a third of its life and shuts over the rest, its arms white to gold; a bit cools.
local function draw_glints(pen)
	for _, glint in glints do
		local x, y = glint.x + glint.goes_x * glint.age, glint.y + glint.goes_y * glint.age
		local life = glint.age / glint.lasts
		local arms = math.round(glint.arms * (if life < 0.33 then life * 3 else (1 - life) * 1.5))
		for arm = arms, 1, -1 do
			local in_colour = GOLD[if arm * 3 <= arms then 5 elseif arm * 3 <= arms * 2 then 4 else 3]
			for _, to in ARMS do
				dot(pen, x + to[1] * arm, y + to[2] * arm, in_colour)
				if arm * 4 <= arms then
					dot(pen, x + (to[1] - to[2]) * arm, y + (to[2] + to[1]) * arm, GOLD[4])
				end
			end
		end
		dot(pen, x, y, GOLD[if glint.arms > 0 then 5 else math.clamp(5 - math.floor(life * 4.5), 1, 5)])
	end
end

-- Her shinespark each frame shown, in the game's place, in every room she is in: nothing until one winds up.
function Comet.draw_shinespark(self, spark)
	if spark ~= self.spark then
		-- In a room come to, nothing goes on but a flight through its door.
		self.spark = spark
		local flown = if spark:flying() then flying else 0
		clear()
		updates, flying = flown, flown
		launched_at = { x = -1000, y = -1000 }
	end
	if updates == 0 then
		return
	end

	local behind, front = self:pen("behind"), self:pen("front")
	if throws(self) then
		draw_take_off(behind, front)
	end
	draw_sparks(behind)
	draw_glints(front)

	local flies = spark:flying()
	if aiming or flies or spark:crashing() then
		local body = spark:body()
		local light = if aiming then STORED_LIGHT else GOLD_LIGHT
		front:light(body.x + body.width / 2, body.y + body.height / 2, LIGHT_REACH, LIGHT_STRENGTH, light[1], light[2], light[3], { shadows = true, air = true })
	end

	local picture = spark:picture()
	if picture == nil or ending > FADE_UPDATES then
		return
	end
	local x, y = place_of(spark)
	local reach = 0
	if flies then
		local gone_x, gone_y = x - launched_at.x, y - launched_at.y
		reach = math.min(8 + math.sqrt(gone_x * gone_x + gone_y * gone_y), TAIL_REACH, math.max(0, flying - 3) * TAIL_GROWTH)
	end
	local foremost, last = 0, 0
	if flying > 0 then
		foremost, last = ends_of(mask_of(picture), picture:x() - x, picture:y() - y)
	end
	for _, name in { "about", "body" } do
		local pen = self:pen(name)
		pen:set("at", x, y)
		pen:set("picture_at", picture:x(), picture:y())
		pen:set("way", way.x, way.y)
		pen:set("launched", if flying > 0 then 1 else 0)
		pen:set("flying", if flies then flying else 0)
		pen:set("updates", updates)
		pen:set("left", math.max(0, 1 - ending / FADE_UPDATES))
		pen:set("lit", lit)
		pen:set("reach", if name == "about" then reach else 0)
		pen:set("flashes", if flashes(self) then 1 else 0)
		pen:set("ends", foremost, last)
		pen:picture_seen(picture)
	end
end

return Comet
