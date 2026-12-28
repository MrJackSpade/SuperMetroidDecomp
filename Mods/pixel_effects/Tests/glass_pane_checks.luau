-- Checks of what Maridia's pane costs before it breaks: how it breaks is handed to the graphics card once, a while after the room is
-- entered, and never where the tube is broken already. The look is a stand-in that writes down each picture it is asked to make.
local Glass = require("looks/glass/glass.luau")
local pattern = require("looks/glass/pattern.luau")
local Breaking = require("looks/glass/breaking.luau")

local Checks = {}

-- A look shown in a room whose floor under the pane is whole or gone, and the updates it was asked to make a picture on.
local function look_in(room: string, whole: boolean)
	local look = setmetatable({ now = 0, made = {}, pixels = 0, resting = true }, { __index = Glass })
	local pass = {
		set = function() end,
		set_picture = function() end,
		set_resting = function(_, resting: boolean) look.resting = resting end,
	}
	function look:room()
		return { name = function() return room end, solid_at = function() return whole end }
	end
	function look:updates()
		return self.now
	end
	function look:pass()
		return pass
	end
	function look:draw_base() end
	function look:make_picture(_width: number, _height: number, pixels)
		table.insert(self.made, self.now)
		self.pixels = #pixels
		return {}
	end
	return look
end

local function play(look, updates: number)
	for _ = 1, updates do
		look.now += 1
		look:step()
	end
end

local function expect(holds: boolean, what: string)
	if not holds then
		error(what, 2)
	end
end

function Checks.how_the_pane_breaks_is_handed_over_once_and_not_as_the_room_is_entered()
	local look = look_in("rooms/maridia/glass_tunnel.room", true)
	play(look, 40)
	expect(#look.made == 0, "nothing is made while the room is new")
	play(look, 200)
	expect(#look.made == 1, `one picture is made, not {#look.made}`)
	expect(look.pixels < 1500, `it is of few pixels, not {look.pixels}`)
	expect(look.resting, "the pass rests until the pane cracks")
end

function Checks.nothing_is_made_for_a_tube_already_broken_nor_in_another_room()
	for _, look in { look_in("rooms/maridia/glass_tunnel.room", false), look_in("rooms/crateria/crateria_tube.room", true) } do
		play(look, 200)
		expect(#look.made == 0, "nothing is made")
	end
end

function Checks.the_pass_is_drawn_from_the_crack_until_the_last_piece_is_gone()
	local look = look_in("rooms/maridia/glass_tunnel.room", true)
	play(look, 5)
	look:draw_crack()
	play(look, 1)
	expect(#look.made == 1 and not look.resting, "a pane cracked early is handed over at once")
	look:on_cue("glass_tube_shattered")
	play(look, 249)
	expect(not look.resting, "it is drawn while the pieces fly")
	play(look, 1)
	expect(look.resting, "and rests once they are gone")
end

-- The crack leaps on the updates its sound is loudest on, stands still before each, and has run its whole way by the burst.
function Checks.the_crack_runs_as_it_is_heard_to()
	for _, step in { 0, 12, 22, 30, 36, 42 } do
		if step > 0 then
			expect(Breaking.run(step - 1) == Breaking.run(step - 2), `it stands still before update {step}`)
		end
		expect(Breaking.run(step) > Breaking.run(step - 1), `it runs on update {step}`)
	end
	expect(Breaking.run(49) == 127, "it has run its whole way by the burst")
end

-- The runs are of the whole pane, and of as many pixels of each piece as the piece says.
function Checks.the_runs_make_up_the_pane()
	local of, all = {}, 0
	for at = 1, #pattern.runs, 4 do
		local piece = tonumber(string.sub(pattern.runs, at, at + 1), 16) :: number
		local pixels = tonumber(string.sub(pattern.runs, at + 2, at + 3), 16) :: number
		of[piece] = (of[piece] or 0) + pixels
		all += pixels
	end
	expect(all == 150 * 69, `{all} pixels`)
	expect(#pattern.runs // 4 < 1024, "the pass looks among 1,024 runs at the most")
	for id, piece in pattern.pieces do
		expect(of[id] == piece.of, `piece {id} is of {piece.of} pixels, not {of[id]}`)
	end
end

return Checks
