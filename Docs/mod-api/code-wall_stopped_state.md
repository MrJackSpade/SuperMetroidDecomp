# What the game offers mods' code: wall_stopped_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## wall_stopped_state

Stopped against a wall she ran into, as the cartridge's wall-stop pose: she moves as she does standing, and her input is asked in an order of its own. A jump from it is always a plain one, whatever is held. Forward with up or down runs again aiming that way; down pressed crouches; back with an angle action walks her backwards aiming that way, or turns her where walking backwards is switched off; up or an angle action alone stands her aiming; back turns her; forward runs, aiming ahead. Anything else leaves her as she is.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### wall_stopped_state: what you can call

#### `self:aiming(owner, aim, state)`

What she goes into, taken up aiming a given way.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose aim is set. |
| `aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | The way she is to aim. |
| `state` | player_state | What she goes into, given back. |

**Gives** player_state: the state.

### wall_stopped_state: what your code may give

#### `aiming(self, owner, aim, state)`

What she goes into, taken up aiming a given way.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose aim is set. |
| `aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | The way she is to aim. |
| `state` | player_state | What she goes into, given back. |

**Gives** player_state: the state.
