# What the game offers mods' code: reflec

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## reflec

A Reflec: a mirror that hangs where it is placed, facing one of eight ways, and turns Samus's shots another way. A beam, a missile or a super missile goes on as a mirror along its face sends it, launched anew from where it met the Reflec. One that flies along its face is spent on it as a dud. The burst of a bomb is a dud on it too, or is sent flying to the right or straight down. Nothing harms it, and it does not harm her. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### reflec: what you can call

#### `self:faces()`

The way it faces, for good.

**Gives** one of "left", "up_left", "up", "up_right", "right", "down_right", "down", "down_left".

#### `self:set_faces(faces)`

Sets it: the way it faces, for good.

| Given | Written as | What it is |
| --- | --- | --- |
| `faces` | one of "left", "up_left", "up", "up_right", "right", "down_right", "down", "down_left" | The way it faces, for good. |

#### `self:glow()`

Shows the step its glow has come to by the count that starts over with each passage between rooms, so that one that has been out of view, and has taken no turns there, glows as the others do.

#### `self:turns_shots_on_their_owner()`

A shot it turns is turned on Samus, whose shot it is, as on the cartridge ($A3:DC66).

**Gives** boolean.

#### `self:sign(distance)`

1 for more than nothing, -1 for less, and 0 for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the shot goes along one axis. |

**Gives** whole number: 1, -1 or 0.

#### `self:glow_field()`

The steps of its glow; none until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_glow_field(glow_field?)`

Sets it: the steps of its glow; none until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_field` | something of the game's own, to keep and to give back; may be left out | The steps of its glow; none until it is in a room. |

### reflec: what your code may give

#### `faces(self)`

The way it faces, for good.

**Gives** one of "left", "up_left", "up", "up_right", "right", "down_right", "down", "down_left".

#### `glow(self)`

Shows the step its glow has come to by the count that starts over with each passage between rooms, so that one that has been out of view, and has taken no turns there, glows as the others do.

#### `turns_shots_on_their_owner(self)`

A shot it turns is turned on Samus, whose shot it is, as on the cartridge ($A3:DC66).

**Gives** boolean.

#### `turned_way(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

The way a mirror along its face sends a shot on, whichever side of the face it came from: the cartridge's table of what becomes of each way a shot flies ($A3:DCAE). One that flies along the face goes on as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** across: whole number, down: whole number: 1 for right or down, -1 for left or up, and 0 for neither.

#### `way_of(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

The way a shot flies, by which ways across and down it was going. The lights of a special attack, a shinespark's echoes and the burst of a bomb were launched no way at all: the cartridge has them all fly up, but for the spazer attack's, which it has fly down.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** across: whole number, down: whole number: 1 for right and -1 for left, and 1 for down and -1 for up; 0 for a way it does not fly.

#### `sign(self, distance)`

1 for more than nothing, -1 for less, and 0 for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the shot goes along one axis. |

**Gives** whole number: 1, -1 or 0.
