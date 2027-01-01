# What the game offers mods' code: random

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## random

Chance drawn from a seed: the same seed draws the same numbers, in the same order.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### random: what you can call

#### `self:below(count)`

A whole number from 0 up to, and not, `count`.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many numbers there are to draw from, 1 or more. |

**Gives** whole number: the number drawn.

#### `self:random()`

What the numbers are drawn from, moved on by each draw.

**Gives** something of the game's own, to keep and to give back.

### random: what your code may give

#### `below(self, count)`

A whole number from 0 up to, and not, `count`.

| Given | Written as | What it is |
| --- | --- | --- |
| `count` | whole number | How many numbers there are to draw from, 1 or more. |

**Gives** whole number: the number drawn.
