# What the game offers mods' code: pipe_bug

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## pipe_bug

A Zeb or a Zebbo: a bug that lives in a pipe. When Samus stands near and above its pipe it rises out, up to her height, and shoots off across the room at her. Once it has flown out of view it is back in its pipe, and after a pause is ready again.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### pipe_bug: what you can call

#### `self:now()`

What it is doing: waiting to be seen as it is placed in a room, and from then as it goes.

**Gives** one of "waiting_to_be_seen", "waiting_for_samus", "emerging", "flying", "resting".

#### `self:set_now(now)`

Sets it: what it is doing: waiting to be seen as it is placed in a room, and from then as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `now` | one of "waiting_to_be_seen", "waiting_for_samus", "emerging", "flying", "resting" | What it is doing: waiting to be seen as it is placed in a room, and from then as it goes. |

#### `self:pipe()`

Where it was placed, on whole pixels: its place in its pipe.

**Gives** x: number, y: number.

#### `self:set_pipe(x, y)`

Sets it: where it was placed, on whole pixels: its place in its pipe.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels: its place in its pipe. Across. |
| `y` | number | Where it was placed, on whole pixels: its place in its pipe. Down. |

#### `self:rest()`

The updates left of its pause in the pipe after a flight.

**Gives** whole number of updates left.

#### `self:set_rest(rest)`

Sets it: the updates left of its pause in the pipe after a flight.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest` | whole number of updates left | The updates left of its pause in the pipe after a flight. |

### pipe_bug: what your code may give

#### `now(self)`

What it is doing: waiting to be seen as it is placed in a room, and from then as it goes.

**Gives** one of "waiting_to_be_seen", "waiting_for_samus", "emerging", "flying", "resting".
