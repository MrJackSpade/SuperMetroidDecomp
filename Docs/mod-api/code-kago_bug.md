# What the game offers mods' code: kago_bug

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kago_bug

One of the bugs a Kago lets out, which is one of the enemies' shots, as the cartridge's is: it waits on the ground for a moment, jumps, a random height and usually back toward its hive, falls, and waits again. Until it has got clear of its hive Samus's shots pass it by; after that any shot of hers that comes to stand in its square of the room shoots it down: it bursts where it is, still hurting to the touch, and as the burst ends it leaves its drop and is gone, as its settings have it. Touching Samus hurts her and is the end of it.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kago_bug: what you can call

#### `self:behave(room)`

Plays its turn: it waits, sets itself, jumps or falls.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose blocks stop it. |

#### `self:step_sound(room)`

Counts one update toward its sound, which it makes as the count runs out. Only waiting, jumping and falling count.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, through whose session the sound is asked for. |

#### `self:jump(room)`

Launches a jump: a random height, and back toward the hive when it has strayed, else either way by chance.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose number last drawn gives the jump its height and its side. |

#### `self:check_clear()`

Lets shots land on it from now on once it is far enough across from its hive, where it is before it moves: it looks only while it waits, jumps or falls and as it starts a jump, never while it sets itself or lands.

#### `self:begin_fall()`

Turns the jump into a fall.

#### `self:doing()`

What it is doing.

**Gives** one of "waiting", "poised", "jumping", "falling", "landed", "shot_down".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting", "poised", "jumping", "falling", "landed", "shot_down" | What it is doing. |

#### `self:wait()`

The updates left of its wait before it sets itself to jump.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left of its wait before it sets itself to jump.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left of its wait before it sets itself to jump. |

#### `self:until_sound()`

The updates left before it makes its sound, the one time it does.

**Gives** whole number of updates left.

#### `self:set_until_sound(until_sound)`

Sets it: the updates left before it makes its sound, the one time it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `until_sound` | whole number of updates left | The updates left before it makes its sound, the one time it does. |

#### `self:clear()`

Whether it has been far enough from its hive for shots to land on it; once it has, they always may.

**Gives** boolean.

#### `self:set_clear(clear)`

Sets it: whether it has been far enough from its hive for shots to land on it; once it has, they always may.

| Given | Written as | What it is |
| --- | --- | --- |
| `clear` | boolean | Whether it has been far enough from its hive for shots to land on it; once it has, they always may. |

#### `self:hive_at()`

Where it came out, which is where its hive is: what it jumps back toward and is clear of.

**Gives** x: number, y: number.

#### `self:set_hive_at(x, y)`

Sets it: where it came out, which is where its hive is: what it jumps back toward and is clear of.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it came out, which is where its hive is: what it jumps back toward and is clear of. Across. |
| `y` | number | Where it came out, which is where its hive is: what it jumps back toward and is clear of. Down. |

### kago_bug: what your code may give

#### `behave(self, room)`

Plays its turn: it waits, sets itself, jumps or falls.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose blocks stop it. |

#### `step_sound(self, room)`

Counts one update toward its sound, which it makes as the count runs out. Only waiting, jumping and falling count.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, through whose session the sound is asked for. |

#### `jump(self, room)`

Launches a jump: a random height, and back toward the hive when it has strayed, else either way by chance.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose number last drawn gives the jump its height and its side. |

#### `check_clear(self)`

Lets shots land on it from now on once it is far enough across from its hive, where it is before it moves: it looks only while it waits, jumps or falls and as it starts a jump, never while it sets itself or lands.

#### `begin_fall(self)`

Turns the jump into a fall.
