# What the game offers mods' code: wall_jumping_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## wall_jumping_state

Jumping off a wall: the player leaves it with no speed of their own across, facing as they did, gains speed by the wall jump's own move values without having to steer, and carries on so for as long as the jump is held. The game's player says when a wall has been found to jump from, and enters it. The jump's taller body is fitted as the state is entered, as any taller form is.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.
