# What the game offers mods' code: husk

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## husk

A husk the giant Metroid has drained: it lies until something disturbs it, Samus coming to rest against it, after a moment, or at once whatever its kind says, and then crumbles to dust, row by row, and is gone. What the husks share is here: corpse, dead sidehopper and dead torizo each say how they lie and where their dust rises.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### husk: what you can call

#### `self:has_begun_to_crumble()`

Whether its rows have begun to go.

**Gives** boolean.

#### `self:lie_whole()`

Leaves it whole, as nothing has disturbed it yet.

#### `self:step_husk()`

It lies until it is disturbed, and then crumbles away.

#### `self:while_crumbling()`

What else it does on each update its rows go; nothing, but for one that sinks.

#### `self:crumble()`

Starts it crumbling at once.

#### `self:leave_dust()`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `self:dust_at()`

Where the puff of dust of a row is left.

**Gives** x: number, y: number: the place, in the room.

#### `self:dust_beside(from_x, from_y)`

A place for a puff beside it: `from` its middle, a little further along by chance.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_x` | whole number | Where its dust rises from, from its middle, in pixels. Across. |
| `from_y` | whole number | Where its dust rises from, from its middle, in pixels. Down. |

**Gives** x: number, y: number: the place, in the room.

#### `self:crumble_field()`

How its rows come apart; null until something disturbs it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_crumble_field(crumble_field?)`

Sets it: how its rows come apart; null until something disturbs it.

| Given | Written as | What it is |
| --- | --- | --- |
| `crumble_field` | something of the game's own, to keep and to give back; may be left out | How its rows come apart; null until something disturbs it. |

### husk: what your code may give

#### `has_begun_to_crumble(self)`

Whether its rows have begun to go.

**Gives** boolean.

#### `lie_whole(self)`

Leaves it whole, as nothing has disturbed it yet.

#### `step_husk(self)`

It lies until it is disturbed, and then crumbles away.

#### `while_crumbling(self)`

What else it does on each update its rows go; nothing, but for one that sinks.

#### `crumble(self)`

Starts it crumbling at once.

#### `leave_dust(self)`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `dust_at(self)`

Where the puff of dust of a row is left.

**Gives** x: number, y: number: the place, in the room.

#### `dust_beside(self, from_x, from_y)`

A place for a puff beside it: `from` its middle, a little further along by chance.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_x` | whole number | Where its dust rises from, from its middle, in pixels. Across. |
| `from_y` | whole number | Where its dust rises from, from its middle, in pixels. Down. |

**Gives** x: number, y: number: the place, in the room.
