# What the game offers mods' code: gripped_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## gripped_state

Held in a grip (grip): the player goes where they are taken and cannot move themselves. Their own speed is at rest while they are held, and they come out of it neither rising nor falling. A knockback waits while they are held. A game whose player does more in a grip, as aiming, gives a state of its own (seized in).

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.
