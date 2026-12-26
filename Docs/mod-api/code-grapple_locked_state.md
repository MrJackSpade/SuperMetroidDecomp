# What the game offers mods' code: grapple_locked_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## grapple_locked_state

Held in place by the grapple beam, as the cartridge holds her when the line takes hold fired level or downward from a body that is not moving up or down: she does not swing. She is put where the line's end is, less where a line fired so leaves a standing body, and stays there, standing or crouched as she was, for as long as the attack is held and the line holds. Then, on the update after, the line ends and she stands or crouches again with her speeds cleared; she does not move meanwhile.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### grapple_locked_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:crouched()`

Whether she is held crouched, and not standing.

**Gives** boolean.

#### `self:at()`

The place a swing that stopped leaves her at; null where she is put by the line's end.

**Gives** x: number or nil, y: number or nil.

#### `self:aim()`

The aim that stop leaves her with; null where she keeps the aim the line was fired with.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `self:hung_from()`

Where she was as the line took hold: the line's angle is reckoned from there.

**Gives** x: number, y: number.

#### `self:letting_go()`

Whether she has let go, to be let go of on the next update.

**Gives** boolean.

#### `self:set_letting_go(letting_go)`

Sets it: whether she has let go, to be let go of on the next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `letting_go` | boolean | Whether she has let go, to be let go of on the next update. |

### grapple_locked_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
