--!strict
-- Rain on the outer face of Samus's visor, an update at a time, as pull request #5104 has it. Rain strikes the glass as droplets, mostly
-- tiny; a droplet that lands on a bead joins it, so beads grow by gathering. A bead too heavy to cling runs, in fits and starts, sweeping
-- up the beads in its way (which speeds it) and drawn along the wet path of a run before it, shedding water to a wet trail and a few
-- small beads, and stops once it is light. Going under water washes the glass clear, and she comes out with it clear. Leaving the rain,
-- what is left dries away. What she does moves it: the air as she runs drives the heavier beads across, a landing or a hit jolts them
-- loose, a spin flings them out toward its edges, and a speed boost blows the glass all but clear.
--
-- It is laid out on a screen 720 rows tall and as wide as the display, and drawn in the game's own pixels by the shader seen.gdshader.
-- It is Luau and not a pass, since each bead gathers others and runs by itself.
local Optics = require("looks/visor/optics.luau")

local Drops = {}

local HEIGHT = 720

-- The most beads at once, so that a glass in steady rain shows the room through it, and the most trails kept.
local MOST_BEADS, MOST_TRAILS = 60, 48

-- The radius past which a bead is too heavy to cling and runs, and the one under which a run stops.
local RUNS_FROM, STOPS_UNDER = 9, 5.8

-- How many droplets strike the glass an update in steady rain: a share of the 600 of the room's nearer sheet of rain.
local STRIKES = 600 / 800

-- How many updates two beads take to settle into one after they join, rain takes to come on in full and to go, and a wash takes.
local SETTLE, RAIN_COMES, WASH = 9, 120, 6

-- How much larger than the layout's size a bead is drawn: fewer beads, larger.
local DRAW_SCALE = 1.3

-- The kinds of what is drawn, as the shader tells them apart by the red it is drawn in.
local TRAIL_DOWN, TRAIL_ACROSS, BEAD = 1 / 4, 2 / 4, 3 / 4

export type Trail = { xs: { number }, ys: { number }, width: number, age: number, holds: number, fades: number }

-- A bead: the middle of its round head, how large it is and how fast it runs; a seed for its outline's own irregularity and how flat it
-- lies on the glass, from nought to one each; the updates left of two settling into one after they join, the way the two lay and how far
-- apart, in its own radius; the updates a running one still clings for before it slips on; whether it dries whatever the rain, as one
-- left by a run does; how fast the air drives it across; and its trail while it runs.
export type Bead = {
	x: number, y: number, radius: number, speed: number, seed: number, flat: number, settle: number, toward_x: number, toward_y: number,
	apart: number, stuck: number, dries: boolean, drift: number, trail: Trail?,
}

export type State = { beads: { Bead }, trails: { Trail }, rain: number, shown: number, washing: number, was_under: boolean, width: number, gone: number, shed: number }

export type Push = { air: number, jolted: boolean, spinning: boolean, blowing: boolean }

function Drops.new(): State
	return { beads = {}, trails = {}, rain = 0, shown = 1, washing = -1, was_under = false, width = 1280, gone = 0, shed = 0 }
end

local function toward(value: number, target: number, by: number): number
	return if math.abs(target - value) <= by then target else value + math.sign(target - value) * by
end

local function trail_shown(trail: Trail): number
	return 1 - Optics.smooth((trail.age - trail.holds) / trail.fades)
end

local function bead_at(x: number, y: number, radius: number, seed: number, flat: number, dries: boolean): Bead
	return {
		x = x, y = y, radius = radius, speed = 0, seed = seed, flat = flat, settle = 0, toward_x = 0, toward_y = 1, apart = 0, stuck = 0,
		dries = dries, drift = 0, trail = nil,
	}
end

-- Joins another's water to a bead, which keeps going as it was. A join of two beads near in size shows: the one bead is drawn out toward
-- where the two lay and settles round.
local function join(bead: Bead, other: Bead)
	local a, b = bead.radius ^ 3, other.radius ^ 3
	local apart_x, apart_y = other.x - bead.x, other.y - bead.y
	if bead.speed <= 0 then
		bead.x, bead.y = (bead.x * a + other.x * b) / (a + b), (bead.y * a + other.y * b) / (a + b)
	end
	bead.flat = (bead.flat * a + other.flat * b) / (a + b)
	local was = bead.radius
	bead.radius = (a + b) ^ (1 / 3)
	local length = math.sqrt(apart_x * apart_x + apart_y * apart_y)
	if bead.speed <= 0 and other.radius > 0.35 * was and length > 0.1 then
		bead.settle, bead.toward_x, bead.toward_y = SETTLE, apart_x / length, apart_y / length
		bead.apart = math.min(0.7, length * 0.5 / bead.radius)
	end
	bead.dries = bead.dries and other.dries
	other.radius = 0
end

-- A droplet lands: on a bead it touches it joins it, and the bead grown takes in any it now touches; otherwise it clings where it fell. On
-- a glass already full of beads it runs into the nearest.
local function land(drops: State, drop: Bead)
	local nearest, nearest_sq = nil, 40 * 40
	for _, bead in drops.beads do
		if bead.radius > 0 and bead.speed <= 0 then
			local apart = (bead.x - drop.x) ^ 2 + (bead.y - drop.y) ^ 2
			if apart < (bead.radius + drop.radius + 1.6) ^ 2 then
				join(bead, drop)
				for _, other in drops.beads do
					if other ~= bead and other.radius > 0 and other.speed <= 0 and (other.x - bead.x) ^ 2 + (other.y - bead.y) ^ 2 < (bead.radius + other.radius) ^ 2 then
						join(bead, other)
						drops.gone += 1
					end
				end
				return
			end
			if apart < nearest_sq then
				nearest, nearest_sq = bead, apart
			end
		end
	end
	if #drops.beads - drops.gone < MOST_BEADS then
		table.insert(drops.beads, drop)
	elseif nearest then
		join(nearest, drop)
	end
end

-- A running bead leaves a trail from where it is.
local function leave_trail(drops: State, bead: Bead)
	local trail = {
		xs = { bead.x }, ys = { bead.y }, width = bead.radius * 0.9, age = 0, holds = if bead.dries then 100 else 200, fades = if bead.dries then 220 else 420,
	}
	bead.trail = trail
	table.insert(drops.trails, trail)
end

local function start_run(drops: State, bead: Bead)
	bead.speed = 0.25
	leave_trail(drops, bead)
end

-- What she does moves the water: the air as she moves drives the beads too heavy to cling across the glass, all but the smallest when she
-- is fast enough to blow it clear, a landing or a hit jolts the heavy ones loose, and a spin flings
-- them out from the middle of the glass.
local function shove(drops: State, bead: Bead, push: Push, chance: () -> number)
	local air = push.air * (if push.blowing then 3 else 1)
	local drift = math.sign(air) * math.max(0, math.abs(air) - 6 / bead.radius)
	bead.drift = toward(bead.drift, drift, 0.1 + math.abs(air) * 0.06)
	bead.x += bead.drift
	local out_x, out_y = bead.x - drops.width / 2, bead.y - HEIGHT / 2
	local out = math.sqrt(out_x * out_x + out_y * out_y)
	if push.spinning and bead.radius > 3 and out > 0 then
		local flung = (bead.radius - 3) * 0.15 / out
		bead.x += out_x * flung
		bead.y += out_y * flung
	end
	if not push.jolted or bead.speed > 0 or bead.stuck > 0 then
		return
	end
	if bead.radius > 6 and chance() < 0.6 then
		start_run(drops, bead)
		bead.speed = 1.5
	else
		bead.y += bead.radius * 0.15
	end
end

-- Where across the nearest fresh trail of another run lies just below a running bead, within its reach; nil if none.
local function wet_below(drops: State, bead: Bead): number?
	local best, reach = nil, bead.radius + 4
	for _, trail in drops.trails do
		if trail ~= bead.trail and trail_shown(trail) >= 0.3 and math.abs(trail.xs[1] - bead.x) <= 40 then
			for index, y in trail.ys do
				local across = math.abs(trail.xs[index] - bead.x)
				if y > bead.y and y < bead.y + 12 and across < reach then
					best, reach = trail.xs[index], across
				end
			end
		end
	end
	return best
end

-- A running bead goes in fits and starts: it slips, catches on the glass for a moment, and slips on, faster the heavier it is. It sweeps
-- up the beads in its way, which feeds it, and loses water to its trail and to the few small beads it leaves, until it is light enough
-- to cling.
local function run_on(drops: State, bead: Bead, left: { Bead }, chance: () -> number)
	if bead.stuck > 0 then
		bead.stuck -= 1
		if bead.stuck == 0 then
			bead.speed = 0.25
		end
		return
	end
	-- On glass a run before it has wetted it slips freely, quicker, and is drawn along that run's path.
	local wet_x = wet_below(drops, bead)
	local most = math.min(4.2, 0.4 + (bead.radius - STOPS_UNDER) * 0.3) * (if wet_x then 1.3 else 1)
	bead.speed = math.min(most, bead.speed + 0.06 + 0.01 * bead.radius)
	if wet_x == nil and bead.radius < 11 and chance() < 0.035 then
		bead.speed, bead.stuck = 0, 4 + math.floor(chance() * 22)
	end
	bead.y += bead.speed
	bead.x += if wet_x then math.clamp(wet_x - bead.x, -0.5, 0.5) + (chance() - 0.5) * 0.2
		else math.sin(bead.y * 0.035 + bead.seed * 40) * 0.35 + (chance() - 0.5) * 0.5
	-- A run longer than its trail stays wet goes on with a fresh one, so that the glass just behind it is always wet.
	if bead.trail and bead.trail.age > bead.trail.holds then
		leave_trail(drops, bead)
	end
	local trail = bead.trail
	if trail and (trail.xs[#trail.xs] - bead.x) ^ 2 + (trail.ys[#trail.ys] - bead.y) ^ 2 > 9 then
		table.insert(trail.xs, bead.x)
		table.insert(trail.ys, bead.y)
	end

	-- What it touches on its way down joins it.
	for _, other in drops.beads do
		if other ~= bead and other.radius > 0 and other.y > bead.y - bead.radius
			and (other.x - bead.x) ^ 2 + (other.y - bead.y) ^ 2 < (bead.radius + other.radius * 0.8) ^ 2 then
			join(bead, other)
			drops.gone += 1
			bead.speed += 0.3
		end
	end

	bead.radius = math.max(0, bead.radius ^ 3 - 0.3 * bead.speed * bead.radius) ^ (1 / 3)
	-- Blown across, it sheets away whole rather than leaving beads behind.
	if math.abs(bead.drift) < 2 and #drops.beads - drops.gone + drops.shed < MOST_BEADS and chance() < 0.04 * bead.speed then
		drops.shed += 1
		local x, radius, seed = bead.x + (chance() - 0.5) * bead.radius, 1.2 + chance() * 2.2, chance()
		table.insert(left, bead_at(x, bead.y - bead.radius - 2, radius, seed, chance(), true))
	end
	if bead.radius < STOPS_UNDER then
		bead.speed, bead.stuck, bead.trail, bead.dries = 0, 0, nil, true
	end
end

-- One update of the glass: whether rain falls on her, whether her head is under water, what she does to it, and the look's own chance.
function Drops.step(drops: State, raining: boolean, under: boolean, push: Push, chance: () -> number)
	-- Going under washes the glass: what is on it goes in a few updates, and nothing gathers under water.
	if under and not drops.was_under and (#drops.beads > 0 or #drops.trails > 0) then
		drops.washing = 0
	end
	drops.was_under = under
	if drops.washing >= 0 then
		drops.washing += 1
		drops.shown = 1 - drops.washing / WASH
		if drops.washing >= WASH then
			drops.beads, drops.trails, drops.washing, drops.shown = {}, {}, -1, 1
		end
	end

	-- Rain strikes as droplets, most of them tiny, and a strike now and then throws a few specks round it.
	drops.rain = toward(drops.rain, if raining and not under then 1 else 0, 1 / RAIN_COMES)
	if not under and chance() < STRIKES * drops.rain then
		local x, y = chance() * drops.width, chance() * HEIGHT * 0.92
		land(drops, bead_at(x, y, 1.6 + 7.2 * chance() * chance(), chance(), chance(), false))
		if chance() < 0.25 then
			for _ = 1, math.floor(1 + chance() * 3) do
				land(drops, bead_at(x + (chance() - 0.5) * 24, y + (chance() - 0.5) * 24, 0.9 + chance() * 0.9, chance(), chance(), false))
			end
		end
	end

	-- Out of the rain, what it left dries away as water does: the small soon, the large over several seconds.
	local drying, left = 1 - drops.rain, {}
	drops.shed = 0
	for _, bead in drops.beads do
		if bead.radius > 0 then
			bead.settle = math.max(0, bead.settle - 1)
			shove(drops, bead, push, chance)
			if bead.speed > 0 or bead.stuck > 0 then
				run_on(drops, bead, left, chance)
			elseif bead.radius > RUNS_FROM then
				start_run(drops, bead)
			end
			if bead.speed <= 0 then
				bead.radius -= (0.004 + 0.0018 * bead.radius) * (if bead.dries then 1 else drying)
			end
			-- One off any side of the glass is gone.
			if bead.radius > 0.5 and bead.y > -30 and bead.y < HEIGHT + 30 and bead.x > -30 and bead.x < drops.width + 30 then
				table.insert(left, bead)
			end
		end
	end
	drops.gone = 0
	local beads = {}
	for _, bead in left do
		if bead.radius > 0.5 then
			table.insert(beads, bead)
		end
	end
	drops.beads = beads
	local trails = {}
	for _, trail in drops.trails do
		trail.age += 1
		if trail_shown(trail) > 0 then
			table.insert(trails, trail)
		end
	end
	while #trails > MOST_TRAILS do
		table.remove(trails, 1)
	end
	drops.trails = trails
end

-- Whether there is any water on the glass.
function Drops.any(drops: State): boolean
	return #drops.beads > 0 or #drops.trails > 0
end

-- Each trail, a rectangle for each run of it that goes on straight, a game's pixel wider each side: its kind in red, how far along the
-- trail it begins in green, and how much of it shows in its alpha.
local function draw_trails(drops: State, pen, view, scale: number)
	for _, trail in drops.trails do
		local shown, count = trail_shown(trail) * drops.shown, #trail.xs
		if shown > 0 and count >= 2 then
			local along, from, started = 0, 1, 0
			local function half_at(gone: number): number
				return math.ceil(trail.width * DRAW_SCALE * math.min(1, 0.3 + gone / 24) * 0.5 * scale * 4) / 4 + 1
			end
			for index = 2, count do
				local dx, dy = trail.xs[index] - trail.xs[index - 1], trail.ys[index] - trail.ys[index - 1]
				along += math.sqrt(dx * dx + dy * dy)
				local down = math.abs(dy) >= math.abs(dx)
				local x = math.round(trail.xs[index] * scale)
				-- A run goes on while the trail comes down the same column of the game's pixels as wide as it was.
				local goes_on = down and index < count and math.round(trail.xs[index + 1] * scale) == x and half_at(along + 3) == half_at(along)
					and trail.ys[index + 1] > trail.ys[index]
				if not goes_on then
					local half, x0, y0 = half_at(along), trail.xs[from] * scale, trail.ys[from] * scale
					local x1, y1 = trail.xs[index] * scale, trail.ys[index] * scale
					if down then
						pen:rect(view.x + x - half, view.y + math.min(y0, y1), 2 * half, math.abs(y1 - y0), TRAIL_DOWN, started % 1024 / 1024, 0, shown)
					else
						pen:rect(view.x + math.min(x0, x1), view.y + (y0 + y1) / 2 - half, math.abs(x1 - x0), 2 * half, TRAIL_ACROSS, started % 1024 / 1024, 0, shown)
					end
					from, started = index, along
				end
			end
		end
	end
end

-- Draws the water with the pen that reads the room, which it bends: its trails, and over them its beads, each turned the way it moves, its
-- round head at its place, drawn out behind it as far as it stretches; or, settling after a join, about its middle, turned the way the two lay.
function Drops.draw(drops: State, pen, view)
	local scale = view.height / HEIGHT
	draw_trails(drops, pen, view, scale)
	for _, bead in drops.beads do
		local radius = bead.radius * DRAW_SCALE * scale
		local x, y = math.round(bead.x * scale), math.round(bead.y * scale)
		local dir_x, dir_y, drawn_out, reach = 0, 1, 0, radius
		local pinch = if bead.settle <= 0 or bead.speed > 0 then 0 else bead.apart * Optics.smooth(bead.settle / SETTLE)
		if pinch > 0 then
			dir_x, dir_y, drawn_out, reach = bead.toward_x, bead.toward_y, 0.5 + pinch / 2, radius * (1 + pinch)
		else
			local moving = math.sqrt(bead.drift * bead.drift + bead.speed * bead.speed)
			local stretch = if moving > 0.2 then 1 + math.min(0.9, moving * 0.3) elseif bead.stuck > 0 then 1.25 else 1 + math.max(0, bead.radius - 6) * 0.008
			if moving > 0.2 then
				dir_x, dir_y = bead.drift / moving, bead.speed / moving
			end
			drawn_out, reach = (stretch - 1) / 2, radius * (2 * stretch - 1)
		end
		pen:carry("bead", x, y, radius, bead.seed)
		pen:carry("lies", dir_x, dir_y, drawn_out, bead.flat)
		pen:rect(view.x + x - reach - 1, view.y + y - reach - 1, 2 * reach + 2, 2 * reach + 2, BEAD, 0, 0, drops.shown)
	end
end

return Drops
