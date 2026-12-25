# What the game offers mods' code: nuclear_waffle

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## nuclear_waffle

A Nuclear Waffle: a chain of fire that leaps out of the lava, sweeps over in a great arc and plunges back in on the far side, then waits and does it again. Nothing harms it. Shots pass its head by and stop dead on the four links that burn, which are its shots "link" (nuclear waffle link), as the cartridge's are; the links between those are only seen.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### nuclear_waffle: what you can call

#### `self:turn_speed()`

How far its sweep turns each update, in 256ths of an angle step.

**Gives** whole number.

#### `self:set_turn_speed(turn_speed)`

Sets it: how far its sweep turns each update, in 256ths of an angle step.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_speed` | whole number | How far its sweep turns each update, in 256ths of an angle step. |

#### `self:orbit_radius()`

The radius of its arc, in pixels.

**Gives** whole number.

#### `self:set_orbit_radius(orbit_radius)`

Sets it: the radius of its arc, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `orbit_radius` | whole number | The radius of its arc, in pixels. |

#### `self:backward()`

Whether its sweep turns the other way round.

**Gives** boolean.

#### `self:set_backward(backward)`

Sets it: whether its sweep turns the other way round.

| Given | Written as | What it is |
| --- | --- | --- |
| `backward` | boolean | Whether its sweep turns the other way round. |

#### `self:wait_updates()`

How many updates it waits in the lava between sweeps.

**Gives** whole number.

#### `self:set_wait_updates(wait_updates)`

Sets it: how many updates it waits in the lava between sweeps.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait_updates` | whole number | How many updates it waits in the lava between sweeps. |

#### `self:start_angle()`

The angle its sweep starts from, in 256ths of a step.

**Gives** whole number.

#### `self:end_angle()`

The angle its sweep ends at.

**Gives** whole number.

#### `self:has_reached(angle, mark)`

Whether an angle of the sweep has come as far as `mark`, the way the sweep turns.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle of a part of the chain, in 256ths of an angle step. |
| `mark` | whole number | The angle asked about, in the same. |

**Gives** boolean: true once it has.

#### `self:clamp(angle)`

An angle held within the sweep, and whether it has reached the sweep's end.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle of a part of the chain, in 256ths of an angle step; one trailing before the sweep's start is held at the start. |

**Gives** angle: whole number, finished: boolean: the angle, no further than the sweep's end; and whether it is there.

#### `self:point_at(angle)`

The place on its arc at an angle of the sweep, on whole pixels by the cartridge's short product.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of an angle step, of which only whole steps count. |

**Gives** x: number, y: number: the place in the room.

#### `self:cross(passage, angle, at_x, at_y)`

Notes how far through the lava's surface a part of the chain at `angle` has come, and throws up a splash at `at` when it has just broken the surface either way.

| Given | Written as | What it is |
| --- | --- | --- |
| `passage` | one of "not_yet_out", "out", "back_under" | How far that part had come, which is brought up to date. |
| `angle` | whole number | Where on the sweep it is, in 256ths of an angle step. |
| `at_x` | number | Where in the room its splash is left: where it was before this update moves it. Across. |
| `at_y` | number | Where in the room its splash is left: where it was before this update moves it. Down. |

**Gives** one of "not_yet_out", "out", "back_under": how far through the surface it is now.

#### `self:show_links()`

Puts every link, and its picture, where the link is.

#### `self:burning()`

How far through the surface each burning link has come, the one nearest the head first.

**Gives** table, a list of one of "not_yet_out", "out", "back_under".

#### `self:trail()`

How far through the surface each link between them has come, the one nearest the head first.

**Gives** table, a list of one of "not_yet_out", "out", "back_under".

#### `self:burning_at()`

Where each burning link is, from the head.

**Gives** table, a list of table of `x`, `y`.

#### `self:trail_at()`

Where each link between them is, from the head.

**Gives** table, a list of table of `x`, `y`.

#### `self:links()`

Its burning links, each a shot of its own holding one of the room's places for what enemies launch. Null for a link the room had no place for, which is not there at all. They are fired in order, so those that got one are always the nearest the head.

**Gives** table, a list of nuclear_waffle_link.

#### `self:head()`

How far through the surface its head has come.

**Gives** one of "not_yet_out", "out", "back_under".

#### `self:set_head(head)`

Sets it: how far through the surface its head has come.

| Given | Written as | What it is |
| --- | --- | --- |
| `head` | one of "not_yet_out", "out", "back_under" | How far through the surface its head has come. |

#### `self:link_player()`

What steps the timeline its burning links all show; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_link_player(link_player?)`

Sets it: what steps the timeline its burning links all show; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `link_player` | something of the game's own, to keep and to give back; may be left out | What steps the timeline its burning links all show; null until it has entered its room. |

#### `self:trail_player()`

What steps the timeline the links between them all show; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_trail_player(trail_player?)`

Sets it: what steps the timeline the links between them all show; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `trail_player` | something of the game's own, to keep and to give back; may be left out | What steps the timeline the links between them all show; null until it has entered its room. |

#### `self:origin()`

Where it was placed, on whole pixels: the middle of its arc.

**Gives** x: number, y: number.

#### `self:set_origin(x, y)`

Sets it: where it was placed, on whole pixels: the middle of its arc.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels: the middle of its arc. Across. |
| `y` | number | Where it was placed, on whole pixels: the middle of its arc. Down. |

#### `self:wait()`

The updates left of its wait before its next sweep.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left of its wait before its next sweep.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left of its wait before its next sweep. |

#### `self:sweeping()`

Whether it is sweeping over, and not waiting in the lava.

**Gives** boolean.

#### `self:set_sweeping(sweeping)`

Sets it: whether it is sweeping over, and not waiting in the lava.

| Given | Written as | What it is |
| --- | --- | --- |
| `sweeping` | boolean | Whether it is sweeping over, and not waiting in the lava. |

#### `self:angle()`

How far round its arc the sweep has turned, in 256ths of an angle step.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: how far round its arc the sweep has turned, in 256ths of an angle step.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | How far round its arc the sweep has turned, in 256ths of an angle step. |

### nuclear_waffle: what your code may give

#### `turn_speed(self)`

How far its sweep turns each update, in 256ths of an angle step.

**Gives** whole number.

#### `orbit_radius(self)`

The radius of its arc, in pixels.

**Gives** whole number.

#### `backward(self)`

Whether its sweep turns the other way round.

**Gives** boolean.

#### `wait_updates(self)`

How many updates it waits in the lava between sweeps.

**Gives** whole number.

#### `start_angle(self)`

The angle its sweep starts from, in 256ths of a step.

**Gives** whole number.

#### `end_angle(self)`

The angle its sweep ends at.

**Gives** whole number.

#### `has_reached(self, angle, mark)`

Whether an angle of the sweep has come as far as `mark`, the way the sweep turns.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle of a part of the chain, in 256ths of an angle step. |
| `mark` | whole number | The angle asked about, in the same. |

**Gives** boolean: true once it has.

#### `clamp(self, angle)`

An angle held within the sweep, and whether it has reached the sweep's end.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle of a part of the chain, in 256ths of an angle step; one trailing before the sweep's start is held at the start. |

**Gives** angle: whole number, finished: boolean: the angle, no further than the sweep's end; and whether it is there.

#### `point_at(self, angle)`

The place on its arc at an angle of the sweep, on whole pixels by the cartridge's short product.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The angle, in 256ths of an angle step, of which only whole steps count. |

**Gives** x: number, y: number: the place in the room.

#### `cross(self, passage, angle, at_x, at_y)`

Notes how far through the lava's surface a part of the chain at `angle` has come, and throws up a splash at `at` when it has just broken the surface either way.

| Given | Written as | What it is |
| --- | --- | --- |
| `passage` | one of "not_yet_out", "out", "back_under" | How far that part had come, which is brought up to date. |
| `angle` | whole number | Where on the sweep it is, in 256ths of an angle step. |
| `at_x` | number | Where in the room its splash is left: where it was before this update moves it. Across. |
| `at_y` | number | Where in the room its splash is left: where it was before this update moves it. Down. |

**Gives** one of "not_yet_out", "out", "back_under": how far through the surface it is now.

#### `show_links(self)`

Puts every link, and its picture, where the link is.
