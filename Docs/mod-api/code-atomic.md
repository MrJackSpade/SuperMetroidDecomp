# What the game offers mods' code: atomic

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## atomic

An Atomic: a spinning ball of energy that closes on Samus a little each update, across and up or down alike. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### atomic: what you can call

#### `self:spin()`

The timeline of the way it spins.

**Gives** text.

#### `self:set_spin(spin)`

Sets it: the timeline of the way it spins.

| Given | Written as | What it is |
| --- | --- | --- |
| `spin` | text | The timeline of the way it spins. |

#### `self:speed()`

How far it closes on Samus along each axis each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it closes on Samus along each axis each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it closes on Samus along each axis each update, as a number of pixels. |

### atomic: what your code may give

#### `spin(self)`

The timeline of the way it spins.

**Gives** text.

#### `speed(self)`

How far it closes on Samus along each axis each update, as a number of pixels.

**Gives** number.
