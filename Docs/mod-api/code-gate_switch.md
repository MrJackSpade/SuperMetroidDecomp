# What the game offers mods' code: gate_switch

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## gate_switch

The switch of a downward gate, which the gate lays beside itself (lays): a barrier that never opens and tells its gate each time the right shot lands. What sets it off, and the sound of a shot it turns away, are its data's to say for each colour, and for each side where they differ (colours).

It has all a [barrier](code-barrier.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### gate_switch: what you can call

#### `self:colour()`

Its colour.

**Gives** one of "blue", "red", "green", "yellow".

#### `self:set_colour(colour)`

Sets it: its colour.

| Given | Written as | What it is |
| --- | --- | --- |
| `colour` | one of "blue", "red", "green", "yellow" | Its colour. |

#### `self:side()`

The side of its gate it is on.

**Gives** one of "left", "right".

#### `self:set_side(side)`

Sets it: the side of its gate it is on.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side of its gate it is on. |

#### `self:colour_name()`

The colour's name in its data.

**Gives** text.

#### `self:shown_at_rest(content)`

What it shows as its room is entered: its colour's look, turned to its side of the gate.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

### gate_switch: what your code may give

#### `colour(self)`

Its colour.

**Gives** one of "blue", "red", "green", "yellow".

#### `side(self)`

The side of its gate it is on.

**Gives** one of "left", "right".

#### `colour_name(self)`

The colour's name in its data.

**Gives** text.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: its colour's look, turned to its side of the gate.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.
