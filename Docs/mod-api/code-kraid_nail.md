# What the game offers mods' code: kraid_nail

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kraid_nail

One of the two nails Kraid flicks off. It sets off a while after it is placed, even while Kraid is still rising, and again a while after Kraid has grown to its full height. It drifts across the room on a slant, turning back from the walls, the floor and ceiling, and Kraid's own body. As likely as not one starts from the far left instead, waiting there unseen until the top spike has passed. It can be shot down, and breaks on Samus when it hits her; another follows.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kraid_nail: what you can call

#### `self:first_launch_delay()`

How many updates after Kraid has grown it sets off again.

**Gives** whole number.

#### `self:set_first_launch_delay(first_launch_delay)`

Sets it: how many updates after Kraid has grown it sets off again.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_launch_delay` | whole number | How many updates after Kraid has grown it sets off again. |

#### `self:far_left_start()`

Where one that starts from the far left waits, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_far_left_start(x, y)`

Sets it: where one that starts from the far left waits, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where one that starts from the far left waits, in the room's pixels. Across. |
| `y` | whole number | Where one that starts from the far left waits, in the room's pixels. Down. |

#### `self:started_far_left()`

Whether it started from the far left this time.

**Gives** boolean.

#### `self:set_started_far_left(started_far_left)`

Sets it: whether it started from the far left this time.

| Given | Written as | What it is |
| --- | --- | --- |
| `started_far_left` | boolean | Whether it started from the far left this time. |

#### `self:flight()`

The speed it flies at.

**Gives** x: number, y: number.

#### `self:set_flight(x, y)`

Sets it: the speed it flies at.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it flies at. Across. |
| `y` | number | The speed it flies at. Down. |

#### `self:take_kraids_colours(colours)`

Shows it in the colours of Kraid's parts at once, in place of those it showed before. A change is worked out for it by the picture it shows, so while it shows none it is shown none.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back | The change of colours Kraid's parts are in; nothing is done where it is the one last shown. |

#### `self:launch(kraid)`

Sets it off: leftward, and up or down, whichever its fellow is not going.

| Given | Written as | What it is |
| --- | --- | --- |
| `kraid` | kraid | Its Kraid, beside whose body it sets off unless it starts from the far left. |

#### `self:ledge_left(relative_y)`

The left edge of Kraid's body that turns it back, from Kraid's place, at a height from Kraid's place.

| Given | Written as | What it is |
| --- | --- | --- |
| `relative_y` | whole number | How far below Kraid's place the nail is, in pixels; above, where less than nothing. |

**Gives** whole number: how far across from Kraid's place the edge is, in pixels.

#### `self:set_away(away)`

Puts it out of play, unseen and untouchable, or brings it back.

| Given | Written as | What it is |
| --- | --- | --- |
| `away` | boolean | Whether it is out of play from now on. |

#### `self:ledges()`

The left edge of Kraid's body, from his place, that turns it back at heights below each "Top" from his place, in pixels: the first that holds is taken.

**Gives** table, a list of table of `top`, `left`.

#### `self:kraid()`

The Kraid it belongs to; null until its first turn finds him.

**Gives** kraid or nil.

#### `self:set_kraid(kraid?)`

Sets it: the Kraid it belongs to; null until its first turn finds him.

| Given | Written as | What it is |
| --- | --- | --- |
| `kraid` | kraid; may be left out | The Kraid it belongs to; null until its first turn finds him. |

#### `self:phase()`

What it is doing.

**Gives** one of "wait_before_launch", "launch", "wait_for_spike", "fly".

#### `self:set_phase(phase)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `phase` | one of "wait_before_launch", "launch", "wait_for_spike", "fly" | What it is doing. |

#### `self:wait()`

How many more updates it waits before it sets off.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: how many more updates it waits before it sets off.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | How many more updates it waits before it sets off. |

#### `self:away()`

Whether it is out of play, waiting unseen at the far left.

**Gives** boolean.

#### `self:set_away(away)`

Sets it: whether it is out of play, waiting unseen at the far left.

| Given | Written as | What it is |
| --- | --- | --- |
| `away` | boolean | Whether it is out of play, waiting unseen at the far left. |

#### `self:kraid_had_grown()`

Whether it has taken note that Kraid stands at his full height, as one made after he has grown has from the start.

**Gives** boolean.

#### `self:set_kraid_had_grown(kraid_had_grown)`

Sets it: whether it has taken note that Kraid stands at his full height, as one made after he has grown has from the start.

| Given | Written as | What it is |
| --- | --- | --- |
| `kraid_had_grown` | boolean | Whether it has taken note that Kraid stands at his full height, as one made after he has grown has from the start. |

#### `self:colours()`

The colours of Kraid's parts last shown on it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_colours(colours?)`

Sets it: the colours of Kraid's parts last shown on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back; may be left out | The colours of Kraid's parts last shown on it. |

#### `self:killed_by_her_body()`

Whether the hit that killed it was a blow of Samus's own body, which has its death run twice.

**Gives** boolean.

#### `self:set_killed_by_her_body(killed_by_her_body)`

Sets it: whether the hit that killed it was a blow of Samus's own body, which has its death run twice.

| Given | Written as | What it is |
| --- | --- | --- |
| `killed_by_her_body` | boolean | Whether the hit that killed it was a blow of Samus's own body, which has its death run twice. |

### kraid_nail: what your code may give

#### `first_launch_delay(self)`

How many updates after Kraid has grown it sets off again.

**Gives** whole number.

#### `far_left_start(self)`

Where one that starts from the far left waits, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `started_far_left(self)`

Whether it started from the far left this time.

**Gives** boolean.

#### `flight(self)`

The speed it flies at.

**Gives** x: number, y: number.

#### `take_kraids_colours(self, colours)`

Shows it in the colours of Kraid's parts at once, in place of those it showed before. A change is worked out for it by the picture it shows, so while it shows none it is shown none.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back | The change of colours Kraid's parts are in; nothing is done where it is the one last shown. |

#### `launch(self, kraid)`

Sets it off: leftward, and up or down, whichever its fellow is not going.

| Given | Written as | What it is |
| --- | --- | --- |
| `kraid` | kraid | Its Kraid, beside whose body it sets off unless it starts from the far left. |

#### `ledge_left(self, relative_y)`

The left edge of Kraid's body that turns it back, from Kraid's place, at a height from Kraid's place.

| Given | Written as | What it is |
| --- | --- | --- |
| `relative_y` | whole number | How far below Kraid's place the nail is, in pixels; above, where less than nothing. |

**Gives** whole number: how far across from Kraid's place the edge is, in pixels.

#### `set_away(self, away)`

Puts it out of play, unseen and untouchable, or brings it back.

| Given | Written as | What it is |
| --- | --- | --- |
| `away` | boolean | Whether it is out of play from now on. |
