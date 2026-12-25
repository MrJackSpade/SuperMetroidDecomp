# What the game offers mods' code: polyp_rock

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## polyp_rock

A rock lobbed by a Polyp: it rises, slowing, from the place on the speed curve the Polyp gave it, and falls back faster and faster, drifting across all the while. Its settings carry it across and let it through terrain.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### polyp_rock: what you can call

#### `self:start_at(mark)`

Sets the mark of the curve its rise starts from: the further on, the higher it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `mark` | whole number | The mark, counted from the curve's start. |

#### `self:curve()`

The curve its flight up and down follows; null until it is launched.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the curve its flight up and down follows; null until it is launched.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The curve its flight up and down follows; null until it is launched. |

#### `self:place()`

Where on its curve it is, in 256ths of a mark: back toward the start as it rises, and on again as it falls.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on its curve it is, in 256ths of a mark: back toward the start as it rises, and on again as it falls.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on its curve it is, in 256ths of a mark: back toward the start as it rises, and on again as it falls. |

#### `self:falling()`

Whether it has reached the top of its arc.

**Gives** boolean.

#### `self:set_falling(falling)`

Sets it: whether it has reached the top of its arc.

| Given | Written as | What it is |
| --- | --- | --- |
| `falling` | boolean | Whether it has reached the top of its arc. |

#### `self:across()`

Its speed across, kept while it hangs at the top of its arc.

**Gives** number.

#### `self:set_across(across)`

Sets it: its speed across, kept while it hangs at the top of its arc.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | Its speed across, kept while it hangs at the top of its arc. |

#### `self:across_held()`

Whether its speed across is being kept from it, for the one update it hangs.

**Gives** boolean.

#### `self:set_across_held(across_held)`

Sets it: whether its speed across is being kept from it, for the one update it hangs.

| Given | Written as | What it is |
| --- | --- | --- |
| `across_held` | boolean | Whether its speed across is being kept from it, for the one update it hangs. |

### polyp_rock: what your code may give

#### `start_at(self, mark)`

Sets the mark of the curve its rise starts from: the further on, the higher it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `mark` | whole number | The mark, counted from the curve's start. |
