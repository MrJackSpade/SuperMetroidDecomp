# What the game offers mods' code: running_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## running_state

Running along the ground. Holding the dash action builds a dash on top of the run. A runner whose input asks for nothing goes on running unsteered, slowing, and stands once at rest; one who only aims stands at once.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### running_state: what you can call

#### `self:had_speed()`

Whether the player had any speed of their own as this update's input was asked.

**Gives** boolean.

#### `self:set_had_speed(had_speed)`

Sets it: whether the player had any speed of their own as this update's input was asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_speed` | boolean | Whether the player had any speed of their own as this update's input was asked. |

#### `self:aimed()`

Where the player aimed as this update's input was asked.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `self:set_aimed(aimed)`

Sets it: where the player aimed as this update's input was asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `aimed` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | Where the player aimed as this update's input was asked. |
