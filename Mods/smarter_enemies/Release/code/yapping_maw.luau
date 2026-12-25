--!strict
-- A Yapping Maw sees Samus from further off, darts out at where she will be twice as fast, and reaches further.
local samus = require("code/samus.luau")

local YappingMaw = {}

-- How much further off it strikes from for its own distance, and how far its neck reaches, in pixels: the game's own reaches 64.
local FURTHER, REACHES = 1.6, 92
-- About how many updates its mouth takes to get there.
local TAKES = 14

function YappingMaw.target(self)
	return samus.place_in(self:room():player(), TAKES)
end

function YappingMaw.activation_distance(self)
	return math.floor(self:base_activation_distance() * FURTHER)
end

function YappingMaw.behave(self)
	local before = self:doing()
	local distance = self:measure()
	self:base_behave()
	local doing = self:doing()
	if before == "watching" and doing == "begin_strike" then
		self:set_reach(math.min(distance, REACHES))
	elseif before == "striking" and doing == "striking" and not self:drawing_back() then
		-- A second step of its dart in the same turn.
		self:strike()
		self:show_neck()
	end
end

return YappingMaw
