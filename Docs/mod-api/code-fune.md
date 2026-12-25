# What the game offers mods' code: fune

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## fune

A Fune or a Namihe: a stone face in a wall that spits a fireball straight out across the room. A Fune spits on a steady beat; a Namihe spits whenever Samus is level with it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### fune: what you can call

#### `self:cooldown_updates()`

How many updates pass between its spits. None, and it waits for Samus to come level instead.

**Gives** whole number.

#### `self:set_cooldown_updates(cooldown_updates)`

Sets it: how many updates pass between its spits. None, and it waits for Samus to come level instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `cooldown_updates` | whole number | How many updates pass between its spits. None, and it waits for Samus to come level instead. |

#### `self:level_distance()`

How near Samus's height must be to its own, in pixels, for one that waits for her to spit.

**Gives** whole number.

#### `self:set_level_distance(level_distance)`

Sets it: how near Samus's height must be to its own, in pixels, for one that waits for her to spit.

| Given | Written as | What it is |
| --- | --- | --- |
| `level_distance` | whole number | How near Samus's height must be to its own, in pixels, for one that waits for her to spit. |

#### `self:launch_speed()`

How fast its fireball flies, as a number of pixels an update.

**Gives** number.

#### `self:set_launch_speed(launch_speed)`

Sets it: how fast its fireball flies, as a number of pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `launch_speed` | number | How fast its fireball flies, as a number of pixels an update. |

#### `self:named(timeline)`

The name of one of its timelines for the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without the way it faces. |

**Gives** text: the name with the way it faces.

#### `self:cooldown()`

For one that spits on a beat: the updates left before its next spit, which count only while it is not spitting.

**Gives** whole number of updates left.

#### `self:set_cooldown(cooldown)`

Sets it: for one that spits on a beat: the updates left before its next spit, which count only while it is not spitting.

| Given | Written as | What it is |
| --- | --- | --- |
| `cooldown` | whole number of updates left | For one that spits on a beat: the updates left before its next spit, which count only while it is not spitting. |

#### `self:spitting()`

Whether a spit is under way: from its start until its timeline's cue "done".

**Gives** boolean.

#### `self:set_spitting(spitting)`

Sets it: whether a spit is under way: from its start until its timeline's cue "done".

| Given | Written as | What it is |
| --- | --- | --- |
| `spitting` | boolean | Whether a spit is under way: from its start until its timeline's cue "done". |

### fune: what your code may give

#### `cooldown_updates(self)`

How many updates pass between its spits. None, and it waits for Samus to come level instead.

**Gives** whole number.

#### `level_distance(self)`

How near Samus's height must be to its own, in pixels, for one that waits for her to spit.

**Gives** whole number.

#### `launch_speed(self)`

How fast its fireball flies, as a number of pixels an update.

**Gives** number.

#### `named(self, timeline)`

The name of one of its timelines for the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without the way it faces. |

**Gives** text: the name with the way it faces.
