# What the game offers mods' code: evir

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## evir

An Evir: a seahorse that bobs up and down in the water, facing Samus, and throws the spine ball it holds at her when she comes near. The ball is an enemy of its own, which grows back in the Evir's grip once it has flown far out of view. The Evir's arms are a second visual.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### evir: what you can call

#### `self:bob_speed()`

How far it bobs each update, as a number of pixels.

**Gives** number.

#### `self:set_bob_speed(bob_speed)`

Sets it: how far it bobs each update, as a number of pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `bob_speed` | number | How far it bobs each update, as a number of pixels. |

#### `self:bob_updates()`

How many updates it bobs one way before turning back.

**Gives** whole number.

#### `self:set_bob_updates(bob_updates)`

Sets it: how many updates it bobs one way before turning back.

| Given | Written as | What it is |
| --- | --- | --- |
| `bob_updates` | whole number | How many updates it bobs one way before turning back. |

#### `self:first_bob_updates()`

How many updates its first bob lasts. Below nothing, the plain half of bob updates; the cartridge reads a number that belongs to another of the room's enemies, which a room gives here.

**Gives** whole number.

#### `self:set_first_bob_updates(first_bob_updates)`

Sets it: how many updates its first bob lasts. Below nothing, the plain half of bob updates; the cartridge reads a number that belongs to another of the room's enemies, which a room gives here.

| Given | Written as | What it is |
| --- | --- | --- |
| `first_bob_updates` | whole number | How many updates its first bob lasts. Below nothing, the plain half of bob updates; the cartridge reads a number that belongs to another of the room's enemies, which a room gives here. |

#### `self:spit()`

The definition of its spine ball, a data file of the assets.

**Gives** text.

#### `self:set_spit(spit)`

Sets it: the definition of its spine ball, a data file of the assets.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit` | text | The definition of its spine ball, a data file of the assets. |

#### `self:grip()`

Where it holds its spine ball.

**Gives** x: number, y: number.

#### `self:step_arms()`

Moves its arms on by one update, where they are for the way it faces.

#### `self:face_samus(restart)`

Turns to face Samus, body and arms.

| Given | Written as | What it is |
| --- | --- | --- |
| `restart` | boolean | Whether its body's timeline starts over though it plays already; its arms' starts over only as they turn. |

#### `self:spit_field()`

Its spine ball; null until it is in a room, and where the room had no place free for one.

**Gives** evir_spit or nil.

#### `self:set_spit_field(spit_field?)`

Sets it: its spine ball; null until it is in a room, and where the room had no place free for one.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit_field` | evir_spit; may be left out | Its spine ball; null until it is in a room, and where the room had no place free for one. |

#### `self:arms()`

What plays its arms' timeline; null until it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_arms(arms?)`

Sets it: what plays its arms' timeline; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `arms` | something of the game's own, to keep and to give back; may be left out | What plays its arms' timeline; null until it is in a room. |

#### `self:bob()`

The updates until it turns back in its bobbing.

**Gives** whole number of updates left.

#### `self:set_bob(bob)`

Sets it: the updates until it turns back in its bobbing.

| Given | Written as | What it is |
| --- | --- | --- |
| `bob` | whole number of updates left | The updates until it turns back in its bobbing. |

#### `self:bobs_down()`

Whether it bobs down, or up as it does first.

**Gives** boolean.

#### `self:set_bobs_down(bobs_down)`

Sets it: whether it bobs down, or up as it does first.

| Given | Written as | What it is |
| --- | --- | --- |
| `bobs_down` | boolean | Whether it bobs down, or up as it does first. |

### evir: what your code may give

#### `bob_speed(self)`

How far it bobs each update, as a number of pixels.

**Gives** number.

#### `bob_updates(self)`

How many updates it bobs one way before turning back.

**Gives** whole number.

#### `first_bob_updates(self)`

How many updates its first bob lasts. Below nothing, the plain half of bob updates; the cartridge reads a number that belongs to another of the room's enemies, which a room gives here.

**Gives** whole number.

#### `spit(self)`

The definition of its spine ball, a data file of the assets.

**Gives** text.

#### `grip(self)`

Where it holds its spine ball.

**Gives** x: number, y: number.

#### `step_arms(self)`

Moves its arms on by one update, where they are for the way it faces.

#### `face_samus(self, restart)`

Turns to face Samus, body and arms.

| Given | Written as | What it is |
| --- | --- | --- |
| `restart` | boolean | Whether its body's timeline starts over though it plays already; its arms' starts over only as they turn. |
