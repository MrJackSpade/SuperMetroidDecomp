# What the game offers mods' code: missile

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## missile

One of Samus's missiles. Its settings do all it does as she fires it. What is its own is how it sets off where something turns it another way, a Reflec or a gold ninja pirate: faster than one she fires, and gaining speed from there as any missile does.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### missile: what you can call

#### `self:weapon()`

The name of the weapon it is a shot of.

**Gives** text.

#### `self:turned()`

Whose it is and the way it was turned, until it sets off that way on its next update; null for one not just turned.

**Gives** player: player or nil, across: whole number or nil, down: whole number or nil.

#### `self:set_turned(player?, across?, down?)`

Sets it: whose it is and the way it was turned, until it sets off that way on its next update; null for one not just turned.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player; may be left out | Whose it is and the way it was turned, until it sets off that way on its next update; null for one not just turned. |
| `across` | whole number; may be left out | Whose it is and the way it was turned, until it sets off that way on its next update; null for one not just turned. |
| `down` | whole number; may be left out | Whose it is and the way it was turned, until it sets off that way on its next update; null for one not just turned. |

### missile: what your code may give

#### `weapon(self)`

The name of the weapon it is a shot of.

**Gives** text.
