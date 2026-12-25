# What the game offers mods' code: beetom

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## beetom

A Beetom: a small leech. Far from Samus it idles, crawls and hops about by chance; near her it lunges. One that reaches her clings on and saps her energy, riding with her until she has shaken it off by changing what she holds down often enough, or has frozen it. She keeps full control all the while.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### beetom: what you can call

#### `self:struck()`

Answers anything that lands on it: its next touch counts as taking hold afresh.

#### `self:choose_far_away()`

Picks what to do far from Samus, by one fresh random number: idle, or a short or long hop either way.

#### `self:start_leap(rising, height, marks)`

Starts a leap the way it is heading: one that climbs `height` pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | one of "deciding", "choosing_far_away", "start_idling", "start_crawling", "start_short_hop", "start_long_hop", "start_lunge", "start_clinging", "start_dropping", "start_flung", "idling", "crawling", "short_hop_rising", "short_hop_falling", "long_hop_rising", "long_hop_falling", "lunge_rising", "lunge_falling", "clinging", "dropping", "flung" | What it is then doing: which leap it rises in. |
| `height` | whole number | How high it climbs, in pixels. |
| `marks` | whole number | How many marks an update the climb goes back along the curve, by which its start on it is found. |

#### `self:crawl()`

Crawls one update the way it is heading, turning round at a ledge or a wall.

#### `self:rise(marks, falling)`

Rises one update of a leap; a ceiling drops it, and the top of the leap turns it to falling.

| Given | Written as | What it is |
| --- | --- | --- |
| `marks` | whole number | How many of the curve's marks slower it rises each update. |
| `falling` | one of "deciding", "choosing_far_away", "start_idling", "start_crawling", "start_short_hop", "start_long_hop", "start_lunge", "start_clinging", "start_dropping", "start_flung", "idling", "crawling", "short_hop_rising", "short_hop_falling", "long_hop_rising", "long_hop_falling", "lunge_rising", "lunge_falling", "clinging", "dropping", "flung" | What it does from the leap's top on. |

#### `self:fall(marks)`

Falls one update of a leap; the floor sets it deciding again.

| Given | Written as | What it is |
| --- | --- | --- |
| `marks` | whole number | How many of the curve's marks faster it falls each update. |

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

#### `self:curve_field()`

What curve gives; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve_field(curve_field?)`

Sets it: what curve gives; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve_field` | something of the game's own, to keep and to give back; may be left out | What curve gives; null until it is in a room. |

#### `self:doing()`

What it is doing.

**Gives** one of "deciding", "choosing_far_away", "start_idling", "start_crawling", "start_short_hop", "start_long_hop", "start_lunge", "start_clinging", "start_dropping", "start_flung", "idling", "crawling", "short_hop_rising", "short_hop_falling", "long_hop_rising", "long_hop_falling", "lunge_rising", "lunge_falling", "clinging", "dropping", "flung".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "deciding", "choosing_far_away", "start_idling", "start_crawling", "start_short_hop", "start_long_hop", "start_lunge", "start_clinging", "start_dropping", "start_flung", "idling", "crawling", "short_hop_rising", "short_hop_falling", "long_hop_rising", "long_hop_falling", "lunge_rising", "lunge_falling", "clinging", "dropping", "flung" | What it is doing. |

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

#### `struck(self)`

Answers anything that lands on it: its next touch counts as taking hold afresh.

#### `choose_far_away(self)`

Picks what to do far from Samus, by one fresh random number: idle, or a short or long hop either way.

#### `start_leap(self, rising, height, marks)`

Starts a leap the way it is heading: one that climbs `height` pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `rising` | one of "deciding", "choosing_far_away", "start_idling", "start_crawling", "start_short_hop", "start_long_hop", "start_lunge", "start_clinging", "start_dropping", "start_flung", "idling", "crawling", "short_hop_rising", "short_hop_falling", "long_hop_rising", "long_hop_falling", "lunge_rising", "lunge_falling", "clinging", "dropping", "flung" | What it is then doing: which leap it rises in. |
| `height` | whole number | How high it climbs, in pixels. |
| `marks` | whole number | How many marks an update the climb goes back along the curve, by which its start on it is found. |

#### `crawl(self)`

Crawls one update the way it is heading, turning round at a ledge or a wall.

#### `rise(self, marks, falling)`

Rises one update of a leap; a ceiling drops it, and the top of the leap turns it to falling.

| Given | Written as | What it is |
| --- | --- | --- |
| `marks` | whole number | How many of the curve's marks slower it rises each update. |
| `falling` | one of "deciding", "choosing_far_away", "start_idling", "start_crawling", "start_short_hop", "start_long_hop", "start_lunge", "start_clinging", "start_dropping", "start_flung", "idling", "crawling", "short_hop_rising", "short_hop_falling", "long_hop_rising", "long_hop_falling", "lunge_rising", "lunge_falling", "clinging", "dropping", "flung" | What it does from the leap's top on. |

#### `fall(self, marks)`

Falls one update of a leap; the floor sets it deciding again.

| Given | Written as | What it is |
| --- | --- | --- |
| `marks` | whole number | How many of the curve's marks faster it falls each update. |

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
