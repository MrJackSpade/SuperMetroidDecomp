# What the game offers mods' code: choot

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## choot

A Choot: it rests until Samus comes near across, waits a moment, springs straight up, and then floats back down like a leaf, swinging from side to side, to where it started. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### choot: what you can call

#### `self:falling_path()`

The way it floats down, by the name of one of its falling paths.

**Gives** text.

#### `self:set_falling_path(falling_path)`

Sets it: the way it floats down, by the name of one of its falling paths.

| Given | Written as | What it is |
| --- | --- | --- |
| `falling_path` | text | The way it floats down, by the name of one of its falling paths. |

#### `self:pattern_loops()`

How many swings of its path it floats down through; its spring carries it that high.

**Gives** whole number.

#### `self:set_pattern_loops(pattern_loops)`

Sets it: how many swings of its path it floats down through; its spring carries it that high.

| Given | Written as | What it is |
| --- | --- | --- |
| `pattern_loops` | whole number | How many swings of its path it floats down through; its spring carries it that high. |

#### `self:jump_delay()`

How many updates it waits, once Samus is near, before it springs.

**Gives** whole number.

#### `self:set_jump_delay(jump_delay)`

Sets it: how many updates it waits, once Samus is near, before it springs.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_delay` | whole number | How many updates it waits, once Samus is near, before it springs. |

#### `self:the_path()`

The path it floats down by.

**Gives** something of the game's own, to keep and to give back.

#### `self:not_in_room()`

The error for using the Choot before it is in a room.

**Gives** something of the game's own, to keep and to give back: the error, to be thrown.

#### `self:paths()`

The ways of floating down its data lists, by name.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:curve()`

The speed curve its spring follows; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the speed curve its spring follows; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The speed curve its spring follows; null until it is in a room. |

#### `self:doing()`

What it is doing.

**Gives** one of "resting", "poised", "springing", "floating".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "resting", "poised", "springing", "floating" | What it is doing. |

#### `self:wait()`

The updates until it springs.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates until it springs.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates until it springs. |

#### `self:home()`

Where it rests, in whole pixels.

**Gives** x: number, y: number.

#### `self:set_home(x, y)`

Sets it: where it rests, in whole pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it rests, in whole pixels. Across. |
| `y` | number | Where it rests, in whole pixels. Down. |

#### `self:swing_from()`

Where the swing it is in began.

**Gives** x: number, y: number.

#### `self:set_swing_from(x, y)`

Sets it: where the swing it is in began.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the swing it is in began. Across. |
| `y` | number | Where the swing it is in began. Down. |

#### `self:launch_place()`

Where on the speed curve its spring starts, in the curve's parts of a mark.

**Gives** whole number.

#### `self:set_launch_place(launch_place)`

Sets it: where on the speed curve its spring starts, in the curve's parts of a mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `launch_place` | whole number | Where on the speed curve its spring starts, in the curve's parts of a mark. |

#### `self:place()`

Where on the speed curve its spring is.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on the speed curve its spring is.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on the speed curve its spring is. |

#### `self:sample()`

The number of the swing's place it is at; past the last once the swing is done.

**Gives** whole number.

#### `self:set_sample(sample)`

Sets it: the number of the swing's place it is at; past the last once the swing is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `sample` | whole number | The number of the swing's place it is at; past the last once the swing is done. |

#### `self:held_for()`

How many updates it has been held there.

**Gives** whole number.

#### `self:set_held_for(held_for)`

Sets it: how many updates it has been held there.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_for` | whole number | How many updates it has been held there. |

#### `self:swings_left()`

How many swings it has still to finish, the one it is in among them.

**Gives** whole number.

#### `self:set_swings_left(swings_left)`

Sets it: how many swings it has still to finish, the one it is in among them.

| Given | Written as | What it is |
| --- | --- | --- |
| `swings_left` | whole number | How many swings it has still to finish, the one it is in among them. |

### choot: what your code may give

#### `falling_path(self)`

The way it floats down, by the name of one of its falling paths.

**Gives** text.

#### `pattern_loops(self)`

How many swings of its path it floats down through; its spring carries it that high.

**Gives** whole number.

#### `jump_delay(self)`

How many updates it waits, once Samus is near, before it springs.

**Gives** whole number.

#### `the_path(self)`

The path it floats down by.

**Gives** something of the game's own, to keep and to give back.

#### `not_in_room(self)`

The error for using the Choot before it is in a room.

**Gives** something of the game's own, to keep and to give back: the error, to be thrown.
