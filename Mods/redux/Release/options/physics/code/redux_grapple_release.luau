--!strict
-- Let go of a grapple swing, she flies in the spin she would take up, and goes on spinning ($9B:CB97, poses 19 and 1A).
local Flight = {}

function Flight.enter(self, samus)
	self:base_enter(samus)
	self.spin = if option("classic_moves") then nil else samus:spin_look()
end

function Flight.flight_form(self, samus)
	return if self.spin then samus:form_or("spinning") else self:base_flight_form(samus)
end

function Flight.released(self, samus)
	return if self.spin then samus:make_spin_jumping_state_with_start("respin") else self:base_released(samus)
end

function Flight.look(self)
	return if self.spin and self:updates() > 1 then self.spin else self:base_look()
end

return Flight
