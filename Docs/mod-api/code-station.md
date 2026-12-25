# What the game offers mods' code: station

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## station

A station: it holds the player while it works, then grants or records its result. What it does is a setting: save the game, reveal the area's map, or refill listed inventory amounts. How the player comes to use it is another: standing in it, or running against one of its sides. It may ask first, show itself working, and say when it is done.

It has all a [object](code-object.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### station: what you can call

#### `self:kind()`

What the station does.

**Gives** one of "saves", "reveals_map", "refills".

#### `self:set_kind(kind)`

Sets it: what the station does.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | one of "saves", "reveals_map", "refills" | What the station does. |

#### `self:how_used()`

How the player comes to use it.

**Gives** one of "standing_in", "running_against".

#### `self:set_how_used(how_used)`

Sets it: how the player comes to use it.

| Given | Written as | What it is |
| --- | --- | --- |
| `how_used` | one of "standing_in", "running_against" | How the player comes to use it. |

#### `self:takes_on_update_after()`

Whether one who stands in it is taken on the update after the one they first stood plainly in it on, not on that update: for a station that is a floor their movement touches, and that answers the touch on its next turn. Read only by a station used by standing in it.

**Gives** boolean.

#### `self:set_takes_on_update_after(takes_on_update_after)`

Sets it: whether one who stands in it is taken on the update after the one they first stood plainly in it on, not on that update: for a station that is a floor their movement touches, and that answers the touch on its next turn. Read only by a station used by standing in it.

| Given | Written as | What it is |
| --- | --- | --- |
| `takes_on_update_after` | boolean | Whether one who stands in it is taken on the update after the one they first stood plainly in it on, not on that update: for a station that is a floor their movement touches, and that answers the touch on its next turn. Read only by a station used by standing in it. |

#### `self:size()`

The station's width and height, in pixels; its top-left is where it stands.

**Gives** x: whole number, y: whole number.

#### `self:set_size(x, y)`

Sets it: the station's width and height, in pixels; its top-left is where it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The station's width and height, in pixels; its top-left is where it stands. Across. |
| `y` | whole number | The station's width and height, in pixels; its top-left is where it stands. Down. |

#### `self:work_updates()`

How many updates the station works for.

**Gives** whole number.

#### `self:set_work_updates(work_updates)`

Sets it: how many updates the station works for.

| Given | Written as | What it is |
| --- | --- | --- |
| `work_updates` | whole number | How many updates the station works for. |

#### `self:fast_save_updates()`

For a station that saves, how many updates it works for in place of work updates where the game has its saves made fast.

**Gives** whole number.

#### `self:set_fast_save_updates(fast_save_updates)`

Sets it: for a station that saves, how many updates it works for in place of work updates where the game has its saves made fast.

| Given | Written as | What it is |
| --- | --- | --- |
| `fast_save_updates` | whole number | For a station that saves, how many updates it works for in place of work updates where the game has its saves made fast. |

#### `self:resumes_at()`

For a station that saves: the entry point of its room a game saved here resumes at. Empty for the station itself.

**Gives** text.

#### `self:set_resumes_at(resumes_at)`

Sets it: for a station that saves: the entry point of its room a game saved here resumes at. Empty for the station itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `resumes_at` | text | For a station that saves: the entry point of its room a game saved here resumes at. Empty for the station itself. |

#### `self:asks_first()`

The message that asks whether to use it, by name, answered yes or no; empty when it does not ask.

**Gives** text.

#### `self:set_asks_first(asks_first)`

Sets it: the message that asks whether to use it, by name, answered yes or no; empty when it does not ask.

| Given | Written as | What it is |
| --- | --- | --- |
| `asks_first` | text | The message that asks whether to use it, by name, answered yes or no; empty when it does not ask. |

#### `self:done_message()`

The message shown once it has finished, by name; empty for none.

**Gives** text.

#### `self:set_done_message(done_message)`

Sets it: the message shown once it has finished, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `done_message` | text | The message shown once it has finished, by name; empty for none. |

#### `self:message_hold_updates()`

How many updates that message stays up before it can be dismissed.

**Gives** whole number.

#### `self:set_message_hold_updates(message_hold_updates)`

Sets it: how many updates that message stays up before it can be dismissed.

| Given | Written as | What it is |
| --- | --- | --- |
| `message_hold_updates` | whole number | How many updates that message stays up before it can be dismissed. |

#### `self:pauses_after()`

Whether the game pauses, on its pause screen, once that message has been dismissed. The station then keeps hold of the player until that pause has ended.

**Gives** boolean.

#### `self:set_pauses_after(pauses_after)`

Sets it: whether the game pauses, on its pause screen, once that message has been dismissed. The station then keeps hold of the player until that pause has ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `pauses_after` | boolean | Whether the game pauses, on its pause screen, once that message has been dismissed. The station then keeps hold of the player until that pause has ended. |

#### `self:pause_wait_updates()`

For one that pauses the game, how many updates it waits before it does where its message is not shown (shows done message), keeping hold of the player meanwhile.

**Gives** whole number.

#### `self:set_pause_wait_updates(pause_wait_updates)`

Sets it: for one that pauses the game, how many updates it waits before it does where its message is not shown (shows done message), keeping hold of the player meanwhile.

| Given | Written as | What it is |
| --- | --- | --- |
| `pause_wait_updates` | whole number | For one that pauses the game, how many updates it waits before it does where its message is not shown (shows done message), keeping hold of the player meanwhile. |

#### `self:rest_timeline()`

The data file of the timeline its visuals show at rest; empty for none.

**Gives** text.

#### `self:set_rest_timeline(rest_timeline)`

Sets it: the data file of the timeline its visuals show at rest; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_timeline` | text | The data file of the timeline its visuals show at rest; empty for none. |

#### `self:working_timeline()`

The data file of the timeline its visuals show while it works; empty for a station whose display at rest runs on unbroken through its work.

**Gives** text.

#### `self:set_working_timeline(working_timeline)`

Sets it: the data file of the timeline its visuals show while it works; empty for a station whose display at rest runs on unbroken through its work.

| Given | Written as | What it is |
| --- | --- | --- |
| `working_timeline` | text | The data file of the timeline its visuals show while it works; empty for a station whose display at rest runs on unbroken through its work. |

#### `self:done_timeline()`

The data file of the timeline its visuals show at rest once it has nothing more to do: a map station whose area's map is revealed. Empty for the one it shows at rest.

**Gives** text.

#### `self:set_done_timeline(done_timeline)`

Sets it: the data file of the timeline its visuals show at rest once it has nothing more to do: a map station whose area's map is revealed. Empty for the one it shows at rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `done_timeline` | text | The data file of the timeline its visuals show at rest once it has nothing more to do: a map station whose area's map is revealed. Empty for the one it shows at rest. |

#### `self:working_effect()`

The data file of the timeline of an effect it leaves as it starts to work; empty for none.

**Gives** text.

#### `self:set_working_effect(working_effect)`

Sets it: the data file of the timeline of an effect it leaves as it starts to work; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `working_effect` | text | The data file of the timeline of an effect it leaves as it starts to work; empty for none. |

#### `self:working_effect_on_right()`

The data file of the timeline of the effect it leaves instead when the player uses it from its right side; empty for the same one.

**Gives** text.

#### `self:set_working_effect_on_right(working_effect_on_right)`

Sets it: the data file of the timeline of the effect it leaves instead when the player uses it from its right side; empty for the same one.

| Given | Written as | What it is |
| --- | --- | --- |
| `working_effect_on_right` | text | The data file of the timeline of the effect it leaves instead when the player uses it from its right side; empty for the same one. |

#### `self:working_effect_at()`

Where that effect is left, in pixels from where the station stands.

**Gives** x: whole number, y: whole number.

#### `self:set_working_effect_at(x, y)`

Sets it: where that effect is left, in pixels from where the station stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where that effect is left, in pixels from where the station stands. Across. |
| `y` | whole number | Where that effect is left, in pixels from where the station stands. Down. |

#### `self:working_effect_holds_place()`

Whether that effect holds one of the room's places for what its enemies launch and leave, and so is not left when none is free (spawn). It does not, unless the station says.

**Gives** boolean.

#### `self:set_working_effect_holds_place(working_effect_holds_place)`

Sets it: whether that effect holds one of the room's places for what its enemies launch and leave, and so is not left when none is free (spawn). It does not, unless the station says.

| Given | Written as | What it is |
| --- | --- | --- |
| `working_effect_holds_place` | boolean | Whether that effect holds one of the room's places for what its enemies launch and leave, and so is not left when none is free (spawn). It does not, unless the station says. |

#### `self:start_sound()`

The sound of it starting to work, by name; empty for none.

**Gives** text.

#### `self:set_start_sound(start_sound)`

Sets it: the sound of it starting to work, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `start_sound` | text | The sound of it starting to work, by name; empty for none. |

#### `self:stop_sound()`

The sound that cuts its start sound short, by name, asked for as its work ends before that sound would have: as a save made unasked is left, or a fast save is done (save ease). Empty for none.

**Gives** text.

#### `self:set_stop_sound(stop_sound)`

Sets it: the sound that cuts its start sound short, by name, asked for as its work ends before that sound would have: as a save made unasked is left, or a fast save is done (save ease). Empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `stop_sound` | text | The sound that cuts its start sound short, by name, asked for as its work ends before that sound would have: as a save made unasked is left, or a fast save is done (save ease). Empty for none. |

#### `self:done_sound()`

The sound of it finishing, by name; empty for none.

**Gives** text.

#### `self:set_done_sound(done_sound)`

Sets it: the sound of it finishing, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `done_sound` | text | The sound of it finishing, by name; empty for none. |

#### `self:done_sound_after()`

How many updates after it has finished that sound is asked for; none for the update it finishes on.

**Gives** whole number.

#### `self:set_done_sound_after(done_sound_after)`

Sets it: how many updates after it has finished that sound is asked for; none for the update it finishes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `done_sound_after` | whole number | How many updates after it has finished that sound is asked for; none for the update it finishes on. |

#### `self:rest_updates()`

How many updates after it has finished it takes no one: until it has come back to rest.

**Gives** whole number.

#### `self:set_rest_updates(rest_updates)`

Sets it: how many updates after it has finished it takes no one: until it has come back to rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_updates` | whole number | How many updates after it has finished it takes no one: until it has come back to rest. |

#### `self:work_done()`

How much of its work it has done, from 0 to 1; none while it is not working.

**Gives** number or nil.

#### `self:area()`

The region of the room the station covers.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:prelude_for(player)`

What the station does with the player it has taken before it asks whether to be used, one update at a time: nothing, unless a station of the game says. It holds them through it.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who stands in it and is about to be held, as they stand. |

**Gives** something of the game's own, to keep and to give back or nil: what goes on until it is done, and only then the question; null for a station that asks at once.

#### `self:asks()`

Whether the station asks before it works: one that has a question, unless it saves and the game has its saves made without one (no prompt).

**Gives** boolean.

#### `self:skips_question()`

Whether the station has a question and the game has it skipped (no prompt).

**Gives** boolean.

#### `self:eases(ease)`

Whether it saves, and the game eases its saves so now (save ease of).

| Given | Written as | What it is |
| --- | --- | --- |
| `ease` | one of "none", "fast", "no_prompt", "no_pause", "no_holds_for_visit" | One way a save may be eased, as that it is made without its question. |

**Gives** boolean: true where it does.

#### `self:leaves_unasked_save(player)`

Whether the player, held by a save made unasked, asks to leave it on this update: a press of left, right or jump. A held player plays nothing and so reads no input of their own; by the objects' turn the room has had them see this update's (see input).

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who it holds, asked for the input they were shown on this update. |

**Gives** boolean: true where they ask to.

#### `self:ask_or_begin(effect, held)`

Asks first where it does; otherwise takes hold of the player, if it has not, and begins its work.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect its work is to leave; empty for none. |
| `held` | boolean | Whether it holds the player already. |

#### `self:cut_work_short()`

Ends what its work began before they would have ended on their own: puts away the effect its work showed, where it showed one and it is still shown, and cuts its start sound short (stop sound).

#### `self:ask(effect, held)`

Asks whether to be used. The answer is acted on as the question hands back, in the update that asked it and before the rest of that update is played: a yes takes hold of the player, if the station does not hold them already, and begins the work there; a no lets go of one it holds.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect its work is to leave after a yes; empty for none. |
| `held` | boolean | Whether it holds the player already, and so lets go of them after a no. |

#### `self:side_run_against(player)`

Which side of the station the player has run against, or null when they have not: on the ground, having moved through this update as one who has run into a wall (moved against wall), facing the station and against it, aiming straight ahead.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who may have run into it, their move of this update made. |

**Gives** one of "left", "right" or nil: the side; none when they have not.

#### `self:beside(player)`

Whether the player stands against either side of the station, whatever they do there.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Whose body is looked at: whether its left or right edge meets the station's, level with it. |

**Gives** boolean: true while they do.

#### `self:hold(player)`

Takes hold of the player; one who stands in the station is put at the middle of its width, facing out. One who runs against it is held as they stood against it, and goes on so as they are let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who is to use it, put in the state of one using a station until they are let go. |

#### `self:begin_work(effect)`

Begins its work: the save asked for, unless it is one made unasked, its working look and sound begun, and its effect left.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for none. |

#### `self:request_save()`

Asks for the game to be saved, to resume at this station or at the entry point it names.

#### `self:can_be_used(player)`

Whether the station has anything to do for the player: a refill station does nothing for one who is full, unless its data says it works for them all the same, and a map station nothing once its area's map is revealed.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who would use it, whose inventory says whether they are full. |

**Gives** boolean: true where it has something to do.

#### `self:map_is_revealed()`

Whether the map of the area the room lies in has been revealed.

**Gives** boolean.

#### `self:show_at_rest()`

Shows the station at rest: as one with nothing more to do, where it has a look for that and it is so.

#### `self:finish(player)`

Grants or records the station's result.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who used it, whose inventory a refill fills. |

#### `self:show(timeline)`

Starts its visuals on a timeline; empty leaves them as they are.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's data file, played from its start. |

#### `self:working()`

The updates of its work still to come, while it is busy.

**Gives** whole number of updates left.

#### `self:set_working(working)`

Sets it: the updates of its work still to come, while it is busy.

| Given | Written as | What it is |
| --- | --- | --- |
| `working` | whole number of updates left | The updates of its work still to come, while it is busy. |

#### `self:done_sound_wait()`

The updates left before the sound of its finishing is asked for; over when none is waiting.

**Gives** whole number of updates left.

#### `self:set_done_sound_wait(done_sound_wait)`

Sets it: the updates left before the sound of its finishing is asked for; over when none is waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `done_sound_wait` | whole number of updates left | The updates left before the sound of its finishing is asked for; over when none is waiting. |

#### `self:resting()`

The updates left before it takes anyone again.

**Gives** whole number of updates left.

#### `self:set_resting(resting)`

Sets it: the updates left before it takes anyone again.

| Given | Written as | What it is |
| --- | --- | --- |
| `resting` | whole number of updates left | The updates left before it takes anyone again. |

#### `self:pause_wait()`

The updates left before it pauses the game, its message not shown; over when it is not to.

**Gives** whole number of updates left.

#### `self:set_pause_wait(pause_wait)`

Sets it: the updates left before it pauses the game, its message not shown; over when it is not to.

| Given | Written as | What it is |
| --- | --- | --- |
| `pause_wait` | whole number of updates left | The updates left before it pauses the game, its message not shown; over when it is not to. |

#### `self:finished()`

Whether its work was finished on its last update.

**Gives** boolean.

#### `self:set_finished(finished)`

Sets it: whether its work was finished on its last update.

| Given | Written as | What it is |
| --- | --- | --- |
| `finished` | boolean | Whether its work was finished on its last update. |

#### `self:busy()`

Whether it is at work, from its work's beginning until it has finished or been left.

**Gives** boolean.

#### `self:set_busy(busy)`

Sets it: whether it is at work, from its work's beginning until it has finished or been left.

| Given | Written as | What it is |
| --- | --- | --- |
| `busy` | boolean | Whether it is at work, from its work's beginning until it has finished or been left. |

#### `self:asking()`

Whether its question has been asked for and not yet answered.

**Gives** boolean.

#### `self:set_asking(asking)`

Sets it: whether its question has been asked for and not yet answered.

| Given | Written as | What it is |
| --- | --- | --- |
| `asking` | boolean | Whether its question has been asked for and not yet answered. |

#### `self:used_this_visit()`

Whether one stood in has been used or refused since the room was set up, or the room was entered in it, so that it takes no one until the room is entered anew.

**Gives** boolean.

#### `self:set_used_this_visit(used_this_visit)`

Sets it: whether one stood in has been used or refused since the room was set up, or the room was entered in it, so that it takes no one until the room is entered anew.

| Given | Written as | What it is |
| --- | --- | --- |
| `used_this_visit` | boolean | Whether one stood in has been used or refused since the room was set up, or the room was entered in it, so that it takes no one until the room is entered anew. |

#### `self:to_step_out()`

Whether the player left a save made unasked and is still to step out of the station before it takes them again.

**Gives** boolean.

#### `self:set_to_step_out(to_step_out)`

Sets it: whether the player left a save made unasked and is still to step out of the station before it takes them again.

| Given | Written as | What it is |
| --- | --- | --- |
| `to_step_out` | boolean | Whether the player left a save made unasked and is still to step out of the station before it takes them again. |

#### `self:prelude()`

What it does with the player it holds before it asks, while that goes on; null when nothing does.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_prelude(prelude?)`

Sets it: what it does with the player it holds before it asks, while that goes on; null when nothing does.

| Given | Written as | What it is |
| --- | --- | --- |
| `prelude` | something of the game's own, to keep and to give back; may be left out | What it does with the player it holds before it asks, while that goes on; null when nothing does. |

#### `self:effect()`

The effect its work leaves, kept from the update it took the player on through its prelude.

**Gives** text.

#### `self:set_effect(effect)`

Sets it: the effect its work leaves, kept from the update it took the player on through its prelude.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The effect its work leaves, kept from the update it took the player on through its prelude. |

#### `self:stood_in_last_update()`

Whether one who stands in it stood plainly in it on the update before: one that takes on the update after (takes on update after) takes them then.

**Gives** boolean.

#### `self:set_stood_in_last_update(stood_in_last_update)`

Sets it: whether one who stands in it stood plainly in it on the update before: one that takes on the update after (takes on update after) takes them then.

| Given | Written as | What it is |
| --- | --- | --- |
| `stood_in_last_update` | boolean | Whether one who stands in it stood plainly in it on the update before: one that takes on the update after (takes on update after) takes them then. |

#### `self:held_at()`

The side of a station run against that took hold of the player as their run met it, asking nothing first; its work begins on its own turn (on step). Null while it holds no one so.

**Gives** one of "left", "right" or nil.

#### `self:set_held_at(held_at?)`

Sets it: the side of a station run against that took hold of the player as their run met it, asking nothing first; its work begins on its own turn (on step). Null while it holds no one so.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_at` | one of "left", "right"; may be left out | The side of a station run against that took hold of the player as their run met it, asking nothing first; its work begins on its own turn (on step). Null while it holds no one so. |

#### `self:unasked()`

Whether the work under way saves as it ends, unasked, and may be left before then with nothing saved.

**Gives** boolean.

#### `self:set_unasked(unasked)`

Sets it: whether the work under way saves as it ends, unasked, and may be left before then with nothing saved.

| Given | Written as | What it is |
| --- | --- | --- |
| `unasked` | boolean | Whether the work under way saves as it ends, unasked, and may be left before then with nothing saved. |

#### `self:tells_in_notice()`

Whether that the work under way is done is told in a notice play goes on under.

**Gives** boolean.

#### `self:set_tells_in_notice(tells_in_notice)`

Sets it: whether that the work under way is done is told in a notice play goes on under.

| Given | Written as | What it is |
| --- | --- | --- |
| `tells_in_notice` | boolean | Whether that the work under way is done is told in a notice play goes on under. |

#### `self:work_length()`

How many updates the work last begun lasts in all, which how far along it is is told by (work done).

**Gives** whole number.

#### `self:set_work_length(work_length)`

Sets it: how many updates the work last begun lasts in all, which how far along it is is told by (work done).

| Given | Written as | What it is |
| --- | --- | --- |
| `work_length` | whole number | How many updates the work last begun lasts in all, which how far along it is is told by (work done). |

#### `self:working_effect_field()`

The effect the work last begun left, put away where the work is cut short; it may have played out already. Null for none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_working_effect_field(working_effect_field?)`

Sets it: the effect the work last begun left, put away where the work is cut short; it may have played out already. Null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `working_effect_field` | something of the game's own, to keep and to give back; may be left out | The effect the work last begun left, put away where the work is cut short; it may have played out already. Null for none. |

#### `self:notice_up()`

Where a save's notice may still be up: whether the player has stepped out of the station since; null where no such notice is.

**Gives** boolean or nil.

#### `self:set_notice_up(notice_up?)`

Sets it: where a save's notice may still be up: whether the player has stepped out of the station since; null where no such notice is.

| Given | Written as | What it is |
| --- | --- | --- |
| `notice_up` | boolean; may be left out | Where a save's notice may still be up: whether the player has stepped out of the station since; null where no such notice is. |

#### `self:before_first_update()`

Whether its first update in the room is still to come: what it showed as the room was set up stands through that one.

**Gives** boolean.

#### `self:set_before_first_update(before_first_update)`

Sets it: whether its first update in the room is still to come: what it showed as the room was set up stands through that one.

| Given | Written as | What it is |
| --- | --- | --- |
| `before_first_update` | boolean | Whether its first update in the room is still to come: what it showed as the room was set up stands through that one. |

### station: what your code may give

#### `kind(self)`

What the station does.

**Gives** one of "saves", "reveals_map", "refills".

#### `how_used(self)`

How the player comes to use it.

**Gives** one of "standing_in", "running_against".

#### `takes_on_update_after(self)`

Whether one who stands in it is taken on the update after the one they first stood plainly in it on, not on that update: for a station that is a floor their movement touches, and that answers the touch on its next turn. Read only by a station used by standing in it.

**Gives** boolean.

#### `size(self)`

The station's width and height, in pixels; its top-left is where it stands.

**Gives** x: whole number, y: whole number.

#### `work_updates(self)`

How many updates the station works for.

**Gives** whole number.

#### `fast_save_updates(self)`

For a station that saves, how many updates it works for in place of work updates where the game has its saves made fast.

**Gives** whole number.

#### `resumes_at(self)`

For a station that saves: the entry point of its room a game saved here resumes at. Empty for the station itself.

**Gives** text.

#### `asks_first(self)`

The message that asks whether to use it, by name, answered yes or no; empty when it does not ask.

**Gives** text.

#### `done_message(self)`

The message shown once it has finished, by name; empty for none.

**Gives** text.

#### `message_hold_updates(self)`

How many updates that message stays up before it can be dismissed.

**Gives** whole number.

#### `pauses_after(self)`

Whether the game pauses, on its pause screen, once that message has been dismissed. The station then keeps hold of the player until that pause has ended.

**Gives** boolean.

#### `pause_wait_updates(self)`

For one that pauses the game, how many updates it waits before it does where its message is not shown (shows done message), keeping hold of the player meanwhile.

**Gives** whole number.

#### `rest_timeline(self)`

The data file of the timeline its visuals show at rest; empty for none.

**Gives** text.

#### `working_timeline(self)`

The data file of the timeline its visuals show while it works; empty for a station whose display at rest runs on unbroken through its work.

**Gives** text.

#### `done_timeline(self)`

The data file of the timeline its visuals show at rest once it has nothing more to do: a map station whose area's map is revealed. Empty for the one it shows at rest.

**Gives** text.

#### `working_effect(self)`

The data file of the timeline of an effect it leaves as it starts to work; empty for none.

**Gives** text.

#### `working_effect_on_right(self)`

The data file of the timeline of the effect it leaves instead when the player uses it from its right side; empty for the same one.

**Gives** text.

#### `working_effect_at(self)`

Where that effect is left, in pixels from where the station stands.

**Gives** x: whole number, y: whole number.

#### `working_effect_holds_place(self)`

Whether that effect holds one of the room's places for what its enemies launch and leave, and so is not left when none is free (spawn). It does not, unless the station says.

**Gives** boolean.

#### `start_sound(self)`

The sound of it starting to work, by name; empty for none.

**Gives** text.

#### `stop_sound(self)`

The sound that cuts its start sound short, by name, asked for as its work ends before that sound would have: as a save made unasked is left, or a fast save is done (save ease). Empty for none.

**Gives** text.

#### `done_sound(self)`

The sound of it finishing, by name; empty for none.

**Gives** text.

#### `done_sound_after(self)`

How many updates after it has finished that sound is asked for; none for the update it finishes on.

**Gives** whole number.

#### `rest_updates(self)`

How many updates after it has finished it takes no one: until it has come back to rest.

**Gives** whole number.

#### `work_done(self)`

How much of its work it has done, from 0 to 1; none while it is not working.

**Gives** number or nil.

#### `area(self)`

The region of the room the station covers.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `prelude_for(self, player)`

What the station does with the player it has taken before it asks whether to be used, one update at a time: nothing, unless a station of the game says. It holds them through it.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who stands in it and is about to be held, as they stand. |

**Gives** something of the game's own, to keep and to give back or nil: what goes on until it is done, and only then the question; null for a station that asks at once.

#### `asks(self)`

Whether the station asks before it works: one that has a question, unless it saves and the game has its saves made without one (no prompt).

**Gives** boolean.

#### `skips_question(self)`

Whether the station has a question and the game has it skipped (no prompt).

**Gives** boolean.

#### `eases(self, ease)`

Whether it saves, and the game eases its saves so now (save ease of).

| Given | Written as | What it is |
| --- | --- | --- |
| `ease` | one of "none", "fast", "no_prompt", "no_pause", "no_holds_for_visit" | One way a save may be eased, as that it is made without its question. |

**Gives** boolean: true where it does.

#### `leaves_unasked_save(self, player)`

Whether the player, held by a save made unasked, asks to leave it on this update: a press of left, right or jump. A held player plays nothing and so reads no input of their own; by the objects' turn the room has had them see this update's (see input).

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who it holds, asked for the input they were shown on this update. |

**Gives** boolean: true where they ask to.

#### `ask_or_begin(self, effect, held)`

Asks first where it does; otherwise takes hold of the player, if it has not, and begins its work.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect its work is to leave; empty for none. |
| `held` | boolean | Whether it holds the player already. |

#### `cut_work_short(self)`

Ends what its work began before they would have ended on their own: puts away the effect its work showed, where it showed one and it is still shown, and cuts its start sound short (stop sound).

#### `ask(self, effect, held)`

Asks whether to be used. The answer is acted on as the question hands back, in the update that asked it and before the rest of that update is played: a yes takes hold of the player, if the station does not hold them already, and begins the work there; a no lets go of one it holds.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect its work is to leave after a yes; empty for none. |
| `held` | boolean | Whether it holds the player already, and so lets go of them after a no. |

#### `side_run_against(self, player)`

Which side of the station the player has run against, or null when they have not: on the ground, having moved through this update as one who has run into a wall (moved against wall), facing the station and against it, aiming straight ahead.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who may have run into it, their move of this update made. |

**Gives** one of "left", "right" or nil: the side; none when they have not.

#### `beside(self, player)`

Whether the player stands against either side of the station, whatever they do there.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Whose body is looked at: whether its left or right edge meets the station's, level with it. |

**Gives** boolean: true while they do.

#### `hold(self, player)`

Takes hold of the player; one who stands in the station is put at the middle of its width, facing out. One who runs against it is held as they stood against it, and goes on so as they are let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who is to use it, put in the state of one using a station until they are let go. |

#### `begin_work(self, effect)`

Begins its work: the save asked for, unless it is one made unasked, its working look and sound begun, and its effect left.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for none. |

#### `request_save(self)`

Asks for the game to be saved, to resume at this station or at the entry point it names.

#### `can_be_used(self, player)`

Whether the station has anything to do for the player: a refill station does nothing for one who is full, unless its data says it works for them all the same, and a map station nothing once its area's map is revealed.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who would use it, whose inventory says whether they are full. |

**Gives** boolean: true where it has something to do.

#### `map_is_revealed(self)`

Whether the map of the area the room lies in has been revealed.

**Gives** boolean.

#### `show_at_rest(self)`

Shows the station at rest: as one with nothing more to do, where it has a look for that and it is so.

#### `finish(self, player)`

Grants or records the station's result.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | Who used it, whose inventory a refill fills. |

#### `show(self, timeline)`

Starts its visuals on a timeline; empty leaves them as they are.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The timeline's data file, played from its start. |
