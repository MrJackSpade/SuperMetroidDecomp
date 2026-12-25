# What the game offers mods' code: bomb

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## bomb

One of Samus's bombs: it lies where it was laid until its time runs out, and then bursts. Its settings do all of that. What is its own is the bomb jump, which throws the morph ball lying against it a little before it bursts; what its burst does to the room's blocks, which is to strike the block it lies in and the four beside that one, and whatever stands there as part of the room, a door's cap or a gate, as the cartridge's blocks those are: its blast meets nothing of the room; and being thrown, as the five of a spread are: a thrown bomb falls by the gravity Samus has as it flies, bounces off the floor as high as it was thrown, turns back from walls and stops rising at a ceiling. It meets the room by its middle point alone, as the cartridge's does: the room's edge, a solid tile or block, sloped ground that holds by the middle at or under its surface, and any other slope's whole tile.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### bomb: what you can call

#### `self:throw(speed_x, speed_y)`

Throws the bomb at a speed, to fall faster each update by the gravity of whoever threw it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_x` | number | How far it goes each update to begin with, across and down. Across. |
| `speed_y` | number | How far it goes each update to begin with, across and down. Down. |

#### `self:is_stopped(room)`

Whether the room stops a thrown bomb where it lies: what its middle point is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it flies in, whose terrain is asked at that one pixel. |

**Gives** boolean: true where it does.

#### `self:thrown()`

Whether it was thrown, as those of a spread are, and so flies; one laid stays where it is.

**Gives** boolean.

#### `self:set_thrown(thrown)`

Sets it: whether it was thrown, as those of a spread are, and so flies; one laid stays where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | boolean | Whether it was thrown, as those of a spread are, and so flies; one laid stays where it is. |

#### `self:flight()`

The speed it flies at, which it moves by itself: its speed as a projectile is kept at nothing.

**Gives** x: number, y: number.

#### `self:set_flight(x, y)`

Sets it: the speed it flies at, which it moves by itself: its speed as a projectile is kept at nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at, which it moves by itself: its speed as a projectile is kept at nothing. Across. |
| `y` | number | The speed it flies at, which it moves by itself: its speed as a projectile is kept at nothing. Down. |

#### `self:throw_down()`

The speed down it was first thrown at, less than nothing for up, which the floor throws it back up with.

**Gives** number.

#### `self:set_throw_down(throw_down)`

Sets it: the speed down it was first thrown at, less than nothing for up, which the floor throws it back up with.

| Given | Written as | What it is |
| --- | --- | --- |
| `throw_down` | number | The speed down it was first thrown at, less than nothing for up, which the floor throws it back up with. |

### bomb: what your code may give

#### `throw(self, speed_x, speed_y)`

Throws the bomb at a speed, to fall faster each update by the gravity of whoever threw it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_x` | number | How far it goes each update to begin with, across and down. Across. |
| `speed_y` | number | How far it goes each update to begin with, across and down. Down. |

#### `is_stopped(self, room)`

Whether the room stops a thrown bomb where it lies: what its middle point is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it flies in, whose terrain is asked at that one pixel. |

**Gives** boolean: true where it does.
