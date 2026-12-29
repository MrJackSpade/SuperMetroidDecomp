# What the game offers mods' code: spazer_special_attack

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## spazer_special_attack

A light of the spazer beam's special attack: the four wheel half-way round her, meet overhead, wheel out and rain down; one that comes near the view's top falls at once.

It has all a [special_attack](code-special_attack.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### spazer_special_attack: what you can call

#### `self:begin_fall()`

Has it fall from where it is, the leading pair stepping right and the trailing pair left, as the shot it falls as.

#### `self:partner()`

The other light that wheels the same way, which goes with this one.

**Gives** spazer_special_attack or nil.

#### `self:set_partner(partner?)`

Sets it: the other light that wheels the same way, which goes with this one.

| Given | Written as | What it is |
| --- | --- | --- |
| `partner` | spazer_special_attack; may be left out | The other light that wheels the same way, which goes with this one. |

#### `self:stage()`

How far it has got: wheeling round her, in toward the point overhead, out from it, or falling, each a state of its own.

**Gives** the name of the state it is in.

### spazer_special_attack: what your code may give

#### `begin_fall(self)`

Has it fall from where it is, the leading pair stepping right and the trailing pair left, as the shot it falls as.
