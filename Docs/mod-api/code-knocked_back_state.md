# What the game offers mods' code: knocked_back_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## knocked_back_state

Knocked back by a hit: an upright player thrown away from it for a moment, out of their control, still facing as they were and aiming level whatever they aimed at. The throw itself (throw) moves them; this is what they are meanwhile. The throw is kept low when the player was holding the way they face as it began. Each update they are steered again and their momentum ends. When the throw's time is up they spend one update more being set down, and then stand or fall. The low form is not put in this state: it is thrown as it is, in its own (admit).

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### knocked_back_state: what you can call

#### `self:length(owner)`

How long the knockback lasts from here: its own length, less as long as it has waited.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, whose values say how long a knockback usually lasts. |

**Gives** whole number: in updates; nothing or less for one that has waited itself out.

#### `self:throw_of_low_form(owner)`

The throw this knockback gives a player in the low form, who is thrown as they are: by the low form's own move values, of the ground or of the air by the pose they had as the update it begins on began, and always upward. Which of the two they are is the low form's own account of itself (was in the grounds pose as asked), not a look at what lies under them: one rolling along sloped ground is on the ground, and one that rolled off a floor on the update it is thrown is still in the ground's pose, since the low form keeps the pose it had through the knockback.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, still in their own state. |

**Gives** something of the game's own, to keep and to give back: the throw.

#### `self:renew(owner, under)`

Renews `under`, the throw already carrying the player, with this knockback's way and time.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player it carries. |
| `under` | something of the game's own, to keep and to give back | The throw under way, which goes on as itself. |

#### `self:toward()`

The way the player is thrown.

**Gives** one of "left", "right".

#### `self:updates()`

How long this knockback lasts, where that is not as long as the player's knockbacks usually do.

**Gives** whole number or nil.

#### `self:set_updates(updates?)`

Sets it: how long this knockback lasts, where that is not as long as the player's knockbacks usually do.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number; may be left out | How long this knockback lasts, where that is not as long as the player's knockbacks usually do. |

#### `self:waited()`

For how many updates it has waited to begin.

**Gives** whole number.

#### `self:set_waited(waited)`

Sets it: for how many updates it has waited to begin.

| Given | Written as | What it is |
| --- | --- | --- |
| `waited` | whole number | For how many updates it has waited to begin. |

### knocked_back_state: what your code may give

#### `length(self, owner)`

How long the knockback lasts from here: its own length, less as long as it has waited.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, whose values say how long a knockback usually lasts. |

**Gives** whole number: in updates; nothing or less for one that has waited itself out.

#### `throw_of_low_form(self, owner)`

The throw this knockback gives a player in the low form, who is thrown as they are: by the low form's own move values, of the ground or of the air by the pose they had as the update it begins on began, and always upward. Which of the two they are is the low form's own account of itself (was in the grounds pose as asked), not a look at what lies under them: one rolling along sloped ground is on the ground, and one that rolled off a floor on the update it is thrown is still in the ground's pose, since the low form keeps the pose it had through the knockback.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the low form, still in their own state. |

**Gives** something of the game's own, to keep and to give back: the throw.

#### `renew(self, owner, under)`

Renews `under`, the throw already carrying the player, with this knockback's way and time.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player it carries. |
| `under` | something of the game's own, to keep and to give back | The throw under way, which goes on as itself. |
