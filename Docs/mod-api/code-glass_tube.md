# What the game offers mods' code: glass_tube

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## glass_tube

The glass tube of Maridia. It shows its glass, one picture, until it bursts; what is solid of it is the room's layout's to say. The mouths of the pipe it joins, whole and then torn, are things of their own, which the room shows by the change to its layout that opens the tube. Only a power bomb harms it. Once one has gone off against it, the next thing Samus does starts it cracking: she is held where she is, the crack spreads, and the tube bursts into shards and bubbles, shaking the room. From then on it is broken for good and the water is in. The shards and bubbles are its own, and it stays until the last of them is gone: a shard flies out and then sinks, swaying along an arc; a bubble rises, and sways as it goes. Each draws a random number for where its sway starts as it begins to sway. A shard is shown on every update, and one the cartridge shows by turns at its own column and mirrored across the tube is shown at both at once. A shard is taken away once it is far enough below the view.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### glass_tube: what you can call

#### `self:look_name()`

What a look draws it by: its definition's file's name, `glass_tube`.

**Gives** text.

#### `self:seen()`

What a look sees of it.

**Gives** something of the game's own, to keep and to give back.

#### `self:show_own(shown)`

Its pieces' pictures are shown, or made clear, as the look that draws in its place has it: made clear, they go on being stepped and moved as ever, and a piece let out from then is made clear too.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | False while a look draws in its place. |

#### `self:shard_visuals()`

The visuals of its shards, each and its mirror image across the tube, in the order they were let out.

**Gives** something of the game's own, to keep and to give back.

#### `self:water()`

The water the tube holds back.

**Gives** something of the game's own, to keep and to give back.

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: whole, as it is until it is broken: its intact picture on each of its visuals.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:is_hit_by(side)`

Whether hits of a side can land on it now: not the enemies', and only while it is whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `self:is_of_the_room()`

Its glass is a wall of the room, and what is solid of it the room's blocks.

**Gives** boolean.

#### `self:let_out(is_shard, timeline_file, from_x, from_y, speed_x, speed_y, mirror_span?)`

Lets out a shard or a bubble at `from`, going at `speed`. It shows nothing until its first update, the one after the burst, plays its timeline's first step.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_shard` | boolean | Whether it is a shard, and not a bubble. |
| `timeline_file` | text | Where its timeline lies in the assets tree. |
| `from_x` | number | From where the tube stands. Across. |
| `from_y` | number | From where the tube stands. Down. |
| `speed_x` | number | In pixels an update; a bubble goes at it only once its timeline has it rise. Across. |
| `speed_y` | number | In pixels an update; a bubble goes at it only once its timeline has it rise. Down. |
| `mirror_span` | whole number; may be left out | Twice the column of the room it is mirrored across; null for one with no mirror image. |

#### `self:step_pieces()`

Plays an update of each of its pieces in turn, and takes away those that are gone.

#### `self:step_piece(piece)`

Plays one update of a piece: it moves, and a shard far enough below the view is taken away before its turn to be shown, as the cartridge's moves come before its animations; then its timeline's cues are acted on and it is shown. Returns whether it is still there.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece` | something of the game's own, to keep and to give back | A shard or bubble let out and not yet gone. |

**Gives** boolean: true while the piece is still there.

#### `self:move(piece)`

Moves a piece an update as it moves now.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece` | something of the game's own, to keep and to give back | Whose place is changed, and its sway's step moved on while it sways. |

#### `self:sway_speed(sway)`

How far across a piece sways an update at a step of its sway: a quarter of the cartridge's sine there, in 256ths of a pixel, rounded down. The cartridge keeps the step it reads to the turn's second and fourth quarters: one in the first or third is read a quarter turn on.

| Given | Written as | What it is |
| --- | --- | --- |
| `sway` | whole number | The step, 0 to 255, a whole turn being 256. |

**Gives** number: how far, in pixels; less than nothing for leftward.

#### `self:show_piece(piece)`

Shows a piece where it is, at its own column, and at its mirror image across the tube while it is reflected.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece` | something of the game's own, to keep and to give back | Shown in its timeline's picture now; a reflected one must be one with a mirror image. |

#### `self:leave(effect, mirrored)`

Leaves an effect in the room at the crack, which goes on by itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | Where its timeline lies in the assets tree; empty for none. |
| `mirrored` | boolean | Whether it is shown mirrored left to right about the crack. |

#### `self:show(picture)`

Shows one of its own pictures; its pieces' visuals show theirs.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The tube whole, cracking or burst, by its path in the assets tree. |

#### `self:crack_at()`

Where the crack starts, from where the tube stands, in pixels (crack at); nowhere until its data is read.

**Gives** x: number, y: number.

#### `self:set_crack_at(x, y)`

Sets it: where the crack starts, from where the tube stands, in pixels (crack at); nowhere until its data is read.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the crack starts, from where the tube stands, in pixels (crack at); nowhere until its data is read. Across. |
| `y` | number | Where the crack starts, from where the tube stands, in pixels (crack at); nowhere until its data is read. Down. |

#### `self:shard_timelines()`

The files of its shards' timelines, in the order of shard flights; none until its data is read.

**Gives** table, a list of text.

#### `self:pieces()`

Its shards and bubbles still there, in the order they were let out; none before it bursts.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:phase()`

What has become of it so far, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:hold()`

The hold it has on Samus while it breaks.

**Gives** something of the game's own, to keep and to give back.

#### `self:timer()`

How many updates are left of its cracking, or of its lying burst.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many updates are left of its cracking, or of its lying burst.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many updates are left of its cracking, or of its lying burst. |

#### `self:shows_own()`

Whether its pieces' pictures are shown, not made clear for a look drawn in its place.

**Gives** boolean.

#### `self:set_shows_own(shows_own)`

Sets it: whether its pieces' pictures are shown, not made clear for a look drawn in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_own` | boolean | Whether its pieces' pictures are shown, not made clear for a look drawn in its place. |

#### `self:seen_field()`

What a look that draws in its place sees of it, once asked.

**Gives** seen_glass_tube or nil.

#### `self:set_seen_field(seen_field?)`

Sets it: what a look that draws in its place sees of it, once asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `seen_field` | seen_glass_tube; may be left out | What a look that draws in its place sees of it, once asked. |

### glass_tube: what your code may give

#### `look_name(self)`

What a look draws it by: its definition's file's name, `glass_tube`.

**Gives** text.

#### `seen(self)`

What a look sees of it.

**Gives** something of the game's own, to keep and to give back.

#### `show_own(self, shown)`

Its pieces' pictures are shown, or made clear, as the look that draws in its place has it: made clear, they go on being stepped and moved as ever, and a piece let out from then is made clear too.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | False while a look draws in its place. |

#### `shard_visuals(self)`

The visuals of its shards, each and its mirror image across the tube, in the order they were let out.

**Gives** something of the game's own, to keep and to give back.

#### `water(self)`

The water the tube holds back.

**Gives** something of the game's own, to keep and to give back.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: whole, as it is until it is broken: its intact picture on each of its visuals.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `is_hit_by(self, side)`

Whether hits of a side can land on it now: not the enemies', and only while it is whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `is_of_the_room(self)`

Its glass is a wall of the room, and what is solid of it the room's blocks.

**Gives** boolean.

#### `take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Takes a hit that landed on it: a power bomb's cracks it, and any other does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of it the hit landed on. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what became of the hit.

#### `let_out(self, is_shard, timeline_file, from_x, from_y, speed_x, speed_y, mirror_span?)`

Lets out a shard or a bubble at `from`, going at `speed`. It shows nothing until its first update, the one after the burst, plays its timeline's first step.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_shard` | boolean | Whether it is a shard, and not a bubble. |
| `timeline_file` | text | Where its timeline lies in the assets tree. |
| `from_x` | number | From where the tube stands. Across. |
| `from_y` | number | From where the tube stands. Down. |
| `speed_x` | number | In pixels an update; a bubble goes at it only once its timeline has it rise. Across. |
| `speed_y` | number | In pixels an update; a bubble goes at it only once its timeline has it rise. Down. |
| `mirror_span` | whole number; may be left out | Twice the column of the room it is mirrored across; null for one with no mirror image. |

#### `step_pieces(self)`

Plays an update of each of its pieces in turn, and takes away those that are gone.

#### `step_piece(self, piece)`

Plays one update of a piece: it moves, and a shard far enough below the view is taken away before its turn to be shown, as the cartridge's moves come before its animations; then its timeline's cues are acted on and it is shown. Returns whether it is still there.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece` | something of the game's own, to keep and to give back | A shard or bubble let out and not yet gone. |

**Gives** boolean: true while the piece is still there.

#### `move(self, piece)`

Moves a piece an update as it moves now.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece` | something of the game's own, to keep and to give back | Whose place is changed, and its sway's step moved on while it sways. |

#### `sway_speed(self, sway)`

How far across a piece sways an update at a step of its sway: a quarter of the cartridge's sine there, in 256ths of a pixel, rounded down. The cartridge keeps the step it reads to the turn's second and fourth quarters: one in the first or third is read a quarter turn on.

| Given | Written as | What it is |
| --- | --- | --- |
| `sway` | whole number | The step, 0 to 255, a whole turn being 256. |

**Gives** number: how far, in pixels; less than nothing for leftward.

#### `show_piece(self, piece)`

Shows a piece where it is, at its own column, and at its mirror image across the tube while it is reflected.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece` | something of the game's own, to keep and to give back | Shown in its timeline's picture now; a reflected one must be one with a mirror image. |

#### `leave(self, effect, mirrored)`

Leaves an effect in the room at the crack, which goes on by itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | Where its timeline lies in the assets tree; empty for none. |
| `mirrored` | boolean | Whether it is shown mirrored left to right about the crack. |

#### `show(self, picture)`

Shows one of its own pictures; its pieces' visuals show theirs.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The tube whole, cracking or burst, by its path in the assets tree. |
