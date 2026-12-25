# What the game offers mods' code: multiviola

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## multiviola

A Multiviola: a ball of fire that travels in a straight line and bounces off whatever it meets. It keeps a heading and takes its speed afresh from it on every update; a wall or a floor turns the heading, and meeting a wall it does not move up or down in that update.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### multiviola: what you can call

#### `self:heading()`

The way it sets off, in 256ths of a turn from straight left, turning toward down.

**Gives** whole number.

#### `self:set_heading(heading)`

Sets it: the way it sets off, in 256ths of a turn from straight left, turning toward down.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | whole number | The way it sets off, in 256ths of a turn from straight left, turning toward down. |

#### `self:speed()`

How far it travels each update, in pixels.

**Gives** whole number.

#### `self:set_speed(speed)`

Sets it: how far it travels each update, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | whole number | How far it travels each update, in pixels. |

#### `self:in_quarter(quarter)`

The heading as far into the given quarter of the turn as it is into its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `quarter` | whole number | The quarter, 0 to 3, counted as the heading is: from left toward down. |

**Gives** whole number: the heading in that quarter.

#### `self:along_axis(axis_angle)`

Its speed along the axis whose angle is given: right or down in the turn's second half, left or up in its first.

| Given | Written as | What it is |
| --- | --- | --- |
| `axis_angle` | whole number | Its heading and a quarter turn for the speed across, or and a half turn for the speed down. |

**Gives** number: the speed, in pixels an update.

#### `self:heading_field()`

The way it flies, in steps of a turn.

**Gives** whole number.

#### `self:set_heading_field(heading_field)`

Sets it: the way it flies, in steps of a turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading_field` | whole number | The way it flies, in steps of a turn. |

### multiviola: what your code may give

#### `heading(self)`

The way it sets off, in 256ths of a turn from straight left, turning toward down.

**Gives** whole number.

#### `speed(self)`

How far it travels each update, in pixels.

**Gives** whole number.

#### `in_quarter(self, quarter)`

The heading as far into the given quarter of the turn as it is into its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `quarter` | whole number | The quarter, 0 to 3, counted as the heading is: from left toward down. |

**Gives** whole number: the heading in that quarter.

#### `along_axis(self, axis_angle)`

Its speed along the axis whose angle is given: right or down in the turn's second half, left or up in its first.

| Given | Written as | What it is |
| --- | --- | --- |
| `axis_angle` | whole number | Its heading and a quarter turn for the speed across, or and a half turn for the speed down. |

**Gives** number: the speed, in pixels an update.
