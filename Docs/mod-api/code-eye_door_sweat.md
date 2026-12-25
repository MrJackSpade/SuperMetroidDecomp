# What the game offers mods' code: eye_door_sweat

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## eye_door_sweat

A drop of the sweat of an eye door's eye. It is thrown out and falls, gaining speed downward each update. A wall across only stops its way across and a ceiling its rise; it ends where it comes down onto terrain, leaving its splash there. Ending on Samus it is simply gone.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### eye_door_sweat: what you can call

#### `self:speed()`

Its speed, which its fall adds to.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: its speed, which its fall adds to.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed, which its fall adds to. Across. |
| `y` | number | Its speed, which its fall adds to. Down. |
