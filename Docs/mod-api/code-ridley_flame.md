# What the game offers mods' code: ridley_flame

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ridley_flame

A flame of Ridley's fire. It leaps one step along its surface as it appears and burns there; its timeline's cue "next" leaves another behind it, a few times over, and it dies where it runs into terrain.

It has all a [ridley_fire](code-ridley_fire.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ridley_flame: what you can call

#### `self:leapt()`

Whether it has made its one leap.

**Gives** boolean.

#### `self:set_leapt(leapt)`

Sets it: whether it has made its one leap.

| Given | Written as | What it is |
| --- | --- | --- |
| `leapt` | boolean | Whether it has made its one leap. |
