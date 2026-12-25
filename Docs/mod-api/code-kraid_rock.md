# What the game offers mods' code: kraid_rock

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kraid_rock

A rock of Kraid's: one spat from its mouth, one thrown up as it breaks through the floor, or one shaken loose from the ceiling. It falls faster and faster, drifting across as it goes, and is gone when it meets terrain. Its settings say whether a shot breaks it and what it may leave.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kraid_rock: what you can call

#### `self:show_shattered(room)`

Shows its looks that it is gone where it is now.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose looks are told, where any of them answers a cue. |

#### `self:look_facts()`

It as a look is told of it: what of the room it takes up and the colours of its picture, as they are now.

**Gives** table, a Thing.

#### `self:travel_on(room)`

Moves one update along its way, and leaves where it meets the terrain.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves through, whose terrain ends it. |

#### `self:speed()`

Its speed, which its fall adds to.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: its speed, which its fall adds to.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed, which its fall adds to. Across. |
| `y` | number | Its speed, which its fall adds to. Down. |

#### `self:stopped()`

Whether its timeline has brought it to rest.

**Gives** boolean.

#### `self:set_stopped(stopped)`

Sets it: whether its timeline has brought it to rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `stopped` | boolean | Whether its timeline has brought it to rest. |

### kraid_rock: what your code may give

#### `show_shattered(self, room)`

Shows its looks that it is gone where it is now.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose looks are told, where any of them answers a cue. |

#### `look_facts(self)`

It as a look is told of it: what of the room it takes up and the colours of its picture, as they are now.

**Gives** table, a Thing.

#### `travel_on(self, room)`

Moves one update along its way, and leaves where it meets the terrain.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it moves through, whose terrain ends it. |
