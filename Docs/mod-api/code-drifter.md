# What the game offers mods' code: drifter

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## drifter

An enemy that drifts after Samus as the cartridge's floating ones do (cartridge drift): it takes a line toward her and goes along it past everything in the room, its speed changing every so many updates by a gain that itself changes. What the drifters share is here: bull, bang and mouth creature each say when it aims, how it gathers speed and how it stops.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### drifter: what you can call

#### `self:angle()`

The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: the line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down. |

#### `self:speed()`

Its speed, in pixels an update, of which it drifts at nearly half.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: its speed, in pixels an update, of which it drifts at nearly half.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed, in pixels an update, of which it drifts at nearly half. |

#### `self:gain()`

What its speed next grows by, or lessens by as it slows.

**Gives** number.

#### `self:set_gain(gain)`

Sets it: what its speed next grows by, or lessens by as it slows.

| Given | Written as | What it is |
| --- | --- | --- |
| `gain` | number | What its speed next grows by, or lessens by as it slows. |

#### `self:interval()`

The updates until its speed next changes.

**Gives** whole number of updates left.

#### `self:set_interval(interval)`

Sets it: the updates until its speed next changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number of updates left | The updates until its speed next changes. |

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

### drifter: what your code may give

#### `angle(self)`

The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

**Gives** whole number.

#### `speed(self)`

Its speed, in pixels an update, of which it drifts at nearly half.

**Gives** number.

#### `gain(self)`

What its speed next grows by, or lessens by as it slows.

**Gives** number.

#### `interval(self)`

The updates until its speed next changes.

**Gives** whole number of updates left.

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
