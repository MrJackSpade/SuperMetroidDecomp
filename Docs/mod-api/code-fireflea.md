# What the game offers mods' code: fireflea

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## fireflea

A Fireflea: a glowing insect that bobs up and down, or circles, lighting its room. Touching Samus hurts her and kills it; and each one that dies, however it dies, makes the room darker.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### fireflea: what you can call

#### `self:circles()`

Whether it circles; one that does not bobs up and down.

**Gives** boolean.

#### `self:set_circles(circles)`

Sets it: whether it circles; one that does not bobs up and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `circles` | boolean | Whether it circles; one that does not bobs up and down. |

#### `self:radius()`

How far above and below where it starts it bobs, or how far from its middle it circles, in pixels.

**Gives** whole number.

#### `self:set_radius(radius)`

Sets it: how far above and below where it starts it bobs, or how far from its middle it circles, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `radius` | whole number | How far above and below where it starts it bobs, or how far from its middle it circles, in pixels. |

#### `self:speed()`

For one that bobs: how far it moves each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: for one that bobs: how far it moves each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | For one that bobs: how far it moves each update, as a number of pixels. |

#### `self:starts_upward()`

For one that bobs: whether it starts by going up.

**Gives** boolean.

#### `self:set_starts_upward(starts_upward)`

Sets it: for one that bobs: whether it starts by going up.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_upward` | boolean | For one that bobs: whether it starts by going up. |

#### `self:turn_per_update()`

For one that circles: how far round it goes each update, in 256ths of a turn; negative goes the other way.

**Gives** number.

#### `self:set_turn_per_update(turn_per_update)`

Sets it: for one that circles: how far round it goes each update, in 256ths of a turn; negative goes the other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_per_update` | number | For one that circles: how far round it goes each update, in 256ths of a turn; negative goes the other way. |

#### `self:darkens()`

The room effect that is told to "darken" as it dies.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_darkens(darkens)`

Sets it: the room effect that is told to "darken" as it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `darkens` | something of the game's own, to keep and to give back | The room effect that is told to "darken" as it dies. |

#### `self:on_circle()`

Where on its circle it is now, on whole pixels: the cartridge's short product of its radius.

**Gives** x: number, y: number: the place in the room.

#### `self:middle()`

Where it was placed: the middle of its bobbing, or of its circle.

**Gives** x: number, y: number.

#### `self:set_middle(x, y)`

Sets it: where it was placed: the middle of its bobbing, or of its circle.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed: the middle of its bobbing, or of its circle. Across. |
| `y` | number | Where it was placed: the middle of its bobbing, or of its circle. Down. |

#### `self:going_up()`

For one that bobs: whether it is on its way up.

**Gives** boolean.

#### `self:set_going_up(going_up)`

Sets it: for one that bobs: whether it is on its way up.

| Given | Written as | What it is |
| --- | --- | --- |
| `going_up` | boolean | For one that bobs: whether it is on its way up. |

#### `self:angle()`

For one that circles: how far round it is, in 256ths of a turn, counted as pixels are so that it may turn by less than one.

**Gives** number.

#### `self:set_angle(angle)`

Sets it: for one that circles: how far round it is, in 256ths of a turn, counted as pixels are so that it may turn by less than one.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | number | For one that circles: how far round it is, in 256ths of a turn, counted as pixels are so that it may turn by less than one. |

#### `self:killed_by_her_body()`

Whether what emptied its health was a blow of Samus's own body, which has it die a second death.

**Gives** boolean.

#### `self:set_killed_by_her_body(killed_by_her_body)`

Sets it: whether what emptied its health was a blow of Samus's own body, which has it die a second death.

| Given | Written as | What it is |
| --- | --- | --- |
| `killed_by_her_body` | boolean | Whether what emptied its health was a blow of Samus's own body, which has it die a second death. |

### fireflea: what your code may give

#### `circles(self)`

Whether it circles; one that does not bobs up and down.

**Gives** boolean.

#### `radius(self)`

How far above and below where it starts it bobs, or how far from its middle it circles, in pixels.

**Gives** whole number.

#### `speed(self)`

For one that bobs: how far it moves each update, as a number of pixels.

**Gives** number.

#### `starts_upward(self)`

For one that bobs: whether it starts by going up.

**Gives** boolean.

#### `turn_per_update(self)`

For one that circles: how far round it goes each update, in 256ths of a turn; negative goes the other way.

**Gives** number.

#### `darkens(self)`

The room effect that is told to "darken" as it dies.

**Gives** something of the game's own, to keep and to give back.

#### `on_circle(self)`

Where on its circle it is now, on whole pixels: the cartridge's short product of its radius.

**Gives** x: number, y: number: the place in the room.
