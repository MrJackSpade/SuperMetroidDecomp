# What the game offers mods' code: escape_dachora

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## escape_dachora

The Dachora trapped in the escape. It runs laps of its cell, faster once the acid has risen, and when Samus has blown the wall open it finishes its lap and runs out. Everything it does is in its timelines.

It has all a [creature](code-creature.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### escape_dachora: what you can call

#### `self:low_tide_surface()`

The acid counts as low while its surface is at least this far down the room, in pixels.

**Gives** whole number.

#### `self:set_low_tide_surface(low_tide_surface)`

Sets it: the acid counts as low while its surface is at least this far down the room, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `low_tide_surface` | whole number | The acid counts as low while its surface is at least this far down the room, in pixels. |

### escape_dachora: what your code may give

#### `low_tide_surface(self)`

The acid counts as low while its surface is at least this far down the room, in pixels.

**Gives** whole number.
