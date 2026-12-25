--!strict
-- What enemies of one kind know of each other.
local Pack = {}

-- How far off, in pixels, another still hunts along with it.
local NEAR = 256

-- Which of its kind near it this one is, from nought, and how many they are.
function Pack.place(self)
	local x, y = self:position()
	local place, count, before = 0, 0, true
	for _, other in self:room():enemies() do
		if other == self then
			before = false
			count += 1
		elseif other:data_file() == self:data_file() and not other:is_dead() then
			local at_x, at_y = other:position()
			if math.abs(at_x - x) < NEAR and math.abs(at_y - y) < NEAR then
				count += 1
				if before then
					place += 1
				end
			end
		end
	end
	return place, count
end

-- The side of Samus this one goes for, -1 left and 1 right: turn about among its kind, and none for one alone.
function Pack.side(self)
	local place, count = Pack.place(self)
	return if count < 2 then 0 elseif place % 2 == 0 then -1 else 1
end

-- Whether another of its kind within a reach of it is doing one of some things.
function Pack.another_is(self, reach, ...)
	local x = self:position()
	for _, other in self:room():enemies() do
		if other ~= self and other:data_file() == self:data_file() and not other:is_dead() then
			local at = other:position()
			if math.abs(at - x) < reach and table.find({ ... }, other:doing()) then
				return true
			end
		end
	end
	return false
end

return Pack
