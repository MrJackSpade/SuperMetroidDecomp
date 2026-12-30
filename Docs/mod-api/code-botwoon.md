# What the game offers mods' code: botwoon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## botwoon

Botwoon: a serpent that lives in a wall full of holes. It weaves out of one hole and into another along set paths, its long body following exactly where its head went, and now and then stops with its head out to spit a fan of acid at Samus. Only its head can be hurt. As it weakens it moves and spits faster. Killed, it falls to the floor piece by piece, and the wall it lived in crumbles.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### botwoon: what you can call

#### `self:curve()`

The speed curve its falls follow.

**Gives** something of the game's own, to keep and to give back.

#### `self:fall_body()`

Lets its body fall, each segment after its own wait, the one nearest the head first.

#### `self:explode(at_x, at_y)`

Leaves an explosion, with its sound.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room, whose whole pixels alone are taken. Across. |
| `at_y` | number | Where in the room, whose whole pixels alone are taken. Down. |

#### `self:head_is_tangible()`

Whether its head meets shots and Samus. It starts hidden and out of reach; its head is put in reach or out of it as it moves outside the wall or inside it, put in reach as it stops to spit, and put out of reach by any hit that finds it at no health and as it lands dead. Dying, its head can so be hit again whenever it moves outside the wall, until the next hit, as on the cartridge. The segments of its body out of the wall meet shots all the same, the old game's segments being things of their own.

**Gives** boolean.

#### `self:show_head_tangible()`

Switches its head's hurtbox on or off as its head meets shots or not.

#### `self:put_head_out_of_reach_if_dead()`

Puts its head out of reach after a hit or a touch that finds it at no health.

#### `self:step_head()`

Moves what its head is doing on by one update.

#### `self:set_head_depth(depth)`

Puts its head in front of or behind the rest of what is drawn; its body keeps its own place.

| Given | Written as | What it is |
| --- | --- | --- |
| `depth` | whole number | The depth its head is drawn at, one of room depth's. |

#### `self:way_of(across, down, nearest?)`

The name of the way an offset points, of eight: the nearest of them where that is asked for, as its aim takes it, and otherwise the one it has last turned past going clockwise, as its head and body take theirs as they move.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right the offset goes, in pixels; left where it is negative. |
| `down` | whole number | How far down the offset goes, in pixels; up where it is negative. |
| `nearest` | boolean; may be left out | Whether the nearest way is taken, in place of the last one turned past. |

**Gives** text: the way's name, as its timelines are named.

#### `self:choose()`

Decides what comes next once a movement is done: another path, or a stop to spit.

#### `self:choose_path()`

Picks its next path by chance, from where it is to another hole, and sets how fast it now goes.

#### `self:move_one_update()`

Moves its head one update, records where it went, and brings its body along behind.

#### `self:hole_reach(distance)`

A distance to its hole as its aim reads it: held within 255 either way, except that 256 left or up is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far the hole is from its head along one axis, in pixels, right or down positive. |

**Gives** whole number: the distance as its aim reads it.

#### `self:detect_hole()`

Notes when its head passes through the mouth of a hole, going in or coming out.

#### `self:begin_wall_fall()`

Starts the wall coming down: what it tells of its room sets its crumble off, and what it held scatters out.

#### `self:hold_wall()`

Counts one update of the hold before the wall's first row crumbles, the update its fall begins on among them as the crumble itself counts it, and as the hold runs out tells what is told then: the wall stands in the view's way for as long as it stands whole.

#### `self:wall_fall()`

Moves the wall's fall on by one update: explosions work down it, and at the end the fight is over.

#### `self:told_when_wall_falls()`

The things told as the first row of its wall crumbles, so that the view may go on past it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_wall_falls(told_when_wall_falls)`

Sets it: the things told as the first row of its wall crumbles, so that the view may go on past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_wall_falls` | something of the game's own, to keep and to give back | The things told as the first row of its wall crumbles, so that the view may go on past it. |

#### `self:wall_falls_message()`

What they are told.

**Gives** text.

#### `self:set_wall_falls_message(wall_falls_message)`

Sets it: what they are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_falls_message` | text | What they are told. |

#### `self:told_of_room()`

What changes its room for it. It is told "wall_falls" as its wall begins to fall: the wall starts to crumble.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_room(told_of_room)`

Sets it: what changes its room for it. It is told "wall_falls" as its wall begins to fall: the wall starts to crumble.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_room` | something of the game's own, to keep and to give back | What changes its room for it. It is told "wall_falls" as its wall begins to fall: the wall starts to crumble. |

#### `self:body_trail()`

The places its head has been, which its body follows.

**Gives** something of the game's own, to keep and to give back.

#### `self:shaded(picture)`

A picture's path with the set of its pictures it shows put where the path leaves room for one.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The path as a timeline gives it, "{shade}" standing where the set's name goes. |

**Gives** text: the picture's path, with no room left in it.

#### `self:is_there(segment)`

Whether a segment of its body is there: whether the room had a place for it, landed or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `segment` | whole number | The segment's number, counted from the tail. |

**Gives** boolean: true for a segment that is there.

#### `self:show_body()`

Puts each segment of its body where it is, pointing at the one ahead of it.

#### `self:holes()`

The places of its four holes, in the room's pixels: left, bottom, top, right.

**Gives** table, a list of table of `x`, `y`.

#### `self:paths()`

Every path it may take, as its data gives them.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:body_field()`

Its body: a chain of segments that follow its head along the way it came (chain trail), the tail link 0 and the one behind the head the last. It places them itself, since a segment the room had no place for is not there and those behind it stay where they were, and since each goes into or comes out of the wall as it reaches the mouth of the hole the head passed. It is made as its values are read, of as many segments as they give and with a trail as long (read values): nothing reads it before.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_body_field(body_field)`

Sets it: its body: a chain of segments that follow its head along the way it came (chain trail), the tail link 0 and the one behind the head the last. It places them itself, since a segment the room had no place for is not there and those behind it stay where they were, and since each goes into or comes out of the wall as it reaches the mouth of the hole the head passed. It is made as its values are read, of as many segments as they give and with a trail as long (read values): nothing reads it before.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_field` | something of the game's own, to keep and to give back | Its body: a chain of segments that follow its head along the way it came (chain trail), the tail link 0 and the one behind the head the last. It places them itself, since a segment the room had no place for is not there and those behind it stay where they were, and since each goes into or comes out of the wall as it reaches the mouth of the hole the head passed. It is made as its values are read, of as many segments as they give and with a trail as long (read values): nothing reads it before. |

#### `self:head_trail()`

Where its head was on each of the last steps it followed its movement, as many as its values give, the newest first: its head points from the oldest to where it is. Made as its values are read.

**Gives** table, a list of table of `x`, `y`.

#### `self:set_head_trail(head_trail)`

Sets it: where its head was on each of the last steps it followed its movement, as many as its values give, the newest first: its head points from the oldest to where it is. Made as its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_trail` | table, a list of table of `x`, `y` | Where its head was on each of the last steps it followed its movement, as many as its values give, the newest first: its head points from the oldest to where it is. Made as its values are read. |

#### `self:segments()`

Each segment of its body, a shot of its own as on the cartridge, holding a place among the room's places for what enemies launch. Null for a segment the room had no place for, which is not there at all, and for one that has landed and handed its place to its explosion. They are taken from behind the head back, so those that got one are always the nearest the head. Made as its values are read.

**Gives** table, a list of botwoon_segment.

#### `self:set_segments(segments)`

Sets it: each segment of its body, a shot of its own as on the cartridge, holding a place among the room's places for what enemies launch. Null for a segment the room had no place for, which is not there at all, and for one that has landed and handed its place to its explosion. They are taken from behind the head back, so those that got one are always the nearest the head. Made as its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `segments` | table, a list of botwoon_segment | Each segment of its body, a shot of its own as on the cartridge, holding a place among the room's places for what enemies launch. Null for a segment the room had no place for, which is not there at all, and for one that has landed and handed its place to its explosion. They are taken from behind the head back, so those that got one are always the nearest the head. Made as its values are read. |

#### `self:health_shades()`

The sets of its pictures it is shown in as it weakens, each once its health is below the amount given with it.

**Gives** table, a list of table of `below`, `shade`.

#### `self:shown()`

The number in health shades of the set of pictures it is shown in; -1 before the first.

**Gives** whole number.

#### `self:set_shown(shown)`

Sets it: the number in health shades of the set of pictures it is shown in; -1 before the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | whole number | The number in health shades of the set of pictures it is shown in; -1 before the first. |

#### `self:shade()`

The name of the set of pictures it is shown in, put into its pictures' paths.

**Gives** text.

#### `self:set_shade(shade)`

Sets it: the name of the set of pictures it is shown in, put into its pictures' paths.

| Given | Written as | What it is |
| --- | --- | --- |
| `shade` | text | The name of the set of pictures it is shown in, put into its pictures' paths. |

#### `self:ripple()`

The timeline whose step every segment of its body shows, so that they ripple together; null until it is in its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_ripple(ripple?)`

Sets it: the timeline whose step every segment of its body shows, so that they ripple together; null until it is in its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `ripple` | something of the game's own, to keep and to give back; may be left out | The timeline whose step every segment of its body shows, so that they ripple together; null until it is in its room. |

#### `self:phase()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:head()`

What its head is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:death()`

How far its death has gone.

**Gives** one of "alive", "awaiting_tail_exit", "dying".

#### `self:set_death(death)`

Sets it: how far its death has gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | one of "alive", "awaiting_tail_exit", "dying" | How far its death has gone. |

#### `self:wait()`

The updates left before it first moves, and later before its head falls.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left before it first moves, and later before its head falls.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left before it first moves, and later before its head falls. |

#### `self:stage()`

How hurt it is, as the number of one of its stages: settled as it chooses a path in the open.

**Gives** whole number.

#### `self:set_stage(stage)`

Sets it: how hurt it is, as the number of one of its stages: settled as it chooses a path in the open.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | How hurt it is, as the number of one of its stages: settled as it chooses a path in the open. |

#### `self:starting_health()`

The health it began with, by whose half and quarter its stage is settled.

**Gives** whole number.

#### `self:set_starting_health(starting_health)`

Sets it: the health it began with, by whose half and quarter its stage is settled.

| Given | Written as | What it is |
| --- | --- | --- |
| `starting_health` | whole number | The health it began with, by whose half and quarter its stage is settled. |

#### `self:segment_fall_wait()`

How many more updates each segment waits before it falls, once it is dying. This and the three after it are made as its values are read, one place for each segment.

**Gives** table, a list of whole number.

#### `self:set_segment_fall_wait(segment_fall_wait)`

Sets it: how many more updates each segment waits before it falls, once it is dying. This and the three after it are made as its values are read, one place for each segment.

| Given | Written as | What it is |
| --- | --- | --- |
| `segment_fall_wait` | table, a list of whole number | How many more updates each segment waits before it falls, once it is dying. This and the three after it are made as its values are read, one place for each segment. |

#### `self:segment_fall_place()`

How far along the speed curve each segment's fall has come, in 256ths of a mark.

**Gives** table, a list of whole number.

#### `self:set_segment_fall_place(segment_fall_place)`

Sets it: how far along the speed curve each segment's fall has come, in 256ths of a mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `segment_fall_place` | table, a list of whole number | How far along the speed curve each segment's fall has come, in 256ths of a mark. |

#### `self:segment_fall_part()`

The part of a pixel each falling segment has fallen beyond the whole pixel it is shown at.

**Gives** table, a list of whole number.

#### `self:set_segment_fall_part(segment_fall_part)`

Sets it: the part of a pixel each falling segment has fallen beyond the whole pixel it is shown at.

| Given | Written as | What it is |
| --- | --- | --- |
| `segment_fall_part` | table, a list of whole number | The part of a pixel each falling segment has fallen beyond the whole pixel it is shown at. |

#### `self:segment_landed()`

Whether each segment has fallen to the floor and blown up.

**Gives** table, a list of boolean.

#### `self:set_segment_landed(segment_landed)`

Sets it: whether each segment has fallen to the floor and blown up.

| Given | Written as | What it is |
| --- | --- | --- |
| `segment_landed` | table, a list of boolean | Whether each segment has fallen to the floor and blown up. |

#### `self:curve_field()`

The speeds its falls follow; null until it is in its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve_field(curve_field?)`

Sets it: the speeds its falls follow; null until it is in its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve_field` | something of the game's own, to keep and to give back; may be left out | The speeds its falls follow; null until it is in its room. |

#### `self:head_fall_place()`

How far along the speed curve its head's fall has come, in 256ths of a mark.

**Gives** whole number.

#### `self:set_head_fall_place(head_fall_place)`

Sets it: how far along the speed curve its head's fall has come, in 256ths of a mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_fall_place` | whole number | How far along the speed curve its head's fall has come, in 256ths of a mark. |

#### `self:spit_cooldown()`

The updates left before its head follows its movement again after a volley.

**Gives** whole number of updates left.

#### `self:set_spit_cooldown(spit_cooldown)`

Sets it: the updates left before its head follows its movement again after a volley.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit_cooldown` | whole number of updates left | The updates left before its head follows its movement again after a volley. |

#### `self:spit_angle()`

The angle to Samus its volley is spread about, taken as its head turns to her.

**Gives** whole number.

#### `self:set_spit_angle(spit_angle)`

Sets it: the angle to Samus its volley is spread about, taken as its head turns to her.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit_angle` | whole number | The angle to Samus its volley is spread about, taken as its head turns to her. |

#### `self:head_tangible()`

What head is tangible tells of.

**Gives** boolean.

#### `self:set_head_tangible(head_tangible)`

Sets it: what head is tangible tells of.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_tangible` | boolean | What head is tangible tells of. |

#### `self:target_hole()`

The number of the hole it is making for, or last came to.

**Gives** whole number.

#### `self:set_target_hole(target_hole)`

Sets it: the number of the hole it is making for, or last came to.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_hole` | whole number | The number of the hole it is making for, or last came to. |

#### `self:path()`

The path it is on or was last on; null before its first.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_path(path?)`

Sets it: the path it is on or was last on; null before its first.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | something of the game's own, to keep and to give back; may be left out | The path it is on or was last on; null before its first. |

#### `self:path_backward()`

Whether it takes its path from its end to its start, as it may inside the wall.

**Gives** boolean.

#### `self:set_path_backward(path_backward)`

Sets it: whether it takes its path from its end to its start, as it may inside the wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `path_backward` | boolean | Whether it takes its path from its end to its start, as it may inside the wall. |

#### `self:path_step()`

The number of the path's step it takes next.

**Gives** whole number.

#### `self:set_path_step(path_step)`

Sets it: the number of the path's step it takes next.

| Given | Written as | What it is |
| --- | --- | --- |
| `path_step` | whole number | The number of the path's step it takes next. |

#### `self:toward_hole()`

Whether it moves straight for its hole's mouth in place of following a path.

**Gives** boolean.

#### `self:set_toward_hole(toward_hole)`

Sets it: whether it moves straight for its hole's mouth in place of following a path.

| Given | Written as | What it is |
| --- | --- | --- |
| `toward_hole` | boolean | Whether it moves straight for its hole's mouth in place of following a path. |

#### `self:finished()`

Whether the movement it was making is done: the path's steps all taken, or the hole's mouth passed.

**Gives** boolean.

#### `self:set_finished(finished)`

Sets it: whether the movement it was making is done: the path's steps all taken, or the hole's mouth passed.

| Given | Written as | What it is |
| --- | --- | --- |
| `finished` | boolean | Whether the movement it was making is done: the path's steps all taken, or the hole's mouth passed. |

#### `self:inside_hole()`

Whether its head is inside the wall.

**Gives** boolean.

#### `self:set_inside_hole(inside_hole)`

Sets it: whether its head is inside the wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `inside_hole` | boolean | Whether its head is inside the wall. |

#### `self:was_inside_hole()`

Whether its head was inside the wall when last it had passed a mouth: another answer than inside hole says that it has just passed one.

**Gives** boolean.

#### `self:set_was_inside_hole(was_inside_hole)`

Sets it: whether its head was inside the wall when last it had passed a mouth: another answer than inside hole says that it has just passed one.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_inside_hole` | boolean | Whether its head was inside the wall when last it had passed a mouth: another answer than inside hole says that it has just passed one. |

#### `self:hole_latch()`

Whether its head has passed a hole's mouth that its tail has yet to: no other passing is looked for until it is cleared.

**Gives** boolean.

#### `self:set_hole_latch(hole_latch)`

Sets it: whether its head has passed a hole's mouth that its tail has yet to: no other passing is looked for until it is cleared.

| Given | Written as | What it is |
| --- | --- | --- |
| `hole_latch` | boolean | Whether its head has passed a hole's mouth that its tail has yet to: no other passing is looked for until it is cleared. |

#### `self:first_action()`

Whether it has yet to make its first choice, which is always to take a path.

**Gives** boolean.

#### `self:set_first_action(first_action)`

Sets it: whether it has yet to make its first choice, which is always to take a path.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_action` | boolean | Whether it has yet to make its first choice, which is always to take a path. |

#### `self:tail_exited()`

Whether its tail has come out of the wall with its head outside: dead, it falls once this is so.

**Gives** boolean.

#### `self:set_tail_exited(tail_exited)`

Sets it: whether its tail has come out of the wall with its head outside: dead, it falls once this is so.

| Given | Written as | What it is |
| --- | --- | --- |
| `tail_exited` | boolean | Whether its tail has come out of the wall with its head outside: dead, it falls once this is so. |

#### `self:saved_ring()`

The place in its trail at which its head last passed a hole's mouth, where each segment goes in or comes out in turn; null when all have passed.

**Gives** whole number or nil.

#### `self:set_saved_ring(saved_ring?)`

Sets it: the place in its trail at which its head last passed a hole's mouth, where each segment goes in or comes out in turn; null when all have passed.

| Given | Written as | What it is |
| --- | --- | --- |
| `saved_ring` | whole number; may be left out | The place in its trail at which its head last passed a hole's mouth, where each segment goes in or comes out in turn; null when all have passed. |

#### `self:wall_crumble()`

The change to the terrain that brings its wall down; null until its values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_wall_crumble(wall_crumble?)`

Sets it: the change to the terrain that brings its wall down; null until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_crumble` | something of the game's own, to keep and to give back; may be left out | The change to the terrain that brings its wall down; null until its values are read. |

#### `self:wall_age()`

How many updates its wall has been coming down for, by which the explosions work down it.

**Gives** whole number.

#### `self:set_wall_age(wall_age)`

Sets it: how many updates its wall has been coming down for, by which the explosions work down it.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_age` | whole number | How many updates its wall has been coming down for, by which the explosions work down it. |

#### `self:wall_crumble_hold()`

How many updates the crumble waits before its first row goes, as its data gives it.

**Gives** whole number.

#### `self:set_wall_crumble_hold(wall_crumble_hold)`

Sets it: how many updates the crumble waits before its first row goes, as its data gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_crumble_hold` | whole number | How many updates the crumble waits before its first row goes, as its data gives it. |

#### `self:wall_held_for()`

How many updates of that wait are left once the wall has begun to fall.

**Gives** whole number.

#### `self:set_wall_held_for(wall_held_for)`

Sets it: how many updates of that wait are left once the wall has begun to fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_held_for` | whole number | How many updates of that wait are left once the wall has begun to fall. |

#### `self:wall_open()`

Whether the wall's first row has gone, and what is told of it has been.

**Gives** boolean.

#### `self:set_wall_open(wall_open)`

Sets it: whether the wall's first row has gone, and what is told of it has been.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_open` | boolean | Whether the wall's first row has gone, and what is told of it has been. |

#### `self:large_in()`

How many updates until the next explosion on the falling wall.

**Gives** whole number.

#### `self:set_large_in(large_in)`

Sets it: how many updates until the next explosion on the falling wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `large_in` | whole number | How many updates until the next explosion on the falling wall. |

#### `self:small_in()`

How many updates until the next two puffs of smoke on the falling wall.

**Gives** whole number.

#### `self:set_small_in(small_in)`

Sets it: how many updates until the next two puffs of smoke on the falling wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `small_in` | whole number | How many updates until the next two puffs of smoke on the falling wall. |

### botwoon: what your code may give

#### `curve(self)`

The speed curve its falls follow.

**Gives** something of the game's own, to keep and to give back.

#### `fall_body(self)`

Lets its body fall, each segment after its own wait, the one nearest the head first.

#### `explode(self, at_x, at_y)`

Leaves an explosion, with its sound.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room, whose whole pixels alone are taken. Across. |
| `at_y` | number | Where in the room, whose whole pixels alone are taken. Down. |

#### `head_is_tangible(self)`

Whether its head meets shots and Samus. It starts hidden and out of reach; its head is put in reach or out of it as it moves outside the wall or inside it, put in reach as it stops to spit, and put out of reach by any hit that finds it at no health and as it lands dead. Dying, its head can so be hit again whenever it moves outside the wall, until the next hit, as on the cartridge. The segments of its body out of the wall meet shots all the same, the old game's segments being things of their own.

**Gives** boolean.

#### `show_head_tangible(self)`

Switches its head's hurtbox on or off as its head meets shots or not.

#### `put_head_out_of_reach_if_dead(self)`

Puts its head out of reach after a hit or a touch that finds it at no health.

#### `step_head(self)`

Moves what its head is doing on by one update.

#### `set_head_depth(self, depth)`

Puts its head in front of or behind the rest of what is drawn; its body keeps its own place.

| Given | Written as | What it is |
| --- | --- | --- |
| `depth` | whole number | The depth its head is drawn at, one of room depth's. |

#### `way_of(self, across, down, nearest)`

The name of the way an offset points, of eight: the nearest of them where that is asked for, as its aim takes it, and otherwise the one it has last turned past going clockwise, as its head and body take theirs as they move.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right the offset goes, in pixels; left where it is negative. |
| `down` | whole number | How far down the offset goes, in pixels; up where it is negative. |
| `nearest` | boolean | Whether the nearest way is taken, in place of the last one turned past. |

**Gives** text: the way's name, as its timelines are named.

#### `choose(self)`

Decides what comes next once a movement is done: another path, or a stop to spit.

#### `choose_path(self)`

Picks its next path by chance, from where it is to another hole, and sets how fast it now goes.

#### `move_one_update(self)`

Moves its head one update, records where it went, and brings its body along behind.

#### `hole_reach(self, distance)`

A distance to its hole as its aim reads it: held within 255 either way, except that 256 left or up is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far the hole is from its head along one axis, in pixels, right or down positive. |

**Gives** whole number: the distance as its aim reads it.

#### `detect_hole(self)`

Notes when its head passes through the mouth of a hole, going in or coming out.

#### `begin_wall_fall(self)`

Starts the wall coming down: what it tells of its room sets its crumble off, and what it held scatters out.

#### `hold_wall(self)`

Counts one update of the hold before the wall's first row crumbles, the update its fall begins on among them as the crumble itself counts it, and as the hold runs out tells what is told then: the wall stands in the view's way for as long as it stands whole.

#### `wall_fall(self)`

Moves the wall's fall on by one update: explosions work down it, and at the end the fight is over.

#### `told_when_wall_falls(self)`

The things told as the first row of its wall crumbles, so that the view may go on past it.

**Gives** something of the game's own, to keep and to give back.

#### `wall_falls_message(self)`

What they are told.

**Gives** text.

#### `told_of_room(self)`

What changes its room for it. It is told "wall_falls" as its wall begins to fall: the wall starts to crumble.

**Gives** something of the game's own, to keep and to give back.

#### `body_trail(self)`

The places its head has been, which its body follows.

**Gives** something of the game's own, to keep and to give back.

#### `shaded(self, picture)`

A picture's path with the set of its pictures it shows put where the path leaves room for one.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The path as a timeline gives it, "{shade}" standing where the set's name goes. |

**Gives** text: the picture's path, with no room left in it.

#### `is_there(self, segment)`

Whether a segment of its body is there: whether the room had a place for it, landed or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `segment` | whole number | The segment's number, counted from the tail. |

**Gives** boolean: true for a segment that is there.

#### `show_body(self)`

Puts each segment of its body where it is, pointing at the one ahead of it.
