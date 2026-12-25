# What the game offers mods' code: tripper

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## tripper

A Tripper, or one of the plain platforms that behave like it: it glides back and forth between walls, and Samus can ride it. Under her weight it sinks, faster and faster; when she steps off it climbs back to where it rides.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### tripper: what you can call

#### `self:speed()`

How far it glides each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it glides each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it glides each update, as a number of pixels. |

#### `self:fastest_mark()`

The mark of the speed curve its sinking and rising speed up to and stay at.

**Gives** whole number.

#### `self:set_fastest_mark(fastest_mark)`

Sets it: the mark of the speed curve its sinking and rising speed up to and stay at.

| Given | Written as | What it is |
| --- | --- | --- |
| `fastest_mark` | whole number | The mark of the speed curve its sinking and rising speed up to and stay at. |

#### `self:show(moving)`

Shows it heading the way it faces, moving up or down or not, unless it already counts as showing that.

| Given | Written as | What it is |
| --- | --- | --- |
| `moving` | boolean | Whether it is to show its moving picture, and not its still one. |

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

#### `self:curve()`

The curve it sinks and climbs by, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the curve it sinks and climbs by, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The curve it sinks and climbs by, read as it enters its room; null until then. |

#### `self:rests_at()`

The height in the room it rides at, in pixels: with no one on it, it climbs until it is above this.

**Gives** whole number.

#### `self:set_rests_at(rests_at)`

Sets it: the height in the room it rides at, in pixels: with no one on it, it climbs until it is above this.

| Given | Written as | What it is |
| --- | --- | --- |
| `rests_at` | whole number | The height in the room it rides at, in pixels: with no one on it, it climbs until it is above this. |

#### `self:place()`

Where on its curve it is, in 256ths of a mark: the speed there is how far down or up it moves.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on its curve it is, in 256ths of a mark: the speed there is how far down or up it moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on its curve it is, in 256ths of a mark: the speed there is how far down or up it moves. |

#### `self:was_sinking()`

Whether Samus's weight was on it on the last update; a change starts its speed over.

**Gives** boolean.

#### `self:set_was_sinking(was_sinking)`

Sets it: whether Samus's weight was on it on the last update; a change starts its speed over.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_sinking` | boolean | Whether Samus's weight was on it on the last update; a change starts its speed over. |

#### `self:shows_moving()`

Whether it counts as showing its moving picture, and not its still one.

**Gives** boolean.

#### `self:set_shows_moving(shows_moving)`

Sets it: whether it counts as showing its moving picture, and not its still one.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_moving` | boolean | Whether it counts as showing its moving picture, and not its still one. |

### tripper: what your code may give

#### `speed(self)`

How far it glides each update, as a number of pixels.

**Gives** number.

#### `fastest_mark(self)`

The mark of the speed curve its sinking and rising speed up to and stay at.

**Gives** whole number.

#### `show(self, moving)`

Shows it heading the way it faces, moving up or down or not, unless it already counts as showing that.

| Given | Written as | What it is |
| --- | --- | --- |
| `moving` | boolean | Whether it is to show its moving picture, and not its still one. |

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
