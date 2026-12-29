# What the game offers mods' code: armed_station

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## armed_station

A station Samus runs against, with an arm on either side of it: a map station, an energy station or a missile station. The one on the side she uses reaches out to her cannon as the station works, and draws in again.

It has all a [station](code-station.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### armed_station: what you can call

#### `self:arm_timeline()`

The data file of the timeline of the arm that reaches out, drawn as the left one.

**Gives** text.

#### `self:set_arm_timeline(arm_timeline)`

Sets it: the data file of the timeline of the arm that reaches out, drawn as the left one.

| Given | Written as | What it is |
| --- | --- | --- |
| `arm_timeline` | text | The data file of the timeline of the arm that reaches out, drawn as the left one. |

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: at rest, with both its arms drawn in.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:arm_on(side)`

The arm on a side of the station.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side of the station, not the way Samus faces. |

**Gives** something of the game's own, to keep and to give back: the arm's visual.

#### `self:reach_out_as_work_begins()`

Has the arm on the side Samus stands against begin its timeline and play its first update, where the station has begun to work since this was last asked.

#### `self:play_arm()`

Plays one update of the arm that is reaching out, if either is; one whose timeline is over is at rest again.

#### `self:reach()`

What arm timeline says, read as it enters its room; null before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_reach(reach?)`

Sets it: what arm timeline says, read as it enters its room; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | something of the game's own, to keep and to give back; may be left out | What arm timeline says, read as it enters its room; null before. |

#### `self:reaching()`

The arm that is reaching out and what plays its timeline; null while neither is.

**Gives** arm: something of the game's own, to keep and to give back or nil, played: something of the game's own, to keep and to give back or nil.

#### `self:set_reaching(arm?, played?)`

Sets it: the arm that is reaching out and what plays its timeline; null while neither is.

| Given | Written as | What it is |
| --- | --- | --- |
| `arm` | something of the game's own, to keep and to give back; may be left out | The arm that is reaching out and what plays its timeline; null while neither is. |
| `played` | something of the game's own, to keep and to give back; may be left out | The arm that is reaching out and what plays its timeline; null while neither is. |

#### `self:was_at_work()`

Whether the station was at work when last looked at, so that an arm reaches out once for each work it begins.

**Gives** boolean.

#### `self:set_was_at_work(was_at_work)`

Sets it: whether the station was at work when last looked at, so that an arm reaches out once for each work it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_at_work` | boolean | Whether the station was at work when last looked at, so that an arm reaches out once for each work it begins. |

### armed_station: what your code may give

#### `arm_timeline(self)`

The data file of the timeline of the arm that reaches out, drawn as the left one.

**Gives** text.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: at rest, with both its arms drawn in.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `arm_on(self, side)`

The arm on a side of the station.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side of the station, not the way Samus faces. |

**Gives** something of the game's own, to keep and to give back: the arm's visual.

#### `reach_out_as_work_begins(self)`

Has the arm on the side Samus stands against begin its timeline and play its first update, where the station has begun to work since this was last asked.

#### `play_arm(self)`

Plays one update of the arm that is reaching out, if either is; one whose timeline is over is at rest again.
