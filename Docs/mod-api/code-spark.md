# What the game offers mods' code: spark

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## spark

A Spark: a crackle of electricity on broken machinery. It hurts to touch and cannot be destroyed. One kind is always live; one flickers on and off; one only drips falling sparks from where it sits.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### spark: what you can call

#### `self:grapple_shock()`

Her grapple's line touching it takes its own touch's damage from her.

**Gives** whole number.

#### `self:does()`

What this spark does.

**Gives** one of "always_live", "flickering", "dripping".

#### `self:set_does(does)`

Sets it: what this spark does.

| Given | Written as | What it is |
| --- | --- | --- |
| `does` | one of "always_live", "flickering", "dripping" | What this spark does. |

#### `self:spell_updates()`

How many updates each spell of being on, of being off, or between drips lasts.

**Gives** whole number.

#### `self:set_spell_updates(spell_updates)`

Sets it: how many updates each spell of being on, of being off, or between drips lasts.

| Given | Written as | What it is |
| --- | --- | --- |
| `spell_updates` | whole number | How many updates each spell of being on, of being off, or between drips lasts. |

#### `self:drifts()`

The eight speeds across a spark it drips can fall with, in pixels an update; none for a kind that drips none.

**Gives** table, a list of number.

#### `self:spell()`

The updates left of its spell on or off, or before it next drips.

**Gives** whole number of updates left.

#### `self:set_spell(spell)`

Sets it: the updates left of its spell on or off, or before it next drips.

| Given | Written as | What it is |
| --- | --- | --- |
| `spell` | whole number of updates left | The updates left of its spell on or off, or before it next drips. |

#### `self:on()`

For one that flickers: whether it is in a spell of being on.

**Gives** boolean.

#### `self:set_on(on)`

Sets it: for one that flickers: whether it is in a spell of being on.

| Given | Written as | What it is |
| --- | --- | --- |
| `on` | boolean | For one that flickers: whether it is in a spell of being on. |

### spark: what your code may give

#### `grapple_shock(self)`

Her grapple's line touching it takes its own touch's damage from her.

**Gives** whole number.

#### `does(self)`

What this spark does.

**Gives** one of "always_live", "flickering", "dripping".

#### `spell_updates(self)`

How many updates each spell of being on, of being off, or between drips lasts.

**Gives** whole number.
