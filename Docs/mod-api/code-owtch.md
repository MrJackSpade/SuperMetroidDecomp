# What the game offers mods' code: owtch

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## owtch

An Owtch: a spiny shellfish that crawls back and forth along the sand, and now and then, by chance, burrows under it for a while and comes up again heading either way. Its shell turns shots and bombs away except while it walks left.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### owtch: what you can call

#### `self:starts_by()`

What it is doing when the room is entered: walking left or right, sinking, or underground.

**Gives** one of "moving_left", "moving_right", "underground", "sinking", "rising", "turning_at_left_end".

#### `self:set_starts_by(starts_by)`

Sets it: what it is doing when the room is entered: walking left or right, sinking, or underground.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_by` | one of "moving_left", "moving_right", "underground", "sinking", "rising", "turning_at_left_end" | What it is doing when the room is entered: walking left or right, sinking, or underground. |

#### `self:underground_wait()`

How many updates it stays under the sand.

**Gives** whole number.

#### `self:set_underground_wait(underground_wait)`

Sets it: how many updates it stays under the sand.

| Given | Written as | What it is |
| --- | --- | --- |
| `underground_wait` | whole number | How many updates it stays under the sand. |

#### `self:speed()`

How far it walks each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it walks each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it walks each update, as a number of pixels. |

#### `self:travel_distance()`

How far to either side of where it is placed it walks, in pixels.

**Gives** whole number.

#### `self:set_travel_distance(travel_distance)`

Sets it: how far to either side of where it is placed it walks, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `travel_distance` | whole number | How far to either side of where it is placed it walks, in pixels. |

#### `self:begin_sinking()`

Has it burrow down from its next turn on.

#### `self:walk_off(way)`

Has it walk one way from its next turn on.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | one of "left", "right" | The way it walks. |

#### `self:maybe_sink()`

By chance, a fresh number each update of walking, starts it burrowing.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:underground()`

The updates left of its stay under the sand.

**Gives** whole number of updates left.

#### `self:set_underground(underground)`

Sets it: the updates left of its stay under the sand.

| Given | Written as | What it is |
| --- | --- | --- |
| `underground` | whole number of updates left | The updates left of its stay under the sand. |

#### `self:burrow()`

The updates left of its burrowing down or coming up, a pixel each.

**Gives** whole number of updates left.

#### `self:set_burrow(burrow)`

Sets it: the updates left of its burrowing down or coming up, a pixel each.

| Given | Written as | What it is |
| --- | --- | --- |
| `burrow` | whole number of updates left | The updates left of its burrowing down or coming up, a pixel each. |

#### `self:left_end()`

Where across the room its walk left ends, in pixels.

**Gives** whole number.

#### `self:set_left_end(left_end)`

Sets it: where across the room its walk left ends, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_end` | whole number | Where across the room its walk left ends, in pixels. |

#### `self:right_end()`

Where across the room its walk right ends, in pixels.

**Gives** whole number.

#### `self:set_right_end(right_end)`

Sets it: where across the room its walk right ends, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `right_end` | whole number | Where across the room its walk right ends, in pixels. |

### owtch: what your code may give

#### `starts_by(self)`

What it is doing when the room is entered: walking left or right, sinking, or underground.

**Gives** one of "moving_left", "moving_right", "underground", "sinking", "rising", "turning_at_left_end".

#### `underground_wait(self)`

How many updates it stays under the sand.

**Gives** whole number.

#### `speed(self)`

How far it walks each update, as a number of pixels.

**Gives** number.

#### `travel_distance(self)`

How far to either side of where it is placed it walks, in pixels.

**Gives** whole number.

#### `begin_sinking(self)`

Has it burrow down from its next turn on.

#### `walk_off(self, way)`

Has it walk one way from its next turn on.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | one of "left", "right" | The way it walks. |

#### `maybe_sink(self)`

By chance, a fresh number each update of walking, starts it burrowing.
