# What the game offers mods' code: turning_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## turning_state

Turning around on the ground, standing or crouched. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's own move values; each update of the turn ends their momentum. When its time is up they stand, or crouch as they were, unless the turn was given something else to lead to. A crouched turn made aiming anywhere but level moves up and down as a turn in the air does (move down): gravity builds on the player's speed down through it, and the ground stops the move but not the speed, which stays with them until something sets it afresh.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### turning_state: what you can call

#### `self:begun_aiming()`

The way the player aimed as the update the turn began on began, which the cartridge's turn takes its pose by.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `self:set_begun_aiming(begun_aiming)`

Sets it: the way the player aimed as the update the turn began on began, which the cartridge's turn takes its pose by.

| Given | Written as | What it is |
| --- | --- | --- |
| `begun_aiming` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | The way the player aimed as the update the turn began on began, which the cartridge's turn takes its pose by. |

#### `self:crouched()`

Whether the player turns crouched.

**Gives** boolean.

#### `self:takes_jump()`

Whether a jump can be asked for during the turn: not in a standing one that leads to standing, begun in one of the player's jumpless aims (jumpless turn aims). One that leads to a state of its own takes it.

**Gives** boolean.

#### `self:set_takes_jump(takes_jump)`

Sets it: whether a jump can be asked for during the turn: not in a standing one that leads to standing, begun in one of the player's jumpless aims (jumpless turn aims). One that leads to a state of its own takes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `takes_jump` | boolean | Whether a jump can be asked for during the turn: not in a standing one that leads to standing, begun in one of the player's jumpless aims (jumpless turn aims). One that leads to a state of its own takes it. |

#### `self:left()`

What is left of the turn, counted by its pictures.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_left(left)`

Sets it: what is left of the turn, counted by its pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | something of the game's own, to keep and to give back | What is left of the turn, counted by its pictures. |

#### `self:then()`

The state the turn leads to, where that is not standing or the crouch it was made in.

**Gives** player_state or nil.

### turning_state: what your code may give

#### `begun_aiming(self)`

The way the player aimed as the update the turn began on began, which the cartridge's turn takes its pose by.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `crouched(self)`

Whether the player turns crouched.

**Gives** boolean.

#### `takes_jump(self)`

Whether a jump can be asked for during the turn: not in a standing one that leads to standing, begun in one of the player's jumpless aims (jumpless turn aims). One that leads to a state of its own takes it.

**Gives** boolean.
