--!strict
-- A drop of energy lying: a ball of plasma on the game's pixels (orb.gdshader) in place of the cartridge's rings, big for a big
-- drop and small for a small one, with the 3D effects on or off, while the option plasma_health_orbs is on. The shader draws it moving; the code knows a drop of energy by
-- the pictures it shows, and keeps a still picture of each ball, worked out once as the shader works it out, for the drop to be
-- drawn going from (drops.luau). A part of the look of the blasts.
local Orb = {}

-- What the pictures of a drop of energy lie under: a big one's timeline shows a small one's picture among its own.
local SMALL, BIG = "pickups/small_energy_timeline/", "pickups/big_energy_timeline/"

-- How many updates the ball swells and shrinks over, and how many everything of it comes round after.
local SWELLS_EVERY, ROUND = 32, 1440
-- How strong the glow about it is.
local AURA = 0.32

-- The ball's colours, darkest first, as the shader has them.
local SHADES = { { 40, 0, 56 }, { 104, 0, 136 }, { 176, 0, 184 }, { 248, 40, 248 }, { 248, 160, 248 }, { 248, 248, 248 } }

-- A pixel of a ball, from its picture's corner.
type Pixel = { x: number, y: number, colour: { red: number, green: number, blue: number } }
export type Ball = { big: boolean, still: any, pixels: { Pixel }, size: number, chance: number }

local function starts(text: string, with: string): boolean
	return string.sub(text, 1, #with) == with
end

-- A ball's still picture and the pixels that are the ball's, so many pixels across, half swelled and not turned. Black is what lies outside it: a picture made is
-- wholly drawn, and what draws the ball going is told to leave its black out.
local function still_of(look, big: boolean, size: number)
	local radius = if big then 6.65 else 3.35
	local pixels, ball = {}, {}
	for row = 0, size - 1 do
		for column = 0, size - 1 do
			local x, y = column - size / 2 + 0.5, row - size / 2 + 0.5
			local share = math.sqrt(x * x + y * y) / radius
			if share > 1 then
				table.insert(pixels, { red = 0, green = 0, blue = 0 })
			else
				local lit = 0.42 * math.sqrt(1 - share * share) - 0.3 * (x * 0.55 + y * 0.75) / radius
					+ 0.2 * math.sin(math.atan2(y, x) * 2 + share * 5) + 0.24
				if share > 1 - 1.1 / radius then
					lit = math.min(lit, 0.3)
				end
				-- The white of the light on it.
				if math.sqrt((x + radius * 0.35) ^ 2 + (y + radius * 0.4) ^ 2) < radius * 0.24 then
					lit = 1
				end
				local shade = SHADES[math.clamp(math.floor(lit * 5.4), 0, 5) + 1]
				local colour = { red = shade[1] / 255, green = shade[2] / 255, blue = shade[3] / 255 }
				table.insert(pixels, colour)
				table.insert(ball, { x = column, y = row, colour = colour })
			end
		end
	end
	return { picture = look:make_picture(size, size, pixels), pixels = ball }
end

-- Whether a picture a drop shows is one of energy, which the game draws in depth with the 3D effects on.
function Orb.is_energy(picture: string): boolean
	return starts(picture, BIG) or starts(picture, SMALL)
end

-- The ball a drop is drawn as, by the handle the look sees the drop by and the picture it shows now; nil for a drop of no energy, and with the
-- option off.
function Orb.of(look, drop, picture: string): Ball?
	if not option("plasma_health_orbs") or not Orb.is_energy(picture) then
		return nil
	end
	local big = starts(picture, BIG)
	if look.balls == nil then
		look.balls = setmetatable({}, { __mode = "k" })
		look.stills = {}
	end
	local ball: Ball? = look.balls[drop]
	if ball == nil or (big and not ball.big) then
		local size = if big then 16 else 8
		look.stills[size] = look.stills[size] or still_of(look, big, size)
		ball = { big = big, still = look.stills[size].picture, pixels = look.stills[size].pixels, size = size, chance = look:random_below(256) }
		look.balls[drop] = ball
	end
	return ball
end

-- A frame begins: how far every ball has turned and swelled. With SOFT FLASHES they turn on and swell no more, and
-- with REDUCED MOTION they lie still.
function Orb.begin(look)
	if not option("plasma_health_orbs") then
		return
	end
	local pen = look:pen("orb")
	local updates = look:updates()
	local still = look:shows("reduced_motion")
	pen:set("turned", if still then 0 else updates % ROUND)
	pen:set("swell", if still or look:shows("soft_flashes") then 0.5 else 0.5 + 0.5 * math.sin(updates % SWELLS_EVERY / SWELLS_EVERY * 2 * math.pi))
	pen:set("aura", if look:shows("lighting") then AURA else 0)
end

-- A ball drawn with its still picture's corner so, as faint as said.
function Orb.draw(look, ball: Ball, x: number, y: number, faint: number)
	local pen = look:pen("orb")
	pen:tint(if ball.big then 1 else 0, ball.chance / 255, 0, faint)
	pen:picture_made(ball.still, x, y)
end

return Orb
