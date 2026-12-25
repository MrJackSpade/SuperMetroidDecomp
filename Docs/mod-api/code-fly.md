# What the game offers mods' code: fly

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## fly

A fly: it wheels in a figure of eight until Samus comes near across, then dives at where she is, pulls out as it passes her height, climbs away for as long as it dived, and after a short rest may dive again. The Mellow, the Mella and the Maridia fly are all this scene with their own data files. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### fly: what you can call

#### `self:doing()`

What it is doing.

**Gives** one of "wheeling", "diving", "climbing".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "wheeling", "diving", "climbing" | What it is doing. |

#### `self:angle()`

How far round the circle it wheels on it is, in 256ths of a turn, never a whole turn.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: how far round the circle it wheels on it is, in 256ths of a turn, never a whole turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | How far round the circle it wheels on it is, in 256ths of a turn, never a whole turn. |

#### `self:anticlockwise()`

Whether its angle counts down, round the second circle of its eight, and not up, round the first.

**Gives** boolean.

#### `self:set_anticlockwise(anticlockwise)`

Sets it: whether its angle counts down, round the second circle of its eight, and not up, round the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `anticlockwise` | boolean | Whether its angle counts down, round the second circle of its eight, and not up, round the first. |

#### `self:rest()`

The updates of wheeling left before it may dive again; over when it has yet to dive.

**Gives** whole number of updates left.

#### `self:set_rest(rest)`

Sets it: the updates of wheeling left before it may dive again; over when it has yet to dive.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number of updates left | The updates of wheeling left before it may dive again; over when it has yet to dive. |

#### `self:climb()`

The updates left of its climb out of a dive.

**Gives** whole number of updates left.

#### `self:set_climb(climb)`

Sets it: the updates left of its climb out of a dive.

| Given | Written as | What it is |
| --- | --- | --- |
| `climb` | whole number of updates left | The updates left of its climb out of a dive. |

#### `self:dived_for()`

How many updates its dive has taken, which its climb is timed by.

**Gives** whole number.

#### `self:set_dived_for(dived_for)`

Sets it: how many updates its dive has taken, which its climb is timed by.

| Given | Written as | What it is |
| --- | --- | --- |
| `dived_for` | whole number | How many updates its dive has taken, which its climb is timed by. |

#### `self:target_row()`

The pixel row of the room Samus was on as it began its dive, which it pulls out past.

**Gives** whole number.

#### `self:set_target_row(target_row)`

Sets it: the pixel row of the room Samus was on as it began its dive, which it pulls out past.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_row` | whole number | The pixel row of the room Samus was on as it began its dive, which it pulls out past. |
