# What the game offers mods' code: nuclear_waffle_link

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## nuclear_waffle_link

One of the four burning links of a Nuclear Waffle's chain: one of its shots, as the cartridge's is, holding one of the room's places for what enemies launch, and one her shots cannot destroy (dud shot). The Waffle puts it where its sweep has it, each update, and shows it itself.

It has all a [dud_shot](code-dud_shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### nuclear_waffle_link: what you can call

#### `self:place(at_x, at_y)`

Puts it at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room its middle goes, as the Waffle's sweep has it on this update. Across. |
| `at_y` | number | Where in the room its middle goes, as the Waffle's sweep has it on this update. Down. |

### nuclear_waffle_link: what your code may give

#### `place(self, at_x, at_y)`

Puts it at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room its middle goes, as the Waffle's sweep has it on this update. Across. |
| `at_y` | number | Where in the room its middle goes, as the Waffle's sweep has it on this update. Down. |
