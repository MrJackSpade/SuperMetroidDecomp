# What the game offers mods' code: facing_forward_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## facing_forward_state

Facing forward and still, in the hands of something else: in her gunship or on her way into or out of it, or on the pad that sets her down in Ceres. She does nothing and goes where she is put until she is let go.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### facing_forward_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:turned()`

Whether she turns to face the screen where she stands.

**Gives** boolean.

### facing_forward_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
