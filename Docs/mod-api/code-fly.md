# What the game offers mods' code: fly

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## fly

A fly: it wheels in a figure of eight until Samus comes near across, then dives at where she is, pulls out as it passes her height, climbs away for as long as it dived, and after a short rest may dive again. The Mellow, the Mella and the Maridia fly are all this scene with their own data files. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### fly: what you can call

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:rest()`

The updates of wheeling left before it may dive again; over when it has yet to dive.

**Gives** whole number of updates left.

#### `self:set_rest(rest)`

Sets it: the updates of wheeling left before it may dive again; over when it has yet to dive.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number of updates left | The updates of wheeling left before it may dive again; over when it has yet to dive. |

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
