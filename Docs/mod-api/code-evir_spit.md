# What the game offers mods' code: evir_spit

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## evir_spit

An Evir's spine ball. It sits in the Evir's grip until Samus comes near across, flies straight at where she was, and once far out of view grows back in the grip.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### evir_spit: what you can call

#### `self:holder()`

The Evir that holds it.

**Gives** evir or nil.

#### `self:set_holder(holder?)`

Sets it: the Evir that holds it.

| Given | Written as | What it is |
| --- | --- | --- |
| `holder` | evir; may be left out | The Evir that holds it. |

#### `self:be_held_by(holder)`

Says whose spit it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `holder` | evir | The Evir that holds it. |

#### `self:is_flying()`

Whether it is on its way through the air.

**Gives** boolean.

#### `self:is_growing_back()`

Whether it is growing back in the Evir's grip.

**Gives** boolean.

#### `self:put_at(place_x, place_y)`

Puts its whole pixels at `place`'s: the part of a pixel its last flight left it at stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The place in the room. Across. |
| `place_y` | number | The place in the room. Down. |

#### `self:the_holder()`

The Evir that holds it.

**Gives** evir.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:regrow_across()`

How far right of the grip it is as it grows back, in pixels, less than nothing for left.

**Gives** whole number.

#### `self:set_regrow_across(regrow_across)`

Sets it: how far right of the grip it is as it grows back, in pixels, less than nothing for left.

| Given | Written as | What it is |
| --- | --- | --- |
| `regrow_across` | whole number | How far right of the grip it is as it grows back, in pixels, less than nothing for left. |

### evir_spit: what your code may give

#### `holder(self)`

The Evir that holds it.

**Gives** evir or nil.

#### `be_held_by(self, holder)`

Says whose spit it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `holder` | evir | The Evir that holds it. |

#### `is_flying(self)`

Whether it is on its way through the air.

**Gives** boolean.

#### `is_growing_back(self)`

Whether it is growing back in the Evir's grip.

**Gives** boolean.

#### `put_at(self, place_x, place_y)`

Puts its whole pixels at `place`'s: the part of a pixel its last flight left it at stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The place in the room. Across. |
| `place_y` | number | The place in the room. Down. |

#### `the_holder(self)`

The Evir that holds it.

**Gives** evir.
