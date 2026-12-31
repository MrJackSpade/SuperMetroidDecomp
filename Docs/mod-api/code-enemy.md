# What the game offers mods' code: enemy

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## enemy

What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### enemy: what you can call

#### `self:show_look()`

Shows the enemy as it is: frozen, flashing from a hurt, or neither. A look its data gives colours for is its own pictures in those colours; one it gives none for is a tint of its picture.

#### `self:show_colours(colours?, shows, name, shown_on)`

Shows a look's colours on each of the enemy's visuals while the look shows, and takes them back when it does not: one drawn in parts takes the look whole. A change is worked out for a visual by the pictures it shows, so one that shows none yet is left until it does, and one that has the look is shown it again each update, since it may have taken up another set of its pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back; may be left out | The look's colours, as the enemy's data gives them; null for a look shown as a tint. |
| `shows` | boolean | Whether the look shows on this update. |
| `name` | text | The name the look's colours are shown under. |
| `shown_on` | something of the game's own, to keep and to give back | The visuals the look's colours are showing on now. |

#### `self:shows_hurt_flash()`

Whether the picture of this update shows the enemy's hurt flash: while the flash still runs once the turn has counted it down, on so many updates in turn as the game's definition gives the flash, by the enemies' passes counted with this one, which every enemy shares, so all that flash at once flash together. An enemy that shows its hurt its own way, and not by the flash every enemy shares, says so here.

**Gives** boolean.

#### `self:shows_frozen_look()`

Whether the picture of this update shows the frozen look: steadily while as many updates of the freeze are left as the game's definition says, and then on so many updates in turn, by the updates left.

**Gives** boolean.

#### `self:drops()`

What the enemy leaves when it is destroyed, as its data file gives it.

**Gives** something of the game's own, to keep and to give back.

#### `self:die()`

Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it.

#### `self:die_unstruck()`

Destroys the enemy in the death its data gives when no hit decides it, whatever hit last emptied its health: for an end that does not strike it, as a boss whose form ends takes the small enemies it formed with it, one of which a hit emptied before and which formed again whole since.

#### `self:die_playing(death)`

Destroys the enemy as die does, in the death it names itself: `death`, the data file of the timeline its remains play, in place of the one its data gives for what destroyed it; empty for no death to play. For an enemy whose death is settled by something of its own as it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | text | The data file of the death's timeline; empty for a death that shows nothing. |

#### `self:die_of(death, by?)`

Destroys the enemy in `death`, as die does, struck by `by`, the hit that emptied its health; null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | text | The data file of the timeline its remains play; empty to leave its drop at once. |
| `by` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health, which only the room's looks are told of here; null for none. |

#### `self:death_facts(death, by?)`

Its death as a look is told of it, in `death`, struck by `by`, as it is now: its body, its colours, the handle the room's looks know it by, whether it is frozen, the hit, and each picture it shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | text | The data file of the death's timeline; empty where it plays none. |
| `by` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health; null for a death nothing struck. |

**Gives** something of the game's own, to keep and to give back: what a look is told of the death.

#### `self:left_remains()`

What it left where it died, for what shows its death another way; none before it dies, or where its death leaves none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_left_remains(left_remains?)`

Sets it: what it left where it died, for what shows its death another way; none before it dies, or where its death leaves none.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_remains` | something of the game's own, to keep and to give back; may be left out | What it left where it died, for what shows its death another way; none before it dies, or where its death leaves none. |

#### `self:sound_of_death()`

The sound of its death, by name, as its data gives it ("death", "sound"); empty when it has none.

**Gives** text.

#### `self:death_effect_for(hit?)`

The timeline of its death by `hit`; of its death by nothing in particular when that is null.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health; null for none. |

**Gives** text: the timeline's data file; empty for a death that shows nothing.

#### `self:leave_effect_standing(file, at_x, at_y, standing?)`

Leaves an effect in the room at `at`, by the data file of its timeline; standing where `standing` says, or where what is launched and left lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, as "effects/dud_shot.json". |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |
| `standing` | one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost"; may be left out | Where it stands against the player; null for where what is launched and left lies. |

**Gives** something of the game's own, to keep and to give back: the effect left.

#### `self:be_taken_out()`

Takes the enemy out of its room at another's word, with no death: for a kind whose destroyed part deletes another enemy outright.

#### `self:vanish()`

Takes the enemy out of its room with no death: no effect, no drop, and not recorded as gone.

#### `self:drop(table, at_x, at_y)`

Rolls a drop table and leaves what it gives at `at`. Returns the pickup left, if any.

| Given | Written as | What it is |
| --- | --- | --- |
| `table` | something of the game's own, to keep and to give back | The table rolled: its own (drops), or another a kind scatters by. |
| `at_x` | number | Where in the room the pickup is left. Across. |
| `at_y` | number | Where in the room the pickup is left. Down. |

**Gives** pickup or nil: the pickup; none where the roll came to nothing or the room has no place for it.

#### `self:drop_scattered(table, count, about, from_x, from_y)`

Rolls a drop table `count` times, each drop left where one draw of the play's generator puts it in `about`, laid from `from`: a place is drawn, then that drop is rolled, and so on in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `table` | something of the game's own, to keep and to give back | The chances of each pickup and of nothing. |
| `count` | whole number | How many times it is rolled. |
| `about` | something of the game's own, to keep and to give back | Where about the middle each may lie. |
| `from_x` | number | The middle they are scattered from, in the room. Across. |
| `from_y` | number | The middle they are scattered from, in the room. Down. |

#### `self:on_died()`

Called as the enemy is destroyed, before it leaves its room.

#### `self:on_replaced_by(replacement)`

Called as an enemy that is replaced when killed dies, with the copy that will take its place, which has not yet entered the room. A kind something of which is not set afresh by its setup, and so is found by the next of its place as the last one left it, hands that on here.

| Given | Written as | What it is |
| --- | --- | --- |
| `replacement` | enemy | The copy that will take its place, of the same class as it, in no room yet. |

#### `self:counts_among_killed()`

Whether its death counts it among the room's killed (enemies killed), which what opens on so many kills reads. Every enemy's does, but a kind whose death the game leaves out of that count.

**Gives** boolean.

#### `self:count_as_killed()`

Counts the enemy among the room's killed (enemies killed) as its death does, for one that is taken away without dying.

#### `self:energy()`

The energy it has left.

**Gives** whole number.

#### `self:most_energy()`

The energy it began with.

**Gives** whole number.

#### `self:player_position()`

Where the player is.

**Gives** x: number, y: number.

#### `self:turn_round()`

Turns it to face the other way.

#### `self:move_across(distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:move_down(distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:walk(distance)`

Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `self:is_on_ground()`

Whether it stands on the room's blocks.

**Gives** boolean.

#### `self:set_shown(shown)`

Shows or hides it, as one that blinks is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `self:restore_energy(amount)`

Gives it `amount` of its energy back, up to what it began with.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | whole number | How much energy, a whole number from 0 up. |

#### `self:leave_effect(file, at_x, at_y)`

Leaves an effect, the timeline `file`, at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

#### `self:moving_body()`

Its body collider, by which it is moved among the room's blocks.

**Gives** text, the name of the part: the collider; an enemy with none cannot be moved so, and that is an error.

#### `self:group()`

The group it belongs to, by its name, which the others of the group in its room share; empty for none.

**Gives** text.

#### `self:set_group(group)`

Sets it: the group it belongs to, by its name, which the others of the group in its room share; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `group` | text | The group it belongs to, by its name, which the others of the group in its room share; empty for none. |

#### `self:when_group_member_dies()`

What it does when another member of its group is destroyed.

**Gives** one of "goes_on", "vanishes", "dies".

#### `self:set_when_group_member_dies(when_group_member_dies)`

Sets it: what it does when another member of its group is destroyed.

| Given | Written as | What it is |
| --- | --- | --- |
| `when_group_member_dies` | one of "goes_on", "vanishes", "dies" | What it does when another member of its group is destroyed. |

#### `self:takes_group_status()`

Whether it is put in a status, as frozen, when another member of its group is, for as long.

**Gives** boolean.

#### `self:set_takes_group_status(takes_group_status)`

Sets it: whether it is put in a status, as frozen, when another member of its group is, for as long.

| Given | Written as | What it is |
| --- | --- | --- |
| `takes_group_status` | boolean | Whether it is put in a status, as frozen, when another member of its group is, for as long. |

#### `self:shares_group_health()`

Whether its health is one pool with the other members' that say so: a hit that takes health from one takes it from each, and when the one struck is destroyed by it they are destroyed too.

**Gives** boolean.

#### `self:set_shares_group_health(shares_group_health)`

Sets it: whether its health is one pool with the other members' that say so: a hit that takes health from one takes it from each, and when the one struck is destroyed by it they are destroyed too.

| Given | Written as | What it is |
| --- | --- | --- |
| `shares_group_health` | boolean | Whether its health is one pool with the other members' that say so: a hit that takes health from one takes it from each, and when the one struck is destroyed by it they are destroyed too. |

#### `self:is_ready_for_group()`

Whether it is ready for what its group waits to do together: it says so itself, and group is ready answers for them all.

**Gives** boolean.

#### `self:set_is_ready_for_group(is_ready_for_group)`

Sets it: whether it is ready for what its group waits to do together: it says so itself, and group is ready answers for them all.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_ready_for_group` | boolean | Whether it is ready for what its group waits to do together: it says so itself, and group is ready answers for them all. |

#### `self:group_members()`

The other members of its group that are in its room and alive, in the order they take their turns; none for an enemy in no group.

**Gives** something of the game's own, to keep and to give back.

#### `self:group_is_ready()`

Whether it and every other live member of its group are ready (is ready for group).

**Gives** boolean.

#### `self:tell_group_of_death(shared_health_spent)`

Its destruction, told to its group: each member does what it says it does then.

| Given | Written as | What it is |
| --- | --- | --- |
| `shared_health_spent` | boolean | Whether it died because the health it shares with its group ran out, which the others that share it die of too. |

#### `self:give_group_status(status, updates)`

A status it was put in, given to the members of its group that take the group's.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status's name, as "frozen". |
| `updates` | whole number | How many updates the status lasts. |

#### `self:take_from_group_health(damage)`

Health a hit took from it, taken from the pool it shares.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | How much energy the hit took from it. |

#### `self:settles_hits_after_acting()`

Whether its hits are settled at the end of its turn, once it has acted and its timeline has moved on, with the parts that turn has shaped, in place of before it acts: for a kind whose part that touches is shaped by the enemy's own acting, and is to take the player's shots and touch the player as it has just been left, not as it was a turn before. No enemy does unless its kind says so.

**Gives** boolean.

#### `self:settle_hits()`

Settles the hits of its turn: the player's shots are tried against it, then its touch against the player, if it is not frozen. Returns whether it is still alive after them.

**Gives** boolean: true while it is still alive after them.

#### `self:shielded_as()`

The answer the whole of it gives a hit while it is in a state that shields it, by the answer's name; empty while nothing shields it, and each part answers as its pose says.

**Gives** text.

#### `self:has_own_answer(name)`

Whether `name` is an answer the kind acts on itself, which its data need give no rules.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The answer's name, as a pose or a state gives it. |

**Gives** boolean: true for an answer the enemy acts on itself.

#### `self:shot_answer(part)`

The name of the answer `part` gives a hit now: what shields the whole of it, or else what its pose says of the part; empty where neither says. A hitbox named for a hurtbox, with "Touch" after, is the same part.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The part a hit landed on. |

**Gives** text: the answer's name; empty for a part that answers by its reactions.

#### `self:touch_answer(part)`

What `part` does at a touch in its pose, in the kind's own words; empty where the pose says nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The part the player touches. |

**Gives** text: what it does, in the enemy's own words; empty where its pose says nothing.

#### `self:part_name_of(part)`

The name a pose knows a part by: its collider's own.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | One of its colliders. |

**Gives** text: the part's name.

#### `self:is_hit_by(side)`

Whether hits of a side can land on it now: not its own side's, and none while it is dead or asleep.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `self:has_risen_to_fight()`

Whether it has risen to fight, where it is a boss whose fight has started: most have from the first, and one that lies or sits a while, or fights first as something else, says when it has. Presentation alone asks.

**Gives** boolean.

#### `self:is_of_the_room()`

An enemy is not part of the room, unless it is a kind that is made of the room's blocks.

**Gives** boolean.

#### `self:flash_for(updates)`

Makes the enemy flash for `updates` updates, as a hit that hurt it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `self:be_hurt_for(updates)`

Makes the enemy hurt with no hit, flashing for `updates` updates: whatever a hurt holds off is held off from its next turn, as after a hit that hurt it.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates it flashes; with 0 it is hurt for the one turn alone. |

#### `self:be_unhittable_for(updates)`

Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `self:end_hurt()`

Ends its hurt and its flash at once: its behaviour is held off no longer, from the turn this is called on.

#### `self:try_player_shots_now()`

Has the player's shots tried against the enemy again, each where it stands and the enemy where it now is: for an enemy a part of which meets shots at a moment of its own turn, and not with the rest of it before it acts. Its own answer to a hit (take hit) says which of its parts answer at which of the two moments.

#### `self:health_of(part)`

The health a hit that landed on `part` is taken from; emptying it destroys the enemy. The engine's enemy has one health. An enemy whose parts each have health of their own says which here.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The collider of the enemy's the hit met. |

**Gives** something of the game's own, to keep and to give back: the health the hit takes from.

#### `self:aftermath_of_hit()`

What a hit has left of the enemy, as it stands: for a kind that carries a hit of its own onto another enemy (take aftermath).

**Gives** something of the game's own, to keep and to give back.

#### `self:take_aftermath(left)`

Gives the enemy what a hit left of another, or of a part of another: its shake, the time it cannot be hit, its hurt flash and its status take those counts in place of their own, a status of none ending the one it has. It counts them down on its own turns from then. Nothing of its health changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | something of the game's own, to keep and to give back | What the hit left, as the enemy it landed on gives it (aftermath of hit). |

#### `self:moves()`

Moves the enemy across by its speed and returns what happened. No solid stops an enemy but one that stands as part of the room, whatever the options say of solids.

**Gives** something of the game's own, to keep and to give back.

#### `self:moves_across()`

How its moves across are tried, unless a move says otherwise (enemy moves across).

**Gives** something of the game's own, to keep and to give back.

#### `self:move_across_by(distance, options?)`

Moves it across by `distance`, leftward when less than nothing, and says what stopped it: tried as its moves across are (moves across), or as `options` say.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |
| `options` | something of the game's own, to keep and to give back; may be left out | How the move is tried; as the game's enemies move across where none is given. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `self:move_down_by(distance, options?)`

Moves it down by `distance`, upward when less than nothing, and says what stopped it: tried as its moves are (moves), or as `options` say.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |
| `options` | something of the game's own, to keep and to give back; may be left out | How the move is tried; as the game's enemies move where none is given. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `self:is_on_ground_as_enemies_move()`

Whether it stands on the room's blocks, by the way its moves are tried.

**Gives** boolean.

#### `self:settle_on_slope()`

Settles it on the sloped ground it stands in: a move across of no length, tried as its moves down are, which brings it to the slope's surface where it has sunk into it.

#### `self:move_across_at_speed(options)`

Moves it across by its speed, as `options` say, past any solid that is no part of the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `options` | something of the game's own, to keep and to give back | How it takes slopes, blocks and ways out as it moves. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `self:move_down_at_speed(options)`

Moves the enemy down by its speed and returns what happened; as across, no solid but the room's stops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `options` | something of the game's own, to keep and to give back | How it takes slopes, blocks and ways out as it moves. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `self:is_ridden_by_player(feet_above)`

Whether the player stands on the enemy's solid collider: the two overlap across, the player's feet are no more than `feet_above` pixels over its top, and the middle of the player, reckoned that many pixels lower, lies above the collider's own. So a rider sunk into the top rides still, until their middle passes the collider's, and one that close over it rides already. How close is the game's to say, and may be one enemy's own.

| Given | Written as | What it is |
| --- | --- | --- |
| `feet_above` | whole number | How far above its top the player's feet may be, in pixels, and still be on it. |

**Gives** boolean: true while the player stands on it.

#### `self:move_with_rider(feet_above, move, ridden_where_it_comes?)`

Makes a move of its own and takes whoever stands on it along: it asks whether the player rides it (is ridden by player), runs `move`, and gives the rider the whole pixels it went (shift player). The rider is the one who stood on it before it moved, unless `ridden_where_it_comes` asks for the one who stands on it where it then is.

| Given | Written as | What it is |
| --- | --- | --- |
| `feet_above` | whole number | How far above its top the player's feet may be, in pixels, and still be on it. |
| `move` | something of the game's own, to keep and to give back | What moves the enemy. |
| `ridden_where_it_comes` | boolean; may be left out | Whether one who is on it only once it has moved is taken along too. |

#### `self:shift_player(offset_x, offset_y)`

Gives the player `offset` to move by: for an enemy that takes its rider with it, or pushes whoever it meets. In its own turn, before the player has moved, the offset becomes part of the player's own move of that update (move from outside), so the enemies whose turns come after meet the player where they were; given at any other time it moves them at once, as far as terrain lets them go.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset_x` | number | How far to move them, in pixels across and down. Across. |
| `offset_y` | number | How far to move them, in pixels across and down. Down. |

#### `self:parts_playing()`

The names of the parts playing, in the order they were first begun.

**Gives** something of the game's own, to keep and to give back.

#### `self:part_playing(part)`

The name of the timeline the part `part` plays; empty for a part that plays none.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** text: the timeline's name; empty for a part that plays none.

#### `self:part_is_over(part)`

Whether the part `part` has played its timeline to its end; a part that plays none has.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** boolean: true once its timeline has ended, and for a part that plays none.

#### `self:part_began_step(part)`

Whether the part `part` has just begun a step, no update having fallen in it yet (is at step start).

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** boolean: true where it has; false for a part not played.

#### `self:part_shown(part)`

The step the part `part` shows now; null for a part that plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** something of the game's own, to keep and to give back or nil: the step it shows; none for a part that plays nothing.

#### `self:play_part(part, timeline, restart?)`

Begins the part `part` on the timeline named `timeline`, from its start. Naming the one it plays changes nothing unless `restart` is asked for. Nothing is shown until the part is next stepped or shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name, which its visual has too. |
| `timeline` | text | The timeline, by its name in the enemy's data. |
| `restart` | boolean; may be left out | Whether to begin it again where the part is on it already. |

#### `self:follow_part_after_holding(part, timeline, updates, from_step)`

Has the part `part` go on from step `from_step` of the timeline named `timeline` once what it shows has been held `updates` more updates (follow after holding).

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name, which must be playing. |
| `timeline` | text | The timeline, by its name in the enemy's data. |
| `updates` | whole number | How many updates what it shows is held, at least 1. |
| `from_step` | whole number | The step it goes on from; the number of the timeline's steps for none. |

#### `self:part_next_picture(part)`

The picture of the step after the one the part `part` is on, or its loop's first; null where none follows or it plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** text or nil: the picture's path.

#### `self:on_part_played(part, timeline)`

Called as a part is begun on a timeline (play part), for what an enemy settles with it.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
| `timeline` | text | The name of the timeline it was begun on. |

#### `self:stop_part(part)`

Stops the part `part`: it plays nothing, and its visual stays as it was last shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `self:step_parts()`

Moves every part's timeline on by one update, in the order the parts were first begun, each one's cues acted on as they come; and then shows every part as it now plays.

#### `self:step_part(part)`

Moves the timeline of the part `part` on by one update, its cues acted on, and shows the part as it now plays.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `self:advance_part(part)`

Moves the timeline of the part `part` on by one update and acts on its cues, showing nothing: for an enemy that shows its parts in its own time. Gives the step the timeline it moved on is at, which a cue may since have replaced with another; null for a part that plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** something of the game's own, to keep and to give back or nil: the step it has come to; none for a part that plays nothing.

#### `self:drop_part_cues_left()`

Drops the cues left of the step a part is being moved on through: called from a cue of the part's own (on part cue), none of those after it in its step come.

#### `self:on_part_cue(part, cue)`

Called for each cue a part's timeline reaches that is the enemy's own. Unless the enemy says otherwise it is acted on as a cue of the body's (on cue).

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part whose timeline reached it. |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `self:show_parts()`

Shows every part as it now plays, each on its visual.

#### `self:show_part(part)`

Shows the part `part` as it now plays, on its visual; nothing for a part that plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `self:show_part_step(part, step)`

Shows `step` on the visual of the part `part`, where it has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
| `step` | something of the game's own, to keep and to give back | The step of its timeline to show. |

#### `self:part_visual(part)`

The visual the part `part` is shown on: its child of the part's name, unless the enemy keeps its parts elsewhere. Null where it has none.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** something of the game's own, to keep and to give back or nil: the visual it is shown on; none for a part that has none.

#### `self:show_part_on(visual, part, step)`

Shows a part's step on its visual: as the step is, unless the enemy shows its parts another way, in other colours say.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | The visual the part is shown on. |
| `part` | text | The part's name. |
| `step` | something of the game's own, to keep and to give back | The step of its timeline to show. |

#### `self:player_across()`

How far right of it the player is, in whole pixels; less than nothing for left.

**Gives** whole number.

#### `self:player_down()`

How far below it the player is, in whole pixels; less than nothing for above.

**Gives** whole number.

#### `self:player_within_across(reach)`

Whether the player is less than `reach` pixels from it across, to either side.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels; one exactly so far off is not within. |

**Gives** boolean: true while the player is nearer than that across.

#### `self:player_within_down(reach)`

Whether the player is less than `reach` pixels from it up or down: level with it, within that band.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels; one exactly so far off is not within. |

**Gives** boolean: true while the player is nearer than that up or down.

#### `self:player_within(across, down)`

Whether the player is within a box about it: less than `across` pixels to either side and less than `down` up or down.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How near across, in pixels. |
| `down` | whole number | How near up or down, in pixels. |

**Gives** boolean: true while the player is nearer than both.

#### `self:player_is_ahead()`

Whether the player is on the side it faces (toward player): a player in its own pixel column counts as to its right.

**Gives** boolean.

#### `self:player_ahead_within(reach)`

Whether the player is on the side it faces and less than `reach` pixels off across.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near across, in pixels. |

**Gives** boolean: true while the player is ahead of it and nearer than that.

#### `self:player_is_above()`

Whether the player is above it, by a pixel or more.

**Gives** boolean.

#### `self:player_is_below()`

Whether the player is below it, by a pixel or more.

**Gives** boolean.

#### `self:player_above_within(reach)`

Whether the player is above it and less than `reach` pixels up.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels up. |

**Gives** boolean: true while the player is above it and nearer than that.

#### `self:player_below_within(reach)`

Whether the player is below it and less than `reach` pixels down.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels down. |

**Gives** boolean: true while the player is below it and nearer than that.

#### `self:player_faces_it()`

Whether the player faces it: faces left while it lies to the player's left, right otherwise, so a player in its own pixel column faces it when facing right.

**Gives** boolean.

#### `self:player_shot_within(reach)`

Whether a shot of the player's is within a box about it: less than `reach` pixels from it both across and down. Every shot of the player's in the room is asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near a shot must be, in pixels, both across and down. |

**Gives** boolean: true while one of the player's shots is that near.

#### `self:has_clear_line_to_player()`

Whether the terrain leaves a clear line between its place and the player's: no pixel of the straight line from the one to the other lies in solid terrain, sloped ground counted as solid only where its shape is. The two ends are tried with the rest, so one standing inside terrain sees nothing. Solids that are no part of the room do not block it.

**Gives** boolean: true while nothing solid of the room lies between them.

#### `self:sees_player(across, down)`

Whether it sees the player: they are within a box about it, the terrain leaves a clear line between them, and the player's place is lit (is lit) or it sees in the dark (sees in dark). In a room that is not dark every place is lit.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How near across, in pixels. |
| `down` | whole number | How near up or down, in pixels. |

**Gives** boolean: true while the player is that near, in a clear line, and where it can see them.

#### `self:tell_freeze(was_frozen)`

Tells the room's looks that it was frozen or thawed, where that is what `was_frozen` says has just happened and it lives on, and any look is told what happens.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_frozen` | boolean | Whether it was frozen before the status it is in now began, or the last one ended. |

#### `self:is_solid_when_not_frozen()`

Whether the enemy is solid when it is not frozen, as a platform is: one that is not blocks only while frozen.

**Gives** boolean.

#### `self:thaw()`

Runs a freeze's time out: the enemy is let go of it on its next turn, as a freeze whose time has run out is. An enemy that is not frozen is left as it is.

#### `self:begin_status(status, updates)`

Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name, as "frozen". |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `self:on_status_began(status)`

Called as the enemy is put in a status.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `self:on_status_ended(status)`

Called as a status the enemy was in ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `self:drop_frozen_solid()`

Takes away the solid the engine made for the enemy's freeze, if it has one. Its freeze goes on: an enemy that no longer meets the player while it stands frozen, as one that has hidden, gives up the solid it stood as.

#### `self:while_frozen()`

Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise.

#### `self:end_freeze()`

Ends its being frozen at once, as the freeze's time running out does. Nothing for an enemy that is not frozen.

#### `self:freeze_holds()`

Whether a freeze holds the enemy's body: it is frozen with time of its freeze left. While it does the enemy blocks and is carried on, and touches no one; once the time has run out it stands still until the freeze ends on its next turn, but is no block and touches again.

**Gives** boolean.

#### `self:let_go_of_frozen_body()`

Lets go of the solid a freeze gave the enemy's body: its own solid goes back to how it is when not frozen.

#### `self:end_status()`

Ends the enemy's status.

#### `self:timelines()`

Its timelines, by name.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: its timelines, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | Its timelines, by name. |

#### `self:playing()`

The name of the timeline it is showing; empty for none.

**Gives** text.

#### `self:set_playing(playing)`

Sets it: the name of the timeline it is showing; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `playing` | text | The name of the timeline it is showing; empty for none. |

#### `self:holds_timeline()`

Whether its timeline is held where it is rather than moving on each update. An enemy sets this for as long as something keeps it from acting.

**Gives** boolean.

#### `self:set_holds_timeline(holds_timeline)`

Sets it: whether its timeline is held where it is rather than moving on each update. An enemy sets this for as long as something keeps it from acting.

| Given | Written as | What it is |
| --- | --- | --- |
| `holds_timeline` | boolean | Whether its timeline is held where it is rather than moving on each update. An enemy sets this for as long as something keeps it from acting. |

#### `self:end_timeline_step()`

Ends the step of its timeline it is on, whatever time the step had left (end step): what it shows stays, and its timeline's next update is the first of what follows.

#### `self:animation_is_over()`

Whether the timeline it is showing, one that does not loop, has played through.

**Gives** boolean.

#### `self:play(name, restart?)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean; may be left out | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `self:play_after_step(name)`

Shows the timeline named `name` from its start once the step showing has had its time: the picture showing stays out its updates, none of the cues left of the timeline it leaves come, and the new timeline's first cues come as its first step begins. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |

#### `self:play_after_holding(name, updates)`

Shows the timeline named `name` from its start once the picture showing has been held `updates` more updates, whatever time its step had left: none of the cues left of the timeline it leaves come. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `updates` | whole number | How many more updates the picture showing is held, at least 1. |

#### `self:mark_timeline()`

The place its timeline has reached, to pick it up from again later. Asked while a cue is being acted on, that is just past that cue, with the rest of the step still to come; asked at any other time, it is the start of the step that follows the one showing.

**Gives** something of the game's own, to keep and to give back: the place, to be given back to resume the timeline from.

#### `self:resume_timeline(mark)`

Picks its timeline up again from a place marked earlier.

| Given | Written as | What it is |
| --- | --- | --- |
| `mark` | something of the game's own, to keep and to give back | The place, as mark timeline gave it. |

#### `self:picture_of(step)`

The picture shown for a step of its timeline. The engine's enemy shows the step's own; an enemy whose pictures depend on something more, such as what state its body is in, says which here.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | something of the game's own, to keep and to give back | The step about to be shown. |

**Gives** text: the picture's file; empty to show nothing.

#### `self:show_step(step)`

Shows a step of its timeline on its own visual: the picture it shows for the step, where the step puts its picture. A timeline that places its own pictures is shown where it places them.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | something of the game's own, to keep and to give back | The step to show, of its own timeline or of the copy played for the look alone. |

#### `self:on_cue(cue)`

Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that. For an enemy whose colliders have poses (pose colliders) it acts on a fourth: "pose:" and a pose's name puts them in that pose. And two let a timeline react: "branch:" with a condition and a timeline goes to that timeline where the condition holds, and "interrupt:" with the same breaks off for it and comes back (condition holds, interrupt).

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `self:takes_any_cue()`

Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as a mod's enemy's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.

**Gives** boolean.

#### `self:condition_holds(condition)`

Whether a condition one of its timelines names holds now: asked as the timeline reaches a "branch:" or an "interrupt:" cue, by the condition's name, as a cue is answered by its name. The timeline's data says what is shown and asked; the enemy's code says what is so. The engine's enemy knows no condition: one it is asked is an error.

| Given | Written as | What it is |
| --- | --- | --- |
| `condition` | text | The condition's name, as the timeline's cue has it. |

**Gives** boolean: true where it holds now.

#### `self:interrupt(timeline)`

Breaks its timeline off for `timeline` and comes back: the place it has reached is kept (mark timeline), the other plays from its start, and when that has played to its end the first goes on from the place kept. Something else played meanwhile leaves the place kept, to be come back to by resume interrupted. Breaking off again before coming back keeps only the later place.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name of the timeline to play in between. |

#### `self:has_interrupted()`

Whether it has broken a timeline off that it has yet to come back to.

**Gives** boolean.

#### `self:resume_interrupted()`

Goes on with the timeline it broke off, from the place kept.

#### `self:after_timeline()`

Called in each of its turns once its timeline has moved on, or would have: what of the enemy goes by where its timeline has left it takes its place here, as a part that is an enemy of its own and follows this one, taking its turn after this one's.

#### `self:step_animation()`

Moves its timeline on by one update, acts on the cues reached, going straight on into a timeline a cue starts, and shows the picture of the step the update fell in. Nothing while its timeline is held.

#### `self:new_hold(hold)`

Keeps `hold` as a hold of this enemy's on the player: it is let go, if it holds, as the enemy dies, is frozen or leaves its room, so that the enemy does not have to remember to. Returns the hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which has not begun. |

**Gives** something of the game's own, to keep and to give back: the same hold, kept.

#### `self:new_tether(tether)`

Keeps `tether` as a tether of this enemy's on the player: it is ended, if it ties, as the enemy dies, is frozen or leaves its room, and by a hit that lands on the enemy of a kind the tether says severs it. Returns the tether.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which ties no one yet. |

**Gives** something of the game's own, to keep and to give back: the same tether, kept.

#### `self:let_go_of_all()`

Lets go of every hold it has on the player, and ends every tether.

#### `self:player_is_safe_from_being_taken()`

Whether the player is safe from being taken by it now. A player still safe from their last hurt is, unless their body is itself an attack, and that meeting ends their safety. What takes hold of the player on touching them asks this once, in place of testing it itself.

**Gives** boolean: true while it may not take hold of them.

#### `self:touch_player()`

Lets the enemy touch the player if a part of it overlaps the player's body. A player whose body is itself an attack is kept safe from no enemy by an earlier hurt: as an enemy takes its turn to touch, whatever safety a hurt left the player ends, whether or not the two then meet; where the game's rules say so, one that shows no picture leaves it (unseen enemy leaves safety). Where their safety outlasts the attack (safety outlasts attack) it is kept, and the touch is looked for all the same, so that the attack strikes. A player still safe from a hurt, whose body is no attack, is not touched at all: the touch is not looked for, and nothing the enemy does on touching them happens.

#### `self:own_size()`

The collider that is the enemy's own size: the one it moves through the room by, whatever shape its pose gives what can be hit of it; failing one, as for an enemy that never meets terrain, the solid it stands in the way by; failing that, its first hurtbox; failing any, its first hitbox. Null where it has none of the four.

**Gives** text, the name of the part or nil.

#### `self:body_half_width()`

Half the width of the enemy's own size (own size); nothing where it has none.

**Gives** whole number.

#### `self:own_rect()`

The enemy's own size where it stands, in room pixels (own size); null where it has none. What measures itself against the enemy and not against what its pose gives of it to be hit, as a game's grappling line may, asks this.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:is_safe_from_hits()`

Whether no hit can land on it for the moment, as for the updates a hit whose reaction says so leaves it so.

**Gives** boolean.

#### `self:part_touching_player()`

The part of the enemy that overlaps the player's body, if one does: a hitbox, or failing any hitboxes a hurtbox.

**Gives** text, the name of the part or nil: the part; none while they do not touch.

#### `self:player_rests_against_it()`

Whether the player is standing on the enemy's solid or pressed against it.

**Gives** boolean: true while they stand on it or press against it.

#### `self:touches_without_damage()`

Whether the enemy's touch is a hit on the player though it does no damage: it takes no energy, and leaves them safe for a while and knocked back as any hit does. An enemy with no contact damage otherwise does nothing by touching.

**Gives** boolean.

#### `self:on_touching_player(part)`

Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The collider of the enemy's that touches the player, by its name. |

#### `self:strike_player(damage)`

Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | The energy it takes before the player's suits lessen it, a whole number from 0 up. |

**Gives** boolean: whether it hurt the player: false where they were safe from hits, or struck the enemy instead.

#### `self:strike_player_from(damage, from_x, from_y)`

Strikes the player as strike player does, from `from`: they are knocked away from that place, as from a part of the enemy that stands apart from it, as the cartridge's enemies of many parts are each an enemy.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | The energy it takes before the player's suits lessen it, a whole number from 0 up. |
| `from_x` | number | Where in the room the strike comes from. Across. |
| `from_y` | number | Where in the room the strike comes from. Down. |

**Gives** boolean: whether it hurt the player: false where they were safe from hits, or struck the enemy instead.

#### `self:on_touched_player()`

Called when the enemy's touch has hurt the player.

#### `self:shot(name)`

The shot of the given name from its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The shot, by its name among the definition's `shots`. |

**Gives** something of the game's own, to keep and to give back: the shot, ready to be launched; a name its data has none of is an error.

#### `self:fire(shot, at_x, at_y, velocity_x, velocity_y, keeps_part_pixel?)`

Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, which keeps a shot's path the same wherever the enemy stands within its pixel; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, for a kind that asks it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room it is launched from. Across. |
| `at_y` | number | Where in the room it is launched from. Down. |
| `velocity_x` | number | Its speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Its speed across and down, in pixels an update. Down. |
| `keeps_part_pixel` | boolean; may be left out | Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given. |

**Gives** shot: the shot launched. One the room had no place for is in no room: it has ended.

#### `self:fire_at(shot, at_x, at_y, target_x, target_y, speed)`

Launches one of its shots from `at` straight toward `target` at `speed`.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room it is launched from. Across. |
| `at_y` | number | Where in the room it is launched from. Down. |
| `target_x` | number | Where in the room it is aimed. Across. |
| `target_y` | number | Where in the room it is aimed. Down. |
| `speed` | number | How fast it flies, in pixels an update. |

**Gives** shot: the shot launched.

#### `self:fire_volley(shot, at_x, at_y, speed, headings)`

Launches a volley of one of its shots from `at`, one along each of `headings` in the order given, each at `speed`. Returns the shots launched, in that order.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room they are launched from. Across. |
| `at_y` | number | Where in the room they are launched from. Down. |
| `speed` | number | How fast each flies, in pixels an update. |
| `headings` | something of the game's own, to keep and to give back | The way each flies, in the order they are launched. |

**Gives** table, a list of shot: the shots launched, in that order.

#### `self:fire_fan(shot, at_x, at_y, speed, middle, count, between)`

Launches a fan of `count` of one of its shots from `at`, spread evenly about `middle` with `between` of a turn from each to the next (per turn to a whole turn), from the one furthest back round to the one furthest on.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room they are launched from. Across. |
| `at_y` | number | Where in the room they are launched from. Down. |
| `speed` | number | How fast each flies, in pixels an update. |
| `middle` | something of the game's own, to keep and to give back | The way the middle of the fan points. |
| `count` | whole number | How many shots. |
| `between` | whole number | The angle between one and the next, in steps of a turn of 65536. |

**Gives** table, a list of shot: the shots launched, from one edge of the fan to the other.

#### `self:fire_ring(shot, at_x, at_y, speed, count, from?)`

Launches a ring of `count` of one of its shots from `at`, evenly all the way round, the first along `from`.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room they are launched from. Across. |
| `at_y` | number | Where in the room they are launched from. Down. |
| `speed` | number | How fast each flies, in pixels an update. |
| `count` | whole number | How many shots. |
| `from` | something of the game's own, to keep and to give back; may be left out | The way the first flies; straight right where none is given. |

**Gives** table, a list of shot: the shots launched, in turn round the ring.

#### `self:data_file()`

The data file its values are read from (values).

**Gives** text.

#### `self:set_data_file(data_file)`

Sets it: the data file its values are read from (values).

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file its values are read from (values). |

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

The condition it is in its room by, asked as the room is set up; none for an enemy that is always there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_present_when(present_when?)`

Sets it: the condition it is in its room by, asked as the room is set up; none for an enemy that is always there.

| Given | Written as | What it is |
| --- | --- | --- |
| `present_when` | something of the game's own, to keep and to give back; may be left out | The condition it is in its room by, asked as the room is set up; none for an enemy that is always there. |

#### `self:starts_facing()`

The way it faces when its room is set up.

**Gives** one of "left", "right".

#### `self:set_starts_facing(starts_facing)`

Sets it: the way it faces when its room is set up.

| Given | Written as | What it is |
| --- | --- | --- |
| `starts_facing` | one of "left", "right" | The way it faces when its room is set up. |

#### `self:always_active()`

Whether it goes on behaving however far from the view it is.

**Gives** boolean.

#### `self:set_always_active(always_active)`

Sets it: whether it goes on behaving however far from the view it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `always_active` | boolean | Whether it goes on behaving however far from the view it is. |

#### `self:respawns_when_killed()`

Whether another just like it takes its place after it is killed: once what it left behind, its death effect and its drop, has gone, and a pause after that. Such an enemy is never recorded as gone. Turned off while it lives, none takes its place.

**Gives** boolean.

#### `self:set_respawns_when_killed(respawns_when_killed)`

Sets it: whether another just like it takes its place after it is killed: once what it left behind, its death effect and its drop, has gone, and a pause after that. Such an enemy is never recorded as gone. Turned off while it lives, none takes its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `respawns_when_killed` | boolean | Whether another just like it takes its place after it is killed: once what it left behind, its death effect and its drop, has gone, and a pause after that. Such an enemy is never recorded as gone. Turned off while it lives, none takes its place. |

#### `self:hurt_flash_updates()`

How many updates it flashes for after being hurt.

**Gives** whole number.

#### `self:set_hurt_flash_updates(hurt_flash_updates)`

Sets it: how many updates it flashes for after being hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_flash_updates` | whole number | How many updates it flashes for after being hurt. |

#### `self:stunned_while_hurt()`

Whether it stops behaving while it flashes from being hurt.

**Gives** boolean.

#### `self:set_stunned_while_hurt(stunned_while_hurt)`

Sets it: whether it stops behaving while it flashes from being hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `stunned_while_hurt` | boolean | Whether it stops behaving while it flashes from being hurt. |

#### `self:hurt_spares_the_turn_it_lands_on()`

Whether a hurt that stuns it leaves it the rest of the turn the hit lands on, holding it from the turn after: for a kind that tries the player's shots itself, as the first thing it does, and goes on with its turn once one has hurt it. The hurt ends when it would have. No enemy does unless its kind says so.

**Gives** boolean.

#### `self:position()`

Where it is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where it is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it is, exactly. Across. |
| `y` | number | Where it is, exactly. Down. |

#### `self:velocity()`

Its speed.

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: its speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Its speed. Across. |
| `y` | number | Its speed. Down. |

#### `self:facing()`

The way it faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way it faces. |

#### `self:room()`

The room it is in.

**Gives** room.

#### `self:id()`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `self:health()`

Its health.

**Gives** something of the game's own, to keep and to give back.

#### `self:status()`

The status it is in, by name; empty for none.

**Gives** text.

#### `self:status_left()`

The updates left of the status it is in; over when it is in none.

**Gives** whole number of updates left.

#### `self:is_frozen()`

Whether it is frozen.

**Gives** boolean.

#### `self:status_updates_left()`

How many more updates the enemy's status lasts; none when it is in no status.

**Gives** whole number.

#### `self:is_dead()`

Whether it has been destroyed.

**Gives** boolean.

#### `self:set_is_dead(is_dead)`

Sets it: whether it has been destroyed.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_dead` | boolean | Whether it has been destroyed. |

#### `self:is_asleep()`

Whether it is asleep: it neither behaves, nor can be hit, nor hurts on contact, until it is woken.

**Gives** boolean.

#### `self:set_is_asleep(is_asleep)`

Sets it: whether it is asleep: it neither behaves, nor can be hit, nor hurts on contact, until it is woken.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_asleep` | boolean | Whether it is asleep: it neither behaves, nor can be hit, nor hurts on contact, until it is woken. |

#### `self:sleep()`

Puts the enemy to sleep, as a boss is before its fight begins.

#### `self:wake()`

Wakes the enemy.

#### `self:updates()`

How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.

**Gives** whole number.

#### `self:set_updates(updates)`

Sets it: how many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count. |

#### `self:was_just_hurt()`

Whether it was hurt in this update.

**Gives** boolean.

#### `self:set_was_just_hurt(was_just_hurt)`

Sets it: whether it was hurt in this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_just_hurt` | boolean | Whether it was hurt in this update. |

#### `self:is_flashing()`

Whether it is flashing from being hurt.

**Gives** boolean.

#### `self:is_hurt()`

Whether it is hurt: from a hit that hurt it until its hurt ends, a little before its flash may (the hurt that holds its behaviour off where its data says it is stunned so). An enemy whose answer to a hit depends on whether it is hurt already asks this.

**Gives** boolean.

#### `self:hurt_flash_left()`

How many updates of its hurt's flash are left, none when it is not flashing: for an enemy that shows its hurt its own way and times that by the flash. Asked once its turn is over, it is what the turn left.

**Gives** whole number.

#### `self:body()`

The collider it moves through terrain with, if it has one.

**Gives** text, the name of the part or nil.

#### `self:set_body(body?)`

Sets it: the collider it moves through terrain with, if it has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `body` | text, the name of the part; may be left out | The collider it moves through terrain with, if it has one. |

#### `self:solid()`

The collider that blocks and carries the player, if its scene gives it one.

**Gives** text, the name of the part or nil.

#### `self:set_solid(solid?)`

Sets it: the collider that blocks and carries the player, if its scene gives it one.

| Given | Written as | What it is |
| --- | --- | --- |
| `solid` | text, the name of the part; may be left out | The collider that blocks and carries the player, if its scene gives it one. |

#### `self:visual()`

What shows it, if its scene gives it a visual.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_visual(visual?)`

Sets it: what shows it, if its scene gives it a visual.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back; may be left out | What shows it, if its scene gives it a visual. |

#### `self:target()`

Where the player is: what most enemies aim at and move toward.

**Gives** x: number, y: number.

#### `self:is_within_turn_reach()`

Whether its place is inside the room's turn window now: the view widened as the game's definition says, and to either side by its own half-width, whatever else has it take turns (being always active, being frozen).

**Gives** boolean.

#### `self:toward_player()`

The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel.

**Gives** one of "left", "right".

#### `self:random()`

The gameplay random generator.

**Gives** something of the game's own, to keep and to give back.

#### `self:try_values(content)`

Reads its values as it does when it enters a room, in no room, for what is wrong in them: what an editor asks of an enemy's data before it lets the enemy be placed.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The files they are read from. |

#### `self:read_definition(content)`

Reads its values from its data file, as `content` gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The game's content, the mods played with laid over it. |

#### `self:enter_room(room)`

Takes its place in a room: it reads its data, takes its full health and shows its first picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `self:glow_faintly()`

Gives each of its visuals the faint glow (add faint to): as it enters the room, for one that glows faintly, or when it comes to, for one that glows faintly only once it is seen.

#### `self:glows_faintly()`

Whether its visuals glow faintly all over, but for what glows of them already (add faint to), so it can be made out in the dark: every enemy's but what is the room's rock, as a carved block that wakes or a boss grown into the wall is, and one that glows only once it is seen, which calls glow faintly itself then.

**Gives** boolean.

#### `self:visuals()`

The enemy's visuals: those that are its children, and those of a group of its scene that draws its children as one picture (Godot's canvas group). An enemy of several visuals that is to be seen through as a whole stands them in such a group and sets the group's opacity, so that where one visual lies over another the one beneath does not show through.

**Gives** something of the game's own, to keep and to give back.

#### `self:standing()`

Where it stands against the player and the rest of what stands in the room: as its data says as it enters, and as it sets for itself after, where its standing changes in play.

**Gives** one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost".

#### `self:set_standing(standing)`

Sets it: where it stands against the player and the rest of what stands in the room: as its data says as it enters, and as it sets for itself after, where its standing changes in play.

| Given | Written as | What it is |
| --- | --- | --- |
| `standing` | one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost" | Where it stands against the player and the rest of what stands in the room: as its data says as it enters, and as it sets for itself after, where its standing changes in play. |

#### `self:in_front_of_tiles()`

Whether its pictures lie in front of every tile of the room, the ones in front of the room's things too, as its data says ("in_front_of_tiles"). It is then drawn there, over the player as well, whatever its standing: the room draws in one order, and a thing in front of the tiles the player passes behind is in front of the player.

**Gives** boolean.

#### `self:set_in_front_of_tiles(in_front_of_tiles)`

Sets it: whether its pictures lie in front of every tile of the room, the ones in front of the room's things too, as its data says ("in_front_of_tiles"). It is then drawn there, over the player as well, whatever its standing: the room draws in one order, and a thing in front of the tiles the player passes behind is in front of the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_front_of_tiles` | boolean | Whether its pictures lie in front of every tile of the room, the ones in front of the room's things too, as its data says ("in_front_of_tiles"). It is then drawn there, over the player as well, whatever its standing: the room draws in one order, and a thing in front of the tiles the player passes behind is in front of the player. |

#### `self:show_depth()`

Draws it at the depth its standing gives it, or in front of the whole room where it is in front of the tiles.

#### `self:look()`

The look it is drawn in where it is placed, for an enemy whose pictures come in one look for some rooms and another for others: the word its timelines' pictures are named with in place of look placeholder, as they are read. Empty for an enemy every room draws alike.

**Gives** text.

#### `self:set_look(look)`

Sets it: the look it is drawn in where it is placed, for an enemy whose pictures come in one look for some rooms and another for others: the word its timelines' pictures are named with in place of look placeholder, as they are read. Empty for an enemy every room draws alike.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look it is drawn in where it is placed, for an enemy whose pictures come in one look for some rooms and another for others: the word its timelines' pictures are named with in place of look placeholder, as they are read. Empty for an enemy every room draws alike. |

#### `self:read_values(content)`

Takes from its values, once they are read, what it keeps of them in forms of its own. A kind that keeps more of its own values takes them here too, after its base.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The game's content, which the files its values name are read from. |

#### `self:on_enter_room()`

Called once as the enemy enters its room, after its values are loaded.

#### `self:count_while_held_still()`

Counts on, for an update the enemies are held still through, the one thing of an enemy that does not stand still then: the time it cannot be hit for. The room asks it of each enemy whose turn it would have been. The time counts on only while the settling of hits reaches the enemy (unhittable time runs).

#### `self:while_held_still()`

Called on an update the enemies are held still through, when the enemy's turn would have come: for what of it, besides the time it cannot be hit for, does not stand still then, as a time of that kind one of its parts keeps for itself.

#### `self:unhittable_time_runs()`

Whether the time the enemy cannot be hit for counts on this turn. What it is a time of is the settling of hits, which passes an enemy by while nothing of the player's can reach it: so it runs while the player's side can hit the enemy at all (is hit by). An enemy of several parts whose time is one part's says when that part is in reach, as one whose head is away while the rest of it still takes shots.

**Gives** boolean.

#### `self:animate_out_of_turn()`

Plays one update of the timeline it shows, for the look alone, on an update it takes no turn but is in sight, as on a display wider than the camera's view, where it would otherwise stand pinned in one picture. Its own timeline stays where it stood and the copy's cues never come, so nothing of play changes; it shows its own timeline again as it next takes a turn. One frozen, asleep, dead or holding its timeline is shown as it is.

#### `self:copy_of_rest()`

A copy of its rest from the start, for the look alone.

**Gives** something of the game's own, to keep and to give back or nil: what plays its rest; none for an enemy with no rest.

#### `self:take_turn()`

Plays one update, its turn: its timers move on; its hits are settled, the player's shots tried against it and then its touch against the player, where it stood before moving; it behaves, unless a status or a hurt stops it; and its timeline moves on, unless it is frozen.

#### `self:acts_with_objects()`

Whether it takes its whole turn with the room's objects, after the player and the projectiles and once the room's objects have had theirs, wherever the view is, in place of a turn in the enemies' pass: a kind that takes hits and acts as an enemy does but belongs to the room's fittings. The player's shots meet it as they move, as they meet the room's objects, since it may lie within one that stops them; one still standing on it is tried against it in that turn, and it touches the player there. No enemy does unless its kind says so.

**Gives** boolean.

#### `self:shots_take_places()`

Whether what it launches takes the room's places for what enemies launch and leave, and is not launched with none free.

**Gives** boolean.

#### `self:behave()`

This enemy's own behaviour for one update.

#### `self:while_hurt()`

Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise.

#### `self:condition_and_timeline(cue, kind)`

The condition and the timeline a cue of `kind` names, a colon between them.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The whole cue. |
| `kind` | text | What the cue begins with, as "branch". |

**Gives** condition: text, timeline: text: the condition's name, and the timeline's.

#### `self:pose_colliders()`

Where its colliders are in each pose it takes, by the pose's name; none for an enemy whose colliders stay as its scene has them. A kind with poses sets it as it reads its values, and a "pose:" cue of its timeline then takes one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_pose_colliders(pose_colliders?)`

Sets it: where its colliders are in each pose it takes, by the pose's name; none for an enemy whose colliders stay as its scene has them. A kind with poses sets it as it reads its values, and a "pose:" cue of its timeline then takes one.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose_colliders` | something of the game's own, to keep and to give back; may be left out | Where its colliders are in each pose it takes, by the pose's name; none for an enemy whose colliders stay as its scene has them. A kind with poses sets it as it reads its values, and a "pose:" cue of its timeline then takes one. |

#### `self:pose_name()`

The pose its colliders are in, by name; empty before its first, and for an enemy with none.

**Gives** text.

#### `self:on_pose_taken(pose)`

Called once a "pose:" cue has put its colliders in the pose `pose`: for what else of the enemy goes by its pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | The pose's name among those its data gives. |

#### `self:sound(sound, priority?)`

Asks for a sound, with a priority for a name that does not say its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `priority` | one of "when_idle", "low", "normal", "high", "essential"; may be left out | How readily it gives way where many of the game's own sounds wait; normal when not given. |

#### `self:look_facts()`

It as a look is told of it: its body and the colours of the pictures it shows, as they are now.

**Gives** table, a Thing.

#### `self:show_position()`

Puts its node where it is, so that it is drawn there.

#### `self:shake_for(shows)`

Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows` | whole number | For how many updates, sixty to a second. |

#### `self:hold_off(turns, timeline_turns?)`

Holds the enemy off what it does of its own, from outside, for its next `turns` turns: it takes them, its hits are settled and its count moves on, but it does not behave; and for the first `timeline_turns` of them its timeline stands as well. A game whose player can stop an enemy short without hurting it, as with a line whose end catches hold of it, asks it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns` | whole number | How many of its turns it does not behave on, from its next; 0 lets it go. |
| `timeline_turns` | whole number; may be left out | How many of those, from the first, its timeline stands through; no more than `turns`. |

#### `self:is_knocked_back()`

Whether a blow is still pushing it back.

**Gives** boolean.

#### `self:while_held_off()`

Called on a turn the enemy is held off from outside (hold off), in place of its behaviour: for what of it is a thing of its own and goes on meanwhile. The engine's enemy does nothing.

#### `self:touching(role, player_left, player_top, player_width, player_height)`

The first of its enabled colliders of `role` that overlaps `player`; whether it has any enabled.

| Given | Written as | What it is |
| --- | --- | --- |
| `role` | one of "body", "hurtbox", "hitbox", "solid" | The part colliders play that are tried. |
| `player_left` | whole number | The player's body, in room pixels. |
| `player_top` | whole number | The player's body, in room pixels. |
| `player_width` | whole number | The player's body, in room pixels. |
| `player_height` | whole number | The player's body, in room pixels. |

**Gives** part: text, the name of the part, has_any: boolean: the collider that overlaps the player, null for none; and whether it has any enabled collider of that role, whether or not one overlaps the player.

#### `self:require_body()`

The enemy's body collider, which moving needs.

**Gives** text, the name of the part: the collider; an enemy with none is an error.

#### `self:frozen_colours()`

The colours its pictures are shown in while it shows frozen, as its data gives them ("frozen_colours"); null for one whose data gives none, which is tinted instead.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_frozen_colours(frozen_colours?)`

Sets it: the colours its pictures are shown in while it shows frozen, as its data gives them ("frozen_colours"); null for one whose data gives none, which is tinted instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `frozen_colours` | something of the game's own, to keep and to give back; may be left out | The colours its pictures are shown in while it shows frozen, as its data gives them ("frozen_colours"); null for one whose data gives none, which is tinted instead. |

#### `self:frozen_shown_on()`

The visuals of its own its frozen look's colours are showing on now.

**Gives** something of the game's own, to keep and to give back.

#### `self:hurt_colours()`

The colours its pictures are shown in while its hurt flash shows, as its data gives them ("hurt_colours"); null for one whose data gives none, which is shown brighter instead.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_hurt_colours(hurt_colours?)`

Sets it: the colours its pictures are shown in while its hurt flash shows, as its data gives them ("hurt_colours"); null for one whose data gives none, which is shown brighter instead.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_colours` | something of the game's own, to keep and to give back; may be left out | The colours its pictures are shown in while its hurt flash shows, as its data gives them ("hurt_colours"); null for one whose data gives none, which is shown brighter instead. |

#### `self:flash_shown_on()`

The visuals of its own its hurt flash's colours are showing on now.

**Gives** something of the game's own, to keep and to give back.

#### `self:values_field()`

What its data file gave it, read as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_values_field(values_field?)`

Sets it: what its data file gave it, read as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_field` | something of the game's own, to keep and to give back; may be left out | What its data file gave it, read as it enters its room; null until then. |

#### `self:room_field()`

The room it is in; null until it has entered one.

**Gives** room or nil.

#### `self:set_room_field(room_field?)`

Sets it: the room it is in; null until it has entered one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_field` | room; may be left out | The room it is in; null until it has entered one. |

#### `self:health_field()`

Its health, full as it enters its room; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_health_field(health_field?)`

Sets it: its health, full as it enters its room; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `health_field` | something of the game's own, to keep and to give back; may be left out | Its health, full as it enters its room; null until then. |

#### `self:reactions()`

How it answers each kind of hit, as its data file lists it ("reactions").

**Gives** something of the game's own, to keep and to give back.

#### `self:set_reactions(reactions)`

Sets it: how it answers each kind of hit, as its data file lists it ("reactions").

| Given | Written as | What it is |
| --- | --- | --- |
| `reactions` | something of the game's own, to keep and to give back | How it answers each kind of hit, as its data file lists it ("reactions"). |

#### `self:answers()`

The answers its data gives by name for a part of it, or the whole of it, to give a hit in place of its reactions ("answers").

**Gives** something of the game's own, to keep and to give back.

#### `self:set_answers(answers)`

Sets it: the answers its data gives by name for a part of it, or the whole of it, to give a hit in place of its reactions ("answers").

| Given | Written as | What it is |
| --- | --- | --- |
| `answers` | something of the game's own, to keep and to give back | The answers its data gives by name for a part of it, or the whole of it, to give a hit in place of its reactions ("answers"). |

#### `self:drops_field()`

What it leaves when destroyed, as its data file gives it ("drops"); nothing where it gives none.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drops_field(drops_field)`

Sets it: what it leaves when destroyed, as its data file gives it ("drops"); nothing where it gives none.

| Given | Written as | What it is |
| --- | --- | --- |
| `drops_field` | something of the game's own, to keep and to give back | What it leaves when destroyed, as its data file gives it ("drops"); nothing where it gives none. |

#### `self:unhittable()`

The updates left for which no hit can land on it, set by the last hit's reaction or by itself.

**Gives** whole number of updates left.

#### `self:set_unhittable(unhittable)`

Sets it: the updates left for which no hit can land on it, set by the last hit's reaction or by itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `unhittable` | whole number of updates left | The updates left for which no hit can land on it, set by the last hit's reaction or by itself. |

#### `self:flash()`

The updates left of its hurt flash.

**Gives** whole number of updates left.

#### `self:set_flash(flash)`

Sets it: the updates left of its hurt flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash` | whole number of updates left | The updates left of its hurt flash. |

#### `self:hurt()`

Whether a hit's hurt still holds it: from the hit until its flash has run down far enough.

**Gives** boolean.

#### `self:set_hurt(hurt)`

Sets it: whether a hit's hurt still holds it: from the hit until its flash has run down far enough.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | boolean | Whether a hit's hurt still holds it: from the hit until its flash has run down far enough. |

#### `self:animation()`

What steps the timeline it shows; null until it has shown one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_animation(animation?)`

Sets it: what steps the timeline it shows; null until it has shown one.

| Given | Written as | What it is |
| --- | --- | --- |
| `animation` | something of the game's own, to keep and to give back; may be left out | What steps the timeline it shows; null until it has shown one. |

#### `self:shots()`

The shots it launches, by the names its data file gives them ("shots").

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:status_sounds()`

The sound asked for as each status begins, by the status's name ("status_sounds").

**Gives** table of text by text.

#### `self:hurt_sound()`

The sound of its being hurt, by name; empty for none.

**Gives** text.

#### `self:set_hurt_sound(hurt_sound)`

Sets it: the sound of its being hurt, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_sound` | text | The sound of its being hurt, by name; empty for none. |

#### `self:dud_effect()`

The data file of the timeline a harmless shot leaves on it; empty for none.

**Gives** text.

#### `self:set_dud_effect(dud_effect)`

Sets it: the data file of the timeline a harmless shot leaves on it; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `dud_effect` | text | The data file of the timeline a harmless shot leaves on it; empty for none. |

#### `self:dud_sound()`

The sound of a harmless shot on it, by name; empty for none.

**Gives** text.

#### `self:set_dud_sound(dud_sound)`

Sets it: the sound of a harmless shot on it, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `dud_sound` | text | The sound of a harmless shot on it, by name; empty for none. |

#### `self:replacement()`

The copy of it as it was placed that takes its place once it is killed; null for one that does not come back, and once the copy has been handed on.

**Gives** enemy or nil.

#### `self:set_replacement(replacement?)`

Sets it: the copy of it as it was placed that takes its place once it is killed; null for one that does not come back, and once the copy has been handed on.

| Given | Written as | What it is |
| --- | --- | --- |
| `replacement` | enemy; may be left out | The copy of it as it was placed that takes its place once it is killed; null for one that does not come back, and once the copy has been handed on. |

#### `self:death_effect()`

The data file of the timeline its death plays where no kind of the hit names another; empty for none.

**Gives** text.

#### `self:set_death_effect(death_effect)`

Sets it: the data file of the timeline its death plays where no kind of the hit names another; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_effect` | text | The data file of the timeline its death plays where no kind of the hit names another; empty for none. |

#### `self:death_effects_by_kind()`

The death timelines for particular kinds of hit, in the order its data lists them: the first the hit carries is played.

**Gives** table, a list of table of `kind`, `effect`.

#### `self:destroyed_by()`

The hit that emptied its health; null while none has.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_destroyed_by(destroyed_by?)`

Sets it: the hit that emptied its health; null while none has.

| Given | Written as | What it is |
| --- | --- | --- |
| `destroyed_by` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health; null while none has. |

#### `self:death_sound()`

The sound of its death, by name; empty for none.

**Gives** text.

#### `self:set_death_sound(death_sound)`

Sets it: the sound of its death, by name; empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_sound` | text | The sound of its death, by name; empty for none. |

#### `self:condition()`

Whether it is in a status, and which: none until it is first put in one.

**Gives** the name of the state it is in or nil.

#### `self:frozen_solid()`

The solid the engine gives an enemy that has no solid of its own, for the one state in which every enemy is solid: frozen, it blocks and carries by the shape its own size then has (own size). It is made as the enemy freezes and taken away as it thaws, so that it is among the enemy's colliders only while the enemy does nothing: a class that goes through all its colliders never meets it. It is not the enemy's solid.

**Gives** text, the name of the part or nil.

#### `self:set_frozen_solid(frozen_solid?)`

Sets it: the solid the engine gives an enemy that has no solid of its own, for the one state in which every enemy is solid: frozen, it blocks and carries by the shape its own size then has (own size). It is made as the enemy freezes and taken away as it thaws, so that it is among the enemy's colliders only while the enemy does nothing: a class that goes through all its colliders never meets it. It is not the enemy's solid.

| Given | Written as | What it is |
| --- | --- | --- |
| `frozen_solid` | text, the name of the part; may be left out | The solid the engine gives an enemy that has no solid of its own, for the one state in which every enemy is solid: frozen, it blocks and carries by the shape its own size then has (own size). It is made as the enemy freezes and taken away as it thaws, so that it is among the enemy's colliders only while the enemy does nothing: a class that goes through all its colliders never meets it. It is not the enemy's solid. |

#### `self:standing_field()`

What standing says, behind the player until its data is read.

**Gives** one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost".

#### `self:set_standing_field(standing_field)`

Sets it: what standing says, behind the player until its data is read.

| Given | Written as | What it is |
| --- | --- | --- |
| `standing_field` | one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost" | What standing says, behind the player until its data is read. |

#### `self:in_front_of_tiles_field()`

What in front of tiles says.

**Gives** boolean.

#### `self:set_in_front_of_tiles_field(in_front_of_tiles_field)`

Sets it: what in front of tiles says.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_front_of_tiles_field` | boolean | What in front of tiles says. |

#### `self:had_turn()`

Whether it has taken a turn yet.

**Gives** boolean.

#### `self:set_had_turn(had_turn)`

Sets it: whether it has taken a turn yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_turn` | boolean | Whether it has taken a turn yet. |

#### `self:shown_out_of_turn()`

A copy of the timeline it shows, played for the look alone while it takes no turn but is in sight; dropped as it next takes a turn.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shown_out_of_turn(shown_out_of_turn?)`

Sets it: a copy of the timeline it shows, played for the look alone while it takes no turn but is in sight; dropped as it next takes a turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_out_of_turn` | something of the game's own, to keep and to give back; may be left out | A copy of the timeline it shows, played for the look alone while it takes no turn but is in sight; dropped as it next takes a turn. |

#### `self:rest_timeline()`

The timeline it showed first, as it entered the room: its rest.

**Gives** text.

#### `self:set_rest_timeline(rest_timeline)`

Sets it: the timeline it showed first, as it entered the room: its rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `rest_timeline` | text | The timeline it showed first, as it entered the room: its rest. |

#### `self:shake()`

The updates left for which it is shown shaken.

**Gives** whole number of updates left.

#### `self:set_shake(shake)`

Sets it: the updates left for which it is shown shaken.

| Given | Written as | What it is |
| --- | --- | --- |
| `shake` | whole number of updates left | The updates left for which it is shown shaken. |

#### `self:held_off()`

The turns it is still held off its behaviour for, and those of them its timeline stands through.

**Gives** whole number of updates left.

#### `self:set_held_off(held_off)`

Sets it: the turns it is still held off its behaviour for, and those of them its timeline stands through.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_off` | whole number of updates left | The turns it is still held off its behaviour for, and those of them its timeline stands through. |

#### `self:timeline_held_off()`

The turns it is still held off its behaviour for, and those of them its timeline stands through.

**Gives** whole number of updates left.

#### `self:set_timeline_held_off(timeline_held_off)`

Sets it: the turns it is still held off its behaviour for, and those of them its timeline stands through.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline_held_off` | whole number of updates left | The turns it is still held off its behaviour for, and those of them its timeline stands through. |

#### `self:knocked_back()`

The turns it is still pushed back for by a blow that pushes (knockback), and how far across on each.

**Gives** whole number of updates left.

#### `self:set_knocked_back(knocked_back)`

Sets it: the turns it is still pushed back for by a blow that pushes (knockback), and how far across on each.

| Given | Written as | What it is |
| --- | --- | --- |
| `knocked_back` | whole number of updates left | The turns it is still pushed back for by a blow that pushes (knockback), and how far across on each. |

#### `self:knocked_back_by()`

How far across it is pushed on each of those turns; leftward below nought.

**Gives** number.

#### `self:set_knocked_back_by(knocked_back_by)`

Sets it: how far across it is pushed on each of those turns; leftward below nought.

| Given | Written as | What it is |
| --- | --- | --- |
| `knocked_back_by` | number | How far across it is pushed on each of those turns; leftward below nought. |

#### `self:taking_group_status()`

Whether it is being given a status by its group now, so that it does not give the status back to the group in its turn.

**Gives** boolean.

#### `self:set_taking_group_status(taking_group_status)`

Sets it: whether it is being given a status by its group now, so that it does not give the status back to the group in its turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `taking_group_status` | boolean | Whether it is being given a status by its group now, so that it does not give the status back to the group in its turn. |

#### `self:parts()`

Each part's player, by the part's name, in the order the parts were first begun.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:part_playing_field()`

The name of the timeline each part plays.

**Gives** table of text by text.

#### `self:part_cues_dropped()`

Whether the cues left of the step a part is being moved on through are dropped.

**Gives** boolean.

#### `self:set_part_cues_dropped(part_cues_dropped)`

Sets it: whether the cues left of the step a part is being moved on through are dropped.

| Given | Written as | What it is |
| --- | --- | --- |
| `part_cues_dropped` | boolean | Whether the cues left of the step a part is being moved on through are dropped. |

#### `self:solid_when_not_frozen()`

Whether the enemy's solid collider is on when it is not frozen.

**Gives** boolean.

#### `self:set_solid_when_not_frozen(solid_when_not_frozen)`

Sets it: whether the enemy's solid collider is on when it is not frozen.

| Given | Written as | What it is |
| --- | --- | --- |
| `solid_when_not_frozen` | boolean | Whether the enemy's solid collider is on when it is not frozen. |

#### `self:interrupted()`

The place in the timeline it broke off for another (interrupt); none while it has broken off none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_interrupted(interrupted?)`

Sets it: the place in the timeline it broke off for another (interrupt); none while it has broken off none.

| Given | Written as | What it is |
| --- | --- | --- |
| `interrupted` | something of the game's own, to keep and to give back; may be left out | The place in the timeline it broke off for another (interrupt); none while it has broken off none. |

#### `self:interrupting()`

The playing of the timeline it broke off for, which gives way when it has played to its end.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_interrupting(interrupting?)`

Sets it: the playing of the timeline it broke off for, which gives way when it has played to its end.

| Given | Written as | What it is |
| --- | --- | --- |
| `interrupting` | something of the game's own, to keep and to give back; may be left out | The playing of the timeline it broke off for, which gives way when it has played to its end. |

#### `self:cue_step()`

The step whose cues are being acted on, and which of them; the latter is below nothing when none is.

**Gives** whole number.

#### `self:set_cue_step(cue_step)`

Sets it: the step whose cues are being acted on, and which of them; the latter is below nothing when none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue_step` | whole number | The step whose cues are being acted on, and which of them; the latter is below nothing when none is. |

#### `self:cue_being_acted_on()`

Which of the cues of cue step is being acted on, counted from 0; -1 when none is.

**Gives** whole number.

#### `self:set_cue_being_acted_on(cue_being_acted_on)`

Sets it: which of the cues of cue step is being acted on, counted from 0; -1 when none is.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue_being_acted_on` | whole number | Which of the cues of cue step is being acted on, counted from 0; -1 when none is. |

#### `self:holds_on_player()`

The holds it has on the player, each let go as it dies, is frozen or leaves its room.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:tethers_on_player()`

The tethers it has on the player, each ended as it dies, is frozen or leaves its room.

**Gives** table, a list of something of the game's own, to keep and to give back.

### enemy: what your code may give

#### `show_look(self)`

Shows the enemy as it is: frozen, flashing from a hurt, or neither. A look its data gives colours for is its own pictures in those colours; one it gives none for is a tint of its picture.

#### `show_colours(self, colours?, shows, name, shown_on)`

Shows a look's colours on each of the enemy's visuals while the look shows, and takes them back when it does not: one drawn in parts takes the look whole. A change is worked out for a visual by the pictures it shows, so one that shows none yet is left until it does, and one that has the look is shown it again each update, since it may have taken up another set of its pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours` | something of the game's own, to keep and to give back; may be left out | The look's colours, as the enemy's data gives them; null for a look shown as a tint. |
| `shows` | boolean | Whether the look shows on this update. |
| `name` | text | The name the look's colours are shown under. |
| `shown_on` | something of the game's own, to keep and to give back | The visuals the look's colours are showing on now. |

#### `shows_hurt_flash(self)`

Whether the picture of this update shows the enemy's hurt flash: while the flash still runs once the turn has counted it down, on so many updates in turn as the game's definition gives the flash, by the enemies' passes counted with this one, which every enemy shares, so all that flash at once flash together. An enemy that shows its hurt its own way, and not by the flash every enemy shares, says so here.

**Gives** boolean.

#### `shows_frozen_look(self)`

Whether the picture of this update shows the frozen look: steadily while as many updates of the freeze are left as the game's definition says, and then on so many updates in turn, by the updates left.

**Gives** boolean.

#### `drops(self)`

What the enemy leaves when it is destroyed, as its data file gives it.

**Gives** something of the game's own, to keep and to give back.

#### `die(self)`

Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it.

#### `die_unstruck(self)`

Destroys the enemy in the death its data gives when no hit decides it, whatever hit last emptied its health: for an end that does not strike it, as a boss whose form ends takes the small enemies it formed with it, one of which a hit emptied before and which formed again whole since.

#### `die_playing(self, death)`

Destroys the enemy as die does, in the death it names itself: `death`, the data file of the timeline its remains play, in place of the one its data gives for what destroyed it; empty for no death to play. For an enemy whose death is settled by something of its own as it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | text | The data file of the death's timeline; empty for a death that shows nothing. |

#### `die_of(self, death, by?)`

Destroys the enemy in `death`, as die does, struck by `by`, the hit that emptied its health; null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | text | The data file of the timeline its remains play; empty to leave its drop at once. |
| `by` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health, which only the room's looks are told of here; null for none. |

#### `death_facts(self, death, by?)`

Its death as a look is told of it, in `death`, struck by `by`, as it is now: its body, its colours, the handle the room's looks know it by, whether it is frozen, the hit, and each picture it shows.

| Given | Written as | What it is |
| --- | --- | --- |
| `death` | text | The data file of the death's timeline; empty where it plays none. |
| `by` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health; null for a death nothing struck. |

**Gives** something of the game's own, to keep and to give back: what a look is told of the death.

#### `left_remains(self)`

What it left where it died, for what shows its death another way; none before it dies, or where its death leaves none.

**Gives** something of the game's own, to keep and to give back or nil.

#### `sound_of_death(self)`

The sound of its death, by name, as its data gives it ("death", "sound"); empty when it has none.

**Gives** text.

#### `death_effect_for(self, hit?)`

The timeline of its death by `hit`; of its death by nothing in particular when that is null.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit` | something of the game's own, to keep and to give back; may be left out | The hit that emptied its health; null for none. |

**Gives** text: the timeline's data file; empty for a death that shows nothing.

#### `leave_effect_standing(self, file, at_x, at_y, standing?)`

Leaves an effect in the room at `at`, by the data file of its timeline; standing where `standing` says, or where what is launched and left lies.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, as "effects/dud_shot.json". |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |
| `standing` | one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost"; may be left out | Where it stands against the player; null for where what is launched and left lies. |

**Gives** something of the game's own, to keep and to give back: the effect left.

#### `be_taken_out(self)`

Takes the enemy out of its room at another's word, with no death: for a kind whose destroyed part deletes another enemy outright.

#### `vanish(self)`

Takes the enemy out of its room with no death: no effect, no drop, and not recorded as gone.

#### `drop(self, table, at_x, at_y)`

Rolls a drop table and leaves what it gives at `at`. Returns the pickup left, if any.

| Given | Written as | What it is |
| --- | --- | --- |
| `table` | something of the game's own, to keep and to give back | The table rolled: its own (drops), or another a kind scatters by. |
| `at_x` | number | Where in the room the pickup is left. Across. |
| `at_y` | number | Where in the room the pickup is left. Down. |

**Gives** pickup or nil: the pickup; none where the roll came to nothing or the room has no place for it.

#### `drop_scattered(self, table, count, about, from_x, from_y)`

Rolls a drop table `count` times, each drop left where one draw of the play's generator puts it in `about`, laid from `from`: a place is drawn, then that drop is rolled, and so on in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `table` | something of the game's own, to keep and to give back | The chances of each pickup and of nothing. |
| `count` | whole number | How many times it is rolled. |
| `about` | something of the game's own, to keep and to give back | Where about the middle each may lie. |
| `from_x` | number | The middle they are scattered from, in the room. Across. |
| `from_y` | number | The middle they are scattered from, in the room. Down. |

#### `on_died(self)`

Called as the enemy is destroyed, before it leaves its room.

#### `on_replaced_by(self, replacement)`

Called as an enemy that is replaced when killed dies, with the copy that will take its place, which has not yet entered the room. A kind something of which is not set afresh by its setup, and so is found by the next of its place as the last one left it, hands that on here.

| Given | Written as | What it is |
| --- | --- | --- |
| `replacement` | enemy | The copy that will take its place, of the same class as it, in no room yet. |

#### `counts_among_killed(self)`

Whether its death counts it among the room's killed (enemies killed), which what opens on so many kills reads. Every enemy's does, but a kind whose death the game leaves out of that count.

**Gives** boolean.

#### `count_as_killed(self)`

Counts the enemy among the room's killed (enemies killed) as its death does, for one that is taken away without dying.

#### `energy(self)`

The energy it has left.

**Gives** whole number.

#### `most_energy(self)`

The energy it began with.

**Gives** whole number.

#### `player_position(self)`

Where the player is.

**Gives** x: number, y: number.

#### `turn_round(self)`

Turns it to face the other way.

#### `move_across(self, distance)`

Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `move_down(self, distance)`

Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `walk(self, distance)`

Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether the room's blocks stopped it short.

#### `is_on_ground(self)`

Whether it stands on the room's blocks.

**Gives** boolean.

#### `set_shown(self, shown)`

Shows or hides it, as one that blinks is. Only what is seen changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | boolean | True to show it, false to hide it. |

#### `restore_energy(self, amount)`

Gives it `amount` of its energy back, up to what it began with.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | whole number | How much energy, a whole number from 0 up. |

#### `leave_effect(self, file, at_x, at_y)`

Leaves an effect, the timeline `file`, at `at`.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The timeline's data file, by its path, as "effects/dud_shot.json". |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

#### `moving_body(self)`

Its body collider, by which it is moved among the room's blocks.

**Gives** text, the name of the part: the collider; an enemy with none cannot be moved so, and that is an error.

#### `group(self)`

The group it belongs to, by its name, which the others of the group in its room share; empty for none.

**Gives** text.

#### `when_group_member_dies(self)`

What it does when another member of its group is destroyed.

**Gives** one of "goes_on", "vanishes", "dies".

#### `takes_group_status(self)`

Whether it is put in a status, as frozen, when another member of its group is, for as long.

**Gives** boolean.

#### `shares_group_health(self)`

Whether its health is one pool with the other members' that say so: a hit that takes health from one takes it from each, and when the one struck is destroyed by it they are destroyed too.

**Gives** boolean.

#### `is_ready_for_group(self)`

Whether it is ready for what its group waits to do together: it says so itself, and group is ready answers for them all.

**Gives** boolean.

#### `group_members(self)`

The other members of its group that are in its room and alive, in the order they take their turns; none for an enemy in no group.

**Gives** something of the game's own, to keep and to give back.

#### `group_is_ready(self)`

Whether it and every other live member of its group are ready (is ready for group).

**Gives** boolean.

#### `tell_group_of_death(self, shared_health_spent)`

Its destruction, told to its group: each member does what it says it does then.

| Given | Written as | What it is |
| --- | --- | --- |
| `shared_health_spent` | boolean | Whether it died because the health it shares with its group ran out, which the others that share it die of too. |

#### `give_group_status(self, status, updates)`

A status it was put in, given to the members of its group that take the group's.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status's name, as "frozen". |
| `updates` | whole number | How many updates the status lasts. |

#### `take_from_group_health(self, damage)`

Health a hit took from it, taken from the pool it shares.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | How much energy the hit took from it. |

#### `settles_hits_after_acting(self)`

Whether its hits are settled at the end of its turn, once it has acted and its timeline has moved on, with the parts that turn has shaped, in place of before it acts: for a kind whose part that touches is shaped by the enemy's own acting, and is to take the player's shots and touch the player as it has just been left, not as it was a turn before. No enemy does unless its kind says so.

**Gives** boolean.

#### `settle_hits(self)`

Settles the hits of its turn: the player's shots are tried against it, then its touch against the player, if it is not frozen. Returns whether it is still alive after them.

**Gives** boolean: true while it is still alive after them.

#### `shielded_as(self)`

The answer the whole of it gives a hit while it is in a state that shields it, by the answer's name; empty while nothing shields it, and each part answers as its pose says.

**Gives** text.

#### `has_own_answer(self, name)`

Whether `name` is an answer the kind acts on itself, which its data need give no rules.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The answer's name, as a pose or a state gives it. |

**Gives** boolean: true for an answer the enemy acts on itself.

#### `shot_answer(self, part)`

The name of the answer `part` gives a hit now: what shields the whole of it, or else what its pose says of the part; empty where neither says. A hitbox named for a hurtbox, with "Touch" after, is the same part.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The part a hit landed on. |

**Gives** text: the answer's name; empty for a part that answers by its reactions.

#### `touch_answer(self, part)`

What `part` does at a touch in its pose, in the kind's own words; empty where the pose says nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The part the player touches. |

**Gives** text: what it does, in the enemy's own words; empty where its pose says nothing.

#### `part_name_of(self, part)`

The name a pose knows a part by: its collider's own.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | One of its colliders. |

**Gives** text: the part's name.

#### `on_turned_back(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Called as a hit is turned back by the answer of `part`: for what the enemy does besides.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part that turned it back. |

#### `is_hit_by(self, side)`

Whether hits of a side can land on it now: not its own side's, and none while it is dead or asleep.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is: the player's, the enemies' or the room's. |

**Gives** boolean: true where one can.

#### `has_risen_to_fight(self)`

Whether it has risen to fight, where it is a boss whose fight has started: most have from the first, and one that lies or sits a while, or fights first as something else, says when it has. Presentation alone asks.

**Gives** boolean.

#### `is_of_the_room(self)`

An enemy is not part of the room, unless it is a kind that is made of the room's blocks.

**Gives** boolean.

#### `stops(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Whether it stops `hit`, a shot that would go on through it, where the shot met `part` of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met, by its name. |

**Gives** boolean: true to stop the shot there, false to let it go on.

#### `flash_for(self, updates)`

Makes the enemy flash for `updates` updates, as a hit that hurt it does.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `be_hurt_for(self, updates)`

Makes the enemy hurt with no hit, flashing for `updates` updates: whatever a hurt holds off is held off from its next turn, as after a hit that hurt it.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates it flashes; with 0 it is hurt for the one turn alone. |

#### `be_unhittable_for(self, updates)`

Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `end_hurt(self)`

Ends its hurt and its flash at once: its behaviour is held off no longer, from the turn this is called on.

#### `try_player_shots_now(self)`

Has the player's shots tried against the enemy again, each where it stands and the enemy where it now is: for an enemy a part of which meets shots at a moment of its own turn, and not with the rest of it before it acts. Its own answer to a hit (take hit) says which of its parts answer at which of the two moments.

#### `damage_of(self, reaction, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

The damage `hit` does to the enemy, by its answer to it (`reaction`): the damage the hit brings in this game (damage to enemies), lessened or added to by the answer.

| Given | Written as | What it is |
| --- | --- | --- |
| `reaction` | something of the game's own, to keep and to give back | Its answer to the hit, as reaction to gives it. |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** whole number: the damage, a whole number.

#### `take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Takes a hit that landed on it: it answers as the part struck does, by its pose or its reactions, and is hurt, frozen, killed or unharmed by it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part of it the hit landed on. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what became of the hit, which says whether a shot is spent on it.

#### `dies_at_once(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns false, takes no more hits, and calls die itself when it is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true to die now, false to be dead only once `die` is called.

#### `reaction_to(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

The reaction to a hit that landed on `part`: what its reactions say, as the answer the part gives (shot answer) changes it. An enemy whose parts react differently yet says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The part it landed on. |

**Gives** something of the game's own, to keep and to give back: what the hit does to it.

#### `health_of(self, part)`

The health a hit that landed on `part` is taken from; emptying it destroys the enemy. The engine's enemy has one health. An enemy whose parts each have health of their own says which here.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The collider of the enemy's the hit met. |

**Gives** something of the game's own, to keep and to give back: the health the hit takes from.

#### `leave_dud(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Leaves what the enemy's data gives for a shot that does it no harm ("dud"), where the shot is, and asks for the dud's sound. Only a hit that comes of something with a place leaves it, and only an enemy whose data gives one: the answer is then that the hit was a dud, and otherwise that it was absorbed. An enemy that answers a hit itself answers a harmless one with this.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what becomes of the shot: it is spent, and did no harm.

#### `on_absorbed(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Called when a hit landed on the enemy and did it no damage and gave it no status.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met. |

#### `on_hurt(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

Called when a hit hurt the enemy without destroying it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | The collider of the enemy's it met, by its name. |

#### `aftermath_of_hit(self)`

What a hit has left of the enemy, as it stands: for a kind that carries a hit of its own onto another enemy (take aftermath).

**Gives** something of the game's own, to keep and to give back.

#### `take_aftermath(self, left)`

Gives the enemy what a hit left of another, or of a part of another: its shake, the time it cannot be hit, its hurt flash and its status take those counts in place of their own, a status of none ending the one it has. It counts them down on its own turns from then. Nothing of its health changes.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | something of the game's own, to keep and to give back | What the hit left, as the enemy it landed on gives it (aftermath of hit). |

#### `moves(self)`

Moves the enemy across by its speed and returns what happened. No solid stops an enemy but one that stands as part of the room, whatever the options say of solids.

**Gives** something of the game's own, to keep and to give back.

#### `moves_across(self)`

How its moves across are tried, unless a move says otherwise (enemy moves across).

**Gives** something of the game's own, to keep and to give back.

#### `move_across_by(self, distance, options?)`

Moves it across by `distance`, leftward when less than nothing, and says what stopped it: tried as its moves across are (moves across), or as `options` say.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |
| `options` | something of the game's own, to keep and to give back; may be left out | How the move is tried; as the game's enemies move across where none is given. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `move_down_by(self, distance, options?)`

Moves it down by `distance`, upward when less than nothing, and says what stopped it: tried as its moves are (moves), or as `options` say.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |
| `options` | something of the game's own, to keep and to give back; may be left out | How the move is tried; as the game's enemies move where none is given. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `is_on_ground_as_enemies_move(self)`

Whether it stands on the room's blocks, by the way its moves are tried.

**Gives** boolean.

#### `settle_on_slope(self)`

Settles it on the sloped ground it stands in: a move across of no length, tried as its moves down are, which brings it to the slope's surface where it has sunk into it.

#### `move_across_at_speed(self, options)`

Moves it across by its speed, as `options` say, past any solid that is no part of the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `options` | something of the game's own, to keep and to give back | How it takes slopes, blocks and ways out as it moves. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `move_down_at_speed(self, options)`

Moves the enemy down by its speed and returns what happened; as across, no solid but the room's stops it.

| Given | Written as | What it is |
| --- | --- | --- |
| `options` | something of the game's own, to keep and to give back | How it takes slopes, blocks and ways out as it moves. |

**Gives** boolean, whether it was stopped: how far it went, and what stopped it.

#### `is_ridden_by_player(self, feet_above)`

Whether the player stands on the enemy's solid collider: the two overlap across, the player's feet are no more than `feet_above` pixels over its top, and the middle of the player, reckoned that many pixels lower, lies above the collider's own. So a rider sunk into the top rides still, until their middle passes the collider's, and one that close over it rides already. How close is the game's to say, and may be one enemy's own.

| Given | Written as | What it is |
| --- | --- | --- |
| `feet_above` | whole number | How far above its top the player's feet may be, in pixels, and still be on it. |

**Gives** boolean: true while the player stands on it.

#### `move_with_rider(self, feet_above, move, ridden_where_it_comes)`

Makes a move of its own and takes whoever stands on it along: it asks whether the player rides it (is ridden by player), runs `move`, and gives the rider the whole pixels it went (shift player). The rider is the one who stood on it before it moved, unless `ridden_where_it_comes` asks for the one who stands on it where it then is.

| Given | Written as | What it is |
| --- | --- | --- |
| `feet_above` | whole number | How far above its top the player's feet may be, in pixels, and still be on it. |
| `move` | something of the game's own, to keep and to give back | What moves the enemy. |
| `ridden_where_it_comes` | boolean | Whether one who is on it only once it has moved is taken along too. |

#### `shift_player(self, offset_x, offset_y)`

Gives the player `offset` to move by: for an enemy that takes its rider with it, or pushes whoever it meets. In its own turn, before the player has moved, the offset becomes part of the player's own move of that update (move from outside), so the enemies whose turns come after meet the player where they were; given at any other time it moves them at once, as far as terrain lets them go.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset_x` | number | How far to move them, in pixels across and down. Across. |
| `offset_y` | number | How far to move them, in pixels across and down. Down. |

#### `parts_playing(self)`

The names of the parts playing, in the order they were first begun.

**Gives** something of the game's own, to keep and to give back.

#### `part_playing(self, part)`

The name of the timeline the part `part` plays; empty for a part that plays none.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** text: the timeline's name; empty for a part that plays none.

#### `part_is_over(self, part)`

Whether the part `part` has played its timeline to its end; a part that plays none has.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** boolean: true once its timeline has ended, and for a part that plays none.

#### `part_began_step(self, part)`

Whether the part `part` has just begun a step, no update having fallen in it yet (is at step start).

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** boolean: true where it has; false for a part not played.

#### `part_shown(self, part)`

The step the part `part` shows now; null for a part that plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** something of the game's own, to keep and to give back or nil: the step it shows; none for a part that plays nothing.

#### `play_part(self, part, timeline, restart)`

Begins the part `part` on the timeline named `timeline`, from its start. Naming the one it plays changes nothing unless `restart` is asked for. Nothing is shown until the part is next stepped or shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name, which its visual has too. |
| `timeline` | text | The timeline, by its name in the enemy's data. |
| `restart` | boolean | Whether to begin it again where the part is on it already. |

#### `follow_part_after_holding(self, part, timeline, updates, from_step)`

Has the part `part` go on from step `from_step` of the timeline named `timeline` once what it shows has been held `updates` more updates (follow after holding).

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name, which must be playing. |
| `timeline` | text | The timeline, by its name in the enemy's data. |
| `updates` | whole number | How many updates what it shows is held, at least 1. |
| `from_step` | whole number | The step it goes on from; the number of the timeline's steps for none. |

#### `part_next_picture(self, part)`

The picture of the step after the one the part `part` is on, or its loop's first; null where none follows or it plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** text or nil: the picture's path.

#### `on_part_played(self, part, timeline)`

Called as a part is begun on a timeline (play part), for what an enemy settles with it.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
| `timeline` | text | The name of the timeline it was begun on. |

#### `stop_part(self, part)`

Stops the part `part`: it plays nothing, and its visual stays as it was last shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `step_parts(self)`

Moves every part's timeline on by one update, in the order the parts were first begun, each one's cues acted on as they come; and then shows every part as it now plays.

#### `step_part(self, part)`

Moves the timeline of the part `part` on by one update, its cues acted on, and shows the part as it now plays.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `advance_part(self, part)`

Moves the timeline of the part `part` on by one update and acts on its cues, showing nothing: for an enemy that shows its parts in its own time. Gives the step the timeline it moved on is at, which a cue may since have replaced with another; null for a part that plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** something of the game's own, to keep and to give back or nil: the step it has come to; none for a part that plays nothing.

#### `drop_part_cues_left(self)`

Drops the cues left of the step a part is being moved on through: called from a cue of the part's own (on part cue), none of those after it in its step come.

#### `on_part_cue(self, part, cue)`

Called for each cue a part's timeline reaches that is the enemy's own. Unless the enemy says otherwise it is acted on as a cue of the body's (on cue).

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part whose timeline reached it. |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `show_parts(self)`

Shows every part as it now plays, each on its visual.

#### `show_part(self, part)`

Shows the part `part` as it now plays, on its visual; nothing for a part that plays nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `show_part_step(self, part, step)`

Shows `step` on the visual of the part `part`, where it has one.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
| `step` | something of the game's own, to keep and to give back | The step of its timeline to show. |

#### `part_visual(self, part)`

The visual the part `part` is shown on: its child of the part's name, unless the enemy keeps its parts elsewhere. Null where it has none.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

**Gives** something of the game's own, to keep and to give back or nil: the visual it is shown on; none for a part that has none.

#### `show_part_on(self, visual, part, step)`

Shows a part's step on its visual: as the step is, unless the enemy shows its parts another way, in other colours say.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | The visual the part is shown on. |
| `part` | text | The part's name. |
| `step` | something of the game's own, to keep and to give back | The step of its timeline to show. |

#### `player_across(self)`

How far right of it the player is, in whole pixels; less than nothing for left.

**Gives** whole number.

#### `player_down(self)`

How far below it the player is, in whole pixels; less than nothing for above.

**Gives** whole number.

#### `player_within_across(self, reach)`

Whether the player is less than `reach` pixels from it across, to either side.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels; one exactly so far off is not within. |

**Gives** boolean: true while the player is nearer than that across.

#### `player_within_down(self, reach)`

Whether the player is less than `reach` pixels from it up or down: level with it, within that band.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels; one exactly so far off is not within. |

**Gives** boolean: true while the player is nearer than that up or down.

#### `player_within(self, across, down)`

Whether the player is within a box about it: less than `across` pixels to either side and less than `down` up or down.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How near across, in pixels. |
| `down` | whole number | How near up or down, in pixels. |

**Gives** boolean: true while the player is nearer than both.

#### `player_is_ahead(self)`

Whether the player is on the side it faces (toward player): a player in its own pixel column counts as to its right.

**Gives** boolean.

#### `player_ahead_within(self, reach)`

Whether the player is on the side it faces and less than `reach` pixels off across.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near across, in pixels. |

**Gives** boolean: true while the player is ahead of it and nearer than that.

#### `player_is_above(self)`

Whether the player is above it, by a pixel or more.

**Gives** boolean.

#### `player_is_below(self)`

Whether the player is below it, by a pixel or more.

**Gives** boolean.

#### `player_above_within(self, reach)`

Whether the player is above it and less than `reach` pixels up.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels up. |

**Gives** boolean: true while the player is above it and nearer than that.

#### `player_below_within(self, reach)`

Whether the player is below it and less than `reach` pixels down.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near, in pixels down. |

**Gives** boolean: true while the player is below it and nearer than that.

#### `player_faces_it(self)`

Whether the player faces it: faces left while it lies to the player's left, right otherwise, so a player in its own pixel column faces it when facing right.

**Gives** boolean.

#### `player_shot_within(self, reach)`

Whether a shot of the player's is within a box about it: less than `reach` pixels from it both across and down. Every shot of the player's in the room is asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How near a shot must be, in pixels, both across and down. |

**Gives** boolean: true while one of the player's shots is that near.

#### `has_clear_line_to_player(self)`

Whether the terrain leaves a clear line between its place and the player's: no pixel of the straight line from the one to the other lies in solid terrain, sloped ground counted as solid only where its shape is. The two ends are tried with the rest, so one standing inside terrain sees nothing. Solids that are no part of the room do not block it.

**Gives** boolean: true while nothing solid of the room lies between them.

#### `sees_player(self, across, down)`

Whether it sees the player: they are within a box about it, the terrain leaves a clear line between them, and the player's place is lit (is lit) or it sees in the dark (sees in dark). In a room that is not dark every place is lit.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How near across, in pixels. |
| `down` | whole number | How near up or down, in pixels. |

**Gives** boolean: true while the player is that near, in a clear line, and where it can see them.

#### `tell_freeze(self, was_frozen)`

Tells the room's looks that it was frozen or thawed, where that is what `was_frozen` says has just happened and it lives on, and any look is told what happens.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_frozen` | boolean | Whether it was frozen before the status it is in now began, or the last one ended. |

#### `is_solid_when_not_frozen(self)`

Whether the enemy is solid when it is not frozen, as a platform is: one that is not blocks only while frozen.

**Gives** boolean.

#### `thaw(self)`

Runs a freeze's time out: the enemy is let go of it on its next turn, as a freeze whose time has run out is. An enemy that is not frozen is left as it is.

#### `begin_status(self, status, updates)`

Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name, as "frozen". |
| `updates` | whole number | For how many updates, sixty to a second. |

#### `on_status_began(self, status)`

Called as the enemy is put in a status.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `on_status_ended(self, status)`

Called as a status the enemy was in ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `status` | text | The status, by its name. |

#### `drop_frozen_solid(self)`

Takes away the solid the engine made for the enemy's freeze, if it has one. Its freeze goes on: an enemy that no longer meets the player while it stands frozen, as one that has hidden, gives up the solid it stood as.

#### `while_frozen(self)`

Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise.

#### `end_freeze(self)`

Ends its being frozen at once, as the freeze's time running out does. Nothing for an enemy that is not frozen.

#### `freeze_holds(self)`

Whether a freeze holds the enemy's body: it is frozen with time of its freeze left. While it does the enemy blocks and is carried on, and touches no one; once the time has run out it stands still until the freeze ends on its next turn, but is no block and touches again.

**Gives** boolean.

#### `let_go_of_frozen_body(self)`

Lets go of the solid a freeze gave the enemy's body: its own solid goes back to how it is when not frozen.

#### `end_status(self)`

Ends the enemy's status.

#### `timelines(self)`

Its timelines, by name.

**Gives** something of the game's own, to keep and to give back.

#### `playing(self)`

The name of the timeline it is showing; empty for none.

**Gives** text.

#### `holds_timeline(self)`

Whether its timeline is held where it is rather than moving on each update. An enemy sets this for as long as something keeps it from acting.

**Gives** boolean.

#### `end_timeline_step(self)`

Ends the step of its timeline it is on, whatever time the step had left (end step): what it shows stays, and its timeline's next update is the first of what follows.

#### `animation_is_over(self)`

Whether the timeline it is showing, one that does not loop, has played through.

**Gives** boolean.

#### `play(self, name, restart)`

Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `restart` | boolean | Whether it begins again where it is the one showing already; it goes on when not given. |

#### `play_after_step(self, name)`

Shows the timeline named `name` from its start once the step showing has had its time: the picture showing stays out its updates, none of the cues left of the timeline it leaves come, and the new timeline's first cues come as its first step begins. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |

#### `play_after_holding(self, name, updates)`

Shows the timeline named `name` from its start once the picture showing has been held `updates` more updates, whatever time its step had left: none of the cues left of the timeline it leaves come. It is the timeline playing from now.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The timeline, by its name among the definition's `timelines`. |
| `updates` | whole number | How many more updates the picture showing is held, at least 1. |

#### `mark_timeline(self)`

The place its timeline has reached, to pick it up from again later. Asked while a cue is being acted on, that is just past that cue, with the rest of the step still to come; asked at any other time, it is the start of the step that follows the one showing.

**Gives** something of the game's own, to keep and to give back: the place, to be given back to resume the timeline from.

#### `resume_timeline(self, mark)`

Picks its timeline up again from a place marked earlier.

| Given | Written as | What it is |
| --- | --- | --- |
| `mark` | something of the game's own, to keep and to give back | The place, as mark timeline gave it. |

#### `picture_of(self, step)`

The picture shown for a step of its timeline. The engine's enemy shows the step's own; an enemy whose pictures depend on something more, such as what state its body is in, says which here.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | something of the game's own, to keep and to give back | The step about to be shown. |

**Gives** text: the picture's file; empty to show nothing.

#### `show_step(self, step)`

Shows a step of its timeline on its own visual: the picture it shows for the step, where the step puts its picture. A timeline that places its own pictures is shown where it places them.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | something of the game's own, to keep and to give back | The step to show, of its own timeline or of the copy played for the look alone. |

#### `on_cue(self, cue)`

Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that. For an enemy whose colliders have poses (pose colliders) it acts on a fourth: "pose:" and a pose's name puts them in that pose. And two let a timeline react: "branch:" with a condition and a timeline goes to that timeline where the condition holds, and "interrupt:" with the same breaks off for it and comes back (condition holds, interrupt).

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, as the timeline's step writes it. |

#### `takes_any_cue(self)`

Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as a mod's enemy's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.

**Gives** boolean.

#### `condition_holds(self, condition)`

Whether a condition one of its timelines names holds now: asked as the timeline reaches a "branch:" or an "interrupt:" cue, by the condition's name, as a cue is answered by its name. The timeline's data says what is shown and asked; the enemy's code says what is so. The engine's enemy knows no condition: one it is asked is an error.

| Given | Written as | What it is |
| --- | --- | --- |
| `condition` | text | The condition's name, as the timeline's cue has it. |

**Gives** boolean: true where it holds now.

#### `interrupt(self, timeline)`

Breaks its timeline off for `timeline` and comes back: the place it has reached is kept (mark timeline), the other plays from its start, and when that has played to its end the first goes on from the place kept. Something else played meanwhile leaves the place kept, to be come back to by resume interrupted. Breaking off again before coming back keeps only the later place.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name of the timeline to play in between. |

#### `has_interrupted(self)`

Whether it has broken a timeline off that it has yet to come back to.

**Gives** boolean.

#### `resume_interrupted(self)`

Goes on with the timeline it broke off, from the place kept.

#### `after_timeline(self)`

Called in each of its turns once its timeline has moved on, or would have: what of the enemy goes by where its timeline has left it takes its place here, as a part that is an enemy of its own and follows this one, taking its turn after this one's.

#### `step_animation(self)`

Moves its timeline on by one update, acts on the cues reached, going straight on into a timeline a cue starts, and shows the picture of the step the update fell in. Nothing while its timeline is held.

#### `new_hold(self, hold)`

Keeps `hold` as a hold of this enemy's on the player: it is let go, if it holds, as the enemy dies, is frozen or leaves its room, so that the enemy does not have to remember to. Returns the hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which has not begun. |

**Gives** something of the game's own, to keep and to give back: the same hold, kept.

#### `new_tether(self, tether)`

Keeps `tether` as a tether of this enemy's on the player: it is ended, if it ties, as the enemy dies, is frozen or leaves its room, and by a hit that lands on the enemy of a kind the tether says severs it. Returns the tether.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which ties no one yet. |

**Gives** something of the game's own, to keep and to give back: the same tether, kept.

#### `let_go_of_all(self)`

Lets go of every hold it has on the player, and ends every tether.

#### `player_is_safe_from_being_taken(self)`

Whether the player is safe from being taken by it now. A player still safe from their last hurt is, unless their body is itself an attack, and that meeting ends their safety. What takes hold of the player on touching them asks this once, in place of testing it itself.

**Gives** boolean: true while it may not take hold of them.

#### `touch_player(self)`

Lets the enemy touch the player if a part of it overlaps the player's body. A player whose body is itself an attack is kept safe from no enemy by an earlier hurt: as an enemy takes its turn to touch, whatever safety a hurt left the player ends, whether or not the two then meet; where the game's rules say so, one that shows no picture leaves it (unseen enemy leaves safety). Where their safety outlasts the attack (safety outlasts attack) it is kept, and the touch is looked for all the same, so that the attack strikes. A player still safe from a hurt, whose body is no attack, is not touched at all: the touch is not looked for, and nothing the enemy does on touching them happens.

#### `own_size(self)`

The collider that is the enemy's own size: the one it moves through the room by, whatever shape its pose gives what can be hit of it; failing one, as for an enemy that never meets terrain, the solid it stands in the way by; failing that, its first hurtbox; failing any, its first hitbox. Null where it has none of the four.

**Gives** text, the name of the part or nil.

#### `body_half_width(self)`

Half the width of the enemy's own size (own size); nothing where it has none.

**Gives** whole number.

#### `own_rect(self)`

The enemy's own size where it stands, in room pixels (own size); null where it has none. What measures itself against the enemy and not against what its pose gives of it to be hit, as a game's grappling line may, asks this.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `is_safe_from_hits(self)`

Whether no hit can land on it for the moment, as for the updates a hit whose reaction says so leaves it so.

**Gives** boolean.

#### `part_touching_player(self)`

The part of the enemy that overlaps the player's body, if one does: a hitbox, or failing any hitboxes a hurtbox.

**Gives** text, the name of the part or nil: the part; none while they do not touch.

#### `player_rests_against_it(self)`

Whether the player is standing on the enemy's solid or pressed against it.

**Gives** boolean: true while they stand on it or press against it.

#### `touches_without_damage(self)`

Whether the enemy's touch is a hit on the player though it does no damage: it takes no energy, and leaves them safe for a while and knocked back as any hit does. An enemy with no contact damage otherwise does nothing by touching.

**Gives** boolean.

#### `on_touching_player(self, part)`

Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The collider of the enemy's that touches the player, by its name. |

#### `strike_player(self, damage)`

Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | The energy it takes before the player's suits lessen it, a whole number from 0 up. |

**Gives** boolean: whether it hurt the player: false where they were safe from hits, or struck the enemy instead.

#### `strike_player_from(self, damage, from_x, from_y)`

Strikes the player as strike player does, from `from`: they are knocked away from that place, as from a part of the enemy that stands apart from it, as the cartridge's enemies of many parts are each an enemy.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | The energy it takes before the player's suits lessen it, a whole number from 0 up. |
| `from_x` | number | Where in the room the strike comes from. Across. |
| `from_y` | number | Where in the room the strike comes from. Down. |

**Gives** boolean: whether it hurt the player: false where they were safe from hits, or struck the enemy instead.

#### `on_touched_player(self)`

Called when the enemy's touch has hurt the player.

#### `shot(self, name)`

The shot of the given name from its data file.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The shot, by its name among the definition's `shots`. |

**Gives** something of the game's own, to keep and to give back: the shot, ready to be launched; a name its data has none of is an error.

#### `fire(self, shot, at_x, at_y, velocity_x, velocity_y, keeps_part_pixel)`

Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, which keeps a shot's path the same wherever the enemy stands within its pixel; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, for a kind that asks it.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room it is launched from. Across. |
| `at_y` | number | Where in the room it is launched from. Down. |
| `velocity_x` | number | Its speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Its speed across and down, in pixels an update. Down. |
| `keeps_part_pixel` | boolean | Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given. |

**Gives** shot: the shot launched. One the room had no place for is in no room: it has ended.

#### `fire_at(self, shot, at_x, at_y, target_x, target_y, speed)`

Launches one of its shots from `at` straight toward `target` at `speed`.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room it is launched from. Across. |
| `at_y` | number | Where in the room it is launched from. Down. |
| `target_x` | number | Where in the room it is aimed. Across. |
| `target_y` | number | Where in the room it is aimed. Down. |
| `speed` | number | How fast it flies, in pixels an update. |

**Gives** shot: the shot launched.

#### `fire_volley(self, shot, at_x, at_y, speed, headings)`

Launches a volley of one of its shots from `at`, one along each of `headings` in the order given, each at `speed`. Returns the shots launched, in that order.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room they are launched from. Across. |
| `at_y` | number | Where in the room they are launched from. Down. |
| `speed` | number | How fast each flies, in pixels an update. |
| `headings` | something of the game's own, to keep and to give back | The way each flies, in the order they are launched. |

**Gives** table, a list of shot: the shots launched, in that order.

#### `fire_fan(self, shot, at_x, at_y, speed, middle, count, between)`

Launches a fan of `count` of one of its shots from `at`, spread evenly about `middle` with `between` of a turn from each to the next (per turn to a whole turn), from the one furthest back round to the one furthest on.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room they are launched from. Across. |
| `at_y` | number | Where in the room they are launched from. Down. |
| `speed` | number | How fast each flies, in pixels an update. |
| `middle` | something of the game's own, to keep and to give back | The way the middle of the fan points. |
| `count` | whole number | How many shots. |
| `between` | whole number | The angle between one and the next, in steps of a turn of 65536. |

**Gives** table, a list of shot: the shots launched, from one edge of the fan to the other.

#### `fire_ring(self, shot, at_x, at_y, speed, count, from)`

Launches a ring of `count` of one of its shots from `at`, evenly all the way round, the first along `from`.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot, by its name among the definition's `shots`. |
| `at_x` | number | Where in the room they are launched from. Across. |
| `at_y` | number | Where in the room they are launched from. Down. |
| `speed` | number | How fast each flies, in pixels an update. |
| `count` | whole number | How many shots. |
| `from` | something of the game's own, to keep and to give back | The way the first flies; straight right where none is given. |

**Gives** table, a list of shot: the shots launched, in turn round the ring.

#### `data_file(self)`

The data file its values are read from (values).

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

The condition it is in its room by, asked as the room is set up; none for an enemy that is always there.

**Gives** something of the game's own, to keep and to give back or nil.

#### `starts_facing(self)`

The way it faces when its room is set up.

**Gives** one of "left", "right".

#### `always_active(self)`

Whether it goes on behaving however far from the view it is.

**Gives** boolean.

#### `respawns_when_killed(self)`

Whether another just like it takes its place after it is killed: once what it left behind, its death effect and its drop, has gone, and a pause after that. Such an enemy is never recorded as gone. Turned off while it lives, none takes its place.

**Gives** boolean.

#### `hurt_flash_updates(self)`

How many updates it flashes for after being hurt.

**Gives** whole number.

#### `stunned_while_hurt(self)`

Whether it stops behaving while it flashes from being hurt.

**Gives** boolean.

#### `hurt_spares_the_turn_it_lands_on(self)`

Whether a hurt that stuns it leaves it the rest of the turn the hit lands on, holding it from the turn after: for a kind that tries the player's shots itself, as the first thing it does, and goes on with its turn once one has hurt it. The hurt ends when it would have. No enemy does unless its kind says so.

**Gives** boolean.

#### `position(self)`

Where it is, exactly.

**Gives** x: number, y: number.

#### `velocity(self)`

Its speed.

**Gives** x: number, y: number.

#### `facing(self)`

The way it faces.

**Gives** one of "left", "right".

#### `room(self)`

The room it is in.

**Gives** room.

#### `id(self)`

Its id: 32 bits, the same in every game played with the same mods, so that one game can name it to another. The low 16 bits are the thing placed in the world it is, or was made from in play; the high 16 which thing made from that it is, 0 for the placed thing itself. -1 while it is in no room, or one of no world.

**Gives** whole number.

#### `health(self)`

Its health.

**Gives** something of the game's own, to keep and to give back.

#### `status(self)`

The status it is in, by name; empty for none.

**Gives** text.

#### `status_left(self)`

The updates left of the status it is in; over when it is in none.

**Gives** whole number of updates left.

#### `is_frozen(self)`

Whether it is frozen.

**Gives** boolean.

#### `status_updates_left(self)`

How many more updates the enemy's status lasts; none when it is in no status.

**Gives** whole number.

#### `is_dead(self)`

Whether it has been destroyed.

**Gives** boolean.

#### `is_asleep(self)`

Whether it is asleep: it neither behaves, nor can be hit, nor hurts on contact, until it is woken.

**Gives** boolean.

#### `sleep(self)`

Puts the enemy to sleep, as a boss is before its fight begins.

#### `wake(self)`

Wakes the enemy.

#### `updates(self)`

How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.

**Gives** whole number.

#### `was_just_hurt(self)`

Whether it was hurt in this update.

**Gives** boolean.

#### `is_flashing(self)`

Whether it is flashing from being hurt.

**Gives** boolean.

#### `is_hurt(self)`

Whether it is hurt: from a hit that hurt it until its hurt ends, a little before its flash may (the hurt that holds its behaviour off where its data says it is stunned so). An enemy whose answer to a hit depends on whether it is hurt already asks this.

**Gives** boolean.

#### `hurt_flash_left(self)`

How many updates of its hurt's flash are left, none when it is not flashing: for an enemy that shows its hurt its own way and times that by the flash. Asked once its turn is over, it is what the turn left.

**Gives** whole number.

#### `body(self)`

The collider it moves through terrain with, if it has one.

**Gives** text, the name of the part or nil.

#### `solid(self)`

The collider that blocks and carries the player, if its scene gives it one.

**Gives** text, the name of the part or nil.

#### `visual(self)`

What shows it, if its scene gives it a visual.

**Gives** something of the game's own, to keep and to give back or nil.

#### `target(self)`

Where the player is: what most enemies aim at and move toward.

**Gives** x: number, y: number.

#### `is_within_turn_reach(self)`

Whether its place is inside the room's turn window now: the view widened as the game's definition says, and to either side by its own half-width, whatever else has it take turns (being always active, being frozen).

**Gives** boolean.

#### `toward_player(self)`

The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel.

**Gives** one of "left", "right".

#### `random(self)`

The gameplay random generator.

**Gives** something of the game's own, to keep and to give back.

#### `try_values(self, content)`

Reads its values as it does when it enters a room, in no room, for what is wrong in them: what an editor asks of an enemy's data before it lets the enemy be placed.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The files they are read from. |

#### `read_definition(self, content)`

Reads its values from its data file, as `content` gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The game's content, the mods played with laid over it. |

#### `enter_room(self, room)`

Takes its place in a room: it reads its data, takes its full health and shows its first picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room it enters, which it is a child of already. |

#### `glow_faintly(self)`

Gives each of its visuals the faint glow (add faint to): as it enters the room, for one that glows faintly, or when it comes to, for one that glows faintly only once it is seen.

#### `glows_faintly(self)`

Whether its visuals glow faintly all over, but for what glows of them already (add faint to), so it can be made out in the dark: every enemy's but what is the room's rock, as a carved block that wakes or a boss grown into the wall is, and one that glows only once it is seen, which calls glow faintly itself then.

**Gives** boolean.

#### `visuals(self)`

The enemy's visuals: those that are its children, and those of a group of its scene that draws its children as one picture (Godot's canvas group). An enemy of several visuals that is to be seen through as a whole stands them in such a group and sets the group's opacity, so that where one visual lies over another the one beneath does not show through.

**Gives** something of the game's own, to keep and to give back.

#### `standing(self)`

Where it stands against the player and the rest of what stands in the room: as its data says as it enters, and as it sets for itself after, where its standing changes in play.

**Gives** one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost".

#### `in_front_of_tiles(self)`

Whether its pictures lie in front of every tile of the room, the ones in front of the room's things too, as its data says ("in_front_of_tiles"). It is then drawn there, over the player as well, whatever its standing: the room draws in one order, and a thing in front of the tiles the player passes behind is in front of the player.

**Gives** boolean.

#### `show_depth(self)`

Draws it at the depth its standing gives it, or in front of the whole room where it is in front of the tiles.

#### `look(self)`

The look it is drawn in where it is placed, for an enemy whose pictures come in one look for some rooms and another for others: the word its timelines' pictures are named with in place of look placeholder, as they are read. Empty for an enemy every room draws alike.

**Gives** text.

#### `read_values(self, content)`

Takes from its values, once they are read, what it keeps of them in forms of its own. A kind that keeps more of its own values takes them here too, after its base.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The game's content, which the files its values name are read from. |

#### `on_enter_room(self)`

Called once as the enemy enters its room, after its values are loaded.

#### `count_while_held_still(self)`

Counts on, for an update the enemies are held still through, the one thing of an enemy that does not stand still then: the time it cannot be hit for. The room asks it of each enemy whose turn it would have been. The time counts on only while the settling of hits reaches the enemy (unhittable time runs).

#### `while_held_still(self)`

Called on an update the enemies are held still through, when the enemy's turn would have come: for what of it, besides the time it cannot be hit for, does not stand still then, as a time of that kind one of its parts keeps for itself.

#### `unhittable_time_runs(self)`

Whether the time the enemy cannot be hit for counts on this turn. What it is a time of is the settling of hits, which passes an enemy by while nothing of the player's can reach it: so it runs while the player's side can hit the enemy at all (is hit by). An enemy of several parts whose time is one part's says when that part is in reach, as one whose head is away while the rest of it still takes shots.

**Gives** boolean.

#### `animate_out_of_turn(self)`

Plays one update of the timeline it shows, for the look alone, on an update it takes no turn but is in sight, as on a display wider than the camera's view, where it would otherwise stand pinned in one picture. Its own timeline stays where it stood and the copy's cues never come, so nothing of play changes; it shows its own timeline again as it next takes a turn. One frozen, asleep, dead or holding its timeline is shown as it is.

#### `copy_of_rest(self)`

A copy of its rest from the start, for the look alone.

**Gives** something of the game's own, to keep and to give back or nil: what plays its rest; none for an enemy with no rest.

#### `take_turn(self)`

Plays one update, its turn: its timers move on; its hits are settled, the player's shots tried against it and then its touch against the player, where it stood before moving; it behaves, unless a status or a hurt stops it; and its timeline moves on, unless it is frozen.

#### `acts_with_objects(self)`

Whether it takes its whole turn with the room's objects, after the player and the projectiles and once the room's objects have had theirs, wherever the view is, in place of a turn in the enemies' pass: a kind that takes hits and acts as an enemy does but belongs to the room's fittings. The player's shots meet it as they move, as they meet the room's objects, since it may lie within one that stops them; one still standing on it is tried against it in that turn, and it touches the player there. No enemy does unless its kind says so.

**Gives** boolean.

#### `shots_take_places(self)`

Whether what it launches takes the room's places for what enemies launch and leave, and is not launched with none free.

**Gives** boolean.

#### `behave(self)`

This enemy's own behaviour for one update.

#### `while_hurt(self)`

Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise.

#### `condition_and_timeline(self, cue, kind)`

The condition and the timeline a cue of `kind` names, a colon between them.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The whole cue. |
| `kind` | text | What the cue begins with, as "branch". |

**Gives** condition: text, timeline: text: the condition's name, and the timeline's.

#### `pose_colliders(self)`

Where its colliders are in each pose it takes, by the pose's name; none for an enemy whose colliders stay as its scene has them. A kind with poses sets it as it reads its values, and a "pose:" cue of its timeline then takes one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `pose_name(self)`

The pose its colliders are in, by name; empty before its first, and for an enemy with none.

**Gives** text.

#### `on_pose_taken(self, pose)`

Called once a "pose:" cue has put its colliders in the pose `pose`: for what else of the enemy goes by its pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | The pose's name among those its data gives. |

#### `sound(self, sound, priority)`

Asks for a sound, with a priority for a name that does not say its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `sound` | text | The sound, by its name: its file is `sounds/`, the name, and `.ogg`. |
| `priority` | one of "when_idle", "low", "normal", "high", "essential" | How readily it gives way where many of the game's own sounds wait; normal when not given. |

#### `look_facts(self)`

It as a look is told of it: its body and the colours of the pictures it shows, as they are now.

**Gives** table, a Thing.

#### `show_position(self)`

Puts its node where it is, so that it is drawn there.

#### `shake_for(self, shows)`

Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows` | whole number | For how many updates, sixty to a second. |

#### `hold_off(self, turns, timeline_turns)`

Holds the enemy off what it does of its own, from outside, for its next `turns` turns: it takes them, its hits are settled and its count moves on, but it does not behave; and for the first `timeline_turns` of them its timeline stands as well. A game whose player can stop an enemy short without hurting it, as with a line whose end catches hold of it, asks it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `turns` | whole number | How many of its turns it does not behave on, from its next; 0 lets it go. |
| `timeline_turns` | whole number | How many of those, from the first, its timeline stands through; no more than `turns`. |

#### `is_knocked_back(self)`

Whether a blow is still pushing it back.

**Gives** boolean.

#### `while_held_off(self)`

Called on a turn the enemy is held off from outside (hold off), in place of its behaviour: for what of it is a thing of its own and goes on meanwhile. The engine's enemy does nothing.

#### `touching(self, role, player_left, player_top, player_width, player_height)`

The first of its enabled colliders of `role` that overlaps `player`; whether it has any enabled.

| Given | Written as | What it is |
| --- | --- | --- |
| `role` | one of "body", "hurtbox", "hitbox", "solid" | The part colliders play that are tried. |
| `player_left` | whole number | The player's body, in room pixels. |
| `player_top` | whole number | The player's body, in room pixels. |
| `player_width` | whole number | The player's body, in room pixels. |
| `player_height` | whole number | The player's body, in room pixels. |

**Gives** part: text, the name of the part, has_any: boolean: the collider that overlaps the player, null for none; and whether it has any enabled collider of that role, whether or not one overlaps the player.

#### `require_body(self)`

The enemy's body collider, which moving needs.

**Gives** text, the name of the part: the collider; an enemy with none is an error.
