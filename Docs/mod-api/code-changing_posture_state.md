# What the game offers mods' code: changing_posture_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## changing_posture_state

Passing from one posture to another: crouching down, standing up, taking the low form or leaving it, where the game gives the change a length. The body takes its new form at once. For as long as the change lasts the input is not asked and the player moves across only as far as a dash carries them. Through a change between crouching and standing they can attack, aiming as they did when it began; through one into or out of the low form they cannot. A change into or out of the low form made in the air goes on falling, unless the player is adrift, who is pressed down as one on the ground is. Then the state it leads to follows.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### changing_posture_state: what you can call

#### `self:then()`

The state the change leads to.

**Gives** player_state.

#### `self:take_form(owner)`

Takes the change's form, having first settled whether the change is made in the air ( in air): a taller form where it has been fitted, a smaller one shrunk about the middle and then dropped to where its feet belong. The view takes the player to have stood where this leaves them.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player whose posture changes. |

#### `self:form()`

The form the body takes as the change begins, by its name.

**Gives** text.

#### `self:falls_in_air()`

Whether a change made in the air goes on rising and falling; otherwise the player hangs for its length.

**Gives** boolean.

#### `self:attacks()`

Whether the player can attack through the change.

**Gives** boolean.

#### `self:pictures()`

How many updates each of the change's pictures is held.

**Gives** table, a list of whole number.

#### `self:left()`

What is left of the change, counted by its pictures from the moment it is entered.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_left(left)`

Sets it: what is left of the change, counted by its pictures from the moment it is entered.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | something of the game's own, to keep and to give back | What is left of the change, counted by its pictures from the moment it is entered. |

#### `self:moved_before()`

Whether the change has made a move already: its first is the posture's it began from.

**Gives** boolean.

#### `self:set_moved_before(moved_before)`

Sets it: whether the change has made a move already: its first is the posture's it began from.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_before` | boolean | Whether the change has made a move already: its first is the posture's it began from. |

#### `self:in_air()`

Whether the player is in the air through the change: rising or falling as it began, until ground stops a fall of theirs. One begun on the ground, or come down onto it, presses them to the ground on every update after, ground or none: it does not notice the ground gone from under them, and they go down by the press alone, adrift.

**Gives** boolean.

#### `self:set_in_air(in_air)`

Sets it: whether the player is in the air through the change: rising or falling as it began, until ground stops a fall of theirs. One begun on the ground, or come down onto it, presses them to the ground on every update after, ground or none: it does not notice the ground gone from under them, and they go down by the press alone, adrift.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_air` | boolean | Whether the player is in the air through the change: rising or falling as it began, until ground stops a fall of theirs. One begun on the ground, or come down onto it, presses them to the ground on every update after, ground or none: it does not notice the ground gone from under them, and they go down by the press alone, adrift. |

### changing_posture_state: what your code may give

#### `then(self)`

The state the change leads to.

**Gives** player_state.

#### `take_form(self, owner)`

Takes the change's form, having first settled whether the change is made in the air ( in air): a taller form where it has been fitted, a smaller one shrunk about the middle and then dropped to where its feet belong. The view takes the player to have stood where this leaves them.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player whose posture changes. |
