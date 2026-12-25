--!strict
-- What the REDUX scheme's inputs mean: the cartridge's, but for AIM, which keeps the angle she has while it is held and has taps
-- of down and up step it ($B8:A000), and ARM, which has the shot fire the chosen item while it is held. The next item goes round
-- Missiles, Super Missiles, Power Bombs and the Grapple Beam, passing over what she has none of, from the Missiles a new game
-- chooses ($90:C4B5, $8B:AF44). Item cancel's button looks through the X-ray scope while it is held ($88:8737).
--
-- The chosen item is what the game has her armed with, which the HUD shows; without ARM the shot is the beam's all the same.
local played = require("controls/played.luau")

local Redux = {}

-- What the next item goes round, and by which intent each is chosen; chosen again, it is put away.
local ROUND = { "missiles", "super_missiles", "power_bombs", "grapple_beam" }
local CHOOSE = { missiles = "choose_missile", super_missiles = "choose_super_missile", power_bombs = "choose_power_bomb", grapple_beam = "choose_grapple" }

-- How many updates the shot has been let go for before what is chosen is changed: a change forgets the beam's charge, and the
-- update the shot is let go on fires it.
local LET_GO = 2

local HELD = { held = true, pressed = false }
local PRESSED = { held = true, pressed = true }

local function after(item: string): string
	return ROUND[(table.find(ROUND, item) :: number) % #ROUND + 1]
end

-- The angle kept from the one she has: a tap of down steps it from straight up to diagonally up and on to diagonally down, a tap of
-- up back; straight down, as only the air has it, is kept, and a tap of up steps it to diagonally down. Aiming neither up nor
-- diagonally she has none yet, and it is straight up with up held, diagonally down with down held, and otherwise diagonally up.
-- Down pressed with the aim on the same update leaves her standing, where Redux's table crouches her.
local function stepped(aim: string, up, down): string
	if aim == "up" or aim == "diagonal_up" or aim == "diagonal_down" then
		if down.pressed then
			return if aim == "up" then "diagonal_up" else "diagonal_down"
		elseif up.pressed then
			return if aim == "diagonal_down" then "diagonal_up" else "up"
		end
		return aim
	elseif aim == "down" then
		return if up.pressed then "diagonal_down" else "down"
	end
	return if up.held then "up" elseif down.held then "diagonal_down" else "diagonal_up"
end

-- Asks for an angle, and for nothing else of up and down but the one passed on as pressed. Straight up is up in the air; on the
-- ground it is both diagonals, which aim straight up there and ride no elevator, and diagonally up as she walks, since she never
-- walks aiming straight up.
local function aims(wants, angle: string, in_air: boolean, walks: boolean, passed: string?)
	wants.up, wants.down = false, false
	if angle == "diagonal_down" then
		wants.angle_down = HELD
	elseif angle == "down" then
		wants.down = HELD
	elseif angle == "up" and in_air then
		wants.up = HELD
	else
		wants.angle_up = HELD
		if angle == "up" and not walks then
			wants.angle_down = HELD
		end
	end
	if passed ~= nil then
		wants[passed] = PRESSED
	end
end

-- AIM held: the angle is hers, not the scheme's, so up and down only step it, but for a tap of down aiming diagonally down on her
-- feet, which crouches her unless a way is held or, crouched, curls her up, and a tap of up crouched aiming straight up, which stands
-- her up. A spin jump goes on unless she shoots, or up or down with no way held straightens her out. Doing anything else, as taking
-- a hit, she is asked as ever, and then has no angle to keep.
local function keep_angle(wants, inputs, situation)
	local state, aim = situation.state, situation.aim
	local up, down = inputs.up, inputs.down
	local across = inputs.left.held or inputs.right.held
	local ahead = if situation.facing == "right" then "right" else "left"
	if situation.form == "crawling" then
		-- Both diagonals, as a crystal flash asks for.
		wants.angle_up, wants.angle_down = HELD, HELD
		return
	end
	local angle = stepped(aim, up, down)
	if state == "crouching" or (state == "turning" and situation.form == "crouching") then
		-- Crouched aiming straight up, the way she faces stands her up aiming so, as a tap of up does; she walks from there.
		local rises = state == "crouching" and aim == "up" and not down.pressed and inputs[ahead].held
		if rises then
			wants[ahead] = false
		end
		local curls = down.pressed and aim == "diagonal_down"
		aims(wants, angle, false, false, if curls then "down" elseif rises or (up.pressed and aim == "up") then "up" else nil)
	elseif state == "standing" or state == "turning" or state == "wall_stopped" or state == "running" then
		-- Only the way she faces walks her: a turn, and the way behind her that starts one, keep her aiming straight up. A jump is
		-- aimed as in the air.
		local walks = state ~= "turning" and inputs[ahead].held
		aims(wants, angle, inputs.jump.pressed, walks, if down.pressed and aim == "diagonal_down" and not across then "down" else nil)
	elseif state == "jumping" or state == "falling" or state == "air_turning" then
		-- Aiming straight down, a tap of down rolls her up, as it does with no aim held.
		aims(wants, angle, true, false, if down.pressed and aim == "down" then "down" else nil)
	elseif state == "spin_jumping" or state == "wall_jumping" then
		if inputs.attack.pressed or (not across and (up.held or down.held)) then
			aims(wants, if up.held then "up" elseif down.held then "diagonal_down" else "diagonal_up", true, false, nil)
		else
			wants.up, wants.down = false, false
		end
	end
end

-- Has her armed with the item chosen: the next item, one pressed on the update before if that was played, and one that is passed
-- over where she could not be armed with it.
local function choose(self, wants, inputs, situation)
	local was_played = played.updates ~= self.played
	self.played = played.updates
	if was_played and self.pressed_next then
		self.chosen, self.asked = after(self.chosen), nil
	end
	self.pressed_next = inputs.item_select.pressed

	self.let_go = if inputs.attack.held then 0 else self.let_go + 1
	-- The scope, or a Power Bomb used in the ball, is what she is armed with for as long as it is held, and the choice is back after.
	local borrowed = inputs.xray.held or (inputs.ready.held and situation.form == "crawling") or situation.state == "xray"
	local free = not borrowed and not self.borrowed and not situation.in_anothers_hands
	self.borrowed = borrowed

	local armed = situation.in_hand
	if inputs.attack.held and not inputs.ready.held and armed == "power_bombs" and free then
		-- The beam charged with the Power Bombs chosen lets its special attack loose by itself: not without ARM.
		wants[CHOOSE.power_bombs] = PRESSED
		self.asked = nil
	elseif armed == self.chosen or not free or self.let_go < LET_GO then
		self.asked = nil
	else
		if was_played and self.asked == self.chosen then
			self.chosen = after(self.chosen)
		end
		wants[CHOOSE[self.chosen]] = PRESSED
		self.asked = self.chosen
	end
end

function Redux.step(self, inputs, situation)
	if self.chosen == nil then
		self.chosen, self.let_go = ROUND[1], LET_GO
	end
	local wants = {
		up = inputs.up,
		down = inputs.down,
		left = inputs.left,
		right = inputs.right,
		jump = inputs.jump,
		run = inputs.run,
		use_xray = inputs.xray,
	} :: any

	if not inputs.ready.held then
		wants.attack = inputs.attack
	elseif situation.form == "crawling" then
		wants.use_power_bomb = inputs.attack
	elseif self.chosen == "power_bombs" then
		-- They have no shot as she stands: the beam charges on, and once it is full its special attack is let loose.
		wants.attack = inputs.attack
		wants.special_attack = inputs.attack
	else
		wants.use_in_hand = inputs.attack
	end
	choose(self, wants, inputs, situation)
	if inputs.aim.held then
		keep_angle(wants, inputs, situation)
	end
	return wants
end

return Redux
