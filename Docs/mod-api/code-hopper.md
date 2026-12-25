# What the game offers mods' code: hopper

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## hopper

A hopper: it crouches on a floor or hangs from a ceiling, then hops toward Samus, a small hop or a big one by chance, and settles before the next. The Sidehoppers and the Dessgeegas, large and small, are all this scene with their own data files.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### hopper: what you can call

#### `self:on_ceiling()`

Whether it hangs from a ceiling and hops downward.

**Gives** boolean.

#### `self:set_on_ceiling(on_ceiling)`

Sets it: whether it hangs from a ceiling and hops downward.

| Given | Written as | What it is |
| --- | --- | --- |
| `on_ceiling` | boolean | Whether it hangs from a ceiling and hops downward. |

#### `self:hop()`

Its hopping: when it leaps, how high and which way, and where it is in the leap.

**Gives** something of the game's own, to keep and to give back.

#### `self:doing()`

What it is doing.

**Gives** one of "choosing_hop", "preparing", "choosing_direction", "starting", "hopping", "landed", "waiting".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "choosing_hop", "preparing", "choosing_direction", "starting", "hopping", "landed", "waiting" | What it is doing. |

#### `self:big()`

Whether the hop chosen last is a big one.

**Gives** boolean.

#### `self:set_big(big)`

Sets it: whether the hop chosen last is a big one.

| Given | Written as | What it is |
| --- | --- | --- |
| `big` | boolean | Whether the hop chosen last is a big one. |

#### `self:ready()`

Whether its timeline has given the cue "ready" since it last landed, so that it may hop again.

**Gives** boolean.

#### `self:set_ready(ready)`

Sets it: whether its timeline has given the cue "ready" since it last landed, so that it may hop again.

| Given | Written as | What it is |
| --- | --- | --- |
| `ready` | boolean | Whether its timeline has given the cue "ready" since it last landed, so that it may hop again. |

### hopper: what your code may give

#### `on_ceiling(self)`

Whether it hangs from a ceiling and hops downward.

**Gives** boolean.
