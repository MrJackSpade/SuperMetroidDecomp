# What the game offers mods' code: dragon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## dragon

A Dragon: a seahorse that lives in lava. It waits below the surface, rises facing Samus, spits three fireballs that arc toward her side, waits, and sinks again. Its wings beat all the while, drawn as a second visual.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### dragon: what you can call

#### `self:listed_after_wing()`

The enemy the room lists after its wing, written by the rooms' generator; empty where that place holds nothing the Godot room places. On the cartridge a hit on a part of a Dragon is carried onto the enemy listed right after that part: the body's onto its own wing, and the wing's onto this one.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_listed_after_wing(listed_after_wing)`

Sets it: the enemy the room lists after its wing, written by the rooms' generator; empty where that place holds nothing the Godot room places. On the cartridge a hit on a part of a Dragon is carried onto the enemy listed right after that part: the body's onto its own wing, and the wing's onto this one.

| Given | Written as | What it is |
| --- | --- | --- |
| `listed_after_wing` | something of the game's own, to keep and to give back | The enemy the room lists after its wing, written by the rooms' generator; empty where that place holds nothing the Godot room places. On the cartridge a hit on a part of a Dragon is carried onto the enemy listed right after that part: the body's onto its own wing, and the wing's onto this one. |

#### `self:turn_to_samus()`

Turns to face Samus, its wings with it, as it does on the update it begins to rise.

#### `self:sink(updates)`

Has it sink from its next turn on, a pixel an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates it sinks for. |

#### `self:named(timeline)`

The name of one of its timelines for the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without the way it faces. |

**Gives** text: the name with the way it faces.

#### `self:show_wings()`

Moves its wings on by one update.

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:wait()`

The updates it goes on waiting, rising or sinking.

**Gives** whole number of updates left.

#### `self:set_wait(wait)`

Sets it: the updates it goes on waiting, rising or sinking.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number of updates left | The updates it goes on waiting, rising or sinking. |

#### `self:shots_left()`

How many more fireballs it spits before it sinks.

**Gives** whole number.

#### `self:set_shots_left(shots_left)`

Sets it: how many more fireballs it spits before it sinks.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots_left` | whole number | How many more fireballs it spits before it sinks. |

#### `self:wings()`

What plays its wings' timeline; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_wings(wings?)`

Sets it: what plays its wings' timeline; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `wings` | something of the game's own, to keep and to give back; may be left out | What plays its wings' timeline; null until it is in a room. |

#### `self:wing_health()`

The health its wing has left: the wing is a part with health of its own that only a power bomb's blast strikes.

**Gives** whole number.

#### `self:set_wing_health(wing_health)`

Sets it: the health its wing has left: the wing is a part with health of its own that only a power bomb's blast strikes.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_health` | whole number | The health its wing has left: the wing is a part with health of its own that only a power bomb's blast strikes. |

#### `self:wing_closed()`

Whether its wing is closed to a blast. A hit on its body, or her touch, leaves the wing the time its body then cannot be hit for, and the wing, which takes no notice of Samus, never counts that time down: so it stays closed until a later hit or touch finds the body's own time run out. The wing's own hit closes it the same way.

**Gives** boolean.

#### `self:set_wing_closed(wing_closed)`

Sets it: whether its wing is closed to a blast. A hit on its body, or her touch, leaves the wing the time its body then cannot be hit for, and the wing, which takes no notice of Samus, never counts that time down: so it stays closed until a later hit or touch finds the body's own time run out. The wing's own hit closes it the same way.

| Given | Written as | What it is |
| --- | --- | --- |
| `wing_closed` | boolean | Whether its wing is closed to a blast. A hit on its body, or her touch, leaves the wing the time its body then cannot be hit for, and the wing, which takes no notice of Samus, never counts that time down: so it stays closed until a later hit or touch finds the body's own time run out. The wing's own hit closes it the same way. |

### dragon: what your code may give

#### `listed_after_wing(self)`

The enemy the room lists after its wing, written by the rooms' generator; empty where that place holds nothing the Godot room places. On the cartridge a hit on a part of a Dragon is carried onto the enemy listed right after that part: the body's onto its own wing, and the wing's onto this one.

**Gives** something of the game's own, to keep and to give back.

#### `strike_wing(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

The blast's hit on the wing, which answers a hit as its body does: it loses the hit's damage, is closed from then, and carries the hit onto the enemy listed after it. A wing the hit leaves alive gives that enemy the time it cannot be hit, its hurt flash and the freeze the Dragon has, in place of that enemy's own; a wing the hit destroys takes that enemy out of the room outright. (The wing's own death, its burst and the Dragon going on without it, is not carried: it needs a second blast on a wing opened again by her touch.)

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of its body the hit came on, whose answer to it the wing's is. |

#### `turn_to_samus(self)`

Turns to face Samus, its wings with it, as it does on the update it begins to rise.

#### `sink(self, updates)`

Has it sink from its next turn on, a pixel an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates it sinks for. |

#### `named(self, timeline)`

The name of one of its timelines for the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's name, without the way it faces. |

**Gives** text: the name with the way it faces.

#### `show_wings(self)`

Moves its wings on by one update.
