-- Checks of the way the water rushing into the glass tube carries Samus. The player is a stand-in that writes down where she is
-- moved, in a room with nothing in her way; that the game tells the mod's thing as its tube bursts, and holds her meanwhile, is
-- the game's to check.
local TubeInrush = require("options/tube_inrush/code/tube_inrush.luau")
local water = require("options/tube_inrush/code/tube_water.luau")

local Checks = {}

-- Has the tube burst about a player at x, 395, and plays 300 updates of the water. The tube lets her go after 96, and from two
-- updates on she falls from rest by water's gravity, unless `after` says what her own speed down is then. She is in control until
-- she has been moved as often as given. Gives the player, who holds how far she went on each update, across and down.
local function burst(x: number, given: { in_control_for: number?, after: number?, lands_on: number?, form: string?, fell: number?, steers: number? }?): any
	local how = given or {}
	local player = { x = x, y = 395, moved = 0, last = 0, falls = 0, across = { 0 }, down = { 0 } }
	function player:position() return self.x, self.y end
	function player:form() return how.form or "standing" end
	function player:speed() return 0, self.falls end
	function player:is_on_ground() return how.lands_on ~= nil and self.update >= how.lands_on end
	function player:is_in_control()
		return how.in_control_for == nil or self.moved < how.in_control_for
	end
	function player:move_across(by)
		self.x += by
		return false
	end
	function player:move_down(by)
		self.y += by
		self.moved += 1
		self.last = self.update
		return false
	end
	local room = {}
	function room:player() return player end
	local thing = {}
	function thing:room() return room end
	player.update = 0
	TubeInrush.behave(thing)
	assert(player.moved == 0, "nothing moves her before the tube bursts")
	TubeInrush.on_told(thing, "rush_in")
	-- It is told on the update after the burst, the water's second.
	for update = 2, 300 do
		TubeInrush.on_told(thing, "rush_in")
		local from_x, from_y = player.x, player.y
		player.update = update
		-- As the tube lets her go she has the speed she had as it took hold of her, and moves by it from the next update.
		if update == 97 then
			player.falls = how.fell or 0
		elseif update > 97 then
			player.y += player.falls
			player.x += how.steers or 0
		end
		if update > 98 then
			player.falls = if how.after then how.after else player.falls + 0.03125
		end
		TubeInrush.behave(thing)
		player.across[update], player.down[update] = player.x - from_x, player.y - from_y
	end
	return player
end

function Checks.the_water_is_known_on_every_fourth_update_for_every_cell()
	assert(#water == 96 / 4 + 1, `it is known on {#water} updates`)
	for line, cells in water do
		assert(#cells == 15 * 14 * 6 and not string.find(cells, "[^0-9a-f]"), `line {line}`)
	end
end

function Checks.the_tube_is_full_of_air_as_it_bursts_and_of_water_as_it_lets_her_go()
	assert(TubeInrush.water_at(126, 380, 0) > 0.95, "air as it bursts")
	assert(TubeInrush.water_at(126, 310, 0) == 0, "water over it")
	for x = 60, 190, 10 do
		assert(TubeInrush.water_at(x, 380, 96) == 0, `water at {x} by the end`)
	end
	assert(TubeInrush.water_at(20, 380, 0) == 0 and TubeInrush.water_at(230, 380, 0) == 0, "water beside it")
end

function Checks.she_falls_through_air_and_goes_with_the_water()
	local across, down = TubeInrush.push(126, 372, 7, 0, 0, 1)
	assert(across > -0.02 and across < 0.02 and down > 0.09, `in air she gets {across}, {down} faster`)
	-- Far under the tube the water is still: it slows her, and bears her up until it has let her sink.
	across, down = TubeInrush.push(126, 540, 7, 2, 0, 10)
	assert(across < -0.05 and down < 0, `in still water at first, {across}, {down}`)
	across, down = TubeInrush.push(126, 540, 7, 0, 0, 96)
	assert(across == 0 and down == 0.03125, `at the end, {across}, {down}`)
	-- Wherever the water goes hard one way, one at rest in it is taken that way.
	local found = 0
	for x = 70, 180, 5 do
		for y = 350, 400, 5 do
			local air, flows = TubeInrush.water_at(x, y, 40)
			if air < 0.05 and math.abs(flows) > 2 then
				found += 1
				assert(TubeInrush.push(x, y, 0, 0, 0, 40) * flows > 0, `at {x}, {y}`)
			end
		end
	end
	assert(found > 5, `the water goes hard across in {found} places`)
end

function Checks.she_drops_as_the_tube_bursts_and_is_then_swept_along()
	for _, x in { 112, 131, 150 } do
		local player = burst(x)
		local dropped, most = 0, 0
		for update = 1, 96 do
			dropped += if update <= 12 then player.down[update] else 0
			most = math.max(most, math.abs(player.across[update]))
		end
		assert(player.down[2] > 0 and dropped > 3, `from {x} she drops {dropped} in the first 12 updates`)
		assert(most > 1, `from {x} she is swept at {most} at the most`)
	end
end

function Checks.she_drops_a_little_and_the_swirl_picks_her_up_and_over()
	for x = 62, 190, 8 do
		local player = burst(x)
		local at, lowest, highest = 0, 0, 0
		for update = 1, 96 do
			at += player.down[update]
			if update <= 40 then
				lowest = math.max(lowest, at)
			end
			highest = math.min(highest, at)
		end
		assert(lowest > 6 and lowest < 20, `from {x} she drops {lowest} before she is picked up`)
		assert(highest < -12 and highest > -45, `from {x} she is lifted to {highest}`)
		assert(at > highest + 6, `from {x} she sinks from {highest} to {at} by the time she is let go`)
	end
end

function Checks.she_is_never_jerked()
	for x = 90, 160, 10 do
		local player = burst(x)
		for update = 2, 96 do
			local by = player.down[update] - player.down[update - 1]
			assert(math.abs(by) < 0.4, `from {x} on {update} her speed down changes by {by}`)
		end
		for update = 97, 130 do
			local by = player.across[update] - player.across[update - 1]
			assert(math.abs(by) < 0.12, `from {x} on {update} her speed across changes by {by}`)
		end
	end
end

function Checks.let_go_she_sinks_on_without_slowing_until_the_water_is_done_with_her()
	for _, x in { 90, 112, 131 } do
		local player = burst(x)
		local sank = player.down[96]
		assert(sank > 0.2, `from {x} she sinks at {sank} as she is let go`)
		for update = 97, 160 do
			assert(player.down[update] > sank - 0.08, `from {x} on {update} she sinks at {player.down[update]}, not {sank}`)
			assert(math.abs(player.down[update] - player.down[update - 1]) < 0.06, `from {x} on {update}`)
		end
		assert(player.last > 98 and player.last < 250, `the water is done with her on {player.last}`)
	end
end

function Checks.let_go_the_water_takes_her_no_farther_once_she_lands_rises_or_is_held_up()
	assert(burst(131, { lands_on = 105 }).last == 104, "landed")
	assert(burst(131, { after = -1 }).last == 98, "risen")
	assert(burst(131, { after = 0 }).last == 100, "held up")
	assert(burst(131, { in_control_for = 100 }).last == 101, "in no control")
end

function Checks.one_the_tube_took_hold_of_falling_goes_over_into_her_own_fall()
	local player = burst(131, { fell = 3 })
	assert(player.down[97] > player.down[96] - 0.05, `she sinks at {player.down[97]} as she is let go, not {player.down[96]}`)
	for update = 98, 105 do
		assert(player.down[update] >= 3 and player.down[update] < 3.3, `on {update} she falls at {player.down[update]}`)
	end
end

function Checks.let_go_she_drifts_on_across_less_and_less()
	local drifted = 0
	for x = 90, 160, 10 do
		for _, fell in { 0, 3 } do
			local player = burst(x, { fell = fell })
			local at_first = math.abs(player.across[96])
			if at_first > 0.2 and player.x > 60 and player.x < 192 then
				drifted += 1
				assert(math.abs(player.across[97]) > at_first * 0.8, `from {x} she drifts on at {player.across[97]}, not {at_first}`)
				assert(math.abs(player.across[110]) < at_first * 0.3, `from {x} she still drifts at {player.across[110]}`)
				assert(math.abs(player.across[140]) < 0.02, `from {x} on 140 she drifts at {player.across[140]}`)
			end
		end
	end
	assert(drifted > 0, "none of them drifts as she is let go")
end

function Checks.let_go_she_goes_past_the_ends_of_the_tube_by_herself()
	for _, side in { { 188, 1.5 }, { 64, -1.5 } } do
		local player = burst(side[1], { steers = side[2] })
		assert(player.x < 60 or player.x > 192, `from {side[1]} she gets to {player.x}`)
		for update = 98, 300 do
			assert(player.across[update] * side[2] > 1, `from {side[1]} on {update} she goes {player.across[update]}`)
		end
	end
end

function Checks.the_whole_of_her_is_in_the_water_in_every_form()
	-- By the end all is water at rest; half in air and half in water she gets half of each, whatever her height.
	for half = 7, 24 do
		local _, whole = TubeInrush.push(126, 540, half, 0, 0, 96)
		assert(math.abs(whole - 0.03125) < 1e-9, `reaching {half}, {whole}`)
		local above, below = false, false
		local water_at = TubeInrush.water_at
		TubeInrush.water_at = function(x, y, update)
			above, below = above or y == 380 - half, below or y == 380 + half
			return water_at(x, y, update)
		end
		TubeInrush.push(126, 380, half, 0, 0, 40)
		TubeInrush.water_at = water_at
		assert(above and below, `reaching {half}, the water is felt from her top to her feet`)
	end
end

function Checks.she_is_carried_no_farther_across_than_the_ends_of_the_tube()
	for x = 60, 192, 4 do
		for _, form in { "standing", "crawling" } do
			local player = burst(x, { form = form })
			local at = x
			for update = 1, 300 do
				at += player.across[update]
				assert(at >= 60 and at <= 192, `from {x}, {form}, on {update} she is at {at}`)
			end
		end
	end
end

function Checks.only_one_in_the_tube_is_caught()
	assert(TubeInrush.is_in_tube(128, 387) and TubeInrush.is_in_tube(60, 409) and TubeInrush.is_in_tube(192, 387))
	assert(not TubeInrush.is_in_tube(128, 316) and not TubeInrush.is_in_tube(128, 440), "over it or under it")
	assert(burst(40).moved == 0 and burst(216).moved == 0, "in the way in at either end")
end

function Checks.one_in_no_control_is_not_carried_or_no_more()
	assert(burst(140, { in_control_for = 0 }).moved == 0)
	assert(burst(140, { in_control_for = 10 }).moved == 10)
end

function Checks.every_move_is_in_whole_256ths_of_a_pixel()
	local player = burst(140, { after = 0 })
	assert(player.x * 256 % 1 == 0 and player.y * 256 % 1 == 0, `she ends at {player.x}, {player.y}`)
end

return Checks
