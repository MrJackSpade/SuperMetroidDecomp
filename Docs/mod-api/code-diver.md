# What the game offers mods' code: diver

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## diver

A diver: it hangs still until Samus comes within reach to either side, winds up, and dives straight down, drifting toward her, until it meets the ground. There it burrows in, throws up a burst of debris, and is gone. The Skree and the Metaree are both this scene with their own data files.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### diver: what you can call

#### `self:dive()`

Dives one update: straight down by whole pixels, a little toward Samus, until the ground is under it.

#### `self:throw_debris()`

Throws up the debris from its whole pixels: each listed piece, then each one's mirror image on the other side. With too few places free in the room the first thrown are the ones made.

#### `self:debris()`

The pieces of debris thrown to one side: how far right of its middle each starts, in pixels, and how fast it flies right and up. Each is thrown to the other side too.

**Gives** table, a list of table of `side`, `across`, `up`.

#### `self:killed_by_shot_or_bomb()`

Whether the hit that killed it was one of her shots or bombs.

**Gives** boolean.

#### `self:set_killed_by_shot_or_bomb(killed_by_shot_or_bomb)`

Sets it: whether the hit that killed it was one of her shots or bombs.

| Given | Written as | What it is |
| --- | --- | --- |
| `killed_by_shot_or_bomb` | boolean | Whether the hit that killed it was one of her shots or bombs. |

#### `self:doing()`

What it is doing.

**Gives** one of "hanging", "winding_up", "diving", "burrowing".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "hanging", "winding_up", "diving", "burrowing" | What it is doing. |

#### `self:dive_step()`

How far down it dives each update, in pixels, settled as it winds up.

**Gives** whole number.

#### `self:set_dive_step(dive_step)`

Sets it: how far down it dives each update, in pixels, settled as it winds up.

| Given | Written as | What it is |
| --- | --- | --- |
| `dive_step` | whole number | How far down it dives each update, in pixels, settled as it winds up. |

#### `self:burrowing()`

The updates it goes on burrowing for.

**Gives** whole number of updates left.

#### `self:set_burrowing(burrowing)`

Sets it: the updates it goes on burrowing for.

| Given | Written as | What it is |
| --- | --- | --- |
| `burrowing` | whole number of updates left | The updates it goes on burrowing for. |

#### `self:ready()`

Whether its timeline has said, since it began to wind up, that it is ready to dive.

**Gives** boolean.

#### `self:set_ready(ready)`

Sets it: whether its timeline has said, since it began to wind up, that it is ready to dive.

| Given | Written as | What it is |
| --- | --- | --- |
| `ready` | boolean | Whether its timeline has said, since it began to wind up, that it is ready to dive. |

### diver: what your code may give

#### `dive(self)`

Dives one update: straight down by whole pixels, a little toward Samus, until the ground is under it.

#### `throw_debris(self)`

Throws up the debris from its whole pixels: each listed piece, then each one's mirror image on the other side. With too few places free in the room the first thrown are the ones made.
