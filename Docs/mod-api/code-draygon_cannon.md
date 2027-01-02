# What the game offers mods' code: draygon_cannon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## draygon_cannon

One of the cannons in the walls of Draygon's chamber. Behind its shield only what its data lets through harms it: a few missiles, or one super missile. Draygon has it fire at Samus. Broken, it spits sparks: it hurts to touch, and a grapple beam takes hold of it and drains her for as long as she holds on, which is Draygon's undoing.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### draygon_cannon: what you can call

#### `self:which()`

Which of the chamber's cannons it is, as Draygon's data names the cannon of each of its turns.

**Gives** text.

#### `self:set_which(which)`

Sets it: which of the chamber's cannons it is, as Draygon's data names the cannon of each of its turns.

| Given | Written as | What it is |
| --- | --- | --- |
| `which` | text | Which of the chamber's cannons it is, as Draygon's data names the cannon of each of its turns. |

#### `self:starts_broken()`

Whether it is already broken when Samus arrives.

**Gives** boolean.

#### `self:set_starts_broken(starts_broken)`

Sets it: whether it is already broken when Samus arrives.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_broken` | boolean | Whether it is already broken when Samus arrives. |

#### `self:broken_patch()`

The room's patch that makes its two blocks the spikes they are once it is broken.

**Gives** text.

#### `self:set_broken_patch(broken_patch)`

Sets it: the room's patch that makes its two blocks the spikes they are once it is broken.

| Given | Written as | What it is |
| --- | --- | --- |
| `broken_patch` | text | The room's patch that makes its two blocks the spikes they are once it is broken. |

#### `self:told_as_it_breaks()`

What is told "break" as it breaks, or as its room is set up where it is broken from the start: what makes its two blocks the spikes they then are.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_as_it_breaks(told_as_it_breaks)`

Sets it: what is told "break" as it breaks, or as its room is set up where it is broken from the start: what makes its two blocks the spikes they then are.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_as_it_breaks` | something of the game's own, to keep and to give back | What is told "break" as it breaks, or as its room is set up where it is broken from the start: what makes its two blocks the spikes they then are. |

#### `self:is_broken()`

Whether it is broken.

**Gives** boolean.

#### `self:set_is_broken(is_broken)`

Sets it: whether it is broken.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_broken` | boolean | Whether it is broken. |

#### `self:can_be_latched()`

Whether the grapple beam can take hold of it now: once it is broken and its wires are bare.

**Gives** boolean.

#### `self:latch_point()`

Broken, it is two spike blocks, one above the other, and a line holds at the middle of whichever of the two its end reached, as the cartridge's line holds a block.

**Gives** x: number, y: number.

#### `self:latched(at_x, at_y)`

Called as the grapple beam takes hold of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room the beam's end is. Across. |
| `at_y` | number | Where in the room the beam's end is. Down. |

#### `self:unlatched()`

Called as the grapple beam lets go of it.

#### `self:fire_at_samus_from(from_x, from_y)`

Fires at Samus a shot that appears at `from`, if it is whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_x` | number | Where in the room the shot appears, which its aim at her is taken from too. Across. |
| `from_y` | number | Where in the room the shot appears, which its aim at her is taken from too. Down. |

#### `self:face_out_of_the_wall(visual)`

Has its pictures, drawn as it faces left and all of one size, reach out of the wall to the side it faces: where it faces right they are turned over about its place, and lie before that where the turn brings them to the place its data gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | What shows them, showing one. |

#### `self:out_of_the_wall(facing, size_x, size_y)`

How its pictures are turned as it faces a way, and where their corner then lies from its place (face out of the wall).

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |
| `size_x` | whole number | The size of its pictures, all of one size. Across. |
| `size_y` | whole number | The size of its pictures, all of one size. Down. |

**Gives** turn: one of "none", "flip_x", "flip_y", "swap_axes", offset_x: whole number, offset_y: whole number: the turn, and the corner.

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: its housing, and its shield or, broken from the start, its sparks, facing out of its wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:patches_at_rest(content)`

The patches of its room's tiles it lays as its room is entered: its broken patch, where it starts broken.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, which it needs nothing of. |

**Gives** table, a list of text: the patches' names.

#### `self:show_housing(timeline)`

Shows its housing by the timeline of a name for the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without the way it faces. |

#### `self:break()`

Breaks it: its shield is gone for good and it spits sparks. Its blocks become spikes straight after, by its patch.

#### `self:picture_offsets()`

How far the corner of its pictures lies from its place as they are shown, in pixels, for each way it faces.

**Gives** something of the game's own, to keep and to give back.

#### `self:latched_field()`

Whether Samus's grapple holds it, which drains her while it does.

**Gives** boolean.

#### `self:set_latched_field(latched_field)`

Sets it: whether Samus's grapple holds it, which drains her while it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `latched_field` | boolean | Whether Samus's grapple holds it, which drains her while it does. |

#### `self:housing()`

What shows its housing; none before it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_housing(housing?)`

Sets it: what shows its housing; none before it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `housing` | something of the game's own, to keep and to give back; may be left out | What shows its housing; none before it is in a room. |

#### `self:latched_lower()`

Whether the line that holds it took hold of the lower of its two blocks.

**Gives** boolean.

#### `self:set_latched_lower(latched_lower)`

Sets it: whether the line that holds it took hold of the lower of its two blocks.

| Given | Written as | What it is |
| --- | --- | --- |
| `latched_lower` | boolean | Whether the line that holds it took hold of the lower of its two blocks. |

### draygon_cannon: what your code may give

#### `which(self)`

Which of the chamber's cannons it is, as Draygon's data names the cannon of each of its turns.

**Gives** text.

#### `starts_broken(self)`

Whether it is already broken when Samus arrives.

**Gives** boolean.

#### `broken_patch(self)`

The room's patch that makes its two blocks the spikes they are once it is broken.

**Gives** text.

#### `told_as_it_breaks(self)`

What is told "break" as it breaks, or as its room is set up where it is broken from the start: what makes its two blocks the spikes they then are.

**Gives** something of the game's own, to keep and to give back.

#### `is_broken(self)`

Whether it is broken.

**Gives** boolean.

#### `can_be_latched(self)`

Whether the grapple beam can take hold of it now: once it is broken and its wires are bare.

**Gives** boolean.

#### `latch_point(self)`

Broken, it is two spike blocks, one above the other, and a line holds at the middle of whichever of the two its end reached, as the cartridge's line holds a block.

**Gives** x: number, y: number.

#### `latched(self, at_x, at_y)`

Called as the grapple beam takes hold of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room the beam's end is. Across. |
| `at_y` | number | Where in the room the beam's end is. Down. |

#### `unlatched(self)`

Called as the grapple beam lets go of it.

#### `fire_at_samus_from(self, from_x, from_y)`

Fires at Samus a shot that appears at `from`, if it is whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_x` | number | Where in the room the shot appears, which its aim at her is taken from too. Across. |
| `from_y` | number | Where in the room the shot appears, which its aim at her is taken from too. Down. |

#### `face_out_of_the_wall(self, visual)`

Has its pictures, drawn as it faces left and all of one size, reach out of the wall to the side it faces: where it faces right they are turned over about its place, and lie before that where the turn brings them to the place its data gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | What shows them, showing one. |

#### `out_of_the_wall(self, facing, size_x, size_y)`

How its pictures are turned as it faces a way, and where their corner then lies from its place (face out of the wall).

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |
| `size_x` | whole number | The size of its pictures, all of one size. Across. |
| `size_y` | whole number | The size of its pictures, all of one size. Down. |

**Gives** turn: one of "none", "flip_x", "flip_y", "swap_axes", offset_x: whole number, offset_y: whole number: the turn, and the corner.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: its housing, and its shield or, broken from the start, its sparks, facing out of its wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `patches_at_rest(self, content)`

The patches of its room's tiles it lays as its room is entered: its broken patch, where it starts broken.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, which it needs nothing of. |

**Gives** table, a list of text: the patches' names.

#### `show_housing(self, timeline)`

Shows its housing by the timeline of a name for the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without the way it faces. |

#### `break(self)`

Breaks it: its shield is gone for good and it spits sparks. Its blocks become spikes straight after, by its patch.
