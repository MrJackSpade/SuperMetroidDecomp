# What the game offers mods' code: barrier

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## barrier

A solid object with health that only certain damage wears down, or that opens when told to. It stands wherever something must be got through and knows nothing about exits. Door caps, gates, shutters, breakable walls and the shell around a held item are all barriers with different settings. It can be told to "open" and "close", and can tell others when it opens.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### barrier: what you can call

#### `self:damaged_by()`

The amount each accepted hit kind takes off, by the kind's name. A kind not listed does nothing.

**Gives** table of whole number by text.

#### `self:set_damaged_by(damaged_by)`

Sets it: the amount each accepted hit kind takes off, by the kind's name. A kind not listed does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `damaged_by` | table of whole number by text | The amount each accepted hit kind takes off, by the kind's name. A kind not listed does nothing. |

#### `self:refused_sound()`

The sound of a hit it does not take, by name; empty for none.

**Gives** text.

#### `self:set_refused_sound(refused_sound)`

Sets it: the sound of a hit it does not take, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `refused_sound` | text | The sound of a hit it does not take, by name; empty for none. |

#### `self:held_shut_by()`

A condition that holds the barrier shut while it is false; null when nothing does.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_held_shut_by(held_shut_by?)`

Sets it: a condition that holds the barrier shut while it is false; null when nothing does.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_shut_by` | something of the game's own, to keep and to give back; may be left out | A condition that holds the barrier shut while it is false; null when nothing does. |

#### `self:held_open_by()`

A condition that holds the barrier open while it is true, from the room's setting up on: it stands open, nothing remembered and no one told, showing its "held_open" look over and over. The condition is looked at each time that look has played through: no longer held, the barrier plays its "let_go" look, standing open still until a step of that shuts it. Null when nothing holds it open. A door's cap that does not shut behind the player until something has happened is held so.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_held_open_by(held_open_by?)`

Sets it: a condition that holds the barrier open while it is true, from the room's setting up on: it stands open, nothing remembered and no one told, showing its "held_open" look over and over. The condition is looked at each time that look has played through: no longer held, the barrier plays its "let_go" look, standing open still until a step of that shuts it. Null when nothing holds it open. A door's cap that does not shut behind the player until something has happened is held so.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_open_by` | something of the game's own, to keep and to give back; may be left out | A condition that holds the barrier open while it is true, from the room's setting up on: it stands open, nothing remembered and no one told, showing its "held_open" look over and over. The condition is looked at each time that look has played through: no longer held, the barrier plays its "let_go" look, standing open still until a step of that shuts it. Null when nothing holds it open. A door's cap that does not shut behind the player until something has happened is held so. |

#### `self:shuts_once_clear()`

Whether one let go (held open by) waits to be shut until the player is clear of where it stands, so that it never shuts on them.

**Gives** boolean.

#### `self:set_shuts_once_clear(shuts_once_clear)`

Sets it: whether one let go (held open by) waits to be shut until the player is clear of where it stands, so that it never shuts on them.

| Given | Written as | What it is |
| --- | --- | --- |
| `shuts_once_clear` | boolean | Whether one let go (held open by) waits to be shut until the player is clear of where it stands, so that it never shuts on them. |

#### `self:comes_back()`

What an open barrier does.

**Gives** one of "never", "after_passing", "next_setup", "at_once".

#### `self:set_comes_back(comes_back)`

Sets it: what an open barrier does.

| Given | Written as | What it is |
| --- | --- | --- |
| `comes_back` | one of "never", "after_passing", "next_setup", "at_once" | What an open barrier does. |

#### `self:remembered()`

How the barrier is set up once it has been opened and remembered.

**Gives** one of "open", "plain".

#### `self:set_remembered(remembered)`

Sets it: how the barrier is set up once it has been opened and remembered.

| Given | Written as | What it is |
| --- | --- | --- |
| `remembered` | one of "open", "plain" | How the barrier is set up once it has been opened and remembered. |

#### `self:plain_once()`

The fact that, once recorded, has it set up plain, as one opened and remembered so (plain); empty for none.

**Gives** text.

#### `self:set_plain_once(plain_once)`

Sets it: the fact that, once recorded, has it set up plain, as one opened and remembered so (plain); empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `plain_once` | text | The fact that, once recorded, has it set up plain, as one opened and remembered so (plain); empty for none. |

#### `self:stand_as_head(data_file, remembered_as, plain_once)`

Makes it what the world's layout says stands at its exit, before it is set up: of that kind, held shut and open by nothing, and remembered plainly.

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The kind's data file. |
| `remembered_as` | text | What its opening is remembered as; empty for nothing. |
| `plain_once` | text | What, once so, leaves it plain; empty for nothing. |

#### `self:be_there_always()`

Has it be there whenever its room is, before it is set up, whatever it was there by.

#### `self:tells_when_opened()`

The things told when it opens.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_tells_when_opened(tells_when_opened)`

Sets it: the things told when it opens.

| Given | Written as | What it is |
| --- | --- | --- |
| `tells_when_opened` | something of the game's own, to keep and to give back | The things told when it opens. |

#### `self:tells_what()`

What they are told.

**Gives** text.

#### `self:set_tells_what(tells_what)`

Sets it: what they are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `tells_what` | text | What they are told. |

#### `self:closes_behind_entry()`

The entry point of its room whose use has it stand open as the room is set up and close behind the player: arriving there they have come through it, and it plays its "closing_behind" look, open and letting through until the step of that look that shuts it. One that is open anyway stays open. Empty for none.

**Gives** text.

#### `self:set_closes_behind_entry(closes_behind_entry)`

Sets it: the entry point of its room whose use has it stand open as the room is set up and close behind the player: arriving there they have come through it, and it plays its "closing_behind" look, open and letting through until the step of that look that shuts it. One that is open anyway stays open. Empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `closes_behind_entry` | text | The entry point of its room whose use has it stand open as the room is set up and close behind the player: arriving there they have come through it, and it plays its "closing_behind" look, open and letting through until the step of that look that shuts it. One that is open anyway stays open. Empty for none. |

#### `self:opens_when_near()`

How near the player must come, in whole pixels both across and down from where it stands, for it to open by itself; it closes again once they are farther. Zero for one that does not. One held shut stays shut however near they are. It does not look on every update: it looks each time the look it rests in, shut, held shut or open, has played through, and the look that follows is played from that very update. As its room is set up it stands open and unseen; looking for the first time it stays so, or is shut at once with no closing shown, or, held shut, shows itself shutting.

**Gives** whole number.

#### `self:set_opens_when_near(opens_when_near)`

Sets it: how near the player must come, in whole pixels both across and down from where it stands, for it to open by itself; it closes again once they are farther. Zero for one that does not. One held shut stays shut however near they are. It does not look on every update: it looks each time the look it rests in, shut, held shut or open, has played through, and the look that follows is played from that very update. As its room is set up it stands open and unseen; looking for the first time it stays so, or is shut at once with no closing shown, or, held shut, shows itself shutting.

| Given | Written as | What it is |
| --- | --- | --- |
| `opens_when_near` | whole number | How near the player must come, in whole pixels both across and down from where it stands, for it to open by itself; it closes again once they are farther. Zero for one that does not. One held shut stays shut however near they are. It does not look on every update: it looks each time the look it rests in, shut, held shut or open, has played through, and the look that follows is played from that very update. As its room is set up it stands open and unseen; looking for the first time it stays so, or is shut at once with no closing shown, or, held shut, shows itself shutting. |

#### `self:drawn_nowhere()`

Whether it is drawn nowhere, what lies about it showing in its place: it stands, answers hits and sounds as any does, as a door's cap the rock a room shows over its doorway covers.

**Gives** boolean.

#### `self:set_drawn_nowhere(drawn_nowhere)`

Sets it: whether it is drawn nowhere, what lies about it showing in its place: it stands, answers hits and sounds as any does, as a door's cap the rock a room shows over its doorway covers.

| Given | Written as | What it is |
| --- | --- | --- |
| `drawn_nowhere` | boolean | Whether it is drawn nowhere, what lies about it showing in its place: it stands, answers hits and sounds as any does, as a door's cap the rock a room shows over its doorway covers. |

#### `self:is_open()`

Whether the barrier is open.

**Gives** boolean.

#### `self:set_is_open(is_open)`

Sets it: whether the barrier is open.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_open` | boolean | Whether the barrier is open. |

#### `self:has_opened()`

Whether the barrier is open and has finished showing itself opening.

**Gives** boolean.

#### `self:covers(area_left, area_top, area_width, area_height)`

Whether the barrier's solid part, where it stands, lies over any of `area`, blocking just now or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |
| `area_top` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |
| `area_width` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |
| `area_height` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |

**Gives** boolean: true where it lies over any of it.

#### `self:is_sealed()`

Whether the barrier is held shut by its condition right now.

**Gives** boolean.

#### `self:is_dark()`

Whether what of it gives off light gives none now: while it is held shut, unless its kind says otherwise.

**Gives** boolean.

#### `self:condition_holds_shut()`

Whether its condition would hold it shut right now, open or not. One set up plain, opened once and remembered, is held by no condition any more.

**Gives** boolean.

#### `self:show_as_it_stands()`

Shows the look it rests in as it stands: open, held shut (shutting first where it shows that), or closed.

#### `self:is_hit_by(side)`

Whether hits of a side can land on it now: not the enemies', and none while it is open or not shown yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `self:is_of_the_room()`

Its blocks are the room's.

**Gives** boolean.

#### `self:take_last_hit()`

Takes the last hit that came to it, if one waits: hurt by it, or opened once its health is gone. The room has it taken once the player's shots have all moved, before the player moves, and it takes one that came later as its own turn begins.

#### `self:take_damage(damage)`

Takes `damage` from the last hit that came to it: hurt by it, or opened once its health is gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | How much of its health goes, above zero. |

#### `self:stand_open()`

Has the barrier stand open already, gone from the room, with no opening to show and nothing told or remembered: as one remembered open is set up, and as play begun in a room where it was opened before finds it.

#### `self:open()`

Opens the barrier: it stops blocking, is recorded as gone, and is remembered if it is one that is.

#### `self:tell()`

Tells everything it tells when it opens.

#### `self:close()`

Closes the barrier at full strength.

#### `self:shut(heard?)`

Shuts it where it stands, at full strength, whatever it goes on showing; its closing is heard unless `heard` says not.

| Given | Written as | What it is |
| --- | --- | --- |
| `heard` | boolean; may be left out | Whether its closing sound is asked for. |

#### `self:player_is_near()`

Whether the player is nearer than opens when near both across and down, by the whole pixels each stands on.

**Gives** boolean.

#### `self:follow_near_look()`

For one that opens when the player is near: goes on from a look that has played out, the look that follows played from this very update. Coming out of a look it rests in, it looks about it: shut, it opens if the player is near and nothing holds it shut; open, it closes if they are not near, or if it is held shut.

#### `self:let_through()`

Stops standing in the way, having opened. Where the game's rules say so (barrier among enemies stands out its update), one that takes its turns with the enemies is counted on, as it was when the update opened, among what the player can run into: its solid part stands out the update, stopping the player once more, and is taken away as its next turn begins. Nothing else of it is met from now on.

#### `self:triggered(what)`

Told something, it takes it up at once; but told while the room's objects are held still, it takes it up as its first turn after begins, however long they are held, the last thing told standing: what it was told waits to be read until its own turn runs.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | "open", "close" or "toggle"; any other word is an error once it is taken up. |

#### `self:take_up(what)`

Does what it is told: opens, closes, or toggles between them.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | "open", "close" or "toggle", which is lost on one that has not come to rest. |

#### `self:step_look()`

Moves what shows it on by one update, and goes on to what follows a look that has played out. A look gives way on the update after its last, as a frame of it gives way to the next: one that opens stops blocking then, and what follows shows from that update.

#### `self:waits_to_shut(showing)`

Whether the next step of `showing` would shut it, let go, on a player it is to wait for.

| Given | Written as | What it is |
| --- | --- | --- |
| `showing` | something of the game's own, to keep and to give back | What plays its look, held where it is while this says so. |

**Gives** boolean: true while it is to wait.

#### `self:take(name)`

Takes up the look of that name and plays its first update on this one.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The look's name, as show takes it. |

#### `self:show(name)`

Shows the timeline of that name, if its data has one; a look it has none for falls back to "closed" or shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The look, as "closed" or "opening"; a plain barrier's own timeline for it is found by this name too. |

#### `self:stand_as(cues)`

Stands in the way as a look's step says: blocking or not; with its solid part so many pixels tall from its top ("solid_height:"); with only so many pixels at each end of its length solid and its middle letting through ("solid_ends:"), or whole again ("solid_whole"). A step may also shut it, and ask for its closing sound ("close_sound") or any sound by name ("sound:").

| Given | Written as | What it is |
| --- | --- | --- |
| `cues` | something of the game's own, to keep and to give back | The cues of the step just reached, done in order; one it does not know is passed over. |

#### `self:far_solid()`

The second of its solid colliders, which is the far end of a solid part that is only its two ends.

**Gives** text, the name of the part or nil.

#### `self:shape_solid_ends(each)`

Makes its solid part only `each` pixels at each end of its length, down it when it is taller than wide and along it otherwise, the middle letting through; or whole again for nought. The far end is a solid collider of its own, which a barrier that stands so must have.

| Given | Written as | What it is |
| --- | --- | --- |
| `each` | whole number | How many pixels long each end is; zero for a solid part that is whole. |

#### `self:set_solid(solid)`

Turns the barrier's solid and its hurtboxes on or off together.

| Given | Written as | What it is |
| --- | --- | --- |
| `solid` | boolean | Whether it stands in the way, and can be hit, from now on. |

#### `self:stage()`

What it is doing, which is what it shows; none before it is in a room.

**Gives** the name of the state it is in or nil.

#### `self:health()`

What it has left before it opens; full again each time it is shut, and 1 while it is plain.

**Gives** whole number.

#### `self:set_health(health)`

Sets it: what it has left before it opens; full again each time it is shut, and 1 while it is plain.

| Given | Written as | What it is |
| --- | --- | --- |
| `health` | whole number | What it has left before it opens; full again each time it is shut, and 1 while it is plain. |

#### `self:plain()`

Whether it was set up plain, as one opened before and remembered so (plain).

**Gives** boolean.

#### `self:set_plain(plain)`

Sets it: whether it was set up plain, as one opened before and remembered so (plain).

| Given | Written as | What it is |
| --- | --- | --- |
| `plain` | boolean | Whether it was set up plain, as one opened before and remembered so (plain). |

#### `self:player_was_inside()`

For one that closes once the player has gone through: whether they were in it, or touching it, on the update before.

**Gives** boolean.

#### `self:set_player_was_inside(player_was_inside)`

Sets it: for one that closes once the player has gone through: whether they were in it, or touching it, on the update before.

| Given | Written as | What it is |
| --- | --- | --- |
| `player_was_inside` | boolean | For one that closes once the player has gone through: whether they were in it, or touching it, on the update before. |

#### `self:timelines()`

The timelines its data names, one for each look it has.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines its data names, one for each look it has.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines its data names, one for each look it has. |

#### `self:showing()`

What plays the look it shows now; null while it shows nothing.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_showing(showing?)`

Sets it: what plays the look it shows now; null while it shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `showing` | something of the game's own, to keep and to give back; may be left out | What plays the look it shows now; null while it shows nothing. |

#### `self:settling()`

Whether it has ended a move to open or shut and has yet to show where the move ended through one whole update: it comes to rest only then, and until it does a toggle is lost on it (take up).

**Gives** boolean.

#### `self:set_settling(settling)`

Sets it: whether it has ended a move to open or shut and has yet to show where the move ended through one whole update: it comes to rest only then, and until it does a toggle is lost on it (take up).

| Given | Written as | What it is |
| --- | --- | --- |
| `settling` | boolean | Whether it has ended a move to open or shut and has yet to show where the move ended through one whole update: it comes to rest only then, and until it does a toggle is lost on it (take up). |

#### `self:appearing()`

Whether one that opens when the player is near has yet to look how near they are since its room was set up.

**Gives** boolean.

#### `self:set_appearing(appearing)`

Sets it: whether one that opens when the player is near has yet to look how near they are since its room was set up.

| Given | Written as | What it is |
| --- | --- | --- |
| `appearing` | boolean | Whether one that opens when the player is near has yet to look how near they are since its room was set up. |

#### `self:solid_stands_out()`

Whether its solid part, done blocking, stands out the update it let go on (let through).

**Gives** boolean.

#### `self:set_solid_stands_out(solid_stands_out)`

Sets it: whether its solid part, done blocking, stands out the update it let go on (let through).

| Given | Written as | What it is |
| --- | --- | --- |
| `solid_stands_out` | boolean | Whether its solid part, done blocking, stands out the update it let go on (let through). |

#### `self:told_while_held()`

What it was last told while the room's objects were held still, which it takes up at the start of its first turn after (triggered); null when it holds nothing told.

**Gives** text or nil.

#### `self:set_told_while_held(told_while_held?)`

Sets it: what it was last told while the room's objects were held still, which it takes up at the start of its first turn after (triggered); null when it holds nothing told.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_while_held` | text; may be left out | What it was last told while the room's objects were held still, which it takes up at the start of its first turn after (triggered); null when it holds nothing told. |

#### `self:last_hit()`

The damage that has come to it and has not yet been taken (take last hit): of every hit since, or, where the game's barriers take only the last (barrier takes only last hit), of the last alone, a later hit taking the place of an earlier one whatever either does. None when no hit waits.

**Gives** whole number or nil.

#### `self:set_last_hit(last_hit?)`

Sets it: the damage that has come to it and has not yet been taken (take last hit): of every hit since, or, where the game's barriers take only the last (barrier takes only last hit), of the last alone, a later hit taking the place of an earlier one whatever either does. None when no hit waits.

| Given | Written as | What it is |
| --- | --- | --- |
| `last_hit` | whole number; may be left out | The damage that has come to it and has not yet been taken (take last hit): of every hit since, or, where the game's barriers take only the last (barrier takes only last hit), of the last alone, a later hit taking the place of an earlier one whatever either does. None when no hit waits. |

#### `self:plain_opened_by()`

The kinds of hit that open it once it is plain; none listed when any hit does.

**Gives** something of the game's own, to keep and to give back.

#### `self:reactions()`

What its data says of the hits that take no notice of it or that it swallows ("reactions", as an enemy's are written; passes, swallows). A barrier with none refuses or is worn by every hit that lands on it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_reactions(reactions)`

Sets it: what its data says of the hits that take no notice of it or that it swallows ("reactions", as an enemy's are written; passes, swallows). A barrier with none refuses or is worn by every hit that lands on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `reactions` | something of the game's own, to keep and to give back | What its data says of the hits that take no notice of it or that it swallows ("reactions", as an enemy's are written; passes, swallows). A barrier with none refuses or is worn by every hit that lands on it. |

#### `self:solid_whole()`

Its solid part as its data sizes it, before any step of a look reshapes it.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_solid_whole(left?, top?, width?, height?)`

Sets it: its solid part as its data sizes it, before any step of a look reshapes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | Its solid part as its data sizes it, before any step of a look reshapes it. |
| `top` | whole number; may be left out | Its solid part as its data sizes it, before any step of a look reshapes it. |
| `width` | whole number; may be left out | Its solid part as its data sizes it, before any step of a look reshapes it. |
| `height` | whole number; may be left out | Its solid part as its data sizes it, before any step of a look reshapes it. |

### barrier: what your code may give

#### `damaged_by(self)`

The amount each accepted hit kind takes off, by the kind's name. A kind not listed does nothing.

**Gives** table of whole number by text.

#### `refused_sound(self)`

The sound of a hit it does not take, by name; empty for none.

**Gives** text.

#### `held_shut_by(self)`

A condition that holds the barrier shut while it is false; null when nothing does.

**Gives** something of the game's own, to keep and to give back or nil.

#### `held_open_by(self)`

A condition that holds the barrier open while it is true, from the room's setting up on: it stands open, nothing remembered and no one told, showing its "held_open" look over and over. The condition is looked at each time that look has played through: no longer held, the barrier plays its "let_go" look, standing open still until a step of that shuts it. Null when nothing holds it open. A door's cap that does not shut behind the player until something has happened is held so.

**Gives** something of the game's own, to keep and to give back or nil.

#### `shuts_once_clear(self)`

Whether one let go (held open by) waits to be shut until the player is clear of where it stands, so that it never shuts on them.

**Gives** boolean.

#### `comes_back(self)`

What an open barrier does.

**Gives** one of "never", "after_passing", "next_setup", "at_once".

#### `remembered(self)`

How the barrier is set up once it has been opened and remembered.

**Gives** one of "open", "plain".

#### `plain_once(self)`

The fact that, once recorded, has it set up plain, as one opened and remembered so (plain); empty for none.

**Gives** text.

#### `stand_as_head(self, data_file, remembered_as, plain_once)`

Makes it what the world's layout says stands at its exit, before it is set up: of that kind, held shut and open by nothing, and remembered plainly.

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The kind's data file. |
| `remembered_as` | text | What its opening is remembered as; empty for nothing. |
| `plain_once` | text | What, once so, leaves it plain; empty for nothing. |

#### `be_there_always(self)`

Has it be there whenever its room is, before it is set up, whatever it was there by.

#### `tells_when_opened(self)`

The things told when it opens.

**Gives** something of the game's own, to keep and to give back.

#### `tells_what(self)`

What they are told.

**Gives** text.

#### `closes_behind_entry(self)`

The entry point of its room whose use has it stand open as the room is set up and close behind the player: arriving there they have come through it, and it plays its "closing_behind" look, open and letting through until the step of that look that shuts it. One that is open anyway stays open. Empty for none.

**Gives** text.

#### `opens_when_near(self)`

How near the player must come, in whole pixels both across and down from where it stands, for it to open by itself; it closes again once they are farther. Zero for one that does not. One held shut stays shut however near they are. It does not look on every update: it looks each time the look it rests in, shut, held shut or open, has played through, and the look that follows is played from that very update. As its room is set up it stands open and unseen; looking for the first time it stays so, or is shut at once with no closing shown, or, held shut, shows itself shutting.

**Gives** whole number.

#### `drawn_nowhere(self)`

Whether it is drawn nowhere, what lies about it showing in its place: it stands, answers hits and sounds as any does, as a door's cap the rock a room shows over its doorway covers.

**Gives** boolean.

#### `is_open(self)`

Whether the barrier is open.

**Gives** boolean.

#### `has_opened(self)`

Whether the barrier is open and has finished showing itself opening.

**Gives** boolean.

#### `covers(self, area_left, area_top, area_width, area_height)`

Whether the barrier's solid part, where it stands, lies over any of `area`, blocking just now or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |
| `area_top` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |
| `area_width` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |
| `area_height` | whole number | A part of the room, in its pixels, as what an item takes up or the player's body. |

**Gives** boolean: true where it lies over any of it.

#### `is_sealed(self)`

Whether the barrier is held shut by its condition right now.

**Gives** boolean.

#### `is_dark(self)`

Whether what of it gives off light gives none now: while it is held shut, unless its kind says otherwise.

**Gives** boolean.

#### `condition_holds_shut(self)`

Whether its condition would hold it shut right now, open or not. One set up plain, opened once and remembered, is held by no condition any more.

**Gives** boolean.

#### `show_as_it_stands(self)`

Shows the look it rests in as it stands: open, held shut (shutting first where it shows that), or closed.

#### `is_hit_by(self, side)`

Whether hits of a side can land on it now: not the enemies', and none while it is open or not shown yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `is_of_the_room(self)`

Its blocks are the room's.

**Gives** boolean.

#### `take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Takes a hit that landed on it, which opens it, wears it down or does nothing, as its data says of the hit's kinds.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of it the hit landed on. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what became of the hit.

#### `take_last_hit(self)`

Takes the last hit that came to it, if one waits: hurt by it, or opened once its health is gone. The room has it taken once the player's shots have all moved, before the player moves, and it takes one that came later as its own turn begins.

#### `take_damage(self, damage)`

Takes `damage` from the last hit that came to it: hurt by it, or opened once its health is gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | How much of its health goes, above zero. |

#### `stand_open(self)`

Has the barrier stand open already, gone from the room, with no opening to show and nothing told or remembered: as one remembered open is set up, and as play begun in a room where it was opened before finds it.

#### `open(self)`

Opens the barrier: it stops blocking, is recorded as gone, and is remembered if it is one that is.

#### `tell(self)`

Tells everything it tells when it opens.

#### `close(self)`

Closes the barrier at full strength.

#### `shut(self, heard)`

Shuts it where it stands, at full strength, whatever it goes on showing; its closing is heard unless `heard` says not.

| Given | Written as | What it is |
| --- | --- | --- |
| `heard` | boolean | Whether its closing sound is asked for. |

#### `player_is_near(self)`

Whether the player is nearer than opens when near both across and down, by the whole pixels each stands on.

**Gives** boolean.

#### `follow_near_look(self)`

For one that opens when the player is near: goes on from a look that has played out, the look that follows played from this very update. Coming out of a look it rests in, it looks about it: shut, it opens if the player is near and nothing holds it shut; open, it closes if they are not near, or if it is held shut.

#### `let_through(self)`

Stops standing in the way, having opened. Where the game's rules say so (barrier among enemies stands out its update), one that takes its turns with the enemies is counted on, as it was when the update opened, among what the player can run into: its solid part stands out the update, stopping the player once more, and is taken away as its next turn begins. Nothing else of it is met from now on.

#### `triggered(self, what)`

Told something, it takes it up at once; but told while the room's objects are held still, it takes it up as its first turn after begins, however long they are held, the last thing told standing: what it was told waits to be read until its own turn runs.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | "open", "close" or "toggle"; any other word is an error once it is taken up. |

#### `take_up(self, what)`

Does what it is told: opens, closes, or toggles between them.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | "open", "close" or "toggle", which is lost on one that has not come to rest. |

#### `damage_from(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

How much a hit takes off: the most that any kind it carries takes off, or what any hit does.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** whole number: how much is taken off; none for a hit it does not answer.

#### `step_look(self)`

Moves what shows it on by one update, and goes on to what follows a look that has played out. A look gives way on the update after its last, as a frame of it gives way to the next: one that opens stops blocking then, and what follows shows from that update.

#### `waits_to_shut(self, showing)`

Whether the next step of `showing` would shut it, let go, on a player it is to wait for.

| Given | Written as | What it is |
| --- | --- | --- |
| `showing` | something of the game's own, to keep and to give back | What plays its look, held where it is while this says so. |

**Gives** boolean: true while it is to wait.

#### `take(self, name)`

Takes up the look of that name and plays its first update on this one.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The look's name, as show takes it. |

#### `show(self, name)`

Shows the timeline of that name, if its data has one; a look it has none for falls back to "closed" or shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The look, as "closed" or "opening"; a plain barrier's own timeline for it is found by this name too. |

#### `stand_as(self, cues)`

Stands in the way as a look's step says: blocking or not; with its solid part so many pixels tall from its top ("solid_height:"); with only so many pixels at each end of its length solid and its middle letting through ("solid_ends:"), or whole again ("solid_whole"). A step may also shut it, and ask for its closing sound ("close_sound") or any sound by name ("sound:").

| Given | Written as | What it is |
| --- | --- | --- |
| `cues` | something of the game's own, to keep and to give back | The cues of the step just reached, done in order; one it does not know is passed over. |

#### `far_solid(self)`

The second of its solid colliders, which is the far end of a solid part that is only its two ends.

**Gives** text, the name of the part or nil.

#### `shape_solid_ends(self, each)`

Makes its solid part only `each` pixels at each end of its length, down it when it is taller than wide and along it otherwise, the middle letting through; or whole again for nought. The far end is a solid collider of its own, which a barrier that stands so must have.

| Given | Written as | What it is |
| --- | --- | --- |
| `each` | whole number | How many pixels long each end is; zero for a solid part that is whole. |

#### `set_solid(self, solid)`

Turns the barrier's solid and its hurtboxes on or off together.

| Given | Written as | What it is |
| --- | --- | --- |
| `solid` | boolean | Whether it stands in the way, and can be hit, from now on. |
