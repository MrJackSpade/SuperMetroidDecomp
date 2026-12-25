--!strict
-- A crawler (Zoomer, Zeela, Sova, Sciser, Zero, Viola) that has Samus on its floor turns to her and goes twice as fast, and one on a ceiling or a wall lets go as she comes beneath.
local samus = require("code/samus.luau")

local Crawler = {}

-- How far along its floor it sees her, how far above it she may be, and how near is near enough not to turn about for, in pixels.
local SIGHT, ABOVE, NEAR = 128, 48, 12
-- How far below a ceiling it drops on her, how nearly beneath it she must come, and how it falls, as the game's own does.
local DROPS_FROM, BENEATH, GRAVITY, FASTEST_FALL = 200, 10, 0.5, 4
-- How nearly beneath one on a wall: she stands beside the wall, and not under it.
local BENEATH_WALL = 20

function Crawler.on_enter_room(self)
	self:base_on_enter_room()
	self.falling = nil
end

local function sees_her_on_its_floor(self)
	local down = self:player_down()
	return self:player_within_across(SIGHT) and down >= -ABOVE and down <= 8 and self:has_clear_line_to_player()
end

-- Whether she will be beneath it as it comes down, on ground that it will land on too.
local function can_drop_on_her(self, beneath)
	local player = self:room():player()
	local down = self:player_down()
	if down < 24 or down > DROPS_FROM or not player:is_on_ground() then
		return false
	end
	local x = self:position()
	return math.abs(samus.across_in(player, down / FASTEST_FALL + 4) - x) <= beneath and self:has_clear_line_to_player()
end

function Crawler.behave(self)
	if self.falling then
		if self:move_down(self.falling) then
			self.falling = nil
			self:crawl_from("below", self:toward_player() == "left", false, true)
		else
			self.falling = math.min(self.falling + GRAVITY, FASTEST_FALL)
		end
		return
	end
	local had_settled = self:settled()
	self:base_behave()
	if not had_settled then
		return
	end
	local on = self:playing()
	if on == "floor" and sees_her_on_its_floor(self) then
		if self:facing() ~= self:toward_player() and not self:player_within_across(NEAR) then
			self:crawl_from("below", self:toward_player() == "left", false, true)
		end
		self:base_behave()
	-- One that keeps still where it was put keeps to its ceiling or its wall.
	elseif on ~= "floor" and self:crawl_speed() > 0 and can_drop_on_her(self, if on == "ceiling" then BENEATH else BENEATH_WALL) then
		self.falling = 0
	end
end

return Crawler
