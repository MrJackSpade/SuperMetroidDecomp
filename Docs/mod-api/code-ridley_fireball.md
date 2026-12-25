# What the game offers mods' code: ridley_fireball

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ridley_fireball

One of Ridley's fireballs, and the fire it leaves. A fireball flies straight until it meets terrain. The first of a burst then leaves a flare where it struck, which sends a flame racing away each way along the surface; each flame leaves another behind it, a few times over, and dies where it runs into terrain.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ridley_fireball: what you can call

#### `self:flame_damage()`

The damage its flames deal, which is the fire of its area's: a fireball of Ridley's gives them its own, and a bomb of Mother Brain's gives it as it bursts.

**Gives** whole number.

#### `self:set_flame_damage(flame_damage)`

Sets it: the damage its flames deal, which is the fire of its area's: a fireball of Ridley's gives them its own, and a bomb of Mother Brain's gives it as it bursts.

| Given | Written as | What it is |
| --- | --- | --- |
| `flame_damage` | whole number | The damage its flames deal, which is the fire of its area's: a fireball of Ridley's gives them its own, and a bomb of Mother Brain's gives it as it bursts. |

#### `self:afterburns()`

How many more flames follow from it, one after another.

**Gives** whole number.

#### `self:set_afterburns(afterburns)`

Sets it: how many more flames follow from it, one after another.

| Given | Written as | What it is |
| --- | --- | --- |
| `afterburns` | whole number | How many more flames follow from it, one after another. |

#### `self:runs_across()`

Whether a flare's flames run across rather than up and down.

**Gives** boolean.

#### `self:set_runs_across(runs_across)`

Sets it: whether a flare's flames run across rather than up and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `runs_across` | boolean | Whether a flare's flames run across rather than up and down. |

#### `self:leave_fire(room, shot_file, speed_x, speed_y, afterburns, runs_across)`

Leaves a flame where it is, doing the harm of its fire's flames.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is left in. |
| `shot_file` | text | The data file of the flame's kind of shot. |
| `speed_x` | number | How far and which way it leaps as it appears. Across. |
| `speed_y` | number | How far and which way it leaps as it appears. Down. |
| `afterburns` | whole number | How many more flames follow from it. |
| `runs_across` | boolean | Whether it runs across, or up and down. |

#### `self:fire(room, shot_file, speed_x, speed_y, afterburns, runs_across, damage?)`

Makes another piece of fire where it is, not yet in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is to be in, whose library reads its kind of shot. |
| `shot_file` | text | The data file of its kind of shot: a flare's or a flame's. |
| `speed_x` | number | The velocity it is launched with. Across. |
| `speed_y` | number | The velocity it is launched with. Down. |
| `afterburns` | whole number | How many more flames follow from it. |
| `runs_across` | boolean | Whether its flames run across, or up and down. |
| `damage` | whole number; may be left out | The harm it does; null for its kind of shot's own. |

**Gives** ridley_fireball: the fire, launched and not yet in the room.

#### `self:speed()`

Its speed.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: its speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed. Across. |
| `y` | number | Its speed. Down. |

#### `self:stopped()`

Whether its timeline has brought it to rest.

**Gives** boolean.

#### `self:set_stopped(stopped)`

Sets it: whether its timeline has brought it to rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `stopped` | boolean | Whether its timeline has brought it to rest. |

#### `self:leapt()`

Whether a flame has made its one leap.

**Gives** boolean.

#### `self:set_leapt(leapt)`

Sets it: whether a flame has made its one leap.

| Given | Written as | What it is |
| --- | --- | --- |
| `leapt` | boolean | Whether a flame has made its one leap. |

### ridley_fireball: what your code may give

#### `flame_damage(self)`

The damage its flames deal, which is the fire of its area's: a fireball of Ridley's gives them its own, and a bomb of Mother Brain's gives it as it bursts.

**Gives** whole number.

#### `afterburns(self)`

How many more flames follow from it, one after another.

**Gives** whole number.

#### `runs_across(self)`

Whether a flare's flames run across rather than up and down.

**Gives** boolean.

#### `leave_fire(self, room, shot_file, speed_x, speed_y, afterburns, runs_across)`

Leaves a flame where it is, doing the harm of its fire's flames.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is left in. |
| `shot_file` | text | The data file of the flame's kind of shot. |
| `speed_x` | number | How far and which way it leaps as it appears. Across. |
| `speed_y` | number | How far and which way it leaps as it appears. Down. |
| `afterburns` | whole number | How many more flames follow from it. |
| `runs_across` | boolean | Whether it runs across, or up and down. |

#### `fire(self, room, shot_file, speed_x, speed_y, afterburns, runs_across, damage?)`

Makes another piece of fire where it is, not yet in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is to be in, whose library reads its kind of shot. |
| `shot_file` | text | The data file of its kind of shot: a flare's or a flame's. |
| `speed_x` | number | The velocity it is launched with. Across. |
| `speed_y` | number | The velocity it is launched with. Down. |
| `afterburns` | whole number | How many more flames follow from it. |
| `runs_across` | boolean | Whether its flames run across, or up and down. |
| `damage` | whole number; may be left out | The harm it does; null for its kind of shot's own. |

**Gives** ridley_fireball: the fire, launched and not yet in the room.
