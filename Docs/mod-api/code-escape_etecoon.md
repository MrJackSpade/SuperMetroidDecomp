# What the game offers mods' code: escape_etecoon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## escape_etecoon

One of the Etecoons trapped in the escape. Two run back and forth across their cell, more wildly once the acid has risen; the third waits by the wall. When Samus has blown the wall open they show their thanks and run out. None stands in her way: the cartridge's escaping animals ignore her, solid as they are set up.

It has all a [creature](code-creature.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### escape_etecoon: what you can call

#### `self:waits()`

Whether it waits by the wall instead of running.

**Gives** boolean.

#### `self:set_waits(waits)`

Sets it: whether it waits by the wall instead of running.

| Given | Written as | What it is |
| --- | --- | --- |
| `waits` | boolean | Whether it waits by the wall instead of running. |

#### `self:starts_facing()`

The way it runs to begin with.

**Gives** one of "left", "right".

#### `self:set_starts_facing(starts_facing)`

Sets it: the way it runs to begin with.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_facing` | one of "left", "right" | The way it runs to begin with. |

#### `self:run_speed()`

How fast it runs, in pixels an update.

**Gives** number.

#### `self:set_run_speed(run_speed)`

Sets it: how fast it runs, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `run_speed` | number | How fast it runs, in pixels an update. |

#### `self:low_tide_surface()`

The acid counts as low while its surface is at least this far down the room, in pixels.

**Gives** whole number.

#### `self:set_low_tide_surface(low_tide_surface)`

Sets it: the acid counts as low while its surface is at least this far down the room, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `low_tide_surface` | whole number | The acid counts as low while its surface is at least this far down the room, in pixels. |

#### `self:have_escaped()`

Whether Samus has opened the way out for the animals, in this visit or before it.

**Gives** boolean.

#### `self:doing()`

What it is doing now.

**Gives** one of "running", "waiting", "grateful", "escaping".

#### `self:set_doing(doing)`

Sets it: what it is doing now.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "running", "waiting", "grateful", "escaping" | What it is doing now. |

#### `self:thanked()`

Whether the one that waits has begun to show its thanks, which it does once.

**Gives** boolean.

#### `self:set_thanked(thanked)`

Sets it: whether the one that waits has begun to show its thanks, which it does once.

| Given | Written as | What it is |
| --- | --- | --- |
| `thanked` | boolean | Whether the one that waits has begun to show its thanks, which it does once. |

### escape_etecoon: what your code may give

#### `waits(self)`

Whether it waits by the wall instead of running.

**Gives** boolean.

#### `starts_facing(self)`

The way it runs to begin with.

**Gives** one of "left", "right".

#### `run_speed(self)`

How fast it runs, in pixels an update.

**Gives** number.

#### `low_tide_surface(self)`

The acid counts as low while its surface is at least this far down the room, in pixels.

**Gives** whole number.

#### `have_escaped(self)`

Whether Samus has opened the way out for the animals, in this visit or before it.

**Gives** boolean.
