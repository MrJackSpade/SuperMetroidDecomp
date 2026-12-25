# What the game offers mods' code: growing_shutter

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## growing_shutter

A shutter that grows out of the wall, a section at a time, until it is four sections long. It waits for a set time or for Samus to come near, and then grows up or down. It is solid, and one growing upward lifts Samus when she stands on it; it pushes no one out of its way, up or down.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### growing_shutter: what you can call

#### `self:wait_updates()`

How many updates pass before it grows; zero when it waits for Samus instead.

**Gives** whole number.

#### `self:set_wait_updates(wait_updates)`

Sets it: how many updates pass before it grows; zero when it waits for Samus instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait_updates` | whole number | How many updates pass before it grows; zero when it waits for Samus instead. |

#### `self:waits_for_samus_within()`

How near Samus must come, in pixels across, for one that waits for her.

**Gives** whole number.

#### `self:set_waits_for_samus_within(waits_for_samus_within)`

Sets it: how near Samus must come, in pixels across, for one that waits for her.

| Given | Written as | What it is |
| --- | --- | --- |
| `waits_for_samus_within` | whole number | How near Samus must come, in pixels across, for one that waits for her. |

#### `self:grows_up()`

Whether it grows upward, not downward.

**Gives** boolean.

#### `self:set_grows_up(grows_up)`

Sets it: whether it grows upward, not downward.

| Given | Written as | What it is |
| --- | --- | --- |
| `grows_up` | boolean | Whether it grows upward, not downward. |

#### `self:growth_speed()`

How fast it grows, in pixels an update.

**Gives** number.

#### `self:set_growth_speed(growth_speed)`

Sets it: how fast it grows, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `growth_speed` | number | How fast it grows, in pixels an update. |

#### `self:show_section()`

Shows as much of it as has grown, the middle of its picture, and makes it as tall as that.

#### `self:growing()`

Whether it has been set off; it stays so once it is full grown.

**Gives** boolean.

#### `self:set_growing(growing)`

Sets it: whether it has been set off; it stays so once it is full grown.

| Given | Written as | What it is |
| --- | --- | --- |
| `growing` | boolean | Whether it has been set off; it stays so once it is full grown. |

#### `self:timer()`

For one that waits a set time: the updates left before it grows.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: for one that waits a set time: the updates left before it grows.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | For one that waits a set time: the updates left before it grows. |

#### `self:home()`

The height in the room it was placed at, in pixels, which how far each section comes out is measured from.

**Gives** whole number.

#### `self:set_home(home)`

Sets it: the height in the room it was placed at, in pixels, which how far each section comes out is measured from.

| Given | Written as | What it is |
| --- | --- | --- |
| `home` | whole number | The height in the room it was placed at, in pixels, which how far each section comes out is measured from. |

#### `self:section()`

The section coming out, counted from nought; as many as there are once it is full grown.

**Gives** whole number.

#### `self:set_section(section)`

Sets it: the section coming out, counted from nought; as many as there are once it is full grown.

| Given | Written as | What it is |
| --- | --- | --- |
| `section` | whole number | The section coming out, counted from nought; as many as there are once it is full grown. |

### growing_shutter: what your code may give

#### `wait_updates(self)`

How many updates pass before it grows; zero when it waits for Samus instead.

**Gives** whole number.

#### `waits_for_samus_within(self)`

How near Samus must come, in pixels across, for one that waits for her.

**Gives** whole number.

#### `grows_up(self)`

Whether it grows upward, not downward.

**Gives** boolean.

#### `growth_speed(self)`

How fast it grows, in pixels an update.

**Gives** number.

#### `show_section(self)`

Shows as much of it as has grown, the middle of its picture, and makes it as tall as that.
