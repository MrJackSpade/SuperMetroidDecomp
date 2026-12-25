# What the game offers mods' code: spore_spawn_spore

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## spore_spawn_spore

One of Spore Spawn's spores: it drifts down from the ceiling along a set, wavering path, to one side or the other, and is gone when it reaches the floor. Shot, it bursts where it is and drifts no further: harmless from the burst's second update, and leaving what its settings say it may drop as the burst ends.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### spore_spawn_spore: what you can call

#### `self:read_values()`

Takes its drift from its values, once they are read.

#### `self:meet_while_harmless(room)`

A bursting spore that has turned harmless still meets Samus: it knocks her back for no damage and is gone, as the old game's spore did.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose player it may meet. |

#### `self:drift()`

How far it drifts on each update of its fall, over and over.

**Gives** table, a list of table of `x`, `y`.

#### `self:drifts_left()`

Whether it takes its path the other way across.

**Gives** boolean.

#### `self:set_drifts_left(drifts_left)`

Sets it: whether it takes its path the other way across.

| Given | Written as | What it is |
| --- | --- | --- |
| `drifts_left` | boolean | Whether it takes its path the other way across. |

#### `self:step()`

The number in drift of the step it takes next.

**Gives** whole number.

#### `self:set_step(step)`

Sets it: the number in drift of the step it takes next.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The number in drift of the step it takes next. |

#### `self:start_y()`

The height in the room it was let out at, in pixels, from which its fall is measured.

**Gives** whole number.

#### `self:set_start_y(start_y)`

Sets it: the height in the room it was let out at, in pixels, from which its fall is measured.

| Given | Written as | What it is |
| --- | --- | --- |
| `start_y` | whole number | The height in the room it was let out at, in pixels, from which its fall is measured. |

#### `self:bursting()`

Whether it has been shot and bursts where it is.

**Gives** boolean.

#### `self:set_bursting(bursting)`

Sets it: whether it has been shot and bursts where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `bursting` | boolean | Whether it has been shot and bursts where it is. |

#### `self:harmless()`

Whether its burst has made it harmless.

**Gives** boolean.

#### `self:set_harmless(harmless)`

Sets it: whether its burst has made it harmless.

| Given | Written as | What it is |
| --- | --- | --- |
| `harmless` | boolean | Whether its burst has made it harmless. |

### spore_spawn_spore: what your code may give

#### `read_values(self)`

Takes its drift from its values, once they are read.

#### `meet_while_harmless(self, room)`

A bursting spore that has turned harmless still meets Samus: it knocks her back for no damage and is gone, as the old game's spore did.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose player it may meet. |
