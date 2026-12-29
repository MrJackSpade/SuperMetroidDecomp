# What the game offers mods' code: golden_torizo

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## golden_torizo

The Golden Torizo, which drops from above when Samus walks under it. Beyond what any Torizo does, it dodges missiles, catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps jumping, and shows its health in its colours.

It has all a [torizo](code-torizo.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### golden_torizo: what you can call

#### `self:health_colouring()`

The colouring of its health: the first, highest first, whose least health it has.

**Gives** something of the game's own, to keep and to give back: the change of colours.

#### `self:grant_secret_code()`

Its code held as its room begins (golden torizo code), jump, run, fire and item cancel and nothing else, fills Samus's energy and ammunition to set amounts and gives her most of her equipment, as the cartridge does.

#### `self:health_colourings()`

The colouring it has from each least health, the highest first.

**Gives** table, a list of table of `health`, `colours`.

#### `self:space_jumping()`

How many updates on end Samus has been space jumping.

**Gives** whole number.

#### `self:set_space_jumping(space_jumping)`

Sets it: how many updates on end Samus has been space jumping.

| Given | Written as | What it is |
| --- | --- | --- |
| `space_jumping` | whole number | How many updates on end Samus has been space jumping. |

### golden_torizo: what your code may give

#### `health_colouring(self)`

The colouring of its health: the first, highest first, whose least health it has.

**Gives** something of the game's own, to keep and to give back: the change of colours.

#### `grant_secret_code(self)`

Its code held as its room begins (golden torizo code), jump, run, fire and item cancel and nothing else, fills Samus's energy and ammunition to set amounts and gives her most of her equipment, as the cartridge does.
