# What the game offers mods' code: moonwalking_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## moonwalking_state

Moonwalking: walking slowly backwards while the attack is held, still facing and firing the way she was. A jump turns her round, and the turn becomes a spin jump while the jump and the way she walked stay held; a turn made with the jump that runs out leaves her adrift in a spin with no jump begun.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### moonwalking_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:backward(owner)`

The way she walks: against the way she faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by the way she faces. |

**Gives** whole number: -1 for left, 1 for right, as her intent has it.

#### `self:turning(owner, walked, turn)`

The turn `turn`, made in the aim she `walked` in.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose aim is put back. |
| `walked` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | Her aim before this update's input was read. |
| `turn` | turning_state | The turn she makes, given back. |

**Gives** turning_state: the turn.

#### `self:turn_with_jump(owner)`

The turn a moonwalk makes with the jump: a turn on the ground that the jump, pressed afresh or held with the way she then faces, makes a real jump of while it lasts, and that otherwise runs out into a spin with no jump begun, as the cartridge's does. She is then adrift in the spin's smaller body, drawn down with no fastest fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, or the player. |

**Gives** turning_state: the turn.

#### `self:jump_turn()`

The turn with the jump this moonwalk asked for, if it asked for one: a turn whose shots leave from heights of its own.

**Gives** turning_state or nil.

#### `self:set_jump_turn(jump_turn?)`

Sets it: the turn with the jump this moonwalk asked for, if it asked for one: a turn whose shots leave from heights of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_turn` | turning_state; may be left out | The turn with the jump this moonwalk asked for, if it asked for one: a turn whose shots leave from heights of its own. |

### moonwalking_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `backward(self, owner)`

The way she walks: against the way she faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by the way she faces. |

**Gives** whole number: -1 for left, 1 for right, as her intent has it.

#### `turning(self, owner, walked, turn)`

The turn `turn`, made in the aim she `walked` in.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose aim is put back. |
| `walked` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | Her aim before this update's input was read. |
| `turn` | turning_state | The turn she makes, given back. |

**Gives** turning_state: the turn.

#### `turn_with_jump(self, owner)`

The turn a moonwalk makes with the jump: a turn on the ground that the jump, pressed afresh or held with the way she then faces, makes a real jump of while it lasts, and that otherwise runs out into a spin with no jump begun, as the cartridge's does. She is then adrift in the spin's smaller body, drawn down with no fastest fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, or the player. |

**Gives** turning_state: the turn.

#### `jump_turn(self)`

The turn with the jump this moonwalk asked for, if it asked for one: a turn whose shots leave from heights of its own.

**Gives** turning_state or nil.
