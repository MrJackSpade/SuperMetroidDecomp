--!strict
-- Let go of a grapple swing, she flies in the spin she would take up, and goes on spinning ($9B:CB97, poses 19 and 1A).
local Flight = {}

function Flight.enter(self, samus)
	self:base_enter(samus)
	self.spin = if option("classic_moves") then nil else samus:spin_look()
	self.redux = not option("classic_moves")
end

-- Her spin, and the jump it straightens into, shoot from the flight's third update: Redux's lists of a spin's poses take a shot
-- pressed first, straightening her as it fires ($B8:AC4E, pose 13), once the swing's pose is no longer hers.
function Flight.can_attack(self)
	if self.redux and self:updates() > 2 then
		return true
	end
	return self:base_can_attack()
end

function Flight.flight_form(self, samus)
	return if self.spin then samus:form_or("spinning") else self:base_flight_form(samus)
end

-- The spin straightens out into a jump as Redux's lists of a spin's poses have it ($B8:AC4E, $B8:AC98), aiming as the pose it takes: a
-- shot pressed first, level; facing right, up with an angle aiming up and down with an angle diagonally down, before the way she faces
-- held with jump, which keeps her spinning; then up aiming up, an angle diagonally up, down down. She flies on as a jump in that pose,
-- aiming as a jump's lists have it from the next update (redux_samus.luau).
function Flight.asked(self, samus)
	-- Its list is first read on the flight's third update, once the spin's pose is hers.
	if self.spin and self:updates() >= 2 then
		local angle = samus:holds("angle_up") or samus:holds("angle_down")
		local up, down = samus:holds("up"), samus:holds("down")
		local spins = samus:holds(samus:facing()) and samus:holds("jump")
		local aim = nil
		if samus:pressed("attack") then
			aim = "forward"
		elseif samus:facing() == "right" and angle and (up or down) then
			aim = if up then "up" else "diagonal_down"
		elseif not spins and (angle or up or down) then
			aim = if up then "up" elseif angle then "diagonal_up" else "down"
		end
		if aim then
			self.spin = nil
			samus:set_aim(aim)
			return self
		end
	end
	return self:base_asked(samus)
end

function Flight.released(self, samus)
	return if self.spin then samus:make_spin_jumping_state_with_start("respin") else self:base_released(samus)
end

function Flight.look(self)
	return if self.spin and self:updates() > 1 then self.spin else self:base_look()
end

return Flight
