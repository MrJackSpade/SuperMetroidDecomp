# What the game offers mods' code: wave_shot

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## wave_shot

A shot of the beams that pass through walls and strike what they pass, the Wave Beam's and the Hyper Beam's. It moves and strikes as any such shot does, but the blocks it strikes as it moves up or down are the ones the cartridge's Wave scan reads (its $94:A3E4): those its leading strip spans, taken in the room's reading order from the strip's first block. A strip past the room's right edge runs on into the next row's first blocks; one starting left of the room starts at the last column of the cartridge's count of columns, rows below. So a shot by a side edge strikes blocks along the far side of the room that it never comes near, and what stands on them, as a door's cap: the cartridge's scan reaches a door cap's block as it reaches any other (Classic #409).

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### wave_shot: what you can call

#### `self:strike_past_the_ceiling(room, edge_left, edge_top, edge_width, edge_height)`

Strikes, moving across with the leading strip `edge` reaching above the room's ceiling, what the cartridge's horizontal scan reads: a block itself where its place falls on the block's first half, and halfway through it where it falls on the second.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose blocks, and things standing on them, are struck. |
| `edge_left` | whole number | The strip at the shot's leading side, in the room's pixels. |
| `edge_top` | whole number | The strip at the shot's leading side, in the room's pixels. |
| `edge_width` | whole number | The strip at the shot's leading side, in the room's pixels. |
| `edge_height` | whole number | The strip at the shot's leading side, in the room's pixels. |

#### `self:counted(pixel)`

`pixel` as the cartridge counts it, within coordinate cycle.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixel` | whole number | A place across or down the room; one before its edge comes near the end of the count. |

**Gives** whole number: the pixel, within that cycle.

#### `self:screens(pixels)`

How many screens a room `pixels` long covers.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixels` | whole number | The room's width or height; a part of a screen counts as one. |

**Gives** whole number: how many screens, a whole number.

### wave_shot: what your code may give

#### `strike_past_the_ceiling(self, room, edge_left, edge_top, edge_width, edge_height)`

Strikes, moving across with the leading strip `edge` reaching above the room's ceiling, what the cartridge's horizontal scan reads: a block itself where its place falls on the block's first half, and halfway through it where it falls on the second.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose blocks, and things standing on them, are struck. |
| `edge_left` | whole number | The strip at the shot's leading side, in the room's pixels. |
| `edge_top` | whole number | The strip at the shot's leading side, in the room's pixels. |
| `edge_width` | whole number | The strip at the shot's leading side, in the room's pixels. |
| `edge_height` | whole number | The strip at the shot's leading side, in the room's pixels. |

#### `counted(self, pixel)`

`pixel` as the cartridge counts it, within coordinate cycle.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixel` | whole number | A place across or down the room; one before its edge comes near the end of the count. |

**Gives** whole number: the pixel, within that cycle.

#### `screens(self, pixels)`

How many screens a room `pixels` long covers.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixels` | whole number | The room's width or height; a part of a screen counts as one. |

**Gives** whole number: how many screens, a whole number.
