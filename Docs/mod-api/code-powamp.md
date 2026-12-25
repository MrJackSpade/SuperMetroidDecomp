# What the game offers mods' code: powamp

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## powamp

A Powamp: a little creature under a balloon. It rests, puffs its balloon up, drifts up a way, wobbling, lets the air out and sinks back. The grapple beam can latch onto it, and while it is held it climbs further and stays up. When it dies its balloon swells and it bursts into eight spikes.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### powamp: what you can call

#### `self:grapple_travel_distance()`

How far above where it rests it climbs while the grapple beam holds it, in pixels.

**Gives** whole number.

#### `self:set_grapple_travel_distance(grapple_travel_distance)`

Sets it: how far above where it rests it climbs while the grapple beam holds it, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `grapple_travel_distance` | whole number | How far above where it rests it climbs while the grapple beam holds it, in pixels. |

#### `self:untouchable()`

Whether nothing can touch it: neither Samus nor her shots.

**Gives** boolean.

#### `self:set_untouchable(untouchable)`

Sets it: whether nothing can touch it: neither Samus nor her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `untouchable` | boolean | Whether nothing can touch it: neither Samus nor her shots. |

#### `self:can_be_latched()`

Whether the grapple beam can take hold of it now: while it is alive, not dying, and can be touched.

**Gives** boolean.

#### `self:latch_point()`

Where the grapple beam holds it: at its middle.

**Gives** x: number, y: number.

#### `self:latched(at_x, at_y)`

Called as the grapple beam takes hold of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room the beam's end is. Across. |
| `at_y` | number | Where in the room the beam's end is. Down. |

#### `self:unlatched()`

Called as the grapple beam lets go of it.

#### `self:sink_from(down_speed, wiggle_step, wiggle_wait)`

Has it sinking back to rest by `down_speed` an update, its balloon emptied and its wobble on `wiggle_step` with `wiggle_wait` updates of that step's wait left, as play begun where a Powamp is under way meets one sinking.

| Given | Written as | What it is |
| --- | --- | --- |
| `down_speed` | number | How fast it sinks, in pixels an update. |
| `wiggle_step` | whole number | The step of its wobble it takes next, counted from nought among those its data lists. |
| `wiggle_wait` | whole number | The updates left before it takes that step, at least 1. |

#### `self:is_dying()`

Whether a fatal hit has landed and it is on its way to bursting.

**Gives** boolean.

#### `self:rise(held)`

Climbs one update, wobbling, until it is as high as it goes or something stops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether the grapple beam holds it, which has it climb the distance it is placed with and stay up after. |

#### `self:finish_wiggle(held)`

Carries on climbing until its wobble is back in the middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether the grapple beam holds it, so that it then stays up and does not let its air out. |

#### `self:wiggle(stop_when_centred)`

Moves its wobble on when the step it is on has lasted long enough. Asked to stop when centred, it returns true once it has come to a step in the middle, and stays there.

| Given | Written as | What it is |
| --- | --- | --- |
| `stop_when_centred` | boolean | Whether it is to stop at a step in the middle; otherwise it wobbles on and false is returned. |

**Gives** boolean: true once it has come to rest in the middle.

#### `self:start_deflating()`

Starts letting the air out of its balloon.

#### `self:start_balloon(timeline, sinking, pose)`

Starts the balloon on one of its timelines, in the pose it has until the timeline says otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline, by its name among the definition's `timelines`. |
| `sinking` | boolean | Whether the balloon is empty or emptying on it, and not filling. |
| `pose` | text | How full it is at first: "deflated", "halfway" or "full". |

#### `self:show_balloon()`

Moves the balloon on by one update and puts it above the body, as high as its pose says.

#### `self:burst()`

Throws its eight spikes out, one each way, and returns the place the last of them took among the room's places for what the enemies launch, counted from none; null when the room had no place for it.

**Gives** whole number or nil: the place's number; none where the room had no place for the last of them.

#### `self:balloon_heights()`

How high its balloon stands above it on each timeline, in pixels, by the timeline's name.

**Gives** table of whole number by text.

#### `self:wiggle_field()`

The steps of its wobble, each how far across from where it rests, in pixels; gone through in order and round again.

**Gives** table, a list of whole number.

#### `self:doing()`

What it is doing.

**Gives** one of "resting", "inflating", "rising", "finishing_wiggle", "held_rising", "held_finishing_wiggle", "held_resting", "deflating", "sinking", "fatally_hit", "dying".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "resting", "inflating", "rising", "finishing_wiggle", "held_rising", "held_finishing_wiggle", "held_resting", "deflating", "sinking", "fatally_hit", "dying" | What it is doing. |

#### `self:wait()`

The updates left of its rest, its puffing up, its letting the air out, or its last moments.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left of its rest, its puffing up, its letting the air out, or its last moments.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left of its rest, its puffing up, its letting the air out, or its last moments. |

#### `self:wiggle_wait()`

The updates left before its wobble next takes a step.

**Gives** whole number of updates left.

#### `self:set_wiggle_wait(wiggle_wait)`

Sets it: the updates left before its wobble next takes a step.

| Given | Written as | What it is |
| --- | --- | --- |
| `wiggle_wait` | whole number of updates left | The updates left before its wobble next takes a step. |

#### `self:wiggle_step()`

The step of its wobble it takes next, by its place among wiggle.

**Gives** whole number.

#### `self:set_wiggle_step(wiggle_step)`

Sets it: the step of its wobble it takes next, by its place among wiggle.

| Given | Written as | What it is |
| --- | --- | --- |
| `wiggle_step` | whole number | The step of its wobble it takes next, by its place among wiggle. |

#### `self:down_speed()`

Its speed down as it drifts up or sinks, in pixels an update; less than nothing for up.

**Gives** number.

#### `self:set_down_speed(down_speed)`

Sets it: its speed down as it drifts up or sinks, in pixels an update; less than nothing for up.

| Given | Written as | What it is |
| --- | --- | --- |
| `down_speed` | number | Its speed down as it drifts up or sinks, in pixels an update; less than nothing for up. |

#### `self:rest()`

Where it was placed, on whole pixels: where it rests, and what its climb and its wobble are measured from.

**Gives** x: number, y: number.

#### `self:set_rest(x, y)`

Sets it: where it was placed, on whole pixels: where it rests, and what its climb and its wobble are measured from.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels: where it rests, and what its climb and its wobble are measured from. Across. |
| `y` | number | Where it was placed, on whole pixels: where it rests, and what its climb and its wobble are measured from. Down. |

#### `self:balloon()`

What steps its balloon's timeline; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_balloon(balloon?)`

Sets it: what steps its balloon's timeline; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `balloon` | something of the game's own, to keep and to give back; may be left out | What steps its balloon's timeline; null until it has entered its room. |

#### `self:pose()`

How full its balloon is, "deflated", "halfway" or "full", as its timeline last said or as it was started in.

**Gives** text.

#### `self:set_pose(pose)`

Sets it: how full its balloon is, "deflated", "halfway" or "full", as its timeline last said or as it was started in.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | How full its balloon is, "deflated", "halfway" or "full", as its timeline last said or as it was started in. |

#### `self:balloon_sinking()`

Whether its balloon is empty or emptying, and not filling: a fatal hit then has it swell again.

**Gives** boolean.

#### `self:set_balloon_sinking(balloon_sinking)`

Sets it: whether its balloon is empty or emptying, and not filling: a fatal hit then has it swell again.

| Given | Written as | What it is |
| --- | --- | --- |
| `balloon_sinking` | boolean | Whether its balloon is empty or emptying, and not filling: a fatal hit then has it swell again. |

#### `self:latched_field()`

Whether the grapple beam holds it.

**Gives** boolean.

#### `self:set_latched_field(latched_field)`

Sets it: whether the grapple beam holds it.

| Given | Written as | What it is |
| --- | --- | --- |
| `latched_field` | boolean | Whether the grapple beam holds it. |

#### `self:bursts_as_it_dies()`

Whether Samus's own body killed it, so that it throws its spikes as it dies and not after its balloon swells.

**Gives** boolean.

#### `self:set_bursts_as_it_dies(bursts_as_it_dies)`

Sets it: whether Samus's own body killed it, so that it throws its spikes as it dies and not after its balloon swells.

| Given | Written as | What it is |
| --- | --- | --- |
| `bursts_as_it_dies` | boolean | Whether Samus's own body killed it, so that it throws its spikes as it dies and not after its balloon swells. |

### powamp: what your code may give

#### `grapple_travel_distance(self)`

How far above where it rests it climbs while the grapple beam holds it, in pixels.

**Gives** whole number.

#### `untouchable(self)`

Whether nothing can touch it: neither Samus nor her shots.

**Gives** boolean.

#### `can_be_latched(self)`

Whether the grapple beam can take hold of it now: while it is alive, not dying, and can be touched.

**Gives** boolean.

#### `latch_point(self)`

Where the grapple beam holds it: at its middle.

**Gives** x: number, y: number.

#### `latched(self, at_x, at_y)`

Called as the grapple beam takes hold of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room the beam's end is. Across. |
| `at_y` | number | Where in the room the beam's end is. Down. |

#### `unlatched(self)`

Called as the grapple beam lets go of it.

#### `sink_from(self, down_speed, wiggle_step, wiggle_wait)`

Has it sinking back to rest by `down_speed` an update, its balloon emptied and its wobble on `wiggle_step` with `wiggle_wait` updates of that step's wait left, as play begun where a Powamp is under way meets one sinking.

| Given | Written as | What it is |
| --- | --- | --- |
| `down_speed` | number | How fast it sinks, in pixels an update. |
| `wiggle_step` | whole number | The step of its wobble it takes next, counted from nought among those its data lists. |
| `wiggle_wait` | whole number | The updates left before it takes that step, at least 1. |

#### `is_dying(self)`

Whether a fatal hit has landed and it is on its way to bursting.

**Gives** boolean.

#### `rise(self, held)`

Climbs one update, wobbling, until it is as high as it goes or something stops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether the grapple beam holds it, which has it climb the distance it is placed with and stay up after. |

#### `finish_wiggle(self, held)`

Carries on climbing until its wobble is back in the middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether the grapple beam holds it, so that it then stays up and does not let its air out. |

#### `wiggle(self, stop_when_centred)`

Moves its wobble on when the step it is on has lasted long enough. Asked to stop when centred, it returns true once it has come to a step in the middle, and stays there.

| Given | Written as | What it is |
| --- | --- | --- |
| `stop_when_centred` | boolean | Whether it is to stop at a step in the middle; otherwise it wobbles on and false is returned. |

**Gives** boolean: true once it has come to rest in the middle.

#### `start_deflating(self)`

Starts letting the air out of its balloon.

#### `start_balloon(self, timeline, sinking, pose)`

Starts the balloon on one of its timelines, in the pose it has until the timeline says otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline, by its name among the definition's `timelines`. |
| `sinking` | boolean | Whether the balloon is empty or emptying on it, and not filling. |
| `pose` | text | How full it is at first: "deflated", "halfway" or "full". |

#### `show_balloon(self)`

Moves the balloon on by one update and puts it above the body, as high as its pose says.

#### `burst(self)`

Throws its eight spikes out, one each way, and returns the place the last of them took among the room's places for what the enemies launch, counted from none; null when the room had no place for it.

**Gives** whole number or nil: the place's number; none where the room had no place for the last of them.
