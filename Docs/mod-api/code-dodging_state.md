# What the game offers mods' code: dodging_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dodging_state

Dodging: a short burst straight ahead, at the speed and for the updates the player's values give (dodge speed, dodge updates), out of their control and with no gravity, during which no hit lands on them (i untouchable). Where their values give it a hit (dodge hit), their body delivers it to each thing it passes through, once. It ends when its time is up or something stops it; then they fall from rest, which on a floor is to stand, and may not dodge again until the wait their values give is over (dodge wait updates).

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dodging_state: what you can call

#### `self:strike(owner)`

Delivers the dodge's hit, where it has one, to what the body is on and has not been struck by this dodge.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, where this update's move has left them. |

#### `self:across()`

The way it goes: 1 for right, -1 for left.

**Gives** whole number.

#### `self:moved()`

How many updates it has moved.

**Gives** whole number.

#### `self:set_moved(moved)`

Sets it: how many updates it has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved` | whole number | How many updates it has moved. |

#### `self:struck()`

What this dodge's hit has landed on already.

**Gives** something of the game's own, to keep and to give back.

### dodging_state: what your code may give

#### `strike(self, owner)`

Delivers the dodge's hit, where it has one, to what the body is on and has not been struck by this dodge.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, where this update's move has left them. |
