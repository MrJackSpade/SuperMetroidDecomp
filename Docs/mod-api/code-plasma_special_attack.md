# What the game offers mods' code: plasma_special_attack

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## plasma_special_attack

A light of the plasma beam's special attack: the ring of four turns about her as it swells out, draws in and bursts away out of the view.

It has all a [special_attack](code-special_attack.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### plasma_special_attack: what you can call

#### `self:stage()`

What its ring is doing: swelling, drawing in, or bursting away, each a state of its own.

**Gives** the name of the state it is in.
