# What the game offers mods' code: state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## state

A state of the player's that is a mod's code, which other code puts the player in (`enter_state`): nothing moves them in it but what the code does, until it is finished with and they are at rest again. The code takes the place of any member it has a function for: `enter`, `move` and `exit` are the state's own, given the player.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### state: what you can call

#### `self:look()`

The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

**Gives** text.

#### `self:set_look(look)`

Sets it: the look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise. |

#### `self:finish()`

Ends the state as the update ends: the player is at rest, standing or falling, from the next.

#### `self:player()`

The player.

**Gives** player.

#### `self:finished()`

Whether its code has finished with it, so that it ends as the update does.

**Gives** boolean.

#### `self:set_finished(finished)`

Sets it: whether its code has finished with it, so that it ends as the update does.

| Given | Written as | What it is |
| --- | --- | --- |
| `finished` | boolean | Whether its code has finished with it, so that it ends as the update does. |

### state: what your code may give

#### `look(self)`

The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.

**Gives** text.

#### `finish(self)`

Ends the state as the update ends: the player is at rest, standing or falling, from the next.
