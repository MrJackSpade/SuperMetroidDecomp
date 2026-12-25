-- Checks of when Maridia's glass tube is heard: the crack and the water, which the look plays. The look is a stand-in that writes
-- down each sound it is asked for; the glass shattering is the game's to play, and is no part of these.
local GlassTube = require("looks/liquids/glass_tube.luau")

local Checks = {}

local TUBE_ROOM = "rooms/maridia/glass_tunnel.room"

-- A look shown in a room, the lights off: what it is asked to play is in heard, in order.
local function look_in(room: string)
	local pass = { set = function() end, set_picture = function() end, set_resting = function() end }
	local look = { heard = {} }
	function look:room()
		return { name = function() return room end, colour_at = function() return nil end }
	end
	function look:updates()
		return 50
	end
	function look:time()
		return 50 / 60
	end
	function look:pass()
		return pass
	end
	function look:shows()
		return false
	end
	function look:draw_base() end
	function look:make_picture()
		return {}
	end
	function look:play_sound(sound: string)
		table.insert(self.heard, sound)
	end
	return look
end

-- The crack's effect, at one of its pictures.
local function crack_at(step: number)
	return { step = function() return step end }
end

local function expect_heard(look, expected: string)
	local heard = table.concat(look.heard, ", ")
	if heard ~= expected then
		error(`"{expected}" was to be heard, and "{heard}" is`, 2)
	end
end

-- The crack is heard once, however many frames its first picture is drawn for; and the water as the tube bursts, on that cue alone.
function Checks.the_crack_is_heard_once_and_then_the_water_as_the_tube_bursts()
	local look = look_in(TUBE_ROOM)
	for _, step in { 0, 0, 1, 2, 0 } do
		GlassTube.draw_crack(look, crack_at(step))
	end
	expect_heard(look, "glass_tube_crack")
	GlassTube.on_cue(look, "another_cue", 126, 376)
	expect_heard(look, "glass_tube_crack")
	GlassTube.on_cue(look, "glass_tube_shattered", 126, 376)
	expect_heard(look, "glass_tube_crack, glass_tube_water")
	GlassTube.draw_crack(look, crack_at(9))
	expect_heard(look, "glass_tube_crack, glass_tube_water")
end

-- A look first shown once the crack has run on, as when the 3D effects are switched on late, has no crack heard.
function Checks.no_crack_is_heard_where_its_first_picture_was_not_seen()
	local look = look_in(TUBE_ROOM)
	GlassTube.draw_crack(look, crack_at(3))
	expect_heard(look, "")
end

function Checks.nothing_is_heard_in_another_room()
	local look = look_in("rooms/maridia/another.room")
	GlassTube.draw_crack(look, crack_at(0))
	GlassTube.on_cue(look, "glass_tube_shattered", 126, 376)
	expect_heard(look, "")
end

return Checks
