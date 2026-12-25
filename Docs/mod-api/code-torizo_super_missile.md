# What the game offers mods' code: torizo_super_missile

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## torizo_super_missile

A super missile Golden Torizo has caught. It stays in the Torizo's raised hand until its timeline has it thrown: the cue "aim:right" or "aim:left" points it at Samus, or straight away from her if she is not on that side, and "throw" lets it go. It arcs down and blows up on the first wall or floor it meets.

It has all a [cued_projectile](code-cued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### torizo_super_missile: what you can call

#### `self:held_by(torizo)`

Puts it in a Torizo's hand.

| Given | Written as | What it is |
| --- | --- | --- |
| `torizo` | torizo | The Torizo that caught it, with whose hand it goes until it is thrown. |

#### `self:holder()`

The Torizo in whose hand it is; null until it is told.

**Gives** torizo or nil.

#### `self:set_holder(holder?)`

Sets it: the Torizo in whose hand it is; null until it is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `holder` | torizo; may be left out | The Torizo in whose hand it is; null until it is told. |

#### `self:thrown()`

Whether it has been thrown.

**Gives** boolean.

#### `self:set_thrown(thrown)`

Sets it: whether it has been thrown.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | boolean | Whether it has been thrown. |

### torizo_super_missile: what your code may give

#### `held_by(self, torizo)`

Puts it in a Torizo's hand.

| Given | Written as | What it is |
| --- | --- | --- |
| `torizo` | torizo | The Torizo that caught it, with whose hand it goes until it is thrown. |
