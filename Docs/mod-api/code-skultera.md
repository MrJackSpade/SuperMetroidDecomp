# What the game offers mods' code: skultera

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## skultera

A Skultera: a fish that swims across the room, bobbing up and down in a wave, and turns round, taking a moment over it, whenever anything is in its way.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### skultera: what you can call

#### `self:speed()`

How far it swims across each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it swims across each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it swims across each update, as a number of pixels. |

#### `self:radius()`

How far above and below its line it bobs, in pixels.

**Gives** whole number.

#### `self:set_radius(radius)`

Sets it: how far above and below its line it bobs, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `radius` | whole number | How far above and below its line it bobs, in pixels. |

#### `self:angle_step()`

How many angle steps, of 256 to a full bob, it advances each update.

**Gives** whole number.

#### `self:set_angle_step(angle_step)`

Sets it: how many angle steps, of 256 to a full bob, it advances each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle_step` | whole number | How many angle steps, of 256 to a full bob, it advances each update. |

#### `self:bob()`

How far below its line the wave puts it now, in whole pixels: the cartridge's short product a half turn on.

**Gives** whole number: how far down, less than nothing for up.

#### `self:swim(restart?)`

Sets it swimming the way it faces, standing in front of Samus swimming left and far behind her swimming right. It keeps that standing through a turn, until it swims again.

| Given | Written as | What it is |
| --- | --- | --- |
| `restart` | boolean; may be left out | Whether its timeline begins again even where it is the one showing; it does when not given. |

#### `self:begin_turn()`

Starts it turning to swim the other way.

#### `self:go_across(distance)`

Moves it across by `distance`, sloped ground no part of the move; returns whether a wall stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: true where a wall stopped it.

#### `self:go_down(distance)`

Moves it down by `distance`, upward when less than nothing; returns whether something stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: true where something stopped it.

#### `self:angle()`

Where in its bob it is, in 256ths of a full one.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: where in its bob it is, in 256ths of a full one.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | Where in its bob it is, in 256ths of a full one. |

#### `self:last_bob()`

How far below its line the wave put it on its last update of swimming, in pixels, which the next move down is measured from.

**Gives** whole number.

#### `self:set_last_bob(last_bob)`

Sets it: how far below its line the wave put it on its last update of swimming, in pixels, which the next move down is measured from.

| Given | Written as | What it is |
| --- | --- | --- |
| `last_bob` | whole number | How far below its line the wave put it on its last update of swimming, in pixels, which the next move down is measured from. |

#### `self:turning()`

Whether it is turning round, and does not swim.

**Gives** boolean.

#### `self:set_turning(turning)`

Sets it: whether it is turning round, and does not swim.

| Given | Written as | What it is |
| --- | --- | --- |
| `turning` | boolean | Whether it is turning round, and does not swim. |

#### `self:turned()`

Whether its turning timeline has given the cue "turned" since the turn began.

**Gives** boolean.

#### `self:set_turned(turned)`

Sets it: whether its turning timeline has given the cue "turned" since the turn began.

| Given | Written as | What it is |
| --- | --- | --- |
| `turned` | boolean | Whether its turning timeline has given the cue "turned" since the turn began. |

#### `self:start_facing()`

The way it swam first, in which its bob steps on and not back.

**Gives** one of "left", "right".

#### `self:set_start_facing(start_facing)`

Sets it: the way it swam first, in which its bob steps on and not back.

| Given | Written as | What it is |
| --- | --- | --- |
| `start_facing` | one of "left", "right" | The way it swam first, in which its bob steps on and not back. |

### skultera: what your code may give

#### `speed(self)`

How far it swims across each update, as a number of pixels.

**Gives** number.

#### `radius(self)`

How far above and below its line it bobs, in pixels.

**Gives** whole number.

#### `angle_step(self)`

How many angle steps, of 256 to a full bob, it advances each update.

**Gives** whole number.

#### `bob(self)`

How far below its line the wave puts it now, in whole pixels: the cartridge's short product a half turn on.

**Gives** whole number: how far down, less than nothing for up.

#### `swim(self, restart)`

Sets it swimming the way it faces, standing in front of Samus swimming left and far behind her swimming right. It keeps that standing through a turn, until it swims again.

| Given | Written as | What it is |
| --- | --- | --- |
| `restart` | boolean | Whether its timeline begins again even where it is the one showing; it does when not given. |

#### `begin_turn(self)`

Starts it turning to swim the other way.

#### `go_across(self, distance)`

Moves it across by `distance`, sloped ground no part of the move; returns whether a wall stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: true where a wall stopped it.

#### `go_down(self, distance)`

Moves it down by `distance`, upward when less than nothing; returns whether something stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: true where something stopped it.
