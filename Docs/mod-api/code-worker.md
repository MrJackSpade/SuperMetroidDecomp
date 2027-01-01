# What the game offers mods' code: worker

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## worker

What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked. Mods' code may take the place of any member of it.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### worker: what you can call

#### `self:begin()`

The job begins: the time it has worked is counted from here.

#### `self:read_data(path)`

A data file of the content, as the mods switched on lay it, read as a table.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The file, by its path, as "randomizer/logic.json". |

**Gives** any value: what it holds: an object as a table by its names, an array as one by 1 to its count.

#### `self:world()`

The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.

**Gives** table, a World: the world.

#### `self:random(seed)`

Chance drawn from `seed`: the same seed draws the same numbers.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number | What the numbers are drawn from. |

**Gives** random: what draws them.

#### `self:seconds_spent()`

How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the Randomizer's seconds out on a phone before it had worked them.

**Gives** number: the seconds.

#### `self:began()`

When the job began, by the clock that only goes forward; none before it is first asked, where no job began it.

**Gives** whole number or nil.

#### `self:set_began(began?)`

Sets it: when the job began, by the clock that only goes forward; none before it is first asked, where no job began it.

| Given | Written as | What it is |
| --- | --- | --- |
| `began` | whole number; may be left out | When the job began, by the clock that only goes forward; none before it is first asked, where no job began it. |

### worker: what your code may give

#### `begin(self)`

The job begins: the time it has worked is counted from here.

#### `read_data(self, path)`

A data file of the content, as the mods switched on lay it, read as a table.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The file, by its path, as "randomizer/logic.json". |

**Gives** any value: what it holds: an object as a table by its names, an array as one by 1 to its count.

#### `world(self)`

The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.

**Gives** table, a World: the world.

#### `random(self, seed)`

Chance drawn from `seed`: the same seed draws the same numbers.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number | What the numbers are drawn from. |

**Gives** random: what draws them.

#### `seconds_spent(self)`

How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the Randomizer's seconds out on a phone before it had worked them.

**Gives** number: the seconds.
