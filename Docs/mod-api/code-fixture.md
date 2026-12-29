# What the game offers mods' code: fixture

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## fixture

A thing that stands in a room and is only seen: a statue, a frame, a column, a shaft's lining. It is one thing with a picture of its own, placed in the room as any thing is, and no part of the room's tiles. It shows the timeline of its data file named by look, played from its first step as it enters the room and stepped once an update with the room's objects; a still thing's is one step. Nothing of play reads it: what is solid where it stands is the room's layout's to say.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### fixture: what you can call

#### `self:look()`

The timeline of its data file that it shows.

**Gives** text.

#### `self:set_look(look)`

Sets it: the timeline of its data file that it shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The timeline of its data file that it shows. |

#### `self:shown_while_changed()`

The change to the room's layout it is shown only while applied, by the change's name; empty for none.

**Gives** text.

#### `self:set_shown_while_changed(shown_while_changed)`

Sets it: the change to the room's layout it is shown only while applied, by the change's name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_while_changed` | text | The change to the room's layout it is shown only while applied, by the change's name; empty for none. |

#### `self:hidden_while_changed()`

The changes to the room's layout it is hidden while any of is applied, by their names; empty for none.

**Gives** table, a list of text.

#### `self:set_hidden_while_changed(hidden_while_changed)`

Sets it: the changes to the room's layout it is hidden while any of is applied, by their names; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden_while_changed` | table, a list of text | The changes to the room's layout it is hidden while any of is applied, by their names; empty for none. |

#### `self:doorway_of()`

The way out of the room, by name, that it is the doorway of; empty for none. Where the world's layout leads that way nowhere the room walls it up (room), and this goes with it, as the door's cap does.

**Gives** text.

#### `self:set_doorway_of(doorway_of)`

Sets it: the way out of the room, by name, that it is the doorway of; empty for none. Where the world's layout leads that way nowhere the room walls it up (room), and this goes with it, as the door's cap does.

| Given | Written as | What it is |
| --- | --- | --- |
| `doorway_of` | text | The way out of the room, by name, that it is the doorway of; empty for none. Where the world's layout leads that way nowhere the room walls it up (room), and this goes with it, as the door's cap does. |

#### `self:recoloured_parts()`

Every part of it that shows colours, which change with the room's.

**Gives** something of the game's own, to keep and to give back.

#### `self:show_where_the_layout_says()`

Shows or hides it by the changes to the room's layout it goes by.

### fixture: what your code may give

#### `look(self)`

The timeline of its data file that it shows.

**Gives** text.

#### `shown_while_changed(self)`

The change to the room's layout it is shown only while applied, by the change's name; empty for none.

**Gives** text.

#### `hidden_while_changed(self)`

The changes to the room's layout it is hidden while any of is applied, by their names; empty for none.

**Gives** table, a list of text.

#### `doorway_of(self)`

The way out of the room, by name, that it is the doorway of; empty for none. Where the world's layout leads that way nowhere the room walls it up (room), and this goes with it, as the door's cap does.

**Gives** text.

#### `recoloured_parts(self)`

Every part of it that shows colours, which change with the room's.

**Gives** something of the game's own, to keep and to give back.

#### `show_where_the_layout_says(self)`

Shows or hides it by the changes to the room's layout it goes by.
