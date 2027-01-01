# What the game offers mods' code: item

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## item

A permanent upgrade lying in a room. It grants its item type once, when the player touches it (reaches: by their body, or by a move of it tried into the item that something beside the item stopped short), in a state that touches what lies in blocks (touches what lies in blocks), records that in progress, and asks for its message. An item is just an item: one held in a shell has a barrier around it, and one hidden in the wall is behind a block, and in both cases it cannot be seen or touched until what covers it is gone. While it lies there the block it lies in is a wall to what a way out of the room is a wall to (hold block): an item's block is solid to every enemy, and only the player passes into it. It is so until the player takes the item. Its pickup ends as its message closes, on the update it was touched: until then it is shown where it lies. Then it tells what it has to tell, shows nothing for one update, and leaves the room on the next, keeping its place in the room until it does.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### item: what you can call

#### `self:lies_untaken()`

Whether it lies in the room, covered or not, and has not been collected.

**Gives** boolean.

#### `self:tells()`

Something of the room told as its pickup ends; nothing when it names nothing.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_tells(tells)`

Sets it: something of the room told as its pickup ends; nothing when it names nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `tells` | something of the game's own, to keep and to give back | Something of the room told as its pickup ends; nothing when it names nothing. |

#### `self:tells_what()`

What tells is told.

**Gives** text.

#### `self:set_tells_what(tells_what)`

Sets it: what tells is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `tells_what` | text | What tells is told. |

#### `self:type_file()`

The data file of the item type authored here: the template of the world's layout, which play asks what lies here (item at).

**Gives** text.

#### `self:set_type_file(type_file)`

Sets it: the data file of the item type authored here: the template of the world's layout, which play asks what lies here (item at).

| Given | Written as | What it is |
| --- | --- | --- |
| `type_file` | text | The data file of the item type authored here: the template of the world's layout, which play asks what lies here (item at). |

#### `self:size()`

Its width and height, in pixels; it is centred on where it stands.

**Gives** x: whole number, y: whole number.

#### `self:set_size(x, y)`

Sets it: its width and height, in pixels; it is centred on where it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Its width and height, in pixels; it is centred on where it stands. Across. |
| `y` | whole number | Its width and height, in pixels; it is centred on where it stands. Down. |

#### `self:type()`

The item's type.

**Gives** something of the game's own, to keep and to give back.

#### `self:area()`

The pixels the item covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:is_covered()`

Whether something covers the item, so that it can be neither seen nor touched: terrain, or a barrier that stands over it and has not finished opening, however passable the barrier is as it opens.

**Gives** boolean.

#### `self:lies_in_shell()`

Whether it lies in a shell: a barrier's solid part stands over it, opened or not, as it does over an item held in a container and over no item in the open or hidden in scenery. It is collected as its type has one so held (in shell).

**Gives** boolean.

#### `self:finish_after_messages()`

Ends its pickup, once every message shown for it has been read.

#### `self:stage()`

How far its pickup has gone since the room was set up; none before it is in a room, where it lies.

**Gives** the name of the state it is in or nil.

#### `self:type_field()`

What it is, by the world's layout and not by type file; null before it enters its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_type_field(type_field?)`

Sets it: what it is, by the world's layout and not by type file; null before it enters its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `type_field` | something of the game's own, to keep and to give back; may be left out | What it is, by the world's layout and not by type file; null before it enters its room. |

#### `self:held()`

The block it holds while it lies in the room; none once it is taken.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_held(left?, top?, width?, height?)`

Sets it: the block it holds while it lies in the room; none once it is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The block it holds while it lies in the room; none once it is taken. |
| `top` | whole number; may be left out | The block it holds while it lies in the room; none once it is taken. |
| `width` | whole number; may be left out | The block it holds while it lies in the room; none once it is taken. |
| `height` | whole number; may be left out | The block it holds while it lies in the room; none once it is taken. |

### item: what your code may give

#### `lies_untaken(self)`

Whether it lies in the room, covered or not, and has not been collected.

**Gives** boolean.

#### `tells(self)`

Something of the room told as its pickup ends; nothing when it names nothing.

**Gives** something of the game's own, to keep and to give back.

#### `tells_what(self)`

What tells is told.

**Gives** text.

#### `type_file(self)`

The data file of the item type authored here: the template of the world's layout, which play asks what lies here (item at).

**Gives** text.

#### `size(self)`

Its width and height, in pixels; it is centred on where it stands.

**Gives** x: whole number, y: whole number.

#### `type(self)`

The item's type.

**Gives** something of the game's own, to keep and to give back.

#### `area(self)`

The pixels the item covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `is_covered(self)`

Whether something covers the item, so that it can be neither seen nor touched: terrain, or a barrier that stands over it and has not finished opening, however passable the barrier is as it opens.

**Gives** boolean.

#### `lies_in_shell(self)`

Whether it lies in a shell: a barrier's solid part stands over it, opened or not, as it does over an item held in a container and over no item in the open or hidden in scenery. It is collected as its type has one so held (in shell).

**Gives** boolean.

#### `is_struck_by(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, square_left, square_top, square_width, square_height)`

Whether `hit`, striking the room's blocks in `square`, strikes it as it strikes the block it lies in: it lies there untaken and uncovered, the square overlaps it at all, and its type is struck by a kind the hit carries (struck by).

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `square_left` | whole number | Where it strikes, in the room's pixels. |
| `square_top` | whole number | Where it strikes, in the room's pixels. |
| `square_width` | whole number | Where it strikes, in the room's pixels. |
| `square_height` | whole number | Where it strikes, in the room's pixels. |

**Gives** boolean: whether it is struck.

#### `finish_after_messages(self)`

Ends its pickup, once every message shown for it has been read.
