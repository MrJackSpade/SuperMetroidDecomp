# What the game offers mods' code: dying_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dying_state

Dying: the player's energy is gone and nothing saved them. They neither move of themselves nor act, and time stands still for everything else. A throw that was carrying them as they began to die goes on carrying them (throw), and so does the movement of a state that says its movement goes on (moves on while dying), for as long as the game playing the death lets it. The state has no end of its own: the game plays the death, in the mode its definition makes for it (create death mode), which is handed play on the update the player begins to die and says what comes after.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dying_state: what you can call

#### `self:end_movement()`

Ends whatever movement was still moving the dying player: the game playing the death says when.

#### `self:thrown()`

The throw that was carrying the player as they began to die, if one was.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:movement()`

The state whose movement goes on moving the player, kept beneath this one; null for none, or once it is over.

**Gives** player_state or nil.

#### `self:set_movement(movement?)`

Sets it: the state whose movement goes on moving the player, kept beneath this one; null for none, or once it is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `movement` | player_state; may be left out | The state whose movement goes on moving the player, kept beneath this one; null for none, or once it is over. |

### dying_state: what your code may give

#### `end_movement(self)`

Ends whatever movement was still moving the dying player: the game playing the death says when.
