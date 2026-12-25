# What the game offers mods' code: walking_pirate

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## walking_pirate

A walking Space Pirate: it patrols a stretch of floor, turning at walls, ledges and the ends of its beat. When Samus is level with it, it stops and fires three lasers at her, high, middle and low. Some flinch when a shot comes near.

It has all a [space_pirate](code-space_pirate.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### walking_pirate: what you can call

#### `self:patrol_reach()`

How far to either side of where it is placed its beat reaches, in pixels.

**Gives** whole number.

#### `self:set_patrol_reach(patrol_reach)`

Sets it: how far to either side of where it is placed its beat reaches, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `patrol_reach` | whole number | How far to either side of where it is placed its beat reaches, in pixels. |

#### `self:laser_speed()`

How fast its lasers fly, in pixels an update.

**Gives** whole number.

#### `self:set_laser_speed(laser_speed)`

Sets it: how fast its lasers fly, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `laser_speed` | whole number | How fast its lasers fly, in pixels an update. |

#### `self:flinches_from_shots()`

Whether it flinches when one of Samus's shots comes near.

**Gives** boolean.

#### `self:set_flinches_from_shots(flinches_from_shots)`

Sets it: whether it flinches when one of Samus's shots comes near.

| Given | Written as | What it is |
| --- | --- | --- |
| `flinches_from_shots` | boolean | Whether it flinches when one of Samus's shots comes near. |

#### `self:is_level_with_samus()`

Whether Samus is near enough its own height to be fired on.

**Gives** boolean.

#### `self:walk_beat()`

Walks one update the way it faces; it stops to fire, and stops to look about where its beat ends.

#### `self:walking()`

Whether it walks on its turns, as its timelines' cues "walk" and "still" last said.

**Gives** boolean.

#### `self:set_walking(walking)`

Sets it: whether it walks on its turns, as its timelines' cues "walk" and "still" last said.

| Given | Written as | What it is |
| --- | --- | --- |
| `walking` | boolean | Whether it walks on its turns, as its timelines' cues "walk" and "still" last said. |

#### `self:left_post()`

Where across the room its beat ends on the left, in pixels.

**Gives** whole number.

#### `self:set_left_post(left_post)`

Sets it: where across the room its beat ends on the left, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_post` | whole number | Where across the room its beat ends on the left, in pixels. |

#### `self:right_post()`

Where across the room its beat ends on the right, in pixels.

**Gives** whole number.

#### `self:set_right_post(right_post)`

Sets it: where across the room its beat ends on the right, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `right_post` | whole number | Where across the room its beat ends on the right, in pixels. |

### walking_pirate: what your code may give

#### `patrol_reach(self)`

How far to either side of where it is placed its beat reaches, in pixels.

**Gives** whole number.

#### `laser_speed(self)`

How fast its lasers fly, in pixels an update.

**Gives** whole number.

#### `flinches_from_shots(self)`

Whether it flinches when one of Samus's shots comes near.

**Gives** boolean.

#### `is_level_with_samus(self)`

Whether Samus is near enough its own height to be fired on.

**Gives** boolean.

#### `walk_beat(self)`

Walks one update the way it faces; it stops to fire, and stops to look about where its beat ends.
