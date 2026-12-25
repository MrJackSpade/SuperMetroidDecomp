# What the game offers mods' code: sbug

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## sbug

An Sbug: a tiny harmless bug that sits still until Samus comes near and then scurries off through everything, straight, or zigzagging, or in short dashes with a wait after each.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### sbug: what you can call

#### `self:speed()`

How fast it runs, in pixels an update.

**Gives** whole number.

#### `self:set_speed(speed)`

Sets it: how fast it runs, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | whole number | How fast it runs, in pixels an update. |

#### `self:heading()`

The way it runs, in 256ths of a turn from straight right, turning upward.

**Gives** whole number.

#### `self:set_heading(heading)`

Sets it: the way it runs, in 256ths of a turn from straight right, turning upward.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | whole number | The way it runs, in 256ths of a turn from straight right, turning upward. |

#### `self:activation_distance()`

How near Samus must come, in pixels across and down, to set it off.

**Gives** whole number.

#### `self:set_activation_distance(activation_distance)`

Sets it: how near Samus must come, in pixels across and down, to set it off.

| Given | Written as | What it is |
| --- | --- | --- |
| `activation_distance` | whole number | How near Samus must come, in pixels across and down, to set it off. |

#### `self:runs()`

How it runs once set off.

**Gives** one of "straight", "zig_zag", "dash".

#### `self:set_runs(runs)`

Sets it: how it runs once set off.

| Given | Written as | What it is |
| --- | --- | --- |
| `runs` | one of "straight", "zig_zag", "dash" | How it runs once set off. |

#### `self:facing_of(heading)`

The name of the timeline for pointing along `heading`: eight ways, each an eighth of a turn wide.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | whole number | The way it runs, in 256ths of a turn, counted as heading is and round past a whole turn. |

**Gives** text: the timeline's name.

#### `self:doing()`

What it is doing.

**Gives** one of "waiting", "set_off", "running".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting", "set_off", "running" | What it is doing. |

#### `self:dash()`

For one that dashes: the updates left of its dash.

**Gives** whole number of updates left.

#### `self:set_dash(dash)`

Sets it: for one that dashes: the updates left of its dash.

| Given | Written as | What it is |
| --- | --- | --- |
| `dash` | whole number of updates left | For one that dashes: the updates left of its dash. |

### sbug: what your code may give

#### `speed(self)`

How fast it runs, in pixels an update.

**Gives** whole number.

#### `heading(self)`

The way it runs, in 256ths of a turn from straight right, turning upward.

**Gives** whole number.

#### `activation_distance(self)`

How near Samus must come, in pixels across and down, to set it off.

**Gives** whole number.

#### `runs(self)`

How it runs once set off.

**Gives** one of "straight", "zig_zag", "dash".

#### `facing_of(self, heading)`

The name of the timeline for pointing along `heading`: eight ways, each an eighth of a turn wide.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | whole number | The way it runs, in 256ths of a turn, counted as heading is and round past a whole turn. |

**Gives** text: the timeline's name.
