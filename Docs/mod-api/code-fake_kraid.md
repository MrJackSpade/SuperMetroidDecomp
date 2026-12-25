# What the game offers mods' code: fake_kraid

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## fake_kraid

The small Kraid that guards the way to the real one. It always faces Samus and shuffles to and fro, turning about at walls and every few steps; now and then it stops to spit two gobs in an arc, and all the while spikes fly from its belly, one row after another. Killed, it scatters what it drops.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### fake_kraid: what you can call

#### `self:side_of_samus()`

The side of it Samus is on; level with it counts as left.

**Gives** one of "left", "right": the side: right or left.

#### `self:spike_waits()`

How many more times each row of spikes is looked at, which is every third update, before it fires.

**Gives** table, a list of whole number.

#### `self:walking()`

The way it walks, which may be backwards.

**Gives** one of "left", "right".

#### `self:set_walking(walking)`

Sets it: the way it walks, which may be backwards.

| Given | Written as | What it is |
| --- | --- | --- |
| `walking` | one of "left", "right" | The way it walks, which may be backwards. |

#### `self:turn_wait()`

How many steps it takes before it turns about of itself.

**Gives** whole number.

#### `self:set_turn_wait(turn_wait)`

Sets it: how many steps it takes before it turns about of itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_wait` | whole number | How many steps it takes before it turns about of itself. |

#### `self:spit_wait()`

How many steps it takes before it next stops to spit.

**Gives** whole number.

#### `self:set_spit_wait(spit_wait)`

Sets it: how many steps it takes before it next stops to spit.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit_wait` | whole number | How many steps it takes before it next stops to spit. |

#### `self:next_row()`

The row of spikes looked at on its next update: none the top, one the middle, two the bottom.

**Gives** whole number.

#### `self:set_next_row(next_row)`

Sets it: the row of spikes looked at on its next update: none the top, one the middle, two the bottom.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_row` | whole number | The row of spikes looked at on its next update: none the top, one the middle, two the bottom. |

### fake_kraid: what your code may give

#### `side_of_samus(self)`

The side of it Samus is on; level with it counts as left.

**Gives** one of "left", "right": the side: right or left.
