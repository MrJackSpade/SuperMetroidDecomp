# What the game offers mods' code: damage_boost_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## damage_boost_state

A damage boost: holding the jump and the direction behind her in a knockback turns her that way and carries her off, steered like a jump by the boost's own move values, with whatever speed the knockback had given her. It lasts while the jump and that direction stay held; let go, she faces as she did and is in a plain jump. When the knockback's time runs out her rise ends, and she flies on level and falls. If she has left the boost by then, for a jump or the ground, the knockback still runs out, and ends whatever rise she is then in.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### damage_boost_state: what you can call

#### `self:knockback_runs()`

Whether the knockback she left for the boost still has time to run.

**Gives** boolean.

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:renew_knockback_time(updates)`

Gives the knockback she left for the boost a hit's time to run out in: a hit taken in the boost starts no knockback while that one is unfinished, and its time is counted from her next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates a hit's knockback lasts. |

#### `self:end_knockback_within(updates)`

Leaves the knockback she left for the boost no more than `updates` updates still to come.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most it may have left; one with fewer is left as it is. |

#### `self:first_chord(owner)`

The direction of the first chord held, the jump with left before the jump with right; null when neither is.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose held actions are looked at. |

**Gives** one of "left", "right" or nil: the direction; null for none.

#### `self:toward()`

The way the boost carries her and she faces in it: behind her as the knockback had her.

**Gives** one of "left", "right".

#### `self:knockback_left()`

The updates of the knockback still to come.

**Gives** whole number of updates left.

#### `self:set_knockback_left(knockback_left)`

Sets it: the updates of the knockback still to come.

| Given | Written as | What it is |
| --- | --- | --- |
| `knockback_left` | whole number of updates left | The updates of the knockback still to come. |

### damage_boost_state: what your code may give

#### `knockback_runs(self)`

Whether the knockback she left for the boost still has time to run.

**Gives** boolean.

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.

#### `renew_knockback_time(self, updates)`

Gives the knockback she left for the boost a hit's time to run out in: a hit taken in the boost starts no knockback while that one is unfinished, and its time is counted from her next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates a hit's knockback lasts. |

#### `end_knockback_within(self, updates)`

Leaves the knockback she left for the boost no more than `updates` updates still to come.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most it may have left; one with fewer is left as it is. |

#### `first_chord(self, owner)`

The direction of the first chord held, the jump with left before the jump with right; null when neither is.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose held actions are looked at. |

**Gives** one of "left", "right" or nil: the direction; null for none.
