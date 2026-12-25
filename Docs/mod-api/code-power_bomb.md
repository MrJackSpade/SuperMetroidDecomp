# What the game offers mods' code: power_bomb

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## power_bomb

One of Samus's power bombs: it lies where it was laid until its fuse runs out, and then its blast spreads out from it as an oval wider than it is tall. On every update of the blast its hit lands on everything the blast reaches that it has not hit lately, and on the blocks along the border of its reach; so what stays inside a blast long enough is hit twice. An enemy is reached by its middle, as the cartridge's sweep of the enemies reaches it; a door or gate only as the border of the reach passes over it, as the cartridge's react to the blocks the blast bombs; anything else by the rectangle of the reach, but that what the enemies have launched is passed by: the few of those the cartridge's blast catches ask it themselves (catches).

It has all a [shot](code-shot.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### power_bomb: what you can call

#### `self:values()`

The values its data file gives it.

**Gives** something of the game's own, to keep and to give back.

#### `self:data_file()`

The data file its values are read from, by its path.

**Gives** text.

#### `self:set_data_file(data_file)`

Sets it: the data file its values are read from, by its path.

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file its values are read from, by its path. |

#### `self:is_exploding()`

Whether its blast, or the blast of the crystal flash it started, is under way: from the fuse's end, once the blast's own sound has been asked for, until its last reach is done. While it waits for a flash's rise no blast is under way.

**Gives** boolean.

#### `self:blast_shown()`

The step of the blast's ovals and glows (shown ovals, shown glows) shown now: the update the blast last played, from nought; -1 while none is, before the fuse is out, through a crystal flash's rise and once the blast is over.

**Gives** whole number.

#### `self:plays_flash_blast()`

Whether the blast it plays is a crystal flash's, not its own.

**Gives** boolean.

#### `self:shown_ovals()`

The ovals of the blast it plays, its own or a crystal flash's.

**Gives** table, a list of whole number.

#### `self:shown_glows()`

The glows of the blast it plays, its own or a crystal flash's.

**Gives** table, a list of whole number.

#### `self:shown_reaches()`

The reaches of the blast it plays, its own or a crystal flash's, one an update.

**Gives** table, a list of whole number.

#### `self:fuse_updates()`

How many updates it lies there before its blast begins: its values' fuse, unless a game's rule has laid it with a shorter one (shorten fuse).

**Gives** whole number.

#### `self:set_fuse_updates(fuse_updates)`

Sets it: how many updates it lies there before its blast begins: its values' fuse, unless a game's rule has laid it with a shorter one (shorten fuse).

| Given | Written as | What it is |
| --- | --- | --- |
| `fuse_updates` | whole number | How many updates it lies there before its blast begins: its values' fuse, unless a game's rule has laid it with a shorter one (shorten fuse). |

#### `self:shorten_fuse(updates)`

Leaves its fuse no more than `updates` updates long, as a game's rule that lays it with a shorter fuse does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most updates it may lie there; one shorter already is left as it is. |

#### `self:fuse_left()`

How many updates are left of its fuse; nought once it is out.

**Gives** whole number.

#### `self:down_of(across)`

How far down an oval reaches that reaches `across` across.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | How far the oval reaches either side of the bomb, in pixels. |

**Gives** number: how far it reaches above and below, in pixels.

#### `self:catches(at_x, at_y)`

Whether the blast as it stands catches what lies at `at`: nearer than its reach across, and than its reach down, as the cartridge's test that the few enemy shots which ask make (`$86:8D5C`, Draygon's goop among them). No blast under way catches nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room of the shot that asks, by its whole pixels. Across. |
| `at_y` | number | The place in the room of the shot that asks, by its whole pixels. Down. |

**Gives** boolean: true where it does.

#### `self:step_opening(room)`

Plays one update of the blast as the update opens, before anyone acts: it reaches further, and once its reaches are done the bomb leaves. Its hit lands on the terrain along the border of its reach in the shots' own step, and on what it reaches as the update ends, as the cartridge's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it lies in, which it leaves once its blast is over. |

#### `self:leave_after_blast(room)`

No crystal flash takes the bomb whose blast is done: it leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it leaves; a bomb that does not wait stays in it. |

#### `self:begin_flash_blast(at_x, at_y)`

The crystal flash this bomb's blast started has finished its rise: the flash's own blast begins from `at`, reaching its first reach on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room Samus has risen to, the middle of the flash's blast. Across. |
| `at_y` | number | Where in the room Samus has risen to, the middle of the flash's blast. Down. |

#### `self:step_closing(room)`

As the update ends the blast's hit lands on what it reaches; a blast that has not grown from nothing reaches nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose enemies and other things it reaches. |

#### `self:strikes_its_border()`

Whether the blast strikes the border of its reach on this update: it has grown, and it is no crystal flash's, which strikes no terrain, nor a bomb's that waits.

**Gives** boolean.

#### `self:load_values(content)`

Reads its values from its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | Where the file is read from: the content of the room it is launched in. |

#### `self:values_field()`

What its data file gives it, read as it is launched; null before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_values_field(values_field?)`

Sets it: what its data file gives it, read as it is launched; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_field` | something of the game's own, to keep and to give back; may be left out | What its data file gives it, read as it is launched; null before. |

#### `self:reached_at()`

The update of the blast on which each thing that is no enemy was last hit, which it is not hit again within so many of ("rehit_after").

**Gives** something of the game's own, to keep and to give back.

#### `self:blast_update()`

How many updates of the blast it plays have been played; none until it first reaches out.

**Gives** whole number.

#### `self:set_blast_update(blast_update)`

Sets it: how many updates of the blast it plays have been played; none until it first reaches out.

| Given | Written as | What it is |
| --- | --- | --- |
| `blast_update` | whole number | How many updates of the blast it plays have been played; none until it first reaches out. |

#### `self:reach()`

How far across the blast reaches now either way, in pixels; none before it grows and once it is over.

**Gives** whole number.

#### `self:set_reach(reach)`

Sets it: how far across the blast reaches now either way, in pixels; none before it grows and once it is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How far across the blast reaches now either way, in pixels; none before it grows and once it is over. |

#### `self:blasting()`

Whether its fuse is out, from when it is a blast and no bomb, a wait for a crystal flash among it.

**Gives** boolean.

#### `self:set_blasting(blasting)`

Sets it: whether its fuse is out, from when it is a blast and no bomb, a wait for a crystal flash among it.

| Given | Written as | What it is |
| --- | --- | --- |
| `blasting` | boolean | Whether its fuse is out, from when it is a blast and no bomb, a wait for a crystal flash among it. |

#### `self:awaiting()`

Whether its blast is done and it waits to learn whether a crystal flash takes it.

**Gives** boolean.

#### `self:set_awaiting(awaiting)`

Sets it: whether its blast is done and it waits to learn whether a crystal flash takes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `awaiting` | boolean | Whether its blast is done and it waits to learn whether a crystal flash takes it. |

#### `self:flash()`

Whether the blast it plays is a crystal flash's.

**Gives** boolean.

#### `self:set_flash(flash)`

Sets it: whether the blast it plays is a crystal flash's.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash` | boolean | Whether the blast it plays is a crystal flash's. |

#### `self:over()`

Whether the last reach of the blast it plays is done.

**Gives** boolean.

#### `self:set_over(over)`

Sets it: whether the last reach of the blast it plays is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `over` | boolean | Whether the last reach of the blast it plays is done. |

#### `self:in_depth()`

Its explosion drawn anew, where the game's own was made for it; none where a look took its place.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_in_depth(in_depth?)`

Sets it: its explosion drawn anew, where the game's own was made for it; none where a look took its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_depth` | something of the game's own, to keep and to give back; may be left out | Its explosion drawn anew, where the game's own was made for it; none where a look took its place. |

#### `self:drawn_blast()`

Its blast's oval, as a thing a look draws in the game's place; none where no look gives the function that draws it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_drawn_blast(drawn_blast?)`

Sets it: its blast's oval, as a thing a look draws in the game's place; none where no look gives the function that draws it.

| Given | Written as | What it is |
| --- | --- | --- |
| `drawn_blast` | something of the game's own, to keep and to give back; may be left out | Its blast's oval, as a thing a look draws in the game's place; none where no look gives the function that draws it. |

#### `self:draws_own_blast()`

Whether its blast's oval is drawn, not left to a look drawn in its place.

**Gives** boolean.

#### `self:set_draws_own_blast(draws_own_blast)`

Sets it: whether its blast's oval is drawn, not left to a look drawn in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `draws_own_blast` | boolean | Whether its blast's oval is drawn, not left to a look drawn in its place. |

### power_bomb: what your code may give

#### `values(self)`

The values its data file gives it.

**Gives** something of the game's own, to keep and to give back.

#### `data_file(self)`

The data file its values are read from, by its path.

**Gives** text.

#### `is_exploding(self)`

Whether its blast, or the blast of the crystal flash it started, is under way: from the fuse's end, once the blast's own sound has been asked for, until its last reach is done. While it waits for a flash's rise no blast is under way.

**Gives** boolean.

#### `blast_shown(self)`

The step of the blast's ovals and glows (shown ovals, shown glows) shown now: the update the blast last played, from nought; -1 while none is, before the fuse is out, through a crystal flash's rise and once the blast is over.

**Gives** whole number.

#### `plays_flash_blast(self)`

Whether the blast it plays is a crystal flash's, not its own.

**Gives** boolean.

#### `shown_ovals(self)`

The ovals of the blast it plays, its own or a crystal flash's.

**Gives** table, a list of whole number.

#### `shown_glows(self)`

The glows of the blast it plays, its own or a crystal flash's.

**Gives** table, a list of whole number.

#### `shown_reaches(self)`

The reaches of the blast it plays, its own or a crystal flash's, one an update.

**Gives** table, a list of whole number.

#### `fuse_updates(self)`

How many updates it lies there before its blast begins: its values' fuse, unless a game's rule has laid it with a shorter one (shorten fuse).

**Gives** whole number.

#### `shorten_fuse(self, updates)`

Leaves its fuse no more than `updates` updates long, as a game's rule that lays it with a shorter fuse does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most updates it may lie there; one shorter already is left as it is. |

#### `fuse_left(self)`

How many updates are left of its fuse; nought once it is out.

**Gives** whole number.

#### `down_of(self, across)`

How far down an oval reaches that reaches `across` across.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | How far the oval reaches either side of the bomb, in pixels. |

**Gives** number: how far it reaches above and below, in pixels.

#### `catches(self, at_x, at_y)`

Whether the blast as it stands catches what lies at `at`: nearer than its reach across, and than its reach down, as the cartridge's test that the few enemy shots which ask make (`$86:8D5C`, Draygon's goop among them). No blast under way catches nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room of the shot that asks, by its whole pixels. Across. |
| `at_y` | number | The place in the room of the shot that asks, by its whole pixels. Down. |

**Gives** boolean: true where it does.

#### `step_opening(self, room)`

Plays one update of the blast as the update opens, before anyone acts: it reaches further, and once its reaches are done the bomb leaves. Its hit lands on the terrain along the border of its reach in the shots' own step, and on what it reaches as the update ends, as the cartridge's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it lies in, which it leaves once its blast is over. |

#### `leave_after_blast(self, room)`

No crystal flash takes the bomb whose blast is done: it leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it leaves; a bomb that does not wait stays in it. |

#### `begin_flash_blast(self, at_x, at_y)`

The crystal flash this bomb's blast started has finished its rise: the flash's own blast begins from `at`, reaching its first reach on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room Samus has risen to, the middle of the flash's blast. Across. |
| `at_y` | number | Where in the room Samus has risen to, the middle of the flash's blast. Down. |

#### `step_closing(self, room)`

As the update ends the blast's hit lands on what it reaches; a blast that has not grown from nothing reaches nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room, whose enemies and other things it reaches. |

#### `strikes_its_border(self)`

Whether the blast strikes the border of its reach on this update: it has grown, and it is no crystal flash's, which strikes no terrain, nor a bomb's that waits.

**Gives** boolean.

#### `strike_border(self, room, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Strikes the border of the blast's reach as it stands with `hit`, as its own strike does: what a Chainsaw shot does while the blast goes on, as the cartridge's Chainsaw runs the Power Bomb's own step.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose blocks are struck. |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `strike_border_at(self, room, across, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Strikes only the tiles along the border of a reach, held to the room, as the cartridge's blast does on every update it runs: its top row left to right, its left column top to bottom, its bottom row left to right and its right column top to bottom, so that each corner is struck twice and a reach of nought strikes the block it lies in four times.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room whose blocks are struck. |
| `across` | whole number | How far across the reach goes either way, in pixels; up and down it goes in proportion, rounded down. |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `strike_tile(self, room, column, row, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Lands the blast's hit on whatever block covers the tile at `column`, `row`, and on a door, a gate or an item that stands in that tile, which the cartridge's blast reaches only so.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room the tile is of. |
| `column` | whole number | The tile's column, counted from the room's left. |
| `row` | whole number | The tile's row, counted from the room's top. |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `load_values(self, content)`

Reads its values from its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | Where the file is read from: the content of the room it is launched in. |
