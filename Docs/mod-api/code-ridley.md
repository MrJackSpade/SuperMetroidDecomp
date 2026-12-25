# What the game offers mods' code: ridley

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ridley

Ridley's fight aboard Ceres station, the baby Metroid's capsule in its claws. It hovers, then breathes fire, lunges at Samus or swoops across the room, and hovers again. After enough hits it makes as if to leave, drops the capsule, snatches it back up and flies off; if Samus's energy runs low it simply goes. Once it is gone the station's self-destruct begins, which is for others to run: it tells them so. Where play is not held to the cartridge's (cartridge play) hits kill it instead, more of them (hits to end fight): it blows apart, the capsule falls to the floor and stays there, and the self-destruct begins.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ridley: what you can call

#### `self:told_when_gone()`

The things told once it has flown off, so that the station's last moments may begin.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_gone(told_when_gone)`

Sets it: the things told once it has flown off, so that the station's last moments may begin.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_gone` | something of the game's own, to keep and to give back | The things told once it has flown off, so that the station's last moments may begin. |

#### `self:gone_message()`

What they are told.

**Gives** text.

#### `self:set_gone_message(gone_message)`

Sets it: what they are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `gone_message` | text | What they are told. |

#### `self:hits_times()`

How many times the hits its data gives it takes now: once where play is held to the cartridge's.

**Gives** whole number.

#### `self:hits_to_end_fight()`

How many hits end its fight aboard Ceres now, driving it off or killing it.

**Gives** whole number.

#### `self:read_ceres_bands()`

Reads the bands of the hits he takes aboard Ceres.

#### `self:show_ceres_band()`

While it fights, takes the colours of the band its hits have reached; before the first its own stay.

#### `self:enter_ceres()`

Sets it up for its fight aboard Ceres.

#### `self:ceres_cut_fireballing_short()`

Aboard Ceres its fireballing may be cut short: the timeline to play instead, or none.

**Gives** text or nil: the timeline's name; none to go on breathing fire.

#### `self:shake_on_hitting_wall(proposed_x, proposed_y)`

Aboard Ceres, flying hard into the left wall shakes the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `self:behave_on_ceres()`

One update of it aboard Ceres.

#### `self:step_ceres_fight(samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it lunges at, whose low energy sends it off. |

#### `self:tell_gone()`

Tells those that wait for it that it is gone.

#### `self:hide_all_but_capsule()`

Hides all of it but the capsule, as it breaks up.

#### `self:ceres_swoop(turn, heading, next, next_updates)`

One update of a leg of its swoop, turning leftward toward a heading. Moves on to the next leg when its time is up.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading` | whole number | The heading it turns no further than, in the same, from straight down toward the right. |
| `next` | one of "liftoff_accelerating", "liftoff_decelerating", "hovering", "fireball_move", "fireball_shooting", "lunge_setup", "lunge", "swoop_setup", "swoop_move", "swoop_dive", "swoop_sweep", "swoop_climb", "swoop_final_climb", "fake_retreat_move", "fake_retreat_rising", "wait_before_retrieving", "retrieve_baby", "retreat", "retreat_delay", "handing_over", "gone", "death_roar", "death_explosions", "death_breakup", "capsule_falling", "dead" | The leg that follows. |
| `next_updates` | whole number | How many updates that leg lasts. |

#### `self:begin_hover()`

Has it hover, before chance picks its next attack.

#### `self:begin_retreat()`

Has it leave Ceres for good, up out of the room.

#### `self:raise_ceiling()`

Lets it fly up out of the room.

#### `self:step_baby()`

Moves the capsule: in its arms or its feet, or falling to the floor.

#### `self:read_death_values()`

Reads what he is given for his death.

#### `self:begin_exploding()`

Has the blasts of his death begin, the first on this update.

#### `self:explode()`

Sets off the blasts of its death, one every few updates, at places that come round in turn.

#### `self:break_up()`

Breaks it into its pieces, each flung a little to one side. Caught turning to face out of the screen, it breaks up as though it faced right, as on the cartridge.

#### `self:step_pieces()`

Moves its pieces: they slow across, fall, show on their first move and every other one after, and each goes off as it makes its last.

#### `self:read_norfair_values()`

Reads what he is given for his fight in Norfair.

#### `self:enter_norfair()`

Sets it up for its fight in Norfair.

#### `self:norfair_may_take_off()`

Whether it may take off yet in Norfair: once the room has come out of the dark.

**Gives** boolean: true once it may.

#### `self:behave_in_norfair(hurt)`

One update of it in Norfair; `hurt` says its hurt holds, which is not as long as its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether its hurt holds: it then acts only every other update. |

#### `self:power_bomb_is_out()`

Whether a power bomb of Samus's lies waiting or is going off.

**Gives** boolean: true while there is one.

#### `self:power_bomb()`

The power bomb of Samus's that lies waiting or is going off; null with none.

**Gives** shot or nil: the power bomb; none while there is none.

#### `self:update_intangibility()`

Out of the window in which it meets Samus it cannot touch or be touched.

#### `self:is_in_touch_window()`

Whether it lies in the window in which it meets Samus: from its margins left of and above the view's corner, as wide and as tall as the window, the far edges outside, and nothing above or left of the room. The display's too without TAS SYNC (about play).

**Gives** boolean: true while it can meet her.

#### `self:step_fight(samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it fights. |

#### `self:select_attack(samus)`

Picks its next attack by what Samus is doing, and begins it at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked what they are doing and how low they are. |

#### `self:across(facing_left, turning, facing_right)`

A place across the room that depends on the way it faces: left, turning, or right.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_left` | whole number | The place when it faces left, in pixels. |
| `turning` | whole number | The place while it turns about. |
| `facing_right` | whole number | The place when it faces right. |

**Gives** whole number: the place for the way it faces now.

#### `self:swoop(turn, heading_facing_right, speed, next, next_updates)`

One update of a leg of its swoop: its heading turns, by 256ths of a step, toward an angle given for when it faces right, and its speed moves toward a speed. Returns whether the leg is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading_facing_right` | whole number | The heading it turns no further than when it faces right, in the same, from straight down toward the right; the other way about when it faces left. |
| `speed` | number | The speed it moves toward, in pixels an update. |
| `next` | one of "enter_arena", "select_attack", "hover_setup", "hover", "swoop_setup", "swoop_move_to_start", "swoop_aim_down", "swoop_aim_sideways", "swoop_aim_up", "swoop_climb", "swoop_recover", "wall_sweep_setup", "sweep_to_wall_behind", "sweep_to_wall_ahead", "pogo_move_to_side", "pogo_move_to_height", "pogo_fall", "pogo_rise", "grab_approach", "power_bomb_dodge", "carry_setup", "carry_move_to_anchor", "carry_rise", "carry_release", "move_to_death_spot", "death_roar", "death_explosions", "death_breakup", "death_wait", "death_finish", "death_complete" | The leg that follows. |
| `next_updates` | whole number | How many updates that leg lasts. |

**Gives** boolean: true once the leg is over.

#### `self:turn_to_face_room()`

Turns about, if it has its back to the middle of the room. The turn's pictures, and his facing out of the screen with them, begin an update later than any other of his timelines would: the cartridge starts the turn after two updates where it starts the rest after one, the picture he shows held meanwhile.

#### `self:begin_pogo()`

Begins its bouncing on its tail.

#### `self:launch_pogo()`

Throws it up from a bounce, by one of the four launches its health allows.

#### `self:choose_pogo_way(samus)`

Picks the way its next bounce goes: back from an edge, and otherwise nearly always toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it bounces toward. |

#### `self:step_pogo_tail()`

The tail's part in the pogo: it swings round to point down, bounces, draws up and stabs.

#### `self:tail_touches_terrain()`

Whether the end of its tail has reached the floor.

**Gives** boolean: true while it is against the floor.

#### `self:probe(at_x, at_y)`

Whether the pixel at a place is solid, a slope counting as a wall whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room. Across. |
| `at_y` | number | The place in the room. Down. |

**Gives** boolean: true for a solid pixel.

#### `self:can_seize(samus)`

Whether Samus is doing anything it can take hold of her in: not spinning, on the grapple beam (swinging, held in place by it or against a wall by it), damage boosting, or seized by Draygon.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked what state they are in. |

**Gives** boolean: true while it can take hold of her.

#### `self:from_claws(samus)`

How far Samus is from its claws, by the whole pixels each is on: the cartridge measures between the two whole places, and what part of a pixel either is at takes no part.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose middle is measured to. |

**Gives** across: whole number, down: whole number: how far across and how far down she is from them, in whole pixels.

#### `self:claws_reach(samus, across, down)`

Whether its claws are within a reach of Samus's body.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it would seize or strike, her body as large as her pose makes it. |
| `across` | whole number | How far beyond her body's side the claws may be, in pixels. |
| `down` | whole number | How far above or below her body they may be, in pixels. |

**Gives** boolean: true while she is within that reach.

#### `self:seize(samus)`

Takes hold of Samus. With its health gone that is the end of it; otherwise it carries her off.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, held as she is from now until she is let go. |

#### `self:step_to_death_spot()`

Makes for the middle of the room, where it dies.

#### `self:begin_carry()`

Begins carrying Samus up toward a side of the room.

#### `self:carry_samus(samus)`

Keeps Samus in its claws, drawing her in to them a little each update. She is put on the whole pixel the claws' whole place and her hold give, and keeps what part of a pixel she was at, as the cartridge sets only the whole of her place.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds. |

#### `self:let_samus_go()`

Lets Samus go, with a lash of its tail after her.

#### `self:miss_lunge()`

A lunge that did not take hold: with its health gone and its lunges spent it dies; otherwise it hovers, or gets out of a power bomb's way.

#### `self:dodge()`

Keeps to the corner of the room farthest from a power bomb until it is over.

#### `self:begin_dying()`

Begins its death, if its health is gone: it makes for the middle of the room.

#### `self:begin_death_roar()`

Begins its last roar, whether or not it has reached the middle of the room.

#### `self:leave_holding_place(effect, at_x, at_y)`

Leaves dust or a blast: on the cartridge each is one of the enemies' shots, which holds one of the room's places while it plays and is not made with none free, and is gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline. |
| `at_x` | number | Where in the room it plays. Across. |
| `at_y` | number | Where in the room it plays. Down. |

#### `self:on_ceres()`

Whether this is its fight aboard Ceres station, not the one in Norfair: his definition there gives him colours of his own.

**Gives** boolean.

#### `self:flight_bounds()`

The least and greatest places its middle may be, in the room's pixels.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:set_flight_bounds(left, top, width, height)`

Sets it: the least and greatest places its middle may be, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | The least and greatest places its middle may be, in the room's pixels. |
| `top` | whole number | The least and greatest places its middle may be, in the room's pixels. |
| `width` | whole number | The least and greatest places its middle may be, in the room's pixels. |
| `height` | whole number | The least and greatest places its middle may be, in the room's pixels. |

#### `self:tail()`

Its tail.

**Gives** something of the game's own, to keep and to give back.

#### `self:revealing()`

Where it has got to in showing itself.

**Gives** one of "delay", "fade_in_eyes", "fade_in_body", "wait_before_roar", "wait_before_liftoff", "taking_off", "done".

#### `self:set_revealing(revealing)`

Sets it: where it has got to in showing itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `revealing` | one of "delay", "fade_in_eyes", "fade_in_body", "wait_before_roar", "wait_before_liftoff", "taking_off", "done" | Where it has got to in showing itself. |

#### `self:has_lifted_off()`

Whether it has left the ground and its fight has begun.

**Gives** boolean.

#### `self:is_turning()`

Whether it is turning about, facing out of the screen.

**Gives** boolean.

#### `self:set_is_turning(is_turning)`

Sets it: whether it is turning about, facing out of the screen.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_turning` | boolean | Whether it is turning about, facing out of the screen. |

#### `self:is_roaring()`

Whether it is in the middle of a roar.

**Gives** boolean.

#### `self:set_is_roaring(is_roaring)`

Sets it: whether it is in the middle of a roar.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_roaring` | boolean | Whether it is in the middle of a roar. |

#### `self:claw_height()`

How its claws hang.

**Gives** one of "standing", "half", "extended".

#### `self:set_claw_height(claw_height)`

Sets it: how its claws hang.

| Given | Written as | What it is |
| --- | --- | --- |
| `claw_height` | one of "standing", "half", "extended" | How its claws hang. |

#### `self:hit_bounds()`

Whether its last move was stopped by the edge of where it may fly.

**Gives** boolean.

#### `self:set_hit_bounds(hit_bounds)`

Sets it: whether its last move was stopped by the edge of where it may fly.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_bounds` | boolean | Whether its last move was stopped by the edge of where it may fly. |

#### `self:is_in_motion()`

Whether it flies and its tail moves; off while it is still unseen, and once it has broken up.

**Gives** boolean.

#### `self:set_is_in_motion(is_in_motion)`

Sets it: whether it flies and its tail moves; off while it is still unseen, and once it has broken up.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_in_motion` | boolean | Whether it flies and its tail moves; off while it is still unseen, and once it has broken up. |

#### `self:is_intangible()`

Whether its body and tail pass through Samus and her shots.

**Gives** boolean.

#### `self:set_is_intangible(is_intangible)`

Sets it: whether its body and tail pass through Samus and her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_intangible` | boolean | Whether its body and tail pass through Samus and her shots. |

#### `self:carries_samus()`

Whether it carries Samus in its claws.

**Gives** boolean.

#### `self:side()`

The way it faces, as its timelines name it.

**Gives** text.

#### `self:claw_position()`

Where its claws are.

**Gives** x: number, y: number.

#### `self:colours()`

The colours it is in.

**Gives** something of the game's own, to keep and to give back.

#### `self:show_own_colours()`

Shows the colours it is in on each of its visuals, at once. A change is worked out for a visual by the pictures it shows, so one that shows none yet is shown them once it does.

#### `self:place_pose()`

Puts the parts of it that can be touched and shot where the pose it shows has them.

#### `self:meet_shots_with_tail_armour()`

Tries her shots against the armour of his tail where the tail now lies, as the cartridge does once his tail has moved, late in his own turn: the tip and the joint behind it stop the first shot that reaches them, unless he passes through her shots altogether just then.

#### `self:is_tail_armour(part)`

Whether a part of it is one of the armoured places of its tail.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for an armoured place.

#### `self:behave_as(hurt)`

One update of it, in its hurt or out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether it is in its hurt, which tells in Norfair alone. |

#### `self:on_opening_roar()`

Called as its roar begins, before it takes off.

#### `self:may_take_off()`

Whether it may take off yet, asked each update once its roar has begun.

**Gives** boolean: true once it may.

#### `self:on_lift_off()`

Called as it leaves the ground.

#### `self:cut_fireballing_short()`

Asked at the points where its fireballing may be cut short: the timeline to play instead, or none.

**Gives** text or nil: the timeline's name; none to go on breathing fire.

#### `self:step_reveal()`

Its showing itself, one update of it. Its fight calls this until it has lifted off.

#### `self:on_own_cue(cue)`

Called for a cue that is not one both fights share.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `self:muzzle()`

Where its fireballs leave its mouth.

**Gives** x: number, y: number.

#### `self:aim_fireball()`

Aims its next fireball at Samus, within the arc ahead of and below it. Angles here are in 256ths of a turn from straight down, growing toward the right: the cartridge's aim a quarter turn on.

#### `self:along_heading(speed_in256ths, heading)`

A speed in 256ths of a pixel split along a heading from straight down toward the right, as the cartridge splits it: across by the heading's sine, down by the sine a quarter turn on.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_in256ths` | whole number | The speed, in 256ths of a pixel an update. |
| `heading` | whole number | The heading, in 256ths of a turn. |

**Gives** x: number, y: number: the speed across and down.

#### `self:in256ths(distance)`

A distance in the 256ths of a pixel the cartridge holds a speed in, what is finer dropped.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The distance, or a speed an update. |

**Gives** whole number: the distance in whole 256ths of a pixel.

#### `self:play_facing(timeline)`

Starts it on a timeline that has one for each way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name without its "_left" or "_right". |

#### `self:fly_toward(target_x, target_y, divisor, reversal_boost?)`

Pulls its speed toward a place, each way by a step that grows with the distance, the smaller the divisor the harder; a speed carrying it away from the place is checked first.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, whose whole pixels are asked. Across. |
| `target_y` | number | The place in the room, whose whole pixels are asked. Down. |
| `divisor` | whole number | What the distance is divided by, held between 1 and 16: the step is a 256th of a pixel for each pixel that gives. |
| `reversal_boost` | number; may be left out | What more is taken off a speed carrying it away from the place; none unless given. |

#### `self:seek(speed, at, target, divisor, reversal_boost)`

Its speed one way after this update's pull toward a place: a step toward it, and for a speed carrying it away another, a check of a thirty-second of a pixel and the boost besides, up to its fastest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed that way now. |
| `at` | whole number | Where it is that way, in whole pixels. |
| `target` | whole number | Where the place is that way, in whole pixels; already there, its speed stays as it is. |
| `divisor` | whole number | What the distance is divided by to give the step, in 256ths of a pixel. |
| `reversal_boost` | number | What more is taken off a speed carrying it away. |

**Gives** number: its speed after the pull.

#### `self:fly_plainly_toward(target_x, target_y, divisor)`

Pulls its speed toward a place as fly toward does, but more simply: a speed carrying it away from the place is checked by three steps and no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, whose whole pixels are asked. Across. |
| `target_y` | number | The place in the room, whose whole pixels are asked. Down. |
| `divisor` | whole number | What the distance is divided by, held between 1 and 16: the step is a 256th of a pixel for each pixel that gives. |

#### `self:seek_plainly(speed, at, target, divisor)`

Its speed one way after this update's plain pull toward a place: a step toward it, or three where its speed carries it away, up to its fastest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed that way now. |
| `at` | whole number | Where it is that way, in whole pixels. |
| `target` | whole number | Where the place is that way, in whole pixels; already there, its speed stays as it is. |
| `divisor` | whole number | What the distance is divided by to give the step, in 256ths of a pixel. |

**Gives** number: its speed after the pull.

#### `self:set_swoop_speed(turn, clockwise, target, speed)`

Sets its speed along a heading that turns toward a target and stops there, with its speed moving toward a speed. Headings are in 256ths of a 256th of a turn, from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns this update. |
| `clockwise` | boolean | Whether it turns from straight down toward the left, or toward the right. |
| `target` | whole number | The heading it turns no further than. |
| `speed` | number | The speed it moves toward, by an eighth of a pixel an update. |

#### `self:swoop_heading()`

The heading of its swoop.

**Gives** whole number.

#### `self:set_swoop_heading(swoop_heading)`

Sets it: the heading of its swoop.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_heading` | whole number | The heading of its swoop. |

#### `self:is_near(place_x, place_y, reach_across, reach_down)`

Whether its middle is within a reach of a place, allowing for its own size.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The place in the room. Across. |
| `place_y` | number | The place in the room. Down. |
| `reach_across` | whole number | How far past half its body's width the place may lie across, in pixels. |
| `reach_down` | whole number | How far past half its body's height the place may lie up or down, in pixels. |

**Gives** boolean: true while it is within the reach.

#### `self:step_body()`

Moves it by its speed, stopping it dead at the edges of where it may fly, beats its wings, and moves its tail. Its fight calls this each update that it is in motion.

#### `self:on_moving(proposed_x, proposed_y)`

Called as it is about to move to a place, before the edges of where it may fly have stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `self:beat_wings()`

Its wings beat by a count that runs down faster the faster it flies, and faster still when it climbs.

#### `self:steer_tail()`

Steers the tail by what it is doing: as it sways and lashes, or through its part in the pogo.

#### `self:steer_tail_plainly()`

Steers the tail as it sways and lashes.

#### `self:tail_may_whip()`

Whether it is fighting, so that its tail may lash out.

**Gives** boolean.

#### `self:aim_tail_whip(turns_beyond)`

Aims a lash of its tail at Samus, or at a missile of hers that is close to its tip.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns_beyond` | whole number | How many whole turns the lash goes round beyond the way straight to its aim: none, or -1 for one less. |

#### `self:step_tail()`

Steers the tail, hangs it from the body, shows it, and lets its tip hurt Samus.

#### `self:tail_tip_picture()`

Which of its tail tip's pictures shows, by the way the tip points.

**Gives** whole number.

#### `self:bind_tail()`

Gives each link of its tail the visual that shows it, and its tip and the link before the tip the armoured places that stop shots there.

#### `self:own_colours()`

Its own colours, once it has shown itself.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_own_colours(own_colours)`

Sets it: its own colours, once it has shown itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `own_colours` | something of the game's own, to keep and to give back | Its own colours, once it has shown itself. |

#### `self:ceres_bands()`

The bands of hits taken that show a look of its health, most hits first.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:ceres_band_colours()`

The colours of the band of hits it shows, or none before the first.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_ceres_band_colours(ceres_band_colours?)`

Sets it: the colours of the band of hits it shows, or none before the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `ceres_band_colours` | something of the game's own, to keep and to give back; may be left out | The colours of the band of hits it shows, or none before the first. |

#### `self:ceres_phase()`

What it is doing in its fight aboard Ceres.

**Gives** one of "liftoff_accelerating", "liftoff_decelerating", "hovering", "fireball_move", "fireball_shooting", "lunge_setup", "lunge", "swoop_setup", "swoop_move", "swoop_dive", "swoop_sweep", "swoop_climb", "swoop_final_climb", "fake_retreat_move", "fake_retreat_rising", "wait_before_retrieving", "retrieve_baby", "retreat", "retreat_delay", "handing_over", "gone", "death_roar", "death_explosions", "death_breakup", "capsule_falling", "dead".

#### `self:set_ceres_phase(ceres_phase)`

Sets it: what it is doing in its fight aboard Ceres.

| Given | Written as | What it is |
| --- | --- | --- |
| `ceres_phase` | one of "liftoff_accelerating", "liftoff_decelerating", "hovering", "fireball_move", "fireball_shooting", "lunge_setup", "lunge", "swoop_setup", "swoop_move", "swoop_dive", "swoop_sweep", "swoop_climb", "swoop_final_climb", "fake_retreat_move", "fake_retreat_rising", "wait_before_retrieving", "retrieve_baby", "retreat", "retreat_delay", "handing_over", "gone", "death_roar", "death_explosions", "death_breakup", "capsule_falling", "dead" | What it is doing in its fight aboard Ceres. |

#### `self:fighting()`

Whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits.

**Gives** boolean.

#### `self:set_fighting(fighting)`

Sets it: whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits.

| Given | Written as | What it is |
| --- | --- | --- |
| `fighting` | boolean | Whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits. |

#### `self:ceres_timer()`

How many more updates it goes on with what it is doing aboard Ceres, where that has a length.

**Gives** whole number.

#### `self:set_ceres_timer(ceres_timer)`

Sets it: how many more updates it goes on with what it is doing aboard Ceres, where that has a length.

| Given | Written as | What it is |
| --- | --- | --- |
| `ceres_timer` | whole number | How many more updates it goes on with what it is doing aboard Ceres, where that has a length. |

#### `self:hover_wait()`

How many more updates it hovers, unless it comes to its hovering place first.

**Gives** whole number.

#### `self:set_hover_wait(hover_wait)`

Sets it: how many more updates it hovers, unless it comes to its hovering place first.

| Given | Written as | What it is |
| --- | --- | --- |
| `hover_wait` | whole number | How many more updates it hovers, unless it comes to its hovering place first. |

#### `self:fireball_wait()`

How many more updates it may spend too high to breathe fire before it swoops instead.

**Gives** whole number.

#### `self:set_fireball_wait(fireball_wait)`

Sets it: how many more updates it may spend too high to breathe fire before it swoops instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `fireball_wait` | whole number | How many more updates it may spend too high to breathe fire before it swoops instead. |

#### `self:roar_hold()`

How many more updates it holds its opening roar aboard Ceres before it takes off.

**Gives** whole number.

#### `self:set_roar_hold(roar_hold)`

Sets it: how many more updates it holds its opening roar aboard Ceres before it takes off.

| Given | Written as | What it is |
| --- | --- | --- |
| `roar_hold` | whole number | How many more updates it holds its opening roar aboard Ceres before it takes off. |

#### `self:hits()`

How many hits it has taken aboard Ceres.

**Gives** whole number.

#### `self:set_hits(hits)`

Sets it: how many hits it has taken aboard Ceres.

| Given | Written as | What it is |
| --- | --- | --- |
| `hits` | whole number | How many hits it has taken aboard Ceres. |

#### `self:fireball_base()`

Where it was as it began to breathe fire, which it wavers about.

**Gives** x: number, y: number.

#### `self:set_fireball_base(x, y)`

Sets it: where it was as it began to breathe fire, which it wavers about.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was as it began to breathe fire, which it wavers about. Across. |
| `y` | number | Where it was as it began to breathe fire, which it wavers about. Down. |

#### `self:baby()`

Where the capsule is.

**Gives** one of "in_arms", "in_feet", "dropping", "dropped", "lying".

#### `self:set_baby(baby)`

Sets it: where the capsule is.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby` | one of "in_arms", "in_feet", "dropping", "dropped", "lying" | Where the capsule is. |

#### `self:baby_position()`

The capsule's place in the room.

**Gives** x: number, y: number.

#### `self:set_baby_position(x, y)`

Sets it: the capsule's place in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The capsule's place in the room. Across. |
| `y` | number | The capsule's place in the room. Down. |

#### `self:baby_fall()`

How fast the capsule falls; none while it is held or lies.

**Gives** number.

#### `self:set_baby_fall(baby_fall)`

Sets it: how fast the capsule falls; none while it is held or lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_fall` | number | How fast the capsule falls; none while it is held or lies. |

#### `self:baby_timeline()`

What the capsule plays; null in Norfair, where there is none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_baby_timeline(baby_timeline?)`

Sets it: what the capsule plays; null in Norfair, where there is none.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_timeline` | something of the game's own, to keep and to give back; may be left out | What the capsule plays; null in Norfair, where there is none. |

#### `self:wing_pictures()`

The pictures its wings go through as they beat; "{side}" in a path stands for the way it faces.

**Gives** table, a list of text.

#### `self:tail_pictures()`

The picture of each link of its tail but the tip, from the base.

**Gives** table, a list of text.

#### `self:tail_tip_pictures()`

The pictures of its tail's tip for the ways it may point, shared out evenly round the turn.

**Gives** table, a list of text.

#### `self:pose_boxes()`

The parts of it that can be touched and shot in each picture of its body, by the picture's path, each from its place.

**Gives** table of table, a list of table of `left`, `top`, `width`, `height` by text.

#### `self:hidden_colours()`

Its colours in the dark it waits in, and at each step of its eyes' and then its body's coming out of it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_hidden_colours(hidden_colours)`

Sets it: its colours in the dark it waits in, and at each step of its eyes' and then its body's coming out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden_colours` | something of the game's own, to keep and to give back | Its colours in the dark it waits in, and at each step of its eyes' and then its body's coming out of it. |

#### `self:eye_colours()`

Its colours at each step of its eyes' coming out of the dark, in order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:body_colours()`

Its colours at each step of the rest of it coming out of the dark but the last, which is its own colours.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:fade_colours()`

The colours of its showing itself, until it has shown itself.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_fade_colours(fade_colours?)`

Sets it: the colours of its showing itself, until it has shown itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_colours` | something of the game's own, to keep and to give back; may be left out | The colours of its showing itself, until it has shown itself. |

#### `self:shown_colours()`

For each of its visuals, the colours last shown on it.

**Gives** something of the game's own, to keep and to give back.

#### `self:pose()`

The picture its body shows.

**Gives** text.

#### `self:set_pose(pose)`

Sets it: the picture its body shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | The picture its body shows. |

#### `self:posed()`

The picture its parts were last placed for (place pose).

**Gives** text.

#### `self:set_posed(posed)`

Sets it: the picture its parts were last placed for (place pose).

| Given | Written as | What it is |
| --- | --- | --- |
| `posed` | text | The picture its parts were last placed for (place pose). |

#### `self:wing_pose()`

The number in wing pictures of the picture its wings show.

**Gives** whole number.

#### `self:set_wing_pose(wing_pose)`

Sets it: the number in wing pictures of the picture its wings show.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_pose` | whole number | The number in wing pictures of the picture its wings show. |

#### `self:wing_count()`

The count that runs down as it flies, at the end of which its wings go on to their next picture.

**Gives** whole number.

#### `self:set_wing_count(wing_count)`

Sets it: the count that runs down as it flies, at the end of which its wings go on to their next picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_count` | whole number | The count that runs down as it flies, at the end of which its wings go on to their next picture. |

#### `self:wait()`

How many more updates it waits, before it comes out of the dark and before it roars.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: how many more updates it waits, before it comes out of the dark and before it roars.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | How many more updates it waits, before it comes out of the dark and before it roars. |

#### `self:fade()`

How many updates its eyes, or the rest of it, have been coming out of the dark.

**Gives** whole number.

#### `self:set_fade(fade)`

Sets it: how many updates its eyes, or the rest of it, have been coming out of the dark.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | whole number | How many updates its eyes, or the rest of it, have been coming out of the dark. |

#### `self:fireball_speed()`

How fast its next fireball flies across and down, as it last aimed.

**Gives** x: number, y: number.

#### `self:set_fireball_speed(x, y)`

Sets it: how fast its next fireball flies across and down, as it last aimed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How fast its next fireball flies across and down, as it last aimed. Across. |
| `y` | number | How fast its next fireball flies across and down, as it last aimed. Down. |

#### `self:armour_meets_shots()`

Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

**Gives** boolean.

#### `self:set_armour_meets_shots(armour_meets_shots)`

Sets it: whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `armour_meets_shots` | boolean | Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn. |

#### `self:armour_stopped()`

Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

**Gives** boolean.

#### `self:set_armour_stopped(armour_stopped)`

Sets it: whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `armour_stopped` | boolean | Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn. |

#### `self:swoop_speed()`

How fast it goes along its swoop's heading, kept from one swoop to the next.

**Gives** number.

#### `self:set_swoop_speed(swoop_speed)`

Sets it: how fast it goes along its swoop's heading, kept from one swoop to the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_speed` | number | How fast it goes along its swoop's heading, kept from one swoop to the next. |

#### `self:death_explosions()`

Where the blasts of his death go off, from his middle, taken in turn over and over.

**Gives** table, a list of table of `x`, `y`.

#### `self:breakup()`

The pieces he breaks into, all at once.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:pieces()`

His pieces in the air: what shows each, how fast it flies, how many moves it has left and how many it has made.

**Gives** table, a list of table of `sprite`, `speed_x`, `speed_y`, `left`, `moved`.

#### `self:piece_drops()`

What each piece may leave as it goes off.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_piece_drops(piece_drops)`

Sets it: what each piece may leave as it goes off.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece_drops` | something of the game's own, to keep and to give back | What each piece may leave as it goes off. |

#### `self:explosions()`

What sets off the blasts of its death, one every few updates at each place about it in turn.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_explosions(explosions)`

Sets it: what sets off the blasts of its death, one every few updates at each place about it in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `explosions` | something of the game's own, to keep and to give back | What sets off the blasts of its death, one every few updates at each place about it in turn. |

#### `self:liquid_rise()`

Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first.

**Gives** height: whole number, speed: number, delay: whole number.

#### `self:set_liquid_rise(height, speed, delay)`

Sets it: where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first.

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | whole number | Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. |
| `speed` | number | Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. |
| `delay` | whole number | Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. |

#### `self:liquid_drain()`

Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first.

**Gives** height: whole number, speed: number, delay: whole number.

#### `self:set_liquid_drain(height, speed, delay)`

Sets it: where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first.

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | whole number | Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. |
| `speed` | number | Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. |
| `delay` | whole number | Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. |

#### `self:arena_hidden()`

The arena's own pictures hidden in black, and each step of their coming out of the dark.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_arena_hidden(arena_hidden)`

Sets it: the arena's own pictures hidden in black, and each step of their coming out of the dark.

| Given | Written as | What it is |
| --- | --- | --- |
| `arena_hidden` | something of the game's own, to keep and to give back | The arena's own pictures hidden in black, and each step of their coming out of the dark. |

#### `self:arena_reveal()`

The arena's colours at each step of its coming out of the dark, in order; the last stays.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:bands()`

The bands of its health, lowest first: the first it is below holds.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:phase()`

What it is doing in Norfair.

**Gives** one of "enter_arena", "select_attack", "hover_setup", "hover", "swoop_setup", "swoop_move_to_start", "swoop_aim_down", "swoop_aim_sideways", "swoop_aim_up", "swoop_climb", "swoop_recover", "wall_sweep_setup", "sweep_to_wall_behind", "sweep_to_wall_ahead", "pogo_move_to_side", "pogo_move_to_height", "pogo_fall", "pogo_rise", "grab_approach", "power_bomb_dodge", "carry_setup", "carry_move_to_anchor", "carry_rise", "carry_release", "move_to_death_spot", "death_roar", "death_explosions", "death_breakup", "death_wait", "death_finish", "death_complete".

#### `self:set_phase(phase)`

Sets it: what it is doing in Norfair.

| Given | Written as | What it is |
| --- | --- | --- |
| `phase` | one of "enter_arena", "select_attack", "hover_setup", "hover", "swoop_setup", "swoop_move_to_start", "swoop_aim_down", "swoop_aim_sideways", "swoop_aim_up", "swoop_climb", "swoop_recover", "wall_sweep_setup", "sweep_to_wall_behind", "sweep_to_wall_ahead", "pogo_move_to_side", "pogo_move_to_height", "pogo_fall", "pogo_rise", "grab_approach", "power_bomb_dodge", "carry_setup", "carry_move_to_anchor", "carry_rise", "carry_release", "move_to_death_spot", "death_roar", "death_explosions", "death_breakup", "death_wait", "death_finish", "death_complete" | What it is doing in Norfair. |

#### `self:mode()`

How its fight in Norfair stands.

**Gives** one of "not_fighting", "fighting", "power_bomb_dodge", "dying".

#### `self:set_mode(mode)`

Sets it: how its fight in Norfair stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `mode` | one of "not_fighting", "fighting", "power_bomb_dodge", "dying" | How its fight in Norfair stands. |

#### `self:band()`

The band its health is in; set as it comes into its room in Norfair, and not before.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_band(band)`

Sets it: the band its health is in; set as it comes into its room in Norfair, and not before.

| Given | Written as | What it is |
| --- | --- | --- |
| `band` | something of the game's own, to keep and to give back | The band its health is in; set as it comes into its room in Norfair, and not before. |

#### `self:timer()`

How many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop. |

#### `self:swoop_timer()`

How many more updates the leg of its swoop lasts.

**Gives** whole number.

#### `self:set_swoop_timer(swoop_timer)`

Sets it: how many more updates the leg of its swoop lasts.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_timer` | whole number | How many more updates the leg of its swoop lasts. |

#### `self:reveal_left()`

How many more updates its arena takes to come out of the dark, before which it does not take off.

**Gives** whole number.

#### `self:set_reveal_left(reveal_left)`

Sets it: how many more updates its arena takes to come out of the dark, before which it does not take off.

| Given | Written as | What it is |
| --- | --- | --- |
| `reveal_left` | whole number | How many more updates its arena takes to come out of the dark, before which it does not take off. |

#### `self:hold()`

The hold its claws have on Samus while it carries her.

**Gives** something of the game's own, to keep and to give back.

#### `self:grab_offset()`

How far from its claws it holds Samus, which draws in to nothing.

**Gives** x: number, y: number.

#### `self:set_grab_offset(x, y)`

Sets it: how far from its claws it holds Samus, which draws in to nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far from its claws it holds Samus, which draws in to nothing. Across. |
| `y` | number | How far from its claws it holds Samus, which draws in to nothing. Down. |

#### `self:target_field()`

Where it carries Samus to before it rises with her.

**Gives** x: number, y: number.

#### `self:set_target_field(x, y)`

Sets it: where it carries Samus to before it rises with her.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it carries Samus to before it rises with her. Across. |
| `y` | number | Where it carries Samus to before it rises with her. Down. |

#### `self:pogo_bounces()`

How many times it has bounced since it last breathed fire as it did.

**Gives** whole number.

#### `self:set_pogo_bounces(pogo_bounces)`

Sets it: how many times it has bounced since it last breathed fire as it did.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_bounces` | whole number | How many times it has bounced since it last breathed fire as it did. |

#### `self:pogo_way()`

The way across its bounces go.

**Gives** one of "left", "right".

#### `self:set_pogo_way(pogo_way)`

Sets it: the way across its bounces go.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_way` | one of "left", "right" | The way across its bounces go. |

#### `self:pogo_rise_gain()`

The speed down it gains each update as it rises from this bounce.

**Gives** number.

#### `self:set_pogo_rise_gain(pogo_rise_gain)`

Sets it: the speed down it gains each update as it rises from this bounce.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_rise_gain` | number | The speed down it gains each update as it rises from this bounce. |

#### `self:pogo_fall_gain()`

The speed down it gains each update as it falls to the next.

**Gives** number.

#### `self:set_pogo_fall_gain(pogo_fall_gain)`

Sets it: the speed down it gains each update as it falls to the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `pogo_fall_gain` | number | The speed down it gains each update as it falls to the next. |

#### `self:hurt_lag()`

How far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8.

**Gives** whole number.

#### `self:set_hurt_lag(hurt_lag)`

Sets it: how far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_lag` | whole number | How far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8. |

#### `self:death_lunges_made()`

How many lunges it has made with its health gone.

**Gives** whole number.

#### `self:set_death_lunges_made(death_lunges_made)`

Sets it: how many lunges it has made with its health gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_lunges_made` | whole number | How many lunges it has made with its health gone. |

#### `self:scattered_drops()`

What it scatters when it is gone.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_scattered_drops(scattered_drops)`

Sets it: what it scatters when it is gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `scattered_drops` | something of the game's own, to keep and to give back | What it scatters when it is gone. |

#### `self:drop_scatter()`

Where about it its drops are scattered.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drop_scatter(drop_scatter)`

Sets it: where about it its drops are scattered.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop_scatter` | something of the game's own, to keep and to give back | Where about it its drops are scattered. |

### ridley: what your code may give

#### `told_when_gone(self)`

The things told once it has flown off, so that the station's last moments may begin.

**Gives** something of the game's own, to keep and to give back.

#### `gone_message(self)`

What they are told.

**Gives** text.

#### `hits_times(self)`

How many times the hits its data gives it takes now: once where play is held to the cartridge's.

**Gives** whole number.

#### `hits_to_end_fight(self)`

How many hits end its fight aboard Ceres now, driving it off or killing it.

**Gives** whole number.

#### `ceres_take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

What a hit does to it aboard Ceres.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of it the hit met; its tail stops none. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what became of the hit.

#### `read_ceres_bands(self)`

Reads the bands of the hits he takes aboard Ceres.

#### `show_ceres_band(self)`

While it fights, takes the colours of the band its hits have reached; before the first its own stay.

#### `enter_ceres(self)`

Sets it up for its fight aboard Ceres.

#### `ceres_cut_fireballing_short(self)`

Aboard Ceres its fireballing may be cut short: the timeline to play instead, or none.

**Gives** text or nil: the timeline's name; none to go on breathing fire.

#### `shake_on_hitting_wall(self, proposed_x, proposed_y)`

Aboard Ceres, flying hard into the left wall shakes the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `behave_on_ceres(self)`

One update of it aboard Ceres.

#### `step_ceres_fight(self, samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it lunges at, whose low energy sends it off. |

#### `tell_gone(self)`

Tells those that wait for it that it is gone.

#### `hide_all_but_capsule(self)`

Hides all of it but the capsule, as it breaks up.

#### `ceres_swoop(self, turn, heading, next, next_updates)`

One update of a leg of its swoop, turning leftward toward a heading. Moves on to the next leg when its time is up.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading` | whole number | The heading it turns no further than, in the same, from straight down toward the right. |
| `next` | one of "liftoff_accelerating", "liftoff_decelerating", "hovering", "fireball_move", "fireball_shooting", "lunge_setup", "lunge", "swoop_setup", "swoop_move", "swoop_dive", "swoop_sweep", "swoop_climb", "swoop_final_climb", "fake_retreat_move", "fake_retreat_rising", "wait_before_retrieving", "retrieve_baby", "retreat", "retreat_delay", "handing_over", "gone", "death_roar", "death_explosions", "death_breakup", "capsule_falling", "dead" | The leg that follows. |
| `next_updates` | whole number | How many updates that leg lasts. |

#### `begin_hover(self)`

Has it hover, before chance picks its next attack.

#### `begin_retreat(self)`

Has it leave Ceres for good, up out of the room.

#### `raise_ceiling(self)`

Lets it fly up out of the room.

#### `step_baby(self)`

Moves the capsule: in its arms or its feet, or falling to the floor.

#### `read_death_values(self)`

Reads what he is given for his death.

#### `begin_exploding(self)`

Has the blasts of his death begin, the first on this update.

#### `explode(self)`

Sets off the blasts of its death, one every few updates, at places that come round in turn.

#### `break_up(self)`

Breaks it into its pieces, each flung a little to one side. Caught turning to face out of the screen, it breaks up as though it faced right, as on the cartridge.

#### `step_pieces(self)`

Moves its pieces: they slow across, fall, show on their first move and every other one after, and each goes off as it makes its last.

#### `read_norfair_values(self)`

Reads what he is given for his fight in Norfair.

#### `enter_norfair(self)`

Sets it up for its fight in Norfair.

#### `norfair_may_take_off(self)`

Whether it may take off yet in Norfair: once the room has come out of the dark.

**Gives** boolean: true once it may.

#### `behave_in_norfair(self, hurt)`

One update of it in Norfair; `hurt` says its hurt holds, which is not as long as its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether its hurt holds: it then acts only every other update. |

#### `power_bomb_is_out(self)`

Whether a power bomb of Samus's lies waiting or is going off.

**Gives** boolean: true while there is one.

#### `power_bomb(self)`

The power bomb of Samus's that lies waiting or is going off; null with none.

**Gives** shot or nil: the power bomb; none while there is none.

#### `update_intangibility(self)`

Out of the window in which it meets Samus it cannot touch or be touched.

#### `is_in_touch_window(self)`

Whether it lies in the window in which it meets Samus: from its margins left of and above the view's corner, as wide and as tall as the window, the far edges outside, and nothing above or left of the room. The display's too without TAS SYNC (about play).

**Gives** boolean: true while it can meet her.

#### `step_fight(self, samus)`

One update of its fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it fights. |

#### `select_attack(self, samus)`

Picks its next attack by what Samus is doing, and begins it at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked what they are doing and how low they are. |

#### `across(self, facing_left, turning, facing_right)`

A place across the room that depends on the way it faces: left, turning, or right.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_left` | whole number | The place when it faces left, in pixels. |
| `turning` | whole number | The place while it turns about. |
| `facing_right` | whole number | The place when it faces right. |

**Gives** whole number: the place for the way it faces now.

#### `swoop(self, turn, heading_facing_right, speed, next, next_updates)`

One update of a leg of its swoop: its heading turns, by 256ths of a step, toward an angle given for when it faces right, and its speed moves toward a speed. Returns whether the leg is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns an update, in 256ths of a 256th of a turn. |
| `heading_facing_right` | whole number | The heading it turns no further than when it faces right, in the same, from straight down toward the right; the other way about when it faces left. |
| `speed` | number | The speed it moves toward, in pixels an update. |
| `next` | one of "enter_arena", "select_attack", "hover_setup", "hover", "swoop_setup", "swoop_move_to_start", "swoop_aim_down", "swoop_aim_sideways", "swoop_aim_up", "swoop_climb", "swoop_recover", "wall_sweep_setup", "sweep_to_wall_behind", "sweep_to_wall_ahead", "pogo_move_to_side", "pogo_move_to_height", "pogo_fall", "pogo_rise", "grab_approach", "power_bomb_dodge", "carry_setup", "carry_move_to_anchor", "carry_rise", "carry_release", "move_to_death_spot", "death_roar", "death_explosions", "death_breakup", "death_wait", "death_finish", "death_complete" | The leg that follows. |
| `next_updates` | whole number | How many updates that leg lasts. |

**Gives** boolean: true once the leg is over.

#### `turn_to_face_room(self)`

Turns about, if it has its back to the middle of the room. The turn's pictures, and his facing out of the screen with them, begin an update later than any other of his timelines would: the cartridge starts the turn after two updates where it starts the rest after one, the picture he shows held meanwhile.

#### `begin_pogo(self)`

Begins its bouncing on its tail.

#### `launch_pogo(self)`

Throws it up from a bounce, by one of the four launches its health allows.

#### `choose_pogo_way(self, samus)`

Picks the way its next bounce goes: back from an edge, and otherwise nearly always toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it bounces toward. |

#### `step_pogo_tail(self)`

The tail's part in the pogo: it swings round to point down, bounces, draws up and stabs.

#### `tail_touches_terrain(self)`

Whether the end of its tail has reached the floor.

**Gives** boolean: true while it is against the floor.

#### `probe(self, at_x, at_y)`

Whether the pixel at a place is solid, a slope counting as a wall whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room. Across. |
| `at_y` | number | The place in the room. Down. |

**Gives** boolean: true for a solid pixel.

#### `can_seize(self, samus)`

Whether Samus is doing anything it can take hold of her in: not spinning, on the grapple beam (swinging, held in place by it or against a wall by it), damage boosting, or seized by Draygon.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked what state they are in. |

**Gives** boolean: true while it can take hold of her.

#### `from_claws(self, samus)`

How far Samus is from its claws, by the whole pixels each is on: the cartridge measures between the two whole places, and what part of a pixel either is at takes no part.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose middle is measured to. |

**Gives** across: whole number, down: whole number: how far across and how far down she is from them, in whole pixels.

#### `claws_reach(self, samus, across, down)`

Whether its claws are within a reach of Samus's body.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it would seize or strike, her body as large as her pose makes it. |
| `across` | whole number | How far beyond her body's side the claws may be, in pixels. |
| `down` | whole number | How far above or below her body they may be, in pixels. |

**Gives** boolean: true while she is within that reach.

#### `seize(self, samus)`

Takes hold of Samus. With its health gone that is the end of it; otherwise it carries her off.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, held as she is from now until she is let go. |

#### `step_to_death_spot(self)`

Makes for the middle of the room, where it dies.

#### `begin_carry(self)`

Begins carrying Samus up toward a side of the room.

#### `carry_samus(self, samus)`

Keeps Samus in its claws, drawing her in to them a little each update. She is put on the whole pixel the claws' whole place and her hold give, and keeps what part of a pixel she was at, as the cartridge sets only the whole of her place.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds. |

#### `let_samus_go(self)`

Lets Samus go, with a lash of its tail after her.

#### `miss_lunge(self)`

A lunge that did not take hold: with its health gone and its lunges spent it dies; otherwise it hovers, or gets out of a power bomb's way.

#### `dodge(self)`

Keeps to the corner of the room farthest from a power bomb until it is over.

#### `begin_dying(self)`

Begins its death, if its health is gone: it makes for the middle of the room.

#### `begin_death_roar(self)`

Begins its last roar, whether or not it has reached the middle of the room.

#### `leave_holding_place(self, effect, at_x, at_y)`

Leaves dust or a blast: on the cartridge each is one of the enemies' shots, which holds one of the room's places while it plays and is not made with none free, and is gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline. |
| `at_x` | number | Where in the room it plays. Across. |
| `at_y` | number | Where in the room it plays. Down. |

#### `on_ceres(self)`

Whether this is its fight aboard Ceres station, not the one in Norfair: his definition there gives him colours of his own.

**Gives** boolean.

#### `flight_bounds(self)`

The least and greatest places its middle may be, in the room's pixels.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `tail(self)`

Its tail.

**Gives** something of the game's own, to keep and to give back.

#### `revealing(self)`

Where it has got to in showing itself.

**Gives** one of "delay", "fade_in_eyes", "fade_in_body", "wait_before_roar", "wait_before_liftoff", "taking_off", "done".

#### `has_lifted_off(self)`

Whether it has left the ground and its fight has begun.

**Gives** boolean.

#### `is_turning(self)`

Whether it is turning about, facing out of the screen.

**Gives** boolean.

#### `is_roaring(self)`

Whether it is in the middle of a roar.

**Gives** boolean.

#### `claw_height(self)`

How its claws hang.

**Gives** one of "standing", "half", "extended".

#### `hit_bounds(self)`

Whether its last move was stopped by the edge of where it may fly.

**Gives** boolean.

#### `is_in_motion(self)`

Whether it flies and its tail moves; off while it is still unseen, and once it has broken up.

**Gives** boolean.

#### `is_intangible(self)`

Whether its body and tail pass through Samus and her shots.

**Gives** boolean.

#### `carries_samus(self)`

Whether it carries Samus in its claws.

**Gives** boolean.

#### `side(self)`

The way it faces, as its timelines name it.

**Gives** text.

#### `claw_position(self)`

Where its claws are.

**Gives** x: number, y: number.

#### `colours(self)`

The colours it is in.

**Gives** something of the game's own, to keep and to give back.

#### `show_own_colours(self)`

Shows the colours it is in on each of its visuals, at once. A change is worked out for a visual by the pictures it shows, so one that shows none yet is shown them once it does.

#### `place_pose(self)`

Puts the parts of it that can be touched and shot where the pose it shows has them.

#### `meet_shots_with_tail_armour(self)`

Tries her shots against the armour of his tail where the tail now lies, as the cartridge does once his tail has moved, late in his own turn: the tip and the joint behind it stop the first shot that reaches them, unless he passes through her shots altogether just then.

#### `is_tail_armour(self, part)`

Whether a part of it is one of the armoured places of its tail.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for an armoured place.

#### `behave_as(self, hurt)`

One update of it, in its hurt or out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether it is in its hurt, which tells in Norfair alone. |

#### `on_opening_roar(self)`

Called as its roar begins, before it takes off.

#### `may_take_off(self)`

Whether it may take off yet, asked each update once its roar has begun.

**Gives** boolean: true once it may.

#### `on_lift_off(self)`

Called as it leaves the ground.

#### `cut_fireballing_short(self)`

Asked at the points where its fireballing may be cut short: the timeline to play instead, or none.

**Gives** text or nil: the timeline's name; none to go on breathing fire.

#### `step_reveal(self)`

Its showing itself, one update of it. Its fight calls this until it has lifted off.

#### `on_own_cue(self, cue)`

Called for a cue that is not one both fights share.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `muzzle(self)`

Where its fireballs leave its mouth.

**Gives** x: number, y: number.

#### `aim_fireball(self)`

Aims its next fireball at Samus, within the arc ahead of and below it. Angles here are in 256ths of a turn from straight down, growing toward the right: the cartridge's aim a quarter turn on.

#### `along_heading(self, speed_in256ths, heading)`

A speed in 256ths of a pixel split along a heading from straight down toward the right, as the cartridge splits it: across by the heading's sine, down by the sine a quarter turn on.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_in256ths` | whole number | The speed, in 256ths of a pixel an update. |
| `heading` | whole number | The heading, in 256ths of a turn. |

**Gives** x: number, y: number: the speed across and down.

#### `in256ths(self, distance)`

A distance in the 256ths of a pixel the cartridge holds a speed in, what is finer dropped.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The distance, or a speed an update. |

**Gives** whole number: the distance in whole 256ths of a pixel.

#### `play_facing(self, timeline)`

Starts it on a timeline that has one for each way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name without its "_left" or "_right". |

#### `fly_toward(self, target_x, target_y, divisor, reversal_boost)`

Pulls its speed toward a place, each way by a step that grows with the distance, the smaller the divisor the harder; a speed carrying it away from the place is checked first.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, whose whole pixels are asked. Across. |
| `target_y` | number | The place in the room, whose whole pixels are asked. Down. |
| `divisor` | whole number | What the distance is divided by, held between 1 and 16: the step is a 256th of a pixel for each pixel that gives. |
| `reversal_boost` | number | What more is taken off a speed carrying it away from the place; none unless given. |

#### `seek(self, speed, at, target, divisor, reversal_boost)`

Its speed one way after this update's pull toward a place: a step toward it, and for a speed carrying it away another, a check of a thirty-second of a pixel and the boost besides, up to its fastest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed that way now. |
| `at` | whole number | Where it is that way, in whole pixels. |
| `target` | whole number | Where the place is that way, in whole pixels; already there, its speed stays as it is. |
| `divisor` | whole number | What the distance is divided by to give the step, in 256ths of a pixel. |
| `reversal_boost` | number | What more is taken off a speed carrying it away. |

**Gives** number: its speed after the pull.

#### `fly_plainly_toward(self, target_x, target_y, divisor)`

Pulls its speed toward a place as fly toward does, but more simply: a speed carrying it away from the place is checked by three steps and no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, whose whole pixels are asked. Across. |
| `target_y` | number | The place in the room, whose whole pixels are asked. Down. |
| `divisor` | whole number | What the distance is divided by, held between 1 and 16: the step is a 256th of a pixel for each pixel that gives. |

#### `seek_plainly(self, speed, at, target, divisor)`

Its speed one way after this update's plain pull toward a place: a step toward it, or three where its speed carries it away, up to its fastest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed that way now. |
| `at` | whole number | Where it is that way, in whole pixels. |
| `target` | whole number | Where the place is that way, in whole pixels; already there, its speed stays as it is. |
| `divisor` | whole number | What the distance is divided by to give the step, in 256ths of a pixel. |

**Gives** number: its speed after the pull.

#### `set_swoop_speed(self, turn, clockwise, target, speed)`

Sets its speed along a heading that turns toward a target and stops there, with its speed moving toward a speed. Headings are in 256ths of a 256th of a turn, from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How far its heading turns this update. |
| `clockwise` | boolean | Whether it turns from straight down toward the left, or toward the right. |
| `target` | whole number | The heading it turns no further than. |
| `speed` | number | The speed it moves toward, by an eighth of a pixel an update. |

#### `swoop_heading(self)`

The heading of its swoop.

**Gives** whole number.

#### `is_near(self, place_x, place_y, reach_across, reach_down)`

Whether its middle is within a reach of a place, allowing for its own size.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The place in the room. Across. |
| `place_y` | number | The place in the room. Down. |
| `reach_across` | whole number | How far past half its body's width the place may lie across, in pixels. |
| `reach_down` | whole number | How far past half its body's height the place may lie up or down, in pixels. |

**Gives** boolean: true while it is within the reach.

#### `step_body(self)`

Moves it by its speed, stopping it dead at the edges of where it may fly, beats its wings, and moves its tail. Its fight calls this each update that it is in motion.

#### `on_moving(self, proposed_x, proposed_y)`

Called as it is about to move to a place, before the edges of where it may fly have stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `beat_wings(self)`

Its wings beat by a count that runs down faster the faster it flies, and faster still when it climbs.

#### `steer_tail(self)`

Steers the tail by what it is doing: as it sways and lashes, or through its part in the pogo.

#### `steer_tail_plainly(self)`

Steers the tail as it sways and lashes.

#### `tail_may_whip(self)`

Whether it is fighting, so that its tail may lash out.

**Gives** boolean.

#### `aim_tail_whip(self, turns_beyond)`

Aims a lash of its tail at Samus, or at a missile of hers that is close to its tip.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns_beyond` | whole number | How many whole turns the lash goes round beyond the way straight to its aim: none, or -1 for one less. |

#### `step_tail(self)`

Steers the tail, hangs it from the body, shows it, and lets its tip hurt Samus.

#### `tail_tip_picture(self)`

Which of its tail tip's pictures shows, by the way the tip points.

**Gives** whole number.

#### `bind_tail(self)`

Gives each link of its tail the visual that shows it, and its tip and the link before the tip the armoured places that stop shots there.
