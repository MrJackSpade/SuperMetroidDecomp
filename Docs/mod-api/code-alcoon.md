# What the game offers mods' code: alcoon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## alcoon

An Alcoon: a fire-breather that hides below the floor. When Samus comes near, it leaps up out of its hiding place, lands, and paces back and forth, stopping to breathe three fireballs at her when she is in front of it. Once it has paced far enough from where it hides, it hops back down.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### alcoon: what you can call

#### `self:take_stride()`

Takes one stride the way it faces, then is put where sloped ground has it under its middle; a wall turns it round and starts its pacing over. Before it has first come out it strides nowhere, and is only put so.

#### `self:doing()`

What it is doing.

**Gives** one of "hidden", "leaping_out", "coming_down", "pacing", "breathing", "hopping_back", "dropping_back".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "hidden", "leaping_out", "coming_down", "pacing", "breathing", "hopping_back", "dropping_back" | What it is doing. |

#### `self:hide_x()`

Where it hides across the room, in pixels.

**Gives** whole number.

#### `self:set_hide_x(hide_x)`

Sets it: where it hides across the room, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `hide_x` | whole number | Where it hides across the room, in pixels. |

#### `self:hide_y()`

Where it hides down the room, in pixels.

**Gives** whole number.

#### `self:set_hide_y(hide_y)`

Sets it: where it hides down the room, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `hide_y` | whole number | Where it hides down the room, in pixels. |

#### `self:lands_at()`

How far down the room its leap out lands, in pixels, by which it tells whether Samus is near.

**Gives** whole number.

#### `self:set_lands_at(lands_at)`

Sets it: how far down the room its leap out lands, in pixels, by which it tells whether Samus is near.

| Given | Written as | What it is |
| --- | --- | --- |
| `lands_at` | whole number | How far down the room its leap out lands, in pixels, by which it tells whether Samus is near. |

#### `self:cycles_left()`

How many more cycles of its walk it paces before it may breathe fire.

**Gives** whole number.

#### `self:set_cycles_left(cycles_left)`

Sets it: how many more cycles of its walk it paces before it may breathe fire.

| Given | Written as | What it is |
| --- | --- | --- |
| `cycles_left` | whole number | How many more cycles of its walk it paces before it may breathe fire. |

#### `self:walks()`

Whether it strides at its walk's cues: from its landing until it hops back.

**Gives** boolean.

#### `self:set_walks(walks)`

Sets it: whether it strides at its walk's cues: from its landing until it hops back.

| Given | Written as | What it is |
| --- | --- | --- |
| `walks` | boolean | Whether it strides at its walk's cues: from its landing until it hops back. |

### alcoon: what your code may give

#### `take_stride(self)`

Takes one stride the way it faces, then is put where sloped ground has it under its middle; a wall turns it round and starts its pacing over. Before it has first come out it strides nowhere, and is only put so.
