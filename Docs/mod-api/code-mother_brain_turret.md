# What the game offers mods' code: mother_brain_turret

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_turret

One of the turrets in the ceiling of Mother Brain's room. While it is in view it turns, a step at a time, to and fro between the two ways it is allowed to point, and every so often fires the way it points. Nothing harms it; when Mother Brain's tank breaks she has them all put out.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_turret: what you can call

#### `self:starts_pointing()`

The way it points to begin with.

**Gives** whole number.

#### `self:set_starts_pointing(starts_pointing)`

Sets it: the way it points to begin with.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_pointing` | whole number | The way it points to begin with. |

#### `self:sweep()`

The first and last of the ways it may point; it turns between them through the ways from the first round to the last.

**Gives** x: whole number, y: whole number.

#### `self:set_sweep(x, y)`

Sets it: the first and last of the ways it may point; it turns between them through the ways from the first round to the last.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The first and last of the ways it may point; it turns between them through the ways from the first round to the last. Across. |
| `y` | whole number | The first and last of the ways it may point; it turns between them through the ways from the first round to the last. Down. |

#### `self:put_out()`

Puts it out: it does nothing more, and goes on its place's next turn among what the enemies launch, after the enemies have had theirs, as the cartridge's turret, one of the enemies' shots, goes on its own turn once Mother Brain has asked. What else goes on the same update, her Rinkas, finds its place still held.

#### `self:on_place_turn()`

Its place's turn: put out, it goes then, with smoke if it is in view and silently if not.

#### `self:go_out(with_smoke)`

Goes, giving its place back first; with smoke, one of the enemies' shots as well, which then takes the highest place free. Silently, as one out of view goes, and as play begun long after it went finds it gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `with_smoke` | boolean | Whether it leaves smoke where it was. |

#### `self:is_watched()`

Whether the point a little right of and below it is in view: only then does it turn, fire, or smoke as it is put out. The cartridge's window, the display's too without TAS SYNC (about play).

**Gives** boolean: true while the point is in view.

#### `self:is_allowed(way)`

Whether a way lies within its sweep, going round from the first way to the last.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | whole number | The number of the way, 0 through 7. |

**Gives** boolean: true for a way within its sweep.

#### `self:scaled(speed, way)`

A bullet's speed along one axis.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The bullet's speed, the whole of which it has along each axis it moves on. |
| `way` | whole number | 1 for right or down, -1 for left or up, 0 for no movement on the axis. |

**Gives** number: the speed along the axis; nothing for one it does not move on.

#### `self:muzzles()`

Where a bullet leaves it, from its place, for each of the eight ways it can point.

**Gives** table, a list of table of `x`, `y`.

#### `self:pointing()`

The number of the way it points.

**Gives** whole number.

#### `self:set_pointing(pointing)`

Sets it: the number of the way it points.

| Given | Written as | What it is |
| --- | --- | --- |
| `pointing` | whole number | The number of the way it points. |

#### `self:turning()`

Which way round it turns: 1 through the ways as they are numbered, -1 back.

**Gives** whole number.

#### `self:set_turning(turning)`

Sets it: which way round it turns: 1 through the ways as they are numbered, -1 back.

| Given | Written as | What it is |
| --- | --- | --- |
| `turning` | whole number | Which way round it turns: 1 through the ways as they are numbered, -1 back. |

#### `self:turn_wait()`

How many more updates in view until it turns a step.

**Gives** whole number.

#### `self:set_turn_wait(turn_wait)`

Sets it: how many more updates in view until it turns a step.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_wait` | whole number | How many more updates in view until it turns a step. |

#### `self:fire_wait()`

How many more updates in view until it fires.

**Gives** whole number.

#### `self:set_fire_wait(fire_wait)`

Sets it: how many more updates in view until it fires.

| Given | Written as | What it is |
| --- | --- | --- |
| `fire_wait` | whole number | How many more updates in view until it fires. |

#### `self:place()`

What holds its place among the room's places for what enemies launch: on the cartridge a turret is one of the enemies' shots, and one the room has no place for is not there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_place(place?)`

Sets it: what holds its place among the room's places for what enemies launch: on the cartridge a turret is one of the enemies' shots, and one the room has no place for is not there.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | something of the game's own, to keep and to give back; may be left out | What holds its place among the room's places for what enemies launch: on the cartridge a turret is one of the enemies' shots, and one the room has no place for is not there. |

#### `self:putting_out()`

Whether it has been put out (put out), to go on its place's next turn.

**Gives** boolean.

#### `self:set_putting_out(putting_out)`

Sets it: whether it has been put out (put out), to go on its place's next turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `putting_out` | boolean | Whether it has been put out (put out), to go on its place's next turn. |

### mother_brain_turret: what your code may give

#### `starts_pointing(self)`

The way it points to begin with.

**Gives** whole number.

#### `sweep(self)`

The first and last of the ways it may point; it turns between them through the ways from the first round to the last.

**Gives** x: whole number, y: whole number.

#### `put_out(self)`

Puts it out: it does nothing more, and goes on its place's next turn among what the enemies launch, after the enemies have had theirs, as the cartridge's turret, one of the enemies' shots, goes on its own turn once Mother Brain has asked. What else goes on the same update, her Rinkas, finds its place still held.

#### `on_place_turn(self)`

Its place's turn: put out, it goes then, with smoke if it is in view and silently if not.

#### `go_out(self, with_smoke)`

Goes, giving its place back first; with smoke, one of the enemies' shots as well, which then takes the highest place free. Silently, as one out of view goes, and as play begun long after it went finds it gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `with_smoke` | boolean | Whether it leaves smoke where it was. |

#### `is_watched(self)`

Whether the point a little right of and below it is in view: only then does it turn, fire, or smoke as it is put out. The cartridge's window, the display's too without TAS SYNC (about play).

**Gives** boolean: true while the point is in view.

#### `is_allowed(self, way)`

Whether a way lies within its sweep, going round from the first way to the last.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | whole number | The number of the way, 0 through 7. |

**Gives** boolean: true for a way within its sweep.

#### `scaled(self, speed, way)`

A bullet's speed along one axis.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The bullet's speed, the whole of which it has along each axis it moves on. |
| `way` | whole number | 1 for right or down, -1 for left or up, 0 for no movement on the axis. |

**Gives** number: the speed along the axis; nothing for one it does not move on.
