--!strict
-- A Skree or a Metaree lets go from as far to the side as it can reach Samus at 35 degrees, and dives in a straight line at where
-- she will be. Those that hang together go one after another.
local samus = require("code/samus.luau")
local pack = require("code/pack.luau")

local Diver = {}

-- About how fast it dives, and how near another that dives holds it back.
local DIVES, NEAR = 6, 96
-- How far across it goes at most for each pixel it falls: 35 degrees. And how far to the side it sees her at most.
local SLANT, SIGHT = math.tan(math.rad(35)), 176
-- How many updates it winds up for before it dives.
local WINDS_UP = 25

function Diver.on_enter_room(self)
	self:base_on_enter_room()
	self.slope = nil
end

-- What the game measures her distance by: right beneath it once it can reach her, and too far off until then.
function Diver.target(self)
	local player = self:room():player()
	local x, y = self:position()
	local her_x, her_y = player:position()
	if self:doing() ~= "hanging" then
		return her_x, her_y
	end
	local down = her_y - y
	local away = math.abs(samus.across_in(player, WINDS_UP + math.max(0, down) / DIVES) - x)
	if down > 0 and away <= math.min(down * SLANT, SIGHT) and self:has_clear_line_to_player() then
		return math.floor(x), her_y
	end
	return math.floor(x) + 10000, her_y
end

function Diver.behave(self)
	if self:doing() == "hanging" and pack.another_is(self, NEAR, "winding_up", "diving") then
		return
	end
	self:base_behave()
end

function Diver.dive(self)
	local x, y = self:position()
	local falls = self:dive_step()
	if self.slope == nil then
		-- The line it takes, chosen as it lets go.
		local player = self:room():player()
		local _, her_y = player:position()
		local down = math.max(1, her_y - y)
		self.slope = math.clamp((samus.across_in(player, down / falls) - x) / down, -SLANT, SLANT)
	end
	self:base_dive()
	if self:doing() == "diving" then
		local _, now = self:position()
		self:set_position(x, now)
		-- A wall beside it stops it going across, and it falls on.
		self:move_across(self.slope * falls)
	end
end

return Diver
