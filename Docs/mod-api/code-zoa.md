# What the game offers mods' code: zoa

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## zoa

A Zoa: it lies hidden until Samus comes near across, rises until it is level with her, and then shoots across the room the way she was, faster and faster. Once its middle has left the enemies' view it is back where it started, hidden again. Nothing in the room stops it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### zoa: what you can call

#### `self:doing()`

What it is doing.

**Gives** one of "hidden", "rising", "shooting".

#### `self:set_doing(doing)`

Sets it: what it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | one of "hidden", "rising", "shooting" | What it is doing. |

#### `self:home()`

Where it was placed, which it is put back to once it is out of view.

**Gives** x: number, y: number.

#### `self:set_home(x, y)`

Sets it: where it was placed, which it is put back to once it is out of view.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, which it is put back to once it is out of view. Across. |
| `y` | number | Where it was placed, which it is put back to once it is out of view. Down. |

#### `self:speed()`

How fast it shoots across, in pixels an update, as its timeline's cue "speed:" last said.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it shoots across, in pixels an update, as its timeline's cue "speed:" last said.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it shoots across, in pixels an update, as its timeline's cue "speed:" last said. |
