# What the game offers mods' code: ridley

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ridley

Ridley. It fights twice, aboard Ceres station and in its lair in Norfair, and is one enemy set up for one or the other. Both fights share what is here: a body that flies with a weight of its own, wings that beat faster the faster it goes, a tail that sways and lashes, fireballs from its mouth, the way it first shows itself, eyes in the dark and then the rest, and the way it dies, which has a file of its own. What it does with them in each fight is told beside this, a file for each.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ridley: what you can call

#### `self:pieces_still_fall()`

Whether any of the pieces he broke into is still falling.

**Gives** boolean.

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

#### `self:leave_holding_place(effect, at_x, at_y)`

Leaves dust or a blast: on the cartridge each is one of the enemies' shots, which holds one of the room's places while it plays and is not made with none free, and is gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline. |
| `at_x` | number | Where in the room it plays. Across. |
| `at_y` | number | Where in the room it plays. Down. |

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

#### `self:set_tail(tail)`

Sets it: its tail.

| Given | Written as | What it is |
| --- | --- | --- |
| `tail` | something of the game's own, to keep and to give back | Its tail. |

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

Whether it carries Samus in its claws. It does only in the fight that has it catch her.

**Gives** boolean.

#### `self:side()`

The way it faces, as its timelines name it.

**Gives** text.

#### `self:claw_position()`

Where its claws are.

**Gives** x: number, y: number.

#### `self:read_fight_values()`

Reads what its data gives the fight it is in alone, once what both fights share is read.

#### `self:colours()`

The colours it is in.

**Gives** something of the game's own, to keep and to give back.

#### `self:fight_colours()`

The colours its fight has it in, once it has shown itself: those of the look of its health.

**Gives** something of the game's own, to keep and to give back.

#### `self:show_own_colours()`

Shows the colours it is in on each of its visuals, at once. A change is worked out for a visual by the pictures it shows, so one that shows none yet is shown them once it does.

#### `self:place_pose()`

Puts the parts of it that can be touched and shot where the pose it shows has them.

#### `self:is_tail_armour(part)`

Whether a part of it is one of the armoured places of its tail.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for an armoured place.

#### `self:enter_fight()`

Sets it up for the fight it is in, as it comes into its room, before it is hidden in the dark.

#### `self:behave_as(hurt)`

One update of it, in its hurt or out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether it is in its hurt, which tells in Norfair alone. |

#### `self:behave_fight(hurt)`

One update of the fight it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether it is in its hurt. |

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

#### `self:after_tail_moved()`

Called once its tail has moved, late in its turn.

#### `self:on_moving(proposed_x, proposed_y)`

Called as it is about to move to a place, before the edges of where it may fly have stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `self:beat_wings()`

Its wings beat by a count that runs down faster the faster it flies, and faster still when it climbs.

#### `self:steer_tail()`

Steers the tail by what it is doing: as it sways and lashes, unless its fight has it do more.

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

### ridley: what your code may give

#### `pieces_still_fall(self)`

Whether any of the pieces he broke into is still falling.

**Gives** boolean.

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

#### `leave_holding_place(self, effect, at_x, at_y)`

Leaves dust or a blast: on the cartridge each is one of the enemies' shots, which holds one of the room's places while it plays and is not made with none free, and is gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline. |
| `at_x` | number | Where in the room it plays. Across. |
| `at_y` | number | Where in the room it plays. Down. |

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

Whether it carries Samus in its claws. It does only in the fight that has it catch her.

**Gives** boolean.

#### `side(self)`

The way it faces, as its timelines name it.

**Gives** text.

#### `claw_position(self)`

Where its claws are.

**Gives** x: number, y: number.

#### `read_fight_values(self)`

Reads what its data gives the fight it is in alone, once what both fights share is read.

#### `colours(self)`

The colours it is in.

**Gives** something of the game's own, to keep and to give back.

#### `fight_colours(self)`

The colours its fight has it in, once it has shown itself: those of the look of its health.

**Gives** something of the game's own, to keep and to give back.

#### `show_own_colours(self)`

Shows the colours it is in on each of its visuals, at once. A change is worked out for a visual by the pictures it shows, so one that shows none yet is shown them once it does.

#### `place_pose(self)`

Puts the parts of it that can be touched and shot where the pose it shows has them.

#### `is_tail_armour(self, part)`

Whether a part of it is one of the armoured places of its tail.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for an armoured place.

#### `enter_fight(self)`

Sets it up for the fight it is in, as it comes into its room, before it is hidden in the dark.

#### `behave_as(self, hurt)`

One update of it, in its hurt or out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether it is in its hurt, which tells in Norfair alone. |

#### `behave_fight(self, hurt)`

One update of the fight it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether it is in its hurt. |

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

#### `after_tail_moved(self)`

Called once its tail has moved, late in its turn.

#### `on_moving(self, proposed_x, proposed_y)`

Called as it is about to move to a place, before the edges of where it may fly have stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `proposed_x` | number | Where its speed would take it, were nothing to stop it. Across. |
| `proposed_y` | number | Where its speed would take it, were nothing to stop it. Down. |

#### `beat_wings(self)`

Its wings beat by a count that runs down faster the faster it flies, and faster still when it climbs.

#### `steer_tail(self)`

Steers the tail by what it is doing: as it sways and lashes, unless its fight has it do more.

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
