# What the game offers mods' code: mouth_creature

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mouth_creature

A mouth creature: a mottled, floating ball that is mostly mouth. It waits a moment, takes aim at Samus and drifts toward where she was, gathering speed, and once she is well off its line it stops and aims again. Its mouth opens as it nears her; wide open, it bites her by touching her, draws back a little way and comes on again. Nothing in the room stops it, and shots hurt it as they do an ordinary enemy. The cartridge has its pictures alone, and no room of this game places it: it is here for mods to place.

It has all a [drifter](code-drifter.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mouth_creature: what you can call

#### `self:doing()`

How it is moving, each way of it a state of its own.

**Gives** the name of the state it is in.
