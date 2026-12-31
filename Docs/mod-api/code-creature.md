# What the game offers mods' code: creature

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## creature

A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### creature: what you can call

#### `self:move_across(distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `self:velocity()`

The speed it is moving at, an update.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: the speed it is moving at, an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The speed it is moving at, an update. Across. |
| `y` | number | The speed it is moving at, an update. Down. |

#### `self:facing()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |

#### `self:moving_body()`

Its body collider, by which it is moved among the room's blocks.

**Gives** text, the name of the part.

#### `self:timelines()`

The timelines its data names.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines its data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines its data names. |

#### `self:playing()`

The name of the timeline it is showing.

**Gives** text.

#### `self:set_playing(playing)`

Sets it: the name of the timeline it is showing.

| Given | Written as | What it is |
| --- | --- | --- |
| `playing` | text | The name of the timeline it is showing. |

#### `self:behave()`

This creature's own behaviour for one update.

#### `self:on_cue(cue)`

Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `self:takes_any_cue()`

Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as a mod's object's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.

**Gives** boolean.

#### `self:play(name, restart?)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean; may be left out | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `self:holds_timeline()`

Whether its timeline is held where it is rather than moving on each update, as an enemy's may be.

**Gives** boolean.

#### `self:set_holds_timeline(holds_timeline)`

Sets it: whether its timeline is held where it is rather than moving on each update, as an enemy's may be.

| Given | Written as | What it is |
| --- | --- | --- |
| `holds_timeline` | boolean | Whether its timeline is held where it is rather than moving on each update, as an enemy's may be. |

#### `self:end_timeline_step()`

Ends the step of its timeline it is on, whatever time the step had left (end step): what it shows stays, and its timeline's next update is the first of what follows.

#### `self:play_after_step(name)`

Shows the timeline named `name` from its start once the step showing has had its time: the picture showing stays out its updates, none of the cues left of the timeline it leaves come, and the new timeline's first cues come as its first step begins. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline's name in its data. |

#### `self:play_after_holding(name, updates)`

Shows the timeline named `name` from its start once the picture showing has been held `updates` more updates, whatever time its step had left: none of the cues left of the timeline it leaves come. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline's name in its data. |
| `updates` | whole number | How many updates the picture showing is held for. |

#### `self:move_across_by(distance, slopes?)`

Moves it across by `distance`, leftward when less than nothing, and says what stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle"; may be left out | How it meets sloped ground. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `self:move_down_by(distance, slopes?)`

Moves it down by `distance`, upward when less than nothing, and says what stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle"; may be left out | How it meets sloped ground. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `self:is_on_ground()`

Whether it stands on the room's blocks.

**Gives** boolean.

#### `self:step_animation()`

Moves its timeline on by one update and acts on the cues it reaches.

### creature: what your code may give

#### `move_across(self, distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `move_down(self, distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean: whether the room's blocks stopped it short.

#### `velocity(self)`

The speed it is moving at, an update.

**Gives** x: number, y: number.

#### `facing(self)`

The way it faces.

**Gives** one of "left", "right".

#### `moving_body(self)`

Its body collider, by which it is moved among the room's blocks.

**Gives** text, the name of the part.

#### `timelines(self)`

The timelines its data names.

**Gives** something of the game's own, to keep and to give back.

#### `playing(self)`

The name of the timeline it is showing.

**Gives** text.

#### `behave(self)`

This creature's own behaviour for one update.

#### `on_cue(self, cue)`

Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `takes_any_cue(self)`

Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as a mod's object's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.

**Gives** boolean.

#### `play(self, name, restart)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `holds_timeline(self)`

Whether its timeline is held where it is rather than moving on each update, as an enemy's may be.

**Gives** boolean.

#### `end_timeline_step(self)`

Ends the step of its timeline it is on, whatever time the step had left (end step): what it shows stays, and its timeline's next update is the first of what follows.

#### `play_after_step(self, name)`

Shows the timeline named `name` from its start once the step showing has had its time: the picture showing stays out its updates, none of the cues left of the timeline it leaves come, and the new timeline's first cues come as its first step begins. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline's name in its data. |

#### `play_after_holding(self, name, updates)`

Shows the timeline named `name` from its start once the picture showing has been held `updates` more updates, whatever time its step had left: none of the cues left of the timeline it leaves come. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline's name in its data. |
| `updates` | whole number | How many updates the picture showing is held for. |

#### `move_across_by(self, distance, slopes)`

Moves it across by `distance`, leftward when less than nothing, and says what stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle" | How it meets sloped ground. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `move_down_by(self, distance, slopes)`

Moves it down by `distance`, upward when less than nothing, and says what stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |
| `slopes` | one of "climb", "wall", "ignore", "climb_under_middle", "ignore_middle_held", "wall_middle_held", "whole_unless_middle_held", "whole", "wall_under_middle" | How it meets sloped ground. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `is_on_ground(self)`

Whether it stands on the room's blocks.

**Gives** boolean.

#### `step_animation(self)`

Moves its timeline on by one update and acts on the cues it reaches.
