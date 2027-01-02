# What the game offers mods' code: face_block

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## face_block

A face block: a carved face in the rock that does nothing until Samus has the Morph Ball. From then on it glows, each with a glow of its own, and turns its eyes to her the first time she comes near on the side it watches. It is solid to her, a block wide and high; her shots and bombs take no notice of it and fly on, her grapple's line is stopped by it, and nothing harms it.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### face_block: what you can call

#### `self:trigger_distance()`

How near Samus must come, in pixels across and down, for it to look at her.

**Gives** whole number.

#### `self:set_trigger_distance(trigger_distance)`

Sets it: how near Samus must come, in pixels across and down, for it to look at her.

| Given | Written as | What it is |
| --- | --- | --- |
| `trigger_distance` | whole number | How near Samus must come, in pixels across and down, for it to look at her. |

#### `self:shine()`

Its shine, once it has entered its room.

**Gives** something of the game's own, to keep and to give back.

#### `self:shine_light()`

Its light, once it has entered its room.

**Gives** something of the game's own, to keep and to give back.

#### `self:glow()`

Its glow, its own: it begins on its first level, and each level lasts its updates and gives way to the next, round and round. The blocks of a room that wake together glow together only because each counts alike.

#### `self:draw_shine()`

Draws its glowing pixels where its picture lies.

#### `self:brightness(level)`

How bright a level of the glow is: the brightest channel of the brightest colour it shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `level` | table, a list of something of the game's own, to keep and to give back | The level's colour swaps, as they fall on its picture; none at all is no brightness. |

**Gives** number: the brightness, from 0 to 1.

#### `self:mask_of(picture, visual)`

The mask of what of `picture` its glow recolours: its own pixels whose colour some level of the glow changes, in the region the change names (as the picture's map of regions numbers it) or anywhere for one that names none; clear elsewhere. Made once a picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | something of the game's own, to keep and to give back | The picture shown, with its colours and, where it has one, its map of regions; one without colours is an error. |
| `visual` | something of the game's own, to keep and to give back | The visual that shows it, which the glow's changes are turned into colour swaps for. |

**Gives** something of the game's own, to keep and to give back: the mask, as large as the picture.

#### `self:is_awake()`

Whether the world has given Samus what wakes it.

**Gives** boolean.

#### `self:glow_levels()`

The levels of its glow, in the order it goes through them and round again, read from its data; at least one.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_glow_levels(glow_levels)`

Sets it: the levels of its glow, in the order it goes through them and round again, read from its data; at least one.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_levels` | table, a list of something of the game's own, to keep and to give back | The levels of its glow, in the order it goes through them and round again, read from its data; at least one. |

#### `self:glow_field()`

Its glow going round its levels; none before it is in a room, and not begun until it glows.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_glow_field(glow_field?)`

Sets it: its glow going round its levels; none before it is in a room, and not begun until it glows.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_field` | something of the game's own, to keep and to give back; may be left out | Its glow going round its levels; none before it is in a room, and not begun until it glows. |

#### `self:looked()`

Whether it has turned its eyes to Samus, which it does once and for as long as she is in the room.

**Gives** boolean.

#### `self:set_looked(looked)`

Sets it: whether it has turned its eyes to Samus, which it does once and for as long as she is in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `looked` | boolean | Whether it has turned its eyes to Samus, which it does once and for as long as she is in the room. |

#### `self:shine_field()`

Its glowing pixels shining over it: the mask of the picture shown now, drawn where the picture lies; made as it first enters its room, over the pictures it is made of, and a child of it from then on, freed with it. None before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shine_field(shine_field?)`

Sets it: its glowing pixels shining over it: the mask of the picture shown now, drawn where the picture lies; made as it first enters its room, over the pictures it is made of, and a child of it from then on, freed with it. None before.

| Given | Written as | What it is |
| --- | --- | --- |
| `shine_field` | something of the game's own, to keep and to give back; may be left out | Its glowing pixels shining over it: the mask of the picture shown now, drawn where the picture lies; made as it first enters its room, over the pictures it is made of, and a child of it from then on, freed with it. None before. |

#### `self:shining()`

The mask the shine draws now; none while it does not glow.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shining(shining?)`

Sets it: the mask the shine draws now; none while it does not glow.

| Given | Written as | What it is |
| --- | --- | --- |
| `shining` | something of the game's own, to keep and to give back; may be left out | The mask the shine draws now; none while it does not glow. |

#### `self:light()`

Its light, made with its shine; none before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_light(light?)`

Sets it: its light, made with its shine; none before.

| Given | Written as | What it is |
| --- | --- | --- |
| `light` | something of the game's own, to keep and to give back; may be left out | Its light, made with its shine; none before. |

### face_block: what your code may give

#### `trigger_distance(self)`

How near Samus must come, in pixels across and down, for it to look at her.

**Gives** whole number.

#### `shine(self)`

Its shine, once it has entered its room.

**Gives** something of the game's own, to keep and to give back.

#### `shine_light(self)`

Its light, once it has entered its room.

**Gives** something of the game's own, to keep and to give back.

#### `glow(self)`

Its glow, its own: it begins on its first level, and each level lasts its updates and gives way to the next, round and round. The blocks of a room that wake together glow together only because each counts alike.

#### `draw_shine(self)`

Draws its glowing pixels where its picture lies.

#### `brightness(self, level)`

How bright a level of the glow is: the brightest channel of the brightest colour it shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `level` | table, a list of something of the game's own, to keep and to give back | The level's colour swaps, as they fall on its picture; none at all is no brightness. |

**Gives** number: the brightness, from 0 to 1.

#### `mask_of(self, picture, visual)`

The mask of what of `picture` its glow recolours: its own pixels whose colour some level of the glow changes, in the region the change names (as the picture's map of regions numbers it) or anywhere for one that names none; clear elsewhere. Made once a picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | something of the game's own, to keep and to give back | The picture shown, with its colours and, where it has one, its map of regions; one without colours is an error. |
| `visual` | something of the game's own, to keep and to give back | The visual that shows it, which the glow's changes are turned into colour swaps for. |

**Gives** something of the game's own, to keep and to give back: the mask, as large as the picture.

#### `is_awake(self)`

Whether the world has given Samus what wakes it.

**Gives** boolean.
