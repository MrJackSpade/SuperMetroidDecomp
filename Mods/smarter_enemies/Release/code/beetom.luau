--!strict
-- A Beetom creeps up on Samus while she faces away, keeps still while she looks at it, and lunges once it is near.
local Beetom = {}

-- How near it lunges from, how far off it creeps up on her from, and how nearly level she must be, in pixels.
local LUNGES, SIGHT, LEVEL = 56, 176, 48
-- How many times as fast as it crawls it creeps, and how many updates it keeps still for at a time.
local CREEPS, STILL = 3, 8

function Beetom.on_enter_room(self)
	self:base_on_enter_room()
	self.creeping = false
end

function Beetom.behave(self)
	local doing = self:doing()
	local hunts = not self:player_within_across(LUNGES) and self:player_within(SIGHT, LEVEL)
	if doing == "deciding" then
		self.creeping = false
		if hunts then
			if self:player_faces_it() then
				self:set_wait(STILL)
				self:set_doing("idling")
			else
				self.creeping = true
				self:set_heading(self:toward_player())
				self:set_facing(self:toward_player())
				self:set_wait(33)
				self:set_doing("start_crawling")
			end
			return
		end
	elseif doing == "crawling" and self.creeping then
		if self:player_faces_it() or self:player_within_across(LUNGES) then
			self:set_doing("deciding")
			return
		end
		for _ = 2, CREEPS do
			if self:doing() == "crawling" then
				self:crawl()
			end
		end
		if self:doing() ~= "crawling" then
			return
		end
	end
	self:base_behave()
end

return Beetom
