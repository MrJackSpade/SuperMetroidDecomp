# What the game offers mods' code: hidden_area

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## hidden_area

Parts of a room kept hidden on a display larger than the camera's view until the player has been in one of the places that reveal it, and shown for good from then on: for a secret hidden on the standard screen only by its edges, which a larger display would show. It covers what it hides with black, or, where black would stand out against what is about it, with a picture of the room's own repeated (cover, #4532), whatever the camera shows: what it hides is to lie where the camera never goes before a place that reveals it is reached. Revealed while the room is played it fades away; found revealed as the room is entered, by progress, by where the player arrives or by what reveals it then (revealed when), it is not there at all. Its revealing is remembered in progress by its name, so it stays shown however the room is left and come back to. With nothing that reveals it, it is never revealed: what lies past the room's edges, which the camera never goes near, covered for good, with black over a thing that stands past an edge or with the room's own tiles where the room goes on past them. Presentation alone: nothing of play reads it.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### hidden_area: what you can call

#### `self:hides()`

What it hides until it is revealed, each a rectangle in the room's own pixels.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_hides(hides)`

Sets it: what it hides until it is revealed, each a rectangle in the room's own pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `hides` | something of the game's own, to keep and to give back | What it hides until it is revealed, each a rectangle in the room's own pixels. |

#### `self:reveals()`

The places that reveal it when the player's middle is within one, each a rectangle in the room's own pixels.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_reveals(reveals)`

Sets it: the places that reveal it when the player's middle is within one, each a rectangle in the room's own pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `reveals` | something of the game's own, to keep and to give back | The places that reveal it when the player's middle is within one, each a rectangle in the room's own pixels. |

#### `self:revealed_when()`

What reveals it wherever the player is: true as the room is entered, an escape's route, revealed from a boss's defeat on, so that it is there already as the player comes to it in the escape; or come true as the room is played, what lies above a boss, revealed as it is beaten. None for one revealed by its places alone.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_revealed_when(revealed_when?)`

Sets it: what reveals it wherever the player is: true as the room is entered, an escape's route, revealed from a boss's defeat on, so that it is there already as the player comes to it in the escape; or come true as the room is played, what lies above a boss, revealed as it is beaten. None for one revealed by its places alone.

| Given | Written as | What it is |
| --- | --- | --- |
| `revealed_when` | something of the game's own, to keep and to give back; may be left out | What reveals it wherever the player is: true as the room is entered, an escape's route, revealed from a boss's defeat on, so that it is there already as the player comes to it in the escape; or come true as the room is played, what lies above a boss, revealed as it is beaten. None for one revealed by its places alone. |

#### `self:cover()`

The picture it covers with, in the room's set of graphics (`{graphics}` in its path), laid again and again across what it hides from the room's corner, so its pattern keeps to the room's own; empty covers with black.

**Gives** text.

#### `self:set_cover(cover)`

Sets it: the picture it covers with, in the room's set of graphics (`{graphics}` in its path), laid again and again across what it hides from the room's corner, so its pattern keeps to the room's own; empty covers with black.

| Given | Written as | What it is |
| --- | --- | --- |
| `cover` | text | The picture it covers with, in the room's set of graphics (`{graphics}` in its path), laid again and again across what it hides from the room's corner, so its pattern keeps to the room's own; empty covers with black. |

#### `self:cover_part()`

The part of cover laid again and again: the whole picture where it has no size.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:set_cover_part(left, top, width, height)`

Sets it: the part of cover laid again and again: the whole picture where it has no size.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | The part of cover laid again and again: the whole picture where it has no size. |
| `top` | whole number | The part of cover laid again and again: the whole picture where it has no size. |
| `width` | whole number | The part of cover laid again and again: the whole picture where it has no size. |
| `height` | whole number | The part of cover laid again and again: the whole picture where it has no size. |

#### `self:cover_from()`

Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:set_cover_from(left, top, width, height)`

Sets it: where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover. |
| `top` | whole number | Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover. |
| `width` | whole number | Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover. |
| `height` | whole number | Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover. |

#### `self:player_is_in_a_reveal()`

Whether the player's middle is within one of the places that reveal it.

**Gives** boolean: true while it is.

#### `self:draw_room_tiles()`

Covers what it hides with the room's tiles in cover from, each tile of it the one that lies as far into that rectangle, counted again and again from the room's corner.

#### `self:cover_picture()`

The picture it covers with; null for black.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_cover_picture(cover_picture?)`

Sets it: the picture it covers with; null for black.

| Given | Written as | What it is |
| --- | --- | --- |
| `cover_picture` | something of the game's own, to keep and to give back; may be left out | The picture it covers with; null for black. |

#### `self:cover_field()`

How much of the cover is left: 1 whole, 0 gone.

**Gives** number.

#### `self:set_cover_field(cover_field)`

Sets it: how much of the cover is left: 1 whole, 0 gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `cover_field` | number | How much of the cover is left: 1 whole, 0 gone. |

### hidden_area: what your code may give

#### `hides(self)`

What it hides until it is revealed, each a rectangle in the room's own pixels.

**Gives** something of the game's own, to keep and to give back.

#### `reveals(self)`

The places that reveal it when the player's middle is within one, each a rectangle in the room's own pixels.

**Gives** something of the game's own, to keep and to give back.

#### `revealed_when(self)`

What reveals it wherever the player is: true as the room is entered, an escape's route, revealed from a boss's defeat on, so that it is there already as the player comes to it in the escape; or come true as the room is played, what lies above a boss, revealed as it is beaten. None for one revealed by its places alone.

**Gives** something of the game's own, to keep and to give back or nil.

#### `cover(self)`

The picture it covers with, in the room's set of graphics (`{graphics}` in its path), laid again and again across what it hides from the room's corner, so its pattern keeps to the room's own; empty covers with black.

**Gives** text.

#### `cover_part(self)`

The part of cover laid again and again: the whole picture where it has no size.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `cover_from(self)`

Where the room's own tiles it covers with lie, whole tiles in the room's own pixels: those tiles, as they are shown, laid again and again across what it hides from the room's corner, so it is covered with the rock about it, its pattern of tiles kept, under the fog laid over the room as the tiles about it are. None to cover with cover.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `player_is_in_a_reveal(self)`

Whether the player's middle is within one of the places that reveal it.

**Gives** boolean: true while it is.

#### `draw_room_tiles(self)`

Covers what it hides with the room's tiles in cover from, each tile of it the one that lies as far into that rectangle, counted again and again from the room's corner.
