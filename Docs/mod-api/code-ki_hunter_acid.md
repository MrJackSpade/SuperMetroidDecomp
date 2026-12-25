# What the game offers mods' code: ki_hunter_acid

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ki_hunter_acid

A Ki-Hunter's spit of acid: it gathers at the mouth, shoots forward, and falls in an arc. A wall stops it going across; the floor splashes it.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ki_hunter_acid: what you can call

#### `self:launch_field()`

The speed it is spat at, which it flies by once it has formed.

**Gives** x: number, y: number.

#### `self:set_launch_field(x, y)`

Sets it: the speed it is spat at, which it flies by once it has formed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it is spat at, which it flies by once it has formed. Across. |
| `y` | number | The speed it is spat at, which it flies by once it has formed. Down. |

#### `self:launch_due()`

Whether its launch is due: its timeline has asked for it, and its next move is the jump forward.

**Gives** boolean.

#### `self:set_launch_due(launch_due)`

Sets it: whether its launch is due: its timeline has asked for it, and its next move is the jump forward.

| Given | Written as | What it is |
| --- | --- | --- |
| `launch_due` | boolean | Whether its launch is due: its timeline has asked for it, and its next move is the jump forward. |

#### `self:flying()`

Whether it has left the mouth.

**Gives** boolean.

#### `self:set_flying(flying)`

Sets it: whether it has left the mouth.

| Given | Written as | What it is |
| --- | --- | --- |
| `flying` | boolean | Whether it has left the mouth. |

#### `self:splashed()`

Whether it has come down on something and plays its splash, moving no more.

**Gives** boolean.

#### `self:set_splashed(splashed)`

Sets it: whether it has come down on something and plays its splash, moving no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `splashed` | boolean | Whether it has come down on something and plays its splash, moving no more. |
