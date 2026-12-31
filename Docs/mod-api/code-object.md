# What the game offers mods' code: object

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## object

A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### object: what you can call

#### `self:lit()`

The pixels the light it carries reaches, about its place (light); null for one that carries none. A kind whose light is put out and lit says when.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:let_go_of_all()`

Lets go of every hold it has on the player, as it is taken out of its room (remove).

#### `self:new_tether(tether)`

Keeps `tether` as a tether of this object's on the player, as an enemy keeps one (new tether): it is ended, if it ties, as the object leaves its room, and as the player does. A hit that lands on the object is the object's to give it (take hit). Returns the tether.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which ties no one yet. |

**Gives** something of the game's own, to keep and to give back: the same tether, kept.

#### `self:new_hold(hold)`

Keeps `hold` as a hold of this object's on the player, as an enemy keeps one (new hold): it is let go, if it holds, as the object leaves its room, and as the player does. Returns the hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which has not begun. |

**Gives** something of the game's own, to keep and to give back: the same hold, kept.

#### `self:data_file()`

The data file its values are read from (values); none for a kind that takes nothing from one, as an item, which reads its item type, and a map station do: it keeps its kind's own values and reads nothing.

**Gives** text.

#### `self:set_data_file(data_file)`

Sets it: the data file its values are read from (values); none for a kind that takes nothing from one, as an item, which reads its item type, and a map station do: it keeps its kind's own values and reads nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file its values are read from (values); none for a kind that takes nothing from one, as an item, which reads its item type, and a map station do: it keeps its kind's own values and reads nothing. |

#### `self:code()`

The file of a mod's code whose functions take the place of its own, by its path in the mod, given where it is placed: for this one alone, in place of what its data file names. Empty for what its data file names.

**Gives** text.

#### `self:set_code(code)`

Sets it: the file of a mod's code whose functions take the place of its own, by its path in the mod, given where it is placed: for this one alone, in place of what its data file names. Empty for what its data file names.

| Given | Written as | What it is |
| --- | --- | --- |
| `code` | text | The file of a mod's code whose functions take the place of its own, by its path in the mod, given where it is placed: for this one alone, in place of what its data file names. Empty for what its data file names. |

#### `self:values()`

The values its data file gives it, of the class its own kind reads (new values).

**Gives** something of the game's own, to keep and to give back.

#### `self:new_values()`

A set of values of the class its kind reads its data file as: a kind with values of its own makes its own.

**Gives** something of the game's own, to keep and to give back: the values, all as they are where the data file gives none.

#### `self:present_when()`

The condition it is in its room by, asked as the room is set up; none for a thing that is always there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_present_when(present_when?)`

Sets it: the condition it is in its room by, asked as the room is set up; none for a thing that is always there.

| Given | Written as | What it is |
| --- | --- | --- |
| `present_when` | something of the game's own, to keep and to give back; may be left out | The condition it is in its room by, asked as the room is set up; none for a thing that is always there. |

#### `self:remembered_as()`

The name this thing is remembered by in progress, when what happens to it must outlast the room; empty when nothing about it is remembered. Unique across the whole game.

**Gives** text.

#### `self:set_remembered_as(remembered_as)`

Sets it: the name this thing is remembered by in progress, when what happens to it must outlast the room; empty when nothing about it is remembered. Unique across the whole game.

| Given | Written as | What it is |
| --- | --- | --- |
| `remembered_as` | text | The name this thing is remembered by in progress, when what happens to it must outlast the room; empty when nothing about it is remembered. Unique across the whole game. |

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:id()`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:configuration()`

What the settings it reads are read from (configuration attribute): the configuration of the game it is in.

**Gives** something of the game's own, to keep and to give back.

#### `self:is_remembered()`

Whether progress remembers this thing's fact.

**Gives** boolean.

#### `self:read_definition(content)`

Reads its values from its data file, as `content` gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The files as its room reads them, with any mods laid over them. |

#### `self:enter_room(room)`

Takes its place in a room: it reads its data and gives its pictures theirs.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `self:glows_faintly()`

Whether its visuals glow faintly all over, but for what glows of them already (add faint to), as an enemy's do: a creature's.

**Gives** boolean.

#### `self:read_values(content)`

Takes from its values, once they are read, what it keeps of them in forms of its own. A kind that keeps more of its own values takes them here too, after its base.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The files as its room reads them, for what its values name by a path. |

#### `self:on_enter_room()`

Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.

#### `self:turns_with_enemies()`

Whether this one takes its turn among the enemies, as where it is placed says.

**Gives** boolean.

#### `self:set_turns_with_enemies(turns_with_enemies)`

Sets it: whether this one takes its turn among the enemies, as where it is placed says.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns_with_enemies` | boolean | Whether this one takes its turn among the enemies, as where it is placed says. |

#### `self:turns_only_in_view()`

Whether, taking its turn among the enemies, it takes one only while its place lies within the window the room's enemies take their turns in (the view widened as the game's definition says, and to either side by turn half width), as an enemy that is not always active does: outside it, it stands as it was.

**Gives** boolean.

#### `self:set_turns_only_in_view(turns_only_in_view)`

Sets it: whether, taking its turn among the enemies, it takes one only while its place lies within the window the room's enemies take their turns in (the view widened as the game's definition says, and to either side by turn half width), as an enemy that is not always active does: outside it, it stands as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns_only_in_view` | boolean | Whether, taking its turn among the enemies, it takes one only while its place lies within the window the room's enemies take their turns in (the view widened as the game's definition says, and to either side by turn half width), as an enemy that is not always active does: outside it, it stands as it was. |

#### `self:turn_half_width()`

For one that takes its turn only in view: how far to either side of its place the window is widened for it.

**Gives** whole number.

#### `self:set_turn_half_width(turn_half_width)`

Sets it: for one that takes its turn only in view: how far to either side of its place the window is widened for it.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_half_width` | whole number | For one that takes its turn only in view: how far to either side of its place the window is widened for it. |

#### `self:acts_with_enemies()`

Whether it takes its turn among the enemies, in the order all joined the room: before the player moves, and held still with the enemies. Every other object takes its turn with the room's objects, after the player and the projectiles. A kind that always does says so itself; any other does where its placing says so.

**Gives** boolean.

#### `self:take_turn()`

Plays one update of the object.

#### `self:meet_player()`

Finds what the player has done to the object on this update, as the room's objects are about to take their turns, whether or not they are held still (objects): a touch is found in their movement at once, though what follows from it waits for the object's own turn.

#### `self:on_meet_player()`

What this object finds of the player on this update (meet player): nothing, unless a kind says so.

#### `self:on_step()`

This object's own behaviour for one update.

#### `self:sound(sound, channel?)`

Asks for a sound from where it stands; nothing for no name.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `channel` | text; may be left out | The channel it is heard on; the room objects' own when not given. |

#### `self:remember()`

Records this thing's fact in progress, if it is remembered.

#### `self:shown_look()`

What plays the look it shows on its visuals (show look); null while it plays none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shown_look(shown_look?)`

Sets it: what plays the look it shows on its visuals (show look); null while it plays none.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_look` | something of the game's own, to keep and to give back; may be left out | What plays the look it shows on its visuals (show look); null while it plays none. |

#### `self:show_look(timeline)`

Starts `timeline` as the look it shows, from its first picture, and shows that on each of its visuals.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | something of the game's own, to keep and to give back | The timeline to show. |

#### `self:show_no_look()`

Plays no look from here on. Its visuals stay as they are.

#### `self:step_shown_look()`

Moves the look it shows on by one update and shows where it has come to. Returns the cues reached, for the kind to act on; none where it plays no look.

**Gives** table, a list of text: the cues reached, in order.

#### `self:step_look_with_no_cues()`

Moves the look it shows on by one update, as step shown look does, for a kind that knows no cue: one reached is an error.

#### `self:show_look_now()`

Shows on each of its visuals the picture its look has come to.

#### `self:show_position()`

Puts its node where it is, so that it is drawn there.

#### `self:holds_on_player()`

The holds it has on the player, each let go as it leaves its room.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:tethers_on_player()`

The tethers it has on the player, each ended as it leaves its room.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:values_field()`

Its values, read as it enters its room; null before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_values_field(values_field?)`

Sets it: its values, read as it enters its room; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_field` | something of the game's own, to keep and to give back; may be left out | Its values, read as it enters its room; null before. |

#### `self:room_field()`

The room it has entered; null before.

**Gives** room or nil.

#### `self:set_room_field(room_field?)`

Sets it: the room it has entered; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_field` | room; may be left out | The room it has entered; null before. |

### object: what your code may give

#### `lit(self)`

The pixels the light it carries reaches, about its place (light); null for one that carries none. A kind whose light is put out and lit says when.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `let_go_of_all(self)`

Lets go of every hold it has on the player, as it is taken out of its room (remove).

#### `new_tether(self, tether)`

Keeps `tether` as a tether of this object's on the player, as an enemy keeps one (new tether): it is ended, if it ties, as the object leaves its room, and as the player does. A hit that lands on the object is the object's to give it (take hit). Returns the tether.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which ties no one yet. |

**Gives** something of the game's own, to keep and to give back: the same tether, kept.

#### `new_hold(self, hold)`

Keeps `hold` as a hold of this object's on the player, as an enemy keeps one (new hold): it is let go, if it holds, as the object leaves its room, and as the player does. Returns the hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which has not begun. |

**Gives** something of the game's own, to keep and to give back: the same hold, kept.

#### `data_file(self)`

The data file its values are read from (values); none for a kind that takes nothing from one, as an item, which reads its item type, and a map station do: it keeps its kind's own values and reads nothing.

**Gives** text.

#### `code(self)`

The file of a mod's code whose functions take the place of its own, by its path in the mod, given where it is placed: for this one alone, in place of what its data file names. Empty for what its data file names.

**Gives** text.

#### `values(self)`

The values its data file gives it, of the class its own kind reads (new values).

**Gives** something of the game's own, to keep and to give back.

#### `new_values(self)`

A set of values of the class its kind reads its data file as: a kind with values of its own makes its own.

**Gives** something of the game's own, to keep and to give back: the values, all as they are where the data file gives none.

#### `present_when(self)`

The condition it is in its room by, asked as the room is set up; none for a thing that is always there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `remembered_as(self)`

The name this thing is remembered by in progress, when what happens to it must outlast the room; empty when nothing about it is remembered. Unique across the whole game.

**Gives** text.

#### `position(self)`

Where it is, exactly.

**Gives** x: number, y: number.

#### `id(self)`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `room(self)`

The room it is in.

**Gives** room.

#### `configuration(self)`

What the settings it reads are read from (configuration attribute): the configuration of the game it is in.

**Gives** something of the game's own, to keep and to give back.

#### `is_remembered(self)`

Whether progress remembers this thing's fact.

**Gives** boolean.

#### `read_definition(self, content)`

Reads its values from its data file, as `content` gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The files as its room reads them, with any mods laid over them. |

#### `enter_room(self, room)`

Takes its place in a room: it reads its data and gives its pictures theirs.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `glows_faintly(self)`

Whether its visuals glow faintly all over, but for what glows of them already (add faint to), as an enemy's do: a creature's.

**Gives** boolean.

#### `read_values(self, content)`

Takes from its values, once they are read, what it keeps of them in forms of its own. A kind that keeps more of its own values takes them here too, after its base.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The files as its room reads them, for what its values name by a path. |

#### `on_enter_room(self)`

Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.

#### `turns_with_enemies(self)`

Whether this one takes its turn among the enemies, as where it is placed says.

**Gives** boolean.

#### `turns_only_in_view(self)`

Whether, taking its turn among the enemies, it takes one only while its place lies within the window the room's enemies take their turns in (the view widened as the game's definition says, and to either side by turn half width), as an enemy that is not always active does: outside it, it stands as it was.

**Gives** boolean.

#### `turn_half_width(self)`

For one that takes its turn only in view: how far to either side of its place the window is widened for it.

**Gives** whole number.

#### `acts_with_enemies(self)`

Whether it takes its turn among the enemies, in the order all joined the room: before the player moves, and held still with the enemies. Every other object takes its turn with the room's objects, after the player and the projectiles. A kind that always does says so itself; any other does where its placing says so.

**Gives** boolean.

#### `take_turn(self)`

Plays one update of the object.

#### `meet_player(self)`

Finds what the player has done to the object on this update, as the room's objects are about to take their turns, whether or not they are held still (objects): a touch is found in their movement at once, though what follows from it waits for the object's own turn.

#### `on_meet_player(self)`

What this object finds of the player on this update (meet player): nothing, unless a kind says so.

#### `on_step(self)`

This object's own behaviour for one update.

#### `sound(self, sound, channel)`

Asks for a sound from where it stands; nothing for no name.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `channel` | text | The channel it is heard on; the room objects' own when not given. |

#### `remember(self)`

Records this thing's fact in progress, if it is remembered.

#### `shown_look(self)`

What plays the look it shows on its visuals (show look); null while it plays none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `show_look(self, timeline)`

Starts `timeline` as the look it shows, from its first picture, and shows that on each of its visuals.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | something of the game's own, to keep and to give back | The timeline to show. |

#### `show_no_look(self)`

Plays no look from here on. Its visuals stay as they are.

#### `step_shown_look(self)`

Moves the look it shows on by one update and shows where it has come to. Returns the cues reached, for the kind to act on; none where it plays no look.

**Gives** table, a list of text: the cues reached, in order.

#### `step_look_with_no_cues(self)`

Moves the look it shows on by one update, as step shown look does, for a kind that knows no cue: one reached is an error.

#### `show_look_now(self)`

Shows on each of its visuals the picture its look has come to.

#### `show_position(self)`

Puts its node where it is, so that it is drawn there.
