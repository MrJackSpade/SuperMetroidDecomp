# What the game offers mods' code: mochtroid

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mochtroid

A Mochtroid: a failed copy of a Metroid. It homes in on Samus and, while it touches her, creeps along with her and takes a bite of her energy every so often. It never clamps on, and shots hurt it as they would anything.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mochtroid: what you can call

#### `self:touching_field()`

Whether it has touched Samus since it last acted: its touch says so, and its behaviour reads it and clears it.

**Gives** boolean.

#### `self:set_touching_field(touching_field)`

Sets it: whether it has touched Samus since it last acted: its touch says so, and its behaviour reads it and clears it.

| Given | Written as | What it is |
| --- | --- | --- |
| `touching_field` | boolean | Whether it has touched Samus since it last acted: its touch says so, and its behaviour reads it and clears it. |

#### `self:bite_in()`

How many more updates of touching her until it bites.

**Gives** whole number.

#### `self:set_bite_in(bite_in)`

Sets it: how many more updates of touching her until it bites.

| Given | Written as | What it is |
| --- | --- | --- |
| `bite_in` | whole number | How many more updates of touching her until it bites. |
