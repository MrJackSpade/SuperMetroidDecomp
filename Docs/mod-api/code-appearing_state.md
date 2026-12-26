# What the game offers mods' code: appearing_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## appearing_state

Appearing where a saved game is taken up: she faces out of the screen, still, answering nothing she is asked, while her suit comes to its colours and her fanfare plays, for a set number of her updates. On the last of them she is given back to herself, standing as she is (standing forward state) and still shown as her appearance left her, until she is turned.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### appearing_state: what you can call

#### `self:look()`

The look the player is shown in, by its name.

**Gives** text.

#### `self:updates_left()`

How many more of her updates the appearance lasts; none once she has been given back to herself.

**Gives** whole number.

#### `self:set_updates_left(updates_left)`

Sets it: how many more of her updates the appearance lasts; none once she has been given back to herself.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates_left` | whole number | How many more of her updates the appearance lasts; none once she has been given back to herself. |

### appearing_state: what your code may give

#### `look(self)`

The look the player is shown in, by its name.

**Gives** text.
