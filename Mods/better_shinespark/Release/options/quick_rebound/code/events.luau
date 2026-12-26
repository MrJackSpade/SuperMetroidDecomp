--!strict
-- A shinespark's crash is cut short: held a moment, she is thrown back off a wall (shinespark_thrown.luau), and anywhere else she falls,
-- softly at first off a ceiling.
local Events = {}

-- How long the crash holds her: against a wall or in the open, and against a ceiling, where she hangs a moment longer.
local HELD_UPDATES, CEILING_HELD_UPDATES = 4, 12

-- For how long she falls softly off a ceiling, and the share of gravity that then pulls her.
local SOFT_UPDATES, SOFT_SHARE = 30, 0.25

-- The energy below which a flight ends for want of it (the cartridge's $90:D0AB): one that ends with more struck something.
local LEAST_ENERGY = 30

-- Her energy as the last update ended, and whether the crash she is in struck something.
local energy, struck = 0, false

-- For how many updates a crash has held her, and what is left of a soft fall and her speed down in it.
local held, soft, fell = 0, 0, 0

-- The shinespark she is in; nil while she is in none.
local function spark_of(samus: Samus): any
	local state = samus:state()
	return if state:name() == "ShinesparkState" then state else nil
end

-- Takes from her what gravity gave her on this update, but for its share, until she lands, rises or does something else.
local function fall_softly(samus: Samus)
	local across, down = samus:speed()
	if down < fell or samus:is_on_ground() or spark_of(samus) ~= nil then
		soft = 0
		return
	end
	soft -= 1
	fell += (down - fell) * SOFT_SHARE
	samus:set_speed(across, fell)
end

function Events.step(room: Room)
	local samus = room:player()
	if soft > 0 then
		fall_softly(samus)
	end

	local before, spark = energy, spark_of(samus)
	energy = samus:amount("energy")
	if spark == nil or not spark:is_crashing() then
		held = 0
		return
	end
	if held == 0 then
		struck = before >= LEAST_ENERGY
	end

	-- Let fall drained as it crashes, she is put in a stand's body, and the crash carries her until that fall comes.
	if samus:form() == "standing" then
		return
	end
	held += 1
	if held < HELD_UPDATES then
		return
	end

	local rose = spark:down() ~= 0
	local ceiling, wall = struck and rose, struck and not rose
	if ceiling and held < CEILING_HELD_UPDATES then
		return
	end
	samus:enter_state(if wall then "code/shinespark_thrown.luau" else "code/shinespark_dropped.luau")
	if ceiling then
		soft, fell = SOFT_UPDATES, 0
	end
end

return Events
