-- The randomizer as a way to play: RANDOMIZER's page of features. ITEMS, a toggle; ROOMS, a choice of NONE, MAP
-- and AREAS (#4930); OBJECTIVES, Map Rando's choice of what must be done before the way to Mother Brain opens, NONE at
-- first (#5068, #5175); DIFFICULTY, a choice of EASY, MEDIUM and HARD (#5011), the others beginning as the settings have
-- them; then START, and the game's BACK. Confirm flips the toggle and steps a choice on, left and right step a choice back
-- and on. START with nothing randomized begins the game itself, with its opening; with anything, it makes a world of those
-- features first, as a job off the game's own thread while the page says it is making it (generate.luau), and begins the
-- game in it at Samus's gunship, with no opening and no Ceres (#4925). A world that cannot be made is said so, and the page
-- stays for the features to be changed. Beneath the rows, a few lines say what the feature the cursor is on does: on a row
-- of choices, what the choice made does; on START, which of the two games it begins.
--
-- The rooms are laid out anew only with the items placed anew, as Map Rando and VARIA have it: with the items where the
-- scenes put them, a world whose doors lead elsewhere is next to never finishable, and none was ever made (#5270). So a
-- choice of ROOM RANDOMIZE but NONE turns ITEMS on, and turning ITEMS off has ROOM RANDOMIZE be NONE.
local Settings = require("randomizer/settings.luau")
local Objectives = require("randomizer/objectives.luau")
local Generate = require("randomizer/generate.luau")
local Doors = require("randomizer/doors.luau")

local Page = {}

-- The gunship, where a randomized game begins, and the facts such a game records as it begins: every item there from the
-- start, and the way into Tourian open.
local GunshipRoom, GunshipEntry = "rooms/crateria/landing_site.room", "AtGunship"
local BeginsWith = { "all_items_spawn", "tourian_unlocked" }

-- The sound of a choice stepped, the menus' own.
local SelectSound = "samus_menu_confirm"

-- ROOMS' choices in the order it steps through them, each by the words that name it and those that say what it does.
local RoomChoices = {
	{ value = "none", words = "menu_none", description = "randomizer_rooms_none_description" },
	{ value = "map", words = "randomizer_map", description = "randomizer_map_description" },
	{ value = "areas", words = "randomizer_areas", description = "randomizer_areas_description" },
}

-- OBJECTIVES' choices (#5068), as RoomChoices are ROOMS'.
local ObjectiveChoices = {}
for _, choice in Objectives.Choices do
	table.insert(ObjectiveChoices, {
		value = choice,
		words = if choice == "none" then "menu_none" else "randomizer_" .. choice,
		description = if choice == "none" then "randomizer_objectives_none_description" else "randomizer_" .. choice .. "_description",
	})
end

-- DIFFICULTY's choices, as RoomChoices are ROOMS'.
local DifficultyChoices = {}
for _, difficulty in Settings.Difficulties do
	table.insert(DifficultyChoices, { value = difficulty, words = "randomizer_" .. difficulty, description = "randomizer_" .. difficulty .. "_description" })
end

-- ITEMS' two, as RoomChoices are ROOMS'.
local ItemChoices = {
	{ value = "on", words = "menu_on", description = "randomizer_items_description" },
	{ value = "off", words = "menu_off", description = "randomizer_items_off_description" },
}

local function choiceOf(choices, value: string)
	for at, choice in choices do
		if choice.value == value then
			return at, choice
		end
	end
	error("\"" .. tostring(value) .. "\" is none of the page's choices.")
end

local function show(self)
	self:set_value(self.rows.items, self:words(if self.items then "menu_on" else "menu_off"))
	self:set_value(self.rows.rooms, self:words(select(2, choiceOf(RoomChoices, self.rooms)).words))
	self:set_value(self.rows.objectives, self:words(select(2, choiceOf(ObjectiveChoices, self.objectives)).words))
	self:set_value(self.rows.difficulty, self:words(select(2, choiceOf(DifficultyChoices, self.difficulty)).words))
end

-- Whether START begins the game itself: neither the items nor the rooms are randomized.
local function isOriginal(self): boolean
	return not self.items and self.rooms == "none"
end

-- Says what is said, or what the row the cursor is on does.
local function describe(self)
	local words = self.said
	if not words then
		local row = self.row
		if row == self.rows.items then
			words = select(2, choiceOf(ItemChoices, if self.items then "on" else "off")).description
		elseif row == self.rows.rooms then
			words = select(2, choiceOf(RoomChoices, self.rooms)).description
		elseif row == self.rows.objectives then
			words = select(2, choiceOf(ObjectiveChoices, self.objectives)).description
		elseif row == self.rows.difficulty then
			words = select(2, choiceOf(DifficultyChoices, self.difficulty)).description
		elseif row == self.rows.start then
			words = if isOriginal(self) then "randomizer_start_original_description" else "randomizer_start_description"
		end
	end
	self:say(if words then self:words(words) else "")
end

-- Steps the choice of the row the cursor is on so many on, round again past either end, and says what the choice made does.
local function stepChoice(self, by: number)
	local function stepped(choices, value: string): string
		local at = choiceOf(choices, value)
		return choices[(at - 1 + by + #choices) % #choices + 1].value
	end
	if self.row == self.rows.items then
		self.items = not self.items
		if not self.items then
			self.rooms = "none"
		end
	elseif self.row == self.rows.rooms then
		self.rooms = stepped(RoomChoices, self.rooms)
		if self.rooms ~= "none" then
			self.items = true
		end
	elseif self.row == self.rows.objectives then
		self.objectives = stepped(ObjectiveChoices, self.objectives)
	else
		self.difficulty = stepped(DifficultyChoices, self.difficulty)
	end
	self.said = nil
	show(self)
	describe(self)
end

local function isChoice(self, row: number?): boolean
	return row == self.rows.items or row == self.rows.rooms or row == self.rows.objectives or row == self.rows.difficulty
end

function Page.enter(self)
	local settings = Settings.read(self:read_data(Settings.File))
	self.items, self.rooms, self.objectives, self.difficulty = settings.items, Settings.roomsAtFirst(settings), "none", settings.difficulty
	if self.rooms ~= "none" then
		self.items = true
	end
	self.rows = {
		items = self:add_row(self:words("randomizer_items")),
		rooms = self:add_row(self:words("randomizer_rooms")),
		objectives = self:add_row(self:words("randomizer_objectives")),
		difficulty = self:add_row(self:words("randomizer_difficulty")),
		start = self:add_row(self:words("randomizer_start")),
	}
	for row, choices in { [self.rows.items] = ItemChoices, [self.rows.rooms] = RoomChoices, [self.rows.objectives] = ObjectiveChoices, [self.rows.difficulty] = DifficultyChoices } do
		for _, choice in choices do
			self:add_choice(row, self:words(choice.words), self:words(choice.description))
		end
	end
	show(self)
end

function Page.on_moved_to(self, row: number)
	self.row = row
	self.said = nil
	describe(self)
end

-- Begins the game: the game itself, with neither the items nor the rooms randomized; or once a world of the features is
-- made, at the gunship.
local function begin(self)
	if isOriginal(self) then
		self:begin_new_game()
		return
	end
	self.making = self:run_job(Generate.run, {
		items = self.items, rooms = self.rooms, objectives = self.objectives, difficulty = self.difficulty, seed = self:random():below(2147483647),
	})
	self.said = "randomizer_making"
	describe(self)
end

function Page.on_chosen(self, row: number)
	if self.making then
		return
	end
	if isChoice(self, row) then
		stepChoice(self, 1)
	elseif row == self.rows.start then
		begin(self)
	end
end

function Page.step(self)
	if self.making then
		if not self.making:is_done() then
			return
		end
		local made = self.making:result()
		self.making = nil
		if not made then
			self.said = "randomizer_failed"
			describe(self)
			return
		end
		if made.layout.heads and #made.layout.heads > 0 then
			for _, fact in Doors.EyesBeaten do
				self:record_fact(fact)
			end
		end
		for _, fact in BeginsWith do
			self:record_fact(fact)
		end
		self:begin_game(GunshipRoom, GunshipEntry, made.layout)
		return
	end
	-- Left and right step a row's choices back and on.
	local by = if self:pressed("menu_right") then 1 elseif self:pressed("menu_left") then -1 else 0
	if by ~= 0 and isChoice(self, self.row) then
		self:play_sound(SelectSound)
		stepChoice(self, by)
	end
end

return Page
