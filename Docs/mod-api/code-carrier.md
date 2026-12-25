# What the game offers mods' code: carrier

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## carrier

Something that carries the player: a lift, a platform that takes them across, a vehicle. It takes the player when they stand in its area, at once or when they ask, holds them at a place on itself, moves along a line at a pace, and at the line's end lets them go or hands them to a way out. Left at its far end, it carries them back the next time.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### carrier: what you can call

#### `self:size()`

The size of the area the player stands in to be taken, in pixels, about its place.

**Gives** x: whole number, y: whole number.

#### `self:set_size(x, y)`

Sets it: the size of the area the player stands in to be taken, in pixels, about its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The size of the area the player stands in to be taken, in pixels, about its place. Across. |
| `y` | whole number | The size of the area the player stands in to be taken, in pixels, about its place. Down. |

#### `self:takes()`

How it comes to take the player.

**Gives** one of "stood_on", "asked".

#### `self:set_takes(takes)`

Sets it: how it comes to take the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `takes` | one of "stood_on", "asked" | How it comes to take the player. |

#### `self:asked_by()`

The action that asks it, by its name, where it takes the player when asked.

**Gives** text.

#### `self:set_asked_by(asked_by)`

Sets it: the action that asks it, by its name, where it takes the player when asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked_by` | text | The action that asks it, by its name, where it takes the player when asked. |

#### `self:holds_at()`

Where the player's place is held, from the carrier's own, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_holds_at(x, y)`

Sets it: where the player's place is held, from the carrier's own, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where the player's place is held, from the carrier's own, in pixels. Across. |
| `y` | whole number | Where the player's place is held, from the carrier's own, in pixels. Down. |

#### `self:travels()`

Its line: where its far end lies from its home, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_travels(x, y)`

Sets it: its line: where its far end lies from its home, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Its line: where its far end lies from its home, in pixels. Across. |
| `y` | whole number | Its line: where its far end lies from its home, in pixels. Down. |

#### `self:speed()`

How far it goes each update, in pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it goes each update, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it goes each update, in pixels. |

#### `self:exit()`

The way out it hands the player to at its line's far end; empty for one that lets them go there.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_exit(exit)`

Sets it: the way out it hands the player to at its line's far end; empty for one that lets them go there.

| Given | Written as | What it is |
| --- | --- | --- |
| `exit` | something of the game's own, to keep and to give back | The way out it hands the player to at its line's far end; empty for one that lets them go there. |

#### `self:ride()`

The name of the ride it shares with the carrier in the room its way out leads to; empty for one that begins and ends no ride.

**Gives** text.

#### `self:set_ride(ride)`

Sets it: the name of the ride it shares with the carrier in the room its way out leads to; empty for one that begins and ends no ride.

| Given | Written as | What it is |
| --- | --- | --- |
| `ride` | text | The name of the ride it shares with the carrier in the room its way out leads to; empty for one that begins and ends no ride. |

#### `self:does()`

What it is doing.

**Gives** one of "waiting", "carrying".

#### `self:set_does(does)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `does` | one of "waiting", "carrying" | What it is doing. |

#### `self:is_at_far_end()`

Whether it stands at its line's far end, and not at its home.

**Gives** boolean.

#### `self:set_is_at_far_end(is_at_far_end)`

Sets it: whether it stands at its line's far end, and not at its home.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_at_far_end` | boolean | Whether it stands at its line's far end, and not at its home. |

#### `self:area()`

The area the player stands in to be taken.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:far_end()`

Where its line's far end is.

**Gives** x: number, y: number.

#### `self:take(player)`

Takes hold of the player and sets off for the other end of its line.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | The player, who is held until it is there. |

#### `self:home()`

The end of its line it began at, and the end it is on its way to.

**Gives** x: number, y: number.

#### `self:set_home(x, y)`

Sets it: the end of its line it began at, and the end it is on its way to.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The end of its line it began at, and the end it is on its way to. Across. |
| `y` | number | The end of its line it began at, and the end it is on its way to. Down. |

#### `self:goal()`

The end of its line it began at, and the end it is on its way to.

**Gives** x: number, y: number.

#### `self:set_goal(x, y)`

Sets it: the end of its line it began at, and the end it is on its way to.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The end of its line it began at, and the end it is on its way to. Across. |
| `y` | number | The end of its line it began at, and the end it is on its way to. Down. |

### carrier: what your code may give

#### `size(self)`

The size of the area the player stands in to be taken, in pixels, about its place.

**Gives** x: whole number, y: whole number.

#### `takes(self)`

How it comes to take the player.

**Gives** one of "stood_on", "asked".

#### `asked_by(self)`

The action that asks it, by its name, where it takes the player when asked.

**Gives** text.

#### `holds_at(self)`

Where the player's place is held, from the carrier's own, in pixels.

**Gives** x: whole number, y: whole number.

#### `travels(self)`

Its line: where its far end lies from its home, in pixels.

**Gives** x: whole number, y: whole number.

#### `speed(self)`

How far it goes each update, in pixels.

**Gives** number.

#### `exit(self)`

The way out it hands the player to at its line's far end; empty for one that lets them go there.

**Gives** something of the game's own, to keep and to give back.

#### `ride(self)`

The name of the ride it shares with the carrier in the room its way out leads to; empty for one that begins and ends no ride.

**Gives** text.

#### `does(self)`

What it is doing.

**Gives** one of "waiting", "carrying".

#### `is_at_far_end(self)`

Whether it stands at its line's far end, and not at its home.

**Gives** boolean.

#### `area(self)`

The area the player stands in to be taken.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `far_end(self)`

Where its line's far end is.

**Gives** x: number, y: number.

#### `take(self, player)`

Takes hold of the player and sets off for the other end of its line.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | The player, who is held until it is there. |
