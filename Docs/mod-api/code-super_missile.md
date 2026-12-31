# What the game offers mods' code: super_missile

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## super_missile

One of Samus's super missiles. Its settings fly it and try its middle against the terrain where each move ends, and turned another way it sets off as a turned missile does. What is its own is a second point. A super missile gains speed on every update, until one move carries its middle over a whole block; so once it moves fast from whole pixels or more along an axis, it also tries, after its middle, the point lead pixels on from where that move began (the cartridge's unseen link, SuperMissileDefinitions.FastLinkSpeed and FastLinkShortfall). A block there is struck as its middle strikes one, on the move that ended the missile too, and felt as terrain then a second time. Where the block stops a missile and the missile itself flies on, it bursts there, and from then on has no second point.

It has all a [missile](code-missile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### super_missile: what you can call

#### `self:tries_ahead(room)`

Whether the room's game has a fast super missile try the point ahead of it and not a second point of its own (super missile tries ahead).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it flies in, whose game decides. |

**Gives** boolean: whether it does.

#### `self:meet_terrain_ahead(room, across, distance)`

Where a fast super missile tries the point ahead of it (super missile tries ahead): moving fast from whole pixels or more along an axis, with its middle clear, it tries the point lead pixels on from where its move ended, and where that strikes it ends there, as its middle would.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain the point is tried against. |
| `across` | boolean | Whether the move was across. |
| `distance` | number | The move, leftward or upward when less than nothing. |

#### `self:point()`

Where the second point stands, on whole pixels; null until the missile's first move places it.

**Gives** x: whole number or nil, y: whole number or nil.

#### `self:set_point(x?, y?)`

Sets it: where the second point stands, on whole pixels; null until the missile's first move places it.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number; may be left out | Where the second point stands, on whole pixels; null until the missile's first move places it. Across. |
| `y` | whole number; may be left out | Where the second point stands, on whole pixels; null until the missile's first move places it. Down. |

#### `self:point_gone()`

Whether the second point is gone: it burst, or the missile ended.

**Gives** boolean.

#### `self:set_point_gone(point_gone)`

Sets it: whether the second point is gone: it burst, or the missile ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_gone` | boolean | Whether the second point is gone: it burst, or the missile ended. |

### super_missile: what your code may give

#### `tries_ahead(self, room)`

Whether the room's game has a fast super missile try the point ahead of it and not a second point of its own (super missile tries ahead).

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it flies in, whose game decides. |

**Gives** boolean: whether it does.

#### `meet_terrain_ahead(self, room, across, distance)`

Where a fast super missile tries the point ahead of it (super missile tries ahead): moving fast from whole pixels or more along an axis, with its middle clear, it tries the point lead pixels on from where its move ended, and where that strikes it ends there, as its middle would.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose terrain the point is tried against. |
| `across` | boolean | Whether the move was across. |
| `distance` | number | The move, leftward or upward when less than nothing. |
