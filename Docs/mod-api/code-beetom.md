# What the game offers mods' code: beetom

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## beetom

A Beetom: a small leech. Far from Samus it idles, crawls and hops about by chance; near her it lunges. One that reaches her clings on and saps her energy, riding with her until she has shaken it off by changing what she holds down often enough, or has frozen it. She keeps full control all the while.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### beetom: what you can call

#### `self:decide_afresh()`

Has it tell afresh, on its next turn, whether Samus is near enough to lunge at.

#### `self:idle()`

Has it stay where it is for as long as its wait says.

#### `self:begin_crawling()`

Has it begin, on its next turn, to crawl the way it is heading.

#### `self:struck()`

Answers anything that lands on it: its next touch counts as taking hold afresh.

#### `self:choose_far_away()`

Picks what to do far from Samus, by one fresh random number: idle, or a short or long hop either way.

#### `self:crawl()`

Crawls one update the way it is heading, turning round at a ledge or a wall.

#### `self:speed_up_fall(marks)`

Moves a fall on along the curve, as far as its fastest mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `marks` | whole number | How many marks it moves on by. |

#### `self:leap_across(speed)`

Moves across one update of a leap; a wall turns it round and drops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it goes the way it is heading, in pixels an update. |

#### `self:cling()`

Rides on Samus until she has shaken it off, and is then thrown clear.

#### `self:curve()`

The speed curve its leaps follow.

**Gives** something of the game's own, to keep and to give back.

#### `self:schemes()`

The session's control schemes, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_schemes(schemes)`

Sets it: the session's control schemes, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `schemes` | something of the game's own, to keep and to give back | The session's control schemes, handed as this is made. |

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:curve_field()`

What curve gives; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve_field(curve_field?)`

Sets it: what curve gives; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve_field` | something of the game's own, to keep and to give back; may be left out | What curve gives; null until it is in a room. |

#### `self:heading()`

The way it crawls or leaps, which may not be the way it faces.

**Gives** one of "left", "right".

#### `self:set_heading(heading)`

Sets it: the way it crawls or leaps, which may not be the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | one of "left", "right" | The way it crawls or leaps, which may not be the way it faces. |

#### `self:wait()`

The updates it goes on idling or crawling.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates it goes on idling or crawling.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates it goes on idling or crawling. |

#### `self:place()`

How far along the speed curve its leap or fall is, in the curve's parts of a mark.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: how far along the speed curve its leap or fall is, in the curve's parts of a mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | How far along the speed curve its leap or fall is, in the curve's parts of a mark. |

#### `self:shakes_left()`

How many more times Samus must change what she holds down to shake it off.

**Gives** whole number.

#### `self:set_shakes_left(shakes_left)`

Sets it: how many more times Samus must change what she holds down to shake it off.

| Given | Written as | What it is |
| --- | --- | --- |
| `shakes_left` | whole number | How many more times Samus must change what she holds down to shake it off. |

#### `self:clings()`

Whether it has hold of her: its next touch is then no fresh taking hold.

**Gives** boolean.

#### `self:set_clings(clings)`

Sets it: whether it has hold of her: its next touch is then no fresh taking hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `clings` | boolean | Whether it has hold of her: its next touch is then no fresh taking hold. |

#### `self:struggle()`

Her struggle against it, counted from what was held as it came into the room; null before it did.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_struggle(struggle?)`

Sets it: her struggle against it, counted from what was held as it came into the room; null before it did.

| Given | Written as | What it is |
| --- | --- | --- |
| `struggle` | something of the game's own, to keep and to give back; may be left out | Her struggle against it, counted from what was held as it came into the room; null before it did. |

#### `self:facing_left_to_it()`

The way the Beetom whose place it takes last faced; null for the first of its place, which faces left. The cartridge's setup does not write a Beetom's facing, so a new one touched before it first moves clings facing as the last one did.

**Gives** one of "left", "right" or nil.

#### `self:set_facing_left_to_it(facing_left_to_it?)`

Sets it: the way the Beetom whose place it takes last faced; null for the first of its place, which faces left. The cartridge's setup does not write a Beetom's facing, so a new one touched before it first moves clings facing as the last one did.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_left_to_it` | one of "left", "right"; may be left out | The way the Beetom whose place it takes last faced; null for the first of its place, which faces left. The cartridge's setup does not write a Beetom's facing, so a new one touched before it first moves clings facing as the last one did. |

### beetom: what your code may give

#### `decide_afresh(self)`

Has it tell afresh, on its next turn, whether Samus is near enough to lunge at.

#### `idle(self)`

Has it stay where it is for as long as its wait says.

#### `begin_crawling(self)`

Has it begin, on its next turn, to crawl the way it is heading.

#### `struck(self)`

Answers anything that lands on it: its next touch counts as taking hold afresh.

#### `choose_far_away(self)`

Picks what to do far from Samus, by one fresh random number: idle, or a short or long hop either way.

#### `crawl(self)`

Crawls one update the way it is heading, turning round at a ledge or a wall.

#### `speed_up_fall(self, marks)`

Moves a fall on along the curve, as far as its fastest mark.

| Given | Written as | What it is |
| --- | --- | --- |
| `marks` | whole number | How many marks it moves on by. |

#### `leap_across(self, speed)`

Moves across one update of a leap; a wall turns it round and drops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it goes the way it is heading, in pixels an update. |

#### `cling(self)`

Rides on Samus until she has shaken it off, and is then thrown clear.

#### `curve(self)`

The speed curve its leaps follow.

**Gives** something of the game's own, to keep and to give back.
