# What the game offers mods' code: waver

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## waver

A Waver: it flies across the room rising and falling in a wave, turns round at walls, and rolls over once in every half wave. A floor or ceiling in its way turns the wave back on itself.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### waver: what you can call

#### `self:steady()`

The timeline of level flight the way it faces.

**Gives** text.

#### `self:angle()`

Where in its wave it is, in 256ths of a whole one.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: where in its wave it is, in 256ths of a whole one.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | Where in its wave it is, in 256ths of a whole one. |

### waver: what your code may give

#### `steady(self)`

The timeline of level flight the way it faces.

**Gives** text.
