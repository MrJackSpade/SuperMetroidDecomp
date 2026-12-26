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

-- Crouched, she is carried off backward in a damage boost while the player asks for the backflip (pose 85); and a fresh press of
-- jump in any fall, or in a jump aiming level, spins her on the path she was on, before anything else her input asks ($91:FC99).
function Samus.choose_own_state(self, current)
	if moves() then
		local doing = named(current)
		if doing == "CrouchingState" and self:holds("backflip") and not self:holds_own_movement() then
			return self:make_damage_boost_state(opposite(self:facing()), 0)
		end
		if self:jump_pressed() and (doing == "FallingState" or (doing == "JumpingState" and self:aim() == "forward")) then
			return self:make_spin_jumping_state_with_start("respin")
		end
	end
	return self:base_choose_own_state(current)
end

-- Whether her input takes her into a damage boost on this update, which lifts her as it begins.
function Samus.entering(self, from, to, unasked)
	self.boosted = named(to) == "DamageBoostState" and named(from) ~= "DamageBoostState"
	return self:base_entering(from, to, unasked)
end

-- A damage boost lifts her once her update has moved her ($A0:FF00): six pixels on the update she goes into it, her way up or
-- down turned down at the speed she had; five on each of the next four, and three on each up to the 36th. The count begins again
-- as she stands, and at one by a shinespark's crash (redux_shinespark.luau).
function Samus.count_wall_jump(self)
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
	self:base_count_wall_jump()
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

-- A bomb laid on the ground while the player asks for an instant one goes off on the next update ($90:F750), and a Super Missile
-- fired straight down in the air sends her up at three pixels an update, the part of a pixel of her speed kept ($90:FAA0).
function Samus.fired(self, weapon, shots)
	if moves() then
		if weapon == "bomb" and self:is_on_ground() and self:holds("instant_bomb") then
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
