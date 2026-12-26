# What the game offers mods' code: grabbed_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## grabbed_state

Seized and carried by something, as Draygon carries her: she goes where she is taken and cannot move, but can still aim and fire. Her struggle against what holds her is the grip's, which goes on whatever she does in it (grip).

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### grabbed_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:hold()`

How she holds herself in the grab, by what is held, asked in the cartridge's order: the attack with the way she faces and up or down aims diagonally; the attack with the way she faces alone fires; then either angle action aims; then the attack alone fires; then any direction is the moving pose; and nothing held is none.

**Gives** text.

#### `self:set_hold(hold)`

Sets it: how she holds herself in the grab, by what is held, asked in the cartridge's order: the attack with the way she faces and up or down aims diagonally; the attack with the way she faces alone fires; then either angle action aims; then the attack alone fires; then any direction is the moving pose; and nothing held is none.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | text | How she holds herself in the grab, by what is held, asked in the cartridge's order: the attack with the way she faces and up or down aims diagonally; the attack with the way she faces alone fires; then either angle action aims; then the attack alone fires; then any direction is the moving pose; and nothing held is none. |

#### `self:hold_of(owner)`

How she holds herself by what is held now, asked in the order hold gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by what she holds and which way she faces. |

**Gives** text: "diagonal_up", "diagonal_down", "firing", "moving" or, for nothing held, "forward".

#### `self:aim_of(hold)`

The way each of her holds aims, as the cartridge's grabbed poses do: diagonally where she aims so, else level.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | text | One of the names hold takes. |

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down": the aim.

### grabbed_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `hold(self)`

How she holds herself in the grab, by what is held, asked in the cartridge's order: the attack with the way she faces and up or down aims diagonally; the attack with the way she faces alone fires; then either angle action aims; then the attack alone fires; then any direction is the moving pose; and nothing held is none.

**Gives** text.

#### `hold_of(self, owner)`

How she holds herself by what is held now, asked in the order hold gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by what she holds and which way she faces. |

**Gives** text: "diagonal_up", "diagonal_down", "firing", "moving" or, for nothing held, "forward".

#### `aim_of(self, hold)`

The way each of her holds aims, as the cartridge's grabbed poses do: diagonally where she aims so, else level.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | text | One of the names hold takes. |

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down": the aim.
