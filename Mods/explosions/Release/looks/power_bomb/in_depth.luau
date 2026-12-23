--!strict
-- What a power bomb shows before its blast, and its light, as benwolfram's pull request #5267 draws them (its
-- PowerBombInDepth), shared by the bleach (bleach.luau) and the fire (fire.luau): the bomb sitting pending, its glow
-- pulsing quicker as the fuse runs down and lighting the room about it; the room pinched in toward it over the fuse's last
-- updates; and a crystal flash's blast, which shows the cartridge's oval, lit by a light flat to the oval's edge as the
-- cartridge's oval lights all it covers. The game's own power bomb drawn in depth is not made (load_power_bomb_in_depth).
local InDepth = {}

-- A colour as a look gives one.
export type Colour = { red: number, green: number, blue: number }

-- How far out from its middle, of its whole reach, a flat light of the pull request's is full: a light's reach is what is
-- full divided by this.
InDepth.FLAT_TO = 0.85

-- What the look keeps of one bomb, by its handle: the update of the look clock it was last drawn at, its pulse's phase and
-- the update the phase was moved on to, and its blast once begun.
export type Kept = { drawn: number, phase: number, phase_at: number, blast: any? }

-- What the look keeps of the bomb it is handed, made the first time it is drawn.
function InDepth.kept(look, bomb): Kept
	local kept = look.bombs[bomb]
	if kept == nil then
		kept = { drawn = look:updates(), phase = 0, phase_at = look:updates(), blast = nil }
		look.bombs[bomb] = kept
	end
	kept.drawn = look:updates()
	return kept
end

-- The look's own state, made the first time it is asked for: what it keeps of each bomb, by its handle.
function InDepth.begin(look)
	if look.bombs == nil then
		look.bombs = setmetatable({}, { __mode = "k" })
	end
end

-- The bomb sits pending until it goes off, as in the later games: its glow pulses, slow at first and quicker as the fuse
-- runs down (a step of its phase each update, the step a 22nd at first and a 6th at the end), lighting the room about it in a
-- light flat to 26 pixels out, 10 more at its pulse's peak; with SOFT FLASHES the pulse holds at its middle. Before its fire
-- gathers it pends to <pends_to> updates of the fuse left. Answers whether it lit the room.
function InDepth.pend(look, bomb, kept: Kept, pends_to: number): boolean
	local fuse_left = bomb:fuse_left()
	if not (fuse_left > pends_to and bomb:step() == nil and not bomb:exploding()) then
		kept.phase_at = look:updates()
		return false
	end
	local waited = 1 - (fuse_left - pends_to) / math.max(1, bomb:fuse_updates() - pends_to)
	local now = look:updates()
	kept.phase += (now - kept.phase_at) / (22 - 16 * waited)
	kept.phase_at = now
	local pulse = if look:shows("soft_flashes") then 0.5 else 0.5 + 0.5 * math.cos(kept.phase * 2 * math.pi)
	local x, y = bomb:position()
	local reach = (26 + 10 * pulse) / InDepth.FLAT_TO
	look:pen("pinch"):light(x, y, reach, (0.5 + 0.9 * pulse) * (0.6 + 0.4 * waited), 1, 0.9, 0.6, { down = reach, shadows = true, air = true })
	return true
end

-- The room pinched in toward a bomb lying at <x>, <y> over a pinch's pen: within an oval <half_x> by <half_y> about it, as hard
-- as <strength>, the pull out to <reach> pixels, falling away as the power <falling>, eased in over the inner <hollow> share,
-- its violet heart as bright as <glow>.
function InDepth.pinch(look, x: number, y: number, half_x: number, half_y: number, strength: number, reach: number, falling: number, hollow: number, glow: number)
	local pen = look:pen("pinch")
	pen:set("middle", x, y)
	pen:set("strength", strength)
	pen:set("pinch_reach", reach)
	pen:set("pinch_falling", falling)
	pen:set("pinch_hollow", hollow)
	pen:set("glow", glow)
	pen:rect(x - half_x, y - half_y, half_x * 2, half_y * 2)
end

-- How bright a colour of the cartridge's glow is: its brightest part.
local function brightness(colour: Colour): number
	return math.max(colour.red, colour.green, colour.blue)
end

-- The step at which the cartridge's oval, done with its first quick sweep out, starts again from small: the first that is
-- smaller than the one before it; none, the first step, where it only grows.
local function sweep_end(bomb): number
	for step = 1, bomb:steps() - 1 do
		if bomb:oval_at(step) < bomb:oval_at(step - 1) then
			return step
		end
	end
	return 0
end

-- A blast the cartridge's oval shows (a crystal flash's): the oval is the game's, lit once its first quick sweep is done by a
-- light flat to the oval's edge, the oval's shape, as strong as 3.2 at the brightest of its glow, going from white to warm as
-- it fades, out where it is all but dark.
function InDepth.burn(look, bomb)
	look:draw_base()
	local step = bomb:step()
	if step == nil or step >= bomb:steps() or step < sweep_end(bomb) or bomb:oval_at(step) <= 0 then
		return
	end
	local peak = 0
	for each = 0, bomb:steps() - 1 do
		peak = math.max(peak, brightness(bomb:glow_at(each)))
	end
	if peak <= 0 then
		return
	end
	local bright = brightness(bomb:glow_at(step)) / peak
	if bright <= 0.02 then
		return
	end
	local across = bomb:oval_at(step)
	local down = bomb:down_of(across)
	local x, y = bomb:position()
	local reach = math.max(1, across) / InDepth.FLAT_TO
	local warm = 1 - bright
	look:pen("pinch"):light(x, y, reach, 3.2 * bright, 1, 1 - 0.4 * warm, 1 - 0.7 * warm,
		{ down = reach * down / math.max(1, across), shadows = true, air = true })
end

return InDepth
