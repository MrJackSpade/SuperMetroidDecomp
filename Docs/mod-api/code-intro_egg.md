# What the game offers mods' code: intro_egg

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## intro_egg

The Metroid egg Samus finds, in the opening's flashback. When she comes near it rocks and hatches, its shell flying apart; the larva rises out of it, shedding slime, hangs a while above her, and then follows her about, crying. Once the egg's remains have lain long enough it asks for the next page, and it is gone once that has come.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### intro_egg: what you can call

#### `self:wants_next_page()`

Whether its remains have lain long enough that the page should turn.

**Gives** boolean.

#### `self:set_wants_next_page(wants_next_page)`

Sets it: whether its remains have lain long enough that the page should turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `wants_next_page` | boolean | Whether its remains have lain long enough that the page should turn. |

#### `self:baby_is_in_front()`

Whether the larva is, this update, on the near side of Samus: it is until it dances, and then while it moves left; moving right, she is shown over it.

**Gives** boolean.

#### `self:set_baby_is_in_front(baby_is_in_front)`

Sets it: whether the larva is, this update, on the near side of Samus: it is until it dances, and then while it moves left; moving right, she is shown over it.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_is_in_front` | boolean | Whether the larva is, this update, on the near side of Samus: it is until it dances, and then while it moves left; moving right, she is shown over it. |

#### `self:leave()`

Takes the egg and the larva out of the room, as the crossfade back to the page nears its end.

#### `self:burst()`

The shell flies apart.

#### `self:step_baby(samus)`

Plays the larva's update: moves it, has it cry, and shows it and the egg on their side of Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it rises above and then follows. |

#### `self:toward(from, to, speed, limit)`

The speed that takes something a step nearer a place, never past its limit either way.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | Where it is along one axis, in whole pixels. |
| `to` | whole number | Where the place is along that axis. |
| `speed` | number | Its speed along it now. |
| `limit` | number | The most its speed may come to. |

**Gives** number: the speed after the step.

#### `self:step_thrown()`

Flies the shell's pieces and the slime: up at first, then falling, until they land.

#### `self:cry()`

Asks for the larva's cry, where its data names one.

#### `self:visual(name)`

One of its two visuals.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The node's name: "Egg" or "Baby". |

**Gives** something of the game's own, to keep and to give back: the visual.

#### `self:motion()`

How it hatches and its larva moves, as its data says; nothing until its values are read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_motion(motion)`

Sets it: how it hatches and its larva moves, as its data says; nothing until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `motion` | something of the game's own, to keep and to give back | How it hatches and its larva moves, as its data says; nothing until its values are read. |

#### `self:low_throw()`

How fast a thrown thing rises on each of its first updates; after them it falls an eighth of a pixel faster each update.

**Gives** table, a list of number.

#### `self:set_low_throw(low_throw)`

Sets it: how fast a thrown thing rises on each of its first updates; after them it falls an eighth of a pixel faster each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `low_throw` | table, a list of number | How fast a thrown thing rises on each of its first updates; after them it falls an eighth of a pixel faster each update. |

#### `self:high_throw()`

The same for a thing thrown high: its faster updates, and then those of the low throw.

**Gives** table, a list of number.

#### `self:set_high_throw(high_throw)`

Sets it: the same for a thing thrown high: its faster updates, and then those of the low throw.

| Given | Written as | What it is |
| --- | --- | --- |
| `high_throw` | table, a list of number | The same for a thing thrown high: its faster updates, and then those of the low throw. |

#### `self:shell_curve_updates()`

How many updates a piece of shell's curve covers. A piece still in the air after them is gone: the cartridge reads past its curve there and throws the piece thousands of pixels off the screen, never to be seen again.

**Gives** whole number.

#### `self:set_shell_curve_updates(shell_curve_updates)`

Sets it: how many updates a piece of shell's curve covers. A piece still in the air after them is gone: the cartridge reads past its curve there and throws the piece thousands of pixels off the screen, never to be seen again.

| Given | Written as | What it is |
| --- | --- | --- |
| `shell_curve_updates` | whole number | How many updates a piece of shell's curve covers. A piece still in the air after them is gone: the cartridge reads past its curve there and throws the piece thousands of pixels off the screen, never to be seen again. |

#### `self:shell_pictures()`

The pictures of the shell's pieces, in the order of the data's.

**Gives** table, a list of text.

#### `self:shell_offset()`

Where a piece's picture is drawn from the piece's place, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_shell_offset(x, y)`

Sets it: where a piece's picture is drawn from the piece's place, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where a piece's picture is drawn from the piece's place, in pixels. Across. |
| `y` | whole number | Where a piece's picture is drawn from the piece's place, in pixels. Down. |

#### `self:thrown()`

The shell's pieces and the drops of slime in the air: how far across each flies each update, whether it was thrown high, how many updates it has flown, and whether it is slime.

**Gives** table, a list of table of `thing`, `drift`, `high`, `age`, `is_slime`.

#### `self:timelines()`

The timelines its data names; none until its values are read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines its data names; none until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines its data names; none until its values are read. |

#### `self:egg()`

What plays the egg's timeline; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_egg(egg?)`

Sets it: what plays the egg's timeline; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `egg` | something of the game's own, to keep and to give back; may be left out | What plays the egg's timeline; null until it is in a room. |

#### `self:baby_look()`

What plays the larva's timeline; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_baby_look(baby_look?)`

Sets it: what plays the larva's timeline; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_look` | something of the game's own, to keep and to give back; may be left out | What plays the larva's timeline; null until it is in a room. |

#### `self:baby()`

What the larva is doing.

**Gives** one of "waiting_for_hatch", "rising", "idling", "dancing".

#### `self:set_baby(baby)`

Sets it: what the larva is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby` | one of "waiting_for_hatch", "rising", "idling", "dancing" | What the larva is doing. |

#### `self:baby_at()`

Where the larva is in the room.

**Gives** x: number, y: number.

#### `self:set_baby_at(x, y)`

Sets it: where the larva is in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the larva is in the room. Across. |
| `y` | number | Where the larva is in the room. Down. |

#### `self:baby_speed()`

How fast the larva moves.

**Gives** x: number, y: number.

#### `self:set_baby_speed(x, y)`

Sets it: how fast the larva moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How fast the larva moves. Across. |
| `y` | number | How fast the larva moves. Down. |

#### `self:hatching()`

Whether Samus has come near enough for the egg to hatch.

**Gives** boolean.

#### `self:set_hatching(hatching)`

Sets it: whether Samus has come near enough for the egg to hatch.

| Given | Written as | What it is |
| --- | --- | --- |
| `hatching` | boolean | Whether Samus has come near enough for the egg to hatch. |

#### `self:burst_field()`

Whether the shell has flown apart.

**Gives** boolean.

#### `self:set_burst_field(burst_field)`

Sets it: whether the shell has flown apart.

| Given | Written as | What it is |
| --- | --- | --- |
| `burst_field` | boolean | Whether the shell has flown apart. |

#### `self:shed_slime()`

Whether the larva has shed its slime.

**Gives** boolean.

#### `self:set_shed_slime(shed_slime)`

Sets it: whether the larva has shed its slime.

| Given | Written as | What it is |
| --- | --- | --- |
| `shed_slime` | boolean | Whether the larva has shed its slime. |

#### `self:wait()`

How many more updates the larva hangs at the top of its rise.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: how many more updates the larva hangs at the top of its rise.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | How many more updates the larva hangs at the top of its rise. |

#### `self:crying()`

How many updates it has followed Samus, counted until it cries no more.

**Gives** whole number.

#### `self:set_crying(crying)`

Sets it: how many updates it has followed Samus, counted until it cries no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `crying` | whole number | How many updates it has followed Samus, counted until it cries no more. |

### intro_egg: what your code may give

#### `wants_next_page(self)`

Whether its remains have lain long enough that the page should turn.

**Gives** boolean.

#### `baby_is_in_front(self)`

Whether the larva is, this update, on the near side of Samus: it is until it dances, and then while it moves left; moving right, she is shown over it.

**Gives** boolean.

#### `leave(self)`

Takes the egg and the larva out of the room, as the crossfade back to the page nears its end.

#### `burst(self)`

The shell flies apart.

#### `step_baby(self, samus)`

Plays the larva's update: moves it, has it cry, and shows it and the egg on their side of Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whom it rises above and then follows. |

#### `toward(self, from, to, speed, limit)`

The speed that takes something a step nearer a place, never past its limit either way.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | Where it is along one axis, in whole pixels. |
| `to` | whole number | Where the place is along that axis. |
| `speed` | number | Its speed along it now. |
| `limit` | number | The most its speed may come to. |

**Gives** number: the speed after the step.

#### `step_thrown(self)`

Flies the shell's pieces and the slime: up at first, then falling, until they land.

#### `cry(self)`

Asks for the larva's cry, where its data names one.

#### `visual(self, name)`

One of its two visuals.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The node's name: "Egg" or "Baby". |

**Gives** something of the game's own, to keep and to give back: the visual.
