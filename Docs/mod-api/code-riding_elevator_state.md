# What the game offers mods' code: riding_elevator_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## riding_elevator_state

Riding an elevator: facing forward, out of the player's hands, held above the elevator as it takes its turn. Her own movement is a step down of one pixel on each update the ride moves her, which the terrain under her feet stops. While the ride is leaving, that step is what meets the door of the shaft and the blocks the elevator rests on; otherwise she is carried past both. She meets no exit by overlapping it.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### riding_elevator_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:stepped()`

The row under her feet her last step down was tried against; nothing on an update the ride did not move her.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_stepped(left?, top?, width?, height?)`

Sets it: the row under her feet her last step down was tried against; nothing on an update the ride did not move her.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The row under her feet her last step down was tried against; nothing on an update the ride did not move her. |
| `top` | whole number; may be left out | The row under her feet her last step down was tried against; nothing on an update the ride did not move her. |
| `width` | whole number; may be left out | The row under her feet her last step down was tried against; nothing on an update the ride did not move her. |
| `height` | whole number; may be left out | The row under her feet her last step down was tried against; nothing on an update the ride did not move her. |

### riding_elevator_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
