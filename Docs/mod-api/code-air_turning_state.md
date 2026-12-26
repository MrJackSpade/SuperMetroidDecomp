# What the game offers mods' code: air_turning_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## air_turning_state

Turning around in the air. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's move values; each update of the turn ends their momentum. The turn does not land, is not cut short, and does not lose its upward speed against a ceiling; when its time is up the jump or the fall it came from goes on, a jump aiming level in the stance of steering the way the player now faces, and one begun aiming diagonally down aiming straight down.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### air_turning_state: what you can call

#### `self:from_jump()`

Whether the turn came from a jump, and gives way to one; otherwise from a fall.

**Gives** boolean.

#### `self:left()`

What is left of the turn, counted by its pictures.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_left(left)`

Sets it: what is left of the turn, counted by its pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | something of the game's own, to keep and to give back | What is left of the turn, counted by its pictures. |

### air_turning_state: what your code may give

#### `from_jump(self)`

Whether the turn came from a jump, and gives way to one; otherwise from a fall.

**Gives** boolean.
