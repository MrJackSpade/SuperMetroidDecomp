# What the game offers mods' code: steam_vent

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## steam_vent

A steam vent: a hazard whose timeline puffs a jet of steam one way and rests. It is the one owner of whether it jets now and which way (jetting, way), which its steam in depth draws by (steam jet) and a look that draws in its place is handed (seen steam vent, #5311). Whether it jets is its timeline's to say: a step that is its jet (bursting, lengthening, full) has the cue "jet" after the cue of what it covers. The way it points is its scene's to say (points), one for each way.

It has all a [hazard](code-hazard.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### steam_vent: what you can call

#### `self:points()`

The way its jet points: a step of one left, right, up or down.

**Gives** x: whole number, y: whole number.

#### `self:set_points(x, y)`

Sets it: the way its jet points: a step of one left, right, up or down.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The way its jet points: a step of one left, right, up or down. Across. |
| `y` | whole number | The way its jet points: a step of one left, right, up or down. Down. |

#### `self:shown_name()`

The name of the picture it shows now, without its folder or kind; empty while it shows none.

**Gives** text.

#### `self:jetting()`

Whether it jets now: its timeline shows its jet, bursting, lengthening or full.

**Gives** boolean.

#### `self:way()`

The way its jet points, a step of one across or down; none while it shows no picture.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:seen_vent()`

What a look sees of it, once asked.

**Gives** seen_steam_vent or nil.

#### `self:set_seen_vent(seen_vent?)`

Sets it: what a look sees of it, once asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `seen_vent` | seen_steam_vent; may be left out | What a look sees of it, once asked. |

#### `self:on_jet()`

Whether the step its timeline has come to is its jet, as the step's cues said.

**Gives** boolean.

#### `self:set_on_jet(on_jet)`

Sets it: whether the step its timeline has come to is its jet, as the step's cues said.

| Given | Written as | What it is |
| --- | --- | --- |
| `on_jet` | boolean | Whether the step its timeline has come to is its jet, as the step's cues said. |

### steam_vent: what your code may give

#### `points(self)`

The way its jet points: a step of one left, right, up or down.

**Gives** x: whole number, y: whole number.

#### `shown_name(self)`

The name of the picture it shows now, without its folder or kind; empty while it shows none.

**Gives** text.

#### `jetting(self)`

Whether it jets now: its timeline shows its jet, bursting, lengthening or full.

**Gives** boolean.

#### `way(self)`

The way its jet points, a step of one across or down; none while it shows no picture.

**Gives** something of the game's own, to keep and to give back or nil.
