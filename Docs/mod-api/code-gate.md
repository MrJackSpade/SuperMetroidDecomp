# What the game offers mods' code: gate

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## gate

The downward gate: a barrier its switches open and shut, which holds one of the room's places for what its enemies launch while its column stands, as the cartridge's column is one of its enemies' shots. Shut as the room is set up, it takes a place, unless the player holds still what enemies launch then, as in indirect G-Mode, when the cartridge drops the column's shot; opening, it gives it back once its column has risen out of sight; shutting, it takes one as its column starts down after the open gate's wait. With no place free it holds none, and goes on as it would. It shows itself on its first turn (shown on first turn). It lays its switch beside itself (lays), which a room's file does not place.

It has all a [barrier](code-barrier.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### gate: what you can call

#### `self:switch_colour()`

The colour of its switch.

**Gives** one of "blue", "red", "green", "yellow".

#### `self:set_switch_colour(switch_colour)`

Sets it: the colour of its switch.

| Given | Written as | What it is |
| --- | --- | --- |
| `switch_colour` | one of "blue", "red", "green", "yellow" | The colour of its switch. |

#### `self:switch_side()`

The side of it its switch is on, which its housing reaches out to.

**Gives** one of "left", "right".

#### `self:set_switch_side(switch_side)`

Sets it: the side of it its switch is on, which its housing reaches out to.

| Given | Written as | What it is |
| --- | --- | --- |
| `switch_side` | one of "left", "right" | The side of it its switch is on, which its housing reaches out to. |

#### `self:rise_updates()`

The updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an update.

**Gives** whole number.

#### `self:set_rise_updates(rise_updates)`

Sets it: the updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `rise_updates` | whole number | The updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an update. |

#### `self:lower_delay()`

The updates from the one it starts to shut on to the one its column starts down: the open gate's wait.

**Gives** whole number.

#### `self:set_lower_delay(lower_delay)`

Sets it: the updates from the one it starts to shut on to the one its column starts down: the open gate's wait.

| Given | Written as | What it is |
| --- | --- | --- |
| `lower_delay` | whole number | The updates from the one it starts to shut on to the one its column starts down: the open gate's wait. |

#### `self:lays(content)`

Its switch, of its colour and on its side: at the gate's own place, from which it stands out to that side, and there when the gate is. It never opens, and tells the gate each time the right shot lands, which opens it or shuts it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the switch from its definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it.

#### `self:switch(content)`

A new switch of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the switch from its definition. |

**Gives** gate_switch: the switch.

#### `self:shown_at_rest(content)`

What it shows as its room is entered: shut, turned to its switch's side, and its switch beside it, which it lays.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: its housing and column, and its switch over them.

#### `self:take_place()`

Takes one of the room's places for its column, if one is free.

#### `self:give_back_place()`

Gives back the place its column held, if it held one.

#### `self:place()`

The place its column holds, or null while it holds none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_place(place?)`

Sets it: the place its column holds, or null while it holds none.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | something of the game's own, to keep and to give back; may be left out | The place its column holds, or null while it holds none. |

#### `self:was_open()`

Whether it was open as its last turn ended.

**Gives** boolean.

#### `self:set_was_open(was_open)`

Sets it: whether it was open as its last turn ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_open` | boolean | Whether it was open as its last turn ended. |

#### `self:moving()`

The updates since it began to open or to shut, counting that one as nought; null once neither is under way.

**Gives** whole number or nil.

#### `self:set_moving(moving?)`

Sets it: the updates since it began to open or to shut, counting that one as nought; null once neither is under way.

| Given | Written as | What it is |
| --- | --- | --- |
| `moving` | whole number; may be left out | The updates since it began to open or to shut, counting that one as nought; null once neither is under way. |

#### `self:shown()`

What it showed as its last turn ended, its housing and its column as they lay, by the name of the picture they make, and whether that turn moved it on to another.

**Gives** picture: text, moved: boolean.

#### `self:set_shown(picture, moved)`

Sets it: what it showed as its last turn ended, its housing and its column as they lay, by the name of the picture they make, and whether that turn moved it on to another.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | What it showed as its last turn ended, its housing and its column as they lay, by the name of the picture they make, and whether that turn moved it on to another. |
| `moved` | boolean | What it showed as its last turn ended, its housing and its column as they lay, by the name of the picture they make, and whether that turn moved it on to another. |

### gate: what your code may give

#### `switch_colour(self)`

The colour of its switch.

**Gives** one of "blue", "red", "green", "yellow".

#### `switch_side(self)`

The side of it its switch is on, which its housing reaches out to.

**Gives** one of "left", "right".

#### `rise_updates(self)`

The updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an update.

**Gives** whole number.

#### `lower_delay(self)`

The updates from the one it starts to shut on to the one its column starts down: the open gate's wait.

**Gives** whole number.

#### `lays(self, content)`

Its switch, of its colour and on its side: at the gate's own place, from which it stands out to that side, and there when the gate is. It never opens, and tells the gate each time the right shot lands, which opens it or shuts it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the switch from its definition. |

**Gives** something of the game's own, to keep and to give back: what it lays in the room with it.

#### `switch(self, content)`

A new switch of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | What makes the switch from its definition. |

**Gives** gate_switch: the switch.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: shut, turned to its switch's side, and its switch beside it, which it lays.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: its housing and column, and its switch over them.

#### `take_place(self)`

Takes one of the room's places for its column, if one is free.

#### `give_back_place(self)`

Gives back the place its column held, if it held one.
