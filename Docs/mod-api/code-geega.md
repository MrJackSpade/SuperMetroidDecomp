# What the game offers mods' code: geega

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## geega

A Geega: a pipe bug that flies out sideways. When Samus is in front of its pipe it waits a moment and flies out at her; as it nears her it dips and climbs back in one swoop, and flies on. Out of view, it is back in its pipe.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### geega: what you can call

#### `self:speed()`

How far it flies each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it flies each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it flies each update, as a number of pixels. |

#### `self:flying()`

The name of its flying timeline for the way it faces.

**Gives** text.

#### `self:gone_back_to_pipe()`

Puts it back in its pipe if its middle has left the enemies' view, and returns whether it did.

**Gives** boolean: true where it was put back.

#### `self:curve()`

The curve its swoop falls and climbs by, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the curve its swoop falls and climbs by, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The curve its swoop falls and climbs by, read as it enters its room; null until then. |

#### `self:doing()`

What it is doing.

**Gives** one of "waiting_for_samus", "about_to_fly", "flying", "flying_on", "dipping", "climbing".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "waiting_for_samus", "about_to_fly", "flying", "flying_on", "dipping", "climbing" | What it is doing. |

#### `self:pipe()`

Where it was placed, on whole pixels: its place in its pipe.

**Gives** x: number, y: number.

#### `self:set_pipe(x, y)`

Sets it: where it was placed, on whole pixels: its place in its pipe.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels: its place in its pipe. Across. |
| `y` | number | Where it was placed, on whole pixels: its place in its pipe. Down. |

#### `self:delay()`

The updates left before it flies out, once it is seen.

**Gives** whole number of updates left.

#### `self:set_delay(delay)`

Sets it: the updates left before it flies out, once it is seen.

| Given | Written as | What it is |
| --- | --- | --- |
| `delay` | whole number of updates left | The updates left before it flies out, once it is seen. |

#### `self:place()`

Where on its curve its swoop is, in 256ths of a mark: the speed there is how far down or up it moves.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on its curve its swoop is, in 256ths of a mark: the speed there is how far down or up it moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on its curve its swoop is, in 256ths of a mark: the speed there is how far down or up it moves. |

### geega: what your code may give

#### `speed(self)`

How far it flies each update, as a number of pixels.

**Gives** number.

#### `flying(self)`

The name of its flying timeline for the way it faces.

**Gives** text.

#### `gone_back_to_pipe(self)`

Puts it back in its pipe if its middle has left the enemies' view, and returns whether it did.

**Gives** boolean: true where it was put back.
