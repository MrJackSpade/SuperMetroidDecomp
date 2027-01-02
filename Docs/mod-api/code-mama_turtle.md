# What the game offers mods' code: mama_turtle

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mama_turtle

The Mama Turtle: asleep in her shell, a rounded hill that Samus and the babies can walk over. Bother one of her babies and she wakes, comes out, and spins about the room, bouncing off the walls. Samus can ride the spinning shell, which then climbs high into the room before falling back.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mama_turtle: what you can call

#### `self:lies_in_shell()`

Whether she lies in her shell, asleep or only just woken, so that her babies walk over it.

**Gives** boolean.

#### `self:rouse()`

Wakes her, if she is asleep.

#### `self:shell_surface(across)`

How high her shell stands above her middle, in pixels and negative, under something `across` pixels to the right of her middle; null beyond the shell's edge.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right of her middle, in pixels; less than nothing for left. |

**Gives** whole number or nil: how far from her middle the shell's top is there; none past the shell's edge.

#### `self:set_shell_height(half_height)`

Makes her shell, and the part of her that hurts, stand `half_height` pixels each way from her middle. A shell of no height is the one row at her middle, and stops whoever comes down onto it all the same, as the cartridge's solid enemy of no radius does: her shell is solid throughout, its radius only changing ($A2:8E1F).

| Given | Written as | What it is |
| --- | --- | --- |
| `half_height` | whole number | How many pixels; fewer than none, and her shell stops no one. |

#### `self:shell()`

Her shell, which she meets the room's blocks with: she has no other body.

**Gives** text, the name of the part: the collider; a turtle with none is an error.

#### `self:reversed(speed)`

A speed turned round as the cartridge turns it: its whole pixels complemented and its fine part negated.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Her speed across, or what it gains, in pixels an update. |

**Gives** number: the speed the other way.

#### `self:doing()`

What she is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:shell_left()`

How high her shell stands at each pixel from her middle to the left, her middle first, in pixels and negative.

**Gives** table, a list of whole number.

#### `self:shell_right()`

How high her shell stands at each pixel to the right of her middle, the first of them first, in pixels and negative.

**Gives** table, a list of whole number.

#### `self:wait()`

The updates left of her rise to where she hovers, or of her pause at the top of her climb.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates left of her rise to where she hovers, or of her pause at the top of her climb.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates left of her rise to where she hovers, or of her pause at the top of her climb. |

#### `self:quickening()`

The speed across she gains each update as she hovers; less than nothing for leftward.

**Gives** number.

#### `self:set_quickening(quickening)`

Sets it: the speed across she gains each update as she hovers; less than nothing for leftward.

| Given | Written as | What it is |
| --- | --- | --- |
| `quickening` | number | The speed across she gains each update as she hovers; less than nothing for leftward. |

#### `self:hurts()`

The part of her that hurts, her hitbox, off until she is awake; null where her scene gives her none.

**Gives** text, the name of the part or nil.

#### `self:set_hurts(hurts?)`

Sets it: the part of her that hurts, her hitbox, off until she is awake; null where her scene gives her none.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurts` | text, the name of the part; may be left out | The part of her that hurts, her hitbox, off until she is awake; null where her scene gives her none. |

### mama_turtle: what your code may give

#### `lies_in_shell(self)`

Whether she lies in her shell, asleep or only just woken, so that her babies walk over it.

**Gives** boolean.

#### `rouse(self)`

Wakes her, if she is asleep.

#### `shell_surface(self, across)`

How high her shell stands above her middle, in pixels and negative, under something `across` pixels to the right of her middle; null beyond the shell's edge.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right of her middle, in pixels; less than nothing for left. |

**Gives** whole number or nil: how far from her middle the shell's top is there; none past the shell's edge.

#### `set_shell_height(self, half_height)`

Makes her shell, and the part of her that hurts, stand `half_height` pixels each way from her middle. A shell of no height is the one row at her middle, and stops whoever comes down onto it all the same, as the cartridge's solid enemy of no radius does: her shell is solid throughout, its radius only changing ($A2:8E1F).

| Given | Written as | What it is |
| --- | --- | --- |
| `half_height` | whole number | How many pixels; fewer than none, and her shell stops no one. |

#### `shell(self)`

Her shell, which she meets the room's blocks with: she has no other body.

**Gives** text, the name of the part: the collider; a turtle with none is an error.

#### `reversed(self, speed)`

A speed turned round as the cartridge turns it: its whole pixels complemented and its fine part negated.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Her speed across, or what it gains, in pixels an update. |

**Gives** number: the speed the other way.
