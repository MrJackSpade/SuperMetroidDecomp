# What the game offers mods' code: draygon_cannon_shot

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## draygon_cannon_shot

A shot from one of the cannons in Draygon's walls. It gathers at the muzzle until the cue "fire" of its timeline, and then flies the way it was aimed when it appeared, until it has left the chamber. Its first move is the one after the cue, which comes once the update's move is made.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### draygon_cannon_shot: what you can call

#### `self:is_let_loose()`

Whether its timeline has let it loose, or it still gathers at its cannon's muzzle.

**Gives** boolean.

#### `self:is_shown_in_depth()`

Whether it is shown in depth yet: once it is let loose.

**Gives** boolean.

#### `self:aimed()`

The speed it flies at once it is let loose.

**Gives** x: number, y: number.

#### `self:set_aimed(x, y)`

Sets it: the speed it flies at once it is let loose.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at once it is let loose. Across. |
| `y` | number | The speed it flies at once it is let loose. Down. |

#### `self:flying()`

Whether its timeline has let it loose: it flies from its next move.

**Gives** boolean.

#### `self:set_flying(flying)`

Sets it: whether its timeline has let it loose: it flies from its next move.

| Given | Written as | What it is |
| --- | --- | --- |
| `flying` | boolean | Whether its timeline has let it loose: it flies from its next move. |

### draygon_cannon_shot: what your code may give

#### `is_let_loose(self)`

Whether its timeline has let it loose, or it still gathers at its cannon's muzzle.

**Gives** boolean.

#### `is_shown_in_depth(self)`

Whether it is shown in depth yet: once it is let loose.

**Gives** boolean.
