--!strict
-- The water rushing into Maridia's burst glass tube, a thing in its room that shows nothing: told that the tube has burst, it
-- moves Samus, whom the tube goes on holding, as a body of some weight in that water, until the tube lets her go. She drops as
-- the floor gives way, and before she has gone far the water rushing in picks her up: she is rolled along and up over in its swirl, and
-- sinks from there until she is let go.
local water = require("options/tube_inrush/code/tube_water.luau")

local TubeInrush = {}

-- For how many updates she is moved: from the burst until the tube's water is in and it lets her go.
local UPDATES = 96
-- Within how many updates of being let go her own fall has begun.
local FALL_BEGINS = 4
-- How much of her speed across she keeps on each update after she is let go.
local DRIFTS_ON = 0.9
-- The speed across under which she drifts no more.
local AT_REST = 0.02
-- How far up and down from her middle her body reaches in the forms in which it is not 21 pixels.
local REACH = { crawling = 7, crouching = 16, spinning = 12, aiming_down = 10, jumping = 19, falling = 19, swinging = 17 }
-- How far across and down she is while she is in the tube.
local LEFT, RIGHT, TOP, BOTTOM = 60, 192, 345, 416
-- Where the water that is known lies, its cells' size, how many there are across and down, and how many updates apart it is known.
local WATER_X, WATER_Y, CELL, ACROSS, DOWN, EVERY = 52, 293, 10, 15, 14, 4
-- The water is known down to the tube's floor, and no farther. The floor has gone, so what falls to it pours on through: under it the water goes
-- down as it does so many cells over it, for so many pixels, less the farther.
local OVER_FLOOR, BENEATH = 3, 80
-- What she falls by in air and in water, in pixels an update more each update; and how the water bears her up at first.
local AIR_FALL, WATER_FALL, BORNE_UP = 0.109375, 0.03125, -0.05
-- How hard water takes her along: by the square of how much faster than her it goes.
local DRAG = 0.02
-- The swirl that picks her up: the updates it begins to take her on, has her whole on, begins to leave her on and has left her by;
-- how far from its middle she goes round, how fast, and how fast it moves along the tube, in pixels and pixels an update; and how
-- much of the way to its speed it takes her on an update.
local SWIRL = { begins = 12, whole = 18, leaves = 41, gone = 49, reach = 8, round = 1.4, along = 0.45, grip = 0.25 }

-- One of a cell's three numbers on one of the updates the water is known on.
local function known(line: number, cell: number, which: number): number
	local at = (cell * 3 + which) * 2 + 1
	return tonumber(string.sub(water[line], at, at + 1), 16) :: number
end

-- How much of the room at x, y is air on an update, 0 to 1, and how its water flows across and down, in pixels an update.
function TubeInrush.water_at(x: number, y: number, update: number): (number, number, number)
	local column, row = math.floor((x - WATER_X) / CELL), math.floor((y - WATER_Y) / CELL)
	if column < 0 or column >= ACROSS or row < 0 then
		return 0, 0, 0
	end
	local share, beneath = 1, row >= DOWN
	if beneath then
		share = math.max(0, 1 - (y - WATER_Y - DOWN * CELL) / BENEATH)
		row = DOWN - 1
	end
	local cell = row * ACROSS + column
	local falls = math.min(row, DOWN - 1 - OVER_FLOOR) * ACROSS + column
	local line = math.min(update // EVERY, UPDATES // EVERY - 1) + 1
	local on = update / EVERY - (line - 1)
	local function of(at: number, which: number): number
		local from = known(line, at, which)
		return from + (known(line + 1, at, which) - from) * on
	end
	local down = (of(cell, 2) - 128) / 12
	if row > DOWN - 1 - OVER_FLOOR then
		down = math.max(down, (of(falls, 2) - 128) / 12)
	end
	return if beneath then 0 else of(cell, 0) / 255, share * (of(cell, 1) - 128) / 12, share * down
end

-- How much faster someone at x, y gets on an update, across and down, reaching so far up and down and going so fast already.
function TubeInrush.push(x: number, y: number, half: number, across: number, down: number, update: number): (number, number)
	-- The water comes to rest by the end, and bears her up no more.
	local rushing = math.clamp((52 - update) / 36, 0, 1)
	local sinking = BORNE_UP + (WATER_FALL - BORNE_UP) * math.clamp((update - 36) / 16, 0, 1)
	local more_across, more_down, places = 0, 0, 0
	-- From the top of her to her feet, no more than 7 pixels apart.
	local steps = math.max(1, math.ceil(half * 2 / 7))
	for step = 0, steps do
		local off = half * (2 * step / steps - 1)
		for side = -4, 4, 8 do
			local air, flow_x, flow_y = TubeInrush.water_at(x + side, y + off, update)
			local by_x, by_y = flow_x * rushing - across, flow_y * rushing - down
			local pull = (1 - air) * DRAG * math.sqrt(by_x * by_x + by_y * by_y)
			more_across += pull * by_x
			more_down += pull * by_y + air * AIR_FALL + (1 - air) * sinking
			places += 1
		end
	end
	return more_across / places, more_down / places
end

-- How much of her the swirl has on an update, 0 to 1.
function TubeInrush.held_by_swirl(update: number): number
	return math.clamp((update - SWIRL.begins) / (SWIRL.whole - SWIRL.begins), 0, 1)
		* math.clamp((SWIRL.gone - update) / (SWIRL.gone - SWIRL.leaves), 0, 1)
end

-- The swirl as it takes her at x, y: its middle straight over her, and the way it goes, toward the tube's farther end.
function TubeInrush.swirl_at(x: number, y: number): { x: number, y: number, way: number }
	return { x = x, y = y - SWIRL.reach, way = if x >= (LEFT + RIGHT) / 2 then -1 else 1 }
end

-- How much faster the swirl gets her on an update, across and down, where she is at x, y and goes so fast already: along under
-- its middle first, then up its far side and back over it.
function TubeInrush.swirled(swirl, x: number, y: number, across: number, down: number): (number, number)
	local off_x, off_y = x - swirl.x, y - swirl.y
	local far = math.max(1, math.sqrt(off_x * off_x + off_y * off_y))
	local to_across = swirl.way * (SWIRL.round * off_y / far + SWIRL.along)
	local to_down = -swirl.way * SWIRL.round * off_x / far
	return (to_across - across) * SWIRL.grip, (to_down - down) * SWIRL.grip
end

-- Whether someone at x, y is in the tube, where its water rushes in.
function TubeInrush.is_in_tube(x: number, y: number): boolean
	return x >= LEFT and x <= RIGHT and y >= TOP and y <= BOTTOM
end

-- Told on every update she is in the tube once its floor has gone, first on the update after it burst: that one is the second of
-- the water's.
function TubeInrush.on_told(self, _what)
	if self.told then
		return
	end
	self.told = true
	if TubeInrush.is_in_tube(self:room():player():position()) then
		self.update, self.across, self.down, self.swirl = 1, 0, 0, nil
	end
end

-- The tube lets her go into a fall from rest. The water takes her on down as fast as she sank, less by half of what her own
-- fall gains, so that she never slows, and across less and less. It is done with her once she lands, rises or is held up.
function TubeInrush.let_go(self, player)
	local _, falling = player:speed()
	if self.update == UPDATES + 2 then
		-- One whom the tube took hold of falling falls on from here as fast as she did then.
		self.down -= math.max(0, falling)
	end
	local held_up = falling < 0 or (falling == 0 and self.update > UPDATES + FALL_BEGINS)
	self.down = math.max(0, self.down - WATER_FALL / 2)
	self.across *= DRIFTS_ON
	if held_up or player:is_on_ground() or (self.down == 0 and math.abs(self.across) < AT_REST) then
		self.update = nil
		return
	end
	TubeInrush.carry(self, player)
end

-- Moves her as fast as the water has her going. It takes her no farther than the tube's ends, so that it never has her out by a
-- way out of the room, and leaves her be where she has gone past one herself. Whole 256ths of a pixel are the same on every machine.
function TubeInrush.carry(self, player)
	local x = player:position()
	local to = math.clamp(x + math.round(self.across * 256) / 256, math.min(x, LEFT), math.max(x, RIGHT))
	if player:move_across(to - x) then
		self.across = 0
	end
	if player:move_down(math.round(self.down * 256) / 256) then
		self.down = 0
	end
end

function TubeInrush.behave(self)
	local player = self:room():player()
	-- A crystal flash, begun before the tube burst or since, is no longer the tube's to hold nor the water's to carry; nor is one dying,
	-- nor one whom a hit's throw, stopped by the hold, throws for its last update as the tube lets her go.
	if not self.update or not player:is_in_control() then
		self.update = nil
		return
	end
	self.update += 1
	if self.update > UPDATES then
		TubeInrush.let_go(self, player)
		return
	end
	local x, y = player:position()
	local half = REACH[player:form()] or 21
	local more_across, more_down = TubeInrush.push(x, y, half, self.across, self.down, self.update)
	local held = TubeInrush.held_by_swirl(self.update)
	if held > 0 then
		self.swirl = self.swirl or TubeInrush.swirl_at(x, y)
		self.swirl.x += self.swirl.way * SWIRL.along
		local swirl_across, swirl_down = TubeInrush.swirled(self.swirl, x, y, self.across, self.down)
		more_across += (swirl_across - more_across) * held
		more_down += (swirl_down - more_down) * held
	end
	self.across += more_across
	self.down += more_down
	TubeInrush.carry(self, player)
end

return TubeInrush
