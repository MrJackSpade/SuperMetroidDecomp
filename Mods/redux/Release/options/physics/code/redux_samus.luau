--!strict
-- What Samus does Redux's way under its Physics (code/main.asm of the patch), but for what an option of the Classic ones gives
-- back to the cartridge.
local Samus = {}

-- Redux's moves, which Classic Moves gives back.
local function moves(): boolean
	return not option("classic_moves")
end

local function opposite(facing: string): string
	return if facing == "left" then "right" else "left"
end

local function named(state: any): string?
	return state and state:name()
end

-- Whether AIM aims her up: the aim-up intent, or both angles, as the scheme holds AIM aimed up on the ground.
local function aims_up(self): boolean
	return self:holds("aim_up") or (self:holds("angle_up") and self:holds("angle_down"))
end

-- Crouched, she is carried off backward in a damage boost while the player asks for the backflip (pose 85); a fresh press of
-- jump in any fall, or in a jump aiming level, spins her on the path she was on, before anything else her input asks ($91:FC99);
-- and one in a run aiming up or diagonally, with an angle held, as Redux's AIM holds one, jumps her as she aims, as from standing,
-- where the cartridge spins her (Redux's list of poses, $B8:A57C, $B8:A5D2, $B8:A628).
function Samus.choose_own_state(self, current)
	if moves() then
		local doing = named(current)
		if doing == "CrouchingState" and self:holds("backflip") and not self:holds_own_movement() then
			return self:make_damage_boost_state(opposite(self:facing()), 0)
		end
		if doing == "RunningState" and self:jump_pressed() and self:aim() ~= "forward"
			and (self:holds("angle_up") or self:holds("angle_down")) then
			return self:make_jumping_state()
		end
		-- Aimed diagonally down, a fall's list takes the jump after every way, aim and the shot ($B8:B0A2 for $6F, $B8:B214 for $70),
		-- and a jump held as well as pressed.
		if doing == "FallingState" and self:aim() == "diagonal_down" then
			local busy = self:holds("left") or self:holds("right") or self:holds("up") or self:holds("down")
				or self:holds("angle_up") or self:holds("angle_down") or self:holds("attack")
			if not busy and (self:jump_pressed() or self:holds("jump")) then
				return self:make_spin_jumping_state_with_start("respin")
			end
		elseif self:jump_pressed() and (doing == "FallingState" or (doing == "JumpingState" and self:aim() == "forward")) then
			return self:make_spin_jumping_state_with_start("respin")
		end
		-- Standing, stopped at a wall or landing, aimed diagonally, up held stands her aiming up before the way she faces runs
		-- her: Redux's lists for those poses ($B8:A25E for $05, $CF and $E2, $B8:A2C0 for $07, $D1 and $E4) hold no run with up,
		-- and the way behind still turns her.
		local aim = self:aim()
		if (doing == "StandingState" or doing == "WallStoppedState") and (aim == "diagonal_up" or aim == "diagonal_down")
			and self:holds("up") and self:holds(self:facing()) and not self:holds(opposite(self:facing()))
			and not self:holds("angle_up") and not self:jump_pressed() then
			self:set_aim("up")
			return if doing == "StandingState" then current else self:make_standing_state()
		end
		-- Stopped at a wall, a fresh press of down with no angle held crouches her, before the way she faces with down runs her aimed
		-- down: Redux's lists of those poses take it first ($B8:A4C4 for $8A, and $89's), where the cartridge's run her aimed.
		if doing == "WallStoppedState" and self:pressed("down") and not self:jump_pressed()
			and not self:holds("angle_up") and not self:holds("angle_down") then
			self:set_aim("forward")
			return self:crouch()
		end
		-- Stopped at a wall aimed diagonally, the way she faces with AIM (which the scheme holds as the angle it keeps) runs her aimed
		-- so: Redux's lists of those poses ($B8:A25E, $B8:A2C0, $B8:A316, $B8:A46E) take it before the angle's stand, where the
		-- cartridge's stand her.
		if doing == "WallStoppedState" and (self:holds("angle_up") or self:holds("angle_down"))
			and self:holds(self:facing()) and not self:holds(opposite(self:facing())) and not self:jump_pressed()
			and not self:pressed("down") then
			self:set_aim(if self:holds("angle_down") then "diagonal_down" else "diagonal_up")
			return self:make_running_state()
		end
		-- Crouched aiming diagonally, the way she faces with AIM (which the scheme holds as the angle it keeps) stands her aiming so:
		-- Redux's lists of those poses ($B8:ADFE for $71, $B8:AE36 for $73, $B8:AED8 for $72, $B8:AF10 for $74) take it after a fresh
		-- up, the way behind, the jump and a fresh down, and before the plain stand, where the cartridge's stand her aiming level.
		if doing == "CrouchingState" and (aim == "diagonal_up" or aim == "diagonal_down")
			and (self:holds("angle_up") or self:holds("angle_down")) and self:holds(self:facing())
			and not self:holds(opposite(self:facing())) and not self:pressed("up") and not self:pressed("down")
			and not self:jump_pressed() then
			return self:make_standing_state()
		end
		-- Standing aiming up with AIM held, the way she faces runs her aiming up: Redux's list for that pose ($B8:A208) takes it before
		-- keeping her stand, where the cartridge's keeps her standing.
		if doing == "StandingState" and aim == "up" and aims_up(self) and self:holds(self:facing())
			and not self:holds(opposite(self:facing())) and not self:jump_pressed() and not self:pressed("down") then
			return self:make_running_state()
		end
		-- So aimed, the way she faces held with neither AIM (which the scheme holds as the angle it keeps), up, nor a fresh press
		-- runs her plainly, aiming level: those
		-- lists ($B8:A25E, $B8:A2C0, $B8:A316, $B8:A46E, which the landings aimed diagonally share) aim a run only with AIM
		-- held, and the plain run's list then aims her as the way held asks, on the update after.
		if (doing == "StandingState" or doing == "WallStoppedState") and (aim == "diagonal_up" or aim == "diagonal_down")
			and self:holds(self:facing()) and not self:holds(opposite(self:facing())) and not self:holds("angle_up")
			and not self:holds("angle_down") and not self:holds("up") and not self:jump_pressed() and not self:pressed("down") then
			self:set_aim("forward")
			return self:make_running_state()
		end
		-- Stopped at a wall aimed diagonally, input those lists hold nothing for drops her to the plain wall stop, aiming level:
		-- Redux's reader takes a list that finds nothing as nothing held ($91:81DE), which takes the pose's own at rest ($91:82D9:
		-- $89, $8A), where the cartridge's keeps the pose.
		if doing == "WallStoppedState" and (aim == "diagonal_up" or aim == "diagonal_down") and not self:jump_pressed()
			and not self:pressed("down") and not self:holds("up") and not self:holds("angle_up") and not self:holds("angle_down")
			and not self:holds("left") and not self:holds("right") then
			self:set_aim("forward")
			return current
		end
	end
	return self:base_choose_own_state(current)
end

-- Running with the aim up held, she aims straight up: Redux's runs aiming up ($0D, $0E, $B8:A57C) keep the angle AIM holds, where the
-- cartridge's run aims only diagonally.
function Samus.aim_from_input(self)
	if moves() and named(self:state()) == "RunningState" and self:intent() ~= 0 and aims_up(self) then
		self:set_aim("up")
		return
	end
	-- Up with the angle aims straight up in a fall, whatever way is held, as Redux's lists of a fall's poses take it before a way
	-- with up ($B8:B13C); and in a jump aiming straight up ($B8:AA5C), or aiming diagonally up with up pressed afresh ($B8:AB02),
	-- where up only held keeps the diagonal. A flight off the grapple shown as a jump is in a jump's poses, and aims so.
	local state = named(self:state())
	local aim = self:aim()
	-- Running aimed diagonally down, the crouch a fresh press of down makes with AIM keeps that aim: Redux's lists of those runs take
	-- it to the crouch aiming so ($F5, $F6 from $11, $12), where the cartridge's crouch her level.
	if moves() and state == "RunningState" and aim == "diagonal_down" and self:pressed("down") and self:holds("angle_down") then
		return
	end
	local aims = state == "FallingState"
		or ((state == "JumpingState" or state == "GrappleReleasedState") and (aim == "up" or (aim == "diagonal_up" and self:pressed("up"))))
	if moves() and aims and self:holds("angle_up") and self:holds("up") then
		self:set_aim("up")
		return
	end
	self:base_aim_from_input()
end

-- The jump an aimed run with an angle held makes (choose_own_state) begins in the run's aim, as Redux's lists of those runs give
-- the jump's first pose aimed as the run was ($55-$5A from $0D-$12), where the cartridge's spin her.
function Samus.first_jump_aim(self, from)
	if moves() and named(from) == "RunningState" and self:aim() ~= "forward"
		and (self:holds("angle_up") or self:holds("angle_down")) then
		return self:aim()
	end
	return self:base_first_jump_aim(from)
end

-- Whether her input takes her into a damage boost on this update, which lifts her as it begins.
function Samus.entering(self, from, to, unasked)
	self.boosted = named(to) == "DamageBoostState" and named(from) ~= "DamageBoostState"
	return self:base_entering(from, to, unasked)
end

-- A damage boost lifts her once the view has followed her, as Redux lifts her in the cartridge's earthquake handler, after its
-- scrolling ($A0:8687, $A0:FF00): six pixels on the update she goes into it, her way up or down turned down at the speed she had;
-- five on each of the next four, and three on each up to the 36th. The count begins again as she stands, and at one by a
-- shinespark's crash (redux_shinespark.luau).
function Samus.after_view(self)
	local begun = self.boosted
	self.boosted = false
	if moves() then
		if named(self:moved_as()) == "StandingState" then
			self.lifts = 0
		end
		if named(self:state()) == "DamageBoostState" then
			if begun then
				self:head_down()
				self:move_down_by(-6)
			else
				self.lifts = (self.lifts or 0) + 1
				local lift = if self.lifts <= 4 then 5 elseif self.lifts <= 36 then 3 else 0
				if lift > 0 then
					self:move_down_by(-lift)
				end
			end
		end
	end
	self:base_after_view()
end

-- A wall jump strikes from its first update, by what is switched on and the charge ($90:A734).
function Samus.strike_in_wall_jump(self)
	if not moves() or named(self:state()) ~= "WallJumpingState" then
		return self:base_strike_in_wall_jump()
	end
	self:set_wall_jump_screws(false)
	if self:can("screw_attack") then
		if self:strike("screw_attack") then
			self:set_wall_jump_screws(true)
		end
	elseif self:charge_reaches_spin() then
		self:strike("charged_spin")
	end
end

-- A block a bomb breaks goes by whether her body is an attack, as her movement left it ($84:CE83).
function Samus.body_breaks_bomb_block(_self, _power, active)
	return active
end

-- The speed booster's glow goes no further than the last of its four colourings ($91:DA89).
function Samus.speed_glow_shade(self)
	self:set_cycle_place(math.min(self:cycle_place(), 3))
	return self:base_speed_glow_shade()
end

-- The boost reached, its pace is its stage's.
function Samus.pace_as_boost_begins(self, _admitted, _waiting)
	return self:boost_stage()
end

-- A jump off the ground adds exactly half her dash, carried as any sum is ($90:9927).
function Samus.raised_by_dash(self, speed, off_wall)
	if off_wall then
		return self:base_raised_by_dash(speed, off_wall)
	end
	return speed + math.floor(self:dash_speed() * 65536 / 2) / 65536
end

-- A spin turning her ends neither her momentum nor her boost ($91:F66F).
function Samus.end_momentum_turning_in_spin(self)
	if option("classic_booster") then
		self:base_end_momentum_turning_in_spin()
	end
end

-- A bomb laid with her course neither up nor down, at rest or adrift, while the player asks for an instant one goes off on the next update
-- ($90:F750, $0B36 nought), and a Super Missile
-- fired straight down in the air sends her up at three pixels an update, the part of a pixel of her speed kept ($90:FAA0).
function Samus.fired(self, weapon, shots)
	if moves() then
		local course = self:course()
		if weapon == "bomb" and (course == "at_rest" or course == "adrift") and self:holds("instant_bomb") then
			for _, bomb in shots do
				bomb:ends_within(1)
			end
		elseif weapon == "super_missile" and not self:is_on_ground() and self:aim() == "down" then
			local _, down = self:velocity()
			self:rise(3 + math.abs(down) % 1)
		end
	end
	self:base_fired(weapon, shots)
end

-- An instant bomb does not throw her ($A0:F800).
function Samus.bomb_jump(self, x, y)
	if not (moves() and self:holds("instant_bomb")) then
		self:base_bomb_jump(x, y)
	end
end

-- Draygon lets her go in a damage boost, away from the way she faces ($90:E2E9).
function Samus.be_released(self)
	if option("classic_hits") then
		self:base_be_released()
	else
		self:change_state(self:make_damage_boost_state(opposite(self:facing()), 0))
	end
end

-- Her body attacking passes through an enemy solid only while frozen, whose freeze runs out as she does ($A0:FFD0); one landed on
-- from above stops her.
function Samus.passes_through(self, enemy, downward)
	if option("classic_hits") or downward or not enemy:is_frozen() or enemy:is_solid_when_not_frozen() then
		return false
	end
	if not (self:strikes("speed_boost") or self:strikes("shinespark") or self:strikes("screw_attack")) then
		return false
	end
	enemy:thaw()
	return true
end

return Samus
