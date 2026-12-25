# What the game offers mods' code: bang

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## bang

A Bang: a floating orb, a red core in a blue shell, that waits a moment, takes aim at Samus and drifts toward where she was, gathering speed; once she is well off its line it stops and aims again. Nothing in the room stops it, and no shot or bomb hurts it: each is spent on it, knocks it away and sets it growing, and once it has grown through its five sizes it bursts. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### bang: what you can call

#### `self:chases()`

Whether it goes after Samus, and is knocked away by her shots. One that does not stays where it is placed.

**Gives** boolean.

#### `self:set_chases(chases)`

Sets it: whether it goes after Samus, and is knocked away by her shots. One that does not stays where it is placed.

| Given | Written as | What it is |
| --- | --- | --- |
| `chases` | boolean | Whether it goes after Samus, and is knocked away by her shots. One that does not stays where it is placed. |

#### `self:acceleration_interval()`

How many updates pass between one gain of speed and the next.

**Gives** whole number.

#### `self:set_acceleration_interval(acceleration_interval)`

Sets it: how many updates pass between one gain of speed and the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `acceleration_interval` | whole number | How many updates pass between one gain of speed and the next. |

#### `self:deceleration_interval()`

How many updates pass between one loss of speed and the next.

**Gives** whole number.

#### `self:set_deceleration_interval(deceleration_interval)`

Sets it: how many updates pass between one loss of speed and the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `deceleration_interval` | whole number | How many updates pass between one loss of speed and the next. |

#### `self:maximum_speed()`

The speed at which it stops gathering more, as a number of pixels, of which it goes nearly half.

**Gives** number.

#### `self:set_maximum_speed(maximum_speed)`

Sets it: the speed at which it stops gathering more, as a number of pixels, of which it goes nearly half.

| Given | Written as | What it is |
| --- | --- | --- |
| `maximum_speed` | number | The speed at which it stops gathering more, as a number of pixels, of which it goes nearly half. |

#### `self:grows(stage)`

Whether it grows in a stage, or idles.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The stage, from 0. |

**Gives** boolean: true for a stage it grows in.

#### `self:timeline_of(part, stage)`

The timeline of its core or of its shell in a stage.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | "core" or "shell". |
| `stage` | whole number | The stage, from 0. |

**Gives** text: the timeline's name.

#### `self:enter(stage)`

Goes on to another stage, its core's timeline of it from its start.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The stage, from 0. |

#### `self:burst()`

Dies: in its death's own burst, or, with as many of Samus's shots out as may be, in the other. The cartridge finds then that it has no place for the shot it would fire, and the burst it names is that of an enemy her touch kills.

#### `self:fire_back()`

Fires the charged shot of the beams Samus has on from its middle, toward her as she stands: level where she is within straight within pixels of its height, else straight up or down where she is within as many of its column, else along the diagonal; one neither left nor right of it, or neither above nor below, counts as right and as below.

#### `self:move()`

Plays one update of its moving about.

#### `self:tick(interval)`

Counts down the interval between changes of speed, and says when one is due.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number | How many updates the next interval lasts, once this one is over. |

**Gives** boolean: true on the update a change is due.

#### `self:show_stage(part, shown, stage, timeline)`

Plays one update of a part, begun anew on its timeline of a stage it does not show yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
| `shown` | whole number | The stage it shows, which becomes the one given. |
| `stage` | whole number | The stage it is to show. |
| `timeline` | text | Its timeline of that stage. |

**Gives** whole number: the stage it shows now.

#### `self:show_core_colours()`

Shows its core in the colours of the beams Samus has on while it grows, as the cartridge draws it by her beams' palette then, and in its own otherwise.

#### `self:doing()`

How it is moving.

**Gives** one of "waiting", "aiming", "gathering", "slowing".

#### `self:set_doing(doing)`

Sets it: how it is moving.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting", "aiming", "gathering", "slowing" | How it is moving. |

#### `self:wait()`

The updates it goes on waiting. A knock leaves the count where it stands.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates it goes on waiting. A knock leaves the count where it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates it goes on waiting. A knock leaves the count where it stands. |

#### `self:interval()`

The updates until its speed next changes, one count for gaining and for losing it.

**Gives** whole number of updates left.

#### `self:set_interval(interval)`

Sets it: the updates until its speed next changes, one count for gaining and for losing it.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number of updates left | The updates until its speed next changes, one count for gaining and for losing it. |

#### `self:angle()`

The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

**Gives** whole number.

#### `self:set_angle(angle)`

Sets it: the line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down. |

#### `self:speed()`

Its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by. |

#### `self:gain()`

Its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by.

**Gives** number.

#### `self:set_gain(gain)`

Sets it: its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by.

| Given | Written as | What it is |
| --- | --- | --- |
| `gain` | number | Its speed, in pixels an update, of which it drifts at nearly half; and what that next grows or lessens by. |

#### `self:stage()`

Its stage, from 0: idling at a size where it is even, growing from that size where it is odd.

**Gives** whole number.

#### `self:set_stage(stage)`

Sets it: its stage, from 0: idling at a size where it is even, growing from that size where it is odd.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | Its stage, from 0: idling at a size where it is even, growing from that size where it is odd. |

#### `self:dealt()`

The damage of every hit that has made it grow, which the shot it bursts with gives back.

**Gives** whole number.

#### `self:set_dealt(dealt)`

Sets it: the damage of every hit that has made it grow, which the shot it bursts with gives back.

| Given | Written as | What it is |
| --- | --- | --- |
| `dealt` | whole number | The damage of every hit that has made it grow, which the shot it bursts with gives back. |

#### `self:stage_last_turn()`

Its stage as its last turn left it, which is what its electricity goes by.

**Gives** whole number.

#### `self:set_stage_last_turn(stage_last_turn)`

Sets it: its stage as its last turn left it, which is what its electricity goes by.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage_last_turn` | whole number | Its stage as its last turn left it, which is what its electricity goes by. |

#### `self:shell_stage()`

The stages its shell and its electricity show, none before they show any.

**Gives** whole number.

#### `self:set_shell_stage(shell_stage)`

Sets it: the stages its shell and its electricity show, none before they show any.

| Given | Written as | What it is |
| --- | --- | --- |
| `shell_stage` | whole number | The stages its shell and its electricity show, none before they show any. |

#### `self:electricity_stage()`

The stages its shell and its electricity show, none before they show any.

**Gives** whole number.

#### `self:set_electricity_stage(electricity_stage)`

Sets it: the stages its shell and its electricity show, none before they show any.

| Given | Written as | What it is |
| --- | --- | --- |
| `electricity_stage` | whole number | The stages its shell and its electricity show, none before they show any. |

#### `self:grown()`

Whether its core has played a growing to its end, for its next turn to act on.

**Gives** boolean.

#### `self:set_grown(grown)`

Sets it: whether its core has played a growing to its end, for its next turn to act on.

| Given | Written as | What it is |
| --- | --- | --- |
| `grown` | boolean | Whether its core has played a growing to its end, for its next turn to act on. |

#### `self:in_beam_colours()`

Whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them.

**Gives** boolean.

#### `self:set_in_beam_colours(in_beam_colours)`

Sets it: whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_beam_colours` | boolean | Whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them. |

#### `self:shows_beam_colours()`

Whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them.

**Gives** boolean.

#### `self:set_shows_beam_colours(shows_beam_colours)`

Sets it: whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_beam_colours` | boolean | Whether its core is to be shown in the colours of Samus's beams on this turn, and whether it is shown in them. |

### bang: what your code may give

#### `chases(self)`

Whether it goes after Samus, and is knocked away by her shots. One that does not stays where it is placed.

**Gives** boolean.

#### `acceleration_interval(self)`

How many updates pass between one gain of speed and the next.

**Gives** whole number.

#### `deceleration_interval(self)`

How many updates pass between one loss of speed and the next.

**Gives** whole number.

#### `maximum_speed(self)`

The speed at which it stops gathering more, as a number of pixels, of which it goes nearly half.

**Gives** number.

#### `grows(self, stage)`

Whether it grows in a stage, or idles.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The stage, from 0. |

**Gives** boolean: true for a stage it grows in.

#### `timeline_of(self, part, stage)`

The timeline of its core or of its shell in a stage.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | "core" or "shell". |
| `stage` | whole number | The stage, from 0. |

**Gives** text: the timeline's name.

#### `enter(self, stage)`

Goes on to another stage, its core's timeline of it from its start.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The stage, from 0. |

#### `burst(self)`

Dies: in its death's own burst, or, with as many of Samus's shots out as may be, in the other. The cartridge finds then that it has no place for the shot it would fire, and the burst it names is that of an enemy her touch kills.

#### `fire_back(self)`

Fires the charged shot of the beams Samus has on from its middle, toward her as she stands: level where she is within straight within pixels of its height, else straight up or down where she is within as many of its column, else along the diagonal; one neither left nor right of it, or neither above nor below, counts as right and as below.

#### `move(self)`

Plays one update of its moving about.

#### `tick(self, interval)`

Counts down the interval between changes of speed, and says when one is due.

| Given | Written as | What it is |
| --- | --- | --- |
| `interval` | whole number | How many updates the next interval lasts, once this one is over. |

**Gives** boolean: true on the update a change is due.

#### `show_stage(self, part, shown, stage, timeline)`

Plays one update of a part, begun anew on its timeline of a stage it does not show yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
| `shown` | whole number | The stage it shows, which becomes the one given. |
| `stage` | whole number | The stage it is to show. |
| `timeline` | text | Its timeline of that stage. |

**Gives** whole number: the stage it shows now.

#### `show_core_colours(self)`

Shows its core in the colours of the beams Samus has on while it grows, as the cartridge draws it by her beams' palette then, and in its own otherwise.
