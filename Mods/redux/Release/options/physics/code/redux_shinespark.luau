--!strict
-- A shinespark as Redux has it, which Classic Shinespark gives back to the cartridge.
local Spark = {}

local function redux(): boolean
	return not option("classic_shinespark")
end

-- The windup launches her as she holds, the first of these (poses C7 and C8): the way behind her pressed afresh turns her and
-- launches her across that way; up with the jump, straight up; the angle-up action, diagonally the way she faces; and the way she
-- faces, across. The last two want no jump.
function Spark.launch_as_held(self, samus, input, forward)
	if not redux() then
		return self:base_launch_as_held(samus, input, forward)
	end
	local ahead, behind = "right", "left"
	if forward < 0 then
		ahead, behind = behind, ahead
	end
	if samus:pressed(behind) then
		samus:set_facing(behind)
		self:launch(samus, -forward, 0)
	elseif samus:holds("up") and samus:holds("jump") then
		self:launch(samus, 0, -1)
	elseif samus:holds("angle_up") or samus:holds("aim_up") then
		self:launch(samus, forward, -1)
	elseif samus:holds(ahead) then
		self:launch(samus, forward, 0)
	else
		return false
	end
	return true
end

-- Lifted onto a slope with the way it flies held, it turns into a run at full boost ($94:B1F0): a dash of nine pixels, her body an
-- attack of the boost's, on her feet and at rest up and down, and two pixels up. Put in the run by no input of hers, she is then tried a pixel ahead, the slopes taking
-- their share of it and none of it climbing them, and where that is stopped she stops at the wall instead ($91:EADE, $94:971E). The
-- run's body is hers outright, as the cartridge sets the run's pose with no feeling for room.
function Spark.lifted_onto_slope(self, samus)
	if not redux() or not samus:holds(if self:across() > 0 then "right" else "left") then
		return nil
	end
	samus:be_given_dash(9 + samus:dash_speed() % 1)
	samus:set_has_momentum(true)
	samus:begin_stage(samus:full_boost_stage())
	samus:set_speed((samus:speed()), 0)
	samus:set_course("at_rest")
	samus:move_down_by(-2)
	samus:strike("speed_boost")
	samus:take_form_outright(samus:form_or("standing"), false, true)
	local _, y = samus:position()
	local stopped = samus:move_across_by(if self:across() > 0 then 1 else -1)
	local x = samus:position()
	samus:set_position(x, y)
	if stopped then
		return samus:make_wall_stopped_state()
	end
	return samus:make_running_state()
end

-- It costs her nothing ($90:D0CE).
function Spark.pay_for_flight(self, samus)
	if not redux() or option("classic_booster") then
		self:base_pay_for_flight(samus)
	end
end

-- Its crash draws the echoes in from the first update they would circle on ($90:D396).
function Spark.circle_echoes(self, samus)
	if redux() then
		self:set_crash("contracting")
	else
		self:base_circle_echoes(samus)
	end
end

-- Each update of the echoes going out, round and in puts the damage boost's count at one ($90:D34C).
function Spark.step_crash(self, samus)
	if not option("classic_moves") and self:crash() ~= "holding" then
		samus.lifts = 1
	end
	return self:base_step_crash(samus)
end

return Spark
