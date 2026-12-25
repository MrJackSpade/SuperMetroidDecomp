# What the game offers mods' code: cued_projectile

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## cued_projectile

A projectile its timelines drive. By itself it is a burst that plays out where it is; it is also the base of those that fly their own way. It moves itself, at its own speed, and meets terrain its own way, so its settings let it through terrain. Its timelines' cues turn its harm on and off and move it about.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### cued_projectile: what you can call

#### `self:speed()`

The speed it moves itself at.

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the speed it moves itself at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it moves itself at. Across. |
| `y` | number | The speed it moves itself at. Down. |

#### `self:moving()`

Whether it is moving itself at the moment.

**Gives** boolean.

#### `self:set_moving(moving)`

Sets it: whether it is moving itself at the moment.

| Given | Written as | What it is |
| --- | --- | --- |
| `moving` | boolean | Whether it is moving itself at the moment. |

#### `self:origin()`

Where it began, or last came to rest.

**Gives** x: number, y: number.

#### `self:set_origin(x, y)`

Sets it: where it began, or last came to rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it began, or last came to rest. Across. |
| `y` | number | Where it began, or last came to rest. Down. |

#### `self:move(room)`

Moves it for one update. A burst stays where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it flies in, whose terrain and player its kind may go by. |

#### `self:on_own_cue(room, cue)`

Called for a cue that is not one every such projectile knows.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `cue` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `self:show_timeline(name)`

Changes it to one of the timelines its data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name the data lists it by under "timelines"; one it does not list is an error. |

#### `self:burst(timeline)`

Stops it where it is, harmless, on the timeline of its meeting something.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name its data lists that timeline by, as show timeline takes it. |

#### `self:is_runaway(speed)`

Whether a speed has run away with it: one so fast is taken out of the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update; only one rightward or downward counts, from 16 up. |

**Gives** boolean: true for a speed that fast.

#### `self:dragged(speed, drag)`

A speed slowed by a drag toward rest, which may carry it past rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update. |
| `drag` | number | How much is taken off it in one update. |

**Gives** number: the speed after the drag.

#### `self:timelines()`

The data files of the timelines it changes to, by the names its class knows them by (show timeline).

**Gives** table of text by text.

#### `self:harmless()`

Whether it hurts nothing for now: set by the cue "harmless" and by a burst, cleared by the cue "harmful".

**Gives** boolean.

#### `self:set_harmless(harmless)`

Sets it: whether it hurts nothing for now: set by the cue "harmless" and by a burst, cleared by the cue "harmful".

| Given | Written as | What it is |
| --- | --- | --- |
| `harmless` | boolean | Whether it hurts nothing for now: set by the cue "harmless" and by a burst, cleared by the cue "harmful". |

#### `self:shots_pass()`

Whether the other side's shots pass it by for now, whatever its settings have them do on meeting it.

**Gives** boolean.

#### `self:set_shots_pass(shots_pass)`

Sets it: whether the other side's shots pass it by for now, whatever its settings have them do on meeting it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots_pass` | boolean | Whether the other side's shots pass it by for now, whatever its settings have them do on meeting it. |

### cued_projectile: what your code may give

#### `speed(self)`

The speed it moves itself at.

**Gives** x: number, y: number.

#### `moving(self)`

Whether it is moving itself at the moment.

**Gives** boolean.

#### `origin(self)`

Where it began, or last came to rest.

**Gives** x: number, y: number.

#### `move(self, room)`

Moves it for one update. A burst stays where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it flies in, whose terrain and player its kind may go by. |

#### `on_own_cue(self, room, cue)`

Called for a cue that is not one every such projectile knows.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |
| `cue` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `show_timeline(self, name)`

Changes it to one of the timelines its data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name the data lists it by under "timelines"; one it does not list is an error. |

#### `burst(self, timeline)`

Stops it where it is, harmless, on the timeline of its meeting something.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name its data lists that timeline by, as show timeline takes it. |

#### `is_runaway(self, speed)`

Whether a speed has run away with it: one so fast is taken out of the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update; only one rightward or downward counts, from 16 up. |

**Gives** boolean: true for a speed that fast.

#### `dragged(self, speed, drag)`

A speed slowed by a drag toward rest, which may carry it past rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed along one axis, in pixels an update. |
| `drag` | number | How much is taken off it in one update. |

**Gives** number: the speed after the drag.
