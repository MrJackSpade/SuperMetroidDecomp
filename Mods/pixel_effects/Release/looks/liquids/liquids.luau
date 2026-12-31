--!strict
-- The moving surface of the room's liquid, on the game's pixels, as benwolfram's pull requests #5267 and #5233 draw it. All that
-- follows that surface is drawn with it, in the game's place: the liquid's body, whose top it is, and the splashes standing on
-- it. The water below its surface, lava's and acid's look and the splashes are the game's own, taken in by the look's shader
-- (look:water_body, look:hot_liquid, look:liquid_splash), laid on the surface as it moves where the game lays them on one that
-- lies flat; the lamps over lava and acid and the bubbles of Samus's breath, which do not follow the surface, are left to the
-- game.
-- Water, as #5233 draws it on the surface of #5267: a surface a pixel of the game high that steps with its waves, moved by the
-- liquid's own moving surface (#5233's WaterSurface, worked out by the look's pass surface), which Samus and the enemies push
-- aside as they go through it and the drops of her splashes set moving where they land, its slopes catching the light and
-- shading the water under them, drawn as a faint line with short glints, two nets of light playing
-- below it, the splash she throws, a crown, a jet and drops, the foam it leaves, and the swirl and the bubbles she leaves along
-- her way under it. Lava, as #5233 draws it: one bubble at a time in each stretch living one life, rising, swelling into a dome
-- that may spill into the next stretch and bursting into droplets of a single pixel, its top glowing in dithered bands of heat
-- that step round, what lies behind read by whole pixels, and her low, heavy splash. Acid, as #5233 draws it: clear at its top
-- thickening to a dithered murk, the fizz off bright things in it pouring off Samus while it hurts her, its bubbles rising
-- through it until they meet the room's rock or the surface, its vents and burps, a faint crest, scum, the air shimmering over
-- it, its bubbles' pops, hisses and wisps of fume, and her splash. Lava's and acid's surfaces move as water's does, each as its
-- own liquid takes her, lava barely dented and oozing back. Enemies near the surface splash going through it and push it aside
-- as she does, as #5233 has them. The game works out what goes through the liquid, whoever draws it, and tells the look of it
-- (liquid:splashes(), liquid:drops(), liquid:bodies(), liquid:way()); this code gives the shader which liquid it is, where it
-- lies, its colours, the splashes and her way as it is told them, where she is and whether acid hurts her; and tells the pass
-- what pushed the surface aside and set it moving since the frame before, worked out of what it is told by the same numbers as
-- #5233's, since nothing of the pass is read back. A
-- liquid of any other kind, or one no look of the game's beneath would draw in its place, is drawn by the next one down.
-- Where it draws a liquid, it draws nothing in place of the game's own splash of it; the bubbles of her breath are the game's,
-- drawn over its water. With REDUCED MOTION it stills them as #5233 does, the moving surface held as
-- it was, draws nothing of hers, and leaves her splashes to the game's own.
-- In the room of Maridia's glass tube it draws the tube and the water about it as #5266 does (glass_tube.luau).
local tube = require("looks/liquids/glass_tube.luau")

local Liquids = {}

type Colour = { red: number, green: number, blue: number }

-- How a liquid's surface moves (#5233's feel of it): how fast its waves run, how fast they die, how much faster its fine
-- ripples die and how hard it is drawn back level; and how much of the liquid a body pushes aside moves its surface.
type Feel = { gravity: number, damping: number, viscosity: number, tension: number, push: number }

-- Each liquid's feel, by what the shader is given for it: water thin, its waves slow and lazy at her size; acid thin as water,
-- its waves dying a little sooner; lava far thicker, barely dented and oozing back with no wave leaving it.
local FEELS: { [number]: Feel } = {
	[0] = { gravity = 0.2, damping = 0.004, viscosity = 0.08, tension = 0.003, push = 0.15 },
	[1] = { gravity = 0.06, damping = 0.25, viscosity = 0.2, tension = 0.01, push = 0.06 },
	[2] = { gravity = 0.2, damping = 0.007, viscosity = 0.09, tension = 0.003, push = 0.13 },
}

-- How many columns either side the moving surface's pull of gravity reaches, and the widest room its pass has a column for each
-- pixel across of.
local REACH, WIDEST = 8, 4096

-- How little of a body's moving reaching the surface is none (four tiles under, it is less than this), and how far under the
-- surface its moving fades over, in pixels; and how many bodies, and how many places set moving, one frame tells the pass of
-- at the most, as many as its shader is given.
local UNFELT, FELT_TO, BODIES_TOLD, PUSHES_TOLD = 0.005, 12, 32, 32

-- How far above the surface the liquid is drawn, for what the splashes throw: the highest the game has one, forty pixels, and a
-- little over.
local SPLASH_ROOM = 48

-- How high a row of the room's tiles is: water whose surface rests within the top row, its tide left out, fills the room to
-- its top; lava or acid, whose surface lies within it.
local TILE = 16

-- What the look keeps of the room it is shown in, begun again in each room: the room, and the water's colours once worked
-- out.
local kept: any = nil
local water: { shallow: Colour, deep: Colour }? = nil
local heat: { body: Colour, hot: Colour }? = nil

-- The update of the look clock on which acid last hurt Samus; nil while it has not in this room.
local burned_at: number? = nil

-- Which liquid the look last drew, by what the shader is given for it; nil where it drew none.
local drawn_kind: number? = nil

-- Whether the shader is yet to be handed the splashes and her way for the first time since the look began to draw this liquid.
local unhanded = true

-- What the moving surface is told: whether an update has been played since it last was, and which was the last then; how many
-- bodies and how many places set moving it was told of; and what it was last given of the liquid's rest, its feel and REDUCED
-- MOTION, and whether it was given its pull.
local stepped = false
local told_at = 0
local bodies_told = 0
local pushes_told = 0
local rest_told: number? = nil
local feel_told: number? = nil
local steady_told: boolean? = nil
local pulled = false
local fresh_told = true

-- Begins again where the look is shown in a room it was not shown in before.
local function begin(look)
	local room = look:room()
	if room == kept then
		return
	end
	kept = room
	if room:width() > WIDEST then
		error("the room is " .. room:width() .. " pixels wide, wider than the " .. WIDEST .. " columns of the liquid's moving surface")
	end
	water = nil
	heat = nil
	burned_at = nil
	drawn_kind = nil
	unhanded = true
	stepped = false
	told_at = look:updates()
	bodies_told = 0
	pushes_told = 0
	rest_told, feel_told, steady_told = nil, nil, nil
	pulled = false
	fresh_told = true
end

-- A number as the graphics card and the pull request's code hold it, in 32 bits.
local function single(value: number): number
	return (string.unpack("f", string.pack("f", value)))
end

-- The pull of the moving surface (#5233's WaterSurface.MakePull): how strongly the column at each distance, from nought to
-- REACH, pulls on the column it is read for: the vertical derivative's kernel, smoothed a little so the finest waves do not
-- ring, windowed to REACH, made to sum to nought, and given just enough of a plain neighbour's pull that no wave of any
-- fineness is pushed away from rest.
local function make_pull(): { number }
	local steps, smoothing, taps = 2000, 0.1, REACH * 2 + 1
	local pull = {}
	local dk = math.pi / (steps - 1)
	for n = 0, REACH do
		local sum = 0
		for i = 0, steps - 1 do
			local k = i * dk
			sum += k * math.cos(k * n) * math.exp(-smoothing * k * k) * dk
		end
		local windowed = sum / math.pi * (0.5 + 0.5 * math.cos(math.pi * n / (REACH + 1)))
		pull[REACH + n] = windowed
		pull[REACH - n] = windowed
	end
	local mean = 0
	for n = 0, taps - 1 do
		mean += pull[n]
	end
	mean /= taps
	for n = 0, taps - 1 do
		pull[n] -= mean
	end
	local needed = 0
	for i = 1, 399 do
		local k = math.pi * i / 399
		local strength = 0
		for n = -REACH, REACH do
			strength += pull[REACH + n] * math.cos(k * n)
		end
		needed = math.max(needed, -strength / (2 - 2 * math.cos(k)))
	end
	needed += 0.002
	pull[REACH] += 2 * needed
	pull[REACH - 1] -= needed
	pull[REACH + 1] -= needed
	local by_distance = {}
	for n = 0, REACH do
		by_distance[n + 1] = single(pull[REACH + n])
	end
	return by_distance
end

-- The pass of the moving surface.
local function surface_pass(look)
	return look:pass("surface")
end

-- Tells the pass a body pushes the liquid aside (#5233's LiquidStir.Displace): at each column it covers, now or as the frame
-- before was drawn, how much more of it lies under the surface, by the liquid's feel, the less the deeper its top is under it;
-- nothing deep under. One that pushes nothing aside is not told.
local function displace(look, body, feel: Feel)
	local near = math.exp(-body.deep / FELT_TO)
	if near < UNFELT or (body.under == 0 and body.under_was == 0) then
		return
	end
	if bodies_told >= BODIES_TOLD then
		error("more than " .. BODIES_TOLD .. " bodies pushed the liquid aside in one frame, more than its moving surface is told of")
	end
	local at = tostring(bodies_told)
	local pass = surface_pass(look)
	pass:set("displace" .. at, math.floor(body.x - body.reach), math.ceil(body.x + body.reach),
		math.floor(body.x_was - body.reach_was), math.ceil(body.x_was + body.reach_was))
	pass:set("displaced" .. at, body.under * near * feel.push, body.under_was * near * feel.push, body.x, 0)
	bodies_told += 1
	pass:set("displaces", bodies_told)
end

-- Tells the pass the liquid was set moving this frame across half_width pixels either side of x, speed pixels an update upward
-- (less than nought down), as #5233's WaterSurface.Push sets it.
local function push(look, x: number, half_width: number, speed: number)
	if speed == 0 then
		return
	end
	if pushes_told >= PUSHES_TOLD then
		error("the liquid was set moving in more than " .. PUSHES_TOLD .. " places in one frame, more than its moving surface is told of")
	end
	local pass = surface_pass(look)
	pass:set("push" .. tostring(pushes_told), x, half_width, speed, 0)
	pushes_told += 1
	pass:set("pushes", pushes_told)
end

-- Tells the pass what stirred the liquid since the frame before, where an update has been played since: the bodies at it, a head
-- coming up through it, which drags the liquid up after it a little, and what the splashes threw up landing back on it
-- (#5233's LiquidStir.Land), the heavier the harder. Nothing with REDUCED MOTION, which holds the surface.
local function tell_stirred(look, liquid, kind: number)
	if not stepped then
		return
	end
	stepped = false
	local since, now = told_at, look:updates()
	told_at = now
	if look:shows("reduced_motion") then
		return
	end
	local feel = FEELS[kind] :: Feel
	for _, body in liquid:bodies() do
		displace(look, body, feel)
	end
	for _, splash in liquid:splashes() do
		if not splash.spray and splash.down < 0 and splash.update > since then
			push(look, splash.x, splash.reach + 2, math.clamp(-splash.down * 0.3, 0.5, 1.5) * feel.push / 0.15)
		end
	end
	for _, drop in liquid:drops() do
		if drop.lands > since and drop.lands <= now then
			push(look, drop.x, 1, -drop.weight * feel.push / 0.15)
		end
	end
end

-- The water's colours from the colour its picture is drawn in on average: its own colour, that brightened so its brightest
-- part is 0.8, lightened a quarter of the way to white just under the surface and darkened by more than half deep down.
local function water_colours(average: Colour?): { shallow: Colour, deep: Colour }
	if average == nil then
		error("the water's picture has nothing drawn to take the water's colour from")
	end
	local brightest = math.max(average.red, average.green, average.blue)
	local own = if brightest > 0
		then { red = average.red / brightest * 0.8, green = average.green / brightest * 0.8, blue = average.blue / brightest * 0.8 }
		else average
	return {
		shallow = { red = own.red + (1 - own.red) * 0.25, green = own.green + (1 - own.green) * 0.25, blue = own.blue + (1 - own.blue) * 0.25 },
		deep = { red = own.red * 0.45, green = own.green * 0.45, blue = own.blue * 0.45 },
	}
end

-- The colours of lava or acid from the colours of its picture, the most used first: the one most of it is, and its brightest.
local function hot_colours(colours: { Colour }): { body: Colour, hot: Colour }
	local most = colours[1]
	if most == nil then
		error("the hot liquid's picture shows no colour to take its colours from")
	end
	local brightest = most
	for _, each in colours do
		if 0.2126 * each.red + 0.7152 * each.green + 0.0722 * each.blue > 0.2126 * brightest.red + 0.7152 * brightest.green + 0.0722 * brightest.blue then
			brightest = each
		end
	end
	return { body = most, hot = brightest }
end

-- What the shader is given for the liquid of the kind given, by its file: 0 for water, 1 for lava, 2 for acid; none for a
-- liquid of any other kind.
local function shader_kind(kind: string): number?
	if string.sub(kind, 1, #"liquids/water") == "liquids/water" then
		return 0
	elseif kind == "liquids/lava.json" then
		return 1
	elseif string.sub(kind, 1, #"liquids/acid") == "liquids/acid" then
		return 2
	end
	return nil
end

-- Begins telling the moving surface of a new frame in which it moves: what it was told is forgotten.
local function begin_frame(look)
	if not stepped then
		return
	end
	local pass = surface_pass(look)
	if bodies_told > 0 then
		pass:set("displaces", 0)
	end
	if pushes_told > 0 then
		pass:set("pushes", 0)
	end
	if pulled and fresh_told then
		pass:set("fresh", 0)
		fresh_told = false
	end
	bodies_told, pushes_told = 0, 0
end

-- An update of the look clock has been played: the moving surface is to be told what stirred it, as the liquid is next drawn.
function Liquids.step(self)
	begin(self)
	stepped = true
	tube.step(self)
end

-- Acid hurt Samus on the update just played: it fizzes off her while it is drawn that update.
function Liquids.on_player_burned(self, x, y, burn)
	begin(self)
	if burn.source == "acid" then
		burned_at = self:updates()
	end
end

-- Hands the shader the splashes and her way as the look is told them, each while the last of them is not over.
local function hand_over(look, pen, liquid)
	local time = look:time()
	if unhanded or liquid:splashes_until() >= time then
		for i, each in liquid:splashes() do
			pen:set("splash" .. tostring(i - 1), each.x, each.at, 0, each.high)
			pen:set("crossing" .. tostring(i - 1), each.along, each.reach)
		end
		pen:set("rings_until", liquid:splashes_until())
	end
	if unhanded or liquid:way_until() >= time then
		for i, each in liquid:way() do
			pen:set("trail" .. tostring(i - 1), each.x, each.y, each.at, each.speed)
		end
		pen:set("trail_until", liquid:way_until())
	end
	unhanded = false
end

-- A frame begins.
function Liquids.draw(self)
	begin(self)
	begin_frame(self)
	tube.draw(self)
end

-- A cue the game shows: the glass tube bursting.
function Liquids.on_cue(self, cue, x, y)
	tube.on_cue(self, cue, x, y)
end

-- The glass tube's crack, each of the six shards the crack flies apart in, and the tube itself: in the
-- tube's room left undrawn, for the look of the glass to draw.
Liquids.draw_crack = tube.draw_crack
Liquids.draw_flying_shard_upper_left = tube.draw_crack
Liquids.draw_flying_shard_middle_left = tube.draw_crack
Liquids.draw_flying_shard_lower_left = tube.draw_crack
Liquids.draw_flying_shard_upper_right = tube.draw_crack
Liquids.draw_flying_shard_middle_right = tube.draw_crack
Liquids.draw_flying_shard_lower_right = tube.draw_crack

function Liquids.draw_glass_tube(self, seen)
	tube.draw_glass_tube(self, seen)
end

-- Whether the look draws the splashes of the liquid of the kind given in their place: it drew that liquid when it
-- was last asked to draw the room's liquid, in this frame or the one before, and REDUCED MOTION, which stills its own, is off.
local function draws_own(look, kind: number): boolean
	return drawn_kind == kind and not look:shows("reduced_motion")
end

-- The game's splash of water as Samus goes in or comes out: nothing where the look draws her splashes in the water, and the
-- game's own otherwise.
function Liquids.draw_diving_splash(self, effect)
	begin(self)
	if not draws_own(self, 0) then
		self:draw_base()
	end
end

-- The game's spray of lava or acid as Samus goes in or comes out: nothing where the look draws her splashes in it, and the
-- game's own otherwise.
function Liquids.draw_lava_spray(self, effect)
	begin(self)
	if not draws_own(self, 1) and not draws_own(self, 2) then
		self:draw_base()
	end
end

-- Tells the moving surface what changed of what it is given of the liquid it is drawn for: where it rests, laying the surface
-- over the rock there as #5233 lays it again as the liquid rises or falls, its waves kept where it is open; its feel; REDUCED
-- MOTION; and the first time, its pull. Given as the liquid is drawn, it holds for the surface drawn in the same frame.
local function tell_surface(look, liquid, kind: number)
	local pass = surface_pass(look)
	if not pulled then
		local pull = make_pull()
		pass:set("pull_a", pull[1], pull[2], pull[3], pull[4])
		pass:set("pull_b", pull[5], pull[6], pull[7], pull[8])
		pass:set("pull_c", pull[9])
		pulled = true
	end
	local steady = look:shows("reduced_motion")
	if steady ~= steady_told then
		pass:set("steady", if steady then 1 else 0)
		steady_told = steady
	end
	local rest = math.floor(liquid:level())
	if rest ~= rest_told then
		pass:set("rest", rest)
		rest_told = rest
	end
	if kind ~= feel_told then
		local feel = FEELS[kind] :: Feel
		pass:set("gravity", feel.gravity)
		pass:set("damping", feel.damping)
		pass:set("viscosity", math.min(feel.viscosity, 0.25))
		pass:set("tension", feel.tension)
		feel_told = kind
	end
end

-- Draws water, lava or acid in the liquid's place, across all the display shows from high enough above its surface for her
-- splashes down, or from the top where water fills the room, as it does where it rests within the room's top row however its
-- tide lifts and drops it; a liquid of any other kind, or one the game draws no look of its own for in its place, is drawn by
-- the next one down.
function Liquids.draw_liquid(self, liquid)
	begin(self)
	local kind = shader_kind(liquid:kind())
	if kind == nil or not self:base_draws() then
		drawn_kind = nil
		self:draw_base()
		return
	end
	if liquid:lies_below_room() then
		drawn_kind = nil
		return
	end
	if drawn_kind ~= kind then
		drawn_kind = kind
		unhanded = true
	end
	tell_surface(self, liquid, kind)
	tell_stirred(self, liquid, kind)
	local surface = math.floor(liquid:surface())
	local surfaced = if kind == 0 then math.floor(liquid:level()) > TILE else surface > TILE
	local pen = self:pen("liquid")
	pen:set("kind", kind)
	pen:set("surface", surface)
	pen:set("surfaced", if surfaced then 1 else 0)
	pen:set("steady", if self:shows("reduced_motion") then 1 else 0)
	local splashing = liquid:splashing()
	if splashing ~= nil then
		pen:set("splash_crown", splashing.crown)
		pen:set("splash_drops", splashing.drops)
		pen:set("splash_jet", if splashing.jets then 1 else 0)
		pen:set("splash_cools", if splashing.cools then 1 else 0)
	end
	local body = self:room():player():body()
	pen:set("player", body.x, body.y, body.x + body.width, body.y + body.height)
	hand_over(self, pen, liquid)
	if kind == 0 then
		if water == nil then
			water = water_colours(liquid:average_colour())
		end
		local colours = water :: { shallow: Colour, deep: Colour }
		pen:set("shallow", colours.shallow.red, colours.shallow.green, colours.shallow.blue, 1)
		pen:set("deep", colours.deep.red, colours.deep.green, colours.deep.blue, 1)
		pen:set("darkens", if self:shows("lighting") then 1 else 0)
	else
		if heat == nil then
			heat = hot_colours(liquid:colours())
		end
		local colours = heat :: { body: Colour, hot: Colour }
		pen:set("body", colours.body.red, colours.body.green, colours.body.blue, 1)
		pen:set("hot", colours.hot.red, colours.hot.green, colours.hot.blue, 1)
		if kind == 2 then
			pen:set("burning", if burned_at == self:updates() then 1 else 0)
		end
	end
	local view = self:room():view()
	local top = if surfaced or kind ~= 0 then math.max(view.y, surface - SPLASH_ROOM) else view.y
	local bottom = view.y + view.height
	if top < bottom and view.width > 0 then
		pen:rect(view.x, top, view.width, bottom - top)
	end
end

return Liquids
