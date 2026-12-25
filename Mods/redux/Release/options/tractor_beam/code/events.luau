--!strict
-- A beam charge held long enough draws the room's drops toward Samus, as TractorBeam.asm of Redux does ($86:EFE2).
-- After a hyper shot Redux pulls at the full reach for a moment, and this does not: she is said to charge nothing then.
local Events = {}

-- How many updates of charge the pull begins at, and the most pixels it reaches an update.
local STARTS, MOST_REACH = 60, 8

-- A whole turn, a half and a quarter, in the cartridge's angles.
local TURN, HALF, QUARTER = 256, 128, 64

-- An eighth of the shorter side over the longer, as the cartridge divides them: the longer counted within 256, so an aim
-- 256 pixels or more away is bent.
local function lean(short: number, long: number): number
	local run = long % 256
	local slope = if run == 0 then 65535 else (short * 256 % 65536) // run
	return slope // 8
end

-- The cartridge's angle of the aim at a point so far to the right and below ($A0:C0AE): none to the right, a quarter turn up.
local function aim(across: number, down: number): number
	local far_across, far_down = math.abs(across), math.abs(down)
	local left, up = across < 0, down < 0
	local way = if left == up then -1 else 1
	if far_down < far_across then
		return (if left then HALF else 0) + way * lean(far_down, far_across)
	end
	return (if up then QUARTER else -QUARTER) - way * lean(far_across, far_down)
end

-- The whole pixels of a reach along an angle's sine, by the cartridge's short product ($A0:B0B2, $A0:B0C6): what falls
-- short of a pixel is dropped, either way.
local function along(angle: number, reach: number): number
	local wrapped = angle % TURN
	local sine = math.min(255, math.floor(256 * math.sin(wrapped % HALF * math.pi / HALF)))
	local whole = sine * reach // 256
	return if wrapped >= HALF then -whole else whole
end

function Events.step(room: Room)
	local samus = room:player()
	local reach = math.min((samus:charged_for() - STARTS) // 2, MOST_REACH)
	if reach <= 0 then
		return
	end
	local x, y = samus:position()
	for _, drop in room:pickups() do
		local drop_x, drop_y = drop:position()
		local angle = aim(math.floor(drop_x) - math.floor(x), math.floor(drop_y) - math.floor(y))
		drop:set_position(drop_x + along(3 * QUARTER - angle, reach), drop_y + along(HALF - angle, reach))
	end
end

return Events
