--!strict
-- A Skree or a Metaree dives where Samus is going, and those that hang together go one after another.
local samus = require("code/samus.luau")
local pack = require("code/pack.luau")

local Diver = {}

-- About how fast it dives, and how near another that dives holds it back.
local DIVES, NEAR = 6, 96

function Diver.target(self)
	return samus.place_in(self:room():player(), math.max(0, self:player_down()) / DIVES)
end

function Diver.behave(self)
	if self:doing() == "hanging" and pack.another_is(self, NEAR, "winding_up", "diving") then
		return
	end
	self:base_behave()
end

return Diver
