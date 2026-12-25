# What the game offers mods' code: mother_brain_drool

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_drool

Something that hangs from Mother Brain's head and goes where it goes: a drop of her drool, which lets go, falls and splashes on the floor, or one of the sparks of the beam she is gathering, which stays with her until it ends.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_drool: what you can call

#### `self:hang_from(owner, point_x, point_y)`

Hangs it from `owner`'s head, at `point` from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain | The Mother Brain it goes with; it is gone once she is. |
| `point_x` | number | How far from the place of her head it hangs. Across. |
| `point_y` | number | How far from the place of her head it hangs. Down. |

#### `self:owner()`

The Mother Brain whose head it hangs from; null until it is told.

**Gives** mother_brain or nil.

#### `self:set_owner(owner?)`

Sets it: the Mother Brain whose head it hangs from; null until it is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain; may be left out | The Mother Brain whose head it hangs from; null until it is told. |

#### `self:point()`

Where it hangs, from the place of her head.

**Gives** x: number, y: number.

#### `self:set_point(x, y)`

Sets it: where it hangs, from the place of her head.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it hangs, from the place of her head. Across. |
| `y` | number | Where it hangs, from the place of her head. Down. |

#### `self:hanging()`

Whether it still hangs from her head.

**Gives** boolean.

#### `self:set_hanging(hanging)`

Sets it: whether it still hangs from her head.

| Given | Written as | What it is |
| --- | --- | --- |
| `hanging` | boolean | Whether it still hangs from her head. |

#### `self:falling()`

Whether it falls, from its timeline's cue until it splashes.

**Gives** boolean.

#### `self:set_falling(falling)`

Sets it: whether it falls, from its timeline's cue until it splashes.

| Given | Written as | What it is |
| --- | --- | --- |
| `falling` | boolean | Whether it falls, from its timeline's cue until it splashes. |

#### `self:fall()`

How fast it falls.

**Gives** number.

#### `self:set_fall(fall)`

Sets it: how fast it falls.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall` | number | How fast it falls. |

### mother_brain_drool: what your code may give

#### `hang_from(self, owner, point_x, point_y)`

Hangs it from `owner`'s head, at `point` from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | mother_brain | The Mother Brain it goes with; it is gone once she is. |
| `point_x` | number | How far from the place of her head it hangs. Across. |
| `point_y` | number | How far from the place of her head it hangs. Down. |
