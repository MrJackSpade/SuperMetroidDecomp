--!strict
-- A Multiviola leaves each surface it bounces off toward Samus, as nearly as the surface lets it.
local Multiviola = {}

-- Its heading counts from left, down next; a quarter of a turn, and how far from level or upright it keeps.
local QUARTER, KEEPS = 64, 10

function Multiviola.behave(self)
	local before = self:heading_field()
	self:base_behave()
	local after = self:heading_field()
	if after == before then
		return
	end
	local wanted = math.atan2(self:player_down(), -self:player_across()) * 128 / math.pi % 256
	-- Only the ways that lead off the surface it met. The quarters are down and left, down and right, up and right, up and left.
	local was, now = before // QUARTER, after // QUARTER
	local left, above = self:player_across() < 0, self:player_down() < 0
	if was + now == 3 then
		-- Off a floor or a ceiling it may go to either side.
		now = if now >= 2 then (if left then 3 else 2) else (if left then 0 else 1)
	else
		-- Off a wall it may go up or down.
		now = if now == 0 or now == 3 then (if above then 3 else 0) else (if above then 2 else 1)
	end
	local from = now * QUARTER
	local off = (wanted - from - QUARTER / 2 + 128) % 256 - 128
	self:set_heading_field(math.round(from + QUARTER / 2 + math.clamp(off, KEEPS - QUARTER / 2, QUARTER / 2 - KEEPS)))
end

return Multiviola
