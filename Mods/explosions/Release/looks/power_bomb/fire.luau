--!strict
-- Power bomb, with the option Fire Power Bomb: a power bomb's blast drawn anew as hot gas, as benwolfram's pull request #5267
-- draws it with EXPLOSIONS set to FIRE (its PowerBombInDepth and PowerBombBlast), in place of the cartridge's oval
-- (draw_power_bomb_blast), the game's power bomb drawn in depth not made (load_power_bomb_in_depth). The bomb sits pending, its
-- glow pulsing, until the fuse's last 16 updates (in_depth.luau); over its last 56 the room is pinched in toward it, some 130
-- pixels out, most in a band about its ball, tightening steadily and hardest at the end; over its last 16 streaks of fire rush
-- in to it as the room darkens and its ball of energy swells, held still over the last 4 as the ball collapses to a white-hot
-- core. Then, for the cartridge's blast's length, its fire: hot gas bursting from the ball some 70 pixels out and following the
-- border of the hit's reach out update by update, hottest at its front, up to some 120 pixels out and thinning to wisps before
-- it, a faint heat following the hit's border beyond; swirling, rising and cooling from white through orange to red, leaving
-- smoke that dims and browns the room; the room shoved out from the bomb as it bursts and settling over 6 updates; its light
-- flickering and swaying, hot chunks of rock thrown out and embers drifting down after, all gone as the blast ends. Its pen pinch draws the pinch and the
-- gathering, never both in one frame, and its pen blast the fire. The gas is
-- worked out by the look's passes on the graphics card, the pull request's own simulation step for step (gas.gdshader); this
-- code says which step is shown when and what drives it, and works out the rest of the blast's numbers as the pull request's
-- does. How hot the fire is after each step, which its light and smoke follow, is baked from the pull request's own simulation
-- (heat.luau), as nothing is read back from the graphics card.
local in_depth = require("looks/power_bomb/in_depth.luau")
local numbers = require("looks/blasts/numbers.luau")
local heats = require("looks/power_bomb/heat.luau")

local Fire = {}

-- How many updates each step of the fire's own time lasts, as the pull request's code holds it: 2.4 as a 32-bit number.
local PACE = 2.4000000953674316

-- Over how many of its last updates the fire fades away.
local FADE_UPDATES = 16

-- How wide the fire is as it bursts out of the held ball, in pixels, and how far out its first burst reaches, in cells, over how
-- many steps; how far out at most its fire follows the hit, in cells; two of the game's pixels a cell.
local BURSTS_ACROSS, BURST, BURST_STEPS, MOST, CELL = 36, 36, 4, 60, 2

-- Over how many of the fuse's last updates the room is pinched in before the fire, how hard at most, how far out, how its pull
-- falls away, over what inner share it eases in, and how much brighter its violet heart is.
local PINCH_UPDATES, PINCH, PINCH_REACH, PINCH_FALLING, PINCH_HOLLOW, PINCH_GLOW = 56, 2.5, 130, 2, 0.4, 0.9

-- How hard the room is shoved out from the bomb as its fire bursts, and over how many updates the shove dies away.
local PUNCH, PUNCH_UPDATES = 1.6, 6

-- Over how many of the fuse's last updates all is held still at its tightest, to what share of its size the ball collapses
-- then, over how many the bomb gathers itself, and from what share of its gathering its ball shows.
local HOLD_UPDATES, HELD_BALL, PULL_UPDATES, BALL_FROM = 4, 0.45, 16, 0.3

-- How far its light reaches, round, its colour, and how strong it is at the hottest.
local LIGHT_REACH, STRONGEST = 280, 3.2

local between, whole = numbers.between, numbers.whole

-- A number as the pull request's code holds it, a 32-bit floating point number: rounded to 24 bits, a half to the even one.
local function f32(value: number): number
	if value == 0 then
		return 0
	end
	local mantissa, exponent = math.frexp(value)
	local scaled = mantissa * 16777216
	local below = math.floor(scaled)
	local over = scaled - below
	if over > 0.5 or (over == 0.5 and below % 2 == 1) then
		below += 1
	end
	return math.ldexp(below, exponent - 24)
end

-- The fire's own time, in steps of it, <updates> into the blast, as the pull request's code works it out.
local function age_of(updates: number): number
	return f32(updates / PACE)
end

-- A fire begun: where its bomb lies, the update of the look clock its count began on, how many updates it lasts, how far the
-- hit reaches across on each update and how far down for each pixel across, how many steps of its gas have been shown, what the
-- passes were last told, whether its bits are thrown, and its light as last worked out.
type Blast = {
	x: number,
	y: number,
	began: number,
	lasts: number,
	reaches: { number },
	down_share: number,
	shown: number,
	seen: number?,
	told: { { number } },
	thrown: boolean,
	drawn: number,
	lit_at: number,
	flicker: number,
	sway_x: number,
	sway_y: number,
}

-- The look's own state, made the first time it is asked for: what it keeps of each bomb, the fire now burning, and how many frames
-- it has drawn.
local function begin(look)
	in_depth.begin(look)
	if look.frames == nil then
		look.frames = 0
		look.fire = nil
	end
end

-- How far the hit reaches across, in pixels, at step <step> of the fire's own time.
local function reach_in(blast: Blast, step: number): number
	local count = #blast.reaches
	if count == 0 then
		return 0
	end
	return blast.reaches[math.clamp(math.floor(f32(step * PACE)), 0, count - 1) + 1]
end

-- How far out the fire's first burst has reached at step <step>, in cells.
local function burst_at(step: number): number
	local ball = BURSTS_ACROSS / CELL
	return ball + (BURST - ball) * (1 - math.exp(-step / 1.5))
end

-- The update a step of the gas begins on, as the pull request's code begins each as its own time reaches it: shown the update
-- after.
local function begins(step: number): number
	local update = math.max(0, math.floor(step * PACE) - 1)
	while math.floor(age_of(update)) < step do
		update += 1
	end
	return update
end

-- What a step of the gas is given: its number, the update it is shown on, its front and its front the step before, in cells; the
-- hit's reach across before it and at it, in pixels, and whether it is driven out. None where it would be shown after the blast.
local function step_of(blast: Blast, step: number): ({ number }, { number })
	local shown = begins(step) + 1
	if shown > blast.lasts then
		return { -1, 0, 0, 0 }, { 0, 0, 0, 0 }
	end
	local front = math.min(MOST, math.max(burst_at(step), reach_in(blast, step) / CELL))
	local prev = if step > 0 then math.min(MOST, math.max(burst_at(step - 1), reach_in(blast, step - 1) / CELL)) else 0
	local driving = step < BURST_STEPS or front > prev
	local from = if step > 0 then reach_in(blast, step - 1) else 0
	return { step, shown, front, prev }, { from, reach_in(blast, step), if driving then 1 else 0, 0 }
end

-- Has the passes that work the fire out drawn, or rest: they rest while no fire burns.
local function work(look, on: boolean)
	look:pass("gas"):set_resting(not on)
	look:pass("fire"):set_resting(not on)
end

-- A fire begun as its bomb's blast shows its first step, <step> of them shown already.
local function fire_of(look, bomb, step: number): Blast
	local x, y = bomb:position()
	local reaches = {}
	for at = 0, bomb:reach_steps() - 1 do
		table.insert(reaches, bomb:reach_at(at))
	end
	work(look, true)
	local gas = look:pass("gas")
	gas:set("shape", BURSTS_ACROSS / CELL, bomb:down_of(1))
	return {
		x = x,
		y = y,
		began = look:updates() - step,
		lasts = math.max(1, bomb:steps()),
		reaches = reaches,
		down_share = bomb:down_of(1),
		shown = 0,
		seen = nil,
		told = {},
		thrown = false,
		drawn = -1,
		lit_at = -1,
		flicker = 1,
		sway_x = 0,
		sway_y = 0,
	}
end

-- The chunks of hot rock thrown out as the fire first shows, falling and cooling to rest on the room's ground, and the embers
-- drifting down after, each to be gone as the blast ends; the speeds those they had in the fire's own time, slowed to the game's.
local function throw(look, blast: Blast, left: number)
	for _ = 1, 40 do
		local vx, vy = between(look, -5, 5) / PACE, between(look, -7, -1) / PACE
		local wait = math.floor(3 * PACE)
		look:throw("chunk", blast.x, blast.y - 4, vx, vy, { life = math.max(1, left - wait), size = if look:random() < 0.3 then 2 else 1, wait = wait })
	end
	for _ = 1, 50 do
		local x, y = blast.x + between(look, -128, 128), blast.y + between(look, -112, 40)
		local vy = between(look, 0.2, 0.6) / PACE
		local wait = math.floor((18 + whole(look, 0, 14)) * PACE)
		look:throw("drift", x, y, 0, vy, { life = math.clamp(left - wait, 1, math.floor(28 * PACE)), sway = 4, wait = wait })
	end
end

-- Draws the fire as it is now, once a frame, and tells its passes what to take next; answers whether it burns on.
local function show(look, blast: Blast): boolean
	local gas = look:pass("gas")
	local n = look:updates() - blast.began
	if n > blast.lasts then
		gas:set("active", 0)
		work(look, false)
		return false
	end
	if blast.drawn == look.frames then
		return true
	end
	blast.drawn = look.frames

	-- The steps the gas took since it was last told, as it took them: each on the first update it was due on in the frame.
	if blast.seen ~= nil and #blast.told == 2 then
		local seen = blast.seen :: number
		local a, b = blast.told[1], blast.told[2]
		local first_a = math.max(a[2], seen + 1)
		if a[1] >= 0 and first_a <= n then
			blast.shown = a[1] + 1
			if b[1] >= 0 and math.max(b[2], first_a + 1) <= n then
				blast.shown = b[1] + 1
			end
		end
	end
	local step_a, sweep_a = step_of(blast, blast.shown)
	local step_b, sweep_b = step_of(blast, blast.shown + 1)
	gas:set("active", 1)
	gas:set("age_seen", n)
	gas:set("step_a", step_a[1], step_a[2], step_a[3], step_a[4])
	gas:set("sweep_a", sweep_a[1], sweep_a[2], sweep_a[3], sweep_a[4])
	gas:set("step_b", step_b[1], step_b[2], step_b[3], step_b[4])
	gas:set("sweep_b", sweep_b[1], sweep_b[2], sweep_b[3], sweep_b[4])
	blast.told = { step_a, step_b }
	blast.seen = n

	local age = age_of(n)
	local heat = if blast.shown > 0 then heats[blast.shown] or 0 else 0
	local left = math.clamp((blast.lasts - n) / FADE_UPDATES, 0, 1)
	local pen = look:pen("blast")
	pen:set("middle", blast.x, blast.y)
	pen:set("age", age)
	pen:set("heat", heat)
	pen:set("wobble", math.max(0, 1 - age / 140))
	pen:set("fade", left)
	pen:rect(blast.x - 256, blast.y - 224, 512, 448)
	if not blast.thrown then
		blast.thrown = true
		throw(look, blast, blast.lasts - n)
	end

	-- The fire's light, flickering and swaying once an update, so the shadows of the room sway.
	local calm = look:shows("soft_flashes")
	if blast.lit_at ~= n then
		blast.lit_at = n
		blast.flicker = if calm then 1 else 0.85 + 0.15 * look:random()
		if calm then
			blast.sway_x, blast.sway_y = 0, 0
		else
			blast.sway_x = math.sin(age * 0.9) * 2 + between(look, -1.5, 1.5)
			blast.sway_y = math.cos(age * 0.7) * 1.5 + between(look, -1.5, 1.5)
		end
	end
	pen:light(blast.x + blast.sway_x, blast.y + blast.sway_y, LIGHT_REACH, STRONGEST * math.min(1, heat / 1.1) * blast.flicker * left,
		1, 0.67, 0.35, { shadows = true, air = true })

	-- The room shoved out from the bomb as the fire bursts, dying away at once and then to rest.
	if n < PUNCH_UPDATES then
		local x = n / PUNCH_UPDATES
		look:pen("pinch"):set("gathering", 0)
		in_depth.pinch(look, blast.x, blast.y, 150, 130, -PUNCH * (1 - x) * (1 - x) * (1 - x), PINCH_REACH, PINCH_FALLING, PINCH_HOLLOW, 0)
	end
	return true
end

-- How tight the pinch is, of its most, with <fuse_left> of the fuse left: steadily from the first, seen well before the end, and
-- harder over the last few, so it tightens into the burst; held at its most over the fuse's last updates.
local function tightening(fuse_left: number): number
	local x = math.clamp(1 - (fuse_left - HOLD_UPDATES) / (PINCH_UPDATES - HOLD_UPDATES), 0, 1)
	return 0.6 * x + 0.4 * x ^ 4
end

-- How far across the ball of energy reaches as the bomb gathers itself, <gather> from 0 to 1: none for the first part.
local function ball_across(gather: number): number
	if gather < BALL_FROM then
		return 0
	end
	return 2 + 7 * ((gather - BALL_FROM) / (1 - BALL_FROM)) ^ 1.6
end

-- The game's own power bomb drawn in depth is not made: this look draws in its place.
function Fire.load_power_bomb_in_depth(self, bomb) end

-- A power bomb, each frame while it is in the room: pending, pinching the room in, gathering itself, and from its blast's first
-- step its fire; a crystal flash's blast, the cartridge's oval, lit.
function Fire.draw_power_bomb_blast(self, bomb)
	begin(self)
	local kept = in_depth.kept(self, bomb)
	if bomb:crystal_flash() then
		in_depth.burn(self, bomb)
		return
	end
	in_depth.pend(self, bomb, kept, PULL_UPDATES)
	local x, y = bomb:position()
	local fuse_left = bomb:fuse_left()
	local step = bomb:step()
	local warp = PINCH * tightening(fuse_left)
	if step == nil and fuse_left > PULL_UPDATES and fuse_left <= PINCH_UPDATES then
		self:pen("pinch"):set("gathering", 0)
		in_depth.pinch(self, x, y, 150, 130, warp, PINCH_REACH, PINCH_FALLING, PINCH_HOLLOW, PINCH_GLOW)
	end

	-- The bomb gathers itself over the fuse's last updates, held whole once the fuse is out until its fire shows.
	local gather = -1
	if step == nil and fuse_left <= PULL_UPDATES then
		if fuse_left > 0 then
			gather = math.min(1, 1 - (fuse_left - HOLD_UPDATES) / (PULL_UPDATES - HOLD_UPDATES))
		elseif bomb:exploding() then
			gather = 1
		end
	end
	if gather >= 0 then
		-- The fire's passes make their pictures now, not as the blast shows.
		work(self, true)
		local held = fuse_left < HOLD_UPDATES
		local squeeze = if held then 1 - fuse_left / HOLD_UPDATES else 0
		local across = ball_across(gather) * (1 - (1 - HELD_BALL) * squeeze * squeeze)
		local down = math.max(1, bomb:down_of(across))
		local pen = self:pen("pinch")
		pen:set("gathering", 1)
		pen:set("middle", x, y)
		pen:set("k", gather)
		pen:set("time", gather)
		pen:set("radii", across, down)
		pen:set("warp", warp)
		pen:set("held", if held then 1 else 0)
		pen:set("pinch_reach", PINCH_REACH)
		pen:set("pinch_falling", PINCH_FALLING)
		pen:set("pinch_hollow", PINCH_HOLLOW)
		pen:rect(x - 300, y - 260, 600, 520)
		local reach = (across * 2.2 + 20 + 50 * gather) / in_depth.FLAT_TO
		local sway_x, sway_y = 0, 0
		if not self:shows("soft_flashes") then
			sway_x, sway_y = math.sin(gather * 22) * 2, math.cos(gather * 17) * 1.5
		end
		self:pen("pinch"):light(x + sway_x, y + sway_y, reach, 2.4 * gather, 1, 0.95, 0.8, { down = reach, shadows = true, air = true })
	end

	if step ~= nil and kept.blast == nil then
		kept.blast = fire_of(self, bomb, step)
		self.fire = kept.blast
	end
	if self.fire ~= nil and not show(self, self.fire) then
		self.fire = nil
	end
end

-- A frame begins: the fire burning is drawn, as it burns on after its bomb has gone.
function Fire.draw(self)
	begin(self)
	self.frames += 1
	if self.fire ~= nil and not show(self, self.fire) then
		self.fire = nil
	end
end

return Fire
