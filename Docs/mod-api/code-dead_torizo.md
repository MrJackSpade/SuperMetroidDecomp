# What the game offers mods' code: dead_torizo

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dead_torizo

The husk of the Torizo that lies before Mother Brain. It is solid, and a great one: Samus brushing any part of it is pushed off and sets it crumbling, as a shot or a bomb does, and as her coming to rest against it does after a moment. As it crumbles it sinks, and a heap of sand gathers where it lay.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dead_torizo: what you can call

#### `self:dust_place()`

Where its dust rises from, in the room's pixels; each puff a little further along.

**Gives** x: whole number, y: whole number.

#### `self:set_dust_place(x, y)`

Sets it: where its dust rises from, in the room's pixels; each puff a little further along.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where its dust rises from, in the room's pixels; each puff a little further along. Across. |
| `y` | whole number | Where its dust rises from, in the room's pixels; each puff a little further along. Down. |

#### `self:crumble()`

Starts it crumbling at once.

#### `self:leave_dust()`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `self:brushed_by_samus()`

Whether Samus is against any part of it; if she is, she is pushed off it.

**Gives** boolean: true on an update she is against it.

#### `self:show_sand()`

Shows as much of the heap of sand as has gathered, from the bottom up, where the husk lay.

#### `self:touch_areas()`

The parts of it Samus can brush, tried in this order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:crumble_field()`

How its rows come apart; null until something disturbs it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_crumble_field(crumble_field?)`

Sets it: how its rows come apart; null until something disturbs it.

| Given | Written as | What it is |
| --- | --- | --- |
| `crumble_field` | something of the game's own, to keep and to give back; may be left out | How its rows come apart; null until something disturbs it. |

#### `self:sink()`

How fast it sinks as it crumbles, in pixels an update.

**Gives** number.

#### `self:set_sink(sink)`

Sets it: how fast it sinks as it crumbles, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `sink` | number | How fast it sinks as it crumbles, in pixels an update. |

#### `self:sand_updates()`

How many updates its sand has gathered for, counted until the heap is whole.

**Gives** whole number.

#### `self:set_sand_updates(sand_updates)`

Sets it: how many updates its sand has gathered for, counted until the heap is whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `sand_updates` | whole number | How many updates its sand has gathered for, counted until the heap is whole. |

#### `self:sand_rest()`

Where the heap of sand stands from its middle down before it sinks, as its scene has it; null before the sand is first shown.

**Gives** number or nil.

#### `self:set_sand_rest(sand_rest?)`

Sets it: where the heap of sand stands from its middle down before it sinks, as its scene has it; null before the sand is first shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `sand_rest` | number; may be left out | Where the heap of sand stands from its middle down before it sinks, as its scene has it; null before the sand is first shown. |

#### `self:rest_y()`

How far down the room it lay before it sank, in pixels, by which the sand is kept where it lay.

**Gives** whole number.

#### `self:set_rest_y(rest_y)`

Sets it: how far down the room it lay before it sank, in pixels, by which the sand is kept where it lay.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_y` | whole number | How far down the room it lay before it sank, in pixels, by which the sand is kept where it lay. |

### dead_torizo: what your code may give

#### `dust_place(self)`

Where its dust rises from, in the room's pixels; each puff a little further along.

**Gives** x: whole number, y: whole number.

#### `crumble(self)`

Starts it crumbling at once.

#### `leave_dust(self)`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `brushed_by_samus(self)`

Whether Samus is against any part of it; if she is, she is pushed off it.

**Gives** boolean: true on an update she is against it.

#### `show_sand(self)`

Shows as much of the heap of sand as has gathered, from the bottom up, where the husk lay.
