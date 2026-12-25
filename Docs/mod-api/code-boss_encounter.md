# What the game offers mods' code: boss_encounter

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## boss_encounter

What is special about a boss fight, kept apart from the boss. When the player enters its region it wakes the boss; when the boss is gone, or has recorded its fight won while it stays (`Boss.RecordWon`), it records the defeat. It asks for no music: the music of a fight and of its end is the boss's own to ask for. It does not touch the room's barriers: they hold themselves shut on a condition about this fight's fact. The boss itself knows nothing of any of this.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### boss_encounter: what you can call

#### `self:boss()`

The boss.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_boss(boss)`

Sets it: the boss.

| Given | Written as | What it is |
| --- | --- | --- |
| `boss` | something of the game's own, to keep and to give back | The boss. |

#### `self:size()`

The width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands. One that gives none has the size of the camera's view.

**Gives** x: whole number, y: whole number.

#### `self:set_size(x, y)`

Sets it: the width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands. One that gives none has the size of the camera's view.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands. One that gives none has the size of the camera's view. Across. |
| `y` | whole number | The width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands. One that gives none has the size of the camera's view. Down. |

#### `self:has_started()`

Whether the fight has started.

**Gives** boolean.

#### `self:is_finished()`

Whether the fight is over.

**Gives** boolean.

#### `self:area()`

The region that starts the fight.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:boss_name()`

The boss's name in the room, by which the room says it is gone; empty where the fight was won before.

**Gives** text.

#### `self:set_boss_name(boss_name)`

Sets it: the boss's name in the room, by which the room says it is gone; empty where the fight was won before.

| Given | Written as | What it is |
| --- | --- | --- |
| `boss_name` | text | The boss's name in the room, by which the room says it is gone; empty where the fight was won before. |

#### `self:started()`

Whether the player has come into the region since the room was set up, and so woken the boss.

**Gives** boolean.

#### `self:set_started(started)`

Sets it: whether the player has come into the region since the room was set up, and so woken the boss.

| Given | Written as | What it is |
| --- | --- | --- |
| `started` | boolean | Whether the player has come into the region since the room was set up, and so woken the boss. |

#### `self:finished()`

Whether the boss is destroyed: now, or in an earlier visit that progress remembers.

**Gives** boolean.

#### `self:set_finished(finished)`

Sets it: whether the boss is destroyed: now, or in an earlier visit that progress remembers.

| Given | Written as | What it is |
| --- | --- | --- |
| `finished` | boolean | Whether the boss is destroyed: now, or in an earlier visit that progress remembers. |

### boss_encounter: what your code may give

#### `boss(self)`

The boss.

**Gives** something of the game's own, to keep and to give back.

#### `size(self)`

The width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands. One that gives none has the size of the camera's view.

**Gives** x: whole number, y: whole number.

#### `has_started(self)`

Whether the fight has started.

**Gives** boolean.

#### `is_finished(self)`

Whether the fight is over.

**Gives** boolean.

#### `area(self)`

The region that starts the fight.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.
