# What the game offers mods' code: mother_brain_ceiling_pipe

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_ceiling_pipe

A pipe from above Mother Brain's tank, let go as her seeming death brings the tank down: one of her shots, as the cartridge's is. It falls itself through everything, faster each update, and ends in its smoke at the floor it falls to. Its touch knocks Samus back for no damage, and it goes on.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_ceiling_pipe: what you can call

#### `self:fall()`

How fast it falls, in pixels an update.

**Gives** number.

#### `self:set_fall(fall)`

Sets it: how fast it falls, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `fall` | number | How fast it falls, in pixels an update. |
