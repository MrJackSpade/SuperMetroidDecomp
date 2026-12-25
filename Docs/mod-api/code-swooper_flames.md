# What the game offers mods' code: swooper_flames

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## swooper_flames

The flames of a swooper's tail (swooper), an enemy of their own as the cartridge has them: placed right after their swooper, they take their turn after it, and only within the window enemies take their turns in, by where the flames themselves last stood, unless the room lists them to act out of it. On a turn they draw a random number nothing uses and then go to their swooper: unseen while it shows no flames, and otherwise put as far below it as it says, playing the flames it says. Out of the window they stay where they were and draw nothing, though their swooper flies on. No shot meets them and they touch nothing; a power bomb's blast reaches them as it reaches any enemy, by where they stand, and hurts them: the hurt holds their turns off as it would their swooper's, and they act out of the window from then on. Emptied of energy so, they die as their swooper would.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### swooper_flames: what you can call

#### `self:is_reached_by_blast()`

A blast reaches them while they live, whatever passes them by otherwise.

**Gives** boolean.

#### `self:show(shown)`

Has all their pictures seen, or none.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to have them seen, false to put them out of sight. |

#### `self:swooper()`

The swooper whose tail they are; none until they have found it in their group.

**Gives** swooper or nil.

#### `self:set_swooper(swooper?)`

Sets it: the swooper whose tail they are; none until they have found it in their group.

| Given | Written as | What it is |
| --- | --- | --- |
| `swooper` | swooper; may be left out | The swooper whose tail they are; none until they have found it in their group. |

### swooper_flames: what your code may give

#### `is_reached_by_blast(self)`

A blast reaches them while they live, whatever passes them by otherwise.

**Gives** boolean.

#### `show(self, shown)`

Has all their pictures seen, or none.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to have them seen, false to put them out of sight. |
