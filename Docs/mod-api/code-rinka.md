# What the game offers mods' code: rinka

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## rinka

A Rinka: a ring of fire that swells out of its source, hangs a moment, and then flies straight at where Samus was, until it has left the view. Its source makes another.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### rinka: what you can call

#### `self:source()`

The source that made it, as those in Mother Brain's room are made; none for one placed in its room.

**Gives** rinka_spawner or nil.

#### `self:set_source(source?)`

Sets it: the source that made it, as those in Mother Brain's room are made; none for one placed in its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | rinka_spawner; may be left out | The source that made it, as those in Mother Brain's room are made; none for one placed in its room. |

#### `self:come_from(source)`

Says which spawner it came from.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | rinka_spawner | The spawner. |

#### `self:quiet()`

Whether it is one of Mother Brain's, which a source made: killed, it leaves only a puff, and forms again in its place in a little while rather than going (dies at once).

**Gives** boolean.

#### `self:is_reached_by_blast()`

Forming it takes no shot and no touch, and a power bomb's blast reaches it all the same, but not once its life has hidden it.

**Gives** boolean.

#### `self:end()`

Ends it, as Mother Brain's end of her first form ends her Rinkas: on its next turn of its own, frozen or not, it dies as a killed one does, leaving its death's effect and its drop, as the cartridge's special Rinka runs its death on its next main step once she has asked for it.

#### `self:dies_for_ending()`

Dies now if it has been ended, and says whether it did: in the death its data gives when no hit decides it, as the cartridge's ending gives it the small death explosion whatever killed it last.

**Gives** boolean: true where it died.

#### `self:leave_puff()`

Leaves its puff where it is, unless it is hidden. The puff is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays, and is not made with none free.

#### `self:shown_at_rest(content)`

What it shows once it has formed: the first picture of its life.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `self:begin_forming()`

Starts its life over where it stands: hidden, forming.

#### `self:leave_flight()`

Out of the window it flies or forms in, it forms again, as the cartridge recycles it: an ordinary one where it was placed, one of Mother Brain's where its source places it anew by the view then. It goes there by the whole pixels, keeping the fractions it flew to.

#### `self:is_in_flight_window()`

Whether it is inside the window it flies in: the screen widened by its margin on every side, the far edges outside, and nothing above or left of the room. The screen is the part of the room play goes by: the cartridge's, and the display too without TAS SYNC.

**Gives** boolean: true while it is inside.

#### `self:hide(hidden)`

Takes it out of sight and out of reach of shots and touch, or brings it back.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden` | boolean | True to hide it, false to bring it out. |

#### `self:respawn_in()`

What is left of its wait to form again, killed.

**Gives** whole number.

#### `self:set_respawn_in(respawn_in)`

Sets it: what is left of its wait to form again, killed.

| Given | Written as | What it is |
| --- | --- | --- |
| `respawn_in` | whole number | What is left of its wait to form again, killed. |

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:aim()`

The updates left before it takes aim and flies.

**Gives** whole number.

#### `self:set_aim(aim)`

Sets it: the updates left before it takes aim and flies.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim` | whole number | The updates left before it takes aim and flies. |

#### `self:hidden()`

Whether it is unseen, and takes no shot and no touch.

**Gives** boolean.

#### `self:set_hidden(hidden)`

Sets it: whether it is unseen, and takes no shot and no touch.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden` | boolean | Whether it is unseen, and takes no shot and no touch. |

#### `self:in_hiding()`

Whether its life's cue "hide" has hidden it, until it fires: the cartridge's hidden Rinka, which a power bomb's blast passes over, where one only forming, taking no shot and no touch, is reached.

**Gives** boolean.

#### `self:set_in_hiding(in_hiding)`

Sets it: whether its life's cue "hide" has hidden it, until it fires: the cartridge's hidden Rinka, which a power bomb's blast passes over, where one only forming, taking no shot and no touch, is reached.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_hiding` | boolean | Whether its life's cue "hide" has hidden it, until it fires: the cartridge's hidden Rinka, which a power bomb's blast passes over, where one only forming, taking no shot and no touch, is reached. |

#### `self:ending()`

Whether it has been ended (end), to die on its next turn of its own.

**Gives** boolean.

#### `self:set_ending(ending)`

Sets it: whether it has been ended (end), to die on its next turn of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `ending` | boolean | Whether it has been ended (end), to die on its next turn of its own. |

#### `self:home()`

Where it forms: where it was placed in the room.

**Gives** x: number, y: number.

#### `self:set_home(x, y)`

Sets it: where it forms: where it was placed in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it forms: where it was placed in the room. Across. |
| `y` | number | Where it forms: where it was placed in the room. Down. |

### rinka: what your code may give

#### `source(self)`

The source that made it, as those in Mother Brain's room are made; none for one placed in its room.

**Gives** rinka_spawner or nil.

#### `come_from(self, source)`

Says which spawner it came from.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | rinka_spawner | The spawner. |

#### `quiet(self)`

Whether it is one of Mother Brain's, which a source made: killed, it leaves only a puff, and forms again in its place in a little while rather than going (dies at once).

**Gives** boolean.

#### `is_reached_by_blast(self)`

Forming it takes no shot and no touch, and a power bomb's blast reaches it all the same, but not once its life has hidden it.

**Gives** boolean.

#### `end(self)`

Ends it, as Mother Brain's end of her first form ends her Rinkas: on its next turn of its own, frozen or not, it dies as a killed one does, leaving its death's effect and its drop, as the cartridge's special Rinka runs its death on its next main step once she has asked for it.

#### `dies_for_ending(self)`

Dies now if it has been ended, and says whether it did: in the death its data gives when no hit decides it, as the cartridge's ending gives it the small death explosion whatever killed it last.

**Gives** boolean: true where it died.

#### `leave_puff(self)`

Leaves its puff where it is, unless it is hidden. The puff is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays, and is not made with none free.

#### `shown_at_rest(self, content)`

What it shows once it has formed: the first picture of its life.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `begin_forming(self)`

Starts its life over where it stands: hidden, forming.

#### `leave_flight(self)`

Out of the window it flies or forms in, it forms again, as the cartridge recycles it: an ordinary one where it was placed, one of Mother Brain's where its source places it anew by the view then. It goes there by the whole pixels, keeping the fractions it flew to.

#### `is_in_flight_window(self)`

Whether it is inside the window it flies in: the screen widened by its margin on every side, the far edges outside, and nothing above or left of the room. The screen is the part of the room play goes by: the cartridge's, and the display too without TAS SYNC.

**Gives** boolean: true while it is inside.

#### `hide(self, hidden)`

Takes it out of sight and out of reach of shots and touch, or brings it back.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden` | boolean | True to hide it, false to bring it out. |
