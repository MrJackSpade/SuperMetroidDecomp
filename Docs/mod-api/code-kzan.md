# What the game offers mods' code: kzan

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kzan

A Kzan: a spiked crusher that hangs from the ceiling. It waits, drops faster and faster to the bottom of its run, rests there, and climbs slowly back. Its top can be stood on, and carries whoever stands there; its underside hurts.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kzan: what you can call

#### `self:fall_speed()`

The speed its drop starts at, as a number of pixels an update.

**Gives** number.

#### `self:set_fall_speed(fall_speed)`

Sets it: the speed its drop starts at, as a number of pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall_speed` | number | The speed its drop starts at, as a number of pixels an update. |

#### `self:fall_wait()`

How many updates it waits at the top before dropping.

**Gives** whole number.

#### `self:set_fall_wait(fall_wait)`

Sets it: how many updates it waits at the top before dropping.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall_wait` | whole number | How many updates it waits at the top before dropping. |

#### `self:fall_distance()`

How far it drops, in pixels.

**Gives** whole number.

#### `self:set_fall_distance(fall_distance)`

Sets it: how far it drops, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall_distance` | whole number | How far it drops, in pixels. |

#### `self:move_to(height)`

Moves it to a height, and gives Samus the whole pixels it went to move by, if she rides it where it then is (is ridden by player, by its own closeness): her feet need not be at its top, and risen into it from below with her middle above its own she is carried too. That is all it does to her as it moves: one it comes down on is not pushed ahead of it, and what it gives her is part of her own move of that update, so a Samus whose state makes no such move is left where she is.

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | number | Where in the room it goes to, down from the top, part of a pixel and all. |

#### `self:doing()`

What it is doing.

**Gives** one of "waiting_to_fall", "falling", "waiting_to_rise", "rising".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting_to_fall", "falling", "waiting_to_rise", "rising" | What it is doing. |

#### `self:wait()`

The updates left of its wait at the top, counted within sixteen bits, so that one of none goes round to the longest.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: the updates left of its wait at the top, counted within sixteen bits, so that one of none goes round to the longest.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | The updates left of its wait at the top, counted within sixteen bits, so that one of none goes round to the longest. |

#### `self:rest()`

The updates left of its rest at the bottom.

**Gives** whole number of updates left.

#### `self:set_rest(rest)`

Sets it: the updates left of its rest at the bottom.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number of updates left | The updates left of its rest at the bottom. |

#### `self:speed()`

How fast it drops now, in pixels an update; set to its first speed again before each drop.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it drops now, in pixels an update; set to its first speed again before each drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it drops now, in pixels an update; set to its first speed again before each drop. |

#### `self:top()`

The height in the room it was placed at, in pixels: the top of its run.

**Gives** whole number.

#### `self:set_top(top)`

Sets it: the height in the room it was placed at, in pixels: the top of its run.

| Given | Written as | What it is |
| --- | --- | --- |
| `top` | whole number | The height in the room it was placed at, in pixels: the top of its run. |

#### `self:bottom()`

The height in the room of the bottom of its run, in pixels.

**Gives** whole number.

#### `self:set_bottom(bottom)`

Sets it: the height in the room of the bottom of its run, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `bottom` | whole number | The height in the room of the bottom of its run, in pixels. |

### kzan: what your code may give

#### `fall_speed(self)`

The speed its drop starts at, as a number of pixels an update.

**Gives** number.

#### `fall_wait(self)`

How many updates it waits at the top before dropping.

**Gives** whole number.

#### `fall_distance(self)`

How far it drops, in pixels.

**Gives** whole number.

#### `move_to(self, height)`

Moves it to a height, and gives Samus the whole pixels it went to move by, if she rides it where it then is (is ridden by player, by its own closeness): her feet need not be at its top, and risen into it from below with her middle above its own she is carried too. That is all it does to her as it moves: one it comes down on is not pushed ahead of it, and what it gives her is part of her own move of that update, so a Samus whose state makes no such move is left where she is.

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | number | Where in the room it goes to, down from the top, part of a pixel and all. |
