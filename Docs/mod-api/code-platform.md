# What the game offers mods' code: platform

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## platform

A platform: a solid that moves along a line and takes whoever stands on it along. What sets it off is a setting: nothing at all, a time passing, the player coming near, being stood on, or being told. It goes to the far end of its line at one pace, may rest there, and comes home at that pace or another, and may rest there before it goes again. It has no health and nothing hits it: one that is hit, frozen or destroyed is an enemy.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### platform: what you can call

#### `self:begins()`

What sets it moving.

**Gives** one of "at_once", "after_updates", "player_near", "stood_on", "told".

#### `self:set_begins(begins)`

Sets it: what sets it moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `begins` | one of "at_once", "after_updates", "player_near", "stood_on", "told" | What sets it moving. |

#### `self:begins_at()`

For one set off by time, how many updates pass; for one that waits for the player, how near they must come, in pixels across.

**Gives** whole number.

#### `self:set_begins_at(begins_at)`

Sets it: for one set off by time, how many updates pass; for one that waits for the player, how near they must come, in pixels across.

| Given | Written as | What it is |
| --- | --- | --- |
| `begins_at` | whole number | For one set off by time, how many updates pass; for one that waits for the player, how near they must come, in pixels across. |

#### `self:travels()`

How far, and which way, the far end of its line lies from its home, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_travels(x, y)`

Sets it: how far, and which way, the far end of its line lies from its home, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far, and which way, the far end of its line lies from its home, in pixels. Across. |
| `y` | whole number | How far, and which way, the far end of its line lies from its home, in pixels. Down. |

#### `self:speed()`

How fast it goes, in pixels an update.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it goes, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it goes, in pixels an update. |

#### `self:return_speed()`

How fast it comes home, in pixels an update; at the pace it goes, where this is nothing.

**Gives** number.

#### `self:set_return_speed(return_speed)`

Sets it: how fast it comes home, in pixels an update; at the pace it goes, where this is nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `return_speed` | number | How fast it comes home, in pixels an update; at the pace it goes, where this is nothing. |

#### `self:rests_at_far_end()`

How many updates it rests at the far end before coming home; negative to stay there until told.

**Gives** whole number.

#### `self:set_rests_at_far_end(rests_at_far_end)`

Sets it: how many updates it rests at the far end before coming home; negative to stay there until told.

| Given | Written as | What it is |
| --- | --- | --- |
| `rests_at_far_end` | whole number | How many updates it rests at the far end before coming home; negative to stay there until told. |

#### `self:rests_at_home()`

How many updates it rests at its home before it waits to be set off again; negative to stay there until told.

**Gives** whole number.

#### `self:set_rests_at_home(rests_at_home)`

Sets it: how many updates it rests at its home before it waits to be set off again; negative to stay there until told.

| Given | Written as | What it is |
| --- | --- | --- |
| `rests_at_home` | whole number | How many updates it rests at its home before it waits to be set off again; negative to stay there until told. |

#### `self:returns_when_left()`

Whether, on its way out or at the far end, it comes home as soon as no one stands on it.

**Gives** boolean.

#### `self:set_returns_when_left(returns_when_left)`

Sets it: whether, on its way out or at the far end, it comes home as soon as no one stands on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `returns_when_left` | boolean | Whether, on its way out or at the far end, it comes home as soon as no one stands on it. |

#### `self:rider_reach()`

How many pixels over its top a rider's feet may be while they still stand on it (is ridden).

**Gives** whole number.

#### `self:set_rider_reach(rider_reach)`

Sets it: how many pixels over its top a rider's feet may be while they still stand on it (is ridden).

| Given | Written as | What it is |
| --- | --- | --- |
| `rider_reach` | whole number | How many pixels over its top a rider's feet may be while they still stand on it (is ridden). |

#### `self:does()`

What it is doing.

**Gives** one of "waiting", "going", "at_far_end", "returning", "resting_at_home".

#### `self:set_does(does)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `does` | one of "waiting", "going", "at_far_end", "returning", "resting_at_home" | What it is doing. |

#### `self:is_ridden()`

Whether the player stands on it.

**Gives** boolean.

#### `self:solid()`

What it is stood on by; a platform with no solid collider is an error.

**Gives** text, the name of the part.

#### `self:triggered(what)`

Told a word by a trigger of the room, a rule or another thing of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; one it does not know is an error. |

#### `self:wait_at_home()`

Waits at its home to be set off, counting from now where it is set off by time.

#### `self:is_set_off()`

Whether what sets it off has come.

**Gives** boolean: true once it has.

#### `self:rest(at, updates)`

Begins a rest of `updates` at an end of its line; a negative rest is one it stays in.

| Given | Written as | What it is |
| --- | --- | --- |
| `at` | one of "waiting", "going", "at_far_end", "returning", "resting_at_home" | Which rest it is, by the end it is at. |
| `updates` | whole number | How many updates it lasts; less than nothing for one it stays in. |

#### `self:rested()`

Counts its wait down by one update, and returns whether it is over.

**Gives** boolean: true once it is over.

#### `self:move_toward(goal_x, goal_y, pace)`

Moves it one update's way toward `goal` and returns whether it has arrived. Whoever stood on it before it moved goes with it by the whole pixels it moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `goal_x` | number | Where it is going. Across. |
| `goal_y` | number | Where it is going. Down. |
| `pace` | number | How fast it goes, in pixels an update. |

**Gives** boolean: true once it has arrived.

#### `self:home()`

The end of its line it was placed at.

**Gives** x: number, y: number.

#### `self:set_home(x, y)`

Sets it: the end of its line it was placed at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The end of its line it was placed at. Across. |
| `y` | number | The end of its line it was placed at. Down. |

#### `self:wait()`

The updates left of its rest at an end of its line.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left of its rest at an end of its line.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left of its rest at an end of its line. |

#### `self:stays()`

Whether its rest is one it stays in, going no further.

**Gives** boolean.

#### `self:set_stays(stays)`

Sets it: whether its rest is one it stays in, going no further.

| Given | Written as | What it is |
| --- | --- | --- |
| `stays` | boolean | Whether its rest is one it stays in, going no further. |

### platform: what your code may give

#### `begins(self)`

What sets it moving.

**Gives** one of "at_once", "after_updates", "player_near", "stood_on", "told".

#### `begins_at(self)`

For one set off by time, how many updates pass; for one that waits for the player, how near they must come, in pixels across.

**Gives** whole number.

#### `travels(self)`

How far, and which way, the far end of its line lies from its home, in pixels.

**Gives** x: whole number, y: whole number.

#### `speed(self)`

How fast it goes, in pixels an update.

**Gives** number.

#### `return_speed(self)`

How fast it comes home, in pixels an update; at the pace it goes, where this is nothing.

**Gives** number.

#### `rests_at_far_end(self)`

How many updates it rests at the far end before coming home; negative to stay there until told.

**Gives** whole number.

#### `rests_at_home(self)`

How many updates it rests at its home before it waits to be set off again; negative to stay there until told.

**Gives** whole number.

#### `returns_when_left(self)`

Whether, on its way out or at the far end, it comes home as soon as no one stands on it.

**Gives** boolean.

#### `rider_reach(self)`

How many pixels over its top a rider's feet may be while they still stand on it (is ridden).

**Gives** whole number.

#### `does(self)`

What it is doing.

**Gives** one of "waiting", "going", "at_far_end", "returning", "resting_at_home".

#### `is_ridden(self)`

Whether the player stands on it.

**Gives** boolean.

#### `solid(self)`

What it is stood on by; a platform with no solid collider is an error.

**Gives** text, the name of the part.

#### `triggered(self, what)`

Told a word by a trigger of the room, a rule or another thing of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; one it does not know is an error. |

#### `wait_at_home(self)`

Waits at its home to be set off, counting from now where it is set off by time.

#### `is_set_off(self)`

Whether what sets it off has come.

**Gives** boolean: true once it has.

#### `rest(self, at, updates)`

Begins a rest of `updates` at an end of its line; a negative rest is one it stays in.

| Given | Written as | What it is |
| --- | --- | --- |
| `at` | one of "waiting", "going", "at_far_end", "returning", "resting_at_home" | Which rest it is, by the end it is at. |
| `updates` | whole number | How many updates it lasts; less than nothing for one it stays in. |

#### `rested(self)`

Counts its wait down by one update, and returns whether it is over.

**Gives** boolean: true once it is over.

#### `move_toward(self, goal_x, goal_y, pace)`

Moves it one update's way toward `goal` and returns whether it has arrived. Whoever stood on it before it moved goes with it by the whole pixels it moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `goal_x` | number | Where it is going. Across. |
| `goal_y` | number | Where it is going. Down. |
| `pace` | number | How fast it goes, in pixels an update. |

**Gives** boolean: true once it has arrived.
