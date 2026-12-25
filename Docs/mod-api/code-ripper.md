# What the game offers mods' code: ripper

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ripper

A Ripper: it flies straight across at a steady speed and turns back at walls. The plain Ripper, the Jet Ripper and the Grapple Ripper are all this scene with their own data files. One placed with patrol bounds turns back at them too, and one whose data says so can be latched onto by the grapple beam, which holds it still and flashing.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ripper: what you can call

#### `self:speed()`

How far it flies each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it flies each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it flies each update, as a number of pixels. |

#### `self:patrol_left()`

The column left of which it turns back; with patrol right both zero, it has no bounds.

**Gives** whole number.

#### `self:set_patrol_left(patrol_left)`

Sets it: the column left of which it turns back; with patrol right both zero, it has no bounds.

| Given | Written as | What it is |
| --- | --- | --- |
| `patrol_left` | whole number | The column left of which it turns back; with patrol right both zero, it has no bounds. |

#### `self:patrol_right()`

The column at or right of which it turns back.

**Gives** whole number.

#### `self:set_patrol_right(patrol_right)`

Sets it: the column at or right of which it turns back.

| Given | Written as | What it is |
| --- | --- | --- |
| `patrol_right` | whole number | The column at or right of which it turns back. |

#### `self:can_be_latched()`

Whether the grapple beam can take hold of it now: while it is alive, for a kind whose data says it can be held.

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

#### `self:show_heading()`

Shows the timeline of the way it is flying.

#### `self:latched_field()`

Whether the grapple's line holds it.

**Gives** boolean.

#### `self:set_latched_field(latched_field)`

Sets it: whether the grapple's line holds it.

| Given | Written as | What it is |
| --- | --- | --- |
| `latched_field` | boolean | Whether the grapple's line holds it. |

#### `self:before_frozen()`

Where its flight was when a frozen picture took its place; none while it shows its flight.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_before_frozen(before_frozen?)`

Sets it: where its flight was when a frozen picture took its place; none while it shows its flight.

| Given | Written as | What it is |
| --- | --- | --- |
| `before_frozen` | something of the game's own, to keep and to give back; may be left out | Where its flight was when a frozen picture took its place; none while it shows its flight. |

### ripper: what your code may give

#### `speed(self)`

How far it flies each update, as a number of pixels.

**Gives** number.

#### `patrol_left(self)`

The column left of which it turns back; with patrol right both zero, it has no bounds.

**Gives** whole number.

#### `patrol_right(self)`

The column at or right of which it turns back.

**Gives** whole number.

#### `can_be_latched(self)`

Whether the grapple beam can take hold of it now: while it is alive, for a kind whose data says it can be held.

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

#### `show_heading(self)`

Shows the timeline of the way it is flying.
