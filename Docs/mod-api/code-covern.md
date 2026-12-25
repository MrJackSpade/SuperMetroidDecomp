# What the game offers mods' code: covern

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## covern

A Covern: a ghost of the Wrecked Ship. Unseen, it watches how Samus moves; when she has stood still for a while, or kept one course for a moment, it appears ahead of her, flickering in, bobs there for a time, able to hurt and be hurt, and fades away again.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### covern: what you can call

#### `self:begin_fade(fade)`

Starts its colours on the steps of `fade`.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The steps, one an update. |

#### `self:step_fade(fade)`

Shows its colours a step on along `fade`, if they are on that fade's steps and it has one left, and returns whether they changed: a fade ends on the update they do not.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The steps, which must be the very ones its colours were started on. |

**Gives** boolean: true while the fade goes on.

#### `self:watch()`

Watches Samus for one update, and appears if she has stood still, or kept one course, long enough.

#### `self:appear(samus_x, samus_y)`

Appears ahead of Samus along her course, and starts flickering in.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus_x` | whole number | Where she is, in pixels; with no course it appears right on her. Across. |
| `samus_y` | whole number | Where she is, in pixels; with no course it appears right on her. Down. |

#### `self:step_flicker()`

Moves its flicker on by one update: at the end of a step that shows it, it is shown.

#### `self:flicker()`

What it flickers by while it is coming into sight or going, as its data gives it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_flicker(flicker)`

Sets it: what it flickers by while it is coming into sight or going, as its data gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `flicker` | something of the game's own, to keep and to give back | What it flickers by while it is coming into sight or going, as its data gives it. |

#### `self:dark()`

The colours it starts in, before it first appears.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_dark(dark)`

Sets it: the colours it starts in, before it first appears.

| Given | Written as | What it is |
| --- | --- | --- |
| `dark` | something of the game's own, to keep and to give back | The colours it starts in, before it first appears. |

#### `self:brightening()`

The steps of its colours from the dark to white, one an update.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_brightening(brightening)`

Sets it: the steps of its colours from the dark to white, one an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `brightening` | table, a list of something of the game's own, to keep and to give back | The steps of its colours from the dark to white, one an update. |

#### `self:materialising()`

The steps of its colours from white to its own.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_materialising(materialising)`

Sets it: the steps of its colours from white to its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `materialising` | table, a list of something of the game's own, to keep and to give back | The steps of its colours from white to its own. |

#### `self:vanishing()`

The steps of its colours from its own to white.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_vanishing(vanishing)`

Sets it: the steps of its colours from its own to white.

| Given | Written as | What it is |
| --- | --- | --- |
| `vanishing` | table, a list of something of the game's own, to keep and to give back | The steps of its colours from its own to white. |

#### `self:doing()`

What it is doing.

**Gives** one of "away", "watching", "brightening", "materialising", "bobbing", "vanishing".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "away", "watching", "brightening", "materialising", "bobbing", "vanishing" | What it is doing. |

#### `self:wait()`

The updates it stays away for, or bobs for.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates it stays away for, or bobs for.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates it stays away for, or bobs for. |

#### `self:still()`

The updates Samus must still stand still for before it appears.

**Gives** whole number of updates left.

#### `self:set_still(still)`

Sets it: the updates Samus must still stand still for before it appears.

| Given | Written as | What it is |
| --- | --- | --- |
| `still` | whole number of updates left | The updates Samus must still stand still for before it appears. |

#### `self:steady()`

The updates she must still keep her course for before it appears.

**Gives** whole number of updates left.

#### `self:set_steady(steady)`

Sets it: the updates she must still keep her course for before it appears.

| Given | Written as | What it is |
| --- | --- | --- |
| `steady` | whole number of updates left | The updates she must still keep her course for before it appears. |

#### `self:fade()`

The steps its colours are on: its brightening, its materialising or its vanishing.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_fade(fade)`

Sets it: the steps its colours are on: its brightening, its materialising or its vanishing.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The steps its colours are on: its brightening, its materialising or its vanishing. |

#### `self:fade_step()`

The number of the next of those steps; past the last once all have shown.

**Gives** whole number.

#### `self:set_fade_step(fade_step)`

Sets it: the number of the next of those steps; past the last once all have shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_step` | whole number | The number of the next of those steps; past the last once all have shown. |

#### `self:appeared_at_y()`

How far down the room it appeared, in pixels, which it bobs about.

**Gives** whole number.

#### `self:set_appeared_at_y(appeared_at_y)`

Sets it: how far down the room it appeared, in pixels, which it bobs about.

| Given | Written as | What it is |
| --- | --- | --- |
| `appeared_at_y` | whole number | How far down the room it appeared, in pixels, which it bobs about. |

#### `self:last_samus()`

Where Samus was when it last watched her, or as it finished appearing, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_last_samus(x, y)`

Sets it: where Samus was when it last watched her, or as it finished appearing, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where Samus was when it last watched her, or as it finished appearing, in pixels. Across. |
| `y` | whole number | Where Samus was when it last watched her, or as it finished appearing, in pixels. Down. |

#### `self:course()`

The way she has been moving, across and down: 1 for right or down, -1 for left or up, 0 for neither.

**Gives** x: whole number, y: whole number.

#### `self:set_course(x, y)`

Sets it: the way she has been moving, across and down: 1 for right or down, -1 for left or up, 0 for neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The way she has been moving, across and down: 1 for right or down, -1 for left or up, 0 for neither. Across. |
| `y` | whole number | The way she has been moving, across and down: 1 for right or down, -1 for left or up, 0 for neither. Down. |

#### `self:has_still_box()`

Whether it has a box about where Samus last was to find her still within: not before it first watches her, nor on the first update it watches her after each appearance.

**Gives** boolean.

#### `self:set_has_still_box(has_still_box)`

Sets it: whether it has a box about where Samus last was to find her still within: not before it first watches her, nor on the first update it watches her after each appearance.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_still_box` | boolean | Whether it has a box about where Samus last was to find her still within: not before it first watches her, nor on the first update it watches her after each appearance. |

### covern: what your code may give

#### `begin_fade(self, fade)`

Starts its colours on the steps of `fade`.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The steps, one an update. |

#### `step_fade(self, fade)`

Shows its colours a step on along `fade`, if they are on that fade's steps and it has one left, and returns whether they changed: a fade ends on the update they do not.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The steps, which must be the very ones its colours were started on. |

**Gives** boolean: true while the fade goes on.

#### `watch(self)`

Watches Samus for one update, and appears if she has stood still, or kept one course, long enough.

#### `appear(self, samus_x, samus_y)`

Appears ahead of Samus along her course, and starts flickering in.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus_x` | whole number | Where she is, in pixels; with no course it appears right on her. Across. |
| `samus_y` | whole number | Where she is, in pixels; with no course it appears right on her. Down. |

#### `step_flicker(self)`

Moves its flicker on by one update: at the end of a step that shows it, it is shown.
