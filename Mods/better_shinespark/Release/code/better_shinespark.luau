--!strict
-- Her shinespark, by the options that change how it plays: Hold to Aim and Slope Running, each of which names this file for it.
local Spark = {}

-- The updates the shinespark's glow lasts, begun again on each update she waits.
local GLOW_UPDATES = 60

-- A diagonal aim outlasts one of its two directions let go by this many updates: no hand lets go of both and of the jump at once.
local DIAGONAL_KEPT_UPDATES = 6

-- The aim as a cue, each update she waits, by which a look knows the way she is aimed: across, then down.
local CUES: { [number]: { [number]: string } } = {
	[-1] = { [-1] = "spark_aimed_up_left", [0] = "spark_aimed_left" },
	[0] = { [-1] = "spark_aimed_up" },
	[1] = { [-1] = "spark_aimed_up_right", [0] = "spark_aimed_right" },
}

local function angle_held(samus): boolean
	return samus:holds("angle_up") or samus:holds("aim_up")
end

-- Aims her by the directions held, behind her too; with none held she stays as she was last aimed.
local function aim(self, samus)
	local forward = if samus:facing() == "right" then 1 else -1
	local across = (if samus:holds("right") then 1 else 0) - (if samus:holds("left") then 1 else 0)
	local angled = angle_held(samus)
	if across == 0 and angled then
		across = forward
	end
	local up = angled or samus:holds("up")

	if across ~= 0 and up then
		self.diagonal_kept = DIAGONAL_KEPT_UPDATES
	elseif (across ~= 0 or up) and self.diagonal_kept > 1 and (across == 0 or across == self.aim_across) then
		self.diagonal_kept -= 1
		return
	else
		-- With both let go too: the next way held is a fresh aim.
		self.diagonal_kept = 0
	end
	if across == 0 and not up then
		return
	end

	if across == -forward then
		samus:set_facing(if across > 0 then "right" else "left")
	end
	self.aim_across, self.aim_down, self.aimed = across, if up then -1 else 0, true
end

-- Whether she lets the shinespark go unlaunched: down pressed afresh, and not rolled past from one way to another.
local function called_off(samus): boolean
	return samus:pressed("down") and not (samus:holds("left") or samus:holds("right") or samus:holds("up") or angle_held(samus))
end

-- Lets her go from where she hangs, at rest, with none of the boost, the speed and the glow the windup gave her.
local function call_off(samus)
	samus:end_boost()
	samus:lose_momentum()
	samus:come_to_rest()
	samus:set_spark_glow(0)
	samus:set_spark_glow_counts(false)
	samus:set_shine_glow_place(0)
	samus:change_state(samus:state_at_rest())
end

function Spark.enter(self, samus)
	self.aim_across, self.aim_down, self.aimed, self.diagonal_kept = 0, -1, false, 0
	self:base_enter(samus)
end

-- With Hold to Aim she hangs where it wound up for as long as the jump is held, aimed by the directions, glowing and out of harm.
-- Letting the jump go launches her; with nothing aimed yet she goes straight up once the windup's own time is out. Down by itself
-- calls it off.
function Spark.wind_up(self, samus)
	if not option("hold_to_aim") then
		return self:base_wind_up(samus)
	end

	-- The momentum of her run is let go of on the first update that launches nothing, as in any windup.
	if self:momentum_to_let_go() then
		self:set_momentum_to_let_go(false)
		samus:end_boost()
	end
	self:set_sends_echoes_off(true)

	if samus:holds("jump") then
		if called_off(samus) then
			return call_off(samus)
		end
		self:set_left(math.max(self:left() - 1, 1))
		aim(self, samus)
	else
		self:set_left(math.max(self:left() - 1, 0))
		if self.aimed or self:left() == 0 then
			return self:launch(samus, self.aim_across, self.aim_down)
		end
	end

	samus:keep_spark_glow(GLOW_UPDATES)
	samus:hold_invincible_an_update()
	local x, y = samus:position()
	samus:room():shows(CUES[self.aim_across][self.aim_down], x, y)
end

-- Waiting, she is shown as she will fly. Not yet aimed she is shown as in any windup, and so aimed straight up, where she then goes.
function Spark.look(self): string
	if not self.aimed or not self:is_winding_up() or self.aim_across == 0 then
		return self:base_look()
	end
	return if self.aim_down == 0 then "shinespark_horizontal" else "shinespark_diagonal"
end

-- With Slope Running a flight across that a slope lifts her onto, the way it flies held, turns into a run at full boost, two pixels
-- up, her body an attack of the boost's.
function Spark.lifted_onto_slope(self, samus)
	if not option("slope_running") or not samus:holds(if self:across() > 0 then "right" else "left") then
		return self:base_lifted_onto_slope(samus)
	end
	samus:be_given_dash(9 + samus:dash_speed() % 1)
	samus:set_has_momentum(true)
	samus:begin_stage(samus:full_boost_stage())
	samus:set_velocity((samus:velocity()), 0)
	samus:move_down_by(-2)
	samus:strike("speed_boost")
	return samus:make_running_state()
end

return Spark
