--!strict
-- The light about Samus's beam shots and the flare of her charge, as benwolfram's pull request #5267 lays it (its WeaponPixels). The
-- game's own 3D shot and flare are not made (load_shot_in_depth, load_flare_in_depth), so that their own pictures show; each shot
-- handed is kept, and each frame its glow is drawn from the picture it shows, until the shot is gone; and the flare's ring is drawn
-- while her charge shows. The burst her grapple beam leaves from is asked for by the flare's name too, and stays the game's.
local numbers = require("looks/blasts/numbers.luau")

local Weapons = {}

-- How many updates the flare's light holds each of its two sizes, how far across the smaller and the larger are from its middle, how
-- far out its glints circle, and how far about its middle all of it is drawn.
local PULSE, SMALL, LARGE, GLINTS, REACH = 4, 11, 13, 15, 17

-- The look's own state: her shots, in the order they were fired; whether her charge's flare is this look's; and the colour of each
-- picture of a shot or of the flare, its most vivid.
local function begin(look)
	if look.shots == nil then
		look.shots = {}
		look.has_flare = false
		look.colours = {}
	end
end

local function colour_of(look, picture)
	local path = picture:picture()
	local colour = look.colours[path]
	if colour == nil then
		colour = numbers.most_coloured(picture:pixels())
		look.colours[path] = colour
	end
	return colour
end

-- A shot's glow, from the picture it shows now: none while it shows none.
local function draw_shot(look, shot)
	local picture = shot:picture_seen()
	if picture == nil then
		return
	end
	local colour = colour_of(look, picture)
	local pen = look:pen("shots")
	pen:tint(colour.red, colour.green, colour.blue)
	pen:picture_seen(picture)
end

-- The light about her flare, whose picture is the one in front of those it shows, about the whole pixel at its middle: the pen's
-- shader draws the disc and its ring, and each glint is a pixel of its own over them, white and the flare's colour by turns.
local function draw_flare(look, picture)
	local colour = colour_of(look, picture)
	local x, y = math.floor(picture:x() + picture:width() / 2), math.floor(picture:y() + picture:height() / 2)
	local update = look:updates()
	local steady = look:shows("soft_flashes")
	local pulse = update // PULSE
	local pen = look:pen("flare")
	pen:set("middle", x, y)
	pen:set("radius", if steady or pulse % 2 == 0 then SMALL else LARGE)
	pen:set("odd", if steady or pulse % 2 == 0 then 1 else 0)
	pen:rect(x - REACH, y - REACH, REACH * 2 + 1, REACH * 2 + 1, colour.red, colour.green, colour.blue, 0)
	local shine = if steady or update // 2 % 2 == 1 then { red = 1, green = 1, blue = 1 } else colour
	for glint = 0, 1 do
		local angle = update // 3 * math.pi / 4 + glint * math.pi
		pen:rect(math.floor(x + math.cos(angle) * GLINTS), math.floor(y + math.sin(angle) * GLINTS * 0.8), 1, 1, shine.red, shine.green, shine.blue)
	end
end

-- A beam shot of hers as it comes into the room: kept, and its glow drawn from now.
function Weapons.load_shot_in_depth(self, shot)
	begin(self)
	table.insert(self.shots, shot)
	draw_shot(self, shot)
end

-- The flare at her cannon as her charge first shows, drawn from now; or the burst her grapple beam leaves from, which is the game's.
function Weapons.load_flare_in_depth(self, samus)
	begin(self)
	local picture = samus:charge_shown()
	if picture == nil then
		self:draw_base()
		return
	end
	self.has_flare = true
	draw_flare(self, picture)
end

-- A frame: the glow of each shot still flying, one gone let go of, and the light about her flare until her charge shows no more.
function Weapons.draw(self)
	begin(self)
	local steady = self:shows("soft_flashes")
	local swapped = not steady and self:updates() % 2 == 1
	local pen = self:pen("shots")
	pen:set("strong_odd", if swapped then 0 else 1)
	pen:set("faint_odd", if steady or swapped then 1 else 0)
	local flying = {}
	for _, shot in self.shots do
		if not shot:gone() then
			draw_shot(self, shot)
			table.insert(flying, shot)
		end
	end
	self.shots = flying
	if self.has_flare then
		local picture = self:room():player():charge_shown()
		if picture ~= nil then
			draw_flare(self, picture)
		else
			self.has_flare = false
		end
	end
end

return Weapons
