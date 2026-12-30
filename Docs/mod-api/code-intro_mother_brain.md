# What the game offers mods' code: intro_mother_brain

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## intro_mother_brain

Mother Brain as Samus remembers her, in the opening's flashback. She pulses in her tank while rings appear and drift down at Samus, one of them striking her. The fourth missile to reach her sets her blowing up, the room shaking; when that has gone on long enough she asks for the next page, and she is gone once it has come.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### intro_mother_brain: what you can call

#### `self:room_picture()`

The room's picture, asked for only once she has entered the room.

**Gives** something of the game's own, to keep and to give back.

#### `self:wants_next_page()`

Whether she has blown up for long enough that the page should turn.

**Gives** boolean.

#### `self:set_wants_next_page(wants_next_page)`

Sets it: whether she has blown up for long enough that the page should turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `wants_next_page` | boolean | Whether she has blown up for long enough that the page should turn. |

#### `self:is_exploding()`

Whether she has started blowing up.

**Gives** boolean.

#### `self:leave()`

Takes her, her blasts and her rings out of the room, as the crossfade back to the page nears its end.

#### `self:step_blasts()`

Counts down the blasts to come, and sets off those whose wait is over.

#### `self:step_rings()`

Brings in the next wave of rings when it is due, and moves the rings there are until each strikes Samus or is gone.

#### `self:fight()`

How her fight goes, as her data says; nothing until her values are read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_fight(fight)`

Sets it: how her fight goes, as her data says; nothing until her values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `fight` | something of the game's own, to keep and to give back | How her fight goes, as her data says; nothing until her values are read. |

#### `self:rings()`

The rings in the room: whether each strikes Samus, how far across it drifts each update, and how many updates it has been there.

**Gives** table, a list of table of `ring`, `strikes`, `drift`, `age`.

#### `self:blasts_to_come()`

The blasts still to go off: the data file of each one's timeline, where in the room, and in how many updates.

**Gives** table, a list of table of `file`, `at_x`, `at_y`, `wait`.

#### `self:blasts()`

The blasts that have gone off, which go on until she leaves.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:phase()`

The part of the scene she is in.

**Gives** one of "taking_hits", "exploding", "awaiting_next_page".

#### `self:set_phase(phase)`

Sets it: the part of the scene she is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `phase` | one of "taking_hits", "exploding", "awaiting_next_page" | The part of the scene she is in. |

#### `self:hits()`

How many missiles have hit her.

**Gives** whole number.

#### `self:set_hits(hits)`

Sets it: how many missiles have hit her.

| Given | Written as | What it is |
| --- | --- | --- |
| `hits` | whole number | How many missiles have hit her. |

#### `self:struck_this_update()`

Whether the last missile struck on this update: her blowing up begins on the next.

**Gives** boolean.

#### `self:set_struck_this_update(struck_this_update)`

Sets it: whether the last missile struck on this update: her blowing up begins on the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `struck_this_update` | boolean | Whether the last missile struck on this update: her blowing up begins on the next. |

#### `self:shaken()`

How many updates the room's picture has been shaken.

**Gives** whole number.

#### `self:set_shaken(shaken)`

Sets it: how many updates the room's picture has been shaken.

| Given | Written as | What it is |
| --- | --- | --- |
| `shaken` | whole number | How many updates the room's picture has been shaken. |

#### `self:picture()`

The room's picture, the one backdrop it has; null until she enters the room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_picture(picture?)`

Sets it: the room's picture, the one backdrop it has; null until she enters the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | something of the game's own, to keep and to give back; may be left out | The room's picture, the one backdrop it has; null until she enters the room. |

#### `self:rest()`

Where the room's picture lies while nothing shakes it, as the room has it.

**Gives** x: whole number, y: whole number.

#### `self:set_rest(x, y)`

Sets it: where the room's picture lies while nothing shakes it, as the room has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where the room's picture lies while nothing shakes it, as the room has it. Across. |
| `y` | whole number | Where the room's picture lies while nothing shakes it, as the room has it. Down. |

#### `self:wave()`

The number in the data's of the wave of rings to come next; past the last once all have come.

**Gives** whole number.

#### `self:set_wave(wave)`

Sets it: the number in the data's of the wave of rings to come next; past the last once all have come.

| Given | Written as | What it is |
| --- | --- | --- |
| `wave` | whole number | The number in the data's of the wave of rings to come next; past the last once all have come. |

#### `self:wave_wait()`

How many more updates until it comes.

**Gives** whole number.

#### `self:set_wave_wait(wave_wait)`

Sets it: how many more updates until it comes.

| Given | Written as | What it is |
| --- | --- | --- |
| `wave_wait` | whole number | How many more updates until it comes. |

#### `self:left()`

How many more updates she blows up for before she asks for the next page.

**Gives** whole number.

#### `self:set_left(left)`

Sets it: how many more updates she blows up for before she asks for the next page.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | How many more updates she blows up for before she asks for the next page. |

### intro_mother_brain: what your code may give

#### `room_picture(self)`

The room's picture, asked for only once she has entered the room.

**Gives** something of the game's own, to keep and to give back.

#### `wants_next_page(self)`

Whether she has blown up for long enough that the page should turn.

**Gives** boolean.

#### `is_exploding(self)`

Whether she has started blowing up.

**Gives** boolean.

#### `leave(self)`

Takes her, her blasts and her rings out of the room, as the crossfade back to the page nears its end.

#### `step_blasts(self)`

Counts down the blasts to come, and sets off those whose wait is over.

#### `step_rings(self)`

Brings in the next wave of rings when it is due, and moves the rings there are until each strikes Samus or is gone.
