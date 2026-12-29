# What the game offers mods' code: corpse

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## corpse

The husk of a creature the giant Metroid has drained. It is solid, and lies as it fell until something disturbs it: Samus coming to rest against it, after a moment, or at once a shot, a bomb or her touch. Then it crumbles to dust, row by row, and is gone.

It has all a [husk](code-husk.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### corpse: what you can call

#### `self:dust_from()`

Where its dust rises from, from its middle, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_dust_from(x, y)`

Sets it: where its dust rises from, from its middle, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where its dust rises from, from its middle, in pixels. Across. |
| `y` | whole number | Where its dust rises from, from its middle, in pixels. Down. |

### corpse: what your code may give

#### `dust_from(self)`

Where its dust rises from, from its middle, in pixels.

**Gives** x: whole number, y: whole number.
