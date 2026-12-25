# What the game offers mods' code: corpse

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## corpse

The husk of a creature the giant Metroid has drained. It is solid, and lies as it fell until something disturbs it: Samus coming to rest against it, after a moment, or at once a shot, a bomb or her touch. Then it crumbles to dust, row by row, and is gone.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### corpse: what you can call

#### `self:dust_from()`

Where its dust rises from, from its middle, in pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_dust_from(x, y)`

Sets it: where its dust rises from, from its middle, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where its dust rises from, from its middle, in pixels. Across. |
| `y` | whole number | Where its dust rises from, from its middle, in pixels. Down. |

#### `self:crumble()`

Starts it crumbling at once.

#### `self:leave_dust()`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.

#### `self:crumble_field()`

How its rows come apart; null until something disturbs it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_crumble_field(crumble_field?)`

Sets it: how its rows come apart; null until something disturbs it.

| Given | Written as | What it is |
| --- | --- | --- |
| `crumble_field` | something of the game's own, to keep and to give back; may be left out | How its rows come apart; null until something disturbs it. |

### corpse: what your code may give

#### `dust_from(self)`

Where its dust rises from, from its middle, in pixels.

**Gives** x: whole number, y: whole number.

#### `crumble(self)`

Starts it crumbling at once.

#### `leave_dust(self)`

Leaves the puff of dust of a row reaching the ground: one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free.
