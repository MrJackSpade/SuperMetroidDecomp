--!strict
-- A Puyo takes the hop that comes down on Samus, and several of them come at her from both sides.
local samus = require("code/samus.luau")
local pack = require("code/pack.luau")

local Puyo = {}

-- How far each of its ordinary hops goes across, and about how many updates one lasts.
local HOPS, LASTS = { small = 34, big = 43, long = 68 }, 36
-- How far to its own side of her each of several aims, and how near she is for it.
local ASIDE, NEAR = 20, 96

function Puyo.begin_hop(self)
	if HOPS[self:next()] == nil then
		-- After a wall it does as it always did.
		self:base_begin_hop()
		return
	end
	local x = self:position()
	local target = samus.across_in(self:room():player(), LASTS)
	if self:player_within_across(NEAR) then
		target += pack.side(self) * ASIDE
	end
	local best, wanted = math.huge, "small"
	for hop, reach in HOPS do
		local off = math.abs(math.abs(target - x) - reach)
		if off < best then
			best, wanted = off, hop
		end
	end
	local turn_back, reach = self:turn_back(), self:big_hop_distance()
	-- The game draws a hop by chance, a long one only with her near; it draws until it has the one wanted.
	self:set_big_hop_distance(if wanted == "long" then 100000 else 0)
	repeat
		self:base_begin_hop()
	until self:hop() == wanted
	self:set_big_hop_distance(reach)
	self:set_facing(turn_back or (if target < x then "left" else "right"))
end

return Puyo
