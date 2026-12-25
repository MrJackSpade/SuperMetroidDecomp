# What the game offers mods' code: rio

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## rio

A Rio: it hovers until Samus comes within reach across, then swoops down at her in an arc. If the swoop bottoms out above her it drifts on toward her until it is level with her. Then, or on meeting anything solid, it climbs back up until it meets the ceiling, and settles again.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### rio: what you can call

#### `self:doing()`

What it is doing.

**Gives** one of "waiting", "swooping", "drifting", "climbing", "landing".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting", "swooping", "drifting", "climbing", "landing" | What it is doing. |

#### `self:saved_across()`

The speed across it swooped with, kept while it drifts and taken back as it climbs.

**Gives** number.

#### `self:set_saved_across(saved_across)`

Sets it: the speed across it swooped with, kept while it drifts and taken back as it climbs.

| Given | Written as | What it is |
| --- | --- | --- |
| `saved_across` | number | The speed across it swooped with, kept while it drifts and taken back as it climbs. |

#### `self:finished()`

Whether a timeline has given the cue "finished" that nothing has yet acted on.

**Gives** boolean.

#### `self:set_finished(finished)`

Sets it: whether a timeline has given the cue "finished" that nothing has yet acted on.

| Given | Written as | What it is |
| --- | --- | --- |
| `finished` | boolean | Whether a timeline has given the cue "finished" that nothing has yet acted on. |
