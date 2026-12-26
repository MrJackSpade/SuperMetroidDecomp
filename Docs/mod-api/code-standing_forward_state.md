# What the game offers mods' code: standing_forward_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## standing_forward_state

Standing in the front view in her own hands, as an elevator leaves her: she stays so, moving nothing and firing nothing, until right or left is held, which turns her to face that way, right before left. Nothing else she presses changes it. She makes no step down in it, so she does not stand at an elevator's door.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### standing_forward_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:look_field()`

The look she is shown in.

**Gives** text.

#### `self:turns()`

Whether she is turned to face the screen as she is put in it.

**Gives** boolean.

### standing_forward_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
