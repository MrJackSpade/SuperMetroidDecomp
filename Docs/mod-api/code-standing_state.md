# What the game offers mods' code: standing_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## standing_state

Standing upright on the ground. Standing keeps none of the player's speed across: on each update a dash's speed alone still carries them, and then everything across is at rest.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### standing_state: what you can call

#### `self:is_settling()`

Whether the player is still settling from a landing.

**Gives** boolean.

#### `self:moved_settling()`

Whether the player was still settling from a landing through this state's latest move.

**Gives** boolean.

#### `self:set_moved_settling(moved_settling)`

Sets it: whether the player was still settling from a landing through this state's latest move.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_settling` | boolean | Whether the player was still settling from a landing through this state's latest move. |

#### `self:landing_ends_now()`

Whether the landing's own end falls on this update: its last picture's time is up as the state next moves. On that update the end outranks what the input asks of the player's stance, which waits an update; only a jump takes its place.

**Gives** boolean.

#### `self:settling()`

What is left of the player's settling from a landing, counted by its pictures.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_settling(settling)`

Sets it: what is left of the player's settling from a landing, counted by its pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `settling` | something of the game's own, to keep and to give back | What is left of the player's settling from a landing, counted by its pictures. |

#### `self:taken_where_they_are()`

Whether the standing form is taken where the player is, with no feeling for room.

**Gives** boolean.

#### `self:holds_still_field()`

Whether the player holds still while they settle: they neither move nor are pressed to the ground, and keep their speed across, their dash and their momentum (landing holds still).

**Gives** boolean.

#### `self:aim_ends_settling()`

Whether an aim taken up on this update ends the settling once the state has moved.

**Gives** boolean.

#### `self:set_aim_ends_settling(aim_ends_settling)`

Sets it: whether an aim taken up on this update ends the settling once the state has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim_ends_settling` | boolean | Whether an aim taken up on this update ends the settling once the state has moved. |

#### `self:landing_ended()`

Whether the landing's own end fell on this state's latest move.

**Gives** boolean.

#### `self:set_landing_ended(landing_ended)`

Sets it: whether the landing's own end fell on this state's latest move.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing_ended` | boolean | Whether the landing's own end fell on this state's latest move. |

#### `self:aim_as_they_stood()`

The aim the player stood with as this update's input was asked, before it asked for another.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `self:set_aim_as_they_stood(aim_as_they_stood)`

Sets it: the aim the player stood with as this update's input was asked, before it asked for another.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim_as_they_stood` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | The aim the player stood with as this update's input was asked, before it asked for another. |

### standing_state: what your code may give

#### `is_settling(self)`

Whether the player is still settling from a landing.

**Gives** boolean.

#### `moved_settling(self)`

Whether the player was still settling from a landing through this state's latest move.

**Gives** boolean.

#### `landing_ends_now(self)`

Whether the landing's own end falls on this update: its last picture's time is up as the state next moves. On that update the end outranks what the input asks of the player's stance, which waits an update; only a jump takes its place.

**Gives** boolean.
