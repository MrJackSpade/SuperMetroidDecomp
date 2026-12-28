--!strict
-- The HUD on Samus's visor. Each part powers on in turn, shifting with her as she moves, each by its depth; the glass's corners darken under it, red in
-- an escape, and its edges warn of low energy, a hit and heat that burns her, which fogs the glass; rain gathers and runs on it; her energy, drawn as it rolls to a new value, beats red while low and flashes red as she is hit, a hit tears the HUD a moment and, at low energy, the map drops out
-- and the alarm holds, and the map dims now and then; the item selected is marked; and a station's work is shown
-- as a bar at the top, a map station's with the area's map coming in under it, where an area's name, a station's and a boss's show as she comes to them. As a pause comes on the room goes out of focus, and at her death her suit powers down, and the HUD with it. With REDUCED MOTION on nothing of it moves, powers on or beats.
-- How the HUD moves, what her energy shows, how bright the countdown is and the name that is due are the game's to say (self:hud()), and drawn here.
local Bar = require("looks/visor/bar.luau")
local Cues = require("looks/visor/cues.luau")
local Death = require("looks/visor/death.luau")
local Download = require("looks/visor/download.luau")
local Drops = require("looks/visor/drops.luau")
local Energy = require("looks/visor/energy.luau")
local Names = require("looks/visor/names.luau")
local Optics = require("looks/visor/optics.luau")

local Visor = {}

-- How far apart the parts begin to power on, in seconds; how long one that is simply there has been on; how far past each part its
-- light shows, in pixels; and how much nearer the middle the glass shows what lies at its middle, the furthest it moves anything.
local APART, LONG_ON, MARGIN, NEAREST = 0.14, 10, 6, 1 - 0.5 * 0.12

-- From how many hundredths of a second left the countdown is red.
local RED_FROM = 1000

-- How far down a station's bar lies in the display's middle: at the top, or under the icons of what is carried where they have the
-- middle; and how far under it a map station's map lies.
local BAR_TOP, BAR_UNDER_ITEMS, MAP_GAP = 16, 2, 6

-- The colour of the mark about the item selected, and the rows it lies between.
local MARK = { 140 / 255, 239 / 255, 16 / 255 }
local MARK_TOP, MARK_BOTTOM, MARK_COUNTED_BOTTOM = 6, 25, 33

-- How many updates the glass's heat takes to come on in full, and to go.
local HEAT_ON, HEAT_OFF = 20, 30

-- How many updates low energy's alarm beats over: a strong beat, then a weaker one.
local BEAT = 72

type Lit = { x: number, y: number, width: number, height: number, glows: boolean, on: number, off: number, red: number, bright: number?, moved: { x: number, y: number }? }

local function bump(at: number): number
	return math.exp(-at * at / 0.003)
end

local function beat(updates: number): number
	local phase = updates % BEAT / BEAT
	return math.max(bump(phase), bump(phase - 1), 0.6 * bump(phase - 0.2))
end

local function begin(self)
	self.updates_on, self.hurt, self.hurt_at = 0, 0, nil
	self.mark, self.bar, self.download, self.names = nil, nil, nil, Names.new()
	self.burns, self.heat = false, 0
	self.torn_for, self.tear, self.tear_seed, self.dropped_for, self.held_for = nil, 0, 0, nil, nil
	self.lit, self.dying = nil, false
	self.drops, self.drops_grounded, self.drops_across, self.flash = Drops.new(), true, nil, 0
end

-- Follows the stations of the room for an update: one at work that the bar has words for has a bar, a new one in place of another's
-- that is done; and the bar goes once it has powered off, or at once where it is ending as a pause takes over play.
local function follow_work(self, hud, moves: boolean)
	local working = nil
	for _, work in hud.works do
		if working == nil and Bar.knows(work.message) then
			working = work
		end
	end
	if working and working.done < 1 and self.bar and Bar.ending(self.bar) then
		self.bar = nil
	end
	if self.bar == nil then
		if working == nil then
			return
		end
		self.bar = Bar.new(self, working.message, working.tells)
		self.download = if working.message == "map_data_access_completed" then Download.new(hud) else nil
	end
	Bar.step(self.bar, if working then working.done else nil, moves)
	if Bar.gone(self.bar) or (Bar.ending(self.bar) and hud.pausing) then
		self.bar, self.download = nil, nil
	end
end

-- Rain on the glass for an update: it falls on it while it falls on the room; going under washes it off, and she comes out with it clear.
-- What she does moves it: the air, as fast as she goes, whatever carries her (a dash and a shinespark give her no speed of her own), a landing or a hit, a spin and a speed boost. With REDUCED MOTION the glass stays clear.
local function step_water(self, hud, player, hit: boolean, moves: boolean)
	if not moves then
		self.drops, self.drops_across = Drops.new(), nil
		return
	end
	local room = self:room()
	local surface = room:liquid_surface()
	local grounded, x = player:on_ground(), player:position()
	local across = math.floor(x)
	local moved = across - (self.drops_across or across)
	self.drops_across = across
	-- Moved far in one update, as through a door, she makes no wind.
	if math.abs(moved) > 48 then
		moved = 0
	end
	-- A display with no height, as a window put away has, leaves the glass as wide as it was.
	if hud.view.height > 0 then
		self.drops.width = 720 * hud.view.width / hud.view.height
	end
	Drops.step(self.drops, hud.raining, surface ~= nil and player:body().y >= surface, {
		air = -moved * 0.6, jolted = (grounded and not self.drops_grounded) or hit, spinning = player:does("spin_jumping"),
		blowing = player:does("boosting") or player:does("shinesparking"),
	}, function()
		return self:random()
	end)
	self.drops_grounded = grounded
	-- Every bead catches a lightning's flash.
	local bright = math.max(room:colour_effect_brightness("crateria_lightning") or 0, room:colour_effect_brightness("crateria_escape_yellow_lightning") or 0)
	self.flash = Optics.smooth((bright - 0.35) / 0.6)
end

-- The room's heat burned her in the update, a liquid's burning aside: told before the look steps for it.
function Visor.on_player_burned(self, _x, _y, burn)
	self.burns = burn.source == "heat"
end

function Visor.step(self)
	if self.drops == nil then
		begin(self)
	end
	local hud, moves = self:hud(), not self:shows("reduced_motion")
	-- While she dies her suit's power-down alone drives it; a death cut short, as play goes on after all, powers it back up.
	if hud.death then
		return
	elseif self.dying then
		self.dying, self.updates_on = false, 0
	end
	self.updates_on += 1
	-- A hit tears and flashes it, once; energy lost any other way does not.
	local hit = hud.hurt_at ~= self.hurt_at and hud.update - hud.hurt_at <= 1
	self.hurt_at = hud.hurt_at
	local player = self:room():player()
	step_water(self, hud, player, hit, moves)
	self.hurt = if hit then 1 else math.max(0, self.hurt - 1 / 14)
	-- A hit tears the HUD for a moment, harder at low energy, where the map drops out too and the alarm holds.
	self.torn_for = self.torn_for and self.torn_for + 1
	self.dropped_for = self.dropped_for and self.dropped_for + 1
	self.held_for = self.held_for and self.held_for + 1
	if hit then
		self.torn_for, self.tear, self.tear_seed = 0, if hud.low_energy then 1.4 else 0.6, hud.update % 89
		if hud.low_energy then
			self.dropped_for, self.held_for = 0, 0
		end
	end
	self.heat = math.clamp(self.heat + (if self.burns then 1 / HEAT_ON else -1 / HEAT_OFF), 0, 1)
	self.burns = false
	if self.mark then
		self.mark.updates += 1
	end
	follow_work(self, hud, moves)
	-- A station's bar has a name's place.
	Names.step(self.names, self, if self.bar == nil then hud.name else nil)
end

-- Marks the item selected by four corners about it, gliding there from the last in whole pixels.
local function draw_mark(self, item, moves: boolean)
	if item == nil then
		self.mark = nil
		return
	end
	local left, right = item.x - 2, item.x + item.width + 1
	local mark = self.mark
	if mark == nil then
		mark = { from_left = left, from_right = right, to_left = left, to_right = right, at_left = left, at_right = right, updates = 1 }
		self.mark = mark
	elseif mark.to_left ~= left or mark.to_right ~= right then
		mark.from_left, mark.from_right, mark.to_left, mark.to_right, mark.updates = mark.at_left, mark.at_right, left, right, 1
	end
	local come = if moves then Optics.ease_out(mark.updates / 10) else 1
	mark.at_left = mark.from_left + (left - mark.from_left) * come
	mark.at_right = mark.from_right + (right - mark.from_right) * come
	local x0, x1, y0, y1 = math.round(mark.at_left), math.round(mark.at_right), MARK_TOP, if item.counted then MARK_COUNTED_BOTTOM else MARK_BOTTOM
	local marks, glow = self:pen("marks"), self:pen("glow")
	for _, side in {
		{ x0, y0, 4, 1 }, { x0, y0, 1, 4 }, { x1 - 3, y0, 4, 1 }, { x1, y0, 1, 4 },
		{ x0, y1, 4, 1 }, { x0, y1 - 3, 1, 4 }, { x1 - 3, y1, 4, 1 }, { x1, y1 - 3, 1, 4 },
	} do
		marks:rect(side[1], side[2], side[3], side[4], MARK[1], MARK[2], MARK[3])
		-- Its light: four fainter copies of it lying aslant, two pixels off.
		for across = -2, 2, 4 do
			for down = -2, 2, 4 do
				glow:rect(side[1] + across, side[2] + down, side[3], side[4], MARK[1] / 4, MARK[2] / 4, MARK[3] / 4)
			end
		end
	end
end

-- Lights each part where the glass shows it: curved nearer the middle, or not at all in a corner, and shifted as far as it has moved.
local function light(self, parts: { Lit }, view)
	local glass = self:pen("glass")
	local own, moved = { 0, 0, 0, 0 }, { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }
	for index, part in parts do
		local across, down, gain
		if part.off >= 0 then
			across, down, gain = Optics.closing(part.off)
		else
			across, down, gain = Optics.opening(part.on)
		end
		local left, top = (part.x - MARGIN - view.x) / view.width, (part.y - MARGIN - view.y) / view.height
		local right, bottom = (part.x + part.width + MARGIN - view.x) / view.width, (part.y + part.height + MARGIN - view.y) / view.height
		glass:set("part_" .. (index - 1), left, top, right, bottom)
		glass:set("shown_" .. (index - 1), across, down, gain * (part.bright or 1), part.red)
		local part_x, part_y = if part.moved then part.moved.x else 0, if part.moved then part.moved.y else 0
		if index <= 5 then
			moved[2 * index - 1], moved[2 * index] = part_x, part_y
		end
		if part.glows then
			own[index] = 1
		end
		if across > 0 then
			local shift_x, shift_y = 0.5 + part_x / view.width, 0.5 + part_y / view.height
			local x0 = (math.min(left - 0.5, (left - 0.5) * NEAREST) + shift_x) * view.width + view.x
			local y0 = (math.min(top - 0.5, (top - 0.5) * NEAREST) + shift_y) * view.height + view.y
			local x1 = (math.max(right - 0.5, (right - 0.5) * NEAREST) + shift_x) * view.width + view.x
			local y1 = (math.max(bottom - 0.5, (bottom - 0.5) * NEAREST) + shift_y) * view.height + view.y
			glass:rect(x0 - 1, y0 - 1, x1 - x0 + 2, y1 - y0 + 2, (index - 1) / 255, 0, 0)
		end
	end
	glass:set("part_count", #parts)
	glass:set("own_glow", own[1], own[2], own[3], own[4])
	glass:set("moved_0", moved[1], moved[2], moved[3], moved[4])
	glass:set("moved_2", moved[5], moved[6], moved[7], moved[8])
	glass:set("moved_4", moved[9], moved[10])
end

-- A page of words lit on the glass a line at a time: the game over page, the warning at Ceres, and the map of a saved game, whose first
-- line is the whole display with the others over it. A line comes on as it begins to be
-- written, or, where the page is to be wholly shown within so many updates, each so long after the last that the last is open by
-- then; and they power off in turn an update apart, the last first. The corners are the HUD's alone.
function Visor.draw_page(self, page)
	self:pen("corners"):set_shown(false)
	self:pen("seen"):set_shown(false)
	local moves = not self:shows("reduced_motion")
	local apart = if page.within and #page.lines > 1 then math.max(0, (page.within - 12) / (#page.lines - 1)) else 0
	local parts: { Lit } = {}
	for index, line in page.lines do
		table.insert(parts, {
			x = line.x, y = line.y, width = line.width, height = line.height, glows = false,
			on = if moves then (page.shown_for - line.from - (index - 1) * apart) / 60 else LONG_ON,
			off = if moves and page.ending_for then math.max(0, page.ending_for - (#page.lines - index)) / 60 else -1, red = 0,
		})
	end
	light(self, parts, page.view)
	self:pen("glass"):set("breath", 1)
end

-- A pause, as pull request #5094 has it: Samus's eye goes from the room far off to the glass near, the room behind going out of focus as it
-- dims, and a line sweeps down the glass as the pause's screen comes on. With REDUCED MOTION there is no line. The glass fogs so far too,
-- as pull request #5095 has it, and the rain on it is drawn. The room is read only while something is drawn of it.
local function draw_seen(self, pause, fog: number, view, moves: boolean)
	local seen, sweep = self:pen("seen"), self:pen("sweep")
	local blur = if pause then Optics.smooth(pause.dimmed) else 0
	local hazed, wet = blur > 0 or fog > 0.001, Drops.any(self.drops)
	seen:set_shown(hazed or wet)
	if hazed then
		seen:set("blur", blur)
		seen:set("fog", fog)
		seen:rect(view.x, view.y, view.width, view.height, 0)
	end
	if wet then
		seen:set("flash", self.flash)
		Drops.draw(self.drops, seen, view)
	end
	if pause and moves and not pause.going and pause.shown > 0 and pause.shown < 1 then
		sweep:set("sweep", Optics.smooth(pause.shown) * 1.02)
		sweep:rect(view.x, view.y, view.width, view.height)
	end
end

-- The escape's countdown rests while a station's bar has its place.
function Visor.draw_countdown(self, _countdown)
	if self.bar == nil then
		self:draw_base()
	end
end

function Visor.draw(self)
	if self.drops == nil then
		begin(self)
	end
	local hud, moves = self:hud(), not self:shows("reduced_motion")
	local on = if moves then self.updates_on / 60 else LONG_ON
	local parts: { Lit } = {}
	for index, part in hud.parts do
		table.insert(parts, {
			x = part.x, y = part.y, width = part.width, height = part.height, glows = part.glows, moved = hud.moved.middle,
			on = on - (if moves then (index - 1) * APART else 0), off = -1, red = 0,
		})
	end

	-- The light of her energy, the first part, ends where the energy does.
	parts[1].width = math.clamp(Energy.reach(hud) - parts[1].x, 0, parts[1].width)

	-- Her energy beats red while it is low, and a hit flashes it. With the visor still, the beat is held steady, and
	-- the flash is held at full until it would have faded.
	local pulse = if hud.low_energy then 0.5 + 0.5 * (if moves then Cues.held(self.held_for, beat(hud.update)) else 1) else 0
	local hurt = if moves then self.hurt else math.ceil(self.hurt)
	parts[1].red = math.max(pulse * 0.55, hurt * (if hud.low_energy then 1 else 0.5))

	-- The parts lie at depths of their own.
	parts[1].moved, parts[3].moved = hud.moved.energy, hud.moved.map

	-- The map drops out after a hit at low energy and powers on again, and at low energy dims now and then to save power; neither while
	-- the visor holds still.
	if moves then
		parts[3].on = Cues.dropout(self.dropped_for) or parts[3].on
		parts[3].bright = if hud.low_energy then Cues.ration(hud.update) else nil
	end

	-- The weapon readout, which would lie over the buttons of a pause's screen, powers off as the room darkens for one and on again as it
	-- brightens; the icons of what is carried, at the top, stay.
	if hud.pause and hud.pause.dimmed > 0 and not hud.top.under_map then
		parts[2].off = Optics.CLOSE * (if moves then hud.pause.dimmed else 1)
	end

	-- What it shows at the top now and then: a station's work, or an escape's countdown.
	local countdown = if self.bar then nil else hud.countdown
	local seconds, last, under = 0, false, -1
	if self.bar then
		local items = hud.parts[2]
		local x = hud.view.x + hud.view.width // 2
		local y = if hud.top.under_map then items.y + items.height + BAR_UNDER_ITEMS else hud.top.y + BAR_TOP
		Bar.draw(self.bar, self, x, y)
		local left, top, width, height = Bar.covers(x, y)
		table.insert(parts, {
			x = left, y = top, width = width, height = height, glows = false,
			on = if moves then self.bar.updates / 60 else LONG_ON, off = self.bar.off_since / 60, red = 0, moved = hud.moved.middle,
		})
		-- A map station's map powers on and off with the bar, and is lit apart from it, under what the HUD always shows where they meet.
		if self.download then
			local down = top + height + MAP_GAP
			Download.draw(self.download, self, self.bar, x, down)
			local map_left, map_width, map_height = Download.covers(self.download, x)
			under = #parts
			table.insert(parts, {
				x = map_left, y = down, width = map_width, height = map_height, glows = false, on = parts[#parts].on, off = parts[#parts].off, red = 0,
				moved = hud.moved.middle,
			})
		end
	elseif countdown then
		seconds, last = countdown.shown_for / 60, countdown.left <= RED_FROM
		table.insert(parts, {
			x = countdown.x, y = countdown.y, width = countdown.width, height = countdown.height, glows = false,
			on = if moves then seconds else LONG_ON, off = -1, red = if last then 1 else 0,
			bright = countdown.bright, moved = hud.moved.middle,
		})
	end

	local name = if self.bar == nil and hud.name then Names.draw(self, hud.name) else nil
	if name then
		table.insert(parts, {
			x = name.x, y = name.y, width = name.width, height = name.height, glows = false, on = if moves then name.on else LONG_ON, off = name.off, red = 0,
			moved = hud.moved.middle,
		})
	end
	self:pen("glass"):set("names_part", if name then #parts - 1 else -1)
	self:pen("glass"):set("under_part", under)

	draw_mark(self, hud.selected, moves)

	-- Heat's amber and its fog pulse slowly, and are steady with REDUCED MOTION.
	local function pulse_over(period: number): number
		return if moves then 0.5 - 0.5 * math.cos(2 * math.pi * (hud.update % period) / period) else 0.5
	end
	local fog = if hud.death then 0 else self.heat * (0.35 + 0.35 * pulse_over(96))
	draw_seen(self, hud.pause, fog, hud.view, moves)

	-- Her death powers the parts down as they were last lit, and leaves the glass a dark lens in place of the corners.
	self:pen("corners"):set_shown(hud.death == nil)
	if hud.death then
		self.dying = true
		light(self, Death.parts(self.lit or parts, hud.death.played_for, moves), hud.view)
		self:pen("glass"):set("tear", 0)
		self:pen("glass"):set("breath", 1)
		Death.draw_lens(self:pen("lens"), hud.view, hud.death.played_for, hud.death.ending_for, moves)
		return
	end
	self.lit = parts
	light(self, parts, hud.view)
	local glass = self:pen("glass")
	glass:set("tear", if moves then Cues.tear(self.torn_for, self.tear) else 0)
	glass:set("tear_seed", self.tear_seed + (self.torn_for or 0))
	glass:set("breath", if moves then 1 + 0.45 * math.cos(seconds * 4 * math.pi) else 1)

	-- The glass's edges glow red through an escape, breathing slowly, and twice a second as the time runs out.
	local breath = if moves then 0.5 + 0.5 * math.cos(seconds * 2 * math.pi * (if last then 2 else 0.7)) else 0.5
	local corners = self:pen("corners")
	corners:set("alarm", if countdown then math.min(1, seconds / 0.5) * (0.2 + 0.22 * breath) else 0)

	-- The glass's warnings, as pull request #5095 has them.
	corners:set("low", pulse)
	corners:set("hurt", hurt)
	corners:set("heat", self.heat * (0.75 + 0.25 * pulse_over(48)))
end

return Visor
