# What the game offers mods' code: rinka_spawner

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## rinka_spawner

A source of Rinkas that shares a set of places with the other sources in its room, as those in Mother Brain's room do. Each Rinka forms at one of the places: the source's own if it is in view and no other source is using it, otherwise the first in view that is free, otherwise the first that is free at all; the place it takes is its own from then on. Its first is chosen by the view as the room was set up, as the cartridge's door loader reserves it, and a Rinka of its that leaves its window is placed anew at once, by the view then (place anew). Told to "stop", it puts its Rinka out and makes no more. The view is the part of the room play goes by: the cartridge's, and the display too without TAS SYNC (play view, #4568).

It has all a [spawner](code-spawner.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### rinka_spawner: what you can call

#### `self:own_place()`

Which of the places is this source's own.

**Gives** whole number.

#### `self:set_own_place(own_place)`

Sets it: which of the places is this source's own.

| Given | Written as | What it is |
| --- | --- | --- |
| `own_place` | whole number | Which of the places is this source's own. |

#### `self:shown_at_rest(content)`

What a picture of its room shows of it: nothing of a source is seen, so a Rinka it makes, at its own place and seen through.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library the Rinka's definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the Rinka.

#### `self:triggered(what)`

Told a word by a trigger of the room, a rule or another thing of it: "stop", which ends its Rinka and has it make no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; any but "stop" is an error. |

#### `self:give_up_place()`

Gives up the place its Rinka held, for one of its killed and waiting to form again.

#### `self:place_anew()`

Gives up the place its Rinka held and takes one again by the view as it stands, for a Rinka of its that has left its window, or was killed and has waited, and forms again: the place it is to form at, in the room's pixels.

**Gives** x: whole number, y: whole number: the place, in the room's pixels.

#### `self:rinka()`

The Rinka it made last, which it puts out when it is stopped; null before its first.

**Gives** rinka or nil.

#### `self:set_rinka(rinka?)`

Sets it: the Rinka it made last, which it puts out when it is stopped; null before its first.

| Given | Written as | What it is |
| --- | --- | --- |
| `rinka` | rinka; may be left out | The Rinka it made last, which it puts out when it is stopped; null before its first. |

#### `self:stopped()`

Whether it has been told to stop, and makes no more Rinkas.

**Gives** boolean.

#### `self:set_stopped(stopped)`

Sets it: whether it has been told to stop, and makes no more Rinkas.

| Given | Written as | What it is |
| --- | --- | --- |
| `stopped` | boolean | Whether it has been told to stop, and makes no more Rinkas. |

#### `self:view_at_set_up()`

The view as the room was set up, which its first Rinka's place is chosen by; null once that is made.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_view_at_set_up(left?, top?, width?, height?)`

Sets it: the view as the room was set up, which its first Rinka's place is chosen by; null once that is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The view as the room was set up, which its first Rinka's place is chosen by; null once that is made. |
| `top` | whole number; may be left out | The view as the room was set up, which its first Rinka's place is chosen by; null once that is made. |
| `width` | whole number; may be left out | The view as the room was set up, which its first Rinka's place is chosen by; null once that is made. |
| `height` | whole number; may be left out | The view as the room was set up, which its first Rinka's place is chosen by; null once that is made. |

### rinka_spawner: what your code may give

#### `own_place(self)`

Which of the places is this source's own.

**Gives** whole number.

#### `shown_at_rest(self, content)`

What a picture of its room shows of it: nothing of a source is seen, so a Rinka it makes, at its own place and seen through.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library the Rinka's definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the Rinka.

#### `triggered(self, what)`

Told a word by a trigger of the room, a rule or another thing of it: "stop", which ends its Rinka and has it make no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; any but "stop" is an error. |

#### `give_up_place(self)`

Gives up the place its Rinka held, for one of its killed and waiting to form again.

#### `place_anew(self)`

Gives up the place its Rinka held and takes one again by the view as it stands, for a Rinka of its that has left its window, or was killed and has waited, and forms again: the place it is to form at, in the room's pixels.

**Gives** x: whole number, y: whole number: the place, in the room's pixels.
