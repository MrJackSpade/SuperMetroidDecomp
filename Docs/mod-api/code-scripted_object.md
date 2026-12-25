# What the game offers mods' code: scripted_object

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## scripted_object

A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.

It has all a [creature](code-creature.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### scripted_object: what you can call

#### `self:number(name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

#### `self:on_told(what)`

It is told `what` by a trigger of the room, a rule, or other code.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

#### `self:triggered(what)`

Told a word by a trigger of the room, a rule or other code, which its own code is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word. |

### scripted_object: what your code may give

#### `number(self, name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

#### `on_told(self, what)`

It is told `what` by a trigger of the room, a rule, or other code.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word it is told. |

#### `triggered(self, what)`

Told a word by a trigger of the room, a rule or other code, which its own code is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word. |
