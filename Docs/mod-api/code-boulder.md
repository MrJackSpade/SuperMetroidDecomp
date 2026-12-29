# What the game offers mods' code: boulder

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## boulder

A Boulder: it hangs out of sight until Samus passes below and ahead of it, then drops, bounces a few times, each lower than the last, and rolls on, gathering speed, until it breaks against a wall. Some break on their first landing, and some roll from the start.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### boulder: what you can call

#### `self:trigger_height()`

How far below it Samus may be, in pixels, and still set it off.

**Gives** whole number.

#### `self:set_trigger_height(trigger_height)`

Sets it: how far below it Samus may be, in pixels, and still set it off.

| Given | Written as | What it is |
| --- | --- | --- |
| `trigger_height` | whole number | How far below it Samus may be, in pixels, and still set it off. |

#### `self:trigger_reach()`

How far ahead of it across Samus may be, in pixels, and still set it off.

**Gives** whole number.

#### `self:set_trigger_reach(trigger_reach)`

Sets it: how far ahead of it across Samus may be, in pixels, and still set it off.

| Given | Written as | What it is |
| --- | --- | --- |
| `trigger_reach` | whole number | How far ahead of it across Samus may be, in pixels, and still set it off. |

#### `self:drop_height()`

How far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start.

**Gives** whole number.

#### `self:set_drop_height(drop_height)`

Sets it: how far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop_height` | whole number | How far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start. |

#### `self:rolls()`

The way it rolls.

**Gives** one of "left", "right".

#### `self:set_rolls(rolls)`

Sets it: the way it rolls.

| Given | Written as | What it is |
| --- | --- | --- |
| `rolls` | one of "left", "right" | The way it rolls. |

#### `self:breaks_on_landing()`

Whether it breaks the first time it lands rather than bouncing on.

**Gives** boolean.

#### `self:set_breaks_on_landing(breaks_on_landing)`

Sets it: whether it breaks the first time it lands rather than bouncing on.

| Given | Written as | What it is |
| --- | --- | --- |
| `breaks_on_landing` | boolean | Whether it breaks the first time it lands rather than bouncing on. |

#### `self:fastest_bouncing()`

The furthest along the speed curve its rise, fall and way across go while it bounces, in the curve's parts of a mark.

**Gives** whole number.

#### `self:begin_drop()`

Has it drop from where it hangs, from its next turn.

#### `self:break()`

Breaks the boulder up: it is gone, leaving its dust, one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:rebound_marks()`

The mark of the speed curve each later rebound starts at, one for each landing; the last landing sets it rolling instead.

**Gives** table, a list of whole number.

#### `self:curve()`

The speed curve its data names; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the speed curve its data names; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The speed curve its data names; null until it is in a room. |

#### `self:rests_at()`

How far down the room it was placed, in pixels, which is where its first drop ends.

**Gives** whole number.

#### `self:set_rests_at(rests_at)`

Sets it: how far down the room it was placed, in pixels, which is where its first drop ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `rests_at` | whole number | How far down the room it was placed, in pixels, which is where its first drop ends. |

#### `self:last_y()`

How far down the room it was on the update before, as it rolls: the ground runs level where that has not changed.

**Gives** number.

#### `self:set_last_y(last_y)`

Sets it: how far down the room it was on the update before, as it rolls: the ground runs level where that has not changed.

| Given | Written as | What it is |
| --- | --- | --- |
| `last_y` | number | How far down the room it was on the update before, as it rolls: the ground runs level where that has not changed. |

#### `self:bounce_place()`

Where on the speed curve its rise or fall is, in the curve's parts of a mark.

**Gives** whole number.

#### `self:set_bounce_place(bounce_place)`

Sets it: where on the speed curve its rise or fall is, in the curve's parts of a mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `bounce_place` | whole number | Where on the speed curve its rise or fall is, in the curve's parts of a mark. |

#### `self:travel_place()`

Where on the speed curve its way across is, in the curve's parts of a mark.

**Gives** whole number.

#### `self:set_travel_place(travel_place)`

Sets it: where on the speed curve its way across is, in the curve's parts of a mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `travel_place` | whole number | Where on the speed curve its way across is, in the curve's parts of a mark. |

#### `self:landings()`

How many times it has landed from a rebound.

**Gives** whole number.

#### `self:set_landings(landings)`

Sets it: how many times it has landed from a rebound.

| Given | Written as | What it is |
| --- | --- | --- |
| `landings` | whole number | How many times it has landed from a rebound. |

#### `self:reach()`

How much further down than its own speed it presses as it rolls, in pixels; none once the ground has run level.

**Gives** whole number.

#### `self:set_reach(reach)`

Sets it: how much further down than its own speed it presses as it rolls, in pixels; none once the ground has run level.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How much further down than its own speed it presses as it rolls, in pixels; none once the ground has run level. |

### boulder: what your code may give

#### `trigger_height(self)`

How far below it Samus may be, in pixels, and still set it off.

**Gives** whole number.

#### `trigger_reach(self)`

How far ahead of it across Samus may be, in pixels, and still set it off.

**Gives** whole number.

#### `drop_height(self)`

How far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start.

**Gives** whole number.

#### `rolls(self)`

The way it rolls.

**Gives** one of "left", "right".

#### `breaks_on_landing(self)`

Whether it breaks the first time it lands rather than bouncing on.

**Gives** boolean.

#### `fastest_bouncing(self)`

The furthest along the speed curve its rise, fall and way across go while it bounces, in the curve's parts of a mark.

**Gives** whole number.

#### `begin_drop(self)`

Has it drop from where it hangs, from its next turn.

#### `break(self)`

Breaks the boulder up: it is gone, leaving its dust, one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.
