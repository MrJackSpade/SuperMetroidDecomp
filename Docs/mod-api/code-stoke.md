# What the game offers mods' code: stoke

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## stoke

A Stoke: a miniature Crocomire that walks back and forth, turning at walls and where the floor ends, and now and then, by chance, stops to spit a fireball the way it faces. The cartridge has it and places it in no room, and neither does this game: it is here for mods to place.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### stoke: what you can call

#### `self:speed()`

How far it walks each update, as a number of pixels.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how far it walks each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How far it walks each update, as a number of pixels. |

#### `self:is_over_floor()`

Whether a solid block lies under any of it, within its reach for the floor.

**Gives** boolean.

#### `self:walking()`

Whether it walks on its turns: from the start, but for its attacks, until their timeline sets it walking again.

**Gives** boolean.

#### `self:set_walking(walking)`

Sets it: whether it walks on its turns: from the start, but for its attacks, until their timeline sets it walking again.

| Given | Written as | What it is |
| --- | --- | --- |
| `walking` | boolean | Whether it walks on its turns: from the start, but for its attacks, until their timeline sets it walking again. |

### stoke: what your code may give

#### `speed(self)`

How far it walks each update, as a number of pixels.

**Gives** number.

#### `is_over_floor(self)`

Whether a solid block lies under any of it, within its reach for the floor.

**Gives** boolean.
