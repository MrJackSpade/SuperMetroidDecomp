# What the game offers mods' code: torizo_drool

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## torizo_drool

A drop that falls from a hurt Torizo, or a gob thrown from its broken gut. It hangs where it forms until the cue "fall" of its timeline, then falls, slowing across as it goes, and splashes on what it meets.

It has all a [cued_projectile](code-cued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.
