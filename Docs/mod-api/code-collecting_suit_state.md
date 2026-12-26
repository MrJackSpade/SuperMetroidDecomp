# What the game offers mods' code: collecting_suit_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## collecting_suit_state

Collecting a suit: she is put at a fixed place of the screen and held there, bathed in light, while the suit is put on, and then let go from there, still facing the screen (standing forward state). Laid over a state whose movement goes on (i goes on beneath a suit), it lets her go in that movement. It lasts as long as the light (samus suit light), as the cartridge's pickup does, and the suit is first seen on her on the update the light shows it. Nothing can hurt her meanwhile, and everything else in the room waits.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### collecting_suit_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

### collecting_suit_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
