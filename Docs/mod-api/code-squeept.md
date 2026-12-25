# What the game offers mods' code: squeept

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## squeept

A Squeept: it leaps straight up out of the lava, trailing flame, flips over at the top, and falls back in, again and again, each leap one of four heights picked by chance. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### squeept: what you can call

#### `self:is_rising()`

Whether it is on its way up, as it is while its flame shows.

**Gives** boolean.

#### `self:picture_offset()`

The offset its pictures are drawn at, which its flame's are drawn at too.

**Gives** x: whole number, y: whole number.

#### `self:rise(gravity)`

Moves it by its speed and lets gravity slow or quicken that.

| Given | Written as | What it is |
| --- | --- | --- |
| `gravity` | number | The speed down it gains each update, in pixels an update. |

#### `self:launch_speeds()`

The four speeds up its leaps may start with, in pixels an update, of which chance picks one.

**Gives** table, a list of number.

#### `self:doing()`

What it is doing.

**Gives** one of "begin_leap", "rising", "flipping", "flipped", "falling_back".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "begin_leap", "rising", "flipping", "flipped", "falling_back" | What it is doing. |

#### `self:placed()`

Where it was placed, on whole pixels, which each leap ends by putting it back to.

**Gives** x: number, y: number.

#### `self:set_placed(x, y)`

Sets it: where it was placed, on whole pixels, which each leap ends by putting it back to.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels, which each leap ends by putting it back to. Across. |
| `y` | number | Where it was placed, on whole pixels, which each leap ends by putting it back to. Down. |

### squeept: what your code may give

#### `is_rising(self)`

Whether it is on its way up, as it is while its flame shows.

**Gives** boolean.

#### `picture_offset(self)`

The offset its pictures are drawn at, which its flame's are drawn at too.

**Gives** x: whole number, y: whole number.

#### `rise(self, gravity)`

Moves it by its speed and lets gravity slow or quicken that.

| Given | Written as | What it is |
| --- | --- | --- |
| `gravity` | number | The speed down it gains each update, in pixels an update. |
