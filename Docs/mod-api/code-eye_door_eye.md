# What the game offers mods' code: eye_door_eye

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## eye_door_eye

The eye that guards an eye door. It stays shut until Samus comes near, then opens and watches her, spitting at her three times before it blinks; right in front of it, it keeps its lid down. Only missiles hurt it, and only while its lid is up: three, or one super missile, destroy it. Its door's cap is held shut for as long as it lives.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### eye_door_eye: what you can call

#### `self:destroyed_fact()`

The fact recorded once it is destroyed; it is placed only while that is not recorded.

**Gives** text.

#### `self:set_destroyed_fact(destroyed_fact)`

Sets it: the fact recorded once it is destroyed; it is placed only while that is not recorded.

| Given | Written as | What it is |
| --- | --- | --- |
| `destroyed_fact` | text | The fact recorded once it is destroyed; it is placed only while that is not recorded. |

#### `self:is_destroyed()`

Whether it has been destroyed.

**Gives** boolean.

#### `self:side()`

The way it faces, as its timelines that differ by it name it.

**Gives** text.

#### `self:take_strike()`

Takes the shot it has yet to take, while it takes shots: a missile counts a hit and a super missile every hit it needs, and any other shot only makes the dud's sound.

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: its closed eye, in the growth about its door, facing out of the door as it starts.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:on_timeline_done()`

Decides what it does next, each time what it was doing has played out.

#### `self:watch()`

It watches Samus, unless she is right in front of it, when it keeps its lid down.

#### `self:begin(doing, timeline)`

Starts it on something, with the timeline of that from its start even where that is the one playing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "closed", "opening", "watching", "blinking", "flinching", "destroyed" | What it does from now on. |
| `timeline` | text | The timeline that plays it, whose cue "done" ends it. |

#### `self:leave_smoke()`

Leaves a puff of smoke somewhere about it: where the number last drawn puts it. Another number is then drawn, if the smoke was made.

#### `self:leave_puff()`

Leaves the puff of its destruction on its middle. A number is drawn for it too, if it was made, as for any smoke of its.

#### `self:leave(effect, at_x, at_y)`

Leaves smoke of its: behind everything that stands in the room, where the cartridge draws the eye door's smoke. The smoke holds one of the room's places for what its enemies launch, as the cartridge's is one of its enemies' shots, and with none free it is not made. Returns whether it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the timeline the smoke plays; empty for none, which is not made. |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

**Gives** boolean: true where the room had a place for it.

#### `self:is_samus_within(blocks_x, blocks_y)`

Whether Samus is within so many blocks of it, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `blocks_x` | whole number | The most blocks there may be between her block and its own, across (X) and down (Y), either way. Across. |
| `blocks_y` | whole number | The most blocks there may be between her block and its own, across (X) and down (Y), either way. Down. |

**Gives** boolean: true while she is that near.

#### `self:step_growth()`

The growth around its door pulses while Samus is anywhere near, a beat at a time. It goes the moment the eye is destroyed. Each beat, and its first, is chosen on the update after the last ended, and shows from then.

#### `self:doing()`

What it is doing, whose timeline is the one playing.

**Gives** one of "closed", "opening", "watching", "blinking", "flinching", "destroyed".

#### `self:set_doing(doing)`

Sets it: what it is doing, whose timeline is the one playing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "closed", "opening", "watching", "blinking", "flinching", "destroyed" | What it is doing, whose timeline is the one playing. |

#### `self:strike()`

The shot that has reached it and that it has yet to take, in its own turn; a later one takes the place of an earlier.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_strike(strike?)`

Sets it: the shot that has reached it and that it has yet to take, in its own turn; a later one takes the place of an earlier.

| Given | Written as | What it is |
| --- | --- | --- |
| `strike` | something of the game's own, to keep and to give back; may be left out | The shot that has reached it and that it has yet to take, in its own turn; a later one takes the place of an earlier. |

#### `self:takes_shots()`

Whether shots can count against it at all: from when it first wakes to Samus until it is destroyed.

**Gives** boolean.

#### `self:set_takes_shots(takes_shots)`

Sets it: whether shots can count against it at all: from when it first wakes to Samus until it is destroyed.

| Given | Written as | What it is |
| --- | --- | --- |
| `takes_shots` | boolean | Whether shots can count against it at all: from when it first wakes to Samus until it is destroyed. |

#### `self:lid_up()`

Whether its lid is up, as its timelines' cues "open" and "shut" last said; a shot counts only while it is.

**Gives** boolean.

#### `self:set_lid_up(lid_up)`

Sets it: whether its lid is up, as its timelines' cues "open" and "shut" last said; a shot counts only while it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `lid_up` | boolean | Whether its lid is up, as its timelines' cues "open" and "shut" last said; a shot counts only while it is. |

#### `self:hits()`

How many hits it has taken, a super missile counting as all it needs.

**Gives** whole number.

#### `self:set_hits(hits)`

Sets it: how many hits it has taken, a super missile counting as all it needs.

| Given | Written as | What it is |
| --- | --- | --- |
| `hits` | whole number | How many hits it has taken, a super missile counting as all it needs. |

#### `self:wake_reach()`

How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse.

**Gives** x: whole number, y: whole number.

#### `self:set_wake_reach(x, y)`

Sets it: how near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse. Across. |
| `y` | whole number | How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse. Down. |

#### `self:in_front_reach()`

How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse.

**Gives** x: whole number, y: whole number.

#### `self:set_in_front_reach(x, y)`

Sets it: how near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse. Across. |
| `y` | whole number | How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse. Down. |

#### `self:pulse_reach()`

How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse.

**Gives** x: whole number, y: whole number.

#### `self:set_pulse_reach(x, y)`

Sets it: how near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse. Across. |
| `y` | whole number | How near Samus must be, in blocks across and down, for it to wake and go on watching, for it to keep its lid down, and for the growth around its door to pulse. Down. |

#### `self:spit_from_left()`

Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

**Gives** x: number, y: number.

#### `self:set_spit_from_left(x, y)`

Sets it: where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Across. |
| `y` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Down. |

#### `self:spit_from_right()`

Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

**Gives** x: number, y: number.

#### `self:set_spit_from_right(x, y)`

Sets it: where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Across. |
| `y` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Down. |

#### `self:sweat_from()`

Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

**Gives** x: number, y: number.

#### `self:set_sweat_from(x, y)`

Sets it: where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Across. |
| `y` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Down. |

#### `self:puff_at()`

Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

**Gives** x: number, y: number.

#### `self:set_puff_at(x, y)`

Sets it: where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Across. |
| `y` | number | Where its spit leaves it when it looks left, where when it looks right, where its sweat falls from, and where its puffs of smoke are left, each from its place. Down. |

#### `self:sweat_left()`

The speed its sweat is thrown with, as it faces left and as it faces right.

**Gives** x: number, y: number.

#### `self:set_sweat_left(x, y)`

Sets it: the speed its sweat is thrown with, as it faces left and as it faces right.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed its sweat is thrown with, as it faces left and as it faces right. Across. |
| `y` | number | The speed its sweat is thrown with, as it faces left and as it faces right. Down. |

#### `self:sweat_right()`

The speed its sweat is thrown with, as it faces left and as it faces right.

**Gives** x: number, y: number.

#### `self:set_sweat_right(x, y)`

Sets it: the speed its sweat is thrown with, as it faces left and as it faces right.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed its sweat is thrown with, as it faces left and as it faces right. Across. |
| `y` | number | The speed its sweat is thrown with, as it faces left and as it faces right. Down. |

#### `self:smoke()`

Where about it the smoke of its end is scattered.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_smoke(smoke)`

Sets it: where about it the smoke of its end is scattered.

| Given | Written as | What it is |
| --- | --- | --- |
| `smoke` | something of the game's own, to keep and to give back | Where about it the smoke of its end is scattered. |

### eye_door_eye: what your code may give

#### `destroyed_fact(self)`

The fact recorded once it is destroyed; it is placed only while that is not recorded.

**Gives** text.

#### `is_destroyed(self)`

Whether it has been destroyed.

**Gives** boolean.

#### `side(self)`

The way it faces, as its timelines that differ by it name it.

**Gives** text.

#### `take_strike(self)`

Takes the shot it has yet to take, while it takes shots: a missile counts a hit and a super missile every hit it needs, and any other shot only makes the dud's sound.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: its closed eye, in the growth about its door, facing out of the door as it starts.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `on_timeline_done(self)`

Decides what it does next, each time what it was doing has played out.

#### `watch(self)`

It watches Samus, unless she is right in front of it, when it keeps its lid down.

#### `begin(self, doing, timeline)`

Starts it on something, with the timeline of that from its start even where that is the one playing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "closed", "opening", "watching", "blinking", "flinching", "destroyed" | What it does from now on. |
| `timeline` | text | The timeline that plays it, whose cue "done" ends it. |

#### `leave_smoke(self)`

Leaves a puff of smoke somewhere about it: where the number last drawn puts it. Another number is then drawn, if the smoke was made.

#### `leave_puff(self)`

Leaves the puff of its destruction on its middle. A number is drawn for it too, if it was made, as for any smoke of its.

#### `leave(self, effect, at_x, at_y)`

Leaves smoke of its: behind everything that stands in the room, where the cartridge draws the eye door's smoke. The smoke holds one of the room's places for what its enemies launch, as the cartridge's is one of its enemies' shots, and with none free it is not made. Returns whether it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the timeline the smoke plays; empty for none, which is not made. |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

**Gives** boolean: true where the room had a place for it.

#### `is_samus_within(self, blocks_x, blocks_y)`

Whether Samus is within so many blocks of it, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `blocks_x` | whole number | The most blocks there may be between her block and its own, across (X) and down (Y), either way. Across. |
| `blocks_y` | whole number | The most blocks there may be between her block and its own, across (X) and down (Y), either way. Down. |

**Gives** boolean: true while she is that near.

#### `step_growth(self)`

The growth around its door pulses while Samus is anywhere near, a beat at a time. It goes the moment the eye is destroyed. Each beat, and its first, is chosen on the update after the last ended, and shows from then.
