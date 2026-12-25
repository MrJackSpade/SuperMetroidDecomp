# What the game offers mods' code: dachora

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dachora

The Dachora, the bird that shows Samus the shinespark. It stands until she comes near, blinks at her, and then runs: back and forth along its corridor, faster and faster until it glows; at the foot of the shaft it crouches, gathers itself and shoots straight up to the ceiling, then falls and runs again.

It has all a [creature](code-creature.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dachora: what you can call

#### `self:starts_facing()`

The way it faces to begin with.

**Gives** one of "left", "right".

#### `self:set_starts_facing(starts_facing)`

Sets it: the way it faces to begin with.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_facing` | one of "left", "right" | The way it faces to begin with. |

#### `self:starts_within()`

How near Samus must come for it to start, in pixels across and down.

**Gives** x: whole number, y: whole number.

#### `self:set_starts_within(x, y)`

Sets it: how near Samus must come for it to start, in pixels across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How near Samus must come for it to start, in pixels across and down. Across. |
| `y` | whole number | How near Samus must come for it to start, in pixels across and down. Down. |

#### `self:turns_back_at()`

How far across the room it turns back when running left, in pixels.

**Gives** whole number.

#### `self:set_turns_back_at(turns_back_at)`

Sets it: how far across the room it turns back when running left, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns_back_at` | whole number | How far across the room it turns back when running left, in pixels. |

#### `self:shoots_up_at()`

How far across the room the foot of its shaft is, in pixels: running right, it shoots up from here.

**Gives** whole number.

#### `self:set_shoots_up_at(shoots_up_at)`

Sets it: how far across the room the foot of its shaft is, in pixels: running right, it shoots up from here.

| Given | Written as | What it is |
| --- | --- | --- |
| `shoots_up_at` | whole number | How far across the room the foot of its shaft is, in pixels: running right, it shoots up from here. |

#### `self:gravity()`

How fast things fall here, in pixels an update each update.

**Gives** number.

#### `self:set_gravity(gravity)`

Sets it: how fast things fall here, in pixels an update each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `gravity` | number | How fast things fall here, in pixels an update each update. |

#### `self:side()`

The way it faces as its timelines are named: "left" or "right".

**Gives** text.

#### `self:read_glow(glow, name)`

The frames of one of its glows, each the colours it changes; a glow of none is an error.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow` | table, a list of table of text by text | The frames as its data gives them, each colour by the one shown in its place. |
| `name` | text | What the glow is called, for the error. |

**Gives** table, a list of table, a list of something of the game's own, to keep and to give back: the frames, each the colours it changes.

#### `self:step_echoes()`

One update of its echoes: each counts down its life, and while it lasts shows on the updates of one parity of the short count, the first place of the trail on odd ones, the next on even ones, and so on by turns; and all of them step on through the timeline they play.

#### `self:begin_run(after_stop)`

Starts a run from rest: after a wall or the ceiling stopped it, or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `after_stop` | boolean | Whether something had stopped it: such a run is silent and shows no glow at its fastest. |

#### `self:run()`

One update of its run: it speeds up, follows the ground, and turns or shoots up where its run ends.

#### `self:step_shine_glow()`

Shows the shine glow's next frame, each update it gathers itself and flies: its frames over and over.

#### `self:show_colours(swaps)`

Shows its pictures with the colours given changed; none shows them in their own colours. Its echoes keep their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `swaps` | table, a list of something of the game's own, to keep and to give back | Each colour changed and what it is shown as, in place of those given last. |

#### `self:speed_glow()`

The frames of its speed glow, each the colours of its pictures it shows changed.

**Gives** table, a list of table, a list of something of the game's own, to keep and to give back.

#### `self:set_speed_glow(speed_glow)`

Sets it: the frames of its speed glow, each the colours of its pictures it shows changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_glow` | table, a list of table, a list of something of the game's own, to keep and to give back | The frames of its speed glow, each the colours of its pictures it shows changed. |

#### `self:shine_glow()`

The frames of its shine glow, each the colours of its pictures it shows changed.

**Gives** table, a list of table, a list of something of the game's own, to keep and to give back.

#### `self:set_shine_glow(shine_glow)`

Sets it: the frames of its shine glow, each the colours of its pictures it shows changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `shine_glow` | table, a list of table, a list of something of the game's own, to keep and to give back | The frames of its shine glow, each the colours of its pictures it shows changed. |

#### `self:doing()`

What it is doing now.

**Gives** one of "waiting", "blinking", "running", "charging", "shinesparking", "falling".

#### `self:set_doing(doing)`

Sets it: what it is doing now.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting", "blinking", "running", "charging", "shinesparking", "falling" | What it is doing now. |

#### `self:timer()`

How many updates of its blink, or of its gathering itself, are left.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many updates of its blink, or of its gathering itself, are left.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many updates of its blink, or of its gathering itself, are left. |

#### `self:speed()`

How fast it goes the way it is going, in pixels an update: along the corridor, up the shaft or down it.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it goes the way it is going, in pixels an update: along the corridor, up the shaft or down it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it goes the way it is going, in pixels an update: along the corridor, up the shaft or down it. |

#### `self:lift()`

How much faster it shoots up each update, which itself grows.

**Gives** number.

#### `self:set_lift(lift)`

Sets it: how much faster it shoots up each update, which itself grows.

| Given | Written as | What it is |
| --- | --- | --- |
| `lift` | number | How much faster it shoots up each update, which itself grows. |

#### `self:trail()`

Its trail of echoes, shown by the visuals under its node "Echoes", one for each place in the trail.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_trail(trail)`

Sets it: its trail of echoes, shown by the visuals under its node "Echoes", one for each place in the trail.

| Given | Written as | What it is |
| --- | --- | --- |
| `trail` | something of the game's own, to keep and to give back | Its trail of echoes, shown by the visuals under its node "Echoes", one for each place in the trail. |

#### `self:echo_animation()`

The timeline its echoes play, from the update it shot up; null before it ever has.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_echo_animation(echo_animation?)`

Sets it: the timeline its echoes play, from the update it shot up; null before it ever has.

| Given | Written as | What it is |
| --- | --- | --- |
| `echo_animation` | something of the game's own, to keep and to give back; may be left out | The timeline its echoes play, from the update it shot up; null before it ever has. |

#### `self:glowing()`

The updates it has glowed for, since its run reached full speed or since it began to gather itself.

**Gives** whole number.

#### `self:set_glowing(glowing)`

Sets it: the updates it has glowed for, since its run reached full speed or since it began to gather itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `glowing` | whole number | The updates it has glowed for, since its run reached full speed or since it began to gather itself. |

#### `self:run_after_stop()`

Whether its run began after a wall or the ceiling stopped it, and not from its blink or its turn.

**Gives** boolean.

#### `self:set_run_after_stop(run_after_stop)`

Sets it: whether its run began after a wall or the ceiling stopped it, and not from its blink or its turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `run_after_stop` | boolean | Whether its run began after a wall or the ceiling stopped it, and not from its blink or its turn. |

### dachora: what your code may give

#### `starts_facing(self)`

The way it faces to begin with.

**Gives** one of "left", "right".

#### `starts_within(self)`

How near Samus must come for it to start, in pixels across and down.

**Gives** x: whole number, y: whole number.

#### `turns_back_at(self)`

How far across the room it turns back when running left, in pixels.

**Gives** whole number.

#### `shoots_up_at(self)`

How far across the room the foot of its shaft is, in pixels: running right, it shoots up from here.

**Gives** whole number.

#### `gravity(self)`

How fast things fall here, in pixels an update each update.

**Gives** number.

#### `side(self)`

The way it faces as its timelines are named: "left" or "right".

**Gives** text.

#### `read_glow(self, glow, name)`

The frames of one of its glows, each the colours it changes; a glow of none is an error.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow` | table, a list of table of text by text | The frames as its data gives them, each colour by the one shown in its place. |
| `name` | text | What the glow is called, for the error. |

**Gives** table, a list of table, a list of something of the game's own, to keep and to give back: the frames, each the colours it changes.

#### `step_echoes(self)`

One update of its echoes: each counts down its life, and while it lasts shows on the updates of one parity of the short count, the first place of the trail on odd ones, the next on even ones, and so on by turns; and all of them step on through the timeline they play.

#### `begin_run(self, after_stop)`

Starts a run from rest: after a wall or the ceiling stopped it, or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `after_stop` | boolean | Whether something had stopped it: such a run is silent and shows no glow at its fastest. |

#### `run(self)`

One update of its run: it speeds up, follows the ground, and turns or shoots up where its run ends.

#### `step_shine_glow(self)`

Shows the shine glow's next frame, each update it gathers itself and flies: its frames over and over.

#### `show_colours(self, swaps)`

Shows its pictures with the colours given changed; none shows them in their own colours. Its echoes keep their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `swaps` | table, a list of something of the game's own, to keep and to give back | Each colour changed and what it is shown as, in place of those given last. |
