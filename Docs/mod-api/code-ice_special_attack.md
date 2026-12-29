# What the game offers mods' code: ice_special_attack

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ice_special_attack

A light of the ice beam's special attack: the four circle her for their lifetime, then fly outward until they leave the view.

It has all a [special_attack](code-special_attack.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ice_special_attack: what you can call

#### `self:circle_hold()`

How long it holds her from firing on each update it circles.

**Gives** whole number.

#### `self:set_circle_hold(circle_hold)`

Sets it: how long it holds her from firing on each update it circles.

| Given | Written as | What it is |
| --- | --- | --- |
| `circle_hold` | whole number | How long it holds her from firing on each update it circles. |

#### `self:stage()`

What it is doing: circling her, or flying outward, each a state of its own.

**Gives** the name of the state it is in.
