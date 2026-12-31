# What the game offers mods' code: online

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## online

A mod's online code: the file `code/online/` and the mod's id, `.luau`, run because the mod is on, one for each such mod. It is stepped once each update on the game's own clock, in every mode, in the menus, on the pause screen and between rooms as much as in play, so that it may keep a connection alive; it is told what came over its connection as it is stepped, before `step`. Its code takes the place of any member it has a function for. It reaches its host and its store only once the player has allowed the mod them, and it shares text with the mod's looks, which see the game, by key (`share`, `shared`), so that what a look sees may be sent, and what is received drawn. Nothing of play is reached from it, and it is not run while play is held to the game's own, nor while a recording is played.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### online: what you can call

#### `self:step()`

One update has been played, whatever mode it was played in: what keeps going, keeps going.

#### `self:on_opened()`

The socket opened by `open` is open, and may be sent messages.

#### `self:on_message(text)`

A message came over the socket.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The message. |

#### `self:on_reply(request, status, text)`

The answer to a request came.

| Given | Written as | What it is |
| --- | --- | --- |
| `request` | whole number | The request's number, as `request` gave it. |
| `status` | whole number | The answer's HTTP status, a redirect's among them, which is not followed; 0 where the host could not be reached. |
| `text` | text | The answer's body, or why there is none. |

#### `self:on_closed(reason)`

The socket closed, or could not be opened.

| Given | Written as | What it is |
| --- | --- | --- |
| `reason` | text | Why, as the host or the game says. |

#### `self:on_typing(text)`

The words the player types, as `ask_text` asked, changed: given as they are now, for the mod's looks to draw.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The words as they are now. |

#### `self:on_text(text)`

The player entered the words `ask_text` asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The words. |

#### `self:on_text_cancelled()`

The player put away the typing `ask_text` asked for, without entering the words.

#### `self:ask_text(typed?)`

Asks the player to type words, as a line of chat, over whatever is shown: the keys or a touch screen's keyboard go to them, and play and the menus are given no input until they are entered or put away. They are not drawn by the game: `on_typing` is told them as they change, for the mod's looks to draw, and `on_text` or `on_text_cancelled` how it ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `typed` | text; may be left out | The words there to begin with; none for none. |

#### `self:stop_text()`

Puts away the typing `ask_text` asked for, where the player is typing, with nothing told.

#### `self:on_fact_recorded(fact)`

A fact was recorded in the game's progress since the code was last stepped: an item taken, a door opened, a boss beaten, a block broken that is remembered, as the game records them, or one the code recorded itself. Told after the update it was recorded in, never within it.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact. |

#### `self:on_enemy_hurt(id, damage)`

An enemy of the room in play lost health since the code was last stepped, however it was hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The enemy's id. |
| `damage` | whole number | How much health it lost. |

#### `self:room_in_play()`

The room play is in now, as code that plays is given it, with its enemies and its things by their ids; none while no room is in play.

**Gives** room or nil.

#### `self:facts()`

The facts recorded in the game's progress, which the saved game keeps: the items taken, the doors opened, the bosses beaten and the rest.

**Gives** table, a list of text.

#### `self:has_fact(fact)`

Whether `fact` is recorded in the game's progress.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact. |

**Gives** boolean: whether it is.

#### `self:record_fact(fact)`

Records `fact` in the game's progress, which the saved game keeps, as what another game played with this one recorded: what goes by the fact goes by it from now on.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact. |

#### `self:is_explored(area, column, row)`

Whether the cell `column`, `row` of `area`'s map has been explored.

| Given | Written as | What it is |
| --- | --- | --- |
| `area` | text | The area, by its name. |
| `column` | whole number | The cell's column. |
| `row` | whole number | The cell's row. |

**Gives** boolean: whether it has.

#### `self:give_item(equipment)`

Gives the player the piece of equipment `equipment`, as one taken in another game played with this one is.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name. |

#### `self:damage_enemy(id, damage)`

Takes `damage` from the health of the enemy of the room in play whose id is `id`, as another game played with this one hurt it, and has it die where that empties it. Gives whether it was there to be hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The enemy's id. |
| `damage` | whole number | How much health it loses, 0 or more. |

**Gives** boolean: whether the enemy is in the room in play.

#### `self:tell(id, what)`

Tells the thing of the room in play whose id is `id` `what`, as a trigger does: a gate or a door to "open". Gives whether it was there to be told.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The thing's id. |
| `what` | text | What it is told. |

**Gives** boolean: whether the thing is in the room in play.

#### `self:break_block(id)`

Breaks every intact block of the tile whose id is `id` in the room in play, as one broken in another game played with this one; gives how many broke.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The block's id. |

**Gives** whole number: how many blocks broke; none where no room is in play, or the id is of another room's tile.

#### `self:move_player(room, at, down?)`

Moves the player to `room` at once, with no passage between, for an event shared by players: given one value more, to the entry point of that name, any thing the room's file places; given two, to that place in the room's pixels, the middle of her body. Done as the update ends, whatever is shown then: when is the mod's to say. She arrives at rest, in the pose at rest, facing as she faced, and the cell she comes to is explored. It fails only where it cannot be done: no such room, no such thing in it, or a place outside it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room's file, by its path, as a room's own `scene` names it. |
| `at` | any value | The entry point's name, given alone; or how far across the room, given with how far down. |
| `down` | whole number; may be left out | How far down the room, given with how far across; none for an entry point. |

#### `self:open(path)`

Opens a socket to the mod's host at `path`, over `wss`, in place of any open: `on_opened` is called as it opens, and `on_closed` if it cannot be.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The path on the host, beginning with '/'. |

#### `self:send(text)`

Sends `text` over the open socket: no more bytes, nor more a second, than the mod's caps allow.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The message. |

#### `self:close()`

Closes the socket; `on_closed` is called.

#### `self:request(method, path, body?)`

Asks the mod's host `method` `path` over `https`: `on_reply` is called with its answer, by the number given here.

| Given | Written as | What it is |
| --- | --- | --- |
| `method` | text | GET, POST, PUT, PATCH or DELETE. |
| `path` | text | The path on the host, beginning with '/'. |
| `body` | text; may be left out | What is sent, as JSON text; none to send none. |

**Gives** whole number: the request's number.

#### `self:stored(key)`

What the mod's store holds under `key`; none for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |

**Gives** text or nil: what is kept.

#### `self:store(key, value?)`

Keeps `value` under `key` in the mod's store, which is written at once: no more bytes in all than its manifest gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key, not empty. |
| `value` | text; may be left out | What is kept; none to keep nothing under it. |

#### `self:share(key, value?)`

Shares `value` under `key` with the mod's looks, which read it by `shared`.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |
| `value` | text; may be left out | What is shared; none to share nothing under it. |

#### `self:shared(key)`

What the mod's online code or one of its looks shares under `key`; none for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |

**Gives** text or nil: what is shared.

### online: what your code may give

#### `step(self)`

One update has been played, whatever mode it was played in: what keeps going, keeps going.

#### `on_opened(self)`

The socket opened by `open` is open, and may be sent messages.

#### `on_message(self, text)`

A message came over the socket.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The message. |

#### `on_reply(self, request, status, text)`

The answer to a request came.

| Given | Written as | What it is |
| --- | --- | --- |
| `request` | whole number | The request's number, as `request` gave it. |
| `status` | whole number | The answer's HTTP status, a redirect's among them, which is not followed; 0 where the host could not be reached. |
| `text` | text | The answer's body, or why there is none. |

#### `on_closed(self, reason)`

The socket closed, or could not be opened.

| Given | Written as | What it is |
| --- | --- | --- |
| `reason` | text | Why, as the host or the game says. |

#### `on_typing(self, text)`

The words the player types, as `ask_text` asked, changed: given as they are now, for the mod's looks to draw.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The words as they are now. |

#### `on_text(self, text)`

The player entered the words `ask_text` asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The words. |

#### `on_text_cancelled(self)`

The player put away the typing `ask_text` asked for, without entering the words.

#### `ask_text(self, typed?)`

Asks the player to type words, as a line of chat, over whatever is shown: the keys or a touch screen's keyboard go to them, and play and the menus are given no input until they are entered or put away. They are not drawn by the game: `on_typing` is told them as they change, for the mod's looks to draw, and `on_text` or `on_text_cancelled` how it ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `typed` | text; may be left out | The words there to begin with; none for none. |

#### `stop_text(self)`

Puts away the typing `ask_text` asked for, where the player is typing, with nothing told.

#### `on_fact_recorded(self, fact)`

A fact was recorded in the game's progress since the code was last stepped: an item taken, a door opened, a boss beaten, a block broken that is remembered, as the game records them, or one the code recorded itself. Told after the update it was recorded in, never within it.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact. |

#### `on_enemy_hurt(self, id, damage)`

An enemy of the room in play lost health since the code was last stepped, however it was hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The enemy's id. |
| `damage` | whole number | How much health it lost. |

#### `room_in_play(self)`

The room play is in now, as code that plays is given it, with its enemies and its things by their ids; none while no room is in play.

**Gives** room or nil.

#### `facts(self)`

The facts recorded in the game's progress, which the saved game keeps: the items taken, the doors opened, the bosses beaten and the rest.

**Gives** table, a list of text.

#### `has_fact(self, fact)`

Whether `fact` is recorded in the game's progress.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact. |

**Gives** boolean: whether it is.

#### `record_fact(self, fact)`

Records `fact` in the game's progress, which the saved game keeps, as what another game played with this one recorded: what goes by the fact goes by it from now on.

| Given | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact. |

#### `is_explored(self, area, column, row)`

Whether the cell `column`, `row` of `area`'s map has been explored.

| Given | Written as | What it is |
| --- | --- | --- |
| `area` | text | The area, by its name. |
| `column` | whole number | The cell's column. |
| `row` | whole number | The cell's row. |

**Gives** boolean: whether it has.

#### `give_item(self, equipment)`

Gives the player the piece of equipment `equipment`, as one taken in another game played with this one is.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name. |

#### `damage_enemy(self, id, damage)`

Takes `damage` from the health of the enemy of the room in play whose id is `id`, as another game played with this one hurt it, and has it die where that empties it. Gives whether it was there to be hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The enemy's id. |
| `damage` | whole number | How much health it loses, 0 or more. |

**Gives** boolean: whether the enemy is in the room in play.

#### `tell(self, id, what)`

Tells the thing of the room in play whose id is `id` `what`, as a trigger does: a gate or a door to "open". Gives whether it was there to be told.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The thing's id. |
| `what` | text | What it is told. |

**Gives** boolean: whether the thing is in the room in play.

#### `break_block(self, id)`

Breaks every intact block of the tile whose id is `id` in the room in play, as one broken in another game played with this one; gives how many broke.

| Given | Written as | What it is |
| --- | --- | --- |
| `id` | whole number | The block's id. |

**Gives** whole number: how many blocks broke; none where no room is in play, or the id is of another room's tile.

#### `move_player(self, room, at, down?)`

Moves the player to `room` at once, with no passage between, for an event shared by players: given one value more, to the entry point of that name, any thing the room's file places; given two, to that place in the room's pixels, the middle of her body. Done as the update ends, whatever is shown then: when is the mod's to say. She arrives at rest, in the pose at rest, facing as she faced, and the cell she comes to is explored. It fails only where it cannot be done: no such room, no such thing in it, or a place outside it.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | text | The room's file, by its path, as a room's own `scene` names it. |
| `at` | any value | The entry point's name, given alone; or how far across the room, given with how far down. |
| `down` | whole number; may be left out | How far down the room, given with how far across; none for an entry point. |

#### `open(self, path)`

Opens a socket to the mod's host at `path`, over `wss`, in place of any open: `on_opened` is called as it opens, and `on_closed` if it cannot be.

| Given | Written as | What it is |
| --- | --- | --- |
| `path` | text | The path on the host, beginning with '/'. |

#### `send(self, text)`

Sends `text` over the open socket: no more bytes, nor more a second, than the mod's caps allow.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The message. |

#### `close(self)`

Closes the socket; `on_closed` is called.

#### `request(self, method, path, body?)`

Asks the mod's host `method` `path` over `https`: `on_reply` is called with its answer, by the number given here.

| Given | Written as | What it is |
| --- | --- | --- |
| `method` | text | GET, POST, PUT, PATCH or DELETE. |
| `path` | text | The path on the host, beginning with '/'. |
| `body` | text; may be left out | What is sent, as JSON text; none to send none. |

**Gives** whole number: the request's number.

#### `stored(self, key)`

What the mod's store holds under `key`; none for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |

**Gives** text or nil: what is kept.

#### `store(self, key, value?)`

Keeps `value` under `key` in the mod's store, which is written at once: no more bytes in all than its manifest gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key, not empty. |
| `value` | text; may be left out | What is kept; none to keep nothing under it. |

#### `share(self, key, value?)`

Shares `value` under `key` with the mod's looks, which read it by `shared`.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |
| `value` | text; may be left out | What is shared; none to share nothing under it. |

#### `shared(self, key)`

What the mod's online code or one of its looks shares under `key`; none for nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `key` | text | The key. |

**Gives** text or nil: what is shared.
