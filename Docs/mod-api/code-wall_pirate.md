# What the game offers mods' code: wall_pirate

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## wall_pirate

A wall Space Pirate: it clings to one wall of a shaft, climbing up and down by chance. When Samus is level with it, it fires a laser across at her and leaps in an arc to the wall opposite.

It has all a [space_pirate](code-space_pirate.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### wall_pirate: what you can call

#### `self:wall()`

The wall it starts on.

**Gives** one of "left", "right".

#### `self:set_wall(wall)`

Sets it: the wall it starts on.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall` | one of "left", "right" | The wall it starts on. |

#### `self:laser_speed()`

How fast its lasers fly, in pixels an update.

**Gives** whole number.

#### `self:set_laser_speed(laser_speed)`

Sets it: how fast its lasers fly, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `laser_speed` | whole number | How fast its lasers fly, in pixels an update. |

#### `self:slow_jump()`

Whether its leap is the slower of the two.

**Gives** boolean.

#### `self:set_slow_jump(slow_jump)`

Sets it: whether its leap is the slower of the two.

| Given | Written as | What it is |
| --- | --- | --- |
| `slow_jump` | boolean | Whether its leap is the slower of the two. |

#### `self:jump_span()`

How far across its leap carries it, in pixels: the width of its shaft.

**Gives** whole number.

#### `self:set_jump_span(jump_span)`

Sets it: how far across its leap carries it, in pixels: the width of its shaft.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_span` | whole number | How far across its leap carries it, in pixels: the width of its shaft. |

#### `self:shown_at_rest(content)`

What it shows as its room is entered: the first picture of its climb down the wall it clings to.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `self:climb_timeline()`

The name of its climbing timeline for its wall and the way it climbs.

**Gives** text.

#### `self:snap_to_wall()`

Puts it against the wall it has reached: less than eleven pixels into its block it goes back to the half block it is in, the block's start or its middle, and further in it goes on to the next block's start.

#### `self:doing()`

What it is doing, as its timelines' cues set it, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:climbs_up()`

Whether it climbs up its wall, and not down.

**Gives** boolean.

#### `self:set_climbs_up(climbs_up)`

Sets it: whether it climbs up its wall, and not down.

| Given | Written as | What it is |
| --- | --- | --- |
| `climbs_up` | boolean | Whether it climbs up its wall, and not down. |

#### `self:arc_centre()`

The middle of the half oval its leap follows, in the room's pixels: halfway across its shaft, at the height it leaped from.

**Gives** x: whole number, y: whole number.

#### `self:set_arc_centre(x, y)`

Sets it: the middle of the half oval its leap follows, in the room's pixels: halfway across its shaft, at the height it leaped from.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The middle of the half oval its leap follows, in the room's pixels: halfway across its shaft, at the height it leaped from. Across. |
| `y` | whole number | The middle of the half oval its leap follows, in the room's pixels: halfway across its shaft, at the height it leaped from. Down. |

#### `self:arc_angle()`

Where on its leap it is, in 256ths of a turn: a quarter turn at the left wall and three quarters at the right, none between them at the top.

**Gives** whole number.

#### `self:set_arc_angle(arc_angle)`

Sets it: where on its leap it is, in 256ths of a turn: a quarter turn at the left wall and three quarters at the right, none between them at the top.

| Given | Written as | What it is |
| --- | --- | --- |
| `arc_angle` | whole number | Where on its leap it is, in 256ths of a turn: a quarter turn at the left wall and three quarters at the right, none between them at the top. |

### wall_pirate: what your code may give

#### `wall(self)`

The wall it starts on.

**Gives** one of "left", "right".

#### `laser_speed(self)`

How fast its lasers fly, in pixels an update.

**Gives** whole number.

#### `slow_jump(self)`

Whether its leap is the slower of the two.

**Gives** boolean.

#### `jump_span(self)`

How far across its leap carries it, in pixels: the width of its shaft.

**Gives** whole number.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: the first picture of its climb down the wall it clings to.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `climb_timeline(self)`

The name of its climbing timeline for its wall and the way it climbs.

**Gives** text.

#### `snap_to_wall(self)`

Puts it against the wall it has reached: less than eleven pixels into its block it goes back to the half block it is in, the block's start or its middle, and further in it goes on to the next block's start.
