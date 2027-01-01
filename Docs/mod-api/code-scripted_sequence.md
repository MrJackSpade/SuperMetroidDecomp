# What the game offers mods' code: scripted_sequence

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## scripted_sequence

A sequence of a room that is a mod's code, which the room's file places as `scripted_sequence`: it starts as any sequence does, and is played by the code it names, which takes the place of any member it has a function for.

It has all a [sequence](code-sequence.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### scripted_sequence: what you can call

#### `self:code_file()`

The file of code that plays it, by its path in the mod.

**Gives** text.

#### `self:set_code_file(code_file)`

Sets it: the file of code that plays it, by its path in the mod.

| Given | Written as | What it is |
| --- | --- | --- |
| `code_file` | text | The file of code that plays it, by its path in the mod. |

### scripted_sequence: what your code may give

#### `code_file(self)`

The file of code that plays it, by its path in the mod.

**Gives** text.
