# What the game offers mods' code: ridley_fireball

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ridley_fireball

One of Ridley's fireballs. It flies straight until it meets terrain. The first of a burst then leaves a flare where it struck (ridley flare), which sends a flame racing away each way along the surface.

It has all a [ridley_fire](code-ridley_fire.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.
