# What the game offers mods' code: bull

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## bull

A Bull: a floating bag of gas that waits a moment, takes aim at Samus, and drifts toward where she was, gathering speed; once she is well off its line it slows to a stop and starts again. A shot that cannot hurt it knocks it away the way the shot was going. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### bull: what you can call

#### `self:acceleration_interval()`

How many updates pass between one gain of speed and the next.

**Gives** whole number.

#### `self:set_acceleration_interval(acceleration_interval)`

Sets it: how many updates pass between one gain of speed and the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `acceleration_interval` | whole number | How many updates pass between one gain of speed and the next. |

#### `self:deceleration_interval()`

How many updates pass between one loss of speed and the next.

**Gives** whole number.

#### `self:set_deceleration_interval(deceleration_interval)`

Sets it: how many updates pass between one loss of speed and the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `deceleration_interval` | whole number | How many updates pass between one loss of speed and the next. |

#### `self:maximum_speed()`

The speed at which it stops gathering more, as a number of pixels.

**Gives** number.

#### `self:set_maximum_speed(maximum_speed)`

Sets it: the speed at which it stops gathering more, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `maximum_speed` | number | The speed at which it stops gathering more, as a number of pixels. |

#### `self:tick(interval)`

Counts down the interval between changes of speed, and says when one is due.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number | How many updates the next interval lasts, once this one is over. |

**Gives** boolean: true on the update a change is due.

#### `self:angle_to_samus()`

The angle from it to Samus, 0 straight right and a quarter turn straight down.

**Gives** whole number: the angle, in 256ths of a turn.

#### `self:drift()`

Drifts one update along its line.

#### `self:doing()`

What it is doing.

**Gives** one of "waiting", "aiming", "gathering", "slowing".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting", "aiming", "gathering", "slowing" | What it is doing. |

#### `self:wait()`

The updates it goes on waiting.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates it goes on waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates it goes on waiting. |

#### `self:interval()`

The updates until its speed next changes.

**Gives** whole number of updates left.

#### `self:set_interval(interval)`

Sets it: the updates until its speed next changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number of updates left | The updates until its speed next changes. |

#### `self:guard()`

The updates it cannot be knocked again for.

**Gives** whole number of updates left.

#### `self:set_guard(guard)`

Sets it: the updates it cannot be knocked again for.

| Given | Written as | What it is |
| --- | --- | --- |
| `guard` | whole number of updates left | The updates it cannot be knocked again for. |

#### `self:angle()`

The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: the line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down. |

#### `self:speed()`

Its speed, in pixels an update, of which it drifts at half.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: its speed, in pixels an update, of which it drifts at half.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed, in pixels an update, of which it drifts at half. |

#### `self:gain()`

What its speed next grows by, or lessens by as it slows; it changes itself each time.

**Gives** number.

#### `self:set_gain(gain)`

Sets it: what its speed next grows by, or lessens by as it slows; it changes itself each time.

| Given | Written as | What it is |
| --- | --- | --- |
| `gain` | number | What its speed next grows by, or lessens by as it slows; it changes itself each time. |

#### `self:gain_step()`

How much its gain of speed itself changes each time: its acceleration step from when it takes aim, and nothing once it has stopped. A knock leaves it as it stands, so one knocked while waiting slows by its whole loss each time.

**Gives** number.

#### `self:set_gain_step(gain_step)`

Sets it: how much its gain of speed itself changes each time: its acceleration step from when it takes aim, and nothing once it has stopped. A knock leaves it as it stands, so one knocked while waiting slows by its whole loss each time.

| Given | Written as | What it is |
| --- | --- | --- |
| `gain_step` | number | How much its gain of speed itself changes each time: its acceleration step from when it takes aim, and nothing once it has stopped. A knock leaves it as it stands, so one knocked while waiting slows by its whole loss each time. |

#### `self:frozen_by_hit()`

Whether the hit being taken has frozen it.

**Gives** boolean.

#### `self:set_frozen_by_hit(frozen_by_hit)`

Sets it: whether the hit being taken has frozen it.

| Given | Written as | What it is |
| --- | --- | --- |
| `frozen_by_hit` | boolean | Whether the hit being taken has frozen it. |

### bull: what your code may give

#### `acceleration_interval(self)`

How many updates pass between one gain of speed and the next.

**Gives** whole number.

#### `deceleration_interval(self)`

How many updates pass between one loss of speed and the next.

**Gives** whole number.

#### `maximum_speed(self)`

The speed at which it stops gathering more, as a number of pixels.

**Gives** number.

#### `knock(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Knocks it away along `hit`, unless a knock not long before still guards it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `tick(self, interval)`

Counts down the interval between changes of speed, and says when one is due.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number | How many updates the next interval lasts, once this one is over. |

**Gives** boolean: true on the update a change is due.

#### `angle_to_samus(self)`

The angle from it to Samus, 0 straight right and a quarter turn straight down.

**Gives** whole number: the angle, in 256ths of a turn.

#### `drift(self)`

Drifts one update along its line.
