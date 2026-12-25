# What the game offers mods' code: torizo_egg

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## torizo_egg

An egg from Golden Torizo's chest. It bounces about, turning at walls, until it hatches; the hatchling charges level, faster and faster, the way the egg was last going, drops where a wall stops it, and breaks on the floor.

It has all a [cued_projectile](code-cued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### torizo_egg: what you can call

#### `self:laid(facing)`

Tells it which way the Torizo faced as it was laid.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faced, and the egg first goes. |

#### `self:doing()`

What it is doing.

**Gives** one of "bouncing", "charging", "dropping".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "bouncing", "charging", "dropping" | What it is doing. |

#### `self:laid_field()`

The way the Torizo faced as it was laid, which says the timeline it hatches by.

**Gives** one of "left", "right".

#### `self:set_laid_field(laid_field)`

Sets it: the way the Torizo faced as it was laid, which says the timeline it hatches by.

| Given | Written as | What it is |
| --- | --- | --- |
| `laid_field` | one of "left", "right" | The way the Torizo faced as it was laid, which says the timeline it hatches by. |

#### `self:facing()`

The way it goes across: turned about by each wall it bounces off.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it goes across: turned about by each wall it bounces off.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it goes across: turned about by each wall it bounces off. |

#### `self:age_field()`

How many updates it has bounced for.

**Gives** whole number.

#### `self:set_age_field(age_field)`

Sets it: how many updates it has bounced for.

| Given | Written as | What it is |
| --- | --- | --- |
| `age_field` | whole number | How many updates it has bounced for. |

### torizo_egg: what your code may give

#### `laid(self, facing)`

Tells it which way the Torizo faced as it was laid.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faced, and the egg first goes. |
