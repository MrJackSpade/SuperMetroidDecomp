# What the game offers mods' code: polyp

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## polyp

A Polyp: a vent in the floor of a lava cave that lobs glowing rocks up into the air while Samus is near, each a random height and drift, with a random wait between. The vent is the room's own; nothing of the Polyp is drawn, as the cartridge places it hidden.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### polyp: what you can call

#### `self:shown_at_rest(content)`

What a picture of its room shows of it: nothing of the vent is drawn, so a rock it lobs, at its mouth and seen through, to say where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the rock.

#### `self:samus_is_near()`

Whether Samus is near enough for it to lob a rock.

**Gives** boolean: true while she is.

#### `self:lob()`

Lobs a rock, with two fresh numbers: its drift, and then its height.

#### `self:draw_cooldown()`

The wait before the next rock, by a fresh number.

**Gives** whole number: how many updates it waits.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:drifts()`

The sixteen speeds across a rock may leave with, in pixels an update, of which chance picks one.

**Gives** table, a list of number.

#### `self:cooldowns()`

The eight waits there may be after a rock, in updates, of which chance picks one.

**Gives** table, a list of whole number.

### polyp: what your code may give

#### `shown_at_rest(self, content)`

What a picture of its room shows of it: nothing of the vent is drawn, so a rock it lobs, at its mouth and seen through, to say where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the rock.

#### `samus_is_near(self)`

Whether Samus is near enough for it to lob a rock.

**Gives** boolean: true while she is.

#### `lob(self)`

Lobs a rock, with two fresh numbers: its drift, and then its height.

#### `draw_cooldown(self)`

The wait before the next rock, by a fresh number.

**Gives** whole number: how many updates it waits.
