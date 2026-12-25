# What the game offers mods' code: shutter

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shutter

A shutter: a solid slab that slides up or down a set way and stops, and Samus can ride. What sets it off is a setting: time passing, Samus coming near, nothing at all, or being struck, once or every time. It may rest at each end and go back. The shootable shutter, the Kamer and the shutter that can be destroyed are all this, with their own settings and data; the one that can be destroyed has health like any enemy. A power bomb's blast strikes any of them and harms none.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shutter: what you can call

#### `self:trigger()`

What sets it moving.

**Gives** one of "timer", "samus_near", "at_once", "struck_once", "struck_each_time".

#### `self:set_trigger(trigger)`

Sets it: what sets it moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `trigger` | one of "timer", "samus_near", "at_once", "struck_once", "struck_each_time" | What sets it moving. |

#### `self:trigger_amount()`

For one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across.

**Gives** whole number.

#### `self:set_trigger_amount(trigger_amount)`

Sets it: for one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across.

| Given | Written as | What it is |
| --- | --- | --- |
| `trigger_amount` | whole number | For one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across. |

#### `self:moves_up_first()`

Whether it first moves up, not down.

**Gives** boolean.

#### `self:set_moves_up_first(moves_up_first)`

Sets it: whether it first moves up, not down.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves_up_first` | boolean | Whether it first moves up, not down. |

#### `self:speed()`

How fast it moves, in pixels an update.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it moves, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it moves, in pixels an update. |

#### `self:travel()`

How far it travels, in pixels.

**Gives** whole number.

#### `self:set_travel(travel)`

Sets it: how far it travels, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `travel` | whole number | How far it travels, in pixels. |

#### `self:rest_after_up()`

How many updates it rests after moving up before going back; negative to stay.

**Gives** whole number.

#### `self:set_rest_after_up(rest_after_up)`

Sets it: how many updates it rests after moving up before going back; negative to stay.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_after_up` | whole number | How many updates it rests after moving up before going back; negative to stay. |

#### `self:rest_after_down()`

How many updates it rests after moving down before going back; negative to stay.

**Gives** whole number.

#### `self:set_rest_after_down(rest_after_down)`

Sets it: how many updates it rests after moving down before going back; negative to stay.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_after_down` | whole number | How many updates it rests after moving down before going back; negative to stay. |

#### `self:set_off()`

Starts it sliding in its first direction, and is heard if it is in view.

#### `self:move(up)`

Slides it one update's way and stops it at the end of its travel. Whoever stood on it before it moved goes with it by the whole pixels it moved; it pushes no one out of its way.

| Given | Written as | What it is |
| --- | --- | --- |
| `up` | boolean | Whether it slides up, to the top of its travel, and not down to the bottom. |

#### `self:react()`

What being struck does to it.

#### `self:sound_if_in_view()`

Sounds its start only while its middle is in the enemies' view.

#### `self:doing()`

What it is doing.

**Gives** one of "wait_for_timer", "wait_for_samus", "activate", "still", "moving_up", "moving_down", "stopped_after_up", "stopped_after_down".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "wait_for_timer", "wait_for_samus", "activate", "still", "moving_up", "moving_down", "stopped_after_up", "stopped_after_down" | What it is doing. |

#### `self:timer()`

For one on a timer: the updates left before it sets off.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: for one on a timer: the updates left before it sets off.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | For one on a timer: the updates left before it sets off. |

#### `self:rest()`

The updates left of its rest at an end of its travel.

**Gives** whole number.

#### `self:set_rest(rest)`

Sets it: the updates left of its rest at an end of its travel.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number | The updates left of its rest at an end of its travel. |

#### `self:top()`

The height in the room of the top of its travel, in pixels.

**Gives** whole number.

#### `self:set_top(top)`

Sets it: the height in the room of the top of its travel, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `top` | whole number | The height in the room of the top of its travel, in pixels. |

#### `self:bottom()`

The height in the room of the bottom of its travel, in pixels.

**Gives** whole number.

#### `self:set_bottom(bottom)`

Sets it: the height in the room of the bottom of its travel, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `bottom` | whole number | The height in the room of the bottom of its travel, in pixels. |

#### `self:struck_once()`

For one set off by the first strike only: whether that strike has come.

**Gives** boolean.

#### `self:set_struck_once(struck_once)`

Sets it: for one set off by the first strike only: whether that strike has come.

| Given | Written as | What it is |
| --- | --- | --- |
| `struck_once` | boolean | For one set off by the first strike only: whether that strike has come. |

#### `self:next_strike_up()`

For one set off by being struck: whether the next strike that moves it sends it up.

**Gives** boolean.

#### `self:set_next_strike_up(next_strike_up)`

Sets it: for one set off by being struck: whether the next strike that moves it sends it up.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_strike_up` | boolean | For one set off by being struck: whether the next strike that moves it sends it up. |

### shutter: what your code may give

#### `trigger(self)`

What sets it moving.

**Gives** one of "timer", "samus_near", "at_once", "struck_once", "struck_each_time".

#### `trigger_amount(self)`

For one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across.

**Gives** whole number.

#### `moves_up_first(self)`

Whether it first moves up, not down.

**Gives** boolean.

#### `speed(self)`

How fast it moves, in pixels an update.

**Gives** number.

#### `travel(self)`

How far it travels, in pixels.

**Gives** whole number.

#### `rest_after_up(self)`

How many updates it rests after moving up before going back; negative to stay.

**Gives** whole number.

#### `rest_after_down(self)`

How many updates it rests after moving down before going back; negative to stay.

**Gives** whole number.

#### `set_off(self)`

Starts it sliding in its first direction, and is heard if it is in view.

#### `move(self, up)`

Slides it one update's way and stops it at the end of its travel. Whoever stood on it before it moved goes with it by the whole pixels it moved; it pushes no one out of its way.

| Given | Written as | What it is |
| --- | --- | --- |
| `up` | boolean | Whether it slides up, to the top of its travel, and not down to the bottom. |

#### `react(self)`

What being struck does to it.

#### `sound_if_in_view(self)`

Sounds its start only while its middle is in the enemies' view.
