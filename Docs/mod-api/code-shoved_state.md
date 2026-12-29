# What the game offers mods' code: shoved_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## shoved_state

Samus thrown aside by Ridley as he leaves Ceres, in the knockback's look: she is carried toward the nearer side of the screen as a knockback carries her, falling fast, until a wall stops her, and is then set down as a knockback sets her down. Only her movement is taken: she is still in control, and chooses what she has selected as ever.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### shoved_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:stage()`

How far the shove has got, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:shoved()`

Samus, as the step of its stage is given her this update.

**Gives** player.

#### `self:set_shoved(shoved)`

Sets it: samus, as the step of its stage is given her this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `shoved` | player | Samus, as the step of its stage is given her this update. |

#### `self:next()`

The state the step of its stage answered this update; none where she stays shoved.

**Gives** player_state or nil.

#### `self:set_next(next?)`

Sets it: the state the step of its stage answered this update; none where she stays shoved.

| Given | Written as | What it is |
| --- | --- | --- |
| `next` | player_state; may be left out | The state the step of its stage answered this update; none where she stays shoved. |

#### `self:toward()`

The side of the screen she is carried toward, chosen on the first update; the way she faces is not changed.

**Gives** one of "left", "right".

#### `self:set_toward(toward)`

Sets it: the side of the screen she is carried toward, chosen on the first update; the way she faces is not changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `toward` | one of "left", "right" | The side of the screen she is carried toward, chosen on the first update; the way she faces is not changed. |

#### `self:lift()`

How far up taking the knockback's form moved her middle, to keep her feet where they were.

**Gives** whole number.

#### `self:set_lift(lift)`

Sets it: how far up taking the knockback's form moved her middle, to keep her feet where they were.

| Given | Written as | What it is |
| --- | --- | --- |
| `lift` | whole number | How far up taking the knockback's form moved her middle, to keep her feet where they were. |

#### `self:first_push()`

Whether this update's movement was the first that carried her.

**Gives** boolean.

#### `self:set_first_push(first_push)`

Sets it: whether this update's movement was the first that carried her.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_push` | boolean | Whether this update's movement was the first that carried her. |

#### `self:started()`

Whether this update's movement was the shove's first, which only sets it up.

**Gives** boolean.

#### `self:set_started(started)`

Sets it: whether this update's movement was the shove's first, which only sets it up.

| Given | Written as | What it is |
| --- | --- | --- |
| `started` | boolean | Whether this update's movement was the shove's first, which only sets it up. |

### shoved_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
