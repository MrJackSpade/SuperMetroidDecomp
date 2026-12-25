# What the game offers mods' code: mother_brain_turret_bullet

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_turret_bullet

A bullet from one of the turrets in Mother Brain's room. It flies straight and is gone without a trace once its middle is in a block. It stops Samus's shots only on every other update, from its first. Shot, it becomes its smoke where it is: the smoke holds still, stops no more shots, and harms Samus until it touches her or plays out. Touching Samus unshot, it becomes its smoke too but lives on: it moves once more, then holds still, harms her again whenever she can be hurt, starting its smoke over each time, and stops shots or not as it did on its last move.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_turret_bullet: what you can call

#### `self:speed()`

The speed it flies at once it has left the turret.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the speed it flies at once it has left the turret.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at once it has left the turret. Across. |
| `y` | number | The speed it flies at once it has left the turret. Down. |

#### `self:shot_down()`

Whether one of Samus's shots has made it smoke, which moves no more and stops no more shots.

**Gives** boolean.

#### `self:set_shot_down(shot_down)`

Sets it: whether one of Samus's shots has made it smoke, which moves no more and stops no more shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_down` | boolean | Whether one of Samus's shots has made it smoke, which moves no more and stops no more shots. |

#### `self:touched_samus()`

Whether it has touched Samus unshot, and so has one more move to make.

**Gives** boolean.

#### `self:set_touched_samus(touched_samus)`

Sets it: whether it has touched Samus unshot, and so has one more move to make.

| Given | Written as | What it is |
| --- | --- | --- |
| `touched_samus` | boolean | Whether it has touched Samus unshot, and so has one more move to make. |

#### `self:last_moved_at()`

Its age at the last move it made, after touching Samus, by which it goes on stopping shots or not; null while it still moves.

**Gives** whole number or nil.

#### `self:set_last_moved_at(last_moved_at?)`

Sets it: its age at the last move it made, after touching Samus, by which it goes on stopping shots or not; null while it still moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `last_moved_at` | whole number; may be left out | Its age at the last move it made, after touching Samus, by which it goes on stopping shots or not; null while it still moves. |
