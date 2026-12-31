--!strict
-- Drops: what an enemy leaves to be taken drawn going, as benwolfram's pull request #5267 draws it with EXPLOSIONS set to
-- ENHANCED (its PickupLeaving, and the blinking it gives a drop before it runs out). Taken, a drop's pixels are drawn into
-- Samus, speeding up and brightening as they go; run out, they lift away, swaying, darkening and fading. Over its last 90
-- updates a drop blinks, faster over its last 30, slower with SOFT FLASHES on. Lying, it does not flash: its picture shows on, a
-- faint glow over it all the time, a pale outline in its own colour breathing about it (lying.gdshader), and a light touch toward
-- white five times less often than it flashed; one of energy is drawn as a ball of plasma (orb.luau) in place of all that,
-- or, with that option off, as the game draws it with the 3D effects on, and as any other drop with them off. The drop itself lies, is taken and goes where
-- and when the game has it. Each pixel's way is drawn directly as a 1x1 pixel rectangle on the unshaded leaving pen from the
-- drop's picture as it last showed, not flashing, which the code keeps as the drop lies. A drop a death drawn anew left forms
-- of what was left of the death (forming.luau), shown faintly beneath until it is formed. A part of the look of the blasts
-- (blasts.luau), which hands it the functions below.
local forming = require("looks/blasts/forming.luau")
local numbers = require("looks/blasts/numbers.luau")
local orb = require("looks/blasts/orb.luau")

local Drops = {}

-- How many updates a drop's pixels are drawn going for: drawn in, and lifting away, as the pull request has them.
local DRAWN_IN, LIFTED = 7, 22
local PULL, LONGEST_WAIT = 5, 2

-- How often a drop's outline breathes and its light touch comes, how long the touch lasts, in updates, how strong the outline is at
-- least and at most, how far toward white the touch goes at most, and the white both turn toward.
local TOUCH_EVERY, TOUCH_FOR, OUTLINE_LEAST, OUTLINE_MOST, TOUCH_WHITE = 50, 10, 0.08, 0.4, 0.35
local WHITE = { red = 248 / 255, green = 248 / 255, blue = 240 / 255 }

type Colour = { red: number, green: number, blue: number }

-- One visible pixel of a drop's picture or ball, in local coordinates from its top-left corner.
type LocalPixel = { x: number, y: number, colour: Colour }

-- Cached pixel list and size of a drop picture.
type PicturePixels = { width: number, height: number, pixels: { LocalPixel } }

-- A drop lying, as it last showed not flashing: its picture and where its top left corner lies, now and from the corner of what
-- of the room the drop takes up, its cached pixels, and the ball it is drawn as in place of its picture where it is of energy.
type Lying = {
	picture: string,
	x: number,
	y: number,
	across: number,
	down: number,
	pale: Colour?,
	ball: orb.Ball?,
	pixels: PicturePixels?,
}

-- What of the room a drop takes up.
type Body = { x: number, y: number }

-- One precomputed pixel of a drop going.
type GoingPixel = {
	from_x: number,
	from_y: number,
	r: number,
	g: number,
	b: number,
	r5: number,
	g5: number,
	b5: number,
	r5_dark: number,
	g5_dark: number,
	b5_dark: number,
	own: number,
	other: number,
	index: number,
	lasts: number,
}

-- A drop going: its middle where it lay, its precomputed pixels, the update of the look clock it went on, and whether it was taken.
type Going = { middle_x: number, middle_y: number, pixels: { GoingPixel }, began: number, taken: boolean }

-- The look's own state: each drop lying, by the handle the look sees it by, and the drops going, in the order they went; and
-- each drop forming, by the same, until it has settled, and the formings drawn, in the order they began; and the colour
-- of the outline and cached pixels of each picture of a drop.
local function begin(look)
	if look.lying == nil then
		look.lying = {}
		look.going = {}
		look.forming = {}
		look.formings = {}
		look.pale = {}
		look.drop_pixels = {}
	end
end

-- A channel in the console's 5-bit colour, as a byte.
local function five(channel: number): number
	return math.round(math.floor(math.clamp(channel, 0, 1) * 31 + 0.5) / 31 * 255) / 255
end

-- A chance from 0 to 1, the same each time for the same pixel, drop and salt.
local function leaving_chance(x: number, y: number, seed: number, salt: number): number
	local h = (numbers.times32(x % 4294967296, 374761393)
		+ numbers.times32(y % 4294967296, 668265263)
		+ numbers.times32(seed % 4294967296, 1442695041)
		+ numbers.times32(salt % 4294967296, 2246822519)) % 4294967296
	h = numbers.times32(bit32.bxor(h, bit32.rshift(h, 13)), 1274126177)
	return bit32.bxor(h, bit32.rshift(h, 16)) / 4294967296
end

-- The drop last drawn nearest to where one just gone lay, of those that are gone: one may be drawn to her, and so be taken
-- elsewhere than it was last drawn.
local function gone_from(look, body: Body)
	local found, nearest = nil, math.huge
	for drop, lying: Lying in look.lying do
		local away = math.abs(lying.x - lying.across - body.x) + math.abs(lying.y - lying.down - body.y)
		if away < nearest and drop:gone() then
			found, nearest = drop, away
		end
	end
	return found
end

-- Puts what is kept of a drop where the drop lies now, for one may be drawn to her as it flashes or is blinked out.
local function follow(lying: Lying, body: Body)
	lying.x, lying.y = body.x + lying.across, body.y + lying.down
end

-- A drop a death drawn anew left begins forming of what was left of the death, pieces where they lie in the room, or of nothing
-- in the death's colours.
function Drops.form(look, drop, pieces, colours)
	begin(look)
	-- One of energy forms into its ball.
	local seen = drop:picture_seen()
	local made = forming.begin(look, drop, pieces, colours, if seen ~= nil then orb.of(look, drop, seen:picture()) else nil)
	if made ~= nil then
		look.forming[drop] = made
		table.insert(look.formings, made)
	end
end

-- Whether a drop with so many updates left shows no picture this update, as the pull request blinks it.
local function blinked_out(look, left: number): boolean
	if left > 90 then
		return false
	end
	if look:shows("soft_flashes") then
		return left % 16 >= 10
	end
	if left < 30 then
		return left % 4 >= 2
	end
	return left % 8 >= 5
end

-- The colour of the outline about a drop's picture, as the drop shows it: its most vivid colour, turned toward white.
local function pale_of(look, seen): Colour
	local picture = seen:picture()
	local pale = look.pale[picture]
	if pale == nil then
		local own = numbers.most_coloured(seen:pixels())
		pale = {
			red = own.red + (WHITE.red - own.red) * 0.6, green = own.green + (WHITE.green - own.green) * 0.6,
			blue = own.blue + (WHITE.blue - own.blue) * 0.6,
		}
		look.pale[picture] = pale
	end
	return pale
end

-- Cached local pixels of a drop's picture, read once per picture name.
local function pixels_of(look, seen): PicturePixels
	local picture = seen:picture()
	local cached = look.drop_pixels[picture]
	if cached == nil then
		local ox, oy = seen:x(), seen:y()
		local list: { LocalPixel } = {}
		for _, pixel in seen:pixels() do
			table.insert(list, { x = pixel.x - ox, y = pixel.y - oy, colour = pixel.colour })
		end
		cached = { width = seen:width(), height = seen:height(), pixels = list }
		look.drop_pixels[picture] = cached
	end
	return cached
end

-- Up and back down over a share from 0 to 1, eased.
local function rise(share: number): number
	local s = if share < 0.5 then share * 2 else 2 - share * 2
	return s * s * (3 - 2 * s)
end

-- A drop lying: drawn as the game draws it, but on the updates it blinks out, and where it flashes as it last showed not flashing;
-- its picture kept while it shows one not flashing; and over it its glow, and once it has formed its outline and its light touch.
function Drops.draw_pickup(self, drop)
	begin(self)
	local body = drop:body()
	local lying: Lying? = self.lying[drop]
	if lying ~= nil then
		follow(lying, body)
	end
	if blinked_out(self, drop:updates_left()) then
		return
	end
	-- Forming, it shows faintly beneath its pieces, and settles to full; formed, it is the game's.
	local formed = self.forming[drop]
	local faint = if formed ~= nil then forming.faint(self, formed) else nil
	local at = drop:picture_rect()
	local flashes = drop:flashes()
	-- The picture as the drop shows it: a missile's is the one fired, turned to point up, and its own path is that of one flying.
	local seen = drop:picture_seen()
	local ball = if at ~= nil and seen ~= nil then orb.of(self, drop, seen:picture()) else nil
	if ball ~= nil and at ~= nil then
		-- Its pictures are of two sizes, about one middle.
		local x, y = at.x + at.width // 2 - ball.size // 2, at.y + at.height // 2 - ball.size // 2
		self.lying[drop] = { picture = "", x = x, y = y, across = x - body.x, down = y - body.y, ball = ball }
		if faint == nil then
			self.forming[drop] = nil
		end
		orb.draw(self, ball, x, y, if faint ~= nil then faint else 1)
		return
	end
	if at ~= nil and seen ~= nil and not flashes then
		lying = {
			picture = seen:picture(), x = at.x, y = at.y, across = at.x - body.x, down = at.y - body.y,
			pale = pale_of(self, seen), pixels = pixels_of(self, seen),
		}
		self.lying[drop] = lying
	end
	-- One that has flashed since it was left is shown so until it stops. One last drawn as a ball has no picture to show.
	if lying ~= nil and lying.ball ~= nil then
		lying = nil
	end
	if faint ~= nil then
		if lying ~= nil then
			local pen = self:pen("drop")
			pen:tint(1, 1, 1, faint)
			pen:picture(lying.picture, lying.x, lying.y)
		end
	else
		self.forming[drop] = nil
		if flashes and lying ~= nil then
			local pen = self:pen("drop")
			pen:tint(1, 1, 1)
			pen:picture(lying.picture, lying.x, lying.y)
		else
			self:draw_base()
		end
	end
	-- Over one the game draws in depth nothing is drawn.
	if lying == nil or (faint == nil and self:shows("effects_3d") and orb.is_energy(lying.picture)) then
		return
	end
	if faint == nil and lying.pale ~= nil then
		local pen = self:pen("lying")
		pen:tint(lying.pale.red, lying.pale.green, lying.pale.blue)
		pen:picture(lying.picture, lying.x, lying.y)
	end
	if self:shows("lighting") then
		local glow = self:pen("glow")
		glow:tint(1, 1, 1, if faint ~= nil then faint else 1)
		glow:picture(lying.picture, lying.x, lying.y)
	end
end

-- A drop is gone, taken or run out: drawn going from its pixels as it last showed, where it showed none it is not.
local function goes(look, drop, taken: boolean)
	begin(look)
	local left = gone_from(look, drop.body)
	if left == nil then
		return
	end
	local lying: Lying = look.lying[left]
	look.lying[left] = nil
	follow(lying, drop.body)
	local width, height, source
	if lying.ball ~= nil then
		width, height, source = lying.ball.size, lying.ball.size, lying.ball.pixels
	elseif lying.pixels ~= nil then
		width, height, source = lying.pixels.width, lying.pixels.height, lying.pixels.pixels
	else
		return
	end
	local half_x, half_y = width // 2, height // 2
	local middle_x, middle_y = math.floor(lying.x + half_x + 0.5), math.floor(lying.y + half_y + 0.5)
	local seed = look:random_below(256)
	local pixels: { GoingPixel } = {}
	for i, p in source do
		local c = p.colour
		local own = leaving_chance(p.x, p.y, seed, 0)
		local other = leaving_chance(p.x, p.y, seed, 1)
		pixels[i] = {
			from_x = p.x - half_x, from_y = p.y - half_y,
			r = c.red, g = c.green, b = c.blue,
			r5 = five(c.red), g5 = five(c.green), b5 = five(c.blue),
			r5_dark = five(c.red * 0.7), g5_dark = five(c.green * 0.7), b5_dark = five(c.blue * 0.7),
			own = own, other = other, index = i, lasts = 10 + own * (LIFTED - 10),
		}
	end
	table.insert(look.going, { middle_x = middle_x, middle_y = middle_y, pixels = pixels, began = look:updates(), taken = taken })
end

function Drops.on_drop_taken(self, x, y, drop)
	goes(self, drop, true)
end

function Drops.on_drop_ran_out(self, x, y, drop)
	goes(self, drop, false)
end

-- A frame begins: each drop going is drawn so many updates after it went as batched 1x1 pixel rectangles on the unshaded
-- leaving pen; one done is let go of. What was taken is drawn into where she stands now. Every drop's outline breathes and its
-- touch comes with the look clock; with SOFT FLASHES the outline holds still at its middle and no touch comes.
function Drops.draw(self)
	begin(self)
	orb.begin(self)
	local lying = self:pen("lying")
	local at = self:updates() % TOUCH_EVERY
	local steady = self:shows("soft_flashes")
	lying:set("outline", if steady then (OUTLINE_LEAST + OUTLINE_MOST) / 2 else OUTLINE_LEAST + (OUTLINE_MOST - OUTLINE_LEAST) * rise(at / TOUCH_EVERY))
	lying:set("touch", if steady or at >= TOUCH_FOR then 0 else rise(at / TOUCH_FOR) * TOUCH_WHITE)
	if #self.going > 0 then
		local pen = self:pen("leaving")
		local taker_x, taker_y = self:room():player():position()
		taker_x, taker_y = math.floor(taker_x), math.floor(taker_y)
		local round_even = numbers.round_even
		local sin = math.sin
		local going = {}
		for _, drop: Going in self.going do
			local age = self:updates() - drop.began
			if age <= (if drop.taken then DRAWN_IN else LIFTED) then
				local mx, my = drop.middle_x, drop.middle_y
				if drop.taken then
					local to_x, to_y = taker_x - mx, taker_y - my
					for _, p in drop.pixels do
						local s = math.clamp((age - p.own * LONGEST_WAIT) / PULL, 0, 1)
						if s < 1 then
							local s2 = s * s
							local gx = round_even(p.from_x + (to_x - p.from_x) * s2)
							local gy = round_even(p.from_y + (to_y - p.from_y) * s2)
							if gx >= -80 and gx < 80 and gy >= -80 and gy < 80 then
								local bright = s * 0.6
								pen:rect(mx + gx, my + gy, 1, 1,
									five(p.r + (WHITE.red - p.r) * bright),
									five(p.g + (WHITE.green - p.g) * bright),
									five(p.b + (WHITE.blue - p.b) * bright), 1)
							end
						end
					end
				else
					local dark = age >= 3
					for _, p in drop.pixels do
						if age <= p.lasts then
							local gx = round_even(p.from_x + sin(age / 3 + p.index) * 0.6 + (p.other - 0.5) * age * 0.3)
							local gy = round_even(p.from_y - age * (0.3 + p.other * 0.4))
							if gx >= -80 and gx < 80 and gy >= -80 and gy < 80 then
								local a = 1 - age / p.lasts
								if a > 0 then
									pen:rect(mx + gx, my + gy, 1, 1,
										if dark then p.r5_dark else p.r5,
										if dark then p.g5_dark else p.g5,
										if dark then p.b5_dark else p.b5, a)
								end
							end
						end
					end
				end
				table.insert(going, drop)
			end
		end
		self.going = going
	end
	-- One forming goes where its drop does, and with it.
	for drop, made in self.forming do
		if drop:gone() then
			made.stopped = true
			self.forming[drop] = nil
		else
			forming.follow(made, drop:body())
		end
	end
	for drop in self.lying do
		if drop:gone() then
			self.lying[drop] = nil
		end
	end
	if #self.formings > 0 then
		local formings = {}
		for _, made in self.formings do
			if not made.stopped and forming.draw(self, made) then
				table.insert(formings, made)
			end
		end
		self.formings = formings
	end
end

return Drops
