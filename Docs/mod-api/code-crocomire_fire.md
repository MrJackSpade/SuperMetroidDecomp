# What the game offers mods' code: crocomire_fire

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crocomire_fire

A ball of Crocomire's fire. Its first move is straight across at the speed it is launched at, stopping short of a block but carrying on all the same; from its next update it flies at the speed Crocomire aims it at, across and then down, and is gone without a trace where a block stops it either way.

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crocomire_fire: what you can call

#### `self:aim(aimed_x, aimed_y)`

Gives it the speed it flies at from its next move on.

| Given | Written as | What it is |
| --- | --- | --- |
| `aimed_x` | number | Its speed across and down. Across. |
| `aimed_y` | number | Its speed across and down. Down. |

#### `self:speed()`

The speed it flies at: the one it was launched at, until Crocomire aims it.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the speed it flies at: the one it was launched at, until Crocomire aims it.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at: the one it was launched at, until Crocomire aims it. Across. |
| `y` | number | The speed it flies at: the one it was launched at, until Crocomire aims it. Down. |

#### `self:moved()`

Whether it has made its first move, which no block ends it on.

**Gives** boolean.

#### `self:set_moved(moved)`

Sets it: whether it has made its first move, which no block ends it on.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved` | boolean | Whether it has made its first move, which no block ends it on. |

### crocomire_fire: what your code may give

#### `aim(self, aimed_x, aimed_y)`

Gives it the speed it flies at from its next move on.

| Given | Written as | What it is |
| --- | --- | --- |
| `aimed_x` | number | Its speed across and down. Across. |
| `aimed_y` | number | Its speed across and down. Down. |
