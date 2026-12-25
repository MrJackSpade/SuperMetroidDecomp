# What the game offers mods' code: tiles_beside

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## tiles_beside

What lies beside a room past its edges, shown on a display wider than the camera's view: another room's look, its backdrop and then its tiles, drawn where that room lies beside this one, within the areas it shows. For a room the cartridge draws as running through others, narrower than the display, whose sides would otherwise be black: The Toilet, a tube through the rooms of Maridia, shows the rock of the rooms it passes on either side. It reads the other room's layout and set of graphics, and draws its tiles as they lie in it, still, whatever that room's state in play. Presentation alone: nothing of play reads it.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### tiles_beside: what you can call

#### `self:layout_file()`

The other room's layout, whose tiles it draws.

**Gives** text.

#### `self:set_layout_file(layout_file)`

Sets it: the other room's layout, whose tiles it draws.

| Given | Written as | What it is |
| --- | --- | --- |
| `layout_file` | text | The other room's layout, whose tiles it draws. |

#### `self:lies_at()`

Where the other room's top-left corner lies, in this room's pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_lies_at(x, y)`

Sets it: where the other room's top-left corner lies, in this room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where the other room's top-left corner lies, in this room's pixels. Across. |
| `y` | whole number | Where the other room's top-left corner lies, in this room's pixels. Down. |

#### `self:backdrop()`

The other room's backdrop, in its set of graphics (`{graphics}` in its path), laid again and again from the other room's corner behind its tiles; empty for none.

**Gives** text.

#### `self:set_backdrop(backdrop)`

Sets it: the other room's backdrop, in its set of graphics (`{graphics}` in its path), laid again and again from the other room's corner behind its tiles; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `backdrop` | text | The other room's backdrop, in its set of graphics (`{graphics}` in its path), laid again and again from the other room's corner behind its tiles; empty for none. |

#### `self:shows()`

The areas it shows the other room within, each a rectangle in this room's pixels.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_shows(shows)`

Sets it: the areas it shows the other room within, each a rectangle in this room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows` | something of the game's own, to keep and to give back | The areas it shows the other room within, each a rectangle in this room's pixels. |

#### `self:draw_backdrop(backdrop, shown_left, shown_top, shown_width, shown_height)`

Lays the other room's backdrop again and again from its corner, within `shown`.

| Given | Written as | What it is |
| --- | --- | --- |
| `backdrop` | something of the game's own, to keep and to give back | The picture, laid whole each time but where it is cut at the area's edge. |
| `shown_left` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |
| `shown_top` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |
| `shown_width` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |
| `shown_height` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |

#### `self:draw_tiles(layout, atlas, shown_left, shown_top, shown_width, shown_height)`

Draws the other room's tiles that lie within `shown`, each where it lies, cut to it.

| Given | Written as | What it is |
| --- | --- | --- |
| `layout` | something of the game's own, to keep and to give back | The other room's tiles, each drawn by its own picture and never as its room's play has it. |
| `atlas` | something of the game's own, to keep and to give back | Where those pictures are drawn from. |
| `shown_left` | whole number | One of the areas shown, in this room's pixels. |
| `shown_top` | whole number | One of the areas shown, in this room's pixels. |
| `shown_width` | whole number | One of the areas shown, in this room's pixels. |
| `shown_height` | whole number | One of the areas shown, in this room's pixels. |

#### `self:layout()`

The other room's layout, read as this one is entered; null before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_layout(layout?)`

Sets it: the other room's layout, read as this one is entered; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `layout` | something of the game's own, to keep and to give back; may be left out | The other room's layout, read as this one is entered; null before. |

#### `self:atlas()`

The other room's tiles' pictures, in its own set of graphics, packed as they are first drawn; null before the room is entered.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_atlas(atlas?)`

Sets it: the other room's tiles' pictures, in its own set of graphics, packed as they are first drawn; null before the room is entered.

| Given | Written as | What it is |
| --- | --- | --- |
| `atlas` | something of the game's own, to keep and to give back; may be left out | The other room's tiles' pictures, in its own set of graphics, packed as they are first drawn; null before the room is entered. |

#### `self:backdrop_field()`

The picture behind the other room's tiles; null for none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_backdrop_field(backdrop_field?)`

Sets it: the picture behind the other room's tiles; null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `backdrop_field` | something of the game's own, to keep and to give back; may be left out | The picture behind the other room's tiles; null for none. |

### tiles_beside: what your code may give

#### `layout_file(self)`

The other room's layout, whose tiles it draws.

**Gives** text.

#### `lies_at(self)`

Where the other room's top-left corner lies, in this room's pixels.

**Gives** x: whole number, y: whole number.

#### `backdrop(self)`

The other room's backdrop, in its set of graphics (`{graphics}` in its path), laid again and again from the other room's corner behind its tiles; empty for none.

**Gives** text.

#### `shows(self)`

The areas it shows the other room within, each a rectangle in this room's pixels.

**Gives** something of the game's own, to keep and to give back.

#### `draw_backdrop(self, backdrop, shown_left, shown_top, shown_width, shown_height)`

Lays the other room's backdrop again and again from its corner, within `shown`.

| Given | Written as | What it is |
| --- | --- | --- |
| `backdrop` | something of the game's own, to keep and to give back | The picture, laid whole each time but where it is cut at the area's edge. |
| `shown_left` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |
| `shown_top` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |
| `shown_width` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |
| `shown_height` | whole number | One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is. |

#### `draw_tiles(self, layout, atlas, shown_left, shown_top, shown_width, shown_height)`

Draws the other room's tiles that lie within `shown`, each where it lies, cut to it.

| Given | Written as | What it is |
| --- | --- | --- |
| `layout` | something of the game's own, to keep and to give back | The other room's tiles, each drawn by its own picture and never as its room's play has it. |
| `atlas` | something of the game's own, to keep and to give back | Where those pictures are drawn from. |
| `shown_left` | whole number | One of the areas shown, in this room's pixels. |
| `shown_top` | whole number | One of the areas shown, in this room's pixels. |
| `shown_width` | whole number | One of the areas shown, in this room's pixels. |
| `shown_height` | whole number | One of the areas shown, in this room's pixels. |
