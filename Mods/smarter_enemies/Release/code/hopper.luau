--!strict
-- A hopper takes the hop that comes down on Samus, and one on a ceiling waits until a hop or two will reach her.
local samus = require("code/samus.luau")

local Hopper = {}

-- How far a small hop and a big one go across, and how many updates they last.
local SMALL, BIG, LASTS = 90, 102, 32
-- How far to the side of one on a ceiling she may be as it hops: it comes toward her a hop at a time.
local BENEATH = 160
-- Above this, in pixels, only a big hop reaches her.
local HIGH = 20

function Hopper.behave(self)
	local doing = self:doing()
	local x = self:position()
	if doing == "choosing_hop" and self:on_ceiling() then
		if math.abs(samus.across_in(self:room():player(), LASTS / 2) - x) > BENEATH then
			return
		end
	end
	self:base_behave()
	if doing == "choosing_hop" then
		local away = math.abs(samus.across_in(self:room():player(), LASTS) - x)
		local high = if self:on_ceiling() then self:player_down() > 64 else self:player_down() < -HIGH
		self:set_big(high or away > (SMALL + BIG) / 2)
	end
end

return Hopper
