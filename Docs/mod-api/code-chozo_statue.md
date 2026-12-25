# What the game offers mods' code: chozo_statue

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## chozo_statue

A Chozo statue that comes to life. It sits with a hand held out; when Samus comes down onto the hand as a ball, and what it waits for has happened, it wakes. One kind closes its hand on her and carries her off across the room, its feet breaking through what they tread on, and sets her down. The other lowers the room's liquid. Nothing hurts it and it hurts nothing; it is solid.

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

The fact recorded when it wakes; one whose fact is already recorded has done its work. Empty for none.

**Gives** text.

#### `self:set_records_fact(records_fact)`

Sets it: the fact recorded when it wakes; one whose fact is already recorded has done its work. Empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `records_fact` | text | The fact recorded when it wakes; one whose fact is already recorded has done its work. Empty for none. |

#### `self:records_use()`

The fact of its having been used, recorded when it wakes, which changes nothing of it: it wakes again on another visit. Empty for none.

**Gives** text.

#### `self:set_records_use(records_use)`

Sets it: the fact of its having been used, recorded when it wakes, which changes nothing of it: it wakes again on another visit. Empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `records_use` | text | The fact of its having been used, recorded when it wakes, which changes nothing of it: it wakes again on another visit. Empty for none. |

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

#### `self:take_hand(samus)`

Its hand has her: she is held, and the room is made ready for what it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, in its hand. |

#### `self:tell(screens, what)`

Tells each of the screens at `screens` how to let the view in.

| Given | Written as | What it is |
| --- | --- | --- |
| `screens` | something of the game's own, to keep and to give back | The paths of the screens from the statue; one that can be told nothing throws. |
| `what` | text | What they are told: "open_fully", "open_to_top" or "close". |

#### `self:stride(samus, stride, hold_across, hold_down)`

Takes one stride with Samus in its hand, as the cartridge's statue does: across, with sloped ground no part of the move; then pressed down as far as it strode, whichever way it walks, so that its feet stay on the ground; then put where sloped ground has it under its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, moved with it only while it holds her. |
| `stride` | whole number | How far right it steps, in pixels, left when less than nothing; none for no step. |
| `hold_across` | whole number | How far right of its middle it holds her, in pixels. |
| `hold_down` | whole number | How far below its middle it holds her, in pixels. |

#### `self:tread(across)`

Its foot comes down: what lies in the block it comes down in, where that can be broken through, gives way, and dust is thrown up a chance distance from the foot.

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

#### `self:number(text)`

The number a part of a cue writes.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The part; one that writes no whole number throws. |

**Gives** whole number: the number.

#### `self:ready()`

Whether its timeline has said that it is ready to wake.

**Gives** boolean.

#### `self:set_ready(ready)`

Sets it: whether its timeline has said that it is ready to wake.

| Given | Written as | What it is |
| --- | --- | --- |
| `ready` | boolean | Whether its timeline has said that it is ready to wake. |

#### `self:hand_taken()`

Whether its hand has taken Samus.

**Gives** boolean.

#### `self:set_hand_taken(hand_taken)`

Sets it: whether its hand has taken Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand_taken` | boolean | Whether its hand has taken Samus. |

#### `self:hand_pressed()`

Whether she came down onto its hand as it looks for her: her press onto it is met in her own move, which comes after its turn, so it takes her on its next turn, as the cartridge's hand block tells the statue only then.

**Gives** boolean.

#### `self:set_hand_pressed(hand_pressed)`

Sets it: whether she came down onto its hand as it looks for her: her press onto it is met in her own move, which comes after its turn, so it takes her on its next turn, as the cartridge's hand block tells the statue only then.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand_pressed` | boolean | Whether she came down onto its hand as it looks for her: her press onto it is met in her own move, which comes after its turn, so it takes her on its next turn, as the cartridge's hand block tells the statue only then. |

#### `self:awake()`

Whether it has woken, now or on a visit before, after which its hand looks for her no more.

**Gives** boolean.

#### `self:set_awake(awake)`

Sets it: whether it has woken, now or on a visit before, after which its hand looks for her no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `awake` | boolean | Whether it has woken, now or on a visit before, after which its hand looks for her no more. |

#### `self:carrying()`

Whether it holds Samus, from its hand's taking her until it lets her go.

**Gives** boolean.

#### `self:set_carrying(carrying)`

Sets it: whether it holds Samus, from its hand's taking her until it lets her go.

| Given | Written as | What it is |
| --- | --- | --- |
| `carrying` | boolean | Whether it holds Samus, from its hand's taking her until it lets her go. |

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

The fact recorded when it wakes; one whose fact is already recorded has done its work. Empty for none.

**Gives** text.

#### `records_use(self)`

The fact of its having been used, recorded when it wakes, which changes nothing of it: it wakes again on another visit. Empty for none.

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

#### `take_hand(self, samus)`

Its hand has her: she is held, and the room is made ready for what it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, in its hand. |

#### `tell(self, screens, what)`

Tells each of the screens at `screens` how to let the view in.

| Given | Written as | What it is |
| --- | --- | --- |
| `screens` | something of the game's own, to keep and to give back | The paths of the screens from the statue; one that can be told nothing throws. |
| `what` | text | What they are told: "open_fully", "open_to_top" or "close". |

#### `stride(self, samus, stride, hold_across, hold_down)`

Takes one stride with Samus in its hand, as the cartridge's statue does: across, with sloped ground no part of the move; then pressed down as far as it strode, whichever way it walks, so that its feet stay on the ground; then put where sloped ground has it under its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, moved with it only while it holds her. |
| `stride` | whole number | How far right it steps, in pixels, left when less than nothing; none for no step. |
| `hold_across` | whole number | How far right of its middle it holds her, in pixels. |
| `hold_down` | whole number | How far below its middle it holds her, in pixels. |

#### `tread(self, across)`

Its foot comes down: what lies in the block it comes down in, where that can be broken through, gives way, and dust is thrown up a chance distance from the foot.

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

#### `number(self, text)`

The number a part of a cue writes.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | The part; one that writes no whole number throws. |

**Gives** whole number: the number.
