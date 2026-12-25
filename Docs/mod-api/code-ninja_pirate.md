# What the game offers mods' code: ninja_pirate

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ninja_pirate

A ninja Space Pirate: it holds one of two posts at either end of a room. Roused, it throws its claws at Samus, kicks her if she comes close, somersaults to its other post when she stands between them, and from there dives at her with a kick and runs back. A shot coming near makes it flinch out of the way.

It has all a [space_pirate](code-space_pirate.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ninja_pirate: what you can call

#### `self:starts_at_left_post()`

Whether the post it starts at is the left one.

**Gives** boolean.

#### `self:set_starts_at_left_post(starts_at_left_post)`

Sets it: whether the post it starts at is the left one.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_at_left_post` | boolean | Whether the post it starts at is the left one. |

#### `self:post_distance()`

How far apart its two posts are, in pixels.

**Gives** whole number.

#### `self:set_post_distance(post_distance)`

Sets it: how far apart its two posts are, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `post_distance` | whole number | How far apart its two posts are, in pixels. |

#### `self:sided(timeline, side)`

The name of one of its timelines for a side.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without a side. |
| `side` | one of "left", "right" | The side. |

**Gives** text: the name with the side.

#### `self:facing_samus()`

The way it turns to face Samus: right only while her whole pixel lies right of its own, as on the cartridge.

**Gives** one of "left", "right".

#### `self:flinches()`

Flinches, facing Samus, if the shot it watches has come near; returns whether it did. It watches one shot: the one still flying in the highest of her shots' places that holds one, and no other when that one is far off.

**Gives** boolean: true where it flinched.

#### `self:kicks()`

Kicks, facing Samus, if she is close by whole pixels; returns whether it did.

**Gives** boolean: true where it kicked.

#### `self:leave_dust()`

Leaves a puff of dust to either side of its feet.

#### `self:gold()`

The colours its dive-kick flashes it in ("gold_colours"), shown under gold colours.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_gold(gold)`

Sets it: the colours its dive-kick flashes it in ("gold_colours"), shown under gold colours.

| Given | Written as | What it is |
| --- | --- | --- |
| `gold` | something of the game's own, to keep and to give back | The colours its dive-kick flashes it in ("gold_colours"), shown under gold colours. |

#### `self:doing()`

What it is doing.

**Gives** one of "still", "awaiting", "active", "spin_rising", "spin_falling", "ready", "dive_jump", "dive", "walk_to_post".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "still", "awaiting", "active", "spin_rising", "spin_falling", "ready", "dive_jump", "dive", "walk_to_post" | What it is doing. |

#### `self:heading()`

The way it somersaults, dives or runs, as the cue that set it off said.

**Gives** one of "left", "right".

#### `self:set_heading(heading)`

Sets it: the way it somersaults, dives or runs, as the cue that set it off said.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | one of "left", "right" | The way it somersaults, dives or runs, as the cue that set it off said. |

#### `self:left_post()`

Where across the room its left post is, in pixels.

**Gives** whole number.

#### `self:set_left_post(left_post)`

Sets it: where across the room its left post is, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_post` | whole number | Where across the room its left post is, in pixels. |

#### `self:right_post()`

Where across the room its right post is, in pixels.

**Gives** whole number.

#### `self:set_right_post(right_post)`

Sets it: where across the room its right post is, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `right_post` | whole number | Where across the room its right post is, in pixels. |

#### `self:midpoint()`

Where across the room the middle between its posts is, in pixels: the top of its somersault, and what Samus must be near for it to leap.

**Gives** whole number.

#### `self:set_midpoint(midpoint)`

Sets it: where across the room the middle between its posts is, in pixels: the top of its somersault, and what Samus must be near for it to leap.

| Given | Written as | What it is |
| --- | --- | --- |
| `midpoint` | whole number | Where across the room the middle between its posts is, in pixels: the top of its somersault, and what Samus must be near for it to leap. |

#### `self:floor_y()`

The height in the room it was placed at, in pixels, which it is put back to as a dive lands.

**Gives** whole number.

#### `self:set_floor_y(floor_y)`

Sets it: the height in the room it was placed at, in pixels, which it is put back to as a dive lands.

| Given | Written as | What it is |
| --- | --- | --- |
| `floor_y` | whole number | The height in the room it was placed at, in pixels, which it is put back to as a dive lands. |

#### `self:spin_speed()`

How fast its somersault goes across, in pixels an update: from nothing up to the middle, and down to nothing at its end.

**Gives** number.

#### `self:set_spin_speed(spin_speed)`

Sets it: how fast its somersault goes across, in pixels an update: from nothing up to the middle, and down to nothing at its end.

| Given | Written as | What it is |
| --- | --- | --- |
| `spin_speed` | number | How fast its somersault goes across, in pixels an update: from nothing up to the middle, and down to nothing at its end. |

#### `self:dive_speed()`

How fast it goes up in the leap before its dive, and then down in the dive, slowing in both.

**Gives** number.

#### `self:set_dive_speed(dive_speed)`

Sets it: how fast it goes up in the leap before its dive, and then down in the dive, slowing in both.

| Given | Written as | What it is |
| --- | --- | --- |
| `dive_speed` | number | How fast it goes up in the leap before its dive, and then down in the dive, slowing in both. |

### ninja_pirate: what your code may give

#### `turned_way(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

A shot fired level goes up and away from the way it came; any other goes straight down.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** across: whole number, down: whole number: 1 for right or down, -1 for left or up, and 0 for neither.

#### `starts_at_left_post(self)`

Whether the post it starts at is the left one.

**Gives** boolean.

#### `post_distance(self)`

How far apart its two posts are, in pixels.

**Gives** whole number.

#### `sided(self, timeline, side)`

The name of one of its timelines for a side.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without a side. |
| `side` | one of "left", "right" | The side. |

**Gives** text: the name with the side.

#### `facing_samus(self)`

The way it turns to face Samus: right only while her whole pixel lies right of its own, as on the cartridge.

**Gives** one of "left", "right".

#### `flinches(self)`

Flinches, facing Samus, if the shot it watches has come near; returns whether it did. It watches one shot: the one still flying in the highest of her shots' places that holds one, and no other when that one is far off.

**Gives** boolean: true where it flinched.

#### `kicks(self)`

Kicks, facing Samus, if she is close by whole pixels; returns whether it did.

**Gives** boolean: true where it kicked.

#### `leave_dust(self)`

Leaves a puff of dust to either side of its feet.
