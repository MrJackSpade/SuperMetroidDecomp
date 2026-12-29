# What the game offers mods' code: swinging_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## swinging_state

Swinging: one of the player's blows, as their values give it (swing, swings), struck from where they stand or, for one struck in the air (in air), as they fall. It goes through its poses, each held for its updates, and in each strikes whatever can be hit in that pose's box, which lies ahead of them whichever way they face. A thing is struck once in a swing. What it hurts is pushed back, where the swing pushes (knockback), and play stops for a few updates as it lands, where the swing stops it (stop briefly). The player stands where they are through one struck standing, and stands again when it ends. Through one struck in the air they go on moving as one falling does, are sent upward as it hurts something, where it bounces (bounce), fall on when it ends, and land out of it where they come down before then.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### swinging_state: what you can call

#### `self:swing_of(owner)`

The swing struck by `owner`.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |

**Gives** something of the game's own, to keep and to give back: the swing.

#### `self:pose()`

Which of its poses it is in, from 0.

**Gives** whole number.

#### `self:set_pose(pose)`

Sets it: which of its poses it is in, from 0.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | whole number | Which of its poses it is in, from 0. |

#### `self:area_of(owner, pose)`

Where a pose strikes for a player standing where `owner` does, facing as they do.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |
| `pose` | something of the game's own, to keep and to give back | The pose, its box written for one facing right. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the box, in the room.

#### `self:strike(owner, swing, pose)`

Strikes what can be hit in a pose's box and has not been struck by this swing.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |
| `swing` | something of the game's own, to keep and to give back | The swing. |
| `pose` | something of the game's own, to keep and to give back | The pose it is in. |

#### `self:swing()`

The swing struck; null for the player's plain one, as their values have it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:struck()`

What this swing has struck already.

**Gives** something of the game's own, to keep and to give back.

#### `self:held_for()`

How many updates the pose it is in has been held.

**Gives** whole number.

#### `self:set_held_for(held_for)`

Sets it: how many updates the pose it is in has been held.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_for` | whole number | How many updates the pose it is in has been held. |

### swinging_state: what your code may give

#### `swing_of(self, owner)`

The swing struck by `owner`.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |

**Gives** something of the game's own, to keep and to give back: the swing.

#### `pose(self)`

Which of its poses it is in, from 0.

**Gives** whole number.

#### `area_of(self, owner, pose)`

Where a pose strikes for a player standing where `owner` does, facing as they do.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |
| `pose` | something of the game's own, to keep and to give back | The pose, its box written for one facing right. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the box, in the room.

#### `strike(self, owner, swing, pose)`

Strikes what can be hit in a pose's box and has not been struck by this swing.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |
| `swing` | something of the game's own, to keep and to give back | The swing. |
| `pose` | something of the game's own, to keep and to give back | The pose it is in. |
