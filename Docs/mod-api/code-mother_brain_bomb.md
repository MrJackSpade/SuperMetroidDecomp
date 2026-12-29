# What the game offers mods' code: mother_brain_bomb

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_bomb

One of the bombs Mother Brain spits. It drops to the floor and bounces along it, each bounce lower than the last, turning back at the far wall; after its last bounce it bursts, and fire races away along the floor both ways. Samus's shots pass it by; only the burst of one of her bombs destroys it, which it looks for itself at the start of each of its turns ($86:C564), and then it may leave something behind.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_bomb: what you can call

#### `self:flames()`

How many flames follow one another each way from its burst.

**Gives** whole number.

#### `self:set_flames(flames)`

Sets it: how many flames follow one another each way from its burst.

| Given | Written as | What it is |
| --- | --- | --- |
| `flames` | whole number | How many flames follow one another each way from its burst. |

#### `self:burst_into(flames)`

Says how many flames it bursts into, as what throws it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `flames` | whole number | How many flames. |

#### `self:go_bombed(room)`

Goes, destroyed by the burst of one of Samus's bombs, leaving its dust and what it may drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, which they are left in. |

#### `self:burst(room)`

Bursts where it is, and sends its fire along the floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, which its fire and its explosion are left in. |

#### `self:speed()`

How fast it moves, across and down, begun at the velocity it was launched with.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: how fast it moves, across and down, begun at the velocity it was launched with.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How fast it moves, across and down, begun at the velocity it was launched with. Across. |
| `y` | number | How fast it moves, across and down, begun at the velocity it was launched with. Down. |

#### `self:bounce()`

The number in bounce gravities of the bounce it is in; -1 in its first fall, and past the last when it bursts.

**Gives** whole number.

#### `self:set_bounce(bounce)`

Sets it: the number in bounce gravities of the bounce it is in; -1 in its first fall, and past the last when it bursts.

| Given | Written as | What it is |
| --- | --- | --- |
| `bounce` | whole number | The number in bounce gravities of the bounce it is in; -1 in its first fall, and past the last when it bursts. |

### mother_brain_bomb: what your code may give

#### `flames(self)`

How many flames follow one another each way from its burst.

**Gives** whole number.

#### `burst_into(self, flames)`

Says how many flames it bursts into, as what throws it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `flames` | whole number | How many flames. |

#### `go_bombed(self, room)`

Goes, destroyed by the burst of one of Samus's bombs, leaving its dust and what it may drop.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, which they are left in. |

#### `burst(self, room)`

Bursts where it is, and sends its fire along the floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, which its fire and its explosion are left in. |
