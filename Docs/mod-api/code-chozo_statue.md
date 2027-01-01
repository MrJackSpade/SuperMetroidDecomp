# What the game offers mods' code: chozo_statue

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## chozo_statue

A Chozo statue that comes to life. It sits with a hand held out; when Samus comes down onto the hand as a ball, and what it waits for has happened, it wakes. When it has not, it refuses her each time she comes to rest there: its eye flickers as it shudders, and it rests again, leaving her as she was. One kind closes its hand on her and carries her off across the room, its feet breaking through what they tread on, and sets her down. The other lowers the room's liquid. Nothing hurts it and it hurts nothing; it is solid.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### chozo_statue: what you can call

#### `self:wakes_when()`

What must be true for it to wake when Samus drops into its hand; null when nothing need be.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_wakes_when(wakes_when?)`

Sets it: what must be true for it to wake when Samus drops into its hand; null when nothing need be.

| Given | Written as | What it is |
| --- | --- | --- |
| `wakes_when` | something of the game's own, to keep and to give back; may be left out | What must be true for it to wake when Samus drops into its hand; null when nothing need be. |

#### `self:armed_when()`

What must be true for its hand to notice her at all; null when nothing need be.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_armed_when(armed_when?)`

Sets it: what must be true for its hand to notice her at all; null when nothing need be.

| Given | Written as | What it is |
| --- | --- | --- |
| `armed_when` | something of the game's own, to keep and to give back; may be left out | What must be true for its hand to notice her at all; null when nothing need be. |

#### `self:records_fact()`

The fact recorded when it wakes, by what it tells then (told as it takes her); one whose fact is already recorded has done its work. Empty for none.

**Gives** text.

#### `self:set_records_fact(records_fact)`

Sets it: the fact recorded when it wakes, by what it tells then (told as it takes her); one whose fact is already recorded has done its work. Empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `records_fact` | text | The fact recorded when it wakes, by what it tells then (told as it takes her); one whose fact is already recorded has done its work. Empty for none. |

#### `self:records_use()`

The fact of its having been used, recorded when it wakes by what it tells then (told as it takes her), which changes nothing of it: it wakes again on another visit. Empty for none.

**Gives** text.

#### `self:set_records_use(records_use)`

Sets it: the fact of its having been used, recorded when it wakes by what it tells then (told as it takes her), which changes nothing of it: it wakes again on another visit. Empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `records_use` | text | The fact of its having been used, recorded when it wakes by what it tells then (told as it takes her), which changes nothing of it: it wakes again on another visit. Empty for none. |

#### `self:opened_as_it_takes_her()`

The screens of its room it opens to the view as its hand takes her, so that the view may follow where it carries her.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_opened_as_it_takes_her(opened_as_it_takes_her)`

Sets it: the screens of its room it opens to the view as its hand takes her, so that the view may follow where it carries her.

| Given | Written as | What it is |
| --- | --- | --- |
| `opened_as_it_takes_her` | something of the game's own, to keep and to give back | The screens of its room it opens to the view as its hand takes her, so that the view may follow where it carries her. |

#### `self:opened_to_top_as_it_takes_her()`

The screens it opens then with the view aligned to their top.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_opened_to_top_as_it_takes_her(opened_to_top_as_it_takes_her)`

Sets it: the screens it opens then with the view aligned to their top.

| Given | Written as | What it is |
| --- | --- | --- |
| `opened_to_top_as_it_takes_her` | something of the game's own, to keep and to give back | The screens it opens then with the view aligned to their top. |

#### `self:shut_as_it_frees_her()`

The screens it shuts to the view as it gives her back her freedom.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_shut_as_it_frees_her(shut_as_it_frees_her)`

Sets it: the screens it shuts to the view as it gives her back her freedom.

| Given | Written as | What it is |
| --- | --- | --- |
| `shut_as_it_frees_her` | something of the game's own, to keep and to give back | The screens it shuts to the view as it gives her back her freedom. |

#### `self:opened_to_top_as_it_frees_her()`

The screens it opens then with the view aligned to their top.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_opened_to_top_as_it_frees_her(opened_to_top_as_it_frees_her)`

Sets it: the screens it opens then with the view aligned to their top.

| Given | Written as | What it is |
| --- | --- | --- |
| `opened_to_top_as_it_frees_her` | something of the game's own, to keep and to give back | The screens it opens then with the view aligned to their top. |

#### `self:told_of_hand()`

What is told "clear" as its hand takes her, and as its room is set up where its work was done before: what makes the plug its hand pulls empty. It is told "liquid_falls" once the wait its cue "lower_liquid" began is over: the room's liquid is set falling. It is told "liquid_settles" on its cue "settle_liquid": the liquid is put where it lies lowered at once.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_hand(told_of_hand)`

Sets it: what is told "clear" as its hand takes her, and as its room is set up where its work was done before: what makes the plug its hand pulls empty. It is told "liquid_falls" once the wait its cue "lower_liquid" began is over: the room's liquid is set falling. It is told "liquid_settles" on its cue "settle_liquid": the liquid is put where it lies lowered at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_hand` | something of the game's own, to keep and to give back | What is told "clear" as its hand takes her, and as its room is set up where its work was done before: what makes the plug its hand pulls empty. It is told "liquid_falls" once the wait its cue "lower_liquid" began is over: the room's liquid is set falling. It is told "liquid_settles" on its cue "settle_liquid": the liquid is put where it lies lowered at once. |

#### `self:told_of_way()`

What opens its way through the room and takes it back. It is told "shut" as its room is set up, "open" as its hand takes her, "close" as it sets her down, and, as a foot comes down in a block that can be broken through, "tread_", the block's column, "_" and its row.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_way(told_of_way)`

Sets it: what opens its way through the room and takes it back. It is told "shut" as its room is set up, "open" as its hand takes her, "close" as it sets her down, and, as a foot comes down in a block that can be broken through, "tread_", the block's column, "_" and its row.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_way` | something of the game's own, to keep and to give back | What opens its way through the room and takes it back. It is told "shut" as its room is set up, "open" as its hand takes her, "close" as it sets her down, and, as a foot comes down in a block that can be broken through, "tread_", the block's column, "_" and its row. |

#### `self:told_as_it_takes_her()`

What is told "taken" as its hand takes her, before anything else is told, by a statue that records a fact (records fact, records use): what records it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_as_it_takes_her(told_as_it_takes_her)`

Sets it: what is told "taken" as its hand takes her, before anything else is told, by a statue that records a fact (records fact, records use): what records it.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_as_it_takes_her` | something of the game's own, to keep and to give back | What is told "taken" as its hand takes her, before anything else is told, by a statue that records a fact (records fact, records use): what records it. |

#### `self:step_closing(room)`

As the update ends, a ball her movement has brought into its hand is hers no more: the cartridge takes her controls within the movement that brings her into it, so nothing she presses on the next update is read. The hand notices her on its next turn, as before.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose Samus is looked for. |

#### `self:samus_is_in_hand(samus, hand_left, hand_top, hand_width, hand_height)`

Whether Samus has come down onto its hand as a ball, with everything it waits for done.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who must be a still ball in her own control and not moving up. |
| `hand_left` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_top` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_width` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_height` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |

**Gives** boolean: true once she is in it and it may begin.

#### `self:wakes()`

Whether what it waits for has happened, so that it wakes as she lies in its hand.

**Gives** boolean.

#### `self:samus_is_on_hand(samus, hand_left, hand_top, hand_width, hand_height)`

Whether Samus stands on its hand, whatever her form.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus. |
| `hand_left` | whole number | The rectangle of its hand, in the room's pixels. |
| `hand_top` | whole number | The rectangle of its hand, in the room's pixels. |
| `hand_width` | whole number | The rectangle of its hand, in the room's pixels. |
| `hand_height` | whole number | The rectangle of its hand, in the room's pixels. |

**Gives** boolean: true while she lies on its top.

#### `self:samus_lies_in_hand(samus, hand_left, hand_top, hand_width, hand_height)`

Whether Samus has come down onto its hand as a ball that it notices, whether or not what it waits for has happened.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who must be a still ball in her own control and not moving up. |
| `hand_left` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_top` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_width` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_height` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |

**Gives** boolean: true while she lies in it as it would take her.

#### `self:refuse()`

Refuses her, who lies in its hand without what it waits for having happened, unless it has since she came onto it: its eye flickers as it shudders, and it rests again. Only what is seen and heard changes.

#### `self:take_hand(samus)`

Its hand has her: she is held, and the room is made ready for what it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, in its hand. |

#### `self:tell(screens, what)`

Tells each of the things at `screens` a word: a screen how to let the view in, or what changes the room's blocks for it to do so.

| Given | Written as | What it is |
| --- | --- | --- |
| `screens` | something of the game's own, to keep and to give back | The paths of the things from the statue; one that can be told nothing throws. |
| `what` | text | What they are told: a screen "open_fully", "open_to_top" or "close"; what clears its hand "clear"; what opens its way "shut", "open", "close" or "tread_" with a block's column and row; what records its facts "taken". |

#### `self:stride(samus, stride, hold_across, hold_down)`

Takes one stride with Samus in its hand, as the cartridge's statue does: across, with sloped ground no part of the move; then pressed down as far as it strode, whichever way it walks, so that its feet stay on the ground; then put where sloped ground has it under its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, moved with it only while it holds her. |
| `stride` | whole number | How far right it steps, in pixels, left when less than nothing; none for no step. |
| `hold_across` | whole number | How far right of its middle it holds her, in pixels. |
| `hold_down` | whole number | How far below its middle it holds her, in pixels. |

#### `self:tread(across)`

Its foot comes down: what lies in the block it comes down in, where that can be broken through (the room's layout has a plug's patch for the block), gives way by what it tells of its way, and dust is thrown up a chance distance from the foot.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right of its middle the foot comes down, in pixels. |

#### `self:crumble(corner_x, corner_y)`

A plug breaks up over the block at `corner`, its top-left, which is already empty: drawn as the room's own tiles are, behind everything standing in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `corner_x` | number | The block's top-left in the room. Across. |
| `corner_y` | number | The block's top-left in the room. Down. |

#### `self:hold_as_she_is(samus)`

Holds Samus as she is, with the hold it may already have on her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, held in the pose she is in. |

#### `self:let_go()`

Lets go of Samus, if it holds her.

#### `self:ready()`

Whether its timeline has said that it is ready to wake.

**Gives** boolean.

#### `self:set_ready(ready)`

Sets it: whether its timeline has said that it is ready to wake.

| Given | Written as | What it is |
| --- | --- | --- |
| `ready` | boolean | Whether its timeline has said that it is ready to wake. |

#### `self:refused_her()`

Whether it has refused her since she last came onto its hand; she must leave it to be refused again.

**Gives** boolean.

#### `self:set_refused_her(refused_her)`

Sets it: whether it has refused her since she last came onto its hand; she must leave it to be refused again.

| Given | Written as | What it is |
| --- | --- | --- |
| `refused_her` | boolean | Whether it has refused her since she last came onto its hand; she must leave it to be refused again. |

#### `self:stage()`

What it is doing: watching for her, about to take her, holding her until it may wake, or awake.

**Gives** the name of the state it is in.

#### `self:hold()`

The hold its hand has on Samus while it carries her.

**Gives** something of the game's own, to keep and to give back.

#### `self:lower_in()`

How many more updates until the room's liquid is told to fall; none while it is not to.

**Gives** whole number.

#### `self:set_lower_in(lower_in)`

Sets it: how many more updates until the room's liquid is told to fall; none while it is not to.

| Given | Written as | What it is |
| --- | --- | --- |
| `lower_in` | whole number | How many more updates until the room's liquid is told to fall; none while it is not to. |

#### `self:footstep_scatter()`

How the dust of a footstep is thrown: the spread's width and height, and where in it the foot lies, in pixels.

**Gives** width: whole number, height: whole number, middle_x: whole number, middle_y: whole number.

#### `self:set_footstep_scatter(width, height, middle_x, middle_y)`

Sets it: how the dust of a footstep is thrown: the spread's width and height, and where in it the foot lies, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `width` | whole number | How the dust of a footstep is thrown: the spread's width and height, and where in it the foot lies, in pixels. |
| `height` | whole number | How the dust of a footstep is thrown: the spread's width and height, and where in it the foot lies, in pixels. |
| `middle_x` | whole number | How the dust of a footstep is thrown: the spread's width and height, and where in it the foot lies, in pixels. |
| `middle_y` | whole number | How the dust of a footstep is thrown: the spread's width and height, and where in it the foot lies, in pixels. |

#### `self:hand_plug()`

The top-left of the block its hand pulls a plug from, in the room; null for a statue that pulls none.

**Gives** x: number or nil, y: number or nil.

#### `self:set_hand_plug(x?, y?)`

Sets it: the top-left of the block its hand pulls a plug from, in the room; null for a statue that pulls none.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number; may be left out | The top-left of the block its hand pulls a plug from, in the room; null for a statue that pulls none. Across. |
| `y` | number; may be left out | The top-left of the block its hand pulls a plug from, in the room; null for a statue that pulls none. Down. |

#### `self:hand()`

Its open hand, which can be stood on; null until it is in a room.

**Gives** text, the name of the part or nil.

#### `self:set_hand(hand?)`

Sets it: its open hand, which can be stood on; null until it is in a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand` | text, the name of the part; may be left out | Its open hand, which can be stood on; null until it is in a room. |

### chozo_statue: what your code may give

#### `wakes_when(self)`

What must be true for it to wake when Samus drops into its hand; null when nothing need be.

**Gives** something of the game's own, to keep and to give back or nil.

#### `armed_when(self)`

What must be true for its hand to notice her at all; null when nothing need be.

**Gives** something of the game's own, to keep and to give back or nil.

#### `records_fact(self)`

The fact recorded when it wakes, by what it tells then (told as it takes her); one whose fact is already recorded has done its work. Empty for none.

**Gives** text.

#### `records_use(self)`

The fact of its having been used, recorded when it wakes by what it tells then (told as it takes her), which changes nothing of it: it wakes again on another visit. Empty for none.

**Gives** text.

#### `opened_as_it_takes_her(self)`

The screens of its room it opens to the view as its hand takes her, so that the view may follow where it carries her.

**Gives** something of the game's own, to keep and to give back.

#### `opened_to_top_as_it_takes_her(self)`

The screens it opens then with the view aligned to their top.

**Gives** something of the game's own, to keep and to give back.

#### `shut_as_it_frees_her(self)`

The screens it shuts to the view as it gives her back her freedom.

**Gives** something of the game's own, to keep and to give back.

#### `opened_to_top_as_it_frees_her(self)`

The screens it opens then with the view aligned to their top.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_hand(self)`

What is told "clear" as its hand takes her, and as its room is set up where its work was done before: what makes the plug its hand pulls empty. It is told "liquid_falls" once the wait its cue "lower_liquid" began is over: the room's liquid is set falling. It is told "liquid_settles" on its cue "settle_liquid": the liquid is put where it lies lowered at once.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_way(self)`

What opens its way through the room and takes it back. It is told "shut" as its room is set up, "open" as its hand takes her, "close" as it sets her down, and, as a foot comes down in a block that can be broken through, "tread_", the block's column, "_" and its row.

**Gives** something of the game's own, to keep and to give back.

#### `told_as_it_takes_her(self)`

What is told "taken" as its hand takes her, before anything else is told, by a statue that records a fact (records fact, records use): what records it.

**Gives** something of the game's own, to keep and to give back.

#### `step_closing(self, room)`

As the update ends, a ball her movement has brought into its hand is hers no more: the cartridge takes her controls within the movement that brings her into it, so nothing she presses on the next update is read. The hand notices her on its next turn, as before.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it is in, whose Samus is looked for. |

#### `samus_is_in_hand(self, samus, hand_left, hand_top, hand_width, hand_height)`

Whether Samus has come down onto its hand as a ball, with everything it waits for done.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who must be a still ball in her own control and not moving up. |
| `hand_left` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_top` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_width` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_height` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |

**Gives** boolean: true once she is in it and it may begin.

#### `wakes(self)`

Whether what it waits for has happened, so that it wakes as she lies in its hand.

**Gives** boolean.

#### `samus_is_on_hand(self, samus, hand_left, hand_top, hand_width, hand_height)`

Whether Samus stands on its hand, whatever her form.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus. |
| `hand_left` | whole number | The rectangle of its hand, in the room's pixels. |
| `hand_top` | whole number | The rectangle of its hand, in the room's pixels. |
| `hand_width` | whole number | The rectangle of its hand, in the room's pixels. |
| `hand_height` | whole number | The rectangle of its hand, in the room's pixels. |

**Gives** boolean: true while she lies on its top.

#### `samus_lies_in_hand(self, samus, hand_left, hand_top, hand_width, hand_height)`

Whether Samus has come down onto its hand as a ball that it notices, whether or not what it waits for has happened.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, who must be a still ball in her own control and not moving up. |
| `hand_left` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_top` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_width` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |
| `hand_height` | whole number | The rectangle of its hand, in the room's pixels, whose top she must lie on. |

**Gives** boolean: true while she lies in it as it would take her.

#### `refuse(self)`

Refuses her, who lies in its hand without what it waits for having happened, unless it has since she came onto it: its eye flickers as it shudders, and it rests again. Only what is seen and heard changes.

#### `take_hand(self, samus)`

Its hand has her: she is held, and the room is made ready for what it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, in its hand. |

#### `tell(self, screens, what)`

Tells each of the things at `screens` a word: a screen how to let the view in, or what changes the room's blocks for it to do so.

| Given | Written as | What it is |
| --- | --- | --- |
| `screens` | something of the game's own, to keep and to give back | The paths of the things from the statue; one that can be told nothing throws. |
| `what` | text | What they are told: a screen "open_fully", "open_to_top" or "close"; what clears its hand "clear"; what opens its way "shut", "open", "close" or "tread_" with a block's column and row; what records its facts "taken". |

#### `stride(self, samus, stride, hold_across, hold_down)`

Takes one stride with Samus in its hand, as the cartridge's statue does: across, with sloped ground no part of the move; then pressed down as far as it strode, whichever way it walks, so that its feet stay on the ground; then put where sloped ground has it under its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, moved with it only while it holds her. |
| `stride` | whole number | How far right it steps, in pixels, left when less than nothing; none for no step. |
| `hold_across` | whole number | How far right of its middle it holds her, in pixels. |
| `hold_down` | whole number | How far below its middle it holds her, in pixels. |

#### `tread(self, across)`

Its foot comes down: what lies in the block it comes down in, where that can be broken through (the room's layout has a plug's patch for the block), gives way by what it tells of its way, and dust is thrown up a chance distance from the foot.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right of its middle the foot comes down, in pixels. |

#### `crumble(self, corner_x, corner_y)`

A plug breaks up over the block at `corner`, its top-left, which is already empty: drawn as the room's own tiles are, behind everything standing in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `corner_x` | number | The block's top-left in the room. Across. |
| `corner_y` | number | The block's top-left in the room. Down. |

#### `hold_as_she_is(self, samus)`

Holds Samus as she is, with the hold it may already have on her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, held in the pose she is in. |

#### `let_go(self)`

Lets go of Samus, if it holds her.
