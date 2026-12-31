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

#### `self:kept_still()`

Whether they stand as they rose, kept still, through this update ( keeps still).

**Gives** boolean.

#### `self:stands_settled()`

Whether the player stands settled from their landing for what their standing movement reaches, as a station's floor: not settling now; where they landed holding still, not settling through this update's move either, as the cartridge's standing movement is left out on the update after its landing pose ends too, while the pose two changes back is still the air's ($90:FA00, $91:EBF8).

**Gives** boolean.

#### `self:moved_settling()`

Whether the player was still settling from a landing through this state's latest move: one who has just landed was, through the move that landed them.

**Gives** boolean.

#### `self:set_moved_settling(moved_settling)`

Sets it: whether the player was still settling from a landing through this state's latest move: one who has just landed was, through the move that landed them.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_settling` | boolean | Whether the player was still settling from a landing through this state's latest move: one who has just landed was, through the move that landed them. |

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

#### `self:keeps_still()`

Whether the player makes no standing movement for as long as they stand aiming as they rose: neither moved nor pressed to the ground, nor moved by anything from outside. Redux's standing movement is left out while the pose two changes back is a crouch's ($90:FA00), as it is for a landing's: so for as long as the pose a crouch stood them up into lasts.

**Gives** boolean.

#### `self:aim_risen()`

The aim they rose with, by which keeps still lasts; taken as their first update is asked.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `self:set_aim_risen(aim_risen?)`

Sets it: the aim they rose with, by which keeps still lasts; taken as their first update is asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim_risen` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The aim they rose with, by which keeps still lasts; taken as their first update is asked. |

#### `self:holds_still_field()`

Whether the player holds still on the first update they settle: they neither move nor are pressed to the ground, and keep their dash (landing holds still). Spent as they do.

**Gives** boolean.

#### `self:set_holds_still_field(holds_still_field)`

Sets it: whether the player holds still on the first update they settle: they neither move nor are pressed to the ground, and keep their dash (landing holds still). Spent as they do.

| Given | Written as | What it is |
| --- | --- | --- |
| `holds_still_field` | boolean | Whether the player holds still on the first update they settle: they neither move nor are pressed to the ground, and keep their dash (landing holds still). Spent as they do. |

#### `self:held_this_update()`

Whether this update is the one they hold still on, landing (landing holds still).

**Gives** boolean.

#### `self:set_held_this_update(held_this_update)`

Sets it: whether this update is the one they hold still on, landing (landing holds still).

| Given | Written as | What it is |
| --- | --- | --- |
| `held_this_update` | boolean | Whether this update is the one they hold still on, landing (landing holds still). |

#### `self:landed_holding_still()`

Whether they landed holding still (landing holds still), which is not spent as the first update is.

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

#### `kept_still(self)`

Whether they stand as they rose, kept still, through this update ( keeps still).

**Gives** boolean.

#### `stands_settled(self)`

Whether the player stands settled from their landing for what their standing movement reaches, as a station's floor: not settling now; where they landed holding still, not settling through this update's move either, as the cartridge's standing movement is left out on the update after its landing pose ends too, while the pose two changes back is still the air's ($90:FA00, $91:EBF8).

**Gives** boolean.

#### `moved_settling(self)`

Whether the player was still settling from a landing through this state's latest move: one who has just landed was, through the move that landed them.

**Gives** boolean.

#### `landing_ends_now(self)`

Whether the landing's own end falls on this update: its last picture's time is up as the state next moves. On that update the end outranks what the input asks of the player's stance, which waits an update; only a jump takes its place.

**Gives** boolean.
