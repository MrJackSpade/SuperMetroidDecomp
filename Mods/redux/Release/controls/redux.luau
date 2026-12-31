--!strict
-- What the REDUX scheme's inputs mean: the cartridge's, but for AIM, which keeps the angle she has while it is held and has taps
-- of down and up step it ($B8:A000), and ARM, which arms her with the chosen item while it is held, or the Power Bombs in the ball. Let
-- go, she is armed with the beam alone. The next item goes round the Missiles, the Super Missiles and the Grapple Beam, passing over
-- the Power Bombs ($90:C4C7), and held with a full charge lets the beam's special attack loose ($90:CCC0). An item she has none of is
-- found out by asking for it, and gives way to the next. Item cancel's button looks through the X-ray scope while it is held ($88:8737),
-- and with down held is item cancel's too, as the quick morph asks for.
local played = require("controls/played.luau")

local Redux = {}

-- What the next item goes round, and the intent that arms her with each.
local ROUND = { "missiles", "super_missiles", "grapple_beam" }
local CHOOSE = { missiles = "choose_missile", super_missiles = "choose_super_missile", grapple_beam = "choose_grapple" }

-- How many updates the shot has been let go for before ARM has an item out: the beam's charge is fired on the first, and an item
-- taken sooner forgets it.
local LET_GO = 2

local HELD = { held = true, pressed = false }
local PRESSED = { held = true, pressed = true }
-- As an item is asked for: held, it would be part of what is held together, as for a crystal flash or shaking a Beetom off.
local TAPPED = { held = false, pressed = true }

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
-- walks aiming straight up. Down with the X-ray button is held on beside the angle, for the quick morph to find; only pressed does
-- it crouch her.
local function aims(wants, angle: string, in_air: boolean, walks: boolean, passed: string?)
	wants.up, wants.down = false, if wants.item_cancel.held then HELD else false
	if angle == "diagonal_down" then
		wants.angle_down = HELD
	elseif angle == "down" then
		wants.down = HELD
	elseif angle == "up" and in_air then
		wants.up, wants.down = HELD, false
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
	elseif state == "shinespark" then
		-- Winding up she has no angle to keep: AIM launches her diagonally, as the cartridge's angle-up button does.
		wants.angle_up = HELD
	end
end

-- The next of the round that she has collected, whatever she has left of it, as Redux's next item goes ($90:C52D); with none, the same.
local function after(item: string, owns: { [string]: boolean }): string
	local at = table.find(ROUND, item) :: number
	for step = 1, #ROUND do
		local next = ROUND[(at + step - 1) % #ROUND + 1]
		if owns[next] then
			return next
		end
	end
	return item
end

-- Arms her with the chosen item while ARM is held, and puts it away after. What is armed is known an update after it is asked for.
-- One she has collected and has none left of is armed all the same, and the shot fires nothing ($90:C4FD, $90:BF20).
local function arm(self: any, wants: any, inputs, situation)
	local was_played = played.updates ~= self.played
	self.played = played.updates
	local armed, shot = situation.in_hand, inputs.attack
	local in_ball = situation.form == "crawling"
	local free = situation.state ~= "xray" and not situation.in_anothers_hands
	-- The scope and the Power Bombs in the ball are out only for as long as their buttons are held, and what was armed is back after.
	local scoped = armed == "xray_scope" and (inputs.xray.held or self.looked)
	self.looked = inputs.xray.held
	-- Whether what is armed stays so by itself, with nothing of the update before to come back.
	local settled = was_played and self.quiet and free and not scoped

	-- What was asked for is ARM's though the scope or another has her by now.
	if was_played and self.asked ~= nil and armed == self.asked then
		self.out = armed
	end
	if settled then
		if armed ~= self.out then
			self.out = ""
			if CHOOSE[armed] and not self.puts_away then
				-- An item tapped on the HUD is the one chosen, and stays armed.
				self.chosen = armed
			end
		end
		if armed == self.out then
			self.puts_away = false
		end
	end
	self.asked = nil

	-- Pressed while the game is paused, the button is the pause screen's.
	if was_played and self.pressed_next and free then
		self.chosen = after(self.chosen, situation.owns)
		self.puts_away = self.puts_away or (armed ~= "" and armed ~= self.out)
	end
	self.pressed_next = inputs.item_select.pressed

	-- A shot pressed without ARM is the beam's until it is let go, and so is its charge.
	if shot.held then
		self.let_go = 0
		if not inputs.ready.held then
			self.beams = true
		elseif shot.pressed then
			self.beams = false
		end
	elseif was_played then
		self.let_go += 1
	end
	local ready = inputs.ready.held and not (self.beams and self.let_go < LET_GO)

	local borrows = scoped or (ready and in_ball)
	wants.ready_ammunition = ready and in_ball
	self.quiet = free and not borrows
	-- The grapple's line is let go of with the shot, and not with ARM or the next item ($90:DD3D).
	local line = armed == "grapple_beam" and shot.held and not shot.pressed

	local spent = ready and not in_ball and situation.owns[self.chosen] == true and not situation.may_take[self.chosen]
	if settled and not borrows and not spent and armed ~= self.chosen and ready and (shot.pressed or not shot.held) then
		wants[CHOOSE[self.chosen]] = TAPPED
		self.asked = self.chosen
	elseif armed ~= "" and armed == self.out then
		-- Put away on the first update after a door or a pause too, which a shot pressed as it ended is fired on.
		wants.item_cancel.pressed = free and not borrows and not line and not inputs.ready.held
	elseif settled and not borrows and not line and armed ~= "" and self.puts_away and self.let_go >= LET_GO then
		wants.item_cancel.pressed = true
	end
	-- So is one pressed with ARM that finds the item not armed.
	if shot.held and not in_ball and not spent and armed ~= self.chosen and self.asked == nil then
		self.beams = true
	end
	if shot.held then
		wants.special_attack = inputs.item_select
	end
	if spent then
		wants.use_in_hand = false
	end
	-- An item is back for an update after the scope, though ARM is not held: the shot is the beam's all the same, and one pressed
	-- as the scope is looked through is not kept for then.
	if self.out ~= "" and not inputs.ready.held and not line then
		wants.attack, wants.use_in_hand = { held = shot.held, pressed = shot.pressed and situation.state ~= "xray" }, false
	end
end

-- The HUD shows the item the next item chose, armed or not and whatever she has left of it, once she has collected it, as Redux's does
-- ($80:9C56), and sounds as that changes.
function Redux.shown(self): string?
	return self.shows
end

function Redux.step(self, inputs, situation)
	if self.chosen == nil then
		self.chosen, self.let_go, self.out, self.puts_away = ROUND[1], LET_GO, "", true
	end

	-- Item cancel is asked for where the quick morph is there to take it. An open scope is aimed with down, and stays the scope's.
	local cancels = inputs.xray.held
		and inputs.down.held
		and situation.state ~= "xray"
		and situation.may_crawl
		and option("physics")
		and not option("classic_moves")
	local wants = {
		up = inputs.up,
		down = inputs.down,
		left = inputs.left,
		right = inputs.right,
		jump = inputs.jump,
		run = inputs.run,
		use_in_hand = inputs.attack,
		item_cancel = { held = cancels, pressed = false },
		use_xray = inputs.xray,
	} :: any
	arm(self, wants, inputs, situation)
	self.shows = if situation.owns[self.chosen] then self.chosen else ""
	if inputs.aim.held then
		keep_angle(wants, inputs, situation)
	end
	return wants
end

return Redux
