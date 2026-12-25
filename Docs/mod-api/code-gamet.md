# What the game offers mods' code: gamet

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## gamet

A Gamet: a pipe bug that comes out five at a time. When Samus stands near and above their pipe all five rise to her height, spread out above and below one another, and fly off at her one after another. One of the five leads: it watches for Samus and sets the others off. Any that leaves the view is back in the pipe, and the five come out again only once all are back.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### gamet: what you can call

#### `self:trigger_width()`

How near across Samus must be, in pixels, to bring the five out.

**Gives** whole number.

#### `self:set_trigger_width(trigger_width)`

Sets it: how near across Samus must be, in pixels, to bring the five out.

| Given | Written as | What it is |
| --- | --- | --- |
| `trigger_width` | whole number | How near across Samus must be, in pixels, to bring the five out. |

#### `self:speed()`

How far each of the five flies each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far each of the five flies each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far each of the five flies each update, as a number of pixels. |

#### `self:leads()`

Whether it leads its five, which are the Gamets of its group (group).

**Gives** boolean.

#### `self:is_in_pipe()`

Whether it is back in its pipe, ready to come out with the others.

**Gives** boolean.

#### `self:make_others()`

Makes the other four of its five, each into the room straight after the one before. Its own colliders are registered first, as they would be once it had entered: what lands on several of the five where they lie together lands on it before the others.

#### `self:come_out(right)`

Sets it rising out of the pipe, facing right or left.

| Given | Written as | What it is |
| --- | --- | --- |
| `right` | boolean | Whether Samus is to the right of the leader, or straight above it, so that all five face right. |

#### `self:tick()`

Counts one update toward flying off.

#### `self:five()`

The leader's five: itself and every other Gamet of its group that is there.

**Gives** something of the game's own, to keep and to give back: those of the five that are in the room, the leader among them.

#### `self:place()`

Which of the places of formation is its own; the first is the leader's.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: which of the places of formation is its own; the first is the leader's.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Which of the places of formation is its own; the first is the leader's. |

#### `self:five_made()`

Whether the others of its five have been made: by it, by the leader that made it, or by the one it comes back in place of.

**Gives** boolean.

#### `self:set_five_made(five_made)`

Sets it: whether the others of its five have been made: by it, by the leader that made it, or by the one it comes back in place of.

| Given | Written as | What it is |
| --- | --- | --- |
| `five_made` | boolean | Whether the others of its five have been made: by it, by the leader that made it, or by the one it comes back in place of. |

#### `self:doing()`

What it is doing.

**Gives** one of "in_pipe", "waiting_for_samus", "rising", "spreading", "waiting_to_fly", "flying".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "in_pipe", "waiting_for_samus", "rising", "spreading", "waiting_to_fly", "flying" | What it is doing. |

#### `self:pipe()`

Where it was placed, on whole pixels: its place in the pipe.

**Gives** x: number, y: number.

#### `self:set_pipe(x, y)`

Sets it: where it was placed, on whole pixels: its place in the pipe.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels: its place in the pipe. Across. |
| `y` | number | Where it was placed, on whole pixels: its place in the pipe. Down. |

#### `self:rose_to()`

The height in the room at which it stopped rising, in pixels, which its spreading out is measured from.

**Gives** whole number.

#### `self:set_rose_to(rose_to)`

Sets it: the height in the room at which it stopped rising, in pixels, which its spreading out is measured from.

| Given | Written as | What it is |
| --- | --- | --- |
| `rose_to` | whole number | The height in the room at which it stopped rising, in pixels, which its spreading out is measured from. |

#### `self:departs_in()`

The updates left before it flies off; what is left of them is kept when it goes back to the pipe early.

**Gives** whole number.

#### `self:set_departs_in(departs_in)`

Sets it: the updates left before it flies off; what is left of them is kept when it goes back to the pipe early.

| Given | Written as | What it is |
| --- | --- | --- |
| `departs_in` | whole number | The updates left before it flies off; what is left of them is kept when it goes back to the pipe early. |

### gamet: what your code may give

#### `trigger_width(self)`

How near across Samus must be, in pixels, to bring the five out.

**Gives** whole number.

#### `speed(self)`

How far each of the five flies each update, as a number of pixels.

**Gives** number.

#### `leads(self)`

Whether it leads its five, which are the Gamets of its group (group).

**Gives** boolean.

#### `is_in_pipe(self)`

Whether it is back in its pipe, ready to come out with the others.

**Gives** boolean.

#### `make_others(self)`

Makes the other four of its five, each into the room straight after the one before. Its own colliders are registered first, as they would be once it had entered: what lands on several of the five where they lie together lands on it before the others.

#### `come_out(self, right)`

Sets it rising out of the pipe, facing right or left.

| Given | Written as | What it is |
| --- | --- | --- |
| `right` | boolean | Whether Samus is to the right of the leader, or straight above it, so that all five face right. |

#### `tick(self)`

Counts one update toward flying off.

#### `five(self)`

The leader's five: itself and every other Gamet of its group that is there.

**Gives** something of the game's own, to keep and to give back: those of the five that are in the room, the leader among them.
