# What the game offers mods' code: using_station_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## using_station_state

Standing at a station while it works: the player does not move or act until the station is done.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### using_station_state: what you can call

#### `self:facing_out()`

Whether the player has turned to face out of the screen, as in a station they stand in.

**Gives** boolean.

### using_station_state: what your code may give

#### `facing_out(self)`

Whether the player has turned to face out of the screen, as in a station they stand in.

**Gives** boolean.
