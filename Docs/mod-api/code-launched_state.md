# What the game offers mods' code: launched_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## launched_state

Launched by a dash that was stored (store dash): the player flies in a straight line at the speed their values give (stored dash launch speed), out of their control and with no gravity, until something stops them; then they fall from rest.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### launched_state: what you can call

#### `self:across()`

The way it flies across: 1 for right, -1 for left, 0 for neither.

**Gives** whole number.

#### `self:down()`

The way it flies up or down: -1 for up, 1 for down, 0 for neither.

**Gives** whole number.
