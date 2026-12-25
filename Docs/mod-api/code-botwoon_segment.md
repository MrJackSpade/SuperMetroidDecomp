# What the game offers mods' code: botwoon_segment

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## botwoon_segment

One segment of Botwoon's body: one of his shots, as the cartridge's is, holding one of the room's places for what enemies launch, and one her shots cannot destroy (dud shot). Botwoon puts it where his trail has it, each update he moves, and shows it himself. Out of his wall it touches Samus and stops her shots; inside the wall it meets neither, as it does not while it starts there.

It has all a [dud_shot](code-dud_shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### botwoon_segment: what you can call

#### `self:place(at_x, at_y, out_of_wall)`

Puts it at `at`, in his wall or out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where it is in the room, by its middle. Across. |
| `at_y` | number | Where it is in the room, by its middle. Down. |
| `out_of_wall` | boolean | Whether it is out of his wall, and so meets Samus and her shots. |

#### `self:out_of_wall()`

Whether it is out of his wall, where it meets Samus and her shots.

**Gives** boolean.

#### `self:set_out_of_wall(out_of_wall)`

Sets it: whether it is out of his wall, where it meets Samus and her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `out_of_wall` | boolean | Whether it is out of his wall, where it meets Samus and her shots. |

### botwoon_segment: what your code may give

#### `place(self, at_x, at_y, out_of_wall)`

Puts it at `at`, in his wall or out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where it is in the room, by its middle. Across. |
| `at_y` | number | Where it is in the room, by its middle. Down. |
| `out_of_wall` | boolean | Whether it is out of his wall, and so meets Samus and her shots. |
