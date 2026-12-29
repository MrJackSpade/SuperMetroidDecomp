# What the game offers mods' code: swooper

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## swooper

A swooper with a tail of flame: it perches until Samus comes within reach across and chance lets it go, then swoops down at her in an arc, and climbs back up until it meets the ceiling. The Geruta and the Holtz are both this scene with their own data files. Its flames are a thing of the room in their own right, placed after it (swooper flames): it only says which flames it shows and how far below it they lie.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### swooper: what you can call

#### `self:flames_shown()`

The timeline of the flames it shows now, by name; null while it shows none, as while it idles.

**Gives** text or nil.

#### `self:flames_below()`

How far below it its flames lie, in pixels.

**Gives** whole number.

#### `self:set_flames_below(flames_below)`

Sets it: how far below it its flames lie, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `flames_below` | whole number | How far below it its flames lie, in pixels. |

#### `self:begin_climb()`

Starts the climb back to the perch.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:finished()`

Whether a timeline has given the cue "finished" that nothing has yet acted on.

**Gives** boolean.

#### `self:set_finished(finished)`

Sets it: whether a timeline has given the cue "finished" that nothing has yet acted on.

| Given | Written as | What it is |
| --- | --- | --- |
| `finished` | boolean | Whether a timeline has given the cue "finished" that nothing has yet acted on. |

#### `self:flames()`

The timeline of the flames its cues last asked for, "flames_down" or "flames_up"; null once they are put out.

**Gives** text or nil.

#### `self:set_flames(flames?)`

Sets it: the timeline of the flames its cues last asked for, "flames_down" or "flames_up"; null once they are put out.

| Given | Written as | What it is |
| --- | --- | --- |
| `flames` | text; may be left out | The timeline of the flames its cues last asked for, "flames_down" or "flames_up"; null once they are put out. |

#### `self:drawn()`

The number it drew on this update, as it draws one every update, whatever it is doing.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drawn(drawn)`

Sets it: the number it drew on this update, as it draws one every update, whatever it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `drawn` | something of the game's own, to keep and to give back | The number it drew on this update, as it draws one every update, whatever it is doing. |

### swooper: what your code may give

#### `flames_shown(self)`

The timeline of the flames it shows now, by name; null while it shows none, as while it idles.

**Gives** text or nil.

#### `flames_below(self)`

How far below it its flames lie, in pixels.

**Gives** whole number.

#### `begin_climb(self)`

Starts the climb back to the perch.
