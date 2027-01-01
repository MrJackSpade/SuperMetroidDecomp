-- Checks of the randomizer's logic, with the mod's files laid over the game's: its difficulties, the authored world, the
-- doors between areas, the pool of maps and the escape's timings.
local Expect = require("tests/expect.luau")
local Common = require("randomizer/common.luau")
local Settings = require("randomizer/settings.luau")
local Generate = require("randomizer/generate.luau")
local Logic = require("randomizer/logic.luau")
local Holdings = require("randomizer/holdings.luau")
local World = require("randomizer/world.luau")
local Traversal = require("randomizer/traversal.luau")
local Areas = require("randomizer/areas.luau")
local Maps = require("randomizer/maps.luau")
local Escape = require("randomizer/escape.luau")

local Checks = {}

local function logicOf(worker)
	return Logic.read(worker:read_data(Settings.LogicFile))
end

-- DIFFICULTY is one choice, which begins on EASY (#5011): each difficulty counts on everything the one before it does and
-- more, on a shorter runway, and leaves the player less energy and less time to spare.
function Checks.each_difficulty_counts_on_all_the_one_before_it_does_and_more(worker)
	local settings = Settings.read(worker:read_data(Settings.File))
	Expect.equal("easy", settings.difficulty, "the difficulty the page begins on")
	for at = 1, #Settings.Difficulties - 1 do
		local easier, harder = Settings.Difficulties[at], Settings.Difficulties[at + 1]
		local less, more = settings.skills[easier], settings.skills[harder]
		for _, set in { "techniques", "notables" } do
			for name in less[set] do
				Expect.isTrue(more[set][name] == true, harder .. " counts on " .. easier .. "'s " .. name)
			end
			Expect.isTrue(Common.count(more[set]) > Common.count(less[set]), harder .. " counts on more " .. set .. " than " .. easier)
		end
		Expect.isTrue(more.runway < less.runway and more.energyShare < less.energyShare and more.escapeTimerMultiplier < less.escapeTimerMultiplier,
			harder .. " leaves less to spare than " .. easier)
	end
end

-- The difficulty chosen is what the logic judges by (#5011): holding every item but the gravity suit, which EASY never
-- counts on the player doing without in Maridia, the player is counted on to reach more places at MEDIUM, and at HARD no
-- fewer than at MEDIUM.
function Checks.a_harder_difficulty_counts_on_reaching_more_without_the_gravity_suit(worker)
	local world = worker:world()
	local logic = logicOf(worker)
	local leads, _, items = Generate.authored(world)
	local typeOf = Generate.typeOf(world)
	local judged = World.ofLeads(logic, leads)
	local function reached(difficulty: string): number
		local settings = Generate.settings(worker, difficulty)
		local types = {}
		for _, place in Common.keys(items) do
			local type = typeOf(items[place])
			if type.grants_equipment ~= "gravity_suit" then
				table.insert(types, type)
			end
		end
		local held = Holdings.starting(settings):with(types)
		Expect.isFalse(held:owns("gravity_suit"), "the gravity suit is held")
		return Common.count(Traversal.of(judged, held, settings).places)
	end
	local easy, medium, hard = reached("easy"), reached("medium"), reached("hard")
	Expect.isTrue(easy < medium and medium <= hard, "the places reached: " .. easy .. " at EASY, " .. medium .. " at MEDIUM, " .. hard .. " at HARD")
end

-- Holding every item, a player the settings judge reaches every room of the logic and what finishes the game: the ground
-- an assumed fill stands on.
function Checks.holding_every_item_the_player_reaches_every_room_and_the_end(worker)
	local world = worker:world()
	local logic = logicOf(worker)
	local settings = Generate.settings(worker, "easy")
	local leads, _, items = Generate.authored(world)
	local reached = Traversal.of(World.ofLeads(logic, leads), Generate.everything(settings, items, Generate.typeOf(world)), settings)
	Expect.isTrue(reached.finishes, "the end is reached")
	Expect.equal(#logic.rooms, Common.count(reached.rooms), "the rooms reached")
end

-- The doors AREAS shuffles are VARIA's sixteen pairs (#5051), each door of a pair leading to the other as authored.
function Checks.the_doors_between_areas_are_varias_pairs_as_they_lead_as_authored(worker)
	local leads = Generate.authored(worker:world())
	Expect.equal(16, #Areas.Crossings, "the pairs")
	local doors = {}
	for _, pair in Areas.Crossings do
		doors[pair[1]], doors[pair[2]] = true, true
		Expect.equal(pair[2], leads[pair[1]], pair[1] .. " leads to")
		Expect.equal(pair[1], leads[pair[2]], pair[2] .. " leads to")
	end
	Expect.equal(32, Common.count(doors), "the doors of the pairs")
end

-- Every map of the pool fits the world: every exit it names is one of the world's, every room is placed, those it knows nothing of too, and every
-- door with a cap leads somewhere. Whether a world on it can be finished hangs on the doors and items it is dealt, and is
-- judged as one is made, as Map Rando does.
function Checks.every_map_of_the_pool_fits_the_world(worker)
	local world = worker:world()
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	Expect.isTrue(#pool.maps > 0, "the pool has maps")
	local exits, capped = {}, {}
	local authored = Generate.authored(world)
	for _, exit in world.exits do
		local door = Common.exit(exit.room, exit.name)
		table.insert(exits, door)
		if #exit.caps > 0 then
			capped[door] = true
		end
	end
	for at = 1, #pool.maps do
		local map = Maps.map(pool, at)
		local leads = Maps.leadsIn(map, exits)
		local places = Maps.placesOf(map)
		Maps.layTheRest(pool, world, leads, places)
		for _, room in world.rooms do
			Expect.isTrue(places[room.scene] ~= nil, "on map " .. at .. " the room " .. room.scene .. " is placed")
		end
		for _, door in exits do
			local was = authored[door]
			if was and capped[was] then
				Expect.isTrue(leads[door] ~= false, "on map " .. at .. " the door " .. door .. " leads somewhere")
			end
		end
	end
end

-- Rooms a mod puts in the world, which the pool knows nothing of, lie from the room they lead to as they were authored to, one
-- beyond another too, and their ways lead where they were; what the pool knows and the map leaves out stays left out.
function Checks.rooms_the_pool_does_not_know_are_laid_beside_the_one_they_lead_to(_worker)
	local site, lost = "rooms/crateria/landing_site.room", "rooms/crateria/parlor.room"
	local cabin, hold, far = "rooms/crateria/cabin.room", "rooms/crateria/hold.room", "rooms/far/far.room"
	local function room(scene, area, x, y)
		return { scene = scene, area = area, map_x = x, map_y = y }
	end
	local function exit(from, name, to, toExit)
		return { room = from, name = name, leads_to_room = to, leads_to_exit = toExit }
	end
	local world = {
		rooms = { room(site, "crateria", 23, 0), room(cabin, "crateria", 26, 5), room(hold, "crateria", 27, 5), room(lost, "crateria", 1, 1), room(far, "far", 4, 4) },
		exits = {
			exit(hold, "Out", cabin, "ToHold"), exit(cabin, "ToHold", hold, "Out"), exit(far, "Out", cabin, "ToFar"),
			exit(site, "In", cabin, "Out"), exit(cabin, "Out", site, "In"), exit(site, "ToParlor", lost, "ToSite"),
			exit(site, "ToTube", cabin, "Out"),
		},
	}
	local pool = { rooms = { "crateria/landing_site", "crateria/parlor" }, exits = {} }
	local leads = {}
	for _, each in world.exits do
		leads[Common.exit(each.room, each.name)] = false
	end
	leads[site .. "|ToTube"] = lost .. "|ToSite"
	local places = { [site] = { area = "maridia", x = 10, y = 20 } }
	Maps.layTheRest(pool, world, leads, places)
	local function lies(scene: string): string
		local place = places[scene]
		return if place then place.area .. " " .. place.x .. "," .. place.y else "nowhere"
	end
	Expect.equal(cabin .. "|Out", leads[site .. "|In"], "the way in")
	Expect.equal(site .. "|In", leads[cabin .. "|Out"], "the way out")
	Expect.equal(false, leads[site .. "|ToParlor"], "an exit between two rooms of the pool that it does not name")
	Expect.equal(lost .. "|ToSite", leads[site .. "|ToTube"], "an exit the map leads elsewhere than into the room it does not know")
	Expect.equal("maridia 13,25", lies(cabin), "the room beside one of the pool")
	Expect.equal("maridia 14,25", lies(hold), "the room beyond it")
	Expect.equal("far 4,4", lies(far), "a room of an area of its own")
	Expect.equal("maridia 10,20", lies(site), "a room of the pool")
	Expect.equal("nowhere", lies(lost), "a room of the pool the map leaves out")
end

-- Of the game's own rooms a map of the pool says all there is to say: laying the rest changes none of its leads.
function Checks.laying_the_rest_leaves_the_games_own_rooms_as_the_map_lays_them(worker)
	local world = worker:world()
	local pool = Maps.read(worker:read_data(Settings.MapsFile))
	local exits, known = {}, {}
	for _, room in pool.rooms do
		known[Common.sceneOf(room)] = true
	end
	for _, exit in world.exits do
		table.insert(exits, Common.exit(exit.room, exit.name))
	end
	local map = Maps.map(pool, 1)
	local was, leads, places = Maps.leadsIn(map, exits), Maps.leadsIn(map, exits), Maps.placesOf(map)
	Maps.layTheRest(pool, world, leads, places)
	for _, exit in world.exits do
		if known[exit.room] and exit.leads_to_room and known[exit.leads_to_room] then
			local name = Common.exit(exit.room, exit.name)
			Expect.equal(was[name], leads[name], name)
		end
	end
end

-- The way through the Tourian statues' room is open from the start, as Map Rando has it (get_initial_flag_vec of its
-- randomize.rs, #5067): the logic raises its flag as play begins, and a randomizer game records the fact that opens it.
function Checks.the_statues_room_is_open_from_the_start(worker)
	Expect.isTrue(World.RaisedFromTheStart.f_TourianOpen == true, "the logic has it open")
end

-- The escape's timings time the authored world as Map Rando times its vanilla map at Basic, EASY's: the way from Mother
-- Brain to the ship, 181.4 seconds of Map Rando's timings at its multiplier of 3.6, rounded up to 185.
function Checks.the_authored_worlds_escape_is_timed_as_map_rando_times_its_vanilla_map(worker)
	local leads = Generate.authored(worker:world())
	local times = Escape.read(worker:read_data(Settings.EscapeFile))
	Expect.equal(18500, Escape.hundredths(times, function(exit)
		return leads[exit] or nil
	end, Generate.settings(worker, "easy").skill), "the escape's hundredths of a second")
end

return Checks
