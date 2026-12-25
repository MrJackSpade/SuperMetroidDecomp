--!strict
-- What each of these enemies reckons of Samus.
local Samus = {}

-- The furthest ahead of her, in pixels, anything aims across and up or down: she can always turn back.
local FURTHEST_LEAD, FURTHEST_DOWN = 72, 40

-- Where she will be across, going on as she goes now for so many updates; further ahead than most aim for what cannot turn after her.
function Samus.across_in(player, updates, furthest)
	local x = player:position()
	local speed = player:speed()
	local most = furthest or FURTHEST_LEAD
	return x + math.clamp(speed * updates, -most, most)
end

-- Where she will be up or down, going on as she goes now for so many updates.
function Samus.down_in(player, updates)
	local _, y = player:position()
	local _, speed = player:speed()
	if player:is_on_ground() then
		return y
	end
	return y + math.clamp(speed * updates, -FURTHEST_DOWN, FURTHEST_DOWN)
end

-- Where she will be, by whole pixels, for what aims at a place.
function Samus.place_in(player, updates)
	return math.round(Samus.across_in(player, updates)), math.round(Samus.down_in(player, updates))
end

-- How far she is from an enemy.
function Samus.distance(self)
	local across, down = self:player_across(), self:player_down()
	return math.sqrt(across * across + down * down)
end

-- The speeds across and down that take a thing from where an enemy is to where she will be as it gets there.
function Samus.velocity_to(self, speed)
	local x, y = self:position()
	local her_x, her_y = Samus.place_in(self:room():player(), Samus.distance(self) / speed)
	local across, down = her_x - x, her_y - y
	local away = math.max(1, math.sqrt(across * across + down * down))
	return across / away * speed, down / away * speed
end

return Samus
