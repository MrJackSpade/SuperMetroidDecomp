# What the game offers mods' code: cacatac

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## cacatac

A Cacatac: a cactus that shuffles back and forth along a floor or a ceiling and, now and then by chance, stops to throw its spikes out in five directions.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### cacatac: what you can call

#### `self:on_ceiling()`

Whether it hangs from a ceiling.

**Gives** boolean.

#### `self:set_on_ceiling(on_ceiling)`

Sets it: whether it hangs from a ceiling.

| Given | Written as | What it is |
| --- | --- | --- |
| `on_ceiling` | boolean | Whether it hangs from a ceiling. |

#### `self:starts_stopped()`

Whether it starts stopped, and stays so until an attack sets it shuffling.

**Gives** boolean.

#### `self:set_starts_stopped(starts_stopped)`

Sets it: whether it starts stopped, and stays so until an attack sets it shuffling.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_stopped` | boolean | Whether it starts stopped, and stays so until an attack sets it shuffling. |

#### `self:travel_distance()`

How far to each side of where it starts it shuffles, in pixels.

**Gives** whole number.

#### `self:set_travel_distance(travel_distance)`

Sets it: how far to each side of where it starts it shuffles, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `travel_distance` | whole number | How far to each side of where it starts it shuffles, in pixels. |

#### `self:speed()`

How far it shuffles each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it shuffles each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it shuffles each update, as a number of pixels. |

#### `self:stopped()`

Whether it stands still: throwing its spikes, or from the start until its first attack is over.

**Gives** boolean.

#### `self:set_stopped(stopped)`

Sets it: whether it stands still: throwing its spikes, or from the start until its first attack is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `stopped` | boolean | Whether it stands still: throwing its spikes, or from the start until its first attack is over. |

#### `self:left()`

Where across the room it turns back going left, in pixels: past it.

**Gives** whole number.

#### `self:set_left(left)`

Sets it: where across the room it turns back going left, in pixels: past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | Where across the room it turns back going left, in pixels: past it. |

#### `self:right()`

Where across the room it turns back going right, in pixels: on reaching it.

**Gives** whole number.

#### `self:set_right(right)`

Sets it: where across the room it turns back going right, in pixels: on reaching it.

| Given | Written as | What it is |
| --- | --- | --- |
| `right` | whole number | Where across the room it turns back going right, in pixels: on reaching it. |

### cacatac: what your code may give

#### `on_ceiling(self)`

Whether it hangs from a ceiling.

**Gives** boolean.

#### `starts_stopped(self)`

Whether it starts stopped, and stays so until an attack sets it shuffling.

**Gives** boolean.

#### `travel_distance(self)`

How far to each side of where it starts it shuffles, in pixels.

**Gives** whole number.

#### `speed(self)`

How far it shuffles each update, as a number of pixels.

**Gives** number.
