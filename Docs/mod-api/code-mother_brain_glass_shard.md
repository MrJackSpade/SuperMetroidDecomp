# What the game offers mods' code: mother_brain_glass_shard

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_glass_shard

A shard thrown as a pane of Mother Brain's glass bursts. It flies up and falls back through everything, and is gone once it has fallen out of the room's top screen. Each update it may shed a sparkle somewhere about it. It shows its looks the cue "mother_brain_glass_shard_thrown" where it is thrown, and a look may draw it in its place by its data file's name.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_glass_shard: what you can call

#### `self:speed()`

Its speed, which its fall adds to.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: its speed, which its fall adds to.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed, which its fall adds to. Across. |
| `y` | number | Its speed, which its fall adds to. Down. |
