# What the game offers mods' code: mouth_creature

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mouth_creature

A mouth creature: a mottled, floating ball that is mostly mouth. It waits a moment, takes aim at Samus and drifts toward where she was, gathering speed, and once she is well off its line it stops and aims again. Its mouth opens as it nears her; wide open, it bites her by touching her, draws back a little way and comes on again. Nothing in the room stops it, and shots hurt it as they do an ordinary enemy. The cartridge has its pictures alone, and no room of this game places it: it is here for mods to place.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mouth_creature: what you can call

#### `self:drift()`

Drifts one update along its line, facing the way it goes; going straight up or down it faces as it did.

#### `self:doing()`

How it is moving, each way of it a state of its own.

**Gives** the name of the state it is in.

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

### mouth_creature: what your code may give

#### `drift(self)`

Drifts one update along its line, facing the way it goes; going straight up or down it faces as it did.
