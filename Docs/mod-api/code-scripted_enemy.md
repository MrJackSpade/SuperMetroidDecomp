# What the game offers mods' code: scripted_enemy

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## scripted_enemy

An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### scripted_enemy: what you can call

#### `self:take_pose(name)`

Takes the pose `name` of those its data file gives in its `poses`: each collider the pose names is put where the pose has it, and every other that any pose names is switched off.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The pose, by its name among the definition's `poses`. |

#### `self:number(name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.

#### `self:poses()`

The poses its data file gives; null where it gives none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_poses(poses?)`

Sets it: the poses its data file gives; null where it gives none.

| Given | Written as | What it is |
| --- | --- | --- |
| `poses` | something of the game's own, to keep and to give back; may be left out | The poses its data file gives; null where it gives none. |

### scripted_enemy: what your code may give

#### `take_pose(self, name)`

Takes the pose `name` of those its data file gives in its `poses`: each collider the pose names is put where the pose has it, and every other that any pose names is switched off.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The pose, by its name among the definition's `poses`. |

#### `number(self, name)`

The number its data file gives under `name` in its `numbers`.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The number's name among the definition's `numbers`. |

**Gives** number: the number.
