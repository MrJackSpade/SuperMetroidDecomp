--!strict
-- The glass of Crateria's tube and of Maridia's: its pens draw each pane, told where it lies and where the middle of the view is; and
-- Maridia's cracking and flying apart. Maridia's tube is drawn while the floor under it is whole, which goes as the tube bursts.
local Breaking = require("looks/glass/breaking.luau")

local Glass = {}

type Pane = {
	left: number, top: number, width: number, height: number, wall: number,
	turned: { number }, smaller: { number },
	light: { number }, scale: number, ripples: number, block: { number }, streak: { number },
	floor: number?,
}

-- The colour of the light on all glass.
local LIGHT = { 0.46, 0.80, 0.98 }

-- The panes of each room and how thick their glass is, in the room's pixels; how many rows at a pane's top and bottom show what lies
-- further in, turned over: none where Samus's head would show twice, and at the
-- bottom of Maridia's from over the floor's rough top; how much smaller
-- than it is each shows what is behind the tube, and her in it: Maridia's holds air in water, which does so; the colour of the light
-- on them; how much larger than the smallest tube's that light is drawn; how strongly it ripples, as it does through water; how large the blocks are
-- that it moves what is behind it in; how far its reflection lies from its middle, and how long it is, so that no two are alike; and, for glass that bursts, a row of the floor that goes with it, solid until then.
local PANES: { [string]: { Pane } } = {
	["rooms/crateria/crateria_tube.room"] = {
		{ left = 16, top = 111, width = 96, height = 34, wall = 3, turned = { 0, 0 }, smaller = { 1, 1 }, light = LIGHT, scale = 1, ripples = 0, block = { 1, 1 }, streak = { -8, 1 } },
		{ left = 144, top = 111, width = 96, height = 34, wall = 3, turned = { 0, 0 }, smaller = { 1, 1 }, light = LIGHT, scale = 1, ripples = 0, block = { 1, 1 }, streak = { 12, 0.65 } },
	},
	["rooms/maridia/glass_tunnel.room"] = {
		{ left = 53, top = 347, width = 150, height = 69, wall = 6, turned = { 0, 8 }, smaller = { 1.3, 1.05 }, light = LIGHT, scale = 1.4, ripples = 1, block = { 6, 3 }, streak = { 0, 1 }, floor = 424 },
	},
}

-- The pane that breaks, in its room; none in another.
local function breaks(self): Pane?
	local pane = PANES[self:room():name()][1]
	return if pane.floor then pane else nil
end

-- Whether the pane stands: its floor goes as it bursts.
local function stands(self, pane: Pane): boolean
	return pane.floor == nil or self:room():solid_at(pane.left + pane.width / 2, pane.floor)
end

-- Whether a rectangle of the room is in the view.
local function seen(view, x: number, y: number, width: number, height: number): boolean
	return x < view.x + view.width and x + width > view.x and y < view.y + view.height and y + height > view.y
end

-- How many updates after the room is entered the pass pattern is handed how the pane breaks: neither on the frame it is entered in, which has
-- the most to do of any, nor as the look of the liquids makes its own ready, and long before the tube can crack.
local READY_AFTER = 45

-- An update: once, the pass pattern is handed how the pane breaks, unless it is broken already. It rests until the pane cracks,
-- and again once the last piece is gone.
function Glass.step(self)
	if self.over then
		return
	end
	local pane = breaks(self)
	if pane == nil then
		self.over = true
		return
	end
	if self.burst_at then
		if self:updates() - self.burst_at >= Breaking.LAST then
			self:pass("pattern"):set_resting(true)
			self.over = true
		end
		return
	end
	self.waited = (self.waited or 0) + 1
	if not self.ready and (self.cracked_at or self.waited >= READY_AFTER) then
		if stands(self, pane) then
			self.ready = true
			Breaking.hand_over(self, self:pass("pattern"))
		else
			self.over = true
		end
	end
end

-- The crack the tube leaves as it starts cracking, which the look of the liquids hears and leaves undrawn: the pane's own cracks are
-- drawn in place of it.
function Glass.draw_crack(self)
	self:draw_base()
	if self.cracked_at == nil then
		self.cracked_at = self:updates()
		self:pass("pattern"):set_resting(false)
	end
end

-- The tube bursts.
function Glass.on_cue(self, cue)
	if cue == "glass_tube_shattered" then
		self.burst_at = self:updates()
	end
end

-- The most pixels a piece is of that flies in front of Samus: the larger fly behind her, or they would hide her as the water takes her.
local SLIVER = 40

-- Which updates after the tube cracks its pieces are drawn unseen on, as none of them is left: their shader is made as it is first drawn,
-- which would hold up the frame the tube bursts in. The look of the liquids makes its own ready before them, and has its flash fall on
-- them, unseen, as it will.
local UNSEEN_FROM, UNSEEN_TO = 40, 44

-- The pane's pieces, flying and sinking, so much of them left. Each is a rectangle whose colour tells its shader how it lies: no piece
-- carries a value of its own, so that all of a pen's are drawn at once.
local function draw_pieces(self, view, pane: Pane, since: number, left: number)
	local before, behind = self:pen("pieces"), self:pen("pieces_behind")
	for _, pen in { before, behind } do
		pen:set("light", pane.light[1], pane.light[2], pane.light[3])
		pen:set("left", left)
		pen:set("steady", if self:shows("reduced_motion") or self:shows("soft_flashes") then 1 else 0)
	end
	for id, piece in Breaking.pieces do
		local x, y, turn, broad = Breaking.place(piece, since)
		local across, down = Breaking.reach(piece, turn, broad)
		x, y = pane.left + x - across, pane.top + y - down
		if seen(view, x, y, across * 2, down * 2) then
			local pen = if piece.of <= SLIVER then before else behind
			pen:rect(x, y, across * 2, down * 2, turn % (2 * math.pi), broad, id)
		end
	end
end

function Glass.draw(self)
	local room = self:room()
	local view = room:view()
	for _, pane in PANES[room:name()] do
		if not stands(self, pane) then
			local since = if self.burst_at then self:updates() - self.burst_at else Breaking.LAST
			if since < Breaking.LAST and self.ready then
				draw_pieces(self, view, pane, since, math.min(1, (Breaking.LAST - since) / 50))
			end
			continue
		end
		if not seen(view, pane.left, pane.top, pane.width, pane.height) then
			continue
		end
		local cracked = if self.cracked_at and self.ready then Breaking.run(self:updates() - self.cracked_at) else 0
		for at, name in { "behind", "front" } do
			local pen = self:pen(name)
			pen:carry("corner", pane.left, pane.top)
			pen:carry("size", pane.width, pane.height)
			pen:carry("wall", pane.wall)
			pen:carry("turned", pane.turned[1], pane.turned[2])
			pen:carry("eye", view.x + view.width / 2 - pane.left)
			pen:carry("smaller", pane.smaller[at])
			pen:carry("block", pane.block[1], pane.block[2])
			if name == "front" and cracked > 0 then
				pen:carry("cracked", cracked)
			end
			pen:rect(pane.left, pane.top, pane.width, pane.height)
		end
		for _, name in { "gleam", "shine" } do
			local pen = self:pen(name)
			pen:carry("corner", pane.left, pane.top)
			pen:carry("size", pane.width, pane.height)
			pen:carry("light", pane.light[1], pane.light[2], pane.light[3])
			pen:carry("aside", pane.streak[1])
			pen:carry("long", pane.streak[2])
			pen:carry("scale", pane.scale)
			pen:carry("ripples", pane.ripples)
			-- With REDUCED MOTION the ripples hold still.
			pen:carry("clock", if self:shows("reduced_motion") then 0 else self:time())
			if cracked > 0 then
				pen:carry("cracked", cracked)
			end
			pen:rect(pane.left, pane.top, pane.width, pane.height)
		end
		if cracked > 0 then
			local pen = self:pen("cracks")
			pen:carry("corner", pane.left, pane.top)
			pen:carry("size", pane.width, pane.height)
			pen:carry("light", pane.light[1], pane.light[2], pane.light[3])
			pen:carry("cracked", cracked)
			pen:rect(pane.left, pane.top, pane.width, pane.height)
			local since = self:updates() - self.cracked_at
			if since >= UNSEEN_FROM and since < UNSEEN_TO then
				draw_pieces(self, view, pane, 0, 0)
			end
		end
	end
end

return Glass
