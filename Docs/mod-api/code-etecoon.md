# What the game offers mods' code: etecoon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## etecoon

One of the three Etecoons that show Samus the wall jump. It sleeps until she comes level with it, flexes, hops, and when she is near runs to the shaft and climbs it, kicking off one wall and then the other. At the top it hops in place to show how it is done; by its route, it may hop on for ever, run off on a long leap across the gap when Samus comes close, or come back down and climb again. Asleep or flexing, it does nothing while a door's passage lasts.

It has all a [creature](code-creature.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### etecoon: what you can call

#### `self:route()`

What it does once it has climbed the shaft.

**Gives** one of "run_left_to_teaching_start", "run_right_to_teaching_start", "teach_at_once".

#### `self:set_route(route)`

Sets it: what it does once it has climbed the shaft.

| Given | Written as | What it is |
| --- | --- | --- |
| `route` | one of "run_left_to_teaching_start", "run_right_to_teaching_start", "teach_at_once" | What it does once it has climbed the shaft. |

#### `self:cries_on_waking()`

Whether it cries the Etecoons' theme, the item obtained melody, as it wakes: the one that runs left to where the lesson is given, as on the cartridge.

**Gives** boolean.

#### `self:first_teaching_x()`

How far across the room, in pixels, the first lesson is given.

**Gives** whole number.

#### `self:set_first_teaching_x(first_teaching_x)`

Sets it: how far across the room, in pixels, the first lesson is given.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_teaching_x` | whole number | How far across the room, in pixels, the first lesson is given. |

#### `self:run_start_x()`

Where its runs to the right start their leaps.

**Gives** whole number.

#### `self:set_run_start_x(run_start_x)`

Sets it: where its runs to the right start their leaps.

| Given | Written as | What it is |
| --- | --- | --- |
| `run_start_x` | whole number | Where its runs to the right start their leaps. |

#### `self:long_leap_middle_x()`

The middle of its long leap.

**Gives** whole number.

#### `self:set_long_leap_middle_x(long_leap_middle_x)`

Sets it: the middle of its long leap.

| Given | Written as | What it is |
| --- | --- | --- |
| `long_leap_middle_x` | whole number | The middle of its long leap. |

#### `self:long_leap_end_x()`

The end of its long leap.

**Gives** whole number.

#### `self:set_long_leap_end_x(long_leap_end_x)`

Sets it: the end of its long leap.

| Given | Written as | What it is |
| --- | --- | --- |
| `long_leap_end_x` | whole number | The end of its long leap. |

#### `self:long_run_from_before()`

The furthest across it takes the long leap from.

**Gives** whole number.

#### `self:set_long_run_from_before(long_run_from_before)`

Sets it: the furthest across it takes the long leap from.

| Given | Written as | What it is |
| --- | --- | --- |
| `long_run_from_before` | whole number | The furthest across it takes the long leap from. |

#### `self:heard_from_samus_x()`

Samus hears it only when she is at least this far across the room.

**Gives** whole number.

#### `self:set_heard_from_samus_x(heard_from_samus_x)`

Sets it: samus hears it only when she is at least this far across the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `heard_from_samus_x` | whole number | Samus hears it only when she is at least this far across the room. |

#### `self:gravity()`

How fast things fall here, in pixels an update each update.

**Gives** number.

#### `self:set_gravity(gravity)`

Sets it: how fast things fall here, in pixels an update each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `gravity` | number | How fast things fall here, in pixels an update each update. |

#### `self:take_route()`

Having climbed the shaft and landed, it does what its route says.

#### `self:begin_lesson_pause()`

Crouches where it has got to, before a hop of the lesson.

#### `self:crest()`

It has struck its head on the way up: it hangs a moment and comes down.

#### `self:head(right)`

Sets which way it is on its way, and starts the count of the lesson's hops over; its speed is not changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `right` | boolean | Whether that is to the right. |

#### `self:jump_cry(samus)`

Cries as it hops, where Samus is far enough across the room to hear it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose place across the room is set against heard from samus x. |

#### `self:pause_for_quake()`

While the room shakes it stops what it is doing for a while, holding the picture it is on.

#### `self:move_across_at_speed()`

Moves it across at its speed. Returns whether something stopped it.

**Gives** boolean: true where something stopped it.

#### `self:move_down_at_speed()`

Moves it up or down at its speed, which gravity then adds to. Returns whether something stopped it.

**Gives** boolean: true where something stopped it.

#### `self:within_across(samus, distance)`

Whether Samus's middle is nearer than so far across from its own, however far up or down.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose place is looked at. |
| `distance` | whole number | In whole pixels, itself too far. |

**Gives** boolean: true while she is nearer than that.

#### `self:within_down(samus, distance)`

Whether Samus's middle is nearer than so far up or down from its own, however far across.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose place is looked at. |
| `distance` | whole number | In whole pixels, itself too far. |

**Gives** boolean: true while she is nearer than that.

#### `self:samus_is_to_its_left(samus)`

Whether Samus is to its left; one straight above or below it counts as to its right.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus; straight above or below is 32 pixels or more up or down and less than 32 across. |

**Gives** boolean: true while she is.

#### `self:doing()`

What it is doing now.

**Gives** one of "dormant", "flexing", "pre_jump_countdown", "initial_jump", "face_samus_pause", "run_left_to_wall", "run_right_to_wall", "airborne", "wall_pause", "route_after_landing", "move_left_to_teaching_start", "move_right_to_teaching_start", "run_right_to_long_jump", "long_jump", "run_right_after_long_jump", "long_jump_landing", "teaching_jump", "idle_between_teaching_jumps", "wait_for_samus_before_long_run", "run_right_to_return_jump", "return_jump".

#### `self:set_doing(doing)`

Sets it: what it is doing now.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "dormant", "flexing", "pre_jump_countdown", "initial_jump", "face_samus_pause", "run_left_to_wall", "run_right_to_wall", "airborne", "wall_pause", "route_after_landing", "move_left_to_teaching_start", "move_right_to_teaching_start", "run_right_to_long_jump", "long_jump", "run_right_after_long_jump", "long_jump_landing", "teaching_jump", "idle_between_teaching_jumps", "wait_for_samus_before_long_run", "run_right_to_return_jump", "return_jump" | What it is doing now. |

#### `self:timer()`

How many updates are left of the wait it is in: its flexing, a crouch, a look at Samus or a cling to a wall.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many updates are left of the wait it is in: its flexing, a crouch, a look at Samus or a cling to a wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many updates are left of the wait it is in: its flexing, a crouch, a look at Samus or a cling to a wall. |

#### `self:quake_pause()`

How many updates it still stops for because the room shook.

**Gives** whole number.

#### `self:set_quake_pause(quake_pause)`

Sets it: how many updates it still stops for because the room shook.

| Given | Written as | What it is |
| --- | --- | --- |
| `quake_pause` | whole number | How many updates it still stops for because the room shook. |

#### `self:teaching_hops()`

How many hops of the lesson it has done, begun again after the fourth.

**Gives** whole number.

#### `self:set_teaching_hops(teaching_hops)`

Sets it: how many hops of the lesson it has done, begun again after the fourth.

| Given | Written as | What it is |
| --- | --- | --- |
| `teaching_hops` | whole number | How many hops of the lesson it has done, begun again after the fourth. |

#### `self:heads_right()`

Whether it is on its way to the right, and not to the left.

**Gives** boolean.

#### `self:set_heads_right(heads_right)`

Sets it: whether it is on its way to the right, and not to the left.

| Given | Written as | What it is |
| --- | --- | --- |
| `heads_right` | boolean | Whether it is on its way to the right, and not to the left. |

### etecoon: what your code may give

#### `route(self)`

What it does once it has climbed the shaft.

**Gives** one of "run_left_to_teaching_start", "run_right_to_teaching_start", "teach_at_once".

#### `cries_on_waking(self)`

Whether it cries the Etecoons' theme, the item obtained melody, as it wakes: the one that runs left to where the lesson is given, as on the cartridge.

**Gives** boolean.

#### `first_teaching_x(self)`

How far across the room, in pixels, the first lesson is given.

**Gives** whole number.

#### `run_start_x(self)`

Where its runs to the right start their leaps.

**Gives** whole number.

#### `long_leap_middle_x(self)`

The middle of its long leap.

**Gives** whole number.

#### `long_leap_end_x(self)`

The end of its long leap.

**Gives** whole number.

#### `long_run_from_before(self)`

The furthest across it takes the long leap from.

**Gives** whole number.

#### `heard_from_samus_x(self)`

Samus hears it only when she is at least this far across the room.

**Gives** whole number.

#### `gravity(self)`

How fast things fall here, in pixels an update each update.

**Gives** number.

#### `take_route(self)`

Having climbed the shaft and landed, it does what its route says.

#### `begin_lesson_pause(self)`

Crouches where it has got to, before a hop of the lesson.

#### `crest(self)`

It has struck its head on the way up: it hangs a moment and comes down.

#### `head(self, right)`

Sets which way it is on its way, and starts the count of the lesson's hops over; its speed is not changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `right` | boolean | Whether that is to the right. |

#### `jump_cry(self, samus)`

Cries as it hops, where Samus is far enough across the room to hear it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose place across the room is set against heard from samus x. |

#### `pause_for_quake(self)`

While the room shakes it stops what it is doing for a while, holding the picture it is on.

#### `move_across_at_speed(self)`

Moves it across at its speed. Returns whether something stopped it.

**Gives** boolean: true where something stopped it.

#### `move_down_at_speed(self)`

Moves it up or down at its speed, which gravity then adds to. Returns whether something stopped it.

**Gives** boolean: true where something stopped it.

#### `within_across(self, samus, distance)`

Whether Samus's middle is nearer than so far across from its own, however far up or down.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose place is looked at. |
| `distance` | whole number | In whole pixels, itself too far. |

**Gives** boolean: true while she is nearer than that.

#### `within_down(self, samus, distance)`

Whether Samus's middle is nearer than so far up or down from its own, however far across.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose place is looked at. |
| `distance` | whole number | In whole pixels, itself too far. |

**Gives** boolean: true while she is nearer than that.

#### `samus_is_to_its_left(self, samus)`

Whether Samus is to its left; one straight above or below it counts as to its right.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus; straight above or below is 32 pixels or more up or down and less than 32 across. |

**Gives** boolean: true while she is.
