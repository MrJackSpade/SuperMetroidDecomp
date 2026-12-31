# What the game offers mods' code: yapping_maw

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## yapping_maw

A Yapping Maw: a mouth on a long neck, rooted in the floor or the ceiling. When Samus comes within reach it darts out at her; if it catches her it holds her, helpless, while it draws back and chews, and then lets her go, at the end of the update, once she has been held through her move of it, as the cartridge's Maw acts after Samus. Frozen or killed, it lets go at once.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### yapping_maw: what you can call

#### `self:activation_distance()`

How near Samus must come, in pixels, for it to strike.

**Gives** whole number.

#### `self:set_activation_distance(activation_distance)`

Sets it: how near Samus must come, in pixels, for it to strike.

| Given | Written as | What it is |
| --- | --- | --- |
| `activation_distance` | whole number | How near Samus must come, in pixels, for it to strike. |

#### `self:strikes_down()`

Whether it hangs from the ceiling and strikes downward.

**Gives** boolean.

#### `self:set_strikes_down(strikes_down)`

Sets it: whether it hangs from the ceiling and strikes downward.

| Given | Written as | What it is |
| --- | --- | --- |
| `strikes_down` | boolean | Whether it hangs from the ceiling and strikes downward. |

#### `self:strike()`

Moves its strike on by one update: out to full stretch and back, faster all the while.

#### `self:measure()`

How far Samus is, and the bearing it would strike along, as the cartridge measures them. From 255 pixels away on either axis it measures by that axis alone, and its bearing is straight up; nearer, the distance is the whole pixels of two short products along its aim at her offsets folded onto the lower right, each axis's offset the radius of its own, and the bearing its aim at her. It measures from where it is, which after a strike is where the strike drew it back to and not its root, as the cartridge measures from the enemy's place ($A8:A238).

**Gives** distance: whole number, bearing: whole number: how far off she is, in pixels, and the bearing toward her.

#### `self:bend()`

Bends its four links for how far it has curled, as the cartridge does. Each link turns from a half turn by a quarter of the curl's whole steps for each link out, the mirrored way when its bearing lies in the turn's second half, on a circle whose radius across is half its reach and down a quarter, less where an uncurled link would lie. The bearing then turns a correction whose length is the link's offset across, for both of its parts. The eight offsets, link by link and across before down, take their corrections in one chain within 65536, each passing the end moving the next one a pixel further.

#### `self:held(offset)`

An offset as the cartridge holds it, within 65536: one backward as its complement.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset` | whole number | The offset, in pixels, less than nothing for left or up. |

**Gives** whole number: the offset, from 0 to 65535.

#### `self:chained(offset, correction, passed_end)`

An offset held within 65536 moved by a correction, and a pixel more if the one before passed the end; notes whether this one does.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset` | whole number | Where a link's end was reckoned along one axis, held within 65536. |
| `correction` | whole number | What it is moved by, held within 65536 too. |
| `passed_end` | boolean | Whether the move before this one in the chain passed the end. |

**Gives** offset: whole number, passed_end: boolean: where it is moved to, held within 65536, and whether this move passed the end.

#### `self:across_of(angle, length)`

A link's offset across for a turn and a length: its offset down a quarter turn behind.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | How far the link has turned, in 256ths of a whole turn. |
| `length` | whole number | How far from the middle of the turn its end lies, in pixels. |

**Gives** whole number: how far across, in pixels, held within 65536.

#### `self:down_of(angle, length)`

A link's offset down for a turn and a length, as the cartridge reckons it: the fine sine read coarsely, reversed, along the length counted within 256, in whole pairs of pixels rounded down.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The turn, in 256ths of a whole one, counted round past either end. |
| `length` | whole number | How far from the middle of the turn the link's end lies, in pixels, of which only the part within 256 counts. |

**Gives** whole number: how far down, in pixels, held within 65536.

#### `self:along(link)`

Where the `link`th of its links is, the last being its mouth: the root, then each link's far end as last bent.

| Given | Written as | What it is |
| --- | --- | --- |
| `link` | whole number | Which place along its neck, 0 for the root through 4 for its mouth. |

**Gives** x: number, y: number: the place in the room.

#### `self:hold_samus()`

Keeps Samus in its mouth: at the whole pixel its hold puts her, with the part of a pixel she had.

#### `self:let_go()`

Lets Samus go, if it holds her.

#### `self:step_closing(room)`

Lets Samus go once she has moved, where its chewing was over on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `self:held_offset(way)`

Where it holds Samus when it has struck the given way.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | text | The way's name, as "up_right"; one its data gives no place for is an error. |

**Gives** x: number, y: number: where she is held, from its mouth.

#### `self:oriented(timeline)`

The name of a timeline that differs by which way it strikes: one that strikes downward has its own, named with "_down" after.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name without it, as "root" or "cooldown_left". |

**Gives** text: the timeline's name for the way it strikes.

#### `self:show_neck()`

Puts its root and the links of its neck where they are.

#### `self:held_offsets()`

Where it holds Samus from its mouth, by the way's name, read from its data.

**Gives** something of the game's own, to keep and to give back.

#### `self:link_at()`

Where the far end of each of its links is from its root, as last bent, the last being its mouth. Made as its values are read, a place for each link they give; nothing reads it before.

**Gives** table, a list of table of `x`, `y`.

#### `self:set_link_at(link_at)`

Sets it: where the far end of each of its links is from its root, as last bent, the last being its mouth. Made as its values are read, a place for each link they give; nothing reads it before.

| Given | Written as | What it is |
| --- | --- | --- |
| `link_at` | table, a list of table of `x`, `y` | Where the far end of each of its links is from its root, as last bent, the last being its mouth. Made as its values are read, a place for each link they give; nothing reads it before. |

#### `self:link_places()`

What holds each link's place among the room's places for what enemies launch: on the cartridge each link of its neck is a shot of its own. Null for a link the room had no place for, which shows nothing. Made as its values are read.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_link_places(link_places)`

Sets it: what holds each link's place among the room's places for what enemies launch: on the cartridge each link of its neck is a shot of its own. Null for a link the room had no place for, which shows nothing. Made as its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `link_places` | table, a list of something of the game's own, to keep and to give back | What holds each link's place among the room's places for what enemies launch: on the cartridge each link of its neck is a shot of its own. Null for a link the room had no place for, which shows nothing. Made as its values are read. |

#### `self:curve()`

The curve it darts out and back by, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_curve(curve?)`

Sets it: the curve it darts out and back by, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `curve` | something of the game's own, to keep and to give back; may be left out | The curve it darts out and back by, read as it enters its room; null until then. |

#### `self:doing()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:origin()`

Where it was placed, on whole pixels: the root of its neck, and what it measures to Samus from.

**Gives** x: number, y: number.

#### `self:set_origin(x, y)`

Sets it: where it was placed, on whole pixels: the root of its neck, and what it measures to Samus from.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was placed, on whole pixels: the root of its neck, and what it measures to Samus from. Across. |
| `y` | number | Where it was placed, on whole pixels: the root of its neck, and what it measures to Samus from. Down. |

#### `self:reach()`

How far its strike reaches, in pixels: as far as Samus was, or as far as it can.

**Gives** whole number.

#### `self:set_reach(reach)`

Sets it: how far its strike reaches, in pixels: as far as Samus was, or as far as it can.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How far its strike reaches, in pixels: as far as Samus was, or as far as it can. |

#### `self:bearing()`

The bearing it strikes along, in 256ths of a turn, settled as it sees Samus.

**Gives** whole number.

#### `self:set_bearing(bearing)`

Sets it: the bearing it strikes along, in 256ths of a turn, settled as it sees Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `bearing` | whole number | The bearing it strikes along, in 256ths of a turn, settled as it sees Samus. |

#### `self:way()`

Which of the eight ways it strikes, by name: the nearest to its bearing.

**Gives** text.

#### `self:set_way(way)`

Sets it: which of the eight ways it strikes, by name: the nearest to its bearing.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | text | Which of the eight ways it strikes, by name: the nearest to its bearing. |

#### `self:held_at()`

Where it holds Samus from its mouth now.

**Gives** x: number, y: number.

#### `self:set_held_at(x, y)`

Sets it: where it holds Samus from its mouth now.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it holds Samus from its mouth now. Across. |
| `y` | number | Where it holds Samus from its mouth now. Down. |

#### `self:stretch()`

How far its neck has curled out, in steps of curl, up to its full stretch.

**Gives** number.

#### `self:set_stretch(stretch)`

Sets it: how far its neck has curled out, in steps of curl, up to its full stretch.

| Given | Written as | What it is |
| --- | --- | --- |
| `stretch` | number | How far its neck has curled out, in steps of curl, up to its full stretch. |

#### `self:place()`

Where on its curve its strike is, in 256ths of a mark: the speed there is how far it curls out or back.

**Gives** whole number.

#### `self:set_place(place)`

Sets it: where on its curve its strike is, in 256ths of a mark: the speed there is how far it curls out or back.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | Where on its curve its strike is, in 256ths of a mark: the speed there is how far it curls out or back. |

#### `self:drawing_back()`

Whether its strike has reached full stretch and comes back.

**Gives** boolean.

#### `self:set_drawing_back(drawing_back)`

Sets it: whether its strike has reached full stretch and comes back.

| Given | Written as | What it is |
| --- | --- | --- |
| `drawing_back` | boolean | Whether its strike has reached full stretch and comes back. |

#### `self:hold()`

Its hold on Samus, which the engine lets go as it dies or is frozen.

**Gives** something of the game's own, to keep and to give back.

#### `self:cooldown()`

What it can catch Samus by: only while it reads below nothing. It counts down on every update, round within sixteen bits, and starts again when she is caught, is too near, or its strike is over.

**Gives** whole number.

#### `self:set_cooldown(cooldown)`

Sets it: what it can catch Samus by: only while it reads below nothing. It counts down on every update, round within sixteen bits, and starts again when she is caught, is too near, or its strike is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `cooldown` | whole number | What it can catch Samus by: only while it reads below nothing. It counts down on every update, round within sixteen bits, and starts again when she is caught, is too near, or its strike is over. |

#### `self:in_view_as_turn_began()`

Whether its mouth was in the enemies' view as its last behaviour began, before it moved: its bite is heard only then, as the cartridge reads it.

**Gives** boolean.

#### `self:set_in_view_as_turn_began(in_view_as_turn_began)`

Sets it: whether its mouth was in the enemies' view as its last behaviour began, before it moved: its bite is heard only then, as the cartridge reads it.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_view_as_turn_began` | boolean | Whether its mouth was in the enemies' view as its last behaviour began, before it moved: its bite is heard only then, as the cartridge reads it. |

#### `self:drawn_back()`

The updates left of its chewing before it lets Samus go and watches again.

**Gives** whole number of updates left.

#### `self:set_drawn_back(drawn_back)`

Sets it: the updates left of its chewing before it lets Samus go and watches again.

| Given | Written as | What it is |
| --- | --- | --- |
| `drawn_back` | whole number of updates left | The updates left of its chewing before it lets Samus go and watches again. |

#### `self:lets_go_closing()`

Whether its chewing is over on this update, so that it lets Samus go at its end.

**Gives** boolean.

#### `self:set_lets_go_closing(lets_go_closing)`

Sets it: whether its chewing is over on this update, so that it lets Samus go at its end.

| Given | Written as | What it is |
| --- | --- | --- |
| `lets_go_closing` | boolean | Whether its chewing is over on this update, so that it lets Samus go at its end. |

#### `self:link()`

What steps the timeline its links all show; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_link(link?)`

Sets it: what steps the timeline its links all show; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `link` | something of the game's own, to keep and to give back; may be left out | What steps the timeline its links all show; null until it has entered its room. |

#### `self:root()`

What steps the timeline of its root; null until it has entered its room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_root(root?)`

Sets it: what steps the timeline of its root; null until it has entered its room.

| Given | Written as | What it is |
| --- | --- | --- |
| `root` | something of the game's own, to keep and to give back; may be left out | What steps the timeline of its root; null until it has entered its room. |

### yapping_maw: what your code may give

#### `activation_distance(self)`

How near Samus must come, in pixels, for it to strike.

**Gives** whole number.

#### `strikes_down(self)`

Whether it hangs from the ceiling and strikes downward.

**Gives** boolean.

#### `strike(self)`

Moves its strike on by one update: out to full stretch and back, faster all the while.

#### `measure(self)`

How far Samus is, and the bearing it would strike along, as the cartridge measures them. From 255 pixels away on either axis it measures by that axis alone, and its bearing is straight up; nearer, the distance is the whole pixels of two short products along its aim at her offsets folded onto the lower right, each axis's offset the radius of its own, and the bearing its aim at her. It measures from where it is, which after a strike is where the strike drew it back to and not its root, as the cartridge measures from the enemy's place ($A8:A238).

**Gives** distance: whole number, bearing: whole number: how far off she is, in pixels, and the bearing toward her.

#### `bend(self)`

Bends its four links for how far it has curled, as the cartridge does. Each link turns from a half turn by a quarter of the curl's whole steps for each link out, the mirrored way when its bearing lies in the turn's second half, on a circle whose radius across is half its reach and down a quarter, less where an uncurled link would lie. The bearing then turns a correction whose length is the link's offset across, for both of its parts. The eight offsets, link by link and across before down, take their corrections in one chain within 65536, each passing the end moving the next one a pixel further.

#### `held(self, offset)`

An offset as the cartridge holds it, within 65536: one backward as its complement.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset` | whole number | The offset, in pixels, less than nothing for left or up. |

**Gives** whole number: the offset, from 0 to 65535.

#### `chained(self, offset, correction, passed_end)`

An offset held within 65536 moved by a correction, and a pixel more if the one before passed the end; notes whether this one does.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset` | whole number | Where a link's end was reckoned along one axis, held within 65536. |
| `correction` | whole number | What it is moved by, held within 65536 too. |
| `passed_end` | boolean | Whether the move before this one in the chain passed the end. |

**Gives** offset: whole number, passed_end: boolean: where it is moved to, held within 65536, and whether this move passed the end.

#### `across_of(self, angle, length)`

A link's offset across for a turn and a length: its offset down a quarter turn behind.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | How far the link has turned, in 256ths of a whole turn. |
| `length` | whole number | How far from the middle of the turn its end lies, in pixels. |

**Gives** whole number: how far across, in pixels, held within 65536.

#### `down_of(self, angle, length)`

A link's offset down for a turn and a length, as the cartridge reckons it: the fine sine read coarsely, reversed, along the length counted within 256, in whole pairs of pixels rounded down.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The turn, in 256ths of a whole one, counted round past either end. |
| `length` | whole number | How far from the middle of the turn the link's end lies, in pixels, of which only the part within 256 counts. |

**Gives** whole number: how far down, in pixels, held within 65536.

#### `along(self, link)`

Where the `link`th of its links is, the last being its mouth: the root, then each link's far end as last bent.

| Given | Written as | What it is |
| --- | --- | --- |
| `link` | whole number | Which place along its neck, 0 for the root through 4 for its mouth. |

**Gives** x: number, y: number: the place in the room.

#### `hold_samus(self)`

Keeps Samus in its mouth: at the whole pixel its hold puts her, with the part of a pixel she had.

#### `let_go(self)`

Lets Samus go, if it holds her.

#### `step_closing(self, room)`

Lets Samus go once she has moved, where its chewing was over on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in. |

#### `held_offset(self, way)`

Where it holds Samus when it has struck the given way.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | text | The way's name, as "up_right"; one its data gives no place for is an error. |

**Gives** x: number, y: number: where she is held, from its mouth.

#### `oriented(self, timeline)`

The name of a timeline that differs by which way it strikes: one that strikes downward has its own, named with "_down" after.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name without it, as "root" or "cooldown_left". |

**Gives** text: the timeline's name for the way it strikes.

#### `show_neck(self)`

Puts its root and the links of its neck where they are.
