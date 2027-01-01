# What the game offers mods' code: sequence

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## sequence

A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names. A mod's code may take the place of any member of one whose code it is (scripted sequence).

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### sequence: what you can call

#### `self:starts_when()`

The condition under which the sequence starts by itself as the room is set up; null when it waits to be told.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_starts_when(starts_when?)`

Sets it: the condition under which the sequence starts by itself as the room is set up; null when it waits to be told.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_when` | something of the game's own, to keep and to give back; may be left out | The condition under which the sequence starts by itself as the room is set up; null when it waits to be told. |

#### `self:starts_at_entry()`

The entry point whose use starts the sequence as the room is set up; empty for none.

**Gives** text.

#### `self:set_starts_at_entry(starts_at_entry)`

Sets it: the entry point whose use starts the sequence as the room is set up; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_at_entry` | text | The entry point whose use starts the sequence as the room is set up; empty for none. |

#### `self:remembered_as()`

The fact recorded when the sequence finishes; empty for none.

**Gives** text.

#### `self:set_remembered_as(remembered_as)`

Sets it: the fact recorded when the sequence finishes; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `remembered_as` | text | The fact recorded when the sequence finishes; empty for none. |

#### `self:present_when()`

The condition it is in its room by, asked as the room is set up; none for a sequence that is always there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_present_when(present_when?)`

Sets it: the condition it is in its room by, asked as the room is set up; none for a sequence that is always there.

| Given | Written as | What it is |
| --- | --- | --- |
| `present_when` | something of the game's own, to keep and to give back; may be left out | The condition it is in its room by, asked as the room is set up; none for a sequence that is always there. |

#### `self:is_running()`

Whether the sequence is playing.

**Gives** boolean.

#### `self:set_is_running(is_running)`

Sets it: whether the sequence is playing.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_running` | boolean | Whether the sequence is playing. |

#### `self:elapsed()`

How many updates the sequence has played since it started.

**Gives** whole number.

#### `self:set_elapsed(elapsed)`

Sets it: how many updates the sequence has played since it started.

| Given | Written as | What it is |
| --- | --- | --- |
| `elapsed` | whole number | How many updates the sequence has played since it started. |

#### `self:stops()`

What of the room waits while the sequence is playing: nothing, unless the sequence says otherwise, as one that holds the player still while it moves them does. Play asks as each update begins.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `self:room()`

The room the sequence is of, from the room's setting up on.

**Gives** room.

#### `self:setup(room)`

Puts the sequence at its start, and starts it if its condition says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, with everything else of it already there. |

#### `self:start()`

Starts the sequence from the beginning. Starting one that is playing changes nothing.

#### `self:on_started()`

Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here.

#### `self:open_update(room)`

Plays the sequence's part of the opening of an update, if it is running and has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, whose liquid has just moved. |

#### `self:step_blocks(room)`

Plays the sequence's part of a step of the room's animated blocks outside play, if it is running and has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, which a passage between rooms is stepping in part. |

#### `self:step(room)`

Plays one update of the sequence if it is running.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, in whose session's progress its fact is recorded as it finishes. |

#### `self:play(room, elapsed)`

Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |
| `elapsed` | whole number | How many updates have gone by since it started: none on its first. |

**Gives** boolean: true once it is over.

#### `self:step_held(room)`

Plays the sequence's part of an update on which the room is held still, if it is running.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room held still, handed on to while room held. |

#### `self:while_room_held(room)`

Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |

#### `self:triggered(what)`

Told `what` by a trigger of the room, a rule or other code: "start" starts it, and any other word is on told's.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

#### `self:on_told(what)`

Called when the sequence is told anything but "start". A sequence that knows other words acts on them here.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

#### `self:room_field()`

The room it was set up in; null before.

**Gives** room or nil.

#### `self:set_room_field(room_field?)`

Sets it: the room it was set up in; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_field` | room; may be left out | The room it was set up in; null before. |

### sequence: what your code may give

#### `starts_when(self)`

The condition under which the sequence starts by itself as the room is set up; null when it waits to be told.

**Gives** something of the game's own, to keep and to give back or nil.

#### `starts_at_entry(self)`

The entry point whose use starts the sequence as the room is set up; empty for none.

**Gives** text.

#### `remembered_as(self)`

The fact recorded when the sequence finishes; empty for none.

**Gives** text.

#### `present_when(self)`

The condition it is in its room by, asked as the room is set up; none for a sequence that is always there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `is_running(self)`

Whether the sequence is playing.

**Gives** boolean.

#### `elapsed(self)`

How many updates the sequence has played since it started.

**Gives** whole number.

#### `stops(self)`

What of the room waits while the sequence is playing: nothing, unless the sequence says otherwise, as one that holds the player still while it moves them does. Play asks as each update begins.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `room(self)`

The room the sequence is of, from the room's setting up on.

**Gives** room.

#### `setup(self, room)`

Puts the sequence at its start, and starts it if its condition says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, with everything else of it already there. |

#### `start(self)`

Starts the sequence from the beginning. Starting one that is playing changes nothing.

#### `on_started(self)`

Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here.

#### `open_update(self, room)`

Plays the sequence's part of the opening of an update, if it is running and has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, whose liquid has just moved. |

#### `step_blocks(self, room)`

Plays the sequence's part of a step of the room's animated blocks outside play, if it is running and has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, which a passage between rooms is stepping in part. |

#### `step(self, room)`

Plays one update of the sequence if it is running.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is of, in whose session's progress its fact is recorded as it finishes. |

#### `play(self, room, elapsed)`

Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |
| `elapsed` | whole number | How many updates have gone by since it started: none on its first. |

**Gives** boolean: true once it is over.

#### `step_held(self, room)`

Plays the sequence's part of an update on which the room is held still, if it is running.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room held still, handed on to while room held. |

#### `while_room_held(self, room)`

Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the sequence is of. |

#### `triggered(self, what)`

Told `what` by a trigger of the room, a rule or other code: "start" starts it, and any other word is on told's.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

#### `on_told(self, what)`

Called when the sequence is told anything but "start". A sequence that knows other words acts on them here.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |
