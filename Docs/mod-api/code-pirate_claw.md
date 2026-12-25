# What the game offers mods' code: pirate_claw

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## pirate_claw

A claw thrown by a ninja Space Pirate: it flies out, slowing to a stop, and comes back the way it went, gathering speed, sinking a pixel each update all the while. Its settings let it through terrain. Its flight begins with the move after the cue "throw" of its timeline, which comes once it has moved; and it is gone once a move of its flight leaves it outside the enemies' view, which only its flight asks, so one thrown from outside the view lasts the turn after it is thrown.

It has all a [valued_projectile](code-valued_projectile.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### pirate_claw: what you can call

#### `self:thrown()`

The way it was thrown.

**Gives** one of "left", "right".

#### `self:set_thrown(thrown)`

Sets it: the way it was thrown.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | one of "left", "right" | The way it was thrown. |

#### `self:speed()`

How fast it goes across, out or back, in pixels an update, of which it moves only the whole ones.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it goes across, out or back, in pixels an update, of which it moves only the whole ones.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it goes across, out or back, in pixels an update, of which it moves only the whole ones. |

#### `self:coming_back()`

Whether it has slowed to a stop and comes back.

**Gives** boolean.

#### `self:set_coming_back(coming_back)`

Sets it: whether it has slowed to a stop and comes back.

| Given | Written as | What it is |
| --- | --- | --- |
| `coming_back` | boolean | Whether it has slowed to a stop and comes back. |

#### `self:flying()`

Whether its timeline has thrown it: it flies from its next move.

**Gives** boolean.

#### `self:set_flying(flying)`

Sets it: whether its timeline has thrown it: it flies from its next move.

| Given | Written as | What it is |
| --- | --- | --- |
| `flying` | boolean | Whether its timeline has thrown it: it flies from its next move. |
