# What the game offers mods' code: oum

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## oum

An Oum: a great snail in a boulder of a shell. Dropped into the room it bounces to rest, and when Samus comes close it rolls, back and forth between walls. She can stand on it and ride its bounces, lean on it to stop it, or be pushed along ahead of it. Now and then, when she is near, it turns to her and lunges out of its shell on a jet, which is the only time its touch hurts.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### oum: what you can call

#### `self:start(name)`

Starts the timeline named `name` unless it is the one showing, or its placed idle stands for it.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |

#### `self:touch_of(part)`

What the part of it Samus has met does at her touch, in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The part Samus met. |

**Gives** text: what it does at her touch, in the pose's own words.

#### `self:stands_on_as_read(read)`

Whether Samus stands on a place and radii as the cartridge asks it ($A0:ABE7), in its sixteen-bit words: within the radii across, and her middle three pixels lower still above the place, near enough to it down.

| Given | Written as | What it is |
| --- | --- | --- |
| `read` | something of the game's own, to keep and to give back | The place and radii asked about. |

**Gives** boolean: whether the cartridge takes her to stand on it.

#### `self:roll_timeline()`

The name of its rolling timeline for the way it faces and rolls.

**Gives** text.

#### `self:start_rolling()`

Sets it rolling forward.

#### `self:roll(push_side?)`

Rolls one update the way it heads, carrying no one, and returns whether a wall stopped it, which leaves it against the wall. Rolling toward Samus near it, it feels for a wall as much further ahead as its push reach and draws back by as much after, as the cartridge does: a wall that near turns it, and it ends that far short of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `push_side` | one of "left", "right"; may be left out | The side of it Samus is on, when she is near enough to be pushed; null when she is not. |

**Gives** boolean: true where a wall stopped it.

#### `self:bounce()`

Moves one update of a bounce: falling until it lands, each landing weaker, and rising between.

#### `self:move_down_with_rider(distance)`

Moves it down, or up, as far as terrain lets it, takes whoever stands on it along, and returns whether something stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far down, in pixels; up when less than nothing. |

**Gives** boolean: true where something stopped it.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:curve()`

The curve its bounces fall and rise by, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the curve its bounces fall and rise by, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The curve its bounces fall and rise by, read as it enters its room; null until then. |

#### `self:samus_side()`

The side Samus is on as its turn begins.

**Gives** one of "left", "right".

#### `self:set_samus_side(samus_side)`

Sets it: the side Samus is on as its turn begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus_side` | one of "left", "right" | The side Samus is on as its turn begins. |

#### `self:samus_near()`

Whether Samus is near enough to be pushed as its turn begins.

**Gives** boolean.

#### `self:set_samus_near(samus_near)`

Sets it: whether Samus is near enough to be pushed as its turn begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus_near` | boolean | Whether Samus is near enough to be pushed as its turn begins. |

#### `self:was_stopped()`

Whether she stopped it on its last turn.

**Gives** boolean.

#### `self:set_was_stopped(was_stopped)`

Sets it: whether she stopped it on its last turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_stopped` | boolean | Whether she stopped it on its last turn. |

#### `self:heading()`

The way it rolls across, which may be backward from the way it faces.

**Gives** one of "left", "right".

#### `self:set_heading(heading)`

Sets it: the way it rolls across, which may be backward from the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | one of "left", "right" | The way it rolls across, which may be backward from the way it faces. |

#### `self:cooldown()`

The updates of rolling left before it may lunge; those on which Samus's lean held it do not count.

**Gives** whole number of updates left.

#### `self:set_cooldown(cooldown)`

Sets it: the updates of rolling left before it may lunge; those on which Samus's lean held it do not count.

| Given | Written as | What it is |
| --- | --- | --- |
| `cooldown` | whole number of updates left | The updates of rolling left before it may lunge; those on which Samus's lean held it do not count. |

#### `self:bounces_left()`

How many more times it lands before it is at rest; none when it is.

**Gives** whole number.

#### `self:set_bounces_left(bounces_left)`

Sets it: how many more times it lands before it is at rest; none when it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `bounces_left` | whole number | How many more times it lands before it is at rest; none when it is. |

#### `self:place()`

Where on its curve its bounce is, in 256ths of a mark: the speed there is how far it moves.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on its curve its bounce is, in 256ths of a mark: the speed there is how far it moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on its curve its bounce is, in 256ths of a mark: the speed there is how far it moves. |

#### `self:rising()`

Whether its bounce is on its way up.

**Gives** boolean.

#### `self:set_rising(rising)`

Sets it: whether its bounce is on its way up.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | boolean | Whether its bounce is on its way up. |

#### `self:rolls_backward()`

Whether it rolls backward, turned round by a wall without turning its picture.

**Gives** boolean.

#### `self:set_rolls_backward(rolls_backward)`

Sets it: whether it rolls backward, turned round by a wall without turning its picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `rolls_backward` | boolean | Whether it rolls backward, turned round by a wall without turning its picture. |

#### `self:may_attack()`

Whether its roll is in a part it may lunge from, as its timeline's cues "can_attack" and "cannot_attack" last said.

**Gives** boolean.

#### `self:set_may_attack(may_attack)`

Sets it: whether its roll is in a part it may lunge from, as its timeline's cues "can_attack" and "cannot_attack" last said.

| Given | Written as | What it is |
| --- | --- | --- |
| `may_attack` | boolean | Whether its roll is in a part it may lunge from, as its timeline's cues "can_attack" and "cannot_attack" last said. |

#### `self:stopped()`

Whether Samus's lean stopped it on the last update, which holds its roll on this one.

**Gives** boolean.

#### `self:set_stopped(stopped)`

Sets it: whether Samus's lean stopped it on the last update, which holds its roll on this one.

| Given | Written as | What it is |
| --- | --- | --- |
| `stopped` | boolean | Whether Samus's lean stopped it on the last update, which holds its roll on this one. |

#### `self:shows_placed_idle()`

Whether it still shows the left-facing idle it is placed with, which counts as its right-facing one: as on the cartridge, asking for the right-facing idle then changes nothing, and the first other timeline it starts, the left-facing idle too, starts from the beginning.

**Gives** boolean.

#### `self:set_shows_placed_idle(shows_placed_idle)`

Sets it: whether it still shows the left-facing idle it is placed with, which counts as its right-facing one: as on the cartridge, asking for the right-facing idle then changes nothing, and the first other timeline it starts, the left-facing idle too, starts from the beginning.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_placed_idle` | boolean | Whether it still shows the left-facing idle it is placed with, which counts as its right-facing one: as on the cartridge, asking for the right-facing idle then changes nothing, and the first other timeline it starts, the left-facing idle too, starts from the beginning. |

### oum: what your code may give

#### `start(self, name)`

Starts the timeline named `name` unless it is the one showing, or its placed idle stands for it.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |

#### `touch_of(self, part)`

What the part of it Samus has met does at her touch, in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The part Samus met. |

**Gives** text: what it does at her touch, in the pose's own words.

#### `stands_on_as_read(self, read)`

Whether Samus stands on a place and radii as the cartridge asks it ($A0:ABE7), in its sixteen-bit words: within the radii across, and her middle three pixels lower still above the place, near enough to it down.

| Given | Written as | What it is |
| --- | --- | --- |
| `read` | something of the game's own, to keep and to give back | The place and radii asked about. |

**Gives** boolean: whether the cartridge takes her to stand on it.

#### `roll_timeline(self)`

The name of its rolling timeline for the way it faces and rolls.

**Gives** text.

#### `start_rolling(self)`

Sets it rolling forward.

#### `roll(self, push_side?)`

Rolls one update the way it heads, carrying no one, and returns whether a wall stopped it, which leaves it against the wall. Rolling toward Samus near it, it feels for a wall as much further ahead as its push reach and draws back by as much after, as the cartridge does: a wall that near turns it, and it ends that far short of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `push_side` | one of "left", "right"; may be left out | The side of it Samus is on, when she is near enough to be pushed; null when she is not. |

**Gives** boolean: true where a wall stopped it.

#### `bounce(self)`

Moves one update of a bounce: falling until it lands, each landing weaker, and rising between.

#### `move_down_with_rider(self, distance)`

Moves it down, or up, as far as terrain lets it, takes whoever stands on it along, and returns whether something stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far down, in pixels; up when less than nothing. |

**Gives** boolean: true where something stopped it.
