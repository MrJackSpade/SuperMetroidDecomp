# What the game offers mods' code: player_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## player_state

One of the things the player can be doing. The engine provides the standard ones; a game adds its own.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### player_state: what you can call

#### `self:name()`

What the state is called, for a check, a mod or a log to read: its class's name, unless it says another.

**Gives** text.

#### `self:enter(owner)`

The player has come into the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |

#### `self:exit(owner)`

The player is leaving the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |

#### `self:aim_held_in_air()`

The aim of the stance held in the air as this update began, which a landing out of this state takes: what the input asked of the stance on the update the player lands is not taken, as the cartridge lands its pose from the one held. Null for a state with no such stance.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `self:may_land_still(owner)`

Whether a landing out of this state is one that may hold `owner` still (landing holds still): a spin's, or one aiming level.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who has come down. |

**Gives** boolean: whether it is so.

#### `self:can_attack()`

Whether the player can use weapons in this state.

**Gives** boolean.

#### `self:launches_shots()`

Whether a shot the player's weapons would launch in this state leaves at all. Where it does not, the weapons run all the same: a held attack counts its charge, the wait between shots counts down, and only the shot is refused, at no cost. Every state launches unless it says otherwise.

**Gives** boolean.

#### `self:in_control()`

Whether the player is in control of themselves in this state.

**Gives** boolean.

#### `self:lets_pause()`

Whether the pause may be asked for while the player is in this state. It may be in a state they are not in control in, as while a hit throws them back; a state in which play is in other hands says it may not.

**Gives** boolean.

#### `self:view_follows_slowly(owner)`

How the view follows the player slowly in this state, when it does: by so many pixels an update toward keeping them within a part of the view, with the speeds of its ordinary following left as they were. Null for a state the view follows in the ordinary way, as nearly all are.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player the view follows. |

**Gives** something of the game's own, to keep and to give back or nil: how slowly; null for the ordinary way.

#### `self:reads_both_across(owner)`

How this state reads left and right held together (intent), where the game reads them as one way at all (both across read as one way): 1 as rightward, -1 as leftward, 0 as neither. A state reads them as neither unless it says otherwise; most of those the player moves in read them as one way, the way ahead or the way behind, and so go on or turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player holding both, whose facing says which way is ahead (forward). |

**Gives** whole number: 1 for rightward, -1 for leftward, 0 for neither.

#### `self:passes_over_behind(owner)`

Whether this state passes over the way behind the player held by itself (intent): the player then steers neither way. No state does unless it says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player holding the way behind them. |

**Gives** boolean: whether it is so.

#### `self:forward(owner)`

The way the player faces, as a way across: 1 rightward, -1 leftward.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player whose facing is read. |

**Gives** whole number: 1 for rightward, -1 for leftward.

#### `self:asks_to_turn_in_air(owner)`

Whether the input asks a player in the air to turn: it steers against the way they face. A state asks it before it reads the aim from what is held, so the turn is made with the aim the player had.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the air whose input is asked. |

**Gives** boolean: whether it is so.

#### `self:move_down_turning(owner)`

The turn's move up and down, which a crouched turn made aiming does too (turning state): gravity acts on the player's speed, and a floor or ceiling stops the move but leaves the speed as gravity left it. A player adrift is held as one on the ground is: pressed down, gravity left out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The turning player. |

#### `self:cut_short(owner)`

Ends a rise at its top, the update after gravity has slowed it past rest, and cuts a rising jump short once the jump action is no longer held: to the cut speed, or, where that is none, to a fall from rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The jumping player; one not rising is left alone. |

#### `self:set_down(owner, falls_plain?)`

The move of a player whose knockback has ended: they are pressed down once more as one on the ground is, and stand if that met ground, or fall. A game's state that holds the player in a knockback's pose ends so too as it lets them go.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player set down. |
| `falls_plain` | boolean; may be left out | Whether a fall begins in the plain stance, whatever is held (falling state). |

**Gives** player_state: standing, or falling where no ground was met.

#### `self:enters_in(owner)`

The form the player is in for this state, taken as the state is entered; null for a state that takes them in the form they have. The player fits the form before anything of the state is entered (fit form): where it fits they are put where the fitting leaves them and the state is entered; where it does not they stay in the state they were in, and nothing of this one happens; and where the fitting answers with another form they are put in the state that goes with that form instead. A state may ask for its form unfitted (unfitted): the player takes it where they are, whatever is around them.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player about to enter it, still in the form they had. |

**Gives** something of the game's own, to keep and to give back or nil: the form; null for the one they have.

#### `self:in_anothers_hands()`

Whether the player is in another's hands in this state: held, at a station or dying. A move of their own that takes them out of control, as a knockback does, is not that. What a game runs only while the player plays, as a countdown, reads it.

**Gives** boolean.

#### `self:moved_from_outside()`

Whether what the room's blocks and what carries the player gave them to move by on this update moves them in this state where its own move took none of it. It does unless the state says not: one whose player has no movement of their own at all, and stays exactly where they are whatever is under or around them.

**Gives** boolean.

#### `self:harmed_by_liquid()`

Whether the liquid the player's feet are in harms them in this state. It does unless the state says not: one that holds them as they are, with nothing of theirs playing, may say not, where liquid acts on the player only as their own pictures move on.

**Gives** boolean.

#### `self:holds_ongoing_damage()`

Whether the ongoing damage that reaches the player in this state is held, not taken: it gathers, and the first update in a state that does not hold it takes all of it at once. None of the engine's states holds it; a game's may, as one that carries the player on a ride does, while the room's heat goes on adding to it.

**Gives** boolean.

#### `self:trigger_reach(owner)`

What of the player the room's triggers are tried against after this state has moved: their body, unless the state says otherwise; nothing for a state in which the player meets no trigger.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, where the update's movement has left them. |

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil: a rectangle in room pixels; null to meet no trigger.

#### `self:meets_exits()`

Whether the player enters a room's exit by coming to overlap it in this state. One that does not is taken through an exit only by whoever moves them (enter exit).

**Gives** boolean.

#### `self:touches_what_lies_in_blocks()`

Whether the player touches what lies in a block, as an item does, by moving into it in this state. One that is placed where it puts them, moving through no block, touches nothing that lies in one, however their body lies over it.

**Gives** boolean.

#### `self:stops()`

What of the room waits while the player is in this state: nothing, unless the state says otherwise, as one in which time stands still for everything but the player does. Play asks as each update begins.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `self:stops_as_it_is_asked()`

What of the room waits from the moment the input asks for this state, on the update that asks and before the state is entered: nothing, unless the state says otherwise. What was played before the player was asked on that update has been played; what comes after, the player's shots and the enemies first, waits. For a state whose hold on time begins as it is asked for and not an update later.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `self:holds_opening_as_it_gives_way()`

Whether the room's opening still waits on the update this state gives way as it begins (as update begins): the liquid's move and what else opens the room's update. False unless the state says so, and the update is then played whole. For a state whose hold on the room is let go where the player's input is read, which the room's opening comes before.

**Gives** boolean.

#### `self:as_update_begins(owner)`

What the state does as an update of play begins, before anything of the update is decided: whether a pause that was asked for comes, what the update holds still. It returns the state the player is in for the update: null to stay in this one, or another, in which the whole update is then played. For a state that holds the room still for a count of its own and gives way on the update its count ends, which is then played whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, whose input for the update is not read yet. |

**Gives** player_state or nil: the state; null for none.

#### `self:holds_off_interruptions()`

Whether an interruption has to wait while the player is in this state: it stays waiting, growing older, until a state that does not hold it off has moved.

**Gives** boolean.

#### `self:waits_out(owner, from)`

Whether this state, waiting to interrupt the player who has just moved as `from`, waits out what they are doing there for another update: it stays waiting, as one held off does (holds off interruptions), once it still interrupts (still interrupts). A game's interruption that is taken only once what the player is doing is over says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player it would interrupt, still in the state they have just moved as. |
| `from` | player_state | The state the player has just moved as. |

**Gives** boolean: whether it is so.

#### `self:still_interrupts(owner, waited, asked?)`

Asked of a state about to interrupt the player after it has waited `waited` updates for states that held it off: whether it still does. A state whose time was running while it waited shortens itself here, and one that gives way to the player's input turns itself down by what that input asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player it would interrupt, still in the state they have just moved as. |
| `waited` | whole number | How many updates it has waited. |
| `asked` | player_state; may be left out | What this update's input asked of the state the player moved as: another state, that state itself to carry on in it, or null when it asked for nothing. |

**Gives** boolean: whether it is so.

#### `self:moves_on_while_dying()`

Whether the state's movement goes on moving the player once they have begun to die, for as long as the game playing the death lets it (dying state): a movement that is not their pose's own, which their dying does not take from them. The state is then kept beneath the dying one, not left, and only its move is played. It does not, unless the state says otherwise.

**Gives** boolean.

#### `self:moves_before_enemies()`

Whether the state moves the player in the first part of the update, before the room's enemies act, and not in the second: its move is then played as the first part begins, once the game's player has done what it does before its state and before the weapons, with this update's input, and what it answers takes effect where any move's answer does, in the second part. A state the player is put in later in an update than that does not move them on that update. It does not, unless the state says otherwise.

**Gives** boolean.

#### `self:gives_way_before_moving(owner, asked)`

Whether the state gives way to `asked`, the other state this update's input asks for, before the update's movement: the player is then in that state from the first part of the update, before the room's enemies act, and moves as it. It does not, unless the state says otherwise: a state asked to give way is otherwise left once it has moved the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, not yet moved. |
| `asked` | player_state | The state the input asks for; never this one. |

**Gives** boolean: whether it is so.

#### `self:takes_player_unmoved()`

Whether, on the update the input asks for this state, the player is taken as they stand: the state they are in does not move them on that update, and this one is entered as the update ends as any state asked for is. It is not so unless the state says otherwise: a state asked for is entered once the player has moved as the state they are in.

**Gives** boolean.

#### `self:holds_still()`

Whether the player is held still in this state, by whatever holds them: a throw carrying them moves them no further, though its time runs on (count held).

**Gives** boolean.

#### `self:waits_when_it_does_not_fit()`

Whether the state, asked for from outside (interrupt) and not entered because the form it is entered in did not fit, goes on waiting to interrupt: it is tried again each time the player has next moved, asked each time whether it still interrupts (still interrupts), until it is entered, says it interrupts no longer, or another interruption takes its place. It does not, unless the state says otherwise; one that does is entered only from outside.

**Gives** boolean.

#### `self:asked(owner)`

What the player's input asks of this state, decided before the player moves: another state to change to once this update's movement is done; this state, to carry on in it; or null when the input asks for nothing, which leaves the state to do what it does unasked. A state the player does not control carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, whose input for this update is read and who has not moved. |

**Gives** player_state or nil: the state; null for none.

#### `self:move(owner)`

Moves the player for one update as this state. Returns the state the movement itself brings about, a landing or a floor walked off, which outranks what the input asked for; this state itself where what the movement met leaves the player as they are, as a ceiling met in the air does; or null when it brings about none.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is moved. |

**Gives** player_state or nil: the state; null for none.

#### `self:ended(owner)`

The state that follows this one because its own time is up, whatever was met or asked for; null while it lasts. Called after the player has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, moved and settled. |

**Gives** player_state or nil: the state; null for none.

#### `self:carried_on(owner)`

Called when the input asked the state to carry on and nothing else changed it, after the player has moved: what of the input's asking takes effect within the state, as a change of stance does. Returns the state the player goes on into where that takes them out of this one, as a form the stance asks for that the fitting answers with another puts them in that form's state; null to stay.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, moved and settled. |

**Gives** player_state or nil: the state; null for none.

#### `self:end_gives_way_to(asked)`

Whether this state's own end gives way to `asked`, another state the input asked for on the update it ends. A state's end outranks the input unless the state says otherwise here.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | player_state | The state the input asked for; never this one. |

**Gives** boolean: whether it is so.

#### `self:unasked(owner)`

What the state does on an update whose input asked for nothing, when nothing else changed it: the state to change to, or null to carry on. Called after the player has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, moved and settled. |

**Gives** player_state or nil: the state; null for none.

#### `self:on_thrown(owner)`

Called as a throw takes the player in this state (throw): what the state kept of its own movement that a throw ends, it lets go of here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is thrown. |

#### `self:moves_when_thrown()`

The name of the move values a throw carries the player by while they are in this state; null for those the throw began with. A state the player comes to in the middle of a throw, with a pace across of its own, names it here.

**Gives** text or nil.

#### `self:while_moved_in_its_place(owner)`

Passes an update of the state while a throw, or what else of a game's, moves the player in its place (moved instead by): a state that lasts a length of time of its own goes on counting it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player something else moves on this update, or holds still. |

#### `self:on_throw_over(owner)`

Called as a throw that moved the player in this state runs out, leaving them falling from rest (fall from rest) in it: a state that goes by whether the player is in the air takes the fall up here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player the throw has let go. |

#### `self:move_instead(owner, instead)`

Has `instead` move the player in this state's place, the state's own time going on.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is moved. |
| `instead` | something of the game's own, to keep and to give back | What of the game's has the moving of them. |

**Gives** player_state or nil: what that movement brings about, as move answers.

#### `self:held_in_its_place(owner)`

Holds the player where they are in this state's place, the state's own time going on (holds own movement).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is held. |

**Gives** player_state or nil: null always: no movement was made to bring anything about.

#### `self:step(owner)`

Plays one update in the order every state keeps.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state. |

**Gives** something of the game's own, to keep and to give back: the state they are in as the update ends: this one, or the one that follows.

### player_state: what your code may give

#### `name(self)`

What the state is called, for a check, a mod or a log to read: its class's name, unless it says another.

**Gives** text.

#### `enter(self, owner)`

The player has come into the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |

#### `exit(self, owner)`

The player is leaving the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player. |

#### `aim_held_in_air(self)`

The aim of the stance held in the air as this update began, which a landing out of this state takes: what the input asked of the stance on the update the player lands is not taken, as the cartridge lands its pose from the one held. Null for a state with no such stance.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `may_land_still(self, owner)`

Whether a landing out of this state is one that may hold `owner` still (landing holds still): a spin's, or one aiming level.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who has come down. |

**Gives** boolean: whether it is so.

#### `can_attack(self)`

Whether the player can use weapons in this state.

**Gives** boolean.

#### `launches_shots(self)`

Whether a shot the player's weapons would launch in this state leaves at all. Where it does not, the weapons run all the same: a held attack counts its charge, the wait between shots counts down, and only the shot is refused, at no cost. Every state launches unless it says otherwise.

**Gives** boolean.

#### `in_control(self)`

Whether the player is in control of themselves in this state.

**Gives** boolean.

#### `lets_pause(self)`

Whether the pause may be asked for while the player is in this state. It may be in a state they are not in control in, as while a hit throws them back; a state in which play is in other hands says it may not.

**Gives** boolean.

#### `view_follows_slowly(self, owner)`

How the view follows the player slowly in this state, when it does: by so many pixels an update toward keeping them within a part of the view, with the speeds of its ordinary following left as they were. Null for a state the view follows in the ordinary way, as nearly all are.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player the view follows. |

**Gives** something of the game's own, to keep and to give back or nil: how slowly; null for the ordinary way.

#### `reads_both_across(self, owner)`

How this state reads left and right held together (intent), where the game reads them as one way at all (both across read as one way): 1 as rightward, -1 as leftward, 0 as neither. A state reads them as neither unless it says otherwise; most of those the player moves in read them as one way, the way ahead or the way behind, and so go on or turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player holding both, whose facing says which way is ahead (forward). |

**Gives** whole number: 1 for rightward, -1 for leftward, 0 for neither.

#### `passes_over_behind(self, owner)`

Whether this state passes over the way behind the player held by itself (intent): the player then steers neither way. No state does unless it says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player holding the way behind them. |

**Gives** boolean: whether it is so.

#### `forward(self, owner)`

The way the player faces, as a way across: 1 rightward, -1 leftward.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player whose facing is read. |

**Gives** whole number: 1 for rightward, -1 for leftward.

#### `asks_to_turn_in_air(self, owner)`

Whether the input asks a player in the air to turn: it steers against the way they face. A state asks it before it reads the aim from what is held, so the turn is made with the aim the player had.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in the air whose input is asked. |

**Gives** boolean: whether it is so.

#### `move_down_turning(self, owner)`

The turn's move up and down, which a crouched turn made aiming does too (turning state): gravity acts on the player's speed, and a floor or ceiling stops the move but leaves the speed as gravity left it. A player adrift is held as one on the ground is: pressed down, gravity left out of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The turning player. |

#### `cut_short(self, owner)`

Ends a rise at its top, the update after gravity has slowed it past rest, and cuts a rising jump short once the jump action is no longer held: to the cut speed, or, where that is none, to a fall from rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The jumping player; one not rising is left alone. |

#### `set_down(self, owner, falls_plain)`

The move of a player whose knockback has ended: they are pressed down once more as one on the ground is, and stand if that met ground, or fall. A game's state that holds the player in a knockback's pose ends so too as it lets them go.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player set down. |
| `falls_plain` | boolean | Whether a fall begins in the plain stance, whatever is held (falling state). |

**Gives** player_state: standing, or falling where no ground was met.

#### `enters_in(self, owner)`

The form the player is in for this state, taken as the state is entered; null for a state that takes them in the form they have. The player fits the form before anything of the state is entered (fit form): where it fits they are put where the fitting leaves them and the state is entered; where it does not they stay in the state they were in, and nothing of this one happens; and where the fitting answers with another form they are put in the state that goes with that form instead. A state may ask for its form unfitted (unfitted): the player takes it where they are, whatever is around them.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player about to enter it, still in the form they had. |

**Gives** something of the game's own, to keep and to give back or nil: the form; null for the one they have.

#### `in_anothers_hands(self)`

Whether the player is in another's hands in this state: held, at a station or dying. A move of their own that takes them out of control, as a knockback does, is not that. What a game runs only while the player plays, as a countdown, reads it.

**Gives** boolean.

#### `moved_from_outside(self)`

Whether what the room's blocks and what carries the player gave them to move by on this update moves them in this state where its own move took none of it. It does unless the state says not: one whose player has no movement of their own at all, and stays exactly where they are whatever is under or around them.

**Gives** boolean.

#### `harmed_by_liquid(self)`

Whether the liquid the player's feet are in harms them in this state. It does unless the state says not: one that holds them as they are, with nothing of theirs playing, may say not, where liquid acts on the player only as their own pictures move on.

**Gives** boolean.

#### `holds_ongoing_damage(self)`

Whether the ongoing damage that reaches the player in this state is held, not taken: it gathers, and the first update in a state that does not hold it takes all of it at once. None of the engine's states holds it; a game's may, as one that carries the player on a ride does, while the room's heat goes on adding to it.

**Gives** boolean.

#### `trigger_reach(self, owner)`

What of the player the room's triggers are tried against after this state has moved: their body, unless the state says otherwise; nothing for a state in which the player meets no trigger.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, where the update's movement has left them. |

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil: a rectangle in room pixels; null to meet no trigger.

#### `meets_exits(self)`

Whether the player enters a room's exit by coming to overlap it in this state. One that does not is taken through an exit only by whoever moves them (enter exit).

**Gives** boolean.

#### `touches_what_lies_in_blocks(self)`

Whether the player touches what lies in a block, as an item does, by moving into it in this state. One that is placed where it puts them, moving through no block, touches nothing that lies in one, however their body lies over it.

**Gives** boolean.

#### `stops(self)`

What of the room waits while the player is in this state: nothing, unless the state says otherwise, as one in which time stands still for everything but the player does. Play asks as each update begins.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `stops_as_it_is_asked(self)`

What of the room waits from the moment the input asks for this state, on the update that asks and before the state is entered: nothing, unless the state says otherwise. What was played before the player was asked on that update has been played; what comes after, the player's shots and the enemies first, waits. For a state whose hold on time begins as it is asked for and not an update later.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `holds_opening_as_it_gives_way(self)`

Whether the room's opening still waits on the update this state gives way as it begins (as update begins): the liquid's move and what else opens the room's update. False unless the state says so, and the update is then played whole. For a state whose hold on the room is let go where the player's input is read, which the room's opening comes before.

**Gives** boolean.

#### `as_update_begins(self, owner)`

What the state does as an update of play begins, before anything of the update is decided: whether a pause that was asked for comes, what the update holds still. It returns the state the player is in for the update: null to stay in this one, or another, in which the whole update is then played. For a state that holds the room still for a count of its own and gives way on the update its count ends, which is then played whole.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, whose input for the update is not read yet. |

**Gives** player_state or nil: the state; null for none.

#### `holds_off_interruptions(self)`

Whether an interruption has to wait while the player is in this state: it stays waiting, growing older, until a state that does not hold it off has moved.

**Gives** boolean.

#### `waits_out(self, owner, from)`

Whether this state, waiting to interrupt the player who has just moved as `from`, waits out what they are doing there for another update: it stays waiting, as one held off does (holds off interruptions), once it still interrupts (still interrupts). A game's interruption that is taken only once what the player is doing is over says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player it would interrupt, still in the state they have just moved as. |
| `from` | player_state | The state the player has just moved as. |

**Gives** boolean: whether it is so.

#### `still_interrupts(self, owner, waited, asked?)`

Asked of a state about to interrupt the player after it has waited `waited` updates for states that held it off: whether it still does. A state whose time was running while it waited shortens itself here, and one that gives way to the player's input turns itself down by what that input asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player it would interrupt, still in the state they have just moved as. |
| `waited` | whole number | How many updates it has waited. |
| `asked` | player_state; may be left out | What this update's input asked of the state the player moved as: another state, that state itself to carry on in it, or null when it asked for nothing. |

**Gives** boolean: whether it is so.

#### `moves_on_while_dying(self)`

Whether the state's movement goes on moving the player once they have begun to die, for as long as the game playing the death lets it (dying state): a movement that is not their pose's own, which their dying does not take from them. The state is then kept beneath the dying one, not left, and only its move is played. It does not, unless the state says otherwise.

**Gives** boolean.

#### `moves_before_enemies(self)`

Whether the state moves the player in the first part of the update, before the room's enemies act, and not in the second: its move is then played as the first part begins, once the game's player has done what it does before its state and before the weapons, with this update's input, and what it answers takes effect where any move's answer does, in the second part. A state the player is put in later in an update than that does not move them on that update. It does not, unless the state says otherwise.

**Gives** boolean.

#### `gives_way_before_moving(self, owner, asked)`

Whether the state gives way to `asked`, the other state this update's input asks for, before the update's movement: the player is then in that state from the first part of the update, before the room's enemies act, and moves as it. It does not, unless the state says otherwise: a state asked to give way is otherwise left once it has moved the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, not yet moved. |
| `asked` | player_state | The state the input asks for; never this one. |

**Gives** boolean: whether it is so.

#### `takes_player_unmoved(self)`

Whether, on the update the input asks for this state, the player is taken as they stand: the state they are in does not move them on that update, and this one is entered as the update ends as any state asked for is. It is not so unless the state says otherwise: a state asked for is entered once the player has moved as the state they are in.

**Gives** boolean.

#### `holds_still(self)`

Whether the player is held still in this state, by whatever holds them: a throw carrying them moves them no further, though its time runs on (count held).

**Gives** boolean.

#### `waits_when_it_does_not_fit(self)`

Whether the state, asked for from outside (interrupt) and not entered because the form it is entered in did not fit, goes on waiting to interrupt: it is tried again each time the player has next moved, asked each time whether it still interrupts (still interrupts), until it is entered, says it interrupts no longer, or another interruption takes its place. It does not, unless the state says otherwise; one that does is entered only from outside.

**Gives** boolean.

#### `asked(self, owner)`

What the player's input asks of this state, decided before the player moves: another state to change to once this update's movement is done; this state, to carry on in it; or null when the input asks for nothing, which leaves the state to do what it does unasked. A state the player does not control carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player, whose input for this update is read and who has not moved. |

**Gives** player_state or nil: the state; null for none.

#### `move(self, owner)`

Moves the player for one update as this state. Returns the state the movement itself brings about, a landing or a floor walked off, which outranks what the input asked for; this state itself where what the movement met leaves the player as they are, as a ceiling met in the air does; or null when it brings about none.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is moved. |

**Gives** player_state or nil: the state; null for none.

#### `ended(self, owner)`

The state that follows this one because its own time is up, whatever was met or asked for; null while it lasts. Called after the player has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, moved and settled. |

**Gives** player_state or nil: the state; null for none.

#### `carried_on(self, owner)`

Called when the input asked the state to carry on and nothing else changed it, after the player has moved: what of the input's asking takes effect within the state, as a change of stance does. Returns the state the player goes on into where that takes them out of this one, as a form the stance asks for that the fitting answers with another puts them in that form's state; null to stay.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, moved and settled. |

**Gives** player_state or nil: the state; null for none.

#### `end_gives_way_to(self, asked)`

Whether this state's own end gives way to `asked`, another state the input asked for on the update it ends. A state's end outranks the input unless the state says otherwise here.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | player_state | The state the input asked for; never this one. |

**Gives** boolean: whether it is so.

#### `unasked(self, owner)`

What the state does on an update whose input asked for nothing, when nothing else changed it: the state to change to, or null to carry on. Called after the player has moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state, moved and settled. |

**Gives** player_state or nil: the state; null for none.

#### `on_thrown(self, owner)`

Called as a throw takes the player in this state (throw): what the state kept of its own movement that a throw ends, it lets go of here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is thrown. |

#### `moves_when_thrown(self)`

The name of the move values a throw carries the player by while they are in this state; null for those the throw began with. A state the player comes to in the middle of a throw, with a pace across of its own, names it here.

**Gives** text or nil.

#### `while_moved_in_its_place(self, owner)`

Passes an update of the state while a throw, or what else of a game's, moves the player in its place (moved instead by): a state that lasts a length of time of its own goes on counting it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player something else moves on this update, or holds still. |

#### `on_throw_over(self, owner)`

Called as a throw that moved the player in this state runs out, leaving them falling from rest (fall from rest) in it: a state that goes by whether the player is in the air takes the fall up here.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player the throw has let go. |

#### `move_instead(self, owner, instead)`

Has `instead` move the player in this state's place, the state's own time going on.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is moved. |
| `instead` | something of the game's own, to keep and to give back | What of the game's has the moving of them. |

**Gives** player_state or nil: what that movement brings about, as move answers.

#### `held_in_its_place(self, owner)`

Holds the player where they are in this state's place, the state's own time going on (holds own movement).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player who is held. |

**Gives** player_state or nil: null always: no movement was made to bring anything about.

#### `step(self, owner)`

Plays one update in the order every state keeps.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | The player in this state. |

**Gives** something of the game's own, to keep and to give back: the state they are in as the update ends: this one, or the one that follows.
