# What the game offers mods' code: hibashi

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## hibashi

A Hibashi: a jet of flame that bursts up out of the lava, again and again, with a rest between. Only the flame itself hurts, so the part of it that hurts grows as the jet climbs.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### hibashi: what you can call

#### `self:rest_updates()`

How many updates it rests between bursts.

**Gives** whole number.

#### `self:set_rest_updates(rest_updates)`

Sets it: how many updates it rests between bursts.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_updates` | whole number | How many updates it rests between bursts. |

#### `self:flame()`

The part of the flame that touches: Samus, whom it hurts, and her shots and the grapple's line, which it takes by its reactions. It is one box for all three, as the cartridge's unseen part of the flame is, there only while the flame erupts and shaped by each step of the eruption.

**Gives** text, the name of the part.

#### `self:doing()`

What it is doing.

**Gives** one of "resting", "bursting", "spent".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "resting", "bursting", "spent" | What it is doing. |

#### `self:rest()`

The updates left before it bursts, at first as its data says and after that as it is placed with.

**Gives** whole number of updates left.

#### `self:set_rest(rest)`

Sets it: the updates left before it bursts, at first as its data says and after that as it is placed with.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number of updates left | The updates left before it bursts, at first as its data says and after that as it is placed with. |

### hibashi: what your code may give

#### `rest_updates(self)`

How many updates it rests between bursts.

**Gives** whole number.

#### `flame(self)`

The part of the flame that touches: Samus, whom it hurts, and her shots and the grapple's line, which it takes by its reactions. It is one box for all three, as the cartridge's unseen part of the flame is, there only while the flame erupts and shaped by each step of the eruption.

**Gives** text, the name of the part.
