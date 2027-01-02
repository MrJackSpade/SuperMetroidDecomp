# What the game offers mods' code: ceres_elevator_door

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## ceres_elevator_door

The blocked way to Ceres's elevator. It stands shut until the station's self-destruct has begun; then it is blown apart, blast after blast, and once it is gone the shaft is free to tilt and the elevator to take Samus. While it is whole, and again once it is gone, it keeps the elevator's platform and the room's glow flickering.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### ceres_elevator_door: what you can call

#### `self:floor()`

The shaft's picture, whose platform and glow it keeps flickering.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_floor(floor)`

Sets it: the shaft's picture, whose platform and glow it keeps flickering.

| Given | Written as | What it is |
| --- | --- | --- |
| `floor` | something of the game's own, to keep and to give back | The shaft's picture, whose platform and glow it keeps flickering. |

#### `self:platform_pictures()`

The platform's two pictures.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_platform_pictures(platform_pictures)`

Sets it: the platform's two pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `platform_pictures` | something of the game's own, to keep and to give back | The platform's two pictures. |

#### `self:shown_at_rest(content)`

What it shows as its room is entered: its picture blocking the way.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture, on each of its visuals.

#### `self:flicker()`

Shows the platform and the glow as they are this update.

#### `self:show(picture)`

Shows a picture on every visual it has.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Where the picture lies in the assets tree; empty for none, once it is gone. |

#### `self:glow()`

The steps of the room's glow, in order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_glow(glow)`

Sets it: the steps of the room's glow, in order.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow` | table, a list of something of the game's own, to keep and to give back | The steps of the room's glow, in order. |

#### `self:round()`

The glow going round its steps, by its own count of updates; none before it is in a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_round(round?)`

Sets it: the glow going round its steps, by its own count of updates; none before it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `round` | something of the game's own, to keep and to give back; may be left out | The glow going round its steps, by its own count of updates; none before it is in a room. |

#### `self:phase()`

What has become of it so far, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:age()`

How many updates it has played, by which the platform's picture and the glow's step are chosen.

**Gives** whole number.

#### `self:set_age(age)`

Sets it: how many updates it has played, by which the platform's picture and the glow's step are chosen.

| Given | Written as | What it is |
| --- | --- | --- |
| `age` | whole number | How many updates it has played, by which the platform's picture and the glow's step are chosen. |

#### `self:left()`

How many updates of its blowing apart are left.

**Gives** whole number.

#### `self:set_left(left)`

Sets it: how many updates of its blowing apart are left.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | How many updates of its blowing apart are left. |

#### `self:blast_in()`

How many updates there are until its next blast.

**Gives** whole number.

#### `self:set_blast_in(blast_in)`

Sets it: how many updates there are until its next blast.

| Given | Written as | What it is |
| --- | --- | --- |
| `blast_in` | whole number | How many updates there are until its next blast. |

#### `self:blast()`

Which of blasts the next blast goes off at.

**Gives** whole number.

#### `self:set_blast(blast)`

Sets it: which of blasts the next blast goes off at.

| Given | Written as | What it is |
| --- | --- | --- |
| `blast` | whole number | Which of blasts the next blast goes off at. |

### ceres_elevator_door: what your code may give

#### `floor(self)`

The shaft's picture, whose platform and glow it keeps flickering.

**Gives** something of the game's own, to keep and to give back.

#### `platform_pictures(self)`

The platform's two pictures.

**Gives** something of the game's own, to keep and to give back.

#### `shown_at_rest(self, content)`

What it shows as its room is entered: its picture blocking the way.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture, on each of its visuals.

#### `flicker(self)`

Shows the platform and the glow as they are this update.

#### `show(self, picture)`

Shows a picture on every visual it has.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Where the picture lies in the assets tree; empty for none, once it is gone. |
