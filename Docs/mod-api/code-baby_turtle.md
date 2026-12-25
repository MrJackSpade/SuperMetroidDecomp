# What the game offers mods' code: baby_turtle

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## baby_turtle

A Baby Turtle: it crawls back and forth near where it was placed, over its mother's shell while she sleeps. Samus can stand on it; stood on, it hides in its shell, and stood on again while hiding it spins away across the room. Bumped from the side it turns round, and its mother wakes.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### baby_turtle: what you can call

#### `self:crawl()`

The name of its crawling timeline for the way it faces.

**Gives** text.

#### `self:spin()`

Spins one update across the room, turning at walls and sinking as it goes.

#### `self:crawl_step()`

Takes one crawling step, over its mother's shell if she lies in it. Samus standing on it is taken along as far across as the step asks, wall or not, and up or down as it went only while it walks the shell.

#### `self:doing()`

What it is doing.

**Gives** one of "crawling", "hiding_ridden", "hiding", "spinning_free", "spinning_stoppable", "crawling_ridden".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "crawling", "hiding_ridden", "hiding", "spinning_free", "spinning_stoppable", "crawling_ridden" | What it is doing. |

#### `self:wait()`

The updates left before it comes out of its shell, no one standing on it.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left before it comes out of its shell, no one standing on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left before it comes out of its shell, no one standing on it. |

#### `self:rider_gone()`

The updates left before a Samus who has stepped off it while it hides counts as gone.

**Gives** whole number of updates left.

#### `self:set_rider_gone(rider_gone)`

Sets it: the updates left before a Samus who has stepped off it while it hides counts as gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `rider_gone` | whole number of updates left | The updates left before a Samus who has stepped off it while it hides counts as gone. |

#### `self:placed_top()`

The top of where it was placed, at its middle across: what its crawl turns back toward, and the height each crawling step starts from.

**Gives** x: number, y: number.

#### `self:set_placed_top(x, y)`

Sets it: the top of where it was placed, at its middle across: what its crawl turns back toward, and the height each crawling step starts from.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The top of where it was placed, at its middle across: what its crawl turns back toward, and the height each crawling step starts from. Across. |
| `y` | number | The top of where it was placed, at its middle across: what its crawl turns back toward, and the height each crawling step starts from. Down. |

#### `self:speed()`

How far it goes across in a crawling step or an update of its spin, in whole pixels.

**Gives** whole number.

#### `self:set_speed(speed)`

Sets it: how far it goes across in a crawling step or an update of its spin, in whole pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | whole number | How far it goes across in a crawling step or an update of its spin, in whole pixels. |

### baby_turtle: what your code may give

#### `crawl(self)`

The name of its crawling timeline for the way it faces.

**Gives** text.

#### `spin(self)`

Spins one update across the room, turning at walls and sinking as it goes.

#### `crawl_step(self)`

Takes one crawling step, over its mother's shell if she lies in it. Samus standing on it is taken along as far across as the step asks, wall or not, and up or down as it went only while it walks the shell.
