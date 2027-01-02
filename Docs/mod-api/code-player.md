# What the game offers mods' code: player

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## player

The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### player: what you can call

#### `self:add_body_power(power)`

Gives the player a body power, not yet active.

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | something of the game's own, to keep and to give back | The power, which the game keeps hold of to make it active. |

#### `self:body_power_stops(toucher)`

Whether an active body power saves the player from the touch of `toucher`: the power's hit is delivered to it there and then. An enemy's touch is then the player's attack on the enemy and never the enemy's on the player, whatever the enemy makes of the hit: one the power cannot harm does not harm them either. Anything else that touches them does nothing only when the hit hurt or destroyed it. A hit that hurts or destroys what it lands on ends the safety a hurt left the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `toucher` | something of the game's own, to keep and to give back | What touches the player, struck on its first enabled hurtbox if it has one. |

**Gives** boolean: whether it does.

#### `self:deliver_body_powers()`

Delivers each active body power's hit to whatever the body touches that is no enemy and nothing an enemy has launched. An enemy is struck in its own turn, as its touch is tried against the player (body power stops), and nowhere else: one the player's move has just brought them against is struck on the next update, when its turn comes. The enemies' shots are not struck at all, as none of them lands on a body that is an attack.

#### `self:body_breaks(power, type)`

Whether the hit of `power`, delivered by the body to the terrain, breaks a block of `type` that its kinds break. The engine's player breaks every one; a game's may spare some by how the body is as it meets them.

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | something of the game's own, to keep and to give back | The body power whose hit it is. |
| `type` | something of the game's own, to keep and to give back | The type of the block the hit's kinds break. |

**Gives** boolean: whether it does.

#### `self:on_body_power_landed(power, target, result)`

Called each time an active body power's hit has been delivered to something, with what became of it. The engine's player does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | something of the game's own, to keep and to give back | The power whose hit it was. |
| `target` | something of the game's own, to keep and to give back | What it was delivered to. |
| `result` | one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched" | What became of the hit. |

#### `self:dash_cap_now()`

The most a dash's speed gets to now, by the player's values and what they can do.

**Gives** number.

#### `self:dash_is_full()`

Whether the player's dash is at its full speed.

**Gives** boolean.

#### `self:has_stored_dash()`

Whether the player has a dash stored, to be launched by.

**Gives** boolean.

#### `self:store_dash()`

Stores the player's dash, where it is at its full speed and their values let them store one (stored dash updates): it is kept for that long, whatever becomes of the dash itself.

**Gives** boolean: whether it was stored.

#### `self:spend_stored_dash()`

Spends the dash the player has stored.

**Gives** boolean: whether there was one.

#### `self:stored_dash_asked(current)`

What the input asks of a player who can store a dash, plainly: running with their dash at its full speed, down pressed stores it, and the state is then asked itself; on the ground with one stored, the jump pressed spends it and launches them (launched state), ahead where the way ahead is held without up, and otherwise straight up. Null where it asks neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the state asked for; null for none.

#### `self:fold_dash()`

Adds the dash's speed into the player's own speed, the way that speed already goes, and leaves no dash.

#### `self:step_dash(building)`

Builds or keeps the player's dash for one update. While `building`, which a state says when the player is running freely with the dash action held, the dash gains speed up to its cap and becomes momentum. Otherwise a dash that became momentum is kept, and one that did not is lost.

| Given | Written as | What it is |
| --- | --- | --- |
| `building` | boolean | Whether the dash may gain on this update. |

#### `self:dash_is_held()`

Whether the dash action is held; a game may hold it for the player.

**Gives** boolean.

#### `self:be_given_dash(speed)`

Leaves the player a dash's speed outright, their momentum as it was: for something of a game's that carries them at a speed of its own and, broken off, leaves that speed to carry them on as a dash's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The dash's speed as a size, in pixels an update; less than nothing is an error. |

#### `self:lose_momentum()`

Ends the player's momentum and their dash with it.

#### `self:lose_momentum_to_block()`

Ends the player's momentum and their dash with it as a block that takes momentum has them (on momentum taken by block).

#### `self:on_momentum_taken_by_block(had_momentum)`

Called as a block that takes momentum (stops momentum) has the player, whether they had momentum or not (`had_momentum`): by default as any other loss of momentum. A game whose blocks end it by a way of their own, leaving out what its other endings of it do, says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_momentum` | boolean | Whether they had momentum. |

#### `self:speed_kept_where_momentum_is_taken(own)`

How much of `own`, the player's own speed across, a block that takes momentum (stops momentum) leaves them on an update they are in it: plainly none.

| Given | Written as | What it is |
| --- | --- | --- |
| `own` | number | Their own speed across. |

**Gives** number: how much of it they keep.

#### `self:end_momentum()`

Ends the player's momentum and leaves the dash's speed as it is: it still carries them until something that keeps a dash only with momentum next looks at it.

#### `self:on_dash_stepped()`

Called as a state steps the player's dash (step dash), before the step, building or not, and after a dash that becomes momentum on this update has begun it: on every update whose movement is one that a dash carries on through. A game whose player's dash at full pace does something more for as long as they move so says it here.

#### `self:on_momentum_began()`

Called as a dash becomes momentum.

#### `self:on_momentum_lost()`

Called as the player's momentum is lost.

#### `self:can(ability)`

Whether the equipment the player has on lets them do `ability`.

| Given | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability, by its name, as "high_jump". |

**Gives** boolean: whether they can.

#### `self:owns(equipment)`

Whether the player owns `equipment`.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "double_jump". |

**Gives** boolean: whether they own it, switched on or not.

#### `self:grant(equipment)`

Gives the player `equipment`, switched on.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "double_jump". |

#### `self:amount(what)`

How much of `what` the player has: "energy", "rockets" and the others their data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |

**Gives** whole number: how much of it they have now.

#### `self:capacity(what)`

The most of `what` the player can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |

**Gives** whole number: the most of it they can hold.

#### `self:add(what, quantity)`

Gives the player `quantity` of `what`, up to the most they can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `quantity` | whole number | How much is given. |

#### `self:expand(what, by)`

Makes the most of `what` the player can hold `by` more, and gives them as much.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `by` | whole number | How many more can be held, and are given. |

#### `self:spend(what, quantity)`

Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `quantity` | whole number | How much is taken. |

**Gives** boolean: whether they had it, and it was taken.

#### `self:holds(action)`

Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it is held on this update.

#### `self:pressed(action)`

Whether the player began to hold `action` on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it was pressed on this update and not before.

#### `self:intent_named(action)`

The intent named `action`, which code may ask after.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | Its name. |

**Gives** something of the game's own, to keep and to give back: the intent.

#### `self:speed()`

The player's speed across and down, an update. Set, it settles their course up or down too (be given speed).

**Gives** x: number, y: number.

#### `self:set_speed(x, y)`

Sets it: the player's speed across and down, an update. Set, it settles their course up or down too (be given speed).

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The player's speed across and down, an update. Set, it settles their course up or down too (be given speed). Across. |
| `y` | number | The player's speed across and down, an update. Set, it settles their course up or down too (be given speed). Down. |

#### `self:move_across(distance)`

Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `self:move_down(distance)`

Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `self:is_in_control()`

Whether the player is in control of themselves, one thrown up by their own bomb among them: not while a hit throws them, they are dying, or a move of theirs runs its course whatever they press. Held by something, whether they were as it took hold; a hit's throw is stopped by the hold, and does not count.

**Gives** boolean.

#### `self:enter_state(file)`

Puts the player in the state that is the code `file`, a path in the mod, until it finishes.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The file of code, by its path in the mod, as "code/lifted.luau". |

#### `self:drop_into_smaller_form(drop)`

Moves the player's middle down by `drop` whole pixels as they shrink into a smaller form, or as far as the room leaves room for: the smaller body's own drop, which only the room itself stops. A game says how the room is felt for.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop` | whole number | How far, in whole pixels. |

#### `self:form_or(form)`

The form named `form` when the player has one of that name, and otherwise the upright form.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, as jumping. |

**Gives** text: the form's name.

#### `self:try_set_form(form, around_middle?, at_once?)`

Changes the body's form, if the new form fits (fit form), and returns whether the player is in it. For a change in the midst of a state; the form a state is entered in is the state's to name (enters in).

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; the one they are in is answered yes at once. |
| `around_middle` | boolean; may be left out | Whether the body keeps its middle where it can, on the ground as in the air. |
| `at_once` | boolean; may be left out | Whether the body has the form's shape from this moment, and not from the player's next update. |

**Gives** boolean: whether they are in it.

#### `self:take_form_or_its_answer(form, around_middle?)`

Changes the body's form within a state, as try set form does, but where the fitting answers with another form than the one asked for and the one they have, takes that answer, as entering a state does (admit), and returns the state of that form for the player to go on into, plainly aimed; null otherwise, the form taken or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean; may be left out | Whether the body keeps its middle where it can, on the ground as in the air. |

**Gives** player_state or nil: the state to go on into; null for none.

#### `self:take_form_outright(form, feet_kept?, at_once?)`

Takes `form` where the player is, with no room felt for it, as a pose set outright: the middle of the body stays where it is, or, with `feet_kept`, the foot of the body does and the middle moves by the difference of the two heights. A change of form is no move of the player's: with the feet kept, the view takes them to have stood as much higher or lower. For a change in the midst of a state, or one made just before a state is entered whose form it then already is, so that the state fits nothing (enters in). With `at_once` the body is the new form's from this moment.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; the one they are in changes nothing. |
| `feet_kept` | boolean; may be left out | Whether the feet stay where they are; otherwise the middle does. |
| `at_once` | boolean; may be left out | Whether the body has the form's shape from this moment, and not from the player's next update. |

#### `self:can_take_form(form, around_middle?)`

Whether the body could take `form` where it is, as try set form would place it.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean; may be left out | Whether it would be fitted about the middle, on the ground as in the air. |

**Gives** boolean: whether it could.

#### `self:form_answered_for(form, around_middle?)`

The form the fitting answers with when `form` is asked for where the body is, changing nothing: the form itself where it fits, another where the game's fitting puts the player in one in its place, and null where they would stay as they are. A question meets nothing: what its tries reached and were stopped by is no part of what the body met on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean; may be left out | Whether it would be fitted about the middle, on the ground as in the air. |

**Gives** text or nil: the form's name; null where they would stay as they are.

#### `self:fit_form(form, around_middle)`

Fits `form` to the body where it is, changing nothing: the form taken, where that leaves the player, and whether the view takes them to have stood there. The engine's own fitting takes the first place the form fits: on the ground with the feet where they are; in the air, or when `around_middle` is asked for, with the middle of the body where it is, or failing that the feet, or failing that the head; and with no such place the player stays as they are. A game whose player fits its forms another way, or is put in another form when one does not fit, fits them here.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form asked for, another than the one the player is in. |
| `around_middle` | boolean | Whether the body keeps its middle where it can, on the ground as in the air. |

**Gives** something of the game's own, to keep and to give back: how the form fits.

#### `self:feel_for_form(form, around_middle?)`

Feels for room for `form` where the body is, as a change of pose does, for one that has none: the player keeps their form and their whole pixel, and is at the part of a pixel up and down that the tries left, as the cartridge's test of a taller pose leaves its position where a block stops it ($91:FDAE, $94:8FB6).

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean; may be left out | Whether it is felt for about the middle. |

#### `self:take_fit(fit)`

Puts the player where a fitting leaves them, in the form it gives, and returns that form: null when they stay in the form they have.

| Given | Written as | What it is |
| --- | --- | --- |
| `fit` | something of the game's own, to keep and to give back | What fit form came to; the player goes to its place even where it gives no form. |

**Gives** text or nil: the form's name; null when they stay in the form they have.

#### `self:admit(asked)`

The state the player enters when `asked` is asked for (enters in). A state that names the form it is entered in has that form fitted first: fitted, it is entered; not fitted, the player stays in the state they are in; answered with another form, the player is in the state that goes with that form, or stays in the one they are in when it is of that kind already. A form asked for unfitted (unfitted) is taken where they are and the state entered.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | something of the game's own, to keep and to give back | The state asked for, whoever asks it. |

**Gives** something of the game's own, to keep and to give back: the state to enter; the one the player is in where they stay.

#### `self:state_for(form)`

The state that goes with a form the player was put in when the form a state asked for did not fit.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form they have been put in, by its name. |

**Gives** player_state: the state.

#### `self:place_in_form(form, around_middle)`

Where the player would be in another form: the first place the form fits, or null when it fits nowhere.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; one no taller than theirs fits wherever they are. |
| `around_middle` | boolean | Whether the middle, the feet and the head are each tried though they stand on the ground. |

**Gives** x: number or nil, y: number or nil: the place; null for none.

#### `self:half_height_of(form)`

How far the body reaches above and below its middle in a form.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; one the player does not have is an error. |

**Gives** whole number: how far, in pixels.

#### `self:body_rect_for(form)`

The body's rectangle in a form, from the player's place at its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the rectangle.

#### `self:apply_form(form)`

Takes a form. The body and the hurtbox keep the shape they had for the rest of the update: the form's own shape is theirs from the player's next update on (publish form), so whatever meets the player before then meets the body they had. The medium they move in is asked afresh, though: it goes by the feet of the form they have as it is asked, and those have moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, for which room has been felt already where it had to be. |

#### `self:publish_form()`

Puts the body and the hurtbox in the shape of the form the player is in.

#### `self:add_collider(name, role)`

Adds a collider the player's scene did not supply.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | What its node is called. |
| `role` | one of "body", "hurtbox", "hitbox", "solid" | The part it plays: to move by, or to be hit on. |

**Gives** text, the name of the part: the collider.

#### `self:die()`

Starts the player dying. Play hands over to the game's death on the update the room settles it (create death mode).

#### `self:on_dying(from)`

Called as the player begins to die, still in `from`, the state they were in. A game whose player keeps something of what they were doing through their death notes it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state they are in as their energy is found gone. |

#### `self:is_hit_by(side)`

Whether a hit of `side` is the player's to take.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is. |

**Gives** boolean: whether it is: any but the player's own.

#### `self:hurt_at()`

The update a hit last hurt the player on. Energy lost any other way (a room's heat, a drain, a move that costs it) leaves it, so what shows a hit (the visor's shake, the energy readout's flash) shows hits alone.

**Gives** whole number.

#### `self:set_hurt_at(hurt_at)`

Sets it: the update a hit last hurt the player on. Energy lost any other way (a room's heat, a drain, a move that costs it) leaves it, so what shows a hit (the visor's shake, the energy readout's flash) shows hits alone.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_at` | whole number | The update a hit last hurt the player on. Energy lost any other way (a room's heat, a drain, a move that costs it) leaves it, so what shows a hit (the visor's shake, the energy readout's flash) shows hits alone. |

#### `self:meet_own_shots(shots)`

Called on each update that any of the player's own shots meets them (turn on launcher), once the player's shots have moved and before the enemies act. The first of them that lies on the player's hurtbox lands as a hit from where it is, and is gone on its next update with nothing left behind; no more than one lands on an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots` | table, a list of shot | The shots that meet the player this update, in the room's order. |

#### `self:own_shot_on(shots)`

The first of `shots` whose area lies on the player's hurtbox, by whole pixels; none where none does.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots` | table, a list of shot | Shots of the player's own that meet them. |

**Gives** shot or nil: the shot; null for none.

#### `self:pose_facing()`

The side the player's pose is on, as the game has its poses: the way the player faces, but in a pose that looks one way and goes the other, the way it goes. A hit that says neither where it is nor which way it goes comes from that side, and others that ask which way the player faces may ask it.

**Gives** one of "left", "right".

#### `self:settle_empty_energy(may_die, may_be_saved?)`

Settles what follows from the player having no energy left. The room asks once in each update, when its sequences have played: until then a player whose energy is gone plays the update on like any other, is hit again, and may be given energy back. With none left they are saved if what they are saves them (survives empty energy), and otherwise die, unless `may_die` is false, as when the update has also taken them into an exit: then they go on with none, to be asked again on a later update.

| Given | Written as | What it is |
| --- | --- | --- |
| `may_die` | boolean | Whether the player may begin to die on this update. |
| `may_be_saved` | boolean; may be left out | Whether what the player is may save them on this update. |

**Gives** one of "not_gone", "saved", "dying", "withheld": what was settled.

#### `self:begin_enemy_shots()`

Whether the enemies' shots are tried against the player on this update. The room asks once, when all the shots have moved and its objects have played, before any is tried; none is, once the player is dead or dying. A game with times at which no shot can reach the player says so here.

**Gives** boolean: whether they are.

#### `self:end_enemy_shots()`

Called when the enemies' shots have all been tried against the player on this update.

#### `self:armour_divisor()`

What the player's armour divides damage by: that of the first of their armours whose ability they have (armours), and 1 with none.

**Gives** whole number.

#### `self:is_low_on_energy()`

Whether the player is low on energy: at or below what their values say (low energy).

**Gives** boolean.

#### `self:note_low_energy()`

Looks at whether the player is low on energy, once an update, and tells of it as that begins and as it ends (on low energy changed). One who is dying is not low.

#### `self:forget_low_energy()`

Forgets that the player was low on energy: one who still is, is told of it again as it is next looked at.

#### `self:on_low_energy_changed(low)`

Called as the player's energy falls low, and as it recovers: a game that warns of it starts and stops its warning here.

| Given | Written as | What it is |
| --- | --- | --- |
| `low` | boolean | Whether it is low now. |

#### `self:survives_empty_energy()`

Called when the player's energy has run out, before they die. A game that has something to fall back on, such as a reserve, uses it here and returns true.

**Gives** boolean: whether they live on.

#### `self:be_invincible_for(updates)`

Makes the player unable to be hurt for `updates` updates, as after a hit.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `self:hold_invincible_an_update()`

Gives the player, asked as an update begins (as update begins), one update more of being unable to be hurt, added after the update's count: what is left of it stays as it was over the update, and one already over runs for that update alone, since the count is raised by one before an update's end takes one off.

#### `self:tethers_on_them()`

How many tethers tie the player now.

**Gives** whole number.

#### `self:note_tied_by(tether)`

Notes that `tether` has tied the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which has just tied them. |

#### `self:note_untied_by(tether)`

Notes that `tether` ties the player no longer.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which has ended. |

#### `self:tether_limit()`

The pixels the player's place is kept within by the tethers that tie them: what is within every one's limit, which is nothing where two leave nothing between them; null while none ties them.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:tied(options)`

A move's options with what the player's tethers keep them within, for a move of their body.

| Given | Written as | What it is |
| --- | --- | --- |
| `options` | something of the game's own, to keep and to give back | How the move meets terrain and solids. |

**Gives** something of the game's own, to keep and to give back: the same options while nothing ties them; otherwise those kept within the tethers' limit.

#### `self:thrown()`

The throw carrying the player, while a hit has thrown them; null otherwise.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_thrown(thrown?)`

Sets it: the throw carrying the player, while a hit has thrown them; null otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | something of the game's own, to keep and to give back; may be left out | The throw carrying the player, while a hit has thrown them; null otherwise. |

#### `self:be_thrown_by_own_blast(blast_x, blast_y)`

Throws the player by a blast of their own at `blast`, plainly: where their values give such a throw a length (own blast throw updates) and nothing throws them already, they are knocked back away from it for that long, unhurt; one right over it is thrown the way behind them.

| Given | Written as | What it is |
| --- | --- | --- |
| `blast_x` | number | Where the blast is, in the room. Across. |
| `blast_y` | number | Where the blast is, in the room. Down. |

**Gives** boolean: whether a throw was asked for.

#### `self:grip()`

The grip that holds the player until they break free or it lets them go; none when nothing grips them.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_grip(grip?)`

Sets it: the grip that holds the player until they break free or it lets them go; none when nothing grips them.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back; may be left out | The grip that holds the player until they break free or it lets them go; none when nothing grips them. |

#### `self:seize(grip)`

Seizes the player in `grip`: they are held (seized in), once the game's player has been told (on seized).

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip, which says how many struggles free them. |

#### `self:on_seized(grip)`

Called as a grip takes hold of the player, before they are put in the state they are held in.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip. |

#### `self:seized_in(grip)`

The state the player is held in by `grip`: plainly one in which they can do nothing (gripped state).

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip that has taken hold of them. |

**Gives** player_state: the state.

#### `self:struggle_count()`

What the player's struggles against a grip are counted on, where the game keeps that count itself; null for the grip's own.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:let_go_of(grip)`

Lets the player go from `grip`, by their struggle or by what held them: they stand, on the ground or not, aiming ahead, with no speed of their own across and at rest up and down, whatever they were doing in it. A dash's speed is left them. A grip that no longer holds them lets nothing go.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip that lets go or was broken. |

#### `self:end_grip(grip)`

Frees the player from `grip` and does nothing else: what lets them go so puts them in whatever it has them do itself, as a release that sets a pose of its own does. A grip that no longer holds them frees nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip that lets go. |

#### `self:struggle_in_grip()`

Tries the player's struggle against the grip that holds them, once they have moved on an update, whatever they do in it: free, they stand.

#### `self:moved_instead_by()`

What of a game's moves the player in place of the state they are in (i moves in stead), while the game has it do so; null otherwise. A throw moves them ahead of it. Being put into a state from outside (change state) ends it, as it ends a throw.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_moved_instead_by(moved_instead_by?)`

Sets it: what of a game's moves the player in place of the state they are in (i moves in stead), while the game has it do so; null otherwise. A throw moves them ahead of it. Being put into a state from outside (change state) ends it, as it ends a throw.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_instead_by` | something of the game's own, to keep and to give back; may be left out | What of a game's moves the player in place of the state they are in (i moves in stead), while the game has it do so; null otherwise. A throw moves them ahead of it. Being put into a state from outside (change state) ends it, as it ends a throw. |

#### `self:be_thrown(thrown)`

Begins a throw: from now it moves the player in place of the state they are in, and they rise by the medium's knockback speed. The state they are in and the game's player are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | something of the game's own, to keep and to give back | The throw, its way and its time set. |

#### `self:end_throw()`

Ends the throw carrying the player, if one is.

#### `self:throw_ran_out()`

Whether the throw that carried the player ran out of time on this update: it moved them, and is over. A game whose player takes up something on that very update that a knockback's end bears on asks it here.

**Gives** boolean.

#### `self:set_throw_ran_out(throw_ran_out)`

Sets it: whether the throw that carried the player ran out of time on this update: it moved them, and is over. A game whose player takes up something on that very update that a knockback's end bears on asks it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `throw_ran_out` | boolean | Whether the throw that carried the player ran out of time on this update: it moved them, and is over. A game whose player takes up something on that very update that a knockback's end bears on asks it here. |

#### `self:end_throw_run_out()`

Ends the throw carrying the player because its time is up, which gives their input back to their state (unlock input to state).

#### `self:go_on_thrown(thrown)`

Lets a throw that was carrying the player go on carrying them, as it stands, into the state they have just been put in.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | something of the game's own, to keep and to give back | The throw, with the time it has left; nothing is told of it and the rise it gave is left alone. |

#### `self:on_thrown()`

Called as a throw takes the player. A game whose player does something of its own as a knockback begins does it here.

#### `self:knock_back(from)`

Knocks the player back, away from `from`, once they have next moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | one of "left", "right" | The side what struck them is on. |

#### `self:knock_back_for(from, updates)`

Knocks the player back, away from `from`, for `updates` updates, once they have next moved. A throw already carrying them is renewed with this one's way and time at once, whatever they are doing: a knockback asked for outright renews the one under way. Its time is counted as a fresh one's is, from after their next movement: that movement is a carry of the renewed throw, so the throw is given an update more for it. A knockback the player still carries with no throw is renewed as the game says (renews knockback carried), and none is begun.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | one of "left", "right" | The side what struck them is on. |
| `updates` | whole number | How long the throw lasts, in place of what knockbacks usually last. |

#### `self:renews_knockback_carried(updates)`

Renews, for `updates` updates, a knockback the player is still in though no throw carries them, one whose movement went back to their pose before its time ran out, and says whether there was one. A knockback asked for meanwhile begins none of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How long the knockback lasts from now. |

**Gives** boolean: whether there was one, and it was renewed.

#### `self:knockback_waits()`

Whether a knockback is waiting to begin (knock back): what a game's player would ask of their own on the same update, a knockback outranks, as bombs may not throw the player as one begins.

**Gives** boolean.

#### `self:end_knockback_within(updates)`

Cuts a knockback short: one still waiting to begin is called off, and a throw carrying the player is left no more than `updates` of their movements still to come.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most movements the throw may still make; one with fewer left keeps those. |

#### `self:stopped_by_wall()`

The state a runner is in once a wall has stopped them, which the game names.

**Gives** player_state: the state.

#### `self:moved_against_wall()`

Whether the player moved through the latest update as one who has run into a wall: the game says, by the state it has for it. What is used by being run against asks this.

**Gives** boolean.

#### `self:holds_on_them()`

How many holds have the player now.

**Gives** whole number.

#### `self:is_only_locked_out()`

Whether the player is held only by holds that lock them out of their controls (only locks out): a hurt knocks them back as though nothing held them.

**Gives** boolean.

#### `self:note_held_by(hold)`

Notes that `hold` has taken the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which has just begun. |

#### `self:note_let_go_by(hold)`

Notes that `hold` has let the player go. Returns whether another hold still has them.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which holds them no longer. |

**Gives** boolean: true while a hold other than that one has them.

#### `self:struggles_against(hold)`

Whether the player's struggles count against `hold` now: it is the first of the holds on them that can be struggled out of. They struggle against one hold at a time.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | One of the holds on them. |

**Gives** boolean: true for the hold their struggles are counted by.

#### `self:be_let_go_by_all()`

Has every hold on the player let them go, as the room they were taken in is left.

#### `self:hold_as_they_are(shown_still)`

Takes hold of the player as they are: what they were doing is kept beneath the hold, neither left nor played, with the speed they had, and letting go (release) has them go on in it as though nothing had happened. A player already held stays held as they are.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_still` | boolean | Whether they are shown still while held (shown still). |

#### `self:cover_with(over)`

Puts the player in `over` on top of what they are doing, which is kept as it is beneath it, neither left nor played, as a hold that keeps them as they are does (hold as they are): for a state of a game's that stops the player where they are and has them go on from there. release takes it away again. A player whose state already keeps another beneath it is simply put in the state given.

| Given | Written as | What it is |
| --- | --- | --- |
| `over` | player_state | The covering state; laid over what they do, it is entered with no form fitted for it. |

#### `self:swing_asked(current)`

What the input asks of a player who has a swing, plainly: standing or running, with what it needs, the press of its action swings (swinging state). Null where it asks none.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the swing; null for none.

#### `self:swings_in_order()`

The player's swings in the order they are asked: the plain one, then the named ones as written.

**Gives** something of the game's own, to keep and to give back: the swings; none for a player with none.

#### `self:count_swing_actions_held()`

Counts this update's holding of each action a swing is asked by.

#### `self:waits_to_dodge()`

Whether the player waits out a dodge just made, and may not dodge.

**Gives** boolean.

#### `self:dodge_asked(current)`

What the input asks of a player who can dodge, plainly: in control, with what it needs, the press of its action dodges the way they face (dodging state), once in the air until they next stand on the ground. Null where it asks none.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the dodge; null for none.

#### `self:begin_ledge_grace()`

Begins the grace a player's values give them after walking off a floor (ledge grace updates).

#### `self:keep_jump_press()`

Keeps this update's press of the jump for a landing, where the player's values keep one, and counts down one kept.

#### `self:may_wall_jump()`

Whether the player may jump off a wall: their values say so and they have what it needs.

**Gives** boolean.

#### `self:air_jumps_left()`

How many more times the player may jump again in the air before they next stand on the ground.

**Gives** whole number.

#### `self:wall_to_jump_from()`

The side of the player a wall they could jump off is on: one within their reach of it (wall jump reach), the side behind them looked at first. None with no wall so near.

**Gives** one of "left", "right" or nil: the side; null for no wall.

#### `self:air_move_asked(current)`

What the jump pressed in the air asks of a player who is jumping, falling or jumping off a wall, plainly: with a wall within reach and the player able to jump off walls, they turn their back to it and jump off it (wall jumping state); otherwise, with a jump in the air left to them, they jump again where they are (in air). Null where it asks neither, and the state is asked itself. A jump still gathering itself on the ground is not in the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the state asked for; null for none.

#### `self:jump_pressed()`

Whether the jump counts as pressed this update: pressed since the update before, or still held from a little before a landing or the end of a turn on the last update, where the game gives the player that.

**Gives** boolean.

#### `self:jump_is_kept()`

Whether a jump held since before this update counts as pressed on it (jump pressed).

**Gives** boolean.

#### `self:arm_jump_buffer()`

Lets a jump already held count as pressed afresh on the next update, if it has not been held too long. Called as the player lands on their feet and as a turn ends, on the ground or in the air. A chance taken starts the count of how long the jump has been held again, whether or not the press then does anything.

#### `self:take_jump_buffer()`

Works out, at the start of an update, whether a held jump counts as pressed afresh; the chance is then spent.

#### `self:count_jump_held()`

Counts, at the end of an update, how many updates running the jump has been held beyond its first.

#### `self:count_jump_held_by(input)`

Counts how many updates running the jump has been held beyond its first, by `input`.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What is held on the update counted. |

#### `self:head_is_in_liquid()`

Whether the player's head is under the room's liquid, whatever their equipment makes of it.

**Gives** boolean.

#### `self:feet_are_in_liquid()`

Whether the player's feet are in the room's liquid, whatever their equipment makes of it.

**Gives** boolean.

#### `self:is_in(liquid, point_x, point_y)`

Whether a point of the player is in a liquid the player meets: one held back, as behind glass, is not met (is met).

| Given | Written as | What it is |
| --- | --- | --- |
| `liquid` | something of the game's own, to keep and to give back | The room's liquid. |
| `point_x` | number | The point, in the room, as the player's feet or head. Across. |
| `point_y` | number | The point, in the room, as the player's feet or head. Down. |

**Gives** boolean: whether it is.

#### `self:is_hindered_by_liquid()`

Whether the player's feet are in a liquid that hinders them.

**Gives** boolean.

#### `self:is_wholly_in_liquid()`

Whether the top of the player's body is in a liquid that hinders them.

**Gives** boolean.

#### `self:splash()`

Leaves the liquid's splash, and asks for its sound, as the player's feet cross its surface either way.

#### `self:on_splashed(liquid, entered)`

Called as the player's feet have crossed a liquid's surface, once the splash is left and its sound asked for: what a game's player asks for here follows the splash's sound. The engine's player does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `liquid` | something of the game's own, to keep and to give back | The liquid whose surface was crossed. |
| `entered` | boolean | Whether the feet went into it; otherwise they came out. |

#### `self:hindering_liquid(point_x, point_y)`

The room's liquid, when `point` is under it and the player's equipment does not let them move in it as in air.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_x` | number | The point of the player asked about, in the room. Across. |
| `point_y` | number | The point of the player asked about, in the room. Down. |

**Gives** something of the game's own, to keep and to give back or nil: the liquid; null for none.

#### `self:find_medium()`

Works out the medium the player is in.

**Gives** something of the game's own, to keep and to give back: the medium.

#### `self:medium_at(point_x, point_y)`

The medium a point of the player is in: the liquid it is under, when that hinders them and they have a medium of its name, and otherwise air.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_x` | number | The point of the player asked about, in the room. Across. |
| `point_y` | number | The point of the player asked about, in the room. Down. |

**Gives** something of the game's own, to keep and to give back: the medium.

#### `self:mediums_in_force()`

The mediums the player moves in now: their own (mediums), unless the game's rules of movement in force give them others of the same names.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:speed_halvings()`

How many times over the player's speed across is halved by things clinging to them. Whatever clings says how many (be slowed); it is never taken above most speed halvings.

**Gives** whole number.

#### `self:set_speed_halvings(speed_halvings)`

Sets it: how many times over the player's speed across is halved by things clinging to them. Whatever clings says how many (be slowed); it is never taken above most speed halvings.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_halvings` | whole number | How many times over the player's speed across is halved by things clinging to them. Whatever clings says how many (be slowed); it is never taken above most speed halvings. |

#### `self:most_speed_halvings()`

The most times the player's speed across can be halved.

**Gives** whole number.

#### `self:set_most_speed_halvings(most_speed_halvings)`

Sets it: the most times the player's speed across can be halved.

| Given | Written as | What it is |
| --- | --- | --- |
| `most_speed_halvings` | whole number | The most times the player's speed across can be halved. |

#### `self:slowed(distance)`

A distance across moved this update, halved as many times as the player is slowed. Their own move across is (move across); a state that moves them across by a speed of its own asks it of that speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The distance, leftward when less than nothing. |

**Gives** number: the distance left.

#### `self:in_liquid(distance)`

A distance moved this update, slowed by the liquid the player is in when they have no medium of its name: such a player moves by air's values and the liquid's own share of them.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The distance along either axis, its sign kept. |

**Gives** number: the distance left.

#### `self:be_slowed(times)`

Has what clings to the player halve their speed across so many times, in place of however many it was; none frees them of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `times` | whole number | How many times their speed across is halved. |

#### `self:be_moved_to(at_x, at_y)`

Puts the player where something that holds, carries or pushes them has them be, with no terrain asked. What moves them against their will moves them by this and the members after it, and writes nothing of theirs.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where they are put. Across. |
| `at_y` | number | Where they are put. Down. |

#### `self:be_moved_by(by_x, by_y)`

Moves the player by as much as something that holds, carries or pushes them moves them, with no terrain asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `by_x` | number | How far they are moved. Across. |
| `by_y` | number | How far they are moved. Down. |

#### `self:be_moved_across_unfollowed(at_x, at_y)`

Puts the player somewhere (be moved to) and has the view take them to have stood there across, so that it does not follow the move as one of their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where they are put. Across. |
| `at_y` | number | Where they are put. Down. |

#### `self:be_moved_down_unfollowed(at_x, at_y)`

Puts the player somewhere (be moved to) and has the view take them to have stood there up and down, so that it does not follow the move as one of their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where they are put. Across. |
| `at_y` | number | Where they are put. Down. |

#### `self:be_stopped()`

Takes all the player's speed from them, as something that has hold of them does.

#### `self:be_stopped_up_or_down()`

Takes the player's speed up or down from them and leaves their speed across.

#### `self:be_turned_back_up_or_down()`

Turns the player's speed up or down the other way, as much as it was.

#### `self:be_slowed_up_or_down_to(whole)`

Cuts the player's speed up or down to so many whole pixels an update, the way it goes and its part of a pixel kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `whole` | whole number | The whole pixels an update it is cut to. |

#### `self:be_turned_to_face(way)`

Turns the player to face a way, as something that takes hold of them does.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | one of "left", "right" | The way they are turned to face. |

#### `self:let_aim_go()`

Has the player aim at nothing but what is ahead of them.

#### `self:drain(energy)`

Takes energy from the player outright: no equipment lessens it, they are not knocked back and not made invincible. For what has worked out itself how much it takes (sap for a hit's).

| Given | Written as | What it is |
| --- | --- | --- |
| `energy` | whole number | How much is taken. |

#### `self:restore(amount, by)`

Gives the player back some of an amount they carry, as something that heals them does.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount's name. |
| `by` | whole number | How much of it is given. |

#### `self:restore_all(amount)`

Gives the player back all they can carry of an amount.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount's name. |

#### `self:add_ongoing_damage(source, hundredths)`

Adds to the ongoing damage the player takes this update, from something that is touching them. It is taken with the room's own, unless the player's equipment cancels its source.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | What does it, by the name the player's values cancel it by. |
| `hundredths` | whole number | How much it does on this update, in hundredths of a point of energy, 0 or more. |

#### `self:standing_sink(pull)`

How far a player standing still is taken down by a block's pull on one update: the pull and one pixel more, as a standing player is pressed to the ground by one pixel more than they go; held to the limit of whatever block the bottom row of their body would then lie in, where one gives a limit (standing limit), as sand's surface lets one who stands on it sink only a little at a time. An upward pull is as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `pull` | number | What the block gave them to go down by, upward when less than nothing. |

**Gives** number: how far down.

#### `self:take_ongoing_damage()`

Takes this update's ongoing damage: what the room does where the player is, and what blocks they touch do, less whatever their equipment cancels. Parts of a point carry over to later updates. The room's liquid harms them by where their feet are: while the lowest row of their body is under its surface. A block that hurts whoever is in it hurts by where they stood as the update began; a solid one, by having stopped a move of theirs on it. The hit of one they stood in has already landed (take hit of blocks stood in); one that stopped a move lands its hit here.

#### `self:take_hit_of_blocks_stood_in()`

Lands the hit of the blocks the player stands in as the update begins, the hardest of them, before they attack, the enemies act or they move: the blocks the player is in are looked at with their input, and a spike's air there makes them unhittable at once, so what touches them later in the update finds them so. Its knockback is taken as any hurt's is, once they have moved.

#### `self:harms(block)`

Whether a block hurts the player who touches it: it is one that hurts, the player's equipment does not cancel what blocks do, and it does not spare a body that is an attack while theirs is one.

| Given | Written as | What it is |
| --- | --- | --- |
| `block` | something of the game's own, to keep and to give back | A block the player stands in or has met. |

**Gives** boolean: whether it does.

#### `self:hurts(type)`

Whether a block of `type` hurts the player now: it is one that hurts, under a rule of the game that holds where it names one, and the player's equipment does not cancel what blocks do.

| Given | Written as | What it is |
| --- | --- | --- |
| `type` | something of the game's own, to keep and to give back | The block's type. |

**Gives** boolean: whether it does.

#### `self:take_hit_of_blocks_fitted_against(met_before)`

Lands the hit of the blocks a form's fitting was stopped by, those met since there were `met_before`: a block that hits whoever meets it, as a spike does, hits a body fitted against it as it hits one whose move it stopped. It lands as the fitting is done and not with the update's moves: of a state entered as an update ends, the knockback it asks for waits for the player's next move, since a form is fitted only once a knockback has been looked for. What such a block does a little every update is taken with the next ongoing damage.

| Given | Written as | What it is |
| --- | --- | --- |
| `met_before` | whole number | How many tiles the body had met before the fitting; those after are the fitting's, and are taken off the list. |

#### `self:ongoing_points_taken(hundredths)`

How many whole points this update's ongoing damage takes, of the hundredths of a point that reached the player. The game says: what it keeps of a part of a point, what its equipment lessens, and when a point is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `hundredths` | whole number | What reached the player on this update, in hundredths of a point. |

**Gives** whole number: how many whole points.

#### `self:liquid_damage_added(gathered, hundredths)`

What the room's liquid adds to this update's ongoing damage, in hundredths of a point: it does `hundredths`, and the update has gathered `gathered` before it. The game says.

| Given | Written as | What it is |
| --- | --- | --- |
| `gathered` | whole number | What the update has gathered before it, in hundredths of a point. |
| `hundredths` | whole number | What the liquid does, in hundredths of a point. |

**Gives** whole number: what it adds, in hundredths of a point.

#### `self:on_room_damage(source)`

Called on each update for each thing of the room itself that does the player ongoing damage, its heat or its liquid, in the order the room names them. The engine's player does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | What does the damage, by the name it is cancelled by. |

#### `self:is_cancelled(source)`

Whether switched-on equipment cancels ongoing damage from a source.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | The source, by its name, as a liquid's or "blocks"; one the values say nothing of is never cancelled. |

**Gives** boolean: whether it does.

#### `self:lit()`

The pixels the light the player carries reaches, about their place (light); null while they carry none, or have not the ability it needs.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:data_file()`

The data file the player's values are read from (values).

**Gives** text.

#### `self:set_data_file(data_file)`

Sets it: the data file the player's values are read from (values).

| Given | Written as | What it is |
| --- | --- | --- |
| `data_file` | text | The data file the player's values are read from (values). |

#### `self:values()`

The values the player's data file gives them, of the class their game reads (new values).

**Gives** something of the game's own, to keep and to give back.

#### `self:new_values()`

A set of values of the class the game reads the player's data file as: a game with values of its own makes its own.

**Gives** something of the game's own, to keep and to give back: the values, as the class has them before the file is read.

#### `self:has_form(form)`

Whether the player has a form named `form`.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, as aiming down. |

**Gives** boolean: whether they have it.

#### `self:mediums()`

How the player moves in each medium, as their values give them. One of them is named "air".

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_mediums(mediums)`

Sets it: how the player moves in each medium, as their values give them. One of them is named "air".

| Given | Written as | What it is |
| --- | --- | --- |
| `mediums` | table, a list of something of the game's own, to keep and to give back | How the player moves in each medium, as their values give them. One of them is named "air". |

#### `self:settling_pictures_after(from)`

The pictures of the player's settling after landing on their feet out of `from`, by how many updates each is held: those of their landings. A game whose landings differ by what they end says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the landing ends. |

**Gives** table, a list of whole number: how many updates each picture is held, in order; none for no settling.

#### `self:landed(from)`

Lands the player on their feet out of `from`, the state they came down in, and stands them settling for as long as a landing out of it takes (settling pictures after). Where the player holds still landing out of it (landing holds still), they hold still on the first update they settle, their dash kept; their own speed across is brought to rest as any landing brings it, and they land aiming as the stance they held in the air as the update began (aim held in air), as Redux's landing poses come of it; otherwise they land aiming as this update's input has them.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the landing ends. |

**Gives** standing_state: the state to go on into, which the player has yet to enter.

#### `self:keeps_speed_landing(from)`

Whether a landing with speed across out of `from` keeps that speed, running on at it in place of landing and standing (fall and land). None does, unless the game says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state of the air the landing ends. |

**Gives** boolean: whether the speed is kept.

#### `self:turns_falling_with_down_held()`

Whether the way behind held with down turns the player in every stance of a fall, those that read up and down before the way behind among them (passes over behind).

**Gives** boolean.

#### `self:holds_aim_read_before_behind_falling()`

Whether the player holds an aim that a fall with the arm held out level, or aiming straight down, reads before the way behind, as it reads up (passes over behind).

**Gives** boolean.

#### `self:turn_is_kept_by_the_way_held()`

Whether the new way held keeps a standing turn going, the player reversing (asked); where it does not, they are steered from the turn's second update.

**Gives** boolean.

#### `self:turn_pictures_for(turn)`

How many updates each picture of `turn` is held: the player's turn pictures (turn pictures), unless the game's rules of movement in force say otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | player_state | The turning state being entered, on the ground or in the air. |

**Gives** table, a list of whole number: how many updates each picture is held, in order.

#### `self:decides(decision)`

The answer to `decision` as things stand in the player's room (decision answers).

| Given | Written as | What it is |
| --- | --- | --- |
| `decision` | something of the game's own, to keep and to give back | The question, one of player decisions or of the game's own. |

**Gives** boolean: the answer.

#### `self:may_crawl()`

Whether the player may take the low form now.

**Gives** boolean.

#### `self:may_jump_while_crawling()`

Whether the player may jump while in the low form now.

**Gives** boolean.

#### `self:jumps_are_boosted()`

Whether the player's jumps start with their boosted speeds now.

**Gives** boolean.

#### `self:crouch()`

The state that crouches the player down: the crouch, by way of the change into it where that takes time.

**Gives** player_state: the state.

#### `self:stand_up()`

The state that stands the player up from a crouch.

**Gives** player_state: the state.

#### `self:take_low_form()`

The state that puts the player into the low form.

**Gives** player_state: the state.

#### `self:leave_low_form()`

The state that brings the player out of the low form, into a crouch.

**Gives** player_state: the state.

#### `self:picture_hold(as_change_begins, in_form?)`

How many updates longer each picture of the player's timed changes is held where they are now: as many as the medium they are in holds them (picture hold), and in a medium that holds them no longer, as out of any liquid, as many as whatever clings to the player halves their speed (speed halvings). A change asks as each of its pictures begins (picture count), and says whether the picture begins the change: a game whose rule differs between the two says so here. A change of posture asks for its first picture by the medium at the lowest row of the form it takes, once that form has been fitted (medium below), as the game sizes the change by the pose it takes. The medium is the one their feet are in as the picture is asked for, after whatever they have moved this update, and not the one their move of the update went by (medium): the cartridge times its pictures after the move ($90:E73B, after $90:E94B), so a picture begun on the update the feet cross a liquid's surface is held by the side they have come to.

| Given | Written as | What it is |
| --- | --- | --- |
| `as_change_begins` | boolean | Whether the picture asked for is the first of a change the player now begins. |
| `in_form` | text; may be left out | The form the change begun takes, for the first picture of a change of posture; null otherwise. |

**Gives** whole number: how many updates longer; 0 for no longer.

#### `self:medium_below(form)`

The medium at the lowest row of a body in `form` about the player's middle where it now is: what a launch in that form is reckoned by, and a change into it once the form has been fitted.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, which need not be the one the player is in. |

**Gives** something of the game's own, to keep and to give back: the medium.

#### `self:changing(form, then, pictures, falls_in_air, attacks)`

A posture's state, by way of the change into it where that takes time: where the game gives it pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form the change takes. |
| `then` | player_state | The posture's own state. |
| `pictures` | table, a list of whole number | How many updates each picture of the change is held; none for a posture taken at once. |
| `falls_in_air` | boolean | Whether a change made in the air goes on rising and falling. |
| `attacks` | boolean | Whether the player can attack through the change. |

**Gives** player_state: the change into the posture, or the posture's own state where it takes no time.

#### `self:has_what_it_needs(ability)`

Whether the player has the ability a mechanic needs; one that needs none is always had.

| Given | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability, by its name; empty for a mechanic that needs none. |

**Gives** boolean: whether they have it.

#### `self:readings()`

How the game reads the player's speed, once they have entered a room.

**Gives** something of the game's own, to keep and to give back.

#### `self:position()`

Where the player is, exactly.

**Gives** x: number, y: number.

#### `self:set_position(x, y)`

Sets it: where the player is, exactly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the player is, exactly. Across. |
| `y` | number | Where the player is, exactly. Down. |

#### `self:velocity()`

The player's speed, apart from any dash: across, less than nothing leftward; down, less than nothing upward. Setting it changes the speed and nothing else: their course up or down is as it was. What gives the player a speed up or down of its own gives it with its course (be given speed).

**Gives** x: number, y: number.

#### `self:set_velocity(x, y)`

Sets it: the player's speed, apart from any dash: across, less than nothing leftward; down, less than nothing upward. Setting it changes the speed and nothing else: their course up or down is as it was. What gives the player a speed up or down of its own gives it with its course (be given speed).

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The player's speed, apart from any dash: across, less than nothing leftward; down, less than nothing upward. Setting it changes the speed and nothing else: their course up or down is as it was. What gives the player a speed up or down of its own gives it with its course (be given speed). Across. |
| `y` | number | The player's speed, apart from any dash: across, less than nothing leftward; down, less than nothing upward. Setting it changes the speed and nothing else: their course up or down is as it was. What gives the player a speed up or down of its own gives it with its course (be given speed). Down. |

#### `self:be_given_speed(speed_x, speed_y)`

Gives the player `speed` outright, as what throws them about or takes hold of them does, and settles their course up or down by it. An upward speed is a rise. A speed up or down left as it was keeps the course it had: a rise that gravity has brought to rest, or past it, is still a rise until the state the player is in turns it into a fall. Any other ends a rise or a drift, and leaves a fall a fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_x` | number | Their speed across and down, in pixels an update. Across. |
| `speed_y` | number | Their speed across and down, in pixels an update. Down. |

#### `self:is_rising()`

Whether the player is on the way up. Gravity slowing a rise to rest, or past it, does not end it: the state the player is in does, at the top (turn at top), and so does anything that stops them.

**Gives** boolean.

#### `self:course()`

The player's course up or down: at rest, rising, adrift or falling. It is one thing at a time, and is kept apart from the speed.

**Gives** one of "at_rest", "rising", "adrift", "falling", "rising_out_of_a_fall".

#### `self:set_course(course)`

Sets it: the player's course up or down: at rest, rising, adrift or falling. It is one thing at a time, and is kept apart from the speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `course` | one of "at_rest", "rising", "adrift", "falling", "rising_out_of_a_fall" | The player's course up or down: at rest, rising, adrift or falling. It is one thing at a time, and is kept apart from the speed. |

#### `self:end_fall()`

Ends a fall, whatever else the player's course is: a rise goes on as a rise.

#### `self:is_adrift()`

Whether the player is adrift: left in the air neither rising nor falling, by something that put them there without starting a fall. Gravity draws an adrift player down as it wears a rise away, with no fastest fall, and there is no top for a state to turn into a fall: they are adrift until they land, or until something gives them a rise, a fall or a speed up or down of its own.

**Gives** boolean.

#### `self:is_falling()`

Whether the player is on the way down, at rest too: from a fall from rest (fall from rest) until they land, are pressed onto the ground, drift or rise. Being on the way down is kept apart from the speed: one falling from rest is pulled by sand as one who moves, and is not held at its surface as one who stands still.

**Gives** boolean.

#### `self:drift()`

Leaves the player adrift, at rest up and down.

#### `self:is_past_top()`

Whether gravity has slowed the player's rise past rest, so that it is due to become a fall.

**Gives** boolean.

#### `self:rise(speed)`

Starts the player rising at `speed`.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed upward, in pixels an update. |

#### `self:head_down()`

Turns the player's way up or down to down, the size of their speed kept: a rise becomes a fall as fast.

#### `self:stop_up_and_down()`

Stops the player's speed up and down and leaves them heading as they were: a rise stopped so, by sand, is still a rise.

#### `self:fall_from_rest()`

Puts the player at rest up and down, about to fall.

#### `self:landing_speed()`

The speed the player came down onto their feet at on this update, as gravity left it; none when they did not, or came down in some other way.

**Gives** number.

#### `self:set_landing_speed(landing_speed)`

Sets it: the speed the player came down onto their feet at on this update, as gravity left it; none when they did not, or came down in some other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing_speed` | number | The speed the player came down onto their feet at on this update, as gravity left it; none when they did not, or came down in some other way. |

#### `self:moves_up_or_down_at_least(whole)`

Whether the player's speed up or down reads as at least `whole` whole pixels an update, as the game reads speeds on the course they are on (reaches whole). What asks how fast they rise or fall asks this.

| Given | Written as | What it is |
| --- | --- | --- |
| `whole` | whole number | The whole pixels an update it must read as. |

**Gives** boolean: whether it does.

#### `self:landed_at_least(whole)`

Whether the speed the player came down at this update reads as at least `whole` whole pixels an update, read the same way, on the course they came down on.

| Given | Written as | What it is |
| --- | --- | --- |
| `whole` | whole number | The whole pixels an update it must read as. |

**Gives** boolean: whether it does.

#### `self:land(speed, keeps_speed_across?)`

Lands the player on their feet at `speed`: they are at rest up and down and across, steered, and a jump already held may count as pressed afresh on the next update. A dash is left as it is. The rest across is the landing's own: where something interrupts the player on the same update, and they are put in its state and not the landing's, it is not taken (leave landing untaken). With `keeps_speed_across` the speed across is kept, the landing bringing only the fall to rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed they came down at, downward, in pixels an update. |
| `keeps_speed_across` | boolean; may be left out | Whether they run on at the speed they have across. |

#### `self:come_to_rest_landed()`

Brings the player's own speed across to rest as a landing does, and notes what it was: the rest is the landing's own, and is not taken where something interrupts the player on the same update (leave landing untaken). A state that lands the player in a way of its own, as the low form does, comes to rest by this.

#### `self:leave_landing_untaken()`

Leaves this update's landing untaken, an interruption having taken the player in its place: their speed across and their steering are as their move left them, for the interruption's state to make of what it will.

#### `self:leave_landings_jump_untaken()`

Leaves the chance of a jump that this update's landing gave untaken, something outranking the landing: a jump held through it does not count as pressed afresh, and how long it has been held goes on counting, as the landing's pictures, which alone look for one, never begin.

#### `self:turn_at_top()`

Turns a rise that gravity has slowed past rest into a fall from rest. Returns whether it did.

**Gives** boolean: whether it did.

#### `self:steering()`

How the player's own speed across stands to the way they face.

**Gives** one of "steered", "unsteered", "reversing".

#### `self:set_steering(steering)`

Sets it: how the player's own speed across stands to the way they face.

| Given | Written as | What it is |
| --- | --- | --- |
| `steering` | one of "steered", "unsteered", "reversing" | How the player's own speed across stands to the way they face. |

#### `self:travel()`

The way a steered speed carries the player: the way they face, or against it while they are reversing.

**Gives** one of "left", "right".

#### `self:view_facing()`

The way the view leads: the way the player faces, unless they are being carried the other way, by a hit's throw for as long as it has time to run (whatever state they are thrown in, and not on the update after it, when a knockback sets them down) or by the speed a turn has not yet spent. A game with other ways of going backward says so here.

**Gives** one of "left", "right".

#### `self:dash_speed()`

The speed a dash is adding across, in the way the player is going.

**Gives** number.

#### `self:set_dash_speed(dash_speed)`

Sets it: the speed a dash is adding across, in the way the player is going.

| Given | Written as | What it is |
| --- | --- | --- |
| `dash_speed` | number | The speed a dash is adding across, in the way the player is going. |

#### `self:has_momentum()`

Whether the player has built momentum by dashing, which keeps their dash speed until it is lost.

**Gives** boolean.

#### `self:set_has_momentum(has_momentum)`

Sets it: whether the player has built momentum by dashing, which keeps their dash speed until it is lost.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_momentum` | boolean | Whether the player has built momentum by dashing, which keeps their dash speed until it is lost. |

#### `self:facing()`

The way the player faces.

**Gives** one of "left", "right".

#### `self:set_facing(facing)`

Sets it: the way the player faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right" | The way the player faces. |

#### `self:action_ahead()`

The action that asks to go the way the player faces: right or left.

**Gives** something of the game's own, to keep and to give back.

#### `self:action_behind()`

The action that asks to go the way behind the player: left or right.

**Gives** something of the game's own, to keep and to give back.

#### `self:aim()`

Where the player's weapon points.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `self:set_aim(aim)`

Sets it: where the player's weapon points.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | Where the player's weapon points. |

#### `self:aim_as_update_began()`

The aim the player held as this update began, before its input asked for another: what reads the pose they moved in on this update reads this, as a block that their movement reaches does: their input's change of it comes after the move.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `self:set_aim_as_update_began(aim_as_update_began)`

Sets it: the aim the player held as this update began, before its input asked for another: what reads the pose they moved in on this update reads this, as a block that their movement reaches does: their input's change of it comes after the move.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim_as_update_began` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | The aim the player held as this update began, before its input asked for another: what reads the pose they moved in on this update reads this, as a block that their movement reaches does: their input's change of it comes after the move. |

#### `self:form()`

The form the player's body is in, by name.

**Gives** text.

#### `self:set_form(form)`

Sets it: the form the player's body is in, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form the player's body is in, by name. |

#### `self:half_height()`

How far the body reaches above and below its middle right now, in pixels.

**Gives** whole number.

#### `self:inventory()`

What the player carries.

**Gives** something of the game's own, to keep and to give back.

#### `self:weapons()`

The player's weapons.

**Gives** something of the game's own, to keep and to give back.

#### `self:make_shot_pools()`

What counts the shots out of each pool the player's weapons share: plainly a count (shot pools). A game whose count goes another way gives its own. Asked once, as the weapons are first wanted.

**Gives** something of the game's own, to keep and to give back: the count.

#### `self:body_powers()`

The player's body powers.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:room()`

The room the player is in.

**Gives** room.

#### `self:configuration()`

What the settings a player reads are read from (configuration attribute): the configuration of the game they are in.

**Gives** something of the game's own, to keep and to give back.

#### `self:flashing()`

FLASHING: what is drawn on some updates and not on others, as the player after a hit, is drawn so. Off, it is drawn on them all. Only what is seen changes.

**Gives** boolean.

#### `self:input()`

The input of the update being played.

**Gives** something of the game's own, to keep and to give back.

#### `self:input_before()`

The input of the update before this one on which the player was to be seen in play: an update of their room's, whether or not they were played in it, or one of whatever shows them between rooms and says so (see input): on one they were played in, the input as they were played with it, and otherwise as it was given. What takes a press made an update too soon reads it here.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_input_before(input_before)`

Sets it: the input of the update before this one on which the player was to be seen in play: an update of their room's, whether or not they were played in it, or one of whatever shows them between rooms and says so (see input): on one they were played in, the input as they were played with it, and otherwise as it was given. What takes a press made an update too soon reads it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `input_before` | something of the game's own, to keep and to give back | The input of the update before this one on which the player was to be seen in play: an update of their room's, whether or not they were played in it, or one of whatever shows them between rooms and says so (see input): on one they were played in, the input as they were played with it, and otherwise as it was given. What takes a press made an update too soon reads it here. |

#### `self:is_shot_held(input)`

Whether `input` holds a shot of any kind. Plainly the attack; a game with more than one intent that fires says which.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player is told on an update. |

**Gives** boolean: whether one is held.

#### `self:is_shot_pressed(input)`

Whether a shot of any kind was pressed afresh in `input`.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player is told on an update. |

**Gives** boolean: whether one was pressed.

#### `self:is_shot_kept(input)`

Whether a shot pressed on the update before, too soon for it, is asked for on this one. Plainly as input before has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player is told on this update. |

**Gives** boolean: whether one is.

#### `self:see_input(input)`

Takes `input` as the input of an update the player was to be seen in play on, once whatever of that update reads the one before has read it. The room does this on each of its updates; a mode that shows the player without playing them does on each of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | The input as it was given; one the player was played with is kept as it was played. |

#### `self:state()`

What the player is doing.

**Gives** player_state.

#### `self:covered()`

The state the one the player is in covers, kept beneath it as it was (cover with); null when it covers none.

**Gives** player_state or nil.

#### `self:is_dying()`

Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death.

**Gives** boolean.

#### `self:is_held()`

Whether something holds the player as they were (held state).

**Gives** boolean.

#### `self:state_played()`

The state the player plays: the one they were held in while something holds them, their own otherwise.

**Gives** player_state.

#### `self:is_using_station()`

Whether a station has hold of the player (using station state).

**Gives** boolean.

#### `self:is_invincible()`

Whether the player cannot be hurt just now, having just been hurt.

**Gives** boolean.

#### `self:body()`

The collider the player moves through terrain with.

**Gives** text, the name of the part.

#### `self:hurtbox()`

The collider the player is hit on.

**Gives** text, the name of the part.

#### `self:body_rect()`

The pixels the player's body covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:feet()`

The middle of the player's feet: the lowest row of their body.

**Gives** x: number, y: number.

#### `self:head()`

The middle of the top of the player's body.

**Gives** x: number, y: number.

#### `self:intent()`

Which way the player is steering: -1 left, 1 right, 0 neither. Left and right held together are no direction of their own: they are read as neither, or, where the game reads them as one way (both across read as one way), as the state the player is in reads them (reads both across), one way, the other, or neither. The way behind the player held by itself steers them that way unless the state they are in passes over it (passes over behind).

**Gives** whole number.

#### `self:face_asked()`

Which way the player asks to face without moving: -1 left, 1 right, 0 neither. It is asked by face left or face right held alone, with no way across held; both held ask neither.

**Gives** whole number.

#### `self:asks_to_face_behind()`

Whether the player asks to face the way behind them without moving (face asked).

**Gives** boolean.

#### `self:body_moves()`

How the player's body meets terrain: stopped by terrain and solids, held up by sloped ground under its middle column where the slope's tile says it holds things so, and climbing such ground as steeply as the player can, on the ground and in the air alike. Every move and test of the player's body uses it. The game's definition may say more of how its player's body is moved (body moves).

**Gives** something of the game's own, to keep and to give back.

#### `self:move_body_across(distance, options, tried_as?, still_toward?, clears_way?, felt_toward?)`

Moves the player's body across through the room's mover. Every move of the player's body is made by this or by move body down, or tried by try body across or try body down, whoever moves it, so that what the move reached is known (reaches).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, leftward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids, as body moves. |
| `tried_as` | number; may be left out | The distance the move is tried as, where slopes let it go less far than it is tried; null for the same. |
| `still_toward` | one of "left", "right"; may be left out | The way a move of no distance feels for solids; null for one that feels for none. |
| `clears_way` | boolean; may be left out | Whether an active body power first clears the way, as every move of the player's own across does. |
| `felt_toward` | one of "left", "right"; may be left out | The way solids are felt for, where that is not the move's own; null for the move's own. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:move_body_down(distance, options)`

Moves the player's body down through the room's mover, upward when the distance is negative (move body across).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, upward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids, as body moves. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:stays_in_state_this_update()`

Whether something of the game's keeps the player in the state they are in on this update, whatever their movement met or their input asked: only the state's own end still takes them out of it. Asked once they have moved.

**Gives** boolean.

#### `self:view_follows_slowly()`

How the view follows the player slowly on this update, when it does: as the state they are in says (view follows slowly), and as a game's player says beside it, for something of theirs that moves them whatever their state.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:try_body_across(distance, options, clears_way?)`

Tries a move of the player's body across without making it; what it reached counts as a made move's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the move would go, leftward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids. |
| `clears_way` | boolean; may be left out | Whether an active body power first clears the way, as a move of the player's own across does: what it breaks is broken, and stops the try no more. |

**Gives** tried: boolean, whether it was stopped, left_at_x: number, left_at_y: number: how the move would have gone, and where it would have left the player.

#### `self:is_stopped_outright_across(distance)`

Whether the stretch a move across by `distance` would carry the player's leading edge through holds a block that stops outright the bearer of a body power they have active (stops body powers).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The move, leftward when less than nothing; one of nothing reaches no block. |

**Gives** boolean: whether it does.

#### `self:try_body_down(distance, options, shaped_as_left?, shaped_as_top?, shaped_as_width?, shaped_as_height?, still_up?)`

Tries a move of the player's body down without making it; what it reached counts as a made move's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the move would go, upward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids. |
| `shaped_as_left` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `shaped_as_top` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `shaped_as_width` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `shaped_as_height` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `still_up` | boolean; may be left out | Whether a try of no distance is tried upward; otherwise downward. |

**Gives** tried: boolean, whether it was stopped, left_at_x: number, left_at_y: number: how the move would have gone, and where it would have left the player.

#### `self:meet_blocks_at(point_x, point_y)`

Says that the player's body met whatever block lies at `point` on this update: for a state that moves the body a way of its own, not through the room's mover, and feels for blocks point by point as a swing on a line does. A block there that acts on contact acts as one that stopped a move of the body does.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_x` | number | The point, in the room, by its whole pixel. Across. |
| `point_y` | number | The point, in the room, by its whole pixel. Down. |

#### `self:noted(result)`

Notes what a move of the body reached, and the tile that stopped it. A move reaching a block that stops speed up and down (stops vertical speed), made or only tried and whichever way it went, stops the player's speed up and down there and then, at each such block it reaches, and leaves them heading as they were: a move across made before the move down leaves that one only the pull of the blocks. It stops the update's gravity with it (fall), so that a speed stopped before the move down is still at rest after it.

| Given | Written as | What it is |
| --- | --- | --- |
| `result` | boolean, whether it was stopped | What the mover reported of the move. |

**Gives** boolean, whether it was stopped: the same report.

#### `self:blocks_stood_in()`

The blocks the player is in, for what a block does to whoever is in it: those down the middle column of their body at their feet, their middle and their head, whichever of the three the game counts for a body lying as theirs does (i body readings). A block beside that column, or one the body only lies against, is not one they are in; nor is a solid block, whatever of the body lies in it: only a block that is not solid acts on who is in it, and a solid one, a spike's included, acts on whoever meets it of the room's object places for one turn at each of the three it is found at, and is not one they are in there when none is free.

**Gives** table, a list of something of the game's own, to keep and to give back: the blocks, each once.

#### `self:blocks_met()`

The blocks the player's body met on this update: of each move stopped by terrain, the first tile its leading edge was stopped by, and what a state said it met. A solid block that acts on contact, as a spike does, acts on a player who met it so, and on no one who only lies against it.

**Gives** table, a list of something of the game's own, to keep and to give back: the blocks, each once.

#### `self:reaches(area_left, area_top, area_width, area_height)`

Whether the player reaches into `area`: their body lies in it, or a move of their body on this update was tried into it, though something beside it stopped them short of it. What is taken by being touched is touched so: a thing standing on a block is touched by a player who runs against that block.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | What may be touched, in room pixels. |
| `area_top` | whole number | What may be touched, in room pixels. |
| `area_width` | whole number | What may be touched, in room pixels. |
| `area_height` | whole number | What may be touched, in room pixels. |

**Gives** boolean: whether they do.

#### `self:moves_reached(area_left, area_top, area_width, area_height)`

Whether a move of the player's body on this update, made or only tried, was tried into `area`: whether the body's leading edge, where the move was tried, lay in it before anything stopped the move. A body that only lies in the area, having moved no edge into it on this update, has not.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | The area, in room pixels. |
| `area_top` | whole number | The area, in room pixels. |
| `area_width` | whole number | The area, in room pixels. |
| `area_height` | whole number | The area, in room pixels. |

**Gives** boolean: whether one was.

#### `self:is_on_ground()`

Whether the player stands on terrain or a solid.

**Gives** boolean.

#### `self:is_on_ground_in_form()`

Whether the player stands on terrain or a solid by the shape of the form they are in, where they are: for a form just taken, whose shape the body has only from their next update on, and whose fitting has already put them where it stands.

**Gives** boolean.

#### `self:is_held_up_where_they_stand()`

Whether the player's feet are in something that holds them up without being solid, as the surface of quicksand does. A fall asks this once it has moved: with the feet left in such a thing it has landed.

**Gives** boolean.

#### `self:stands_in_block_that_holds_up()`

Whether the player's feet are in a block that pulls down and yet holds up what stands in it, as quicksand does.

**Gives** boolean: whether they are.

#### `self:acts_now(block)`

Whether `block` acts on the player on this update: one that acts by a room object (acts by room object) does not while every one of the room's object places is held and it took none for them as the update began (blocks stood in): with no place free, there is no object to act.

| Given | Written as | What it is |
| --- | --- | --- |
| `block` | something of the game's own, to keep and to give back | A block the player is in, meets or stands on. |

**Gives** boolean: whether it does.

#### `self:feet_rect()`

The bottom row of the player's body.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:medium()`

The medium the player is moving in: the liquid their feet are in, when it hinders them and they have a medium of its name, and otherwise air. It is settled as it is first asked in an update, by the feet of the form they then have, and again whenever their form changes within the update.

**Gives** something of the game's own, to keep and to give back.

#### `self:apply_amount_rules()`

Applies the rules by which the player's amounts drain and fill (amount rules), each once, in the order written: as their movement of the update is settled, before the room's ongoing damage is taken, and not on an update their state holds the room still.

#### `self:came_down_at(speed)`

The speed the player last came down onto ground at, for a landing that is not on their feet. A state that brings the player down some other way than land says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed downward, in pixels an update. |

#### `self:moves(state)`

The move values of the state named `state`, in the medium the player is in: those that stand while they can do something, where the medium has any for it (moves with).

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | text | The name of the move values, as running moves. |

**Gives** something of the game's own, to keep and to give back: the values.

#### `self:ground_falls_toward()`

The way the ground under the player's feet falls: 1 where it falls away to the right, -1 where it falls away to the left, and 0 on level ground, in the air, and where no sloped ground lies under them. It is told by the ground under the two edges of their body, as far above and below their feet as a body of their width climbs.

**Gives** whole number: the way it falls.

#### `self:ground_row_near(x, row, reach)`

The highest row of solid ground in the column `x` within `reach` rows of `row` that has clear air above it; null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The column, in the room's pixels. |
| `row` | whole number | The row the feet rest above. |
| `reach` | whole number | How many rows above and below it are looked at. |

**Gives** whole number or nil: the row; null for none.

#### `self:free_heading()`

The heading a weapon's shot leaves along, for a player who aims by any angle; none, as a plain player gives, for one who aims the eight ways of aim direction. A shot fired along it goes at its weapon's own straight speed, with none of the player's movement added (shot velocity), so that it goes where it was aimed.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:aim_direction()`

Which way a shot leaves: one step across and one step down, each -1, 0 or 1.

**Gives** across: whole number, down: whole number.

#### `self:muzzles()`

Where the player's shots leave them, by stance, facing and aim, as their values give it (muzzles); none before their values are read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_muzzles(muzzles)`

Sets it: where the player's shots leave them, by stance, facing and aim, as their values give it (muzzles); none before their values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `muzzles` | something of the game's own, to keep and to give back | Where the player's shots leave them, by stance, facing and aim, as their values give it (muzzles); none before their values are read. |

#### `self:muzzle_point()`

Where a shot starts: at the place the player's values give for how they stand (running, or "standing" for all else), face and aim, and with none given at the edge of the body (muzzle at bodys edge).

**Gives** x: number, y: number.

#### `self:muzzle_at_bodys_edge()`

Where a shot starts with no place given for it: at the edge of the body it leaves from, a third of the way down it.

**Gives** x: number, y: number.

#### `self:enter_room(room)`

The player has come into a room: their values are read the first time, and their weapons are reset with the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room. |

#### `self:read_data_file(content)`

Reads the player's values from their data file in `content`, and what they keep of them, noting what was laid over the assets as they were read (layings).

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The room's content, the mods played with laid over it. |

#### `self:timelines()`

The timelines the player is shown by, by name (player visual); none before their values are read.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_timelines(timelines)`

Sets it: the timelines the player is shown by, by name (player visual); none before their values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `timelines` | something of the game's own, to keep and to give back | The timelines the player is shown by, by name (player visual); none before their values are read. |

#### `self:read_values(content)`

Takes from the player's values, once they are read, what they keep of them in forms of their own. A game that keeps more of its own values takes them here too, after its base.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The room's content, which the files the values name are read from. |

#### `self:on_ready()`

Called once, the first time the player enters a room, after their values are loaded.

#### `self:on_entered_room(room)`

Called each time the player enters a room, the first time after on ready.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room entered, before the player is put where they arrive in it (arrive). |

#### `self:announces_item_later(item, announced)`

Whether `item`, just taken, is announced (`announced`, with its type's message) only once the player is done taking it, the player then announcing it: its pickup ends at once, and what the player does on taking it plays out before its sound and message. No by default: the item is announced as it is taken, and its pickup ends once its message has been shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `item` | item | The item taken. |
| `announced` | something of the game's own, to keep and to give back | How it is announced. |

**Gives** boolean: whether the player announces it themselves, later.

#### `self:collect_equipment(equipment)`

Takes the equipment an item grants as it is taken. Plainly it is the player's at once; a game whose equipment becomes its player's later holds it back here.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment's name. |

#### `self:on_item_collected(item?)`

Called as an item becomes the player's: what it grants is theirs, and its message, if it has one, has yet to be shown. `item` is the item taken, still showing; none where nothing in the room was taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `item` | item; may be left out | The item taken; null where nothing in the room was. |

#### `self:on_item_pickup_ended()`

Called as an item's pickup ends: its message has been shown, and the update it was collected on goes on.

#### `self:resume_sounds_after_silence()`

Asks again for the sounds of what the player is doing, after something cut off every sound: called as play resumes once the messages that cut them off have handed back, and by a game's own screens that cut them off.

#### `self:is_seen_doing(doing)`

Whether the player is doing what `doing` names, by one of the game's names for what a look may ask they are doing, as running: for a look alone, which nothing of play asks.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | text | The name asked about. |

**Gives** boolean: whether they are.

#### `self:charge_shown()`

The visual that shows the charge the player's weapon gathers, at its muzzle, the one in front of those that do; none while no charge shows: for a look alone, which nothing of play asks.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:visuals()`

The visuals of the player's body and of the weapon's charge, in the order they are drawn, those hidden now among them: what a mod's look is handed the pictures of. None for a player that does not say which are theirs.

**Gives** something of the game's own, to keep and to give back.

#### `self:arrive(place_x, place_y, velocity_x, velocity_y, facing)`

Puts the player where they arrive in a room, with the speed and facing they arrive with.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The middle of their body, in the room. Across. |
| `place_y` | number | The middle of their body, in the room. Down. |
| `velocity_x` | number | Their speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Their speed across and down, in pixels an update. Down. |
| `facing` | one of "left", "right" | The way they face. |

#### `self:begin_unplayed_update()`

Begins an update the player does not play, as one a room's sequence holds them through: what their body reaches and meets is counted afresh, as on any update, for whatever moves them on it.

#### `self:on_update_begun()`

An update of the player's has begun with what they are told in it (input), before anything else of it is played. Plainly nothing.

#### `self:count_moves_afresh()`

Starts the update's count of what the player's body has reached and met: nothing yet.

#### `self:begin_update(input)`

Plays the first part of an update, which comes before the room's enemies act: weapons fire from the state, the place and the aim the last update left the player in, and then the input is asked what it wants of that state.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player wants on this update, as the game settled it for play. |

#### `self:move_from_outside(offset_x, offset_y, at_once)`

Moves the player by `offset` at the word of something outside them, as an enemy that carries or pushes them does. While their own move of this update is still to come the offset is given to it ( block move): they are not moved now, and what comes between, the enemies that take their turns later among them, meets them where they were. At any other time, with them not being played or already moved, they are moved at once, as far as `at_once` lets them go. Given to the move to come, each way it gives takes the place of what was given that way before, a block's carry or another's push: the player has one such move each way, which the last to set it decides.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset_x` | number | How far across and down; a part that is nothing gives nothing that way. Across. |
| `offset_y` | number | How far across and down; a part that is nothing gives nothing that way. Down. |
| `at_once` | something of the game's own, to keep and to give back | What stops them when they are moved at once; not used when it is given to the move to come. |

#### `self:attacks_now()`

Whether this update's attack is played: whether the state the player is in can attack, unless the game's player says otherwise, as one does that still owes a shot from the state it has just left.

**Gives** boolean.

#### `self:holds_own_movement()`

Whether the game holds the player's own movement still on this update: their state answers their input, its changes of state and form among it, but its own movement, and another's in its place, does not run, and they stay where they are with the speeds they have, the state's own time going on as under a throw (while moved in its place). A throw still carries them: what is held still is only their ordinary movement and not a knockback's. None of the engine's own: a game's player says so, as one may who holds time still about their own control.

**Gives** boolean.

#### `self:finish_update()`

Plays the rest of an update, which comes after the room's enemies have acted: the player moves as the state they are in, settles, and whatever change is due takes effect; then active body powers hit what the body touches.

#### `self:moved_as()`

The state the player last moved as: what they were doing through the latest update's movement, whatever they have become since. Nothing before their first.

**Gives** player_state or nil.

#### `self:set_moved_as(moved_as?)`

Sets it: the state the player last moved as: what they were doing through the latest update's movement, whatever they have become since. Nothing before their first.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_as` | player_state; may be left out | The state the player last moved as: what they were doing through the latest update's movement, whatever they have become since. Nothing before their first. |

#### `self:moved_with_momentum()`

Whether the latest update's movement left the player with momentum, whatever what their input then asked of their state has done to it since: what a game times by that movement reads it, as a run may its stride.

**Gives** boolean.

#### `self:set_moved_with_momentum(moved_with_momentum)`

Sets it: whether the latest update's movement left the player with momentum, whatever what their input then asked of their state has done to it since: what a game times by that movement reads it, as a run may its stride.

| Given | Written as | What it is |
| --- | --- | --- |
| `moved_with_momentum` | boolean | Whether the latest update's movement left the player with momentum, whatever what their input then asked of their state has done to it since: what a game times by that movement reads it, as a run may its stride. |

#### `self:take_early_move(state)`

What the move `state` made in the first part of this update answered (moves before enemies); null when it answered nothing, or made none because the player was put in it since.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state whose turn to move them it now is. |

**Gives** player_state or nil: the answer; null for none.

#### `self:take_asked(state)`

What this update's input asked of `state`, which is about to move the player. A state the player was put into since the input was asked was asked nothing: it carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state the player is in now. |

**Gives** player_state or nil: another state, `state` itself to carry on, or null when the input asked for nothing.

#### `self:settle_after_moving()`

Settles the player where this update's movement left them, before any change of state takes effect: they stand on what is under them, land, are moved by the blocks they are in, splash, and take the room's ongoing damage. A hurt taken here interrupts them on this same update.

#### `self:speed_across_as_update_began()`

The player's speed across as this update began, before the blocks they are in did anything to it: what the input is weighed against where the game decides a pose by the player's momentum before its blocks take it, as the cartridge's input handling comes before the reactions of the blocks Samus is in ($90:E90F, $94:9B60).

**Gives** number.

#### `self:set_speed_across_as_update_began(speed_across_as_update_began)`

Sets it: the player's speed across as this update began, before the blocks they are in did anything to it: what the input is weighed against where the game decides a pose by the player's momentum before its blocks take it, as the cartridge's input handling comes before the reactions of the blocks Samus is in ($90:E90F, $94:9B60).

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_across_as_update_began` | number | The player's speed across as this update began, before the blocks they are in did anything to it: what the input is weighed against where the game decides a pose by the player's momentum before its blocks take it, as the cartridge's input handling comes before the reactions of the blocks Samus is in ($90:E90F, $94:9B60). |

#### `self:tried_to_move_across()`

Whether a move of the player's own across on this update set out to go anywhere, what carries them included. One of nothing, as a player at rest makes, meets no wall beside them: the cartridge tries no collision for a move of nothing ($94:971E), so what is touched by being run into is not touched by one who stands against it.

**Gives** boolean.

#### `self:set_tried_to_move_across(tried_to_move_across)`

Sets it: whether a move of the player's own across on this update set out to go anywhere, what carries them included. One of nothing, as a player at rest makes, meets no wall beside them: the cartridge tries no collision for a move of nothing ($94:971E), so what is touched by being run into is not touched by one who stands against it.

| Given | Written as | What it is |
| --- | --- | --- |
| `tried_to_move_across` | boolean | Whether a move of the player's own across on this update set out to go anywhere, what carries them included. One of nothing, as a player at rest makes, meets no wall beside them: the cartridge tries no collision for a move of nothing ($94:971E), so what is touched by being run into is not touched by one who stands against it. |

#### `self:tile_stood_on()`

The one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_tile_stood_on(left?, top?, width?, height?)`

Sets it: the one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this. |
| `top` | whole number; may be left out | The one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this. |
| `width` | whole number; may be left out | The one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this. |
| `height` | whole number; may be left out | The one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this. |

#### `self:on_landed()`

Called as the player comes down onto the ground. The engine's player leaves its landing effect at its feet, if its scene names one.

#### `self:on_movement_settled()`

Called as the player's movement of the update is settled, once they have splashed and before the room's ongoing damage and any change of state the movement met: what of the game's player follows from where the movement left them goes then, as lava may end a boosted run before the fall the run met is taken up.

#### `self:before_state()`

Called at the start of each update, before weapons fire and the input is asked.

#### `self:before_moving()`

Called as the second part of each update begins, after the room's enemies have acted and before the player moves.

#### `self:after_state()`

Called at the end of each update, after the player's state, weapons, body powers and ongoing damage.

#### `self:choose_state(current)`

Lets a game's player ask for a state of its own. Called at the start of each update, before the player moves, with the state the player is in; returns the state the input asks for, which is entered once this update's movement is done unless something outranks it, or null to leave the asking to the state itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in, which is not asked itself where this answers. |

**Gives** player_state or nil: the state asked for; null for none.

#### `self:entering(from, to, unasked)`

Called as the player, having moved with nothing ended, interrupting or met, is about to be in `to`: the state their input asked for, the state they do unasked, or `from` itself when they carry on. A game whose player does something of its own at that moment does it here, and returns the state to be in.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player moved as. |
| `to` | player_state | The state they are about to be in. |
| `unasked` | boolean | Whether this update's input asked for nothing. |

**Gives** player_state: the state to be in.

#### `self:after_view()`

Called once the view has followed the player on an update of play, before the room's sequences play: what a game's player does after the view has seen where they are, it does here. The view follows from where it saw them on its next update, as if a move made here had been made on that one.

#### `self:step_after_view()`

Has the player do what they do once the view has followed them (after view).

#### `self:entering_from(from, to, unasked)`

Tells the game's player that they are about to be in a state, and gives the state to be in.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player moved as. |
| `to` | player_state | The state they are about to be in. |
| `unasked` | boolean | Whether this update's input asked for nothing. |

**Gives** player_state: the state to be in.

#### `self:leaving(from, to)`

Called as the player leaves `from` for `to`, whatever takes them there: what their input asked for, what their movement met, or something that interrupts them. The state has been admitted, and neither has `from` been left nor `to` entered. A game does here what passing between two of its states does to its player however it comes about; what only an asked change does, and whatever names another state, is entering's.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player is still in. |
| `to` | player_state | The state admitted, which they are entered in next. |

#### `self:admit_and_tell(asked)`

Admits a state asked for (admit) and tells the game's player of the change it makes.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | something of the game's own, to keep and to give back | The state the state machine is about to move to. |

**Gives** something of the game's own, to keep and to give back: the state to enter; the one the player is in where they stay.

#### `self:jump_gathered(jump)`

Called as a jump from the ground has gathered itself and is about to rise in the stance it began in. A game whose player does something else at that moment returns the state to be in instead, which takes effect as a state's own end does; null to jump.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump` | jumping_state | The jump, in the stance it began in. |

**Gives** player_state or nil: the state to be in instead; null to jump.

#### `self:after_gathering(jump)`

Tells the game's player that a jump has gathered itself, and gives the state to be in instead, if any.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump` | jumping_state | The jump whose gathering is over. |

**Gives** player_state or nil: the state to be in instead; null to jump.

#### `self:asked_of(state)`

What the player's input asks of `state`: the game's own answer, and failing that the state's. While the input is locked from the state (is input locked from state) the state is not asked: it is kept as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state the player is in. |

**Gives** player_state or nil: the state asked for, the same one to carry on in it, or null where nothing is asked.

#### `self:is_input_locked_from_state()`

Whether what the player's input asks of the state they are in goes unasked: they go on in it as they are, and it still moves them by what is held, for something that locks the player's pose against their input. The lock outlasts what set it, until something lets the input ask again (unlock input to state): a throw that runs out, or a jump buffer armed by a landing or a turn's end that is taken, each of which gives their input back.

**Gives** boolean.

#### `self:set_is_input_locked_from_state(is_input_locked_from_state)`

Sets it: whether what the player's input asks of the state they are in goes unasked: they go on in it as they are, and it still moves them by what is held, for something that locks the player's pose against their input. The lock outlasts what set it, until something lets the input ask again (unlock input to state): a throw that runs out, or a jump buffer armed by a landing or a turn's end that is taken, each of which gives their input back.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_input_locked_from_state` | boolean | Whether what the player's input asks of the state they are in goes unasked: they go on in it as they are, and it still moves them by what is held, for something that locks the player's pose against their input. The lock outlasts what set it, until something lets the input ask again (unlock input to state): a throw that runs out, or a jump buffer armed by a landing or a turn's end that is taken, each of which gives their input back. |

#### `self:lock_input_from_state()`

Locks what the player's input asks of their state (is input locked from state).

#### `self:unlock_input_to_state()`

Lets the player's input ask of their state again.

#### `self:stops_as_asked()`

What the state this update's input asked for holds still from the asking (stops as it is asked): nothing when nothing was asked. The room reads it once the update's first part has been played.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `self:stops()`

What the player holds still in the room: what the state they are in does (stops), and whatever a game's player holds still besides, through whatever state they are in.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `self:give_way_as_update_begins()`

Lets the state the player is in play its part as an update of play begins (as update begins), and puts the player in the state it gives way to, if it does. Play calls this before it decides anything of the update, and so before the update's first part (begin update). Returns whether the room's opening of this update still waits: a state gave way that holds it as it does (holds opening as it gives way).

**Gives** boolean: whether the room's opening still waits on this update.

#### `self:interrupt(state)`

Interrupts the player with `state` from outside: they are put into it when they have next moved as the state they are in, ahead of whatever that movement met and whatever their input asked for. Asked for before they move on an update, it has waited nothing when it is taken; asked for once they have moved, it waits for their movement on the next and has waited an update by then.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state to be put in, which takes the place of any other waiting. |

#### `self:withdraw_interruption(state)`

Withdraws `state` if it is still waiting to interrupt the player (interrupt): for whoever asked for it, when what the player does before it is taken undoes the asking. Anything else waiting stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The very state that was given to interrupt, not one like it. |

#### `self:take_interruption(from, asked?)`

Takes the state waiting to interrupt the player, who has just moved as `from`, leaving none waiting. Null when none was, when `from` holds it off for another update, when it interrupts no longer (still interrupts): it has waited too long, or gives way to what this update's input asked of `from`, `asked`; or when it waits out what they are doing (waits out), which leaves it waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player has just moved as. |
| `asked` | player_state; may be left out | What the input asked of it: another state, itself, or null for nothing. |

**Gives** player_state or nil: the state that interrupts; null for none.

#### `self:wait_to_attack()`

Passes an update in a state the player cannot attack in: the wait between their shots counts down all the same. A game with states in which it stands still says so here.

#### `self:attack(input)`

Uses the player's weapons for one update. A game whose player attacks in ways of its own does so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player wants on this update. |

#### `self:change_state(state)`

Puts the player into `state` now. Whatever was waiting to interrupt them is dropped, and a throw carrying them, or anything else moving them in their state's place, is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state asked for; the form it is entered in is still fitted, so the player may end in another. |

#### `self:hold()`

Takes hold of the player: they stay where they are put until released.

#### `self:conditions()`

The conditions the player is in: what is done to them that lasts a while and takes something from them.

**Gives** something of the game's own, to keep and to give back.

#### `self:use_station(facing_out?, over_what_they_do?)`

Holds the player at a station until released.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_out` | boolean; may be left out | Whether the player turns to face out of the screen while held. |
| `over_what_they_do` | boolean; may be left out | Whether the hold is laid over what they were doing, which is kept beneath it and goes on as they are let go (cover with); otherwise letting go puts them in the state at rest. |

#### `self:turn_to_face_out()`

Turns the player to face out of the screen where they stand, as a station they stand in turns them: into the game's own body for it, with what that turn does to their place. Let go so, they are at rest as the game has one facing out (state at rest).

#### `self:release()`

Gives the player back control after being held or at a station: in what they were doing, where the hold kept it (hold as they are), and otherwise in the state at rest.

#### `self:state_at_rest()`

The state the player is in when nothing else has hold of them: on the ground or in the air, upright or in the form they are already in.

**Gives** player_state: the state.

#### `self:steer(moves, heading?)`

Changes the player's own speed across for one update on the ground by `moves`. Steered, the speed gains, and the top speed replaces a speed that reads as past it. Unsteered or reversing, it slows, and a speed slowed past rest is at rest and steered again; one slowed exactly to rest keeps its condition for one update more. The speed then carries the player the way they travel.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |
| `heading` | one of "left", "right"; may be left out | The way the player is headed when that is not the way they face, as walking backwards. |

#### `self:steered_over_slopes(speed, moves, way)`

A speed after one update on the ground by move values that a slope changes (changes on slopes). Steered, it gains up to the top speed, and one already past it loses the slowing each update until it is there; unsteered or reversing it slows. Then, moving, it gains the slope's share where the player travels down sloped ground, up to the most a slope gives, and loses it where they travel up. A player at rest is not set moving by a slope.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |
| `way` | one of "left", "right" | The way the speed carries them. |

**Gives** number: the speed's size.

#### `self:way_carried(heading?)`

The way the player's own speed across carries them.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | one of "left", "right"; may be left out | The way the player is headed, reversed while they reverse; null for the way they travel. |

**Gives** one of "left", "right": the way.

#### `self:steer_in_air(moves)`

Changes the player's own speed across for one update in the air by `moves`. Only a reversal slows there: steered or unsteered, the speed gains. Returns whether the top speed replaced it.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |

**Gives** boolean: whether it did.

#### `self:gained(speed, moves)`

A speed after one update's gain, the top speed in its place when it reads as past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `moves` | something of the game's own, to keep and to give back | What gives the gain and the top speed. |

**Gives** speed: number, capped: boolean: the speed, and whether the top speed took its place.

#### `self:slowed_to_rest(speed, moves)`

A speed after one update's slowing; slowed past rest, it is at rest and the player is steered again.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `moves` | something of the game's own, to keep and to give back | What gives the slowing. |

**Gives** number: the speed's size.

#### `self:carry_across(speed, heading?)`

Sets the player's own speed across to a size, carried the way they travel.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `heading` | one of "left", "right"; may be left out | The way the player is headed, reversed while they reverse; null for the way they face. |

#### `self:come_to_rest()`

Brings the player's own speed across to rest and makes them steered. A dash is left as it is.

#### `self:turn_around()`

Turns the player to face the other way. Their dash's speed is added into their own, which goes on carrying them the old way, reversing, until it is slowed to rest.

#### `self:stop_across()`

Stops the player's movement across, dash and momentum included, and makes them steered.

#### `self:clear_speed_across()`

Brings the player's own speed across to rest, makes them steered and leaves no dash speed. Their momentum is left as it is, for whatever ends it.

#### `self:dash_across()`

The dash as a speed across: its speed in the way the player's own speed goes, which at rest is the way they travel; less than nothing leftward. What carries the player another way carries their dash that way.

**Gives** number.

#### `self:speed_across()`

How far the player moves across this update: their speed, and their dash on top of it (dash across).

**Gives** number.

#### `self:fall()`

Adds the medium's gravity to the player's speed: to a fall, up to the fastest they fall; to a rise, however far it takes it, which leaves a rise slowed to rest or past it for the state to turn into a fall; and to the speed of a player adrift as to a rise. Nothing on an update whose moves have reached a block that stops speed up and down (stops vertical speed), after it was reached.

#### `self:gravity_now()`

The gravity of the medium the player is in, as a pull an update: nothing once a move of this update has reached a block that stops speed up and down (stops vertical speed), which stops the player's gravity with their speed. For a movement of a game's own that gathers speed by gravity.

**Gives** number.

#### `self:after_gravity(speed, medium)`

The player's speed downward after one update of `medium`'s gravity: how it gains, and where the gain stops, is the game's to say.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Their speed downward. |
| `medium` | something of the game's own, to keep and to give back | What they move in. |

**Gives** number: the speed downward after it.

#### `self:launch_speed(off_wall, form)`

The upward speed a jump from the ground, or off a wall, starts with now, for a body launched in `form`. It is that of the medium the lowest row of that body lies in, about the player's middle, asked afresh: the body a jump is made in is not as tall as the one that stood, so its feet can be clear of a shallow liquid the standing feet were in, and the jump is then one through air.

| Given | Written as | What it is |
| --- | --- | --- |
| `off_wall` | boolean | Whether it is a jump off a wall; otherwise from the ground. |
| `form` | text | The form the body is launched in, by its name. |

**Gives** number: the speed, upward more than nothing.

#### `self:move_across_by_speed(by_dash_alone?)`

Moves the player across by their speed and dash. On the ground they climb slopes, which take their share of the move; the state they are in then presses them to the ground (press to ground). Meeting a wall stops them and ends their momentum.

| Given | Written as | What it is |
| --- | --- | --- |
| `by_dash_alone` | boolean; may be left out | Whether only a dash's speed carries the player this update, their own speed left as it is. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:move_across_at(speed)`

Moves the player across by `speed`, leftward when it is negative, as their own speed and dash move them (move across): slowed as they are slowed, and stopped at a wall, which ends their momentum. What carries the player by their speed and dash another way than those would go moves them so: a throw carries both the way they are thrown.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update, before the liquid and whatever clings to them slow it. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:move_across_by(reach)`

Moves the player across by a distance, leftward when it is negative, whatever their speed: every move of their own across is one of these. Slopes ahead take their share of it, an active body power clears the way first, and the body moves as the game has it move. A state that moves the player by a speed of its own, and not their speed across, moves them so.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | number | How far they set out to go, before slopes and before what a block carries them by. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:take_block_pull()`

Takes what a block that pulls gave the player to go down by this update, to be part of the move being made: the player's own moves down take it themselves, and a state that moves the player up or down by a distance of its own adds it to that distance.

**Gives** number: how far down it is; 0 for no pull.

#### `self:move_by_given_alone()`

Moves the player by what they were given to move by up or down on this update alone, from rest, for a state in which that outranks their own speed, as a bouncing low form goes by sand's pull and not by its rebound: their speed up and down is let go, and a move given downward goes a pixel further, as a press to the ground does.

**Gives** move: boolean, whether it was stopped or nil, downward: boolean or nil: how the move went, and whether it was down, so that what stopped it is ground; null when nothing was given that way, and nothing is moved.

#### `self:move_by_given()`

Moves the player by what they were given to move by up or down on this update, and by nothing of their own speed, which is kept: for an update on which their speed does not move them, as the first of a jump. A move given downward goes a pixel further, as a press to the ground does.

**Gives** move: boolean, whether it was stopped or nil, downward: boolean or nil: how the move went, and whether it was down, so that what stopped it is ground; null when nothing was given that way, and nothing is moved.

#### `self:on_shot_ended(shot)`

Called as one of the player's own shots ends where it is, leaving what its ending leaves: stopped by terrain, spent on what it struck, or run out. One that only leaves the room, or is spent as a dud, is not told. A game in which that changes something of the player says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | shot | The shot, still in the room where it ends. |

#### `self:turn_shot(shot, across, down)`

Something one of the player's shots hit has turned it another way: the player is told (on shot turned), and then the shot, which says what becomes of it (on turned).

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | shot | The shot, where it was turned and not yet sent on. |
| `across` | whole number | -1 for left, 1 for right, 0 for neither. |
| `down` | whole number | -1 for up, 1 for down, 0 for neither. |

#### `self:on_fired(weapon, shots)`

Called as a shot of `weapon` has been launched from the player's weapons, with the projectiles it launched, which count in their pool by now (shot pools) and have not yet had a turn. A game in which firing changes something of the player, or of the shot as it starts, says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | something of the game's own, to keep and to give back | The weapon fired. |
| `shots` | table, a list of shot | The projectiles of the one shot, already in the room. |

#### `self:on_shot_turned(shot)`

Called as something a shot of the player's has hit turns it another way (i turns shots), before the shot is launched anew that way or says what else becomes of it. A game in which a turned shot sets off otherwise than a fired one says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | shot | The shot, where it was turned and not yet sent on. |

#### `self:on_leaving_room(room)`

Called as the room the player is in is left, before they are taken out of it: their shots are still in it, and go with it. A game in which something of them outlasts the room says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room being left, still whole. |

#### `self:on_body_moved(across, asked, moved)`

Called each time the player's own movement has moved their body along one axis: how far it set out to go, negative leftward or upward, and how far it went. A game that keeps a record of their moves keeps it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | boolean | Whether the move was across; otherwise up or down. |
| `asked` | number | How far it set out to go. |
| `moved` | number | How far it went before anything stopped it. |

#### `self:shot_velocity(weapon, own_x, own_y, across, down)`

The speed a shot of `weapon` leaves at, fired the way given (-1, 0 or 1 across and down) with `own` as its own speed, for a weapon whose shots inherit the player's movement: what a shot inherits is the game's rule.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | something of the game's own, to keep and to give back | The weapon fired. |
| `own_x` | number | The shot's own speed. Across. |
| `own_y` | number | The shot's own speed. Down. |
| `across` | whole number | The way it is fired across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way it is fired up or down: 1 down, -1 up, 0 neither. |

**Gives** x: number, y: number: the speed it leaves at.

#### `self:move_down_by_speed()`

Moves the player down by their speed, upward when it is negative.

**Gives** boolean, whether it was stopped: how the move went.

#### `self:move_down_by(distance, clears_way?)`

Moves the player down by a distance, upward when it is negative, whatever their speed: every move of their own up or down is one of these. A move of some distance that no solid stopped ends the hold sloped ground had taken of them.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, negative upward. |
| `clears_way` | boolean; may be left out | Whether an active body power first clears the way, as a move by the player's own speed does. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:press_to_ground()`

Presses a player on the ground down onto it once they have moved across: down by as far as they set out to move across this update and one pixel more, stopping at ground. Returns whether ground stopped them; when it did not they have walked off it, and are already that far down. A body power that clears its way clears the press's too, so ground it breaks does not stop them. A block that pulls takes the place of the press: the player goes down by what it gave them this update as one standing still does (standing sink), and is on the ground if that was stopped or the block holds them up. A player standing in something that holds them up without being solid and gives them no pull is pressed as any player is, and held by it where the press reaches it, as the cartridge's press meets quicksand's surface ($84:B4C4).

**Gives** boolean: whether ground stopped them.

#### `self:press()`

The press itself (press to ground), saying both whether the player is on the ground after it and whether the move it made was stopped. The two differ for a player something takes upward: they stand as they stood, on the ground, and the move up is stopped only by what is above them. What goes by whether the player's move met anything, as a throw kept low does, asks the second.

**Gives** on_ground: boolean, stopped: boolean: whether they are on the ground after it, and whether the move was stopped.

#### `self:press_once()`

The press itself, before what it found is taken as the player's (press).

**Gives** on_ground: boolean, stopped: boolean: whether they are on the ground after it, and whether the move was stopped.

#### `self:press_held_by_surface(distance)`

How far a press down by `distance` goes when it carries the bottom row of the player's body into a block that pulls down and yet holds up what stands in it, as quicksand's surface does, though it is not solid: the press lands there, held to the block's limit for one standing still (standing limit) and by the whole of it for one on the way up or down, as one a knockback throws is. Null for a press that reaches no such block.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the press would go down; nothing or less reaches no block. |

**Gives** number or nil: how far the press goes; null where no such surface holds it.

#### `self:over_slopes(distance)`

A distance across after the slopes ahead have taken their share of it. A player with no speed up or down, about to carry the leading edge of their body into sloped ground, moves only the share of the distance each such slope lets through, at each slope in turn, one that lets the whole of it through among them; where the game's rules say so the distance is counted in 256ths of a pixel, the finer part dropped (slope shares counted in256ths). Every move of the player's own across takes it (move across by), and so does one a game's player makes besides, by the body they have as it is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far they set out to go, leftward when less than nothing. |

**Gives** number: the distance left.

#### `self:goes_down_under_gravity()`

Whether the player's move under gravity (move down under gravity) would carry them downward now: by the speed they have and what they were given to go down by this update, together, and at rest too. It is the way of the move made that says what stops it, and not the player's own speed: ground stops a move downward, and so lands a player who rises by their own speed while a block pulls them down faster; a ceiling stops a move upward. A state that lands the player or ends their rise asks this before it moves them.

**Gives** boolean.

#### `self:move_down_under_gravity(keeps_speed_when_stopped?)`

Moves the player down by the speed they have, upward when it is negative, and lets gravity act on that speed for the next update. Stopped by a floor or a ceiling, their speed up and down is at rest. What holds the body up without being solid stops no move, but a move down that leaves the feet in it is stopped there all the same, the move kept, as on quicksand's surface; one on the way up passes through it, whatever a pull takes them down by.

| Given | Written as | What it is |
| --- | --- | --- |
| `keeps_speed_when_stopped` | boolean; may be left out | Whether a floor or ceiling that stops the move leaves the speed as gravity left it. |

**Gives** boolean, whether it was stopped: how the move went.

#### `self:steer_and_move_in_air(moves)`

Steers the player for one update in the air by `moves` and moves them across. Steered with neither direction held, they stop across at once and do not move across this update: no move across is made at all, so whatever they were given to move by across (move from outside, a block that carries) is lost with it. Unsteered or reversing, they carry on. Returns the move, or null when there was none.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |

**Gives** boolean, whether it was stopped or nil: how the move across went; null where none was made.

#### `self:steer_afresh()`

Sets the player's steering afresh as they take up a stance in the air: unsteered while a dash still carries them, and otherwise steered. Their speed is left as it is.

#### `self:note_held(input)`

Notes what is held on an update the player does not play, as a screen laid over play passes it by: whether the jump was held is taken from it for their next update of play, and how long it has been held stands as it was. So a jump held as play is taken up again goes on counting from where it stood, whatever was let go and pressed meanwhile.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What is held on that update. |

#### `self:count_held_while_shown(input)`

Counts what is held on an update the player is shown and does not play, as a passage between rooms shows them on its waits and its fades: how long the jump has been held goes on counting, as at the end of an update of play, and what of the game's player goes on as they are drawn goes on (while shown unplayed).

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What is held on that update. |

#### `self:while_shown_unplayed()`

Called on each update the player is shown and does not play (count held while shown): what of the game's player goes on as they are drawn goes on then too, as the effects of their own that they count down.

#### `self:clear_way(across, down)`

Delivers the hit of each body power that clears its way (clears way) to the blocks in the way of a move, before the player makes it: a body that is a weapon breaks what it can as it meets it, and is not stopped by what it breaks.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | How far the move goes across, leftward when less than nothing. |
| `down` | number | How far it goes down, upward when less than nothing. |

#### `self:is_within_reach_of_wall(side, reach)`

Whether a wall lies within `reach` pixels of the player's body on the given side. Sloped ground that holds things up by their middle is no wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side of the player the wall would be on. |
| `reach` | whole number | How far from the body's edge it may be, in pixels. |

**Gives** boolean: whether one does.

#### `self:aim_is_held()`

Whether the input holds anything that aims the weapon. A game with aiming actions of its own counts them here.

**Gives** boolean.

#### `self:aim_from_input()`

Sets the player's aim from what is held, by the game's own rule for it.

#### `self:states()`

The state machine, once the player has entered a room.

**Gives** the name of the state it is in.

#### `self:move_by_what_blocks_left()`

Moves the player by whatever the blocks gave them to move by this update that their state made no move of: a state that moved them neither across nor down is carried and pulled all the same, by a move of its own, and one with no speed up or down is pulled as one standing still is.

#### `self:note_blocks_stood_in()`

Notes what the blocks the player is in give them to move by on this update ( block move): one that carries, across, and one that pulls, down; of several, the last of them from their feet up, as the blocks the player is in are asked in turn, each giving them what it gives in place of what the one before gave. What such a block does to their speed and their momentum it does now.

#### `self:is_stopped_outright_below(distance)`

Whether a move down by `distance` would leave the bottom row of the player's body, or a move up its top row, in a block that stops outright the bearer of a body power they have active (stops body powers).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The move, upward when less than nothing. |

**Gives** boolean: whether it would.

#### `self:values_field()`

What the data file gave the player, read as they first enter a room and again when what is laid over the assets changes; null until then.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_values_field(values_field?)`

Sets it: what the data file gave the player, read as they first enter a room and again when what is laid over the assets changes; null until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_field` | something of the game's own, to keep and to give back; may be left out | What the data file gave the player, read as they first enter a room and again when what is laid over the assets changes; null until then. |

#### `self:room_field()`

The room the player is in, or was last in; null until they have entered one.

**Gives** room or nil.

#### `self:set_room_field(room_field?)`

Sets it: the room the player is in, or was last in; null until they have entered one.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_field` | room; may be left out | The room the player is in, or was last in; null until they have entered one. |

#### `self:states_field()`

What holds the state the player is in; null until they have entered a room.

**Gives** the name of the state it is in or nil.

#### `self:body_field()`

What they move through terrain with, their scene's or one made for them; null until they have entered a room.

**Gives** text, the name of the part or nil.

#### `self:set_body_field(body_field?)`

Sets it: what they move through terrain with, their scene's or one made for them; null until they have entered a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_field` | text, the name of the part; may be left out | What they move through terrain with, their scene's or one made for them; null until they have entered a room. |

#### `self:hurtbox_field()`

What hits land on, their scene's or one made for them; null until they have entered a room.

**Gives** text, the name of the part or nil.

#### `self:set_hurtbox_field(hurtbox_field?)`

Sets it: what hits land on, their scene's or one made for them; null until they have entered a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurtbox_field` | text, the name of the part; may be left out | What hits land on, their scene's or one made for them; null until they have entered a room. |

#### `self:input_field()`

The input of the update being played, or of the last one played.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_input_field(input_field)`

Sets it: the input of the update being played, or of the last one played.

| Given | Written as | What it is |
| --- | --- | --- |
| `input_field` | something of the game's own, to keep and to give back | The input of the update being played, or of the last one played. |

#### `self:invincible()`

The updates left for which the player cannot be hurt.

**Gives** whole number of updates left.

#### `self:set_invincible(invincible)`

Sets it: the updates left for which the player cannot be hurt.

| Given | Written as | What it is |
| --- | --- | --- |
| `invincible` | whole number of updates left | The updates left for which the player cannot be hurt. |

#### `self:invincible_held()`

Whether that count is to be given an update more once the next update has counted it down (hold invincible an update).

**Gives** boolean.

#### `self:set_invincible_held(invincible_held)`

Sets it: whether that count is to be given an update more once the next update has counted it down (hold invincible an update).

| Given | Written as | What it is |
| --- | --- | --- |
| `invincible_held` | boolean | Whether that count is to be given an update more once the next update has counted it down (hold invincible an update). |

#### `self:medium_field()`

The medium settled for this update; null when it is to be asked for afresh (medium).

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_medium_field(medium_field?)`

Sets it: the medium settled for this update; null when it is to be asked for afresh (medium).

| Given | Written as | What it is |
| --- | --- | --- |
| `medium_field` | something of the game's own, to keep and to give back; may be left out | The medium settled for this update; null when it is to be asked for afresh (medium). |

#### `self:added_ongoing()`

The ongoing damage added this update by what touches the player, in hundredths of a point (add ongoing damage).

**Gives** whole number.

#### `self:set_added_ongoing(added_ongoing)`

Sets it: the ongoing damage added this update by what touches the player, in hundredths of a point (add ongoing damage).

| Given | Written as | What it is |
| --- | --- | --- |
| `added_ongoing` | whole number | The ongoing damage added this update by what touches the player, in hundredths of a point (add ongoing damage). |

#### `self:held_ongoing()`

The ongoing damage gathered while the state the player is in holds it (holds ongoing damage), in hundredths of a point.

**Gives** whole number.

#### `self:set_held_ongoing(held_ongoing)`

Sets it: the ongoing damage gathered while the state the player is in holds it (holds ongoing damage), in hundredths of a point.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_ongoing` | whole number | The ongoing damage gathered while the state the player is in holds it (holds ongoing damage), in hundredths of a point. |

#### `self:values_loaded()`

Whether the player has been set up from their values, which is done once, in the first room they enter.

**Gives** boolean.

#### `self:set_values_loaded(values_loaded)`

Sets it: whether the player has been set up from their values, which is done once, in the first room they enter.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_loaded` | boolean | Whether the player has been set up from their values, which is done once, in the first room they enter. |

#### `self:readings_field()`

How the game reads the player's speed against its limits; null until they have entered a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_readings_field(readings_field?)`

Sets it: how the game reads the player's speed against its limits; null until they have entered a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `readings_field` | something of the game's own, to keep and to give back; may be left out | How the game reads the player's speed against its limits; null until they have entered a room. |

#### `self:body_readings()`

How the game reads which blocks the player's body is in; null until they have entered a room.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_body_readings(body_readings?)`

Sets it: how the game reads which blocks the player's body is in; null until they have entered a room.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_readings` | something of the game's own, to keep and to give back; may be left out | How the game reads which blocks the player's body is in; null until they have entered a room. |

#### `self:ongoing_cancelled_by()`

For each source of ongoing damage, by its name, the abilities any one of which cancels it.

**Gives** table of table, a list of text by text.

#### `self:body_powers_field()`

The body powers the game gave the player, active or not (add body power).

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:velocity_field()`

What velocity says.

**Gives** x: number, y: number.

#### `self:set_velocity_field(x, y)`

Sets it: what velocity says.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | What velocity says. Across. |
| `y` | number | What velocity says. Down. |

#### `self:course_landed()`

The course the player was on as they came down this update, at landing speed; at rest when they did not.

**Gives** one of "at_rest", "rising", "adrift", "falling", "rising_out_of_a_fall".

#### `self:set_course_landed(course_landed)`

Sets it: the course the player was on as they came down this update, at landing speed; at rest when they did not.

| Given | Written as | What it is |
| --- | --- | --- |
| `course_landed` | one of "at_rest", "rising", "adrift", "falling", "rising_out_of_a_fall" | The course the player was on as they came down this update, at landing speed; at rest when they did not. |

#### `self:landed_this_update()`

The speed this update's landing came down at, kept past its settling for the change of state that answers it; none when they did not land on this update.

**Gives** number.

#### `self:set_landed_this_update(landed_this_update)`

Sets it: the speed this update's landing came down at, kept past its settling for the change of state that answers it; none when they did not land on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `landed_this_update` | number | The speed this update's landing came down at, kept past its settling for the change of state that answers it; none when they did not land on this update. |

#### `self:rested_by_landing()`

The speed across and the steering a landing brought to rest on this update; none when the player's move landed them nowhere.

**Gives** across: number or nil, steering: one of "steered", "unsteered", "reversing" or nil.

#### `self:set_rested_by_landing(across?, steering?)`

Sets it: the speed across and the steering a landing brought to rest on this update; none when the player's move landed them nowhere.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number; may be left out | The speed across and the steering a landing brought to rest on this update; none when the player's move landed them nowhere. |
| `steering` | one of "steered", "unsteered", "reversing"; may be left out | The speed across and the steering a landing brought to rest on this update; none when the player's move landed them nowhere. |

#### `self:weapons_field()`

The player's weapons, once they are first asked for.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_weapons_field(weapons_field?)`

Sets it: the player's weapons, once they are first asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapons_field` | something of the game's own, to keep and to give back; may be left out | The player's weapons, once they are first asked for. |

#### `self:played_now()`

Whether the player has been played on this update (begin update), so that the input they were played with, as the control scheme settled it (settle), is the one a later update reads as the one before: a press of a scheme's own button that play reads as the attack is a press of the attack there too.

**Gives** boolean.

#### `self:set_played_now(played_now)`

Sets it: whether the player has been played on this update (begin update), so that the input they were played with, as the control scheme settled it (settle), is the one a later update reads as the one before: a press of a scheme's own button that play reads as the attack is a press of the attack there too.

| Given | Written as | What it is |
| --- | --- | --- |
| `played_now` | boolean | Whether the player has been played on this update (begin update), so that the input they were played with, as the control scheme settled it (settle), is the one a later update reads as the one before: a press of a scheme's own button that play reads as the attack is a press of the attack there too. |

#### `self:reached()`

The stretches of the room that moves of the player's body reached on this update, made or only tried: for each move tried only where it ends, the part of the body's leading edge there that came before whatever stopped it (reached).

**Gives** table, a list of table of `left`, `top`, `width`, `height`.

#### `self:gravity_stopped()`

Whether a move of the player's body reached a block that stops speed up and down on this update (stops vertical speed): gravity then adds nothing to their speed for the rest of the update, until their next sets it again.

**Gives** boolean.

#### `self:set_gravity_stopped(gravity_stopped)`

Sets it: whether a move of the player's body reached a block that stops speed up and down on this update (stops vertical speed): gravity then adds nothing to their speed for the rest of the update, until their next sets it again.

| Given | Written as | What it is |
| --- | --- | --- |
| `gravity_stopped` | boolean | Whether a move of the player's body reached a block that stops speed up and down on this update (stops vertical speed): gravity then adds nothing to their speed for the rest of the update, until their next sets it again. |

#### `self:met()`

Where the player's body met blocks on this update: the tile of terrain that stopped each move of the body, made or only tried, and wherever a state that moves the body a way of its own said it met them (meet blocks at).

**Gives** table, a list of table of `left`, `top`, `width`, `height`.

#### `self:amount_rules()`

The rules of the player's amounts that have been applied, each by what it says, with the count it keeps.

**Gives** something of the game's own, to keep and to give back.

#### `self:values_laying()`

What was laid over the assets as the player's values were read, counted as layings counts it.

**Gives** whole number.

#### `self:set_values_laying(values_laying)`

Sets it: what was laid over the assets as the player's values were read, counted as layings counts it.

| Given | Written as | What it is |
| --- | --- | --- |
| `values_laying` | whole number | What was laid over the assets as the player's values were read, counted as layings counts it. |

#### `self:own_move_to_come()`

Whether the player's own move of this update is still to come: from the end of the update's first part until their state has moved them. What something outside gives them to move by meanwhile is part of that move.

**Gives** boolean.

#### `self:set_own_move_to_come(own_move_to_come)`

Sets it: whether the player's own move of this update is still to come: from the end of the update's first part until their state has moved them. What something outside gives them to move by meanwhile is part of that move.

| Given | Written as | What it is |
| --- | --- | --- |
| `own_move_to_come` | boolean | Whether the player's own move of this update is still to come: from the end of the update's first part until their state has moved them. What something outside gives them to move by meanwhile is part of that move. |

#### `self:moved_early()`

The state that moved the player in the first part of this update, and what its move answered; null when none did.

**Gives** state: player_state or nil, met: player_state or nil.

#### `self:set_moved_early(state?, met?)`

Sets it: the state that moved the player in the first part of this update, and what its move answered; null when none did.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state; may be left out | The state that moved the player in the first part of this update, and what its move answered; null when none did. |
| `met` | player_state; may be left out | The state that moved the player in the first part of this update, and what its move answered; null when none did. |

#### `self:asked()`

What the input asked, in the first part of this update, of the state the player was then in; and that state.

**Gives** player_state or nil.

#### `self:set_asked(asked?)`

Sets it: what the input asked, in the first part of this update, of the state the player was then in; and that state.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | player_state; may be left out | What the input asked, in the first part of this update, of the state the player was then in; and that state. |

#### `self:asked_of_field()`

The state that was asked: what was asked counts only while the player is still in it. Null once taken.

**Gives** player_state or nil.

#### `self:set_asked_of_field(asked_of_field?)`

Sets it: the state that was asked: what was asked counts only while the player is still in it. Null once taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked_of_field` | player_state; may be left out | The state that was asked: what was asked counts only while the player is still in it. Null once taken. |

#### `self:came_down()`

Whether a state said, on this update, that the player came down onto ground.

**Gives** boolean.

#### `self:set_came_down(came_down)`

Sets it: whether a state said, on this update, that the player came down onto ground.

| Given | Written as | What it is |
| --- | --- | --- |
| `came_down` | boolean | Whether a state said, on this update, that the player came down onto ground. |

#### `self:ground_stopped_move()`

Whether terrain stopped a move down of the player's own on this update, and the tile that last did.

**Gives** boolean.

#### `self:set_ground_stopped_move(ground_stopped_move)`

Sets it: whether terrain stopped a move down of the player's own on this update, and the tile that last did.

| Given | Written as | What it is |
| --- | --- | --- |
| `ground_stopped_move` | boolean | Whether terrain stopped a move down of the player's own on this update, and the tile that last did. |

#### `self:stopped_on_tile()`

The tile that last stopped such a move, in room pixels; null when none has, or it was no single tile.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_stopped_on_tile(left?, top?, width?, height?)`

Sets it: the tile that last stopped such a move, in room pixels; null when none has, or it was no single tile.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The tile that last stopped such a move, in room pixels; null when none has, or it was no single tile. |
| `top` | whole number; may be left out | The tile that last stopped such a move, in room pixels; null when none has, or it was no single tile. |
| `width` | whole number; may be left out | The tile that last stopped such a move, in room pixels; null when none has, or it was no single tile. |
| `height` | whole number; may be left out | The tile that last stopped such a move, in room pixels; null when none has, or it was no single tile. |

#### `self:was_on_ground()`

Whether the player's feet were on the ground, and in the room's liquid, at the end of the last update.

**Gives** boolean.

#### `self:set_was_on_ground(was_on_ground)`

Sets it: whether the player's feet were on the ground, and in the room's liquid, at the end of the last update.

| Given | Written as | What it is |
| --- | --- | --- |
| `was_on_ground` | boolean | Whether the player's feet were on the ground, and in the room's liquid, at the end of the last update. |

#### `self:feet_were_in_liquid()`

Whether the feet were in the room's liquid then; null just after arriving, which crosses no surface.

**Gives** boolean or nil.

#### `self:set_feet_were_in_liquid(feet_were_in_liquid?)`

Sets it: whether the feet were in the room's liquid then; null just after arriving, which crosses no surface.

| Given | Written as | What it is |
| --- | --- | --- |
| `feet_were_in_liquid` | boolean; may be left out | Whether the feet were in the room's liquid then; null just after arriving, which crosses no surface. |

#### `self:swing_actions()`

For each action a swing is asked by: how many updates it has been held since it was last pressed, this one counted, and, on the update it is let go, how many it had been held.

**Gives** something of the game's own, to keep and to give back.

#### `self:interruption()`

The state waiting to interrupt the player, if any, and how many updates it has waited: how many have begun with it waiting (begin update).

**Gives** player_state or nil.

#### `self:set_interruption(interruption?)`

Sets it: the state waiting to interrupt the player, if any, and how many updates it has waited: how many have begun with it waiting (begin update).

| Given | Written as | What it is |
| --- | --- | --- |
| `interruption` | player_state; may be left out | The state waiting to interrupt the player, if any, and how many updates it has waited: how many have begun with it waiting (begin update). |

#### `self:interruption_waited()`

How many updates have begun with interruption waiting.

**Gives** whole number.

#### `self:set_interruption_waited(interruption_waited)`

Sets it: how many updates have begun with interruption waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `interruption_waited` | whole number | How many updates have begun with interruption waiting. |

#### `self:conditions_field()`

The conditions the player is in, made as they are first asked for.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_conditions_field(conditions_field?)`

Sets it: the conditions the player is in, made as they are first asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `conditions_field` | something of the game's own, to keep and to give back; may be left out | The conditions the player is in, made as they are first asked for. |

#### `self:block_move()`

What is given the player to move by on this update, over and above their own movement: by the blocks they stood in as it began (across by one that carries, down by one that pulls), and by whatever outside them moves them before their own move (move from outside), each adding to it. Each part is made part of the player's own move that way as it is made, once; what their state made no move of is moved by itself once they have moved.

**Gives** x: number, y: number.

#### `self:set_block_move(x, y)`

Sets it: what is given the player to move by on this update, over and above their own movement: by the blocks they stood in as it began (across by one that carries, down by one that pulls), and by whatever outside them moves them before their own move (move from outside), each adding to it. Each part is made part of the player's own move that way as it is made, once; what their state made no move of is moved by itself once they have moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | What is given the player to move by on this update, over and above their own movement: by the blocks they stood in as it began (across by one that carries, down by one that pulls), and by whatever outside them moves them before their own move (move from outside), each adding to it. Each part is made part of the player's own move that way as it is made, once; what their state made no move of is moved by itself once they have moved. Across. |
| `y` | number | What is given the player to move by on this update, over and above their own movement: by the blocks they stood in as it began (across by one that carries, down by one that pulls), and by whatever outside them moves them before their own move (move from outside), each adding to it. Each part is made part of the player's own move that way as it is made, once; what their state made no move of is moved by itself once they have moved. Down. |

#### `self:stood_in()`

The blocks the player was in as this update began (blocks stood in), by the body their form had just given them and before they or anything else moved: it is these that carry, pull and hurt them on this update, wherever their move then takes them.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_stood_in(stood_in)`

Sets it: the blocks the player was in as this update began (blocks stood in), by the body their form had just given them and before they or anything else moved: it is these that carry, pull and hurt them on this update, wherever their move then takes them.

| Given | Written as | What it is |
| --- | --- | --- |
| `stood_in` | table, a list of something of the game's own, to keep and to give back | The blocks the player was in as this update began (blocks stood in), by the body their form had just given them and before they or anything else moved: it is these that carry, pull and hurt them on this update, wherever their move then takes them. |

#### `self:reach_across()`

How far the player last set out to move across, before any slope took its share.

**Gives** number.

#### `self:set_reach_across(reach_across)`

Sets it: how far the player last set out to move across, before any slope took its share.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach_across` | number | How far the player last set out to move across, before any slope took its share. |

#### `self:put_on_slope()`

Whether a move across has put the player where sloped ground holds them under their middle, and no move up or down has been made since. Only a body whose moves are tried where they end is ever put so.

**Gives** boolean.

#### `self:set_put_on_slope(put_on_slope)`

Sets it: whether a move across has put the player where sloped ground holds them under their middle, and no move up or down has been made since. Only a body whose moves are tried where they end is ever put so.

| Given | Written as | What it is |
| --- | --- | --- |
| `put_on_slope` | boolean | Whether a move across has put the player where sloped ground holds them under their middle, and no move up or down has been made since. Only a body whose moves are tried where they end is ever put so. |

#### `self:dash_stored()`

The updates left for which a stored dash is kept.

**Gives** whole number of updates left.

#### `self:set_dash_stored(dash_stored)`

Sets it: the updates left for which a stored dash is kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `dash_stored` | whole number of updates left | The updates left for which a stored dash is kept. |

#### `self:warned_of_low_energy()`

Whether the player was low on energy, and not dying, as it was last looked at (note low energy).

**Gives** boolean.

#### `self:set_warned_of_low_energy(warned_of_low_energy)`

Sets it: whether the player was low on energy, and not dying, as it was last looked at (note low energy).

| Given | Written as | What it is |
| --- | --- | --- |
| `warned_of_low_energy` | boolean | Whether the player was low on energy, and not dying, as it was last looked at (note low energy). |

#### `self:tied_by()`

The tethers that tie the player now, in the order they tied them (tether).

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:held_by()`

The holds that have the player now, in the order they took them (hold).

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:dodge_wait()`

The updates left before the player may dodge again (dodge wait updates).

**Gives** whole number of updates left.

#### `self:set_dodge_wait(dodge_wait)`

Sets it: the updates left before the player may dodge again (dodge wait updates).

| Given | Written as | What it is |
| --- | --- | --- |
| `dodge_wait` | whole number of updates left | The updates left before the player may dodge again (dodge wait updates). |

#### `self:dodged_in_air()`

Whether the player has dodged in the air since they last stood on the ground: one dodge is theirs until they land.

**Gives** boolean.

#### `self:set_dodged_in_air(dodged_in_air)`

Sets it: whether the player has dodged in the air since they last stood on the ground: one dodge is theirs until they land.

| Given | Written as | What it is |
| --- | --- | --- |
| `dodged_in_air` | boolean | Whether the player has dodged in the air since they last stood on the ground: one dodge is theirs until they land. |

#### `self:ledge_grace()`

The updates left in which the jump pressed still jumps as from the ground, after walking off a floor.

**Gives** whole number of updates left.

#### `self:set_ledge_grace(ledge_grace)`

Sets it: the updates left in which the jump pressed still jumps as from the ground, after walking off a floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `ledge_grace` | whole number of updates left | The updates left in which the jump pressed still jumps as from the ground, after walking off a floor. |

#### `self:jump_press_kept()`

The updates left for which a jump pressed in the air is kept for the landing (jump press buffer updates).

**Gives** whole number of updates left.

#### `self:set_jump_press_kept(jump_press_kept)`

Sets it: the updates left for which a jump pressed in the air is kept for the landing (jump press buffer updates).

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_press_kept` | whole number of updates left | The updates left for which a jump pressed in the air is kept for the landing (jump press buffer updates). |

#### `self:air_jumps_made()`

How many times the player has jumped again in the air since they last stood on the ground, as the plain asking counts them.

**Gives** whole number.

#### `self:set_air_jumps_made(air_jumps_made)`

Sets it: how many times the player has jumped again in the air since they last stood on the ground, as the plain asking counts them.

| Given | Written as | What it is |
| --- | --- | --- |
| `air_jumps_made` | whole number | How many times the player has jumped again in the air since they last stood on the ground, as the plain asking counts them. |

#### `self:jump_buffer_armed()`

The chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before.

**Gives** boolean.

#### `self:set_jump_buffer_armed(jump_buffer_armed)`

Sets it: the chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_buffer_armed` | boolean | The chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before. |

#### `self:jump_buffered()`

The chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before.

**Gives** boolean.

#### `self:set_jump_buffered(jump_buffered)`

Sets it: the chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_buffered` | boolean | The chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before. |

#### `self:jump_was_held()`

The chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before.

**Gives** boolean.

#### `self:set_jump_was_held(jump_was_held)`

Sets it: the chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_was_held` | boolean | The chance of a held jump counting as pressed afresh: whether it is given for the next update (arm jump buffer), whether the jump counts so on this one, and whether the jump was held on the update before. |

#### `self:landing_arms_jump()`

Whether this update's landing gives a jump already held the chance to count as pressed on the next (leave landings jump untaken).

**Gives** boolean.

#### `self:set_landing_arms_jump(landing_arms_jump)`

Sets it: whether this update's landing gives a jump already held the chance to count as pressed on the next (leave landings jump untaken).

| Given | Written as | What it is |
| --- | --- | --- |
| `landing_arms_jump` | boolean | Whether this update's landing gives a jump already held the chance to count as pressed on the next (leave landings jump untaken). |

#### `self:jump_held_for()`

How many updates running the jump has been held beyond its first; begun again when a chance is taken.

**Gives** whole number.

#### `self:set_jump_held_for(jump_held_for)`

Sets it: how many updates running the jump has been held beyond its first; begun again when a chance is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_held_for` | whole number | How many updates running the jump has been held beyond its first; begun again when a chance is taken. |

#### `self:ongoing_hundredths()`

The hundredths of a point of ongoing damage kept toward the next whole one, as the plain ongoing points taken keeps them.

**Gives** whole number.

#### `self:set_ongoing_hundredths(ongoing_hundredths)`

Sets it: the hundredths of a point of ongoing damage kept toward the next whole one, as the plain ongoing points taken keeps them.

| Given | Written as | What it is |
| --- | --- | --- |
| `ongoing_hundredths` | whole number | The hundredths of a point of ongoing damage kept toward the next whole one, as the plain ongoing points taken keeps them. |

#### `self:make_job(things, function, given, worker)`

Makes one, for `change_state` or an answer that wants one: Work a way to play's code has done off the game's own thread, as its code is given it: it says when it is done and what it gave (mode job work).

| Given | Written as | What it is |
| --- | --- | --- |
| `things` | something of the game's own, to keep and to give back | The way to play's own code and the source of its files, from which the job's state is made anew. |
| `function` | any value | One its file returns by name, as that is how the job's state finds it again. |
| `given` | table, a list of any value | What the function is given after the worker, in order: plain values and tables of them. |
| `worker` | something of the game's own, to keep and to give back | What it is given first, by which it reads the content, the world and its own time. |

**Gives** job: it, not begun.

#### `self:make_random(seed)`

Makes one, for `change_state` or an answer that wants one: Chance drawn from a seed: the same seed draws the same numbers, in the same order.

| Given | Written as | What it is |
| --- | --- | --- |
| `seed` | whole number | What its numbers are drawn from. |

**Gives** random: it, not begun.

#### `self:make_state(player)`

Makes one, for `change_state` or an answer that wants one: A state of the player's that is a mod's code, which other code puts the player in (`enter_state`): nothing moves them in it but what the code does, until it is finished with and they are at rest again. The code takes the place of any member it has a function for: `enter`, `move` and `exit` are the state's own, given the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `player` | player | The player it is made for, whom other code puts in it. |

**Gives** state: it, not begun.

#### `self:make_worker(content, world)`

Makes one, for `change_state` or an answer that wants one: What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked. Mods' code may take the place of any member of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The content whose data files it reads. |
| `world` | table, a World | The world, as read on the game's own thread. |

**Gives** worker: it, not begun.

#### `self:make_air_turning_state(from_jump)`

Makes one, for `change_state` or an answer that wants one: Turning around in the air. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's move values; each update of the turn ends their momentum. The turn does not land, is not cut short, and does not lose its upward speed against a ceiling; when its time is up the jump or the fall it came from goes on, a jump aiming level in the stance of steering the way the player now faces, and one begun aiming diagonally down aiming straight down.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_jump` | boolean | Whether it comes out of a jump; otherwise out of a fall. |

**Gives** air_turning_state: it, not begun.

#### `self:make_changing_posture_state(form, then, pictures, falls_in_air, attacks)`

Makes one, for `change_state` or an answer that wants one: Passing from one posture to another: crouching down, standing up, taking the low form or leaving it, where the game gives the change a length. The body takes its new form at once. For as long as the change lasts the input is not asked and the player moves across only as far as a dash carries them. Through a change between crouching and standing they can attack, aiming as they did when it began; through one into or out of the low form they cannot. A change into or out of the low form made in the air goes on falling, unless the player is adrift, who is pressed down as one on the ground is. Then the state it leads to follows.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form the body takes as the change begins. |
| `then` | player_state | The state the change leads to. |
| `pictures` | table, a list of whole number | How many updates each of the change's pictures is held, at least one picture: the change lasts as long as they do, counted from its entering, once its form is fitted, the first held by the medium at that form's lowest row. |
| `falls_in_air` | boolean | Whether a change made in the air goes on rising and falling; otherwise the player hangs for its length. |
| `attacks` | boolean | Whether the player can attack for as long as the change lasts. |

**Gives** changing_posture_state: it, not begun.

#### `self:make_crawling_state(in_air?)`

Makes one, for `change_state` or an answer that wants one: The low form: a small body that fits low gaps, moving on the ground and through the air. Up changes back to a crouch where there is room, and so does the jump for a player who cannot jump in this form. On the ground it rolls while a direction is held and stops dead when it is let go. Coming down fast it bounces, twice, before it is on the ground again. Where the game allows it, the low form can jump, and one that lands with the jump held jumps again.

| Given | Written as | What it is |
| --- | --- | --- |
| `in_air` | boolean; may be left out | Whether it is entered in the air whatever lies under the player and whatever speed they have: for a game that has carried the low form through the air and leaves it there, at rest, as at the end of a throw. Entered so within a pixel of the ground it still falls, and lands by its fall. |

**Gives** crawling_state: it, not begun.

#### `self:make_crouching_state(taken_where_they_are?)`

Makes one, for `change_state` or an answer that wants one: Crouched on the ground: shorter, and keeping no speed across. Down again takes the low form; up stands; a press of the direction behind turns the player round, still crouched; the direction ahead held stands them at once. A stand asked for where there is no room to stand is refused, and the player stays as they are: it was asked all the same, so nothing else is asked that update and their momentum is not ended.

| Given | Written as | What it is |
| --- | --- | --- |
| `taken_where_they_are` | boolean; may be left out | Whether the crouch's body is taken where the player is, about its middle and into whatever is there (unfitted), as something of the game's that sets them crouching outright asks. |

**Gives** crouching_state: it, not begun.

#### `self:make_dodging_state(across)`

Makes one, for `change_state` or an answer that wants one: Dodging: a short burst straight ahead, at the speed and for the updates the player's values give (dodge speed, dodge updates), out of their control and with no gravity, during which no hit lands on them (i untouchable). Where their values give it a hit (dodge hit), their body delivers it to each thing it passes through, once. It ends when its time is up or something stops it; then they fall from rest, which on a floor is to stand, and may not dodge again until the wait their values give is over (dodge wait updates).

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way it goes: 1 for right, -1 for left. |

**Gives** dodging_state: it, not begun.

#### `self:make_dying_state(thrown?, movement?)`

Makes one, for `change_state` or an answer that wants one: Dying: the player's energy is gone and nothing saved them. They neither move of themselves nor act, and time stands still for everything else. A throw that was carrying them as they began to die goes on carrying them (throw), and so does the movement of a state that says its movement goes on (moves on while dying), for as long as the game playing the death lets it. The state has no end of its own: the game plays the death, in the mode its definition makes for it (create death mode), which is handed play on the update the player begins to die and says what comes after.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | something of the game's own, to keep and to give back; may be left out | The throw that had them, with the time it has left; null for none. |
| `movement` | player_state; may be left out | The state whose move goes on being played; null for none. |

**Gives** dying_state: it, not begun.

#### `self:make_falling_state(off_floor?, begun_plain?)`

Makes one, for `change_state` or an answer that wants one: Falling through the air, having walked off a floor or been let go in the air, until landing. Steering against the way the player faces turns them in the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `off_floor` | boolean; may be left out | Whether the player has walked off a floor, and so falls from rest unless they are rising or keep their speed off a floor (fall keeps speed off floor). |
| `begun_plain` | boolean; may be left out | Whether the fall begins in the plain stance, aiming level with the arm at rest, whatever is held, as a knockback's end puts the player ($90:DE48): the stance the input asks for is then the first change of stance, on the fall's next update, and sets the steering afresh by the dash as it is then. |

**Gives** falling_state: it, not begun.

#### `self:make_gripped_state()`

Makes one, for `change_state` or an answer that wants one: Held in a grip (grip): the player goes where they are taken and cannot move themselves. Their own speed is at rest while they are held, and they come out of it neither rising nor falling. A knockback waits while they are held. A game whose player does more in a grip, as aiming, gives a state of its own (seized in).

**Gives** gripped_state: it, not begun.

#### `self:make_held_state(was, keeps_speed?, shown_still?)`

Makes one, for `change_state` or an answer that wants one: Held in place by something: the player does not move or act until whatever holds them lets go.

| Given | Written as | What it is |
| --- | --- | --- |
| `was` | player_state | What the player was doing as they were taken hold of. |
| `keeps_speed` | boolean; may be left out | Whether the speed the player had stays theirs through the hold: a hold that keeps what they were doing. Nothing moves them by it while they are held, and whether they were on the way up stays as it was, so the view goes on following where they are carried as it follows a rise or a fall. |
| `shown_still` | boolean; may be left out | Whether the player is shown still while held (shown still). |

**Gives** held_state: it, not begun.

#### `self:make_jumping_state()`

Makes one, for `change_state` or an answer that wants one: A jump, from its start until the player lands: it keeps the jump's own move values through its rise and its fall. A jump from the ground may first gather itself, moving nothing. Letting go of the jump while rising cuts the rise short; steering against the way the player faces turns them in the air.

**Gives** jumping_state: it, not begun.

#### `self:make_jumping_state_with_stance_and_keeps_steering(stance, keeps_steering?)`

Makes one, for `change_state` or an answer that wants one: A jump, from its start until the player lands: it keeps the jump's own move values through its rise and its fall. A jump from the ground may first gather itself, moving nothing. Letting go of the jump while rising cuts the rise short; steering against the way the player faces turns them in the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance` | something of the game's own, to keep and to give back | The stance it begins in, whose aim becomes the player's. |
| `keeps_steering` | boolean; may be left out | Whether the player goes on steered or unsteered as they were, as a jump that takes over the moving of a player already shown in that stance does; otherwise the steering is set afresh as the stance is taken up. |

**Gives** jumping_state: it, not begun.

#### `self:make_jumping_state_with_keeps_speed_and_keeps_steering_and_launches_in_air(keeps_speed, keeps_steering?, launches_in_air?)`

Makes one, for `change_state` or an answer that wants one: A jump, from its start until the player lands: it keeps the jump's own move values through its rise and its fall. A jump from the ground may first gather itself, moving nothing. Letting go of the jump while rising cuts the rise short; steering against the way the player faces turns them in the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `keeps_speed` | boolean | Whether it keeps the upward speed the player has; otherwise it is a jump from the ground, and gathers. |
| `keeps_steering` | boolean; may be left out | Whether the player goes on steered or unsteered as they were. |
| `launches_in_air` | boolean; may be left out | Whether it is a jump made again in the air: the player is launched at once with the speed a jump from the ground starts with, without gathering, in the stance the input asks for. |

**Gives** jumping_state: it, not begun.

#### `self:make_knocked_back_state(toward)`

Makes one, for `change_state` or an answer that wants one: Knocked back by a hit: an upright player thrown away from it for a moment, out of their control, still facing as they were and aiming level whatever they aimed at. The throw itself (throw) moves them; this is what they are meanwhile. The throw is kept low when the player was holding the way they face as it began. Each update they are steered again and their momentum ends. When the throw's time is up they spend one update more being set down, and then stand or fall. The low form is not put in this state: it is thrown as it is, in its own (admit).

| Given | Written as | What it is |
| --- | --- | --- |
| `toward` | one of "left", "right" | The way they are thrown, whichever way they face. |

**Gives** knocked_back_state: it, not begun.

#### `self:make_knocked_back_state_with_toward_and_updates(toward, updates)`

Makes one, for `change_state` or an answer that wants one: Knocked back by a hit: an upright player thrown away from it for a moment, out of their control, still facing as they were and aiming level whatever they aimed at. The throw itself (throw) moves them; this is what they are meanwhile. The throw is kept low when the player was holding the way they face as it began. Each update they are steered again and their momentum ends. When the throw's time is up they spend one update more being set down, and then stand or fall. The low form is not put in this state: it is thrown as it is, in its own (admit).

| Given | Written as | What it is |
| --- | --- | --- |
| `toward` | one of "left", "right" | The way they are thrown, whichever way they face. |
| `updates` | whole number | How long the throw lasts, 0 or more. |

**Gives** knocked_back_state: it, not begun.

#### `self:make_launched_state(across, down)`

Makes one, for `change_state` or an answer that wants one: Launched by a dash that was stored (store dash): the player flies in a straight line at the speed their values give (stored dash launch speed), out of their control and with no gravity, until something stops them; then they fall from rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way it flies across: 1 for right, -1 for left, 0 for neither. |
| `down` | whole number | The way it flies up or down: -1 for up, 1 for down, 0 for neither. |

**Gives** launched_state: it, not begun.

#### `self:make_running_state()`

Makes one, for `change_state` or an answer that wants one: Running along the ground. Holding the dash action builds a dash on top of the run. A runner whose input asks for nothing goes on running unsteered, slowing, and stands once at rest; one who only aims stands at once.

**Gives** running_state: it, not begun.

#### `self:make_standing_state(settling?, taken_where_they_are?, holds_still?, keeps_still?)`

Makes one, for `change_state` or an answer that wants one: Standing upright on the ground. Standing keeps none of the player's speed across: on each update a dash's speed alone still carries them, and then everything across is at rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `settling` | something of the game's own, to keep and to give back; may be left out | The count of the player's settling, having just landed, begun: when they have stood as long as it runs, a jump already held may once more count as pressed afresh. A player who did not land gives none. |
| `taken_where_they_are` | boolean; may be left out | Whether the standing body is taken where the player is, about its middle and into whatever is there (unfitted), as something of the game's that stands them outright asks. |
| `holds_still` | boolean; may be left out | Whether the player holds still on the first update they settle. |
| `keeps_still` | boolean; may be left out | Whether the player makes no standing movement for as long as they stand aiming as they rose, as from a crouch where a landing holds still (landing holds still). |

**Gives** standing_state: it, not begun.

#### `self:make_swinging_state(swing?)`

Makes one, for `change_state` or an answer that wants one: Swinging: one of the player's blows, as their values give it (swing, swings), struck from where they stand or, for one struck in the air (in air), as they fall. It goes through its poses, each held for its updates, and in each strikes whatever can be hit in that pose's box, which lies ahead of them whichever way they face. A thing is struck once in a swing. What it hurts is pushed back, where the swing pushes (knockback), and play stops for a few updates as it lands, where the swing stops it (stop briefly). The player stands where they are through one struck standing, and stands again when it ends. Through one struck in the air they go on moving as one falling does, are sent upward as it hurts something, where it bounces (bounce), fall on when it ends, and land out of it where they come down before then.

| Given | Written as | What it is |
| --- | --- | --- |
| `swing` | something of the game's own, to keep and to give back; may be left out | The swing struck; null for the player's plain one (swing). |

**Gives** swinging_state: it, not begun.

#### `self:make_turning_state(crouched?)`

Makes one, for `change_state` or an answer that wants one: Turning around on the ground, standing or crouched. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's own move values; each update of the turn ends their momentum. When its time is up they stand, or crouch as they were, unless the turn was given something else to lead to. A crouched turn made aiming anywhere but level moves up and down as a turn in the air does (move down): gravity builds on the player's speed down through it, and the ground stops the move but not the speed, which stays with them until something sets it afresh.

| Given | Written as | What it is |
| --- | --- | --- |
| `crouched` | boolean; may be left out | Whether the player turns crouched, and stays so. |

**Gives** turning_state: it, not begun.

#### `self:make_turning_state_with_then(then)`

Makes one, for `change_state` or an answer that wants one: Turning around on the ground, standing or crouched. The player faces the new way from the start and goes on moving the old way, reversing, by the turn's own move values; each update of the turn ends their momentum. When its time is up they stand, or crouch as they were, unless the turn was given something else to lead to. A crouched turn made aiming anywhere but level moves up and down as a turn in the air does (move down): gravity builds on the player's speed down through it, and the ground stops the move but not the speed, which stays with them until something sets it afresh.

| Given | Written as | What it is |
| --- | --- | --- |
| `then` | player_state | The state that follows the turn. |

**Gives** turning_state: it, not begun.

#### `self:make_using_station_state(facing_out?)`

Makes one, for `change_state` or an answer that wants one: Standing at a station while it works: the player does not move or act until the station is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_out` | boolean; may be left out | Whether the player has turned to face out of the screen. |

**Gives** using_station_state: it, not begun.

#### `self:make_wall_jumping_state()`

Makes one, for `change_state` or an answer that wants one: Jumping off a wall: the player leaves it with no speed of their own across, facing as they did, gains speed by the wall jump's own move values without having to steer, and carries on so for as long as the jump is held. The game's player says when a wall has been found to jump from, and enters it. The jump's taller body is fitted as the state is entered, as any taller form is.

**Gives** wall_jumping_state: it, not begun.

#### `self:make_online(mod, online, shared)`

Makes one, for `change_state` or an answer that wants one: A mod's online code: the file `code/online/` and the mod's id, `.luau`, run because the mod is on, one for each such mod. It is stepped once each update on the game's own clock, in every mode, in the menus, on the pause screen and between rooms as much as in play, so that it may keep a connection alive; it is told what came over its connection as it is stepped, before `step`. Its code takes the place of any member it has a function for. It reaches its host and its store only once the player has allowed the mod them, and it shares text with the mod's looks, which see the game, by key (`share`, `shared`), so that what a look sees may be sent, and what is received drawn. Nothing of play is reached from it, and it is not run while play is held to the game's own, nor while a recording is played.

| Given | Written as | What it is |
| --- | --- | --- |
| `mod` | something of the game's own, to keep and to give back | The mod. |
| `online` | something of the game's own, to keep and to give back | The online code of all the mods. |
| `shared` | table of text by text | What the mod shares between its online code and its looks. |

**Gives** online: it, not begun.

#### `self:make_appearing_state(passed?)`

Makes one, for `change_state` or an answer that wants one: Appearing where a saved game is taken up: she faces out of the screen, still, answering nothing she is asked, while her suit comes to its colours and her fanfare plays, for a set number of her updates. On the last of them she is given back to herself, standing as she is (standing forward state) and still shown as her appearance left her, until she is turned.

| Given | Written as | What it is |
| --- | --- | --- |
| `passed` | whole number; may be left out | How many of its updates have passed, as where play is taken up part way through one. |

**Gives** appearing_state: it, not begun.

#### `self:make_bomb_jumping_state(across, pose?, ball_was_airborne?, ball?, out_of_the_front_view?)`

Makes one, for `change_state` or an answer that wants one: A bomb jump: one of her own bombs going off against her throws her upward, and to one side when the bomb was off to the other. The morph ball is thrown as it is; upright, she is thrown in the pose of a jump with her arm level, facing as she did; thrown back by a hurt, she is thrown in the knockback's pose once it has run out. Its first update only sets the rise. Then she rises out of her control: thrown to a side she takes up whatever speed across she had and gains by the throw's own move values; a wall stops that speed and not the rise. The throw is over at the top of the rise, the update after gravity has slowed it past rest, or at a ceiling, and she is her own again: the ball, or in the jump she was thrown in. Ended by a ceiling she is still rising, at the speed the throw had. Near the top her input is asked again, and input that asks her for another pose ends the throw too: nothing moves her on that update, and from the next she is what it asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | Which side she is thrown to, by its sign: less than nothing for left, more for right, nothing for straight up. |
| `pose` | one of "ball", "jump", "hurt"; may be left out | The pose she is thrown in. |
| `ball_was_airborne` | boolean; may be left out | Whether the ball counted as one in the air; a throw in a jump's pose always does. |
| `ball` | crawling_state; may be left out | The low form the ball was in as it was thrown, which it goes back into where the top of its rise or a ceiling ends the throw of a ball thrown from the ground. |
| `out_of_the_front_view` | boolean; may be left out | Whether she was thrown out of the front view (out of the front view). |

**Gives** bomb_jumping_state: it, not begun.

#### `self:make_collecting_suit_state()`

Makes one, for `change_state` or an answer that wants one: Collecting a suit: she is put at a fixed place of the screen and held there, bathed in light, while the suit is put on, and then let go from there, still facing the screen (standing forward state). Laid over a state whose movement goes on (i goes on beneath a suit), it lets her go in that movement. It lasts as long as the light (samus suit light), as the cartridge's pickup does, and the suit is first seen on her on the update the light shows it. Nothing can hurt her meanwhile, and everything else in the room waits.

**Gives** collecting_suit_state: it, not begun.

#### `self:make_crystal_flash_state()`

Makes one, for `change_state` or an answer that wants one: A crystal flash: at the edge of death, lying where a power bomb of hers lay as its blast ends, with the right actions held, her ammunition is turned into energy. She is upright from its start, where she is and whatever is around her; she rises a little, through anything; one piece of ammunition at a time, missiles, then super missiles, then power bombs, becomes energy; and it finishes with her standing where it left her, in the air or not. It is no shield: what a hurt left her is ended as it begins, as its rise ends, on every update of the taking and as it lets her go, so whatever touches her while her ammunition is taken hurts her on every update, and nothing knocks her back.

**Gives** crystal_flash_state: it, not begun.

#### `self:make_damage_boost_state(toward, knockback_left)`

Makes one, for `change_state` or an answer that wants one: A damage boost: holding the jump and the direction behind her in a knockback turns her that way and carries her off, steered like a jump by the boost's own move values, with whatever speed the knockback had given her. It lasts while the jump and that direction stay held; let go, she faces as she did and is in a plain jump. When the knockback's time runs out her rise ends, and she flies on level and falls. If she has left the boost by then, for a jump or the ground, the knockback still runs out, and ends whatever rise she is then in.

| Given | Written as | What it is |
| --- | --- | --- |
| `toward` | one of "left", "right" | The way it carries her, which she is turned to face. |
| `knockback_left` | whole number | How many updates of the knockback are to come; none where it is over already. |

**Gives** damage_boost_state: it, not begun.

#### `self:make_drained_state(pose, can_stand, moves_as?, collapse_left?)`

Makes one, for `change_state` or an answer that wants one: Drained of her strength, as Mother Brain's beam and the giant Metroid leave her. Whatever drains her says how she is: pinned in the beam, fallen to her knees, stood up, or frozen as she takes in the hyper beam. On her knees she tries to rise when Up is pressed: able to, she gets to her feet and is her own again; unable, she sinks back. She cannot move or fire until she is.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | How she starts. |
| `can_stand` | boolean | Whether she has the strength to get up when Up is pressed. |
| `moves_as` | player_state; may be left out | What she was doing, where the drain only sets her look over it, as the giant Metroid's does: it goes on moving her beneath the drained look, at the speeds she had and by what she presses, as the cartridge's drained pose, set without its movement, leaves her moving by the movement of the pose before. When that movement puts her in a state of its own, a wall jump's, she is in it and the drain is over. With none, she is taken from rest and moved as the drained are. |
| `collapse_left` | whole number; may be left out | How many updates her collapse holds her still, let fall on her knees: from then she falls by herself, whatever else is moving her, as the cartridge's collapse hands her her fall with its cue. None for one not let fall. |

**Gives** drained_state: it, not begun.

#### `self:make_facing_forward_state(turned?)`

Makes one, for `change_state` or an answer that wants one: Facing forward and still, in the hands of something else: in her gunship or on her way into or out of it, or on the pad that sets her down in Ceres. She does nothing and goes where she is put until she is let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `turned` | boolean; may be left out | Whether she turns to face the screen where she stands, as she does going aboard her gunship, and is lifted as the cartridge's turn lifts her (turn to face forward); otherwise she is put in the front view about her middle, as where Ceres begins and where she lands on Zebes. |

**Gives** facing_forward_state: it, not begun.

#### `self:make_grabbed_state()`

Makes one, for `change_state` or an answer that wants one: Seized and carried by something, as Draygon carries her: she goes where she is taken and cannot move, but can still aim and fire. Her struggle against what holds her is the grip's, which goes on whatever she does in it (grip).

**Gives** grabbed_state: it, not begun.

#### `self:make_grapple_locked_state(crouched, hung_from_x, hung_from_y)`

Makes one, for `change_state` or an answer that wants one: Held in place by the grapple beam, as the cartridge holds her when the line takes hold fired level or downward from a body that is not moving up or down: she does not swing. She is put where the line's end is, less where a line fired so leaves a standing body, and stays there, standing or crouched as she was, for as long as the attack is held and the line holds. Then, on the update after, the line ends and she stands or crouches again with her speeds cleared; she does not move meanwhile.

| Given | Written as | What it is |
| --- | --- | --- |
| `crouched` | boolean | Whether she was crouched, and is held so, or stood. |
| `hung_from_x` | number | Where her middle was in the room. Across. |
| `hung_from_y` | number | Where her middle was in the room. Down. |

**Gives** grapple_locked_state: it, not begun.

#### `self:make_grapple_locked_state_with_crouched_and_at_and_aim(crouched, at_x, at_y, aim)`

Makes one, for `change_state` or an answer that wants one: Held in place by the grapple beam, as the cartridge holds her when the line takes hold fired level or downward from a body that is not moving up or down: she does not swing. She is put where the line's end is, less where a line fired so leaves a standing body, and stays there, standing or crouched as she was, for as long as the attack is held and the line holds. Then, on the update after, the line ends and she stands or crouches again with her speeds cleared; she does not move meanwhile.

| Given | Written as | What it is |
| --- | --- | --- |
| `crouched` | boolean | Whether she is held crouched, and not standing. |
| `at_x` | number | Where in the room her middle is put. Across. |
| `at_y` | number | Where in the room her middle is put. Down. |
| `aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | The way she aims while she is held. |

**Gives** grapple_locked_state: it, not begun.

#### `self:make_grapple_released_state(swing_look, swing_view?, turns_to)`

Makes one, for `change_state` or an answer that wants one: Her flight after letting go of a swing on the grapple beam, as the cartridge flies her: it is not a jump. It begins on the update the swing lets go, with the speeds the swing gave her, and moves her on that update too. Her speed across only slows, by the release's own move values, whatever is held; her speed up wears away under gravity. It is over, and she is in an ordinary jump from the next update, once her rise has passed its top, on any update she moves down, or at a ceiling, and at once when she fires her grapple's line again. A flight over on the update it begins leaves her where she is on the next, and she is in the jump from the one after. On the update it begins she is still shown as she swung, and the view still follows her as it followed the swing's last update: slowly, if the swing was turning fast. A knockback waits through its first two updates, as it waits through the swing, and through those two her body is still the swing's. She faces as she swung until its first update has moved her, so the speed across the swing gave her carries her that way on it, and then the way the swing let her go: the cartridge's swing pose is hers until it changes her pose on the next ($9B:CB8B).

| Given | Written as | What it is |
| --- | --- | --- |
| `swing_look` | text | The swing's look as she let go, "grappling_" and the way the line ran. |
| `swing_view` | something of the game's own, to keep and to give back; may be left out | How the view follows her on the flight's first update. |
| `turns_to` | one of "left", "right" | The way she faces once the flight's first update has moved her. |

**Gives** grapple_released_state: it, not begun.

#### `self:make_grapple_wall_grab_state(at_x, at_y)`

Makes one, for `change_state` or an answer that wants one: Holding onto a wall with the grapple beam, as the cartridge has it: a swing stopped by her hand at one of the angles its data names leaves her against the wall, in the wall's own pose. She stays while the attack is held and the line holds. Let go, the pose and the line stay for a window of updates more, in each of which a fresh press of the jump with a wall within the probe's reach on the side she faces is a wall jump, away from it. The update that finds the window run out drops her, and feels for no wall. A wall jump or a drop is made on the update after it is decided, as the line ends; she does not move meanwhile. Dropped, she is crouched aiming diagonally down, as the wall's pose is.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where in the room her middle is put, as the stop the swing came to gives it. Across. |
| `at_y` | number | Where in the room her middle is put, as the stop the swing came to gives it. Down. |

**Gives** grapple_wall_grab_state: it, not begun.

#### `self:make_grappling_state()`

Makes one, for `change_state` or an answer that wants one: Swinging on the grapple beam in her swinging pose: she is nothing but the end of the line, which the line's swing puts where it turns to (grapple swing); nothing moves her body through the room. Letting go of the attack, or losing what the line held, lets go: hanging still and straight down she drops, standing, on the update after, and otherwise she flies off at twice the swing's speed along the line's own direction, facing the way it turned. Stopped by her hand at one of the exact angles the swing's data names, she is left in that angle's pose: held crouched, or against a wall.

**Gives** grappling_state: it, not begun.

#### `self:make_moonwalking_state()`

Makes one, for `change_state` or an answer that wants one: Moonwalking: walking slowly backwards while the attack is held, still facing and firing the way she was. A jump turns her round, and the turn becomes a spin jump while the jump and the way she walked stay held; a turn made with the jump that runs out leaves her adrift in a spin with no jump begun.

**Gives** moonwalking_state: it, not begun.

#### `self:make_refilling_from_reserves_state()`

Makes one, for `change_state` or an answer that wants one: Being refilled from the reserve tanks after her energy ran out: energy comes back a little each update until she is full, which empties the tanks of what is left, or the tanks are empty. Where her reserves keep the rest (reserves keep the rest), being full leaves in them what she did not need, and the refill ends on the update after its last, the first that gives her nothing. She neither moves nor can be hit meanwhile, and everything else in the room waits. Her safety from a hurt runs down beneath it, unless the refill holds it (refill holds safety): then every update of it, its last too, keeps what is left of it. What she was doing is kept beneath it, neither left nor played, and she goes on in it once the refill is over. The energy is given as each update begins: on the update that leaves the tanks empty she is her own again before anything of it is decided, and that whole update is played, she and the enemies moving, as the cartridge's refill lets time run again before its last update's play.

**Gives** refilling_from_reserves_state: it, not begun.

#### `self:make_riding_elevator_state()`

Makes one, for `change_state` or an answer that wants one: Riding an elevator: facing forward, out of the player's hands, held above the elevator as it takes its turn. Her own movement is a step down of one pixel on each update the ride moves her, which the terrain under her feet stops. While the ride is leaving, that step is what meets the door of the shaft and the blocks the elevator rests on; otherwise she is carried past both. She meets no exit by overlapping it.

**Gives** riding_elevator_state: it, not begun.

#### `self:make_shinespark_state(lifted)`

Makes one, for `change_state` or an answer that wants one: A shinespark: with a shine stored, a jump taken up aiming level with her arm at rest, up or diagonally up winds her up and then launches her in a straight line, across, up or diagonally, faster and faster, hurting what she passes through and costing her energy as she goes. It ends against something solid, or when her energy runs low. There she is held while two echoes of her circle out, round and back in; then, after a moment, the echoes are let go and fly off, and she is free. How long they circle is counted on from what the last crash left (crash orbit travel). The circling echoes are no shots of hers; let go, each takes one of her shots' places, the second while one is free and the first only while two are, and one with no place is gone. As it ends it shows her looks the cue "shinespark_crashed" at the middle of her body.

| Given | Written as | What it is |
| --- | --- | --- |
| `lifted` | boolean | Whether its windup starts lifted off where she is, as one begun out of a jump does. |

**Gives** shinespark_state: it, not begun.

#### `self:make_shinespark_state_with_across_and_down_and_gain_lost(across, down, gain_lost?)`

Makes one, for `change_state` or an answer that wants one: A shinespark: with a shine stored, a jump taken up aiming level with her arm at rest, up or diagonally up winds her up and then launches her in a straight line, across, up or diagonally, faster and faster, hurting what she passes through and costing her energy as she goes. It ends against something solid, or when her energy runs low. There she is held while two echoes of her circle out, round and back in; then, after a moment, the echoes are let go and fly off, and she is free. How long they circle is counted on from what the last crash left (crash orbit travel). The circling echoes are no shots of hers; let go, each takes one of her shots' places, the second while one is free and the first only while two are, and one with no place is gone. As it ends it shows her looks the cue "shinespark_crashed" at the middle of her body.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way it flies across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way it flies down: -1 up, 0 neither. |
| `gain_lost` | boolean; may be left out | Whether a suit's light took the gain its flight rises by, so that it rises from rest by the pull of gravity alone: that of a windup which went on beneath her pose and ran out (windup beneath a pose). The light laid over the windup left the gain at nought, as the cartridge's leaves the words the windup set it in. |

**Gives** shinespark_state: it, not begun.

#### `self:make_shoved_state()`

Makes one, for `change_state` or an answer that wants one: Samus thrown aside by Ridley as he leaves Ceres, in the knockback's look: she is carried toward the nearer side of the screen as a knockback carries her, falling fast, until a wall stops her, and is then set down as a knockback sets her down. Only her movement is taken: she is still in control, and chooses what she has selected as ever.

**Gives** shoved_state: it, not begun.

#### `self:make_spin_jumping_state()`

Makes one, for `change_state` or an answer that wants one: A spin jump: the somersault a jump from a run is. It keeps its speed across only while its top speed caps it, while she is reversing, or while the way she faces is held; a dash still carries her whatever is held. It can jump off walls, jumps again in mid-air with the space jump, and hurts what it touches with the screw attack, or with a fully charged beam. Aiming or firing straightens her out of it into a jump; steering the other way turns the spin.

**Gives** spin_jumping_state: it, not begun.

#### `self:make_spin_jumping_state_with_start(start)`

Makes one, for `change_state` or an answer that wants one: A spin jump: the somersault a jump from a run is. It keeps its speed across only while its top speed caps it, while she is reversing, or while the way she faces is held; a dash still carries her whatever is held. It can jump off walls, jumps again in mid-air with the space jump, and hurts what it touches with the screw attack, or with a fully charged beam. Aiming or firing straightens her out of it into a jump; steering the other way turns the spin.

| Given | Written as | What it is |
| --- | --- | --- |
| `start` | one of "from_ground", "after_wall_jump", "turning", "respin", "adrift" | What she comes into the spin out of. |

**Gives** spin_jumping_state: it, not begun.

#### `self:make_standing_forward_state(look?, turns?)`

Makes one, for `change_state` or an answer that wants one: Standing in the front view in her own hands, as an elevator leaves her: she stays so, moving nothing and firing nothing, until right or left is held, which turns her to face that way, right before left. Nothing else she presses changes it. She makes no step down in it, so she does not stand at an elevator's door.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text; may be left out | The look she stands in: the front view's own, or the one she is already shown in, which then goes on unbroken, as the last picture of her appearance does where a saved game is taken up. |
| `turns` | boolean; may be left out | Whether she is turned to face the screen as she is put in it. Not when an elevator lets her go: she faces it already, in the body she boarded with, and nothing of her place changes. |

**Gives** standing_forward_state: it, not begun.

#### `self:make_wall_stopped_state()`

Makes one, for `change_state` or an answer that wants one: Stopped against a wall she ran into, as the cartridge's wall-stop pose: she moves as she does standing, and her input is asked in an order of its own. A jump from it is always a plain one, whatever is held. Forward with up or down runs again aiming that way; down pressed crouches; back with an angle action walks her backwards aiming that way, or turns her where walking backwards is switched off; up or an angle action alone stands her aiming; back turns her; forward runs, aiming ahead. Anything else leaves her as she is.

**Gives** wall_stopped_state: it, not begun.

#### `self:make_xray_state(under_open_beam?)`

Makes one, for `change_state` or an answer that wants one: Looking through the X-ray scope: taken up with the scope selected, while the run action is held she stands, or crouches, still; up and down swing the scope's cone, and what the cone passes over is shown for what it is. Everything else in the room waits. The way behind her held turns her round in it, as she turns standing or crouched, and the cone keeps its swing the other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `under_open_beam` | boolean; may be left out | Whether it is taken up under a beam of it still open. |

**Gives** xray_state: it, not begun.

### player: what your code may give

#### `add_body_power(self, power)`

Gives the player a body power, not yet active.

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | something of the game's own, to keep and to give back | The power, which the game keeps hold of to make it active. |

#### `body_power_stops(self, toucher)`

Whether an active body power saves the player from the touch of `toucher`: the power's hit is delivered to it there and then. An enemy's touch is then the player's attack on the enemy and never the enemy's on the player, whatever the enemy makes of the hit: one the power cannot harm does not harm them either. Anything else that touches them does nothing only when the hit hurt or destroyed it. A hit that hurts or destroys what it lands on ends the safety a hurt left the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `toucher` | something of the game's own, to keep and to give back | What touches the player, struck on its first enabled hurtbox if it has one. |

**Gives** boolean: whether it does.

#### `deliver_body_powers(self)`

Delivers each active body power's hit to whatever the body touches that is no enemy and nothing an enemy has launched. An enemy is struck in its own turn, as its touch is tried against the player (body power stops), and nowhere else: one the player's move has just brought them against is struck on the next update, when its turn comes. The enemies' shots are not struck at all, as none of them lands on a body that is an attack.

#### `body_breaks(self, power, type)`

Whether the hit of `power`, delivered by the body to the terrain, breaks a block of `type` that its kinds break. The engine's player breaks every one; a game's may spare some by how the body is as it meets them.

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | something of the game's own, to keep and to give back | The body power whose hit it is. |
| `type` | something of the game's own, to keep and to give back | The type of the block the hit's kinds break. |

**Gives** boolean: whether it does.

#### `on_body_power_landed(self, power, target, result)`

Called each time an active body power's hit has been delivered to something, with what became of it. The engine's player does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | something of the game's own, to keep and to give back | The power whose hit it was. |
| `target` | something of the game's own, to keep and to give back | What it was delivered to. |
| `result` | one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched" | What became of the hit. |

#### `dash_cap_now(self)`

The most a dash's speed gets to now, by the player's values and what they can do.

**Gives** number.

#### `dash_is_full(self)`

Whether the player's dash is at its full speed.

**Gives** boolean.

#### `has_stored_dash(self)`

Whether the player has a dash stored, to be launched by.

**Gives** boolean.

#### `store_dash(self)`

Stores the player's dash, where it is at its full speed and their values let them store one (stored dash updates): it is kept for that long, whatever becomes of the dash itself.

**Gives** boolean: whether it was stored.

#### `spend_stored_dash(self)`

Spends the dash the player has stored.

**Gives** boolean: whether there was one.

#### `stored_dash_asked(self, current)`

What the input asks of a player who can store a dash, plainly: running with their dash at its full speed, down pressed stores it, and the state is then asked itself; on the ground with one stored, the jump pressed spends it and launches them (launched state), ahead where the way ahead is held without up, and otherwise straight up. Null where it asks neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the state asked for; null for none.

#### `fold_dash(self)`

Adds the dash's speed into the player's own speed, the way that speed already goes, and leaves no dash.

#### `step_dash(self, building)`

Builds or keeps the player's dash for one update. While `building`, which a state says when the player is running freely with the dash action held, the dash gains speed up to its cap and becomes momentum. Otherwise a dash that became momentum is kept, and one that did not is lost.

| Given | Written as | What it is |
| --- | --- | --- |
| `building` | boolean | Whether the dash may gain on this update. |

#### `dash_is_held(self)`

Whether the dash action is held; a game may hold it for the player.

**Gives** boolean.

#### `be_given_dash(self, speed)`

Leaves the player a dash's speed outright, their momentum as it was: for something of a game's that carries them at a speed of its own and, broken off, leaves that speed to carry them on as a dash's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The dash's speed as a size, in pixels an update; less than nothing is an error. |

#### `lose_momentum(self)`

Ends the player's momentum and their dash with it.

#### `lose_momentum_to_block(self)`

Ends the player's momentum and their dash with it as a block that takes momentum has them (on momentum taken by block).

#### `on_momentum_taken_by_block(self, had_momentum)`

Called as a block that takes momentum (stops momentum) has the player, whether they had momentum or not (`had_momentum`): by default as any other loss of momentum. A game whose blocks end it by a way of their own, leaving out what its other endings of it do, says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `had_momentum` | boolean | Whether they had momentum. |

#### `speed_kept_where_momentum_is_taken(self, own)`

How much of `own`, the player's own speed across, a block that takes momentum (stops momentum) leaves them on an update they are in it: plainly none.

| Given | Written as | What it is |
| --- | --- | --- |
| `own` | number | Their own speed across. |

**Gives** number: how much of it they keep.

#### `end_momentum(self)`

Ends the player's momentum and leaves the dash's speed as it is: it still carries them until something that keeps a dash only with momentum next looks at it.

#### `on_dash_stepped(self)`

Called as a state steps the player's dash (step dash), before the step, building or not, and after a dash that becomes momentum on this update has begun it: on every update whose movement is one that a dash carries on through. A game whose player's dash at full pace does something more for as long as they move so says it here.

#### `on_momentum_began(self)`

Called as a dash becomes momentum.

#### `on_momentum_lost(self)`

Called as the player's momentum is lost.

#### `can(self, ability)`

Whether the equipment the player has on lets them do `ability`.

| Given | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability, by its name, as "high_jump". |

**Gives** boolean: whether they can.

#### `owns(self, equipment)`

Whether the player owns `equipment`.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "double_jump". |

**Gives** boolean: whether they own it, switched on or not.

#### `grant(self, equipment)`

Gives the player `equipment`, switched on.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment, by its name, as "double_jump". |

#### `amount(self, what)`

How much of `what` the player has: "energy", "rockets" and the others their data names.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |

**Gives** whole number: how much of it they have now.

#### `capacity(self, what)`

The most of `what` the player can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |

**Gives** whole number: the most of it they can hold.

#### `add(self, what, quantity)`

Gives the player `quantity` of `what`, up to the most they can hold.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `quantity` | whole number | How much is given. |

#### `expand(self, what, by)`

Makes the most of `what` the player can hold `by` more, and gives them as much.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `by` | whole number | How many more can be held, and are given. |

#### `spend(self, what, quantity)`

Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The amount, by its name, as "rockets". |
| `quantity` | whole number | How much is taken. |

**Gives** boolean: whether they had it, and it was taken.

#### `holds(self, action)`

Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it is held on this update.

#### `pressed(self, action)`

Whether the player began to hold `action` on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action, by its name, as "jump". |

**Gives** boolean: whether it was pressed on this update and not before.

#### `intent_named(self, action)`

The intent named `action`, which code may ask after.

| Given | Written as | What it is |
| --- | --- | --- |
| `action` | text | Its name. |

**Gives** something of the game's own, to keep and to give back: the intent.

#### `speed(self)`

The player's speed across and down, an update. Set, it settles their course up or down too (be given speed).

**Gives** x: number, y: number.

#### `move_across(self, distance)`

Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for leftward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `move_down(self, distance)`

Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, in pixels; less than nothing for upward. |

**Gives** boolean, whether it was stopped: whether something stopped them short.

#### `is_in_control(self)`

Whether the player is in control of themselves, one thrown up by their own bomb among them: not while a hit throws them, they are dying, or a move of theirs runs its course whatever they press. Held by something, whether they were as it took hold; a hit's throw is stopped by the hold, and does not count.

**Gives** boolean.

#### `enter_state(self, file)`

Puts the player in the state that is the code `file`, a path in the mod, until it finishes.

| Given | Written as | What it is |
| --- | --- | --- |
| `file` | text | The file of code, by its path in the mod, as "code/lifted.luau". |

#### `drop_into_smaller_form(self, drop)`

Moves the player's middle down by `drop` whole pixels as they shrink into a smaller form, or as far as the room leaves room for: the smaller body's own drop, which only the room itself stops. A game says how the room is felt for.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop` | whole number | How far, in whole pixels. |

#### `form_or(self, form)`

The form named `form` when the player has one of that name, and otherwise the upright form.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, as jumping. |

**Gives** text: the form's name.

#### `try_set_form(self, form, around_middle, at_once)`

Changes the body's form, if the new form fits (fit form), and returns whether the player is in it. For a change in the midst of a state; the form a state is entered in is the state's to name (enters in).

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; the one they are in is answered yes at once. |
| `around_middle` | boolean | Whether the body keeps its middle where it can, on the ground as in the air. |
| `at_once` | boolean | Whether the body has the form's shape from this moment, and not from the player's next update. |

**Gives** boolean: whether they are in it.

#### `take_form_or_its_answer(self, form, around_middle)`

Changes the body's form within a state, as try set form does, but where the fitting answers with another form than the one asked for and the one they have, takes that answer, as entering a state does (admit), and returns the state of that form for the player to go on into, plainly aimed; null otherwise, the form taken or not.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean | Whether the body keeps its middle where it can, on the ground as in the air. |

**Gives** player_state or nil: the state to go on into; null for none.

#### `take_form_outright(self, form, feet_kept, at_once)`

Takes `form` where the player is, with no room felt for it, as a pose set outright: the middle of the body stays where it is, or, with `feet_kept`, the foot of the body does and the middle moves by the difference of the two heights. A change of form is no move of the player's: with the feet kept, the view takes them to have stood as much higher or lower. For a change in the midst of a state, or one made just before a state is entered whose form it then already is, so that the state fits nothing (enters in). With `at_once` the body is the new form's from this moment.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; the one they are in changes nothing. |
| `feet_kept` | boolean | Whether the feet stay where they are; otherwise the middle does. |
| `at_once` | boolean | Whether the body has the form's shape from this moment, and not from the player's next update. |

#### `can_take_form(self, form, around_middle)`

Whether the body could take `form` where it is, as try set form would place it.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean | Whether it would be fitted about the middle, on the ground as in the air. |

**Gives** boolean: whether it could.

#### `form_answered_for(self, form, around_middle)`

The form the fitting answers with when `form` is asked for where the body is, changing nothing: the form itself where it fits, another where the game's fitting puts the player in one in its place, and null where they would stay as they are. A question meets nothing: what its tries reached and were stopped by is no part of what the body met on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean | Whether it would be fitted about the middle, on the ground as in the air. |

**Gives** text or nil: the form's name; null where they would stay as they are.

#### `fit_form(self, form, around_middle)`

Fits `form` to the body where it is, changing nothing: the form taken, where that leaves the player, and whether the view takes them to have stood there. The engine's own fitting takes the first place the form fits: on the ground with the feet where they are; in the air, or when `around_middle` is asked for, with the middle of the body where it is, or failing that the feet, or failing that the head; and with no such place the player stays as they are. A game whose player fits its forms another way, or is put in another form when one does not fit, fits them here.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form asked for, another than the one the player is in. |
| `around_middle` | boolean | Whether the body keeps its middle where it can, on the ground as in the air. |

**Gives** something of the game's own, to keep and to give back: how the form fits.

#### `feel_for_form(self, form, around_middle)`

Feels for room for `form` where the body is, as a change of pose does, for one that has none: the player keeps their form and their whole pixel, and is at the part of a pixel up and down that the tries left, as the cartridge's test of a taller pose leaves its position where a block stops it ($91:FDAE, $94:8FB6).

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |
| `around_middle` | boolean | Whether it is felt for about the middle. |

#### `take_fit(self, fit)`

Puts the player where a fitting leaves them, in the form it gives, and returns that form: null when they stay in the form they have.

| Given | Written as | What it is |
| --- | --- | --- |
| `fit` | something of the game's own, to keep and to give back | What fit form came to; the player goes to its place even where it gives no form. |

**Gives** text or nil: the form's name; null when they stay in the form they have.

#### `admit(self, asked)`

The state the player enters when `asked` is asked for (enters in). A state that names the form it is entered in has that form fitted first: fitted, it is entered; not fitted, the player stays in the state they are in; answered with another form, the player is in the state that goes with that form, or stays in the one they are in when it is of that kind already. A form asked for unfitted (unfitted) is taken where they are and the state entered.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | something of the game's own, to keep and to give back | The state asked for, whoever asks it. |

**Gives** something of the game's own, to keep and to give back: the state to enter; the one the player is in where they stay.

#### `state_for(self, form)`

The state that goes with a form the player was put in when the form a state asked for did not fit.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form they have been put in, by its name. |

**Gives** player_state: the state.

#### `place_in_form(self, form, around_middle)`

Where the player would be in another form: the first place the form fits, or null when it fits nowhere.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; one no taller than theirs fits wherever they are. |
| `around_middle` | boolean | Whether the middle, the feet and the head are each tried though they stand on the ground. |

**Gives** x: number or nil, y: number or nil: the place; null for none.

#### `half_height_of(self, form)`

How far the body reaches above and below its middle in a form.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name; one the player does not have is an error. |

**Gives** whole number: how far, in pixels.

#### `body_rect_for(self, form)`

The body's rectangle in a form, from the player's place at its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name. |

**Gives** left: whole number, top: whole number, width: whole number, height: whole number: the rectangle.

#### `apply_form(self, form)`

Takes a form. The body and the hurtbox keep the shape they had for the rest of the update: the form's own shape is theirs from the player's next update on (publish form), so whatever meets the player before then meets the body they had. The medium they move in is asked afresh, though: it goes by the feet of the form they have as it is asked, and those have moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, for which room has been felt already where it had to be. |

#### `publish_form(self)`

Puts the body and the hurtbox in the shape of the form the player is in.

#### `add_collider(self, name, role)`

Adds a collider the player's scene did not supply.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | What its node is called. |
| `role` | one of "body", "hurtbox", "hitbox", "solid" | The part it plays: to move by, or to be hit on. |

**Gives** text, the name of the part: the collider.

#### `die(self)`

Starts the player dying. Play hands over to the game's death on the update the room settles it (create death mode).

#### `on_dying(self, from)`

Called as the player begins to die, still in `from`, the state they were in. A game whose player keeps something of what they were doing through their death notes it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state they are in as their energy is found gone. |

#### `is_hit_by(self, side)`

Whether a hit of `side` is the player's to take.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "player", "enemies", "neutral" | Whose hit it is. |

**Gives** boolean: whether it is: any but the player's own.

#### `hurt_at(self)`

The update a hit last hurt the player on. Energy lost any other way (a room's heat, a drain, a move that costs it) leaves it, so what shows a hit (the visor's shake, the energy readout's flash) shows hits alone.

**Gives** whole number.

#### `take_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, part)`

A hit has reached the player, who is hurt by it and knocked back unless something of theirs keeps it off.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `part` | text, the name of the part | What of the player it reached. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what came of it.

#### `meet_own_shots(self, shots)`

Called on each update that any of the player's own shots meets them (turn on launcher), once the player's shots have moved and before the enemies act. The first of them that lies on the player's hurtbox lands as a hit from where it is, and is gone on its next update with nothing left behind; no more than one lands on an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots` | table, a list of shot | The shots that meet the player this update, in the room's order. |

#### `own_shot_on(self, shots)`

The first of `shots` whose area lies on the player's hurtbox, by whole pixels; none where none does.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots` | table, a list of shot | Shots of the player's own that meet them. |

**Gives** shot or nil: the shot; null for none.

#### `side_of(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

The side a hit comes from, which the player is knocked away from. A hit that says where it is, as a shot's does, comes from the side of that place, by whole pixels, one level with the player's own counting as from their left; one that does not comes from behind the way it was travelling; and one with neither, as a spike's, from the side the player's pose is on (pose facing).

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** one of "left", "right": the side.

#### `pose_facing(self)`

The side the player's pose is on, as the game has its poses: the way the player faces, but in a pose that looks one way and goes the other, the way it goes. A hit that says neither where it is nor which way it goes comes from that side, and others that ask which way the player faces may ask it.

**Gives** one of "left", "right".

#### `sap(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Takes a hit's energy from the player and nothing more: they are not knocked back and not made invincible. For something that feeds on the player while it clings to them.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `lose_to_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, energy)`

Takes the energy a hit or a sap costs the player: at most what they have.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `energy` | whole number | What it costs. |

#### `settle_empty_energy(self, may_die, may_be_saved)`

Settles what follows from the player having no energy left. The room asks once in each update, when its sequences have played: until then a player whose energy is gone plays the update on like any other, is hit again, and may be given energy back. With none left they are saved if what they are saves them (survives empty energy), and otherwise die, unless `may_die` is false, as when the update has also taken them into an exit: then they go on with none, to be asked again on a later update.

| Given | Written as | What it is |
| --- | --- | --- |
| `may_die` | boolean | Whether the player may begin to die on this update. |
| `may_be_saved` | boolean | Whether what the player is may save them on this update. |

**Gives** one of "not_gone", "saved", "dying", "withheld": what was settled.

#### `energy_lost_to(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

The energy `hit` would take from the player as they are equipped now.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** whole number: how much energy.

#### `begin_enemy_shots(self)`

Whether the enemies' shots are tried against the player on this update. The room asks once, when all the shots have moved and its objects have played, before any is tried; none is, once the player is dead or dying. A game with times at which no shot can reach the player says so here.

**Gives** boolean: whether they are.

#### `end_enemy_shots(self)`

Called when the enemies' shots have all been tried against the player on this update.

#### `shrugs_off(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Whether a hit is shrugged off because the player was hurt a moment ago. It is while they are invincible, unless the game says otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: whether it is.

#### `accepts_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Whether a hit can land on the player at the moment: plainly, in any state but one in which they cannot be touched (i untouchable).

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: whether it can.

#### `damage_from(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

The energy a hit takes from the player, which the game says: its equipment may lessen a hit.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** whole number: how much energy.

#### `armour_divisor(self)`

What the player's armour divides damage by: that of the first of their armours whose ability they have (armours), and 1 with none.

**Gives** whole number.

#### `is_low_on_energy(self)`

Whether the player is low on energy: at or below what their values say (low energy).

**Gives** boolean.

#### `note_low_energy(self)`

Looks at whether the player is low on energy, once an update, and tells of it as that begins and as it ends (on low energy changed). One who is dying is not low.

#### `forget_low_energy(self)`

Forgets that the player was low on energy: one who still is, is told of it again as it is next looked at.

#### `on_low_energy_changed(self, low)`

Called as the player's energy falls low, and as it recovers: a game that warns of it starts and stops its warning here.

| Given | Written as | What it is |
| --- | --- | --- |
| `low` | boolean | Whether it is low now. |

#### `survives_empty_energy(self)`

Called when the player's energy has run out, before they die. A game that has something to fall back on, such as a reserve, uses it here and returns true.

**Gives** boolean: whether they live on.

#### `on_hurt(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, from)`

Called when a hit has hurt the player without killing them: whether it knocks them back, and for how long it leaves them safe if not the usual, is the game's to say.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `from` | one of "left", "right" | The side the hit came from. |

#### `be_invincible_for(self, updates)`

Makes the player unable to be hurt for `updates` updates, as after a hit.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | For how many updates, sixty to a second; 0 ends it. |

#### `hold_invincible_an_update(self)`

Gives the player, asked as an update begins (as update begins), one update more of being unable to be hurt, added after the update's count: what is left of it stays as it was over the update, and one already over runs for that update alone, since the count is raised by one before an update's end takes one off.

#### `tethers_on_them(self)`

How many tethers tie the player now.

**Gives** whole number.

#### `note_tied_by(self, tether)`

Notes that `tether` has tied the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which has just tied them. |

#### `note_untied_by(self, tether)`

Notes that `tether` ties the player no longer.

| Given | Written as | What it is |
| --- | --- | --- |
| `tether` | something of the game's own, to keep and to give back | The tether, which has ended. |

#### `tether_limit(self)`

The pixels the player's place is kept within by the tethers that tie them: what is within every one's limit, which is nothing where two leave nothing between them; null while none ties them.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `tied(self, options)`

A move's options with what the player's tethers keep them within, for a move of their body.

| Given | Written as | What it is |
| --- | --- | --- |
| `options` | something of the game's own, to keep and to give back | How the move meets terrain and solids. |

**Gives** something of the game's own, to keep and to give back: the same options while nothing ties them; otherwise those kept within the tethers' limit.

#### `thrown(self)`

The throw carrying the player, while a hit has thrown them; null otherwise.

**Gives** something of the game's own, to keep and to give back or nil.

#### `be_thrown_by_own_blast(self, blast_x, blast_y)`

Throws the player by a blast of their own at `blast`, plainly: where their values give such a throw a length (own blast throw updates) and nothing throws them already, they are knocked back away from it for that long, unhurt; one right over it is thrown the way behind them.

| Given | Written as | What it is |
| --- | --- | --- |
| `blast_x` | number | Where the blast is, in the room. Across. |
| `blast_y` | number | Where the blast is, in the room. Down. |

**Gives** boolean: whether a throw was asked for.

#### `grip(self)`

The grip that holds the player until they break free or it lets them go; none when nothing grips them.

**Gives** something of the game's own, to keep and to give back or nil.

#### `seize(self, grip)`

Seizes the player in `grip`: they are held (seized in), once the game's player has been told (on seized).

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip, which says how many struggles free them. |

#### `on_seized(self, grip)`

Called as a grip takes hold of the player, before they are put in the state they are held in.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip. |

#### `seized_in(self, grip)`

The state the player is held in by `grip`: plainly one in which they can do nothing (gripped state).

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip that has taken hold of them. |

**Gives** player_state: the state.

#### `struggle_count(self)`

What the player's struggles against a grip are counted on, where the game keeps that count itself; null for the grip's own.

**Gives** something of the game's own, to keep and to give back or nil.

#### `let_go_of(self, grip)`

Lets the player go from `grip`, by their struggle or by what held them: they stand, on the ground or not, aiming ahead, with no speed of their own across and at rest up and down, whatever they were doing in it. A dash's speed is left them. A grip that no longer holds them lets nothing go.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip that lets go or was broken. |

#### `end_grip(self, grip)`

Frees the player from `grip` and does nothing else: what lets them go so puts them in whatever it has them do itself, as a release that sets a pose of its own does. A grip that no longer holds them frees nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `grip` | something of the game's own, to keep and to give back | The grip that lets go. |

#### `struggle_in_grip(self)`

Tries the player's struggle against the grip that holds them, once they have moved on an update, whatever they do in it: free, they stand.

#### `moved_instead_by(self)`

What of a game's moves the player in place of the state they are in (i moves in stead), while the game has it do so; null otherwise. A throw moves them ahead of it. Being put into a state from outside (change state) ends it, as it ends a throw.

**Gives** something of the game's own, to keep and to give back or nil.

#### `be_thrown(self, thrown)`

Begins a throw: from now it moves the player in place of the state they are in, and they rise by the medium's knockback speed. The state they are in and the game's player are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | something of the game's own, to keep and to give back | The throw, its way and its time set. |

#### `end_throw(self)`

Ends the throw carrying the player, if one is.

#### `throw_ran_out(self)`

Whether the throw that carried the player ran out of time on this update: it moved them, and is over. A game whose player takes up something on that very update that a knockback's end bears on asks it here.

**Gives** boolean.

#### `end_throw_run_out(self)`

Ends the throw carrying the player because its time is up, which gives their input back to their state (unlock input to state).

#### `go_on_thrown(self, thrown)`

Lets a throw that was carrying the player go on carrying them, as it stands, into the state they have just been put in.

| Given | Written as | What it is |
| --- | --- | --- |
| `thrown` | something of the game's own, to keep and to give back | The throw, with the time it has left; nothing is told of it and the rise it gave is left alone. |

#### `on_thrown(self)`

Called as a throw takes the player. A game whose player does something of its own as a knockback begins does it here.

#### `knock_back(self, from)`

Knocks the player back, away from `from`, once they have next moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | one of "left", "right" | The side what struck them is on. |

#### `knock_back_for(self, from, updates)`

Knocks the player back, away from `from`, for `updates` updates, once they have next moved. A throw already carrying them is renewed with this one's way and time at once, whatever they are doing: a knockback asked for outright renews the one under way. Its time is counted as a fresh one's is, from after their next movement: that movement is a carry of the renewed throw, so the throw is given an update more for it. A knockback the player still carries with no throw is renewed as the game says (renews knockback carried), and none is begun.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | one of "left", "right" | The side what struck them is on. |
| `updates` | whole number | How long the throw lasts, in place of what knockbacks usually last. |

#### `renews_knockback_carried(self, updates)`

Renews, for `updates` updates, a knockback the player is still in though no throw carries them, one whose movement went back to their pose before its time ran out, and says whether there was one. A knockback asked for meanwhile begins none of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How long the knockback lasts from now. |

**Gives** boolean: whether there was one, and it was renewed.

#### `knockback_waits(self)`

Whether a knockback is waiting to begin (knock back): what a game's player would ask of their own on the same update, a knockback outranks, as bombs may not throw the player as one begins.

**Gives** boolean.

#### `end_knockback_within(self, updates)`

Cuts a knockback short: one still waiting to begin is called off, and a throw carrying the player is left no more than `updates` of their movements still to come.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | The most movements the throw may still make; one with fewer left keeps those. |

#### `stopped_by_wall(self)`

The state a runner is in once a wall has stopped them, which the game names.

**Gives** player_state: the state.

#### `moved_against_wall(self)`

Whether the player moved through the latest update as one who has run into a wall: the game says, by the state it has for it. What is used by being run against asks this.

**Gives** boolean.

#### `holds_on_them(self)`

How many holds have the player now.

**Gives** whole number.

#### `is_only_locked_out(self)`

Whether the player is held only by holds that lock them out of their controls (only locks out): a hurt knocks them back as though nothing held them.

**Gives** boolean.

#### `note_held_by(self, hold)`

Notes that `hold` has taken the player.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which has just begun. |

#### `note_let_go_by(self, hold)`

Notes that `hold` has let the player go. Returns whether another hold still has them.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | The hold, which holds them no longer. |

**Gives** boolean: true while a hold other than that one has them.

#### `struggles_against(self, hold)`

Whether the player's struggles count against `hold` now: it is the first of the holds on them that can be struggled out of. They struggle against one hold at a time.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | something of the game's own, to keep and to give back | One of the holds on them. |

**Gives** boolean: true for the hold their struggles are counted by.

#### `be_let_go_by_all(self)`

Has every hold on the player let them go, as the room they were taken in is left.

#### `hold_as_they_are(self, shown_still)`

Takes hold of the player as they are: what they were doing is kept beneath the hold, neither left nor played, with the speed they had, and letting go (release) has them go on in it as though nothing had happened. A player already held stays held as they are.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown_still` | boolean | Whether they are shown still while held (shown still). |

#### `cover_with(self, over)`

Puts the player in `over` on top of what they are doing, which is kept as it is beneath it, neither left nor played, as a hold that keeps them as they are does (hold as they are): for a state of a game's that stops the player where they are and has them go on from there. release takes it away again. A player whose state already keeps another beneath it is simply put in the state given.

| Given | Written as | What it is |
| --- | --- | --- |
| `over` | player_state | The covering state; laid over what they do, it is entered with no form fitted for it. |

#### `swing_asked(self, current)`

What the input asks of a player who has a swing, plainly: standing or running, with what it needs, the press of its action swings (swinging state). Null where it asks none.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the swing; null for none.

#### `swings_in_order(self)`

The player's swings in the order they are asked: the plain one, then the named ones as written.

**Gives** something of the game's own, to keep and to give back: the swings; none for a player with none.

#### `count_swing_actions_held(self)`

Counts this update's holding of each action a swing is asked by.

#### `waits_to_dodge(self)`

Whether the player waits out a dodge just made, and may not dodge.

**Gives** boolean.

#### `dodge_asked(self, current)`

What the input asks of a player who can dodge, plainly: in control, with what it needs, the press of its action dodges the way they face (dodging state), once in the air until they next stand on the ground. Null where it asks none.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the dodge; null for none.

#### `begin_ledge_grace(self)`

Begins the grace a player's values give them after walking off a floor (ledge grace updates).

#### `keep_jump_press(self)`

Keeps this update's press of the jump for a landing, where the player's values keep one, and counts down one kept.

#### `may_wall_jump(self)`

Whether the player may jump off a wall: their values say so and they have what it needs.

**Gives** boolean.

#### `air_jumps_left(self)`

How many more times the player may jump again in the air before they next stand on the ground.

**Gives** whole number.

#### `wall_to_jump_from(self)`

The side of the player a wall they could jump off is on: one within their reach of it (wall jump reach), the side behind them looked at first. None with no wall so near.

**Gives** one of "left", "right" or nil: the side; null for no wall.

#### `air_move_asked(self, current)`

What the jump pressed in the air asks of a player who is jumping, falling or jumping off a wall, plainly: with a wall within reach and the player able to jump off walls, they turn their back to it and jump off it (wall jumping state); otherwise, with a jump in the air left to them, they jump again where they are (in air). Null where it asks neither, and the state is asked itself. A jump still gathering itself on the ground is not in the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in. |

**Gives** player_state or nil: the state asked for; null for none.

#### `jump_pressed(self)`

Whether the jump counts as pressed this update: pressed since the update before, or still held from a little before a landing or the end of a turn on the last update, where the game gives the player that.

**Gives** boolean.

#### `jump_is_kept(self)`

Whether a jump held since before this update counts as pressed on it (jump pressed).

**Gives** boolean.

#### `arm_jump_buffer(self)`

Lets a jump already held count as pressed afresh on the next update, if it has not been held too long. Called as the player lands on their feet and as a turn ends, on the ground or in the air. A chance taken starts the count of how long the jump has been held again, whether or not the press then does anything.

#### `take_jump_buffer(self)`

Works out, at the start of an update, whether a held jump counts as pressed afresh; the chance is then spent.

#### `count_jump_held(self)`

Counts, at the end of an update, how many updates running the jump has been held beyond its first.

#### `count_jump_held_by(self, input)`

Counts how many updates running the jump has been held beyond its first, by `input`.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What is held on the update counted. |

#### `head_is_in_liquid(self)`

Whether the player's head is under the room's liquid, whatever their equipment makes of it.

**Gives** boolean.

#### `feet_are_in_liquid(self)`

Whether the player's feet are in the room's liquid, whatever their equipment makes of it.

**Gives** boolean.

#### `is_in(self, liquid, point_x, point_y)`

Whether a point of the player is in a liquid the player meets: one held back, as behind glass, is not met (is met).

| Given | Written as | What it is |
| --- | --- | --- |
| `liquid` | something of the game's own, to keep and to give back | The room's liquid. |
| `point_x` | number | The point, in the room, as the player's feet or head. Across. |
| `point_y` | number | The point, in the room, as the player's feet or head. Down. |

**Gives** boolean: whether it is.

#### `is_hindered_by_liquid(self)`

Whether the player's feet are in a liquid that hinders them.

**Gives** boolean.

#### `is_wholly_in_liquid(self)`

Whether the top of the player's body is in a liquid that hinders them.

**Gives** boolean.

#### `splash(self)`

Leaves the liquid's splash, and asks for its sound, as the player's feet cross its surface either way.

#### `on_splashed(self, liquid, entered)`

Called as the player's feet have crossed a liquid's surface, once the splash is left and its sound asked for: what a game's player asks for here follows the splash's sound. The engine's player does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `liquid` | something of the game's own, to keep and to give back | The liquid whose surface was crossed. |
| `entered` | boolean | Whether the feet went into it; otherwise they came out. |

#### `hindering_liquid(self, point_x, point_y)`

The room's liquid, when `point` is under it and the player's equipment does not let them move in it as in air.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_x` | number | The point of the player asked about, in the room. Across. |
| `point_y` | number | The point of the player asked about, in the room. Down. |

**Gives** something of the game's own, to keep and to give back or nil: the liquid; null for none.

#### `find_medium(self)`

Works out the medium the player is in.

**Gives** something of the game's own, to keep and to give back: the medium.

#### `medium_at(self, point_x, point_y)`

The medium a point of the player is in: the liquid it is under, when that hinders them and they have a medium of its name, and otherwise air.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_x` | number | The point of the player asked about, in the room. Across. |
| `point_y` | number | The point of the player asked about, in the room. Down. |

**Gives** something of the game's own, to keep and to give back: the medium.

#### `mediums_in_force(self)`

The mediums the player moves in now: their own (mediums), unless the game's rules of movement in force give them others of the same names.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `speed_halvings(self)`

How many times over the player's speed across is halved by things clinging to them. Whatever clings says how many (be slowed); it is never taken above most speed halvings.

**Gives** whole number.

#### `most_speed_halvings(self)`

The most times the player's speed across can be halved.

**Gives** whole number.

#### `slowed(self, distance)`

A distance across moved this update, halved as many times as the player is slowed. Their own move across is (move across); a state that moves them across by a speed of its own asks it of that speed.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The distance, leftward when less than nothing. |

**Gives** number: the distance left.

#### `in_liquid(self, distance)`

A distance moved this update, slowed by the liquid the player is in when they have no medium of its name: such a player moves by air's values and the liquid's own share of them.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The distance along either axis, its sign kept. |

**Gives** number: the distance left.

#### `be_slowed(self, times)`

Has what clings to the player halve their speed across so many times, in place of however many it was; none frees them of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `times` | whole number | How many times their speed across is halved. |

#### `be_moved_to(self, at_x, at_y)`

Puts the player where something that holds, carries or pushes them has them be, with no terrain asked. What moves them against their will moves them by this and the members after it, and writes nothing of theirs.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where they are put. Across. |
| `at_y` | number | Where they are put. Down. |

#### `be_moved_by(self, by_x, by_y)`

Moves the player by as much as something that holds, carries or pushes them moves them, with no terrain asked.

| Given | Written as | What it is |
| --- | --- | --- |
| `by_x` | number | How far they are moved. Across. |
| `by_y` | number | How far they are moved. Down. |

#### `be_moved_across_unfollowed(self, at_x, at_y)`

Puts the player somewhere (be moved to) and has the view take them to have stood there across, so that it does not follow the move as one of their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where they are put. Across. |
| `at_y` | number | Where they are put. Down. |

#### `be_moved_down_unfollowed(self, at_x, at_y)`

Puts the player somewhere (be moved to) and has the view take them to have stood there up and down, so that it does not follow the move as one of their own.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where they are put. Across. |
| `at_y` | number | Where they are put. Down. |

#### `be_stopped(self)`

Takes all the player's speed from them, as something that has hold of them does.

#### `be_stopped_up_or_down(self)`

Takes the player's speed up or down from them and leaves their speed across.

#### `be_turned_back_up_or_down(self)`

Turns the player's speed up or down the other way, as much as it was.

#### `be_slowed_up_or_down_to(self, whole)`

Cuts the player's speed up or down to so many whole pixels an update, the way it goes and its part of a pixel kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `whole` | whole number | The whole pixels an update it is cut to. |

#### `be_turned_to_face(self, way)`

Turns the player to face a way, as something that takes hold of them does.

| Given | Written as | What it is |
| --- | --- | --- |
| `way` | one of "left", "right" | The way they are turned to face. |

#### `let_aim_go(self)`

Has the player aim at nothing but what is ahead of them.

#### `drain(self, energy)`

Takes energy from the player outright: no equipment lessens it, they are not knocked back and not made invincible. For what has worked out itself how much it takes (sap for a hit's).

| Given | Written as | What it is |
| --- | --- | --- |
| `energy` | whole number | How much is taken. |

#### `restore(self, amount, by)`

Gives the player back some of an amount they carry, as something that heals them does.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount's name. |
| `by` | whole number | How much of it is given. |

#### `restore_all(self, amount)`

Gives the player back all they can carry of an amount.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount's name. |

#### `add_ongoing_damage(self, source, hundredths)`

Adds to the ongoing damage the player takes this update, from something that is touching them. It is taken with the room's own, unless the player's equipment cancels its source.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | What does it, by the name the player's values cancel it by. |
| `hundredths` | whole number | How much it does on this update, in hundredths of a point of energy, 0 or more. |

#### `standing_sink(self, pull)`

How far a player standing still is taken down by a block's pull on one update: the pull and one pixel more, as a standing player is pressed to the ground by one pixel more than they go; held to the limit of whatever block the bottom row of their body would then lie in, where one gives a limit (standing limit), as sand's surface lets one who stands on it sink only a little at a time. An upward pull is as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `pull` | number | What the block gave them to go down by, upward when less than nothing. |

**Gives** number: how far down.

#### `take_ongoing_damage(self)`

Takes this update's ongoing damage: what the room does where the player is, and what blocks they touch do, less whatever their equipment cancels. Parts of a point carry over to later updates. The room's liquid harms them by where their feet are: while the lowest row of their body is under its surface. A block that hurts whoever is in it hurts by where they stood as the update began; a solid one, by having stopped a move of theirs on it. The hit of one they stood in has already landed (take hit of blocks stood in); one that stopped a move lands its hit here.

#### `take_hit_of_blocks_stood_in(self)`

Lands the hit of the blocks the player stands in as the update begins, the hardest of them, before they attack, the enemies act or they move: the blocks the player is in are looked at with their input, and a spike's air there makes them unhittable at once, so what touches them later in the update finds them so. Its knockback is taken as any hurt's is, once they have moved.

#### `harms(self, block)`

Whether a block hurts the player who touches it: it is one that hurts, the player's equipment does not cancel what blocks do, and it does not spare a body that is an attack while theirs is one.

| Given | Written as | What it is |
| --- | --- | --- |
| `block` | something of the game's own, to keep and to give back | A block the player stands in or has met. |

**Gives** boolean: whether it does.

#### `hurts(self, type)`

Whether a block of `type` hurts the player now: it is one that hurts, under a rule of the game that holds where it names one, and the player's equipment does not cancel what blocks do.

| Given | Written as | What it is |
| --- | --- | --- |
| `type` | something of the game's own, to keep and to give back | The block's type. |

**Gives** boolean: whether it does.

#### `take_hit_of_blocks_fitted_against(self, met_before)`

Lands the hit of the blocks a form's fitting was stopped by, those met since there were `met_before`: a block that hits whoever meets it, as a spike does, hits a body fitted against it as it hits one whose move it stopped. It lands as the fitting is done and not with the update's moves: of a state entered as an update ends, the knockback it asks for waits for the player's next move, since a form is fitted only once a knockback has been looked for. What such a block does a little every update is taken with the next ongoing damage.

| Given | Written as | What it is |
| --- | --- | --- |
| `met_before` | whole number | How many tiles the body had met before the fitting; those after are the fitting's, and are taken off the list. |

#### `ongoing_points_taken(self, hundredths)`

How many whole points this update's ongoing damage takes, of the hundredths of a point that reached the player. The game says: what it keeps of a part of a point, what its equipment lessens, and when a point is taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `hundredths` | whole number | What reached the player on this update, in hundredths of a point. |

**Gives** whole number: how many whole points.

#### `liquid_damage_added(self, gathered, hundredths)`

What the room's liquid adds to this update's ongoing damage, in hundredths of a point: it does `hundredths`, and the update has gathered `gathered` before it. The game says.

| Given | Written as | What it is |
| --- | --- | --- |
| `gathered` | whole number | What the update has gathered before it, in hundredths of a point. |
| `hundredths` | whole number | What the liquid does, in hundredths of a point. |

**Gives** whole number: what it adds, in hundredths of a point.

#### `on_room_damage(self, source)`

Called on each update for each thing of the room itself that does the player ongoing damage, its heat or its liquid, in the order the room names them. The engine's player does nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | What does the damage, by the name it is cancelled by. |

#### `is_cancelled(self, source)`

Whether switched-on equipment cancels ongoing damage from a source.

| Given | Written as | What it is |
| --- | --- | --- |
| `source` | text | The source, by its name, as a liquid's or "blocks"; one the values say nothing of is never cancelled. |

**Gives** boolean: whether it does.

#### `lit(self)`

The pixels the light the player carries reaches, about their place (light); null while they carry none, or have not the ability it needs.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `data_file(self)`

The data file the player's values are read from (values).

**Gives** text.

#### `values(self)`

The values the player's data file gives them, of the class their game reads (new values).

**Gives** something of the game's own, to keep and to give back.

#### `new_values(self)`

A set of values of the class the game reads the player's data file as: a game with values of its own makes its own.

**Gives** something of the game's own, to keep and to give back: the values, as the class has them before the file is read.

#### `has_form(self, form)`

Whether the player has a form named `form`.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, as aiming down. |

**Gives** boolean: whether they have it.

#### `mediums(self)`

How the player moves in each medium, as their values give them. One of them is named "air".

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `settling_pictures_after(self, from)`

The pictures of the player's settling after landing on their feet out of `from`, by how many updates each is held: those of their landings. A game whose landings differ by what they end says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the landing ends. |

**Gives** table, a list of whole number: how many updates each picture is held, in order; none for no settling.

#### `landed(self, from)`

Lands the player on their feet out of `from`, the state they came down in, and stands them settling for as long as a landing out of it takes (settling pictures after). Where the player holds still landing out of it (landing holds still), they hold still on the first update they settle, their dash kept; their own speed across is brought to rest as any landing brings it, and they land aiming as the stance they held in the air as the update began (aim held in air), as Redux's landing poses come of it; otherwise they land aiming as this update's input has them.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the landing ends. |

**Gives** standing_state: the state to go on into, which the player has yet to enter.

#### `keeps_speed_landing(self, from)`

Whether a landing with speed across out of `from` keeps that speed, running on at it in place of landing and standing (fall and land). None does, unless the game says so.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state of the air the landing ends. |

**Gives** boolean: whether the speed is kept.

#### `turns_falling_with_down_held(self)`

Whether the way behind held with down turns the player in every stance of a fall, those that read up and down before the way behind among them (passes over behind).

**Gives** boolean.

#### `holds_aim_read_before_behind_falling(self)`

Whether the player holds an aim that a fall with the arm held out level, or aiming straight down, reads before the way behind, as it reads up (passes over behind).

**Gives** boolean.

#### `turn_is_kept_by_the_way_held(self)`

Whether the new way held keeps a standing turn going, the player reversing (asked); where it does not, they are steered from the turn's second update.

**Gives** boolean.

#### `turn_pictures_for(self, turn)`

How many updates each picture of `turn` is held: the player's turn pictures (turn pictures), unless the game's rules of movement in force say otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | player_state | The turning state being entered, on the ground or in the air. |

**Gives** table, a list of whole number: how many updates each picture is held, in order.

#### `decides(self, decision)`

The answer to `decision` as things stand in the player's room (decision answers).

| Given | Written as | What it is |
| --- | --- | --- |
| `decision` | something of the game's own, to keep and to give back | The question, one of player decisions or of the game's own. |

**Gives** boolean: the answer.

#### `may_crawl(self)`

Whether the player may take the low form now.

**Gives** boolean.

#### `may_jump_while_crawling(self)`

Whether the player may jump while in the low form now.

**Gives** boolean.

#### `jumps_are_boosted(self)`

Whether the player's jumps start with their boosted speeds now.

**Gives** boolean.

#### `crouch(self)`

The state that crouches the player down: the crouch, by way of the change into it where that takes time.

**Gives** player_state: the state.

#### `stand_up(self)`

The state that stands the player up from a crouch.

**Gives** player_state: the state.

#### `take_low_form(self)`

The state that puts the player into the low form.

**Gives** player_state: the state.

#### `leave_low_form(self)`

The state that brings the player out of the low form, into a crouch.

**Gives** player_state: the state.

#### `picture_hold(self, as_change_begins, in_form?)`

How many updates longer each picture of the player's timed changes is held where they are now: as many as the medium they are in holds them (picture hold), and in a medium that holds them no longer, as out of any liquid, as many as whatever clings to the player halves their speed (speed halvings). A change asks as each of its pictures begins (picture count), and says whether the picture begins the change: a game whose rule differs between the two says so here. A change of posture asks for its first picture by the medium at the lowest row of the form it takes, once that form has been fitted (medium below), as the game sizes the change by the pose it takes. The medium is the one their feet are in as the picture is asked for, after whatever they have moved this update, and not the one their move of the update went by (medium): the cartridge times its pictures after the move ($90:E73B, after $90:E94B), so a picture begun on the update the feet cross a liquid's surface is held by the side they have come to.

| Given | Written as | What it is |
| --- | --- | --- |
| `as_change_begins` | boolean | Whether the picture asked for is the first of a change the player now begins. |
| `in_form` | text; may be left out | The form the change begun takes, for the first picture of a change of posture; null otherwise. |

**Gives** whole number: how many updates longer; 0 for no longer.

#### `medium_below(self, form)`

The medium at the lowest row of a body in `form` about the player's middle where it now is: what a launch in that form is reckoned by, and a change into it once the form has been fitted.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form's name, which need not be the one the player is in. |

**Gives** something of the game's own, to keep and to give back: the medium.

#### `changing(self, form, then, pictures, falls_in_air, attacks)`

A posture's state, by way of the change into it where that takes time: where the game gives it pictures.

| Given | Written as | What it is |
| --- | --- | --- |
| `form` | text | The form the change takes. |
| `then` | player_state | The posture's own state. |
| `pictures` | table, a list of whole number | How many updates each picture of the change is held; none for a posture taken at once. |
| `falls_in_air` | boolean | Whether a change made in the air goes on rising and falling. |
| `attacks` | boolean | Whether the player can attack through the change. |

**Gives** player_state: the change into the posture, or the posture's own state where it takes no time.

#### `has_what_it_needs(self, ability)`

Whether the player has the ability a mechanic needs; one that needs none is always had.

| Given | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability, by its name; empty for a mechanic that needs none. |

**Gives** boolean: whether they have it.

#### `readings(self)`

How the game reads the player's speed, once they have entered a room.

**Gives** something of the game's own, to keep and to give back.

#### `position(self)`

Where the player is, exactly.

**Gives** x: number, y: number.

#### `velocity(self)`

The player's speed, apart from any dash: across, less than nothing leftward; down, less than nothing upward. Setting it changes the speed and nothing else: their course up or down is as it was. What gives the player a speed up or down of its own gives it with its course (be given speed).

**Gives** x: number, y: number.

#### `be_given_speed(self, speed_x, speed_y)`

Gives the player `speed` outright, as what throws them about or takes hold of them does, and settles their course up or down by it. An upward speed is a rise. A speed up or down left as it was keeps the course it had: a rise that gravity has brought to rest, or past it, is still a rise until the state the player is in turns it into a fall. Any other ends a rise or a drift, and leaves a fall a fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_x` | number | Their speed across and down, in pixels an update. Across. |
| `speed_y` | number | Their speed across and down, in pixels an update. Down. |

#### `is_rising(self)`

Whether the player is on the way up. Gravity slowing a rise to rest, or past it, does not end it: the state the player is in does, at the top (turn at top), and so does anything that stops them.

**Gives** boolean.

#### `course(self)`

The player's course up or down: at rest, rising, adrift or falling. It is one thing at a time, and is kept apart from the speed.

**Gives** one of "at_rest", "rising", "adrift", "falling", "rising_out_of_a_fall".

#### `end_fall(self)`

Ends a fall, whatever else the player's course is: a rise goes on as a rise.

#### `is_adrift(self)`

Whether the player is adrift: left in the air neither rising nor falling, by something that put them there without starting a fall. Gravity draws an adrift player down as it wears a rise away, with no fastest fall, and there is no top for a state to turn into a fall: they are adrift until they land, or until something gives them a rise, a fall or a speed up or down of its own.

**Gives** boolean.

#### `is_falling(self)`

Whether the player is on the way down, at rest too: from a fall from rest (fall from rest) until they land, are pressed onto the ground, drift or rise. Being on the way down is kept apart from the speed: one falling from rest is pulled by sand as one who moves, and is not held at its surface as one who stands still.

**Gives** boolean.

#### `drift(self)`

Leaves the player adrift, at rest up and down.

#### `is_past_top(self)`

Whether gravity has slowed the player's rise past rest, so that it is due to become a fall.

**Gives** boolean.

#### `rise(self, speed)`

Starts the player rising at `speed`.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed upward, in pixels an update. |

#### `head_down(self)`

Turns the player's way up or down to down, the size of their speed kept: a rise becomes a fall as fast.

#### `stop_up_and_down(self)`

Stops the player's speed up and down and leaves them heading as they were: a rise stopped so, by sand, is still a rise.

#### `fall_from_rest(self)`

Puts the player at rest up and down, about to fall.

#### `landing_speed(self)`

The speed the player came down onto their feet at on this update, as gravity left it; none when they did not, or came down in some other way.

**Gives** number.

#### `moves_up_or_down_at_least(self, whole)`

Whether the player's speed up or down reads as at least `whole` whole pixels an update, as the game reads speeds on the course they are on (reaches whole). What asks how fast they rise or fall asks this.

| Given | Written as | What it is |
| --- | --- | --- |
| `whole` | whole number | The whole pixels an update it must read as. |

**Gives** boolean: whether it does.

#### `landed_at_least(self, whole)`

Whether the speed the player came down at this update reads as at least `whole` whole pixels an update, read the same way, on the course they came down on.

| Given | Written as | What it is |
| --- | --- | --- |
| `whole` | whole number | The whole pixels an update it must read as. |

**Gives** boolean: whether it does.

#### `land(self, speed, keeps_speed_across)`

Lands the player on their feet at `speed`: they are at rest up and down and across, steered, and a jump already held may count as pressed afresh on the next update. A dash is left as it is. The rest across is the landing's own: where something interrupts the player on the same update, and they are put in its state and not the landing's, it is not taken (leave landing untaken). With `keeps_speed_across` the speed across is kept, the landing bringing only the fall to rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed they came down at, downward, in pixels an update. |
| `keeps_speed_across` | boolean | Whether they run on at the speed they have across. |

#### `come_to_rest_landed(self)`

Brings the player's own speed across to rest as a landing does, and notes what it was: the rest is the landing's own, and is not taken where something interrupts the player on the same update (leave landing untaken). A state that lands the player in a way of its own, as the low form does, comes to rest by this.

#### `leave_landing_untaken(self)`

Leaves this update's landing untaken, an interruption having taken the player in its place: their speed across and their steering are as their move left them, for the interruption's state to make of what it will.

#### `leave_landings_jump_untaken(self)`

Leaves the chance of a jump that this update's landing gave untaken, something outranking the landing: a jump held through it does not count as pressed afresh, and how long it has been held goes on counting, as the landing's pictures, which alone look for one, never begin.

#### `turn_at_top(self)`

Turns a rise that gravity has slowed past rest into a fall from rest. Returns whether it did.

**Gives** boolean: whether it did.

#### `steering(self)`

How the player's own speed across stands to the way they face.

**Gives** one of "steered", "unsteered", "reversing".

#### `travel(self)`

The way a steered speed carries the player: the way they face, or against it while they are reversing.

**Gives** one of "left", "right".

#### `view_facing(self)`

The way the view leads: the way the player faces, unless they are being carried the other way, by a hit's throw for as long as it has time to run (whatever state they are thrown in, and not on the update after it, when a knockback sets them down) or by the speed a turn has not yet spent. A game with other ways of going backward says so here.

**Gives** one of "left", "right".

#### `dash_speed(self)`

The speed a dash is adding across, in the way the player is going.

**Gives** number.

#### `has_momentum(self)`

Whether the player has built momentum by dashing, which keeps their dash speed until it is lost.

**Gives** boolean.

#### `facing(self)`

The way the player faces.

**Gives** one of "left", "right".

#### `action_ahead(self)`

The action that asks to go the way the player faces: right or left.

**Gives** something of the game's own, to keep and to give back.

#### `action_behind(self)`

The action that asks to go the way behind the player: left or right.

**Gives** something of the game's own, to keep and to give back.

#### `aim(self)`

Where the player's weapon points.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `aim_as_update_began(self)`

The aim the player held as this update began, before its input asked for another: what reads the pose they moved in on this update reads this, as a block that their movement reaches does: their input's change of it comes after the move.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `form(self)`

The form the player's body is in, by name.

**Gives** text.

#### `half_height(self)`

How far the body reaches above and below its middle right now, in pixels.

**Gives** whole number.

#### `inventory(self)`

What the player carries.

**Gives** something of the game's own, to keep and to give back.

#### `weapons(self)`

The player's weapons.

**Gives** something of the game's own, to keep and to give back.

#### `make_shot_pools(self)`

What counts the shots out of each pool the player's weapons share: plainly a count (shot pools). A game whose count goes another way gives its own. Asked once, as the weapons are first wanted.

**Gives** something of the game's own, to keep and to give back: the count.

#### `body_powers(self)`

The player's body powers.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `room(self)`

The room the player is in.

**Gives** room.

#### `configuration(self)`

What the settings a player reads are read from (configuration attribute): the configuration of the game they are in.

**Gives** something of the game's own, to keep and to give back.

#### `flashing(self)`

FLASHING: what is drawn on some updates and not on others, as the player after a hit, is drawn so. Off, it is drawn on them all. Only what is seen changes.

**Gives** boolean.

#### `input(self)`

The input of the update being played.

**Gives** something of the game's own, to keep and to give back.

#### `input_before(self)`

The input of the update before this one on which the player was to be seen in play: an update of their room's, whether or not they were played in it, or one of whatever shows them between rooms and says so (see input): on one they were played in, the input as they were played with it, and otherwise as it was given. What takes a press made an update too soon reads it here.

**Gives** something of the game's own, to keep and to give back.

#### `is_shot_held(self, input)`

Whether `input` holds a shot of any kind. Plainly the attack; a game with more than one intent that fires says which.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player is told on an update. |

**Gives** boolean: whether one is held.

#### `is_shot_pressed(self, input)`

Whether a shot of any kind was pressed afresh in `input`.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player is told on an update. |

**Gives** boolean: whether one was pressed.

#### `is_shot_kept(self, input)`

Whether a shot pressed on the update before, too soon for it, is asked for on this one. Plainly as input before has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player is told on this update. |

**Gives** boolean: whether one is.

#### `see_input(self, input)`

Takes `input` as the input of an update the player was to be seen in play on, once whatever of that update reads the one before has read it. The room does this on each of its updates; a mode that shows the player without playing them does on each of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | The input as it was given; one the player was played with is kept as it was played. |

#### `state(self)`

What the player is doing.

**Gives** player_state.

#### `covered(self)`

The state the one the player is in covers, kept beneath it as it was (cover with); null when it covers none.

**Gives** player_state or nil.

#### `is_dying(self)`

Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death.

**Gives** boolean.

#### `is_held(self)`

Whether something holds the player as they were (held state).

**Gives** boolean.

#### `state_played(self)`

The state the player plays: the one they were held in while something holds them, their own otherwise.

**Gives** player_state.

#### `is_using_station(self)`

Whether a station has hold of the player (using station state).

**Gives** boolean.

#### `is_invincible(self)`

Whether the player cannot be hurt just now, having just been hurt.

**Gives** boolean.

#### `body(self)`

The collider the player moves through terrain with.

**Gives** text, the name of the part.

#### `hurtbox(self)`

The collider the player is hit on.

**Gives** text, the name of the part.

#### `body_rect(self)`

The pixels the player's body covers, in the room.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `feet(self)`

The middle of the player's feet: the lowest row of their body.

**Gives** x: number, y: number.

#### `head(self)`

The middle of the top of the player's body.

**Gives** x: number, y: number.

#### `intent(self)`

Which way the player is steering: -1 left, 1 right, 0 neither. Left and right held together are no direction of their own: they are read as neither, or, where the game reads them as one way (both across read as one way), as the state the player is in reads them (reads both across), one way, the other, or neither. The way behind the player held by itself steers them that way unless the state they are in passes over it (passes over behind).

**Gives** whole number.

#### `face_asked(self)`

Which way the player asks to face without moving: -1 left, 1 right, 0 neither. It is asked by face left or face right held alone, with no way across held; both held ask neither.

**Gives** whole number.

#### `asks_to_face_behind(self)`

Whether the player asks to face the way behind them without moving (face asked).

**Gives** boolean.

#### `body_moves(self)`

How the player's body meets terrain: stopped by terrain and solids, held up by sloped ground under its middle column where the slope's tile says it holds things so, and climbing such ground as steeply as the player can, on the ground and in the air alike. Every move and test of the player's body uses it. The game's definition may say more of how its player's body is moved (body moves).

**Gives** something of the game's own, to keep and to give back.

#### `move_body_across(self, distance, options, tried_as?, still_toward?, clears_way, felt_toward?)`

Moves the player's body across through the room's mover. Every move of the player's body is made by this or by move body down, or tried by try body across or try body down, whoever moves it, so that what the move reached is known (reaches).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, leftward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids, as body moves. |
| `tried_as` | number; may be left out | The distance the move is tried as, where slopes let it go less far than it is tried; null for the same. |
| `still_toward` | one of "left", "right"; may be left out | The way a move of no distance feels for solids; null for one that feels for none. |
| `clears_way` | boolean | Whether an active body power first clears the way, as every move of the player's own across does. |
| `felt_toward` | one of "left", "right"; may be left out | The way solids are felt for, where that is not the move's own; null for the move's own. |

**Gives** boolean, whether it was stopped: how the move went.

#### `move_body_down(self, distance, options)`

Moves the player's body down through the room's mover, upward when the distance is negative (move body across).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, upward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids, as body moves. |

**Gives** boolean, whether it was stopped: how the move went.

#### `stays_in_state_this_update(self)`

Whether something of the game's keeps the player in the state they are in on this update, whatever their movement met or their input asked: only the state's own end still takes them out of it. Asked once they have moved.

**Gives** boolean.

#### `view_follows_slowly(self)`

How the view follows the player slowly on this update, when it does: as the state they are in says (view follows slowly), and as a game's player says beside it, for something of theirs that moves them whatever their state.

**Gives** something of the game's own, to keep and to give back or nil.

#### `try_body_across(self, distance, options, clears_way)`

Tries a move of the player's body across without making it; what it reached counts as a made move's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the move would go, leftward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids. |
| `clears_way` | boolean | Whether an active body power first clears the way, as a move of the player's own across does: what it breaks is broken, and stops the try no more. |

**Gives** tried: boolean, whether it was stopped, left_at_x: number, left_at_y: number: how the move would have gone, and where it would have left the player.

#### `is_stopped_outright_across(self, distance)`

Whether the stretch a move across by `distance` would carry the player's leading edge through holds a block that stops outright the bearer of a body power they have active (stops body powers).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The move, leftward when less than nothing; one of nothing reaches no block. |

**Gives** boolean: whether it does.

#### `try_body_down(self, distance, options, shaped_as_left?, shaped_as_top?, shaped_as_width?, shaped_as_height?, still_up)`

Tries a move of the player's body down without making it; what it reached counts as a made move's does.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the move would go, upward when less than nothing. |
| `options` | something of the game's own, to keep and to give back | How the body meets terrain and solids. |
| `shaped_as_left` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `shaped_as_top` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `shaped_as_width` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `shaped_as_height` | whole number; may be left out | The rectangle the body is taken to have for the try, about the player's place; null for its own. |
| `still_up` | boolean | Whether a try of no distance is tried upward; otherwise downward. |

**Gives** tried: boolean, whether it was stopped, left_at_x: number, left_at_y: number: how the move would have gone, and where it would have left the player.

#### `meet_blocks_at(self, point_x, point_y)`

Says that the player's body met whatever block lies at `point` on this update: for a state that moves the body a way of its own, not through the room's mover, and feels for blocks point by point as a swing on a line does. A block there that acts on contact acts as one that stopped a move of the body does.

| Given | Written as | What it is |
| --- | --- | --- |
| `point_x` | number | The point, in the room, by its whole pixel. Across. |
| `point_y` | number | The point, in the room, by its whole pixel. Down. |

#### `noted(self, result)`

Notes what a move of the body reached, and the tile that stopped it. A move reaching a block that stops speed up and down (stops vertical speed), made or only tried and whichever way it went, stops the player's speed up and down there and then, at each such block it reaches, and leaves them heading as they were: a move across made before the move down leaves that one only the pull of the blocks. It stops the update's gravity with it (fall), so that a speed stopped before the move down is still at rest after it.

| Given | Written as | What it is |
| --- | --- | --- |
| `result` | boolean, whether it was stopped | What the mover reported of the move. |

**Gives** boolean, whether it was stopped: the same report.

#### `blocks_stood_in(self)`

The blocks the player is in, for what a block does to whoever is in it: those down the middle column of their body at their feet, their middle and their head, whichever of the three the game counts for a body lying as theirs does (i body readings). A block beside that column, or one the body only lies against, is not one they are in; nor is a solid block, whatever of the body lies in it: only a block that is not solid acts on who is in it, and a solid one, a spike's included, acts on whoever meets it of the room's object places for one turn at each of the three it is found at, and is not one they are in there when none is free.

**Gives** table, a list of something of the game's own, to keep and to give back: the blocks, each once.

#### `blocks_met(self)`

The blocks the player's body met on this update: of each move stopped by terrain, the first tile its leading edge was stopped by, and what a state said it met. A solid block that acts on contact, as a spike does, acts on a player who met it so, and on no one who only lies against it.

**Gives** table, a list of something of the game's own, to keep and to give back: the blocks, each once.

#### `reaches(self, area_left, area_top, area_width, area_height)`

Whether the player reaches into `area`: their body lies in it, or a move of their body on this update was tried into it, though something beside it stopped them short of it. What is taken by being touched is touched so: a thing standing on a block is touched by a player who runs against that block.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | What may be touched, in room pixels. |
| `area_top` | whole number | What may be touched, in room pixels. |
| `area_width` | whole number | What may be touched, in room pixels. |
| `area_height` | whole number | What may be touched, in room pixels. |

**Gives** boolean: whether they do.

#### `moves_reached(self, area_left, area_top, area_width, area_height)`

Whether a move of the player's body on this update, made or only tried, was tried into `area`: whether the body's leading edge, where the move was tried, lay in it before anything stopped the move. A body that only lies in the area, having moved no edge into it on this update, has not.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | The area, in room pixels. |
| `area_top` | whole number | The area, in room pixels. |
| `area_width` | whole number | The area, in room pixels. |
| `area_height` | whole number | The area, in room pixels. |

**Gives** boolean: whether one was.

#### `is_on_ground(self)`

Whether the player stands on terrain or a solid.

**Gives** boolean.

#### `is_on_ground_in_form(self)`

Whether the player stands on terrain or a solid by the shape of the form they are in, where they are: for a form just taken, whose shape the body has only from their next update on, and whose fitting has already put them where it stands.

**Gives** boolean.

#### `is_held_up_where_they_stand(self)`

Whether the player's feet are in something that holds them up without being solid, as the surface of quicksand does. A fall asks this once it has moved: with the feet left in such a thing it has landed.

**Gives** boolean.

#### `stands_in_block_that_holds_up(self)`

Whether the player's feet are in a block that pulls down and yet holds up what stands in it, as quicksand does.

**Gives** boolean: whether they are.

#### `acts_now(self, block)`

Whether `block` acts on the player on this update: one that acts by a room object (acts by room object) does not while every one of the room's object places is held and it took none for them as the update began (blocks stood in): with no place free, there is no object to act.

| Given | Written as | What it is |
| --- | --- | --- |
| `block` | something of the game's own, to keep and to give back | A block the player is in, meets or stands on. |

**Gives** boolean: whether it does.

#### `feet_rect(self)`

The bottom row of the player's body.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `medium(self)`

The medium the player is moving in: the liquid their feet are in, when it hinders them and they have a medium of its name, and otherwise air. It is settled as it is first asked in an update, by the feet of the form they then have, and again whenever their form changes within the update.

**Gives** something of the game's own, to keep and to give back.

#### `apply_amount_rules(self)`

Applies the rules by which the player's amounts drain and fill (amount rules), each once, in the order written: as their movement of the update is settled, before the room's ongoing damage is taken, and not on an update their state holds the room still.

#### `came_down_at(self, speed)`

The speed the player last came down onto ground at, for a landing that is not on their feet. A state that brings the player down some other way than land says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed downward, in pixels an update. |

#### `moves(self, state)`

The move values of the state named `state`, in the medium the player is in: those that stand while they can do something, where the medium has any for it (moves with).

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | text | The name of the move values, as running moves. |

**Gives** something of the game's own, to keep and to give back: the values.

#### `ground_falls_toward(self)`

The way the ground under the player's feet falls: 1 where it falls away to the right, -1 where it falls away to the left, and 0 on level ground, in the air, and where no sloped ground lies under them. It is told by the ground under the two edges of their body, as far above and below their feet as a body of their width climbs.

**Gives** whole number: the way it falls.

#### `ground_row_near(self, x, row, reach)`

The highest row of solid ground in the column `x` within `reach` rows of `row` that has clear air above it; null for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The column, in the room's pixels. |
| `row` | whole number | The row the feet rest above. |
| `reach` | whole number | How many rows above and below it are looked at. |

**Gives** whole number or nil: the row; null for none.

#### `free_heading(self)`

The heading a weapon's shot leaves along, for a player who aims by any angle; none, as a plain player gives, for one who aims the eight ways of aim direction. A shot fired along it goes at its weapon's own straight speed, with none of the player's movement added (shot velocity), so that it goes where it was aimed.

**Gives** something of the game's own, to keep and to give back or nil.

#### `aim_direction(self)`

Which way a shot leaves: one step across and one step down, each -1, 0 or 1.

**Gives** across: whole number, down: whole number.

#### `muzzles(self)`

Where the player's shots leave them, by stance, facing and aim, as their values give it (muzzles); none before their values are read.

**Gives** something of the game's own, to keep and to give back.

#### `muzzle_point(self)`

Where a shot starts: at the place the player's values give for how they stand (running, or "standing" for all else), face and aim, and with none given at the edge of the body (muzzle at bodys edge).

**Gives** x: number, y: number.

#### `muzzle_at_bodys_edge(self)`

Where a shot starts with no place given for it: at the edge of the body it leaves from, a third of the way down it.

**Gives** x: number, y: number.

#### `enter_room(self, room)`

The player has come into a room: their values are read the first time, and their weapons are reset with the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room. |

#### `read_data_file(self, content)`

Reads the player's values from their data file in `content`, and what they keep of them, noting what was laid over the assets as they were read (layings).

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The room's content, the mods played with laid over it. |

#### `timelines(self)`

The timelines the player is shown by, by name (player visual); none before their values are read.

**Gives** something of the game's own, to keep and to give back.

#### `read_values(self, content)`

Takes from the player's values, once they are read, what they keep of them in forms of their own. A game that keeps more of its own values takes them here too, after its base.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The room's content, which the files the values name are read from. |

#### `on_ready(self)`

Called once, the first time the player enters a room, after their values are loaded.

#### `on_entered_room(self, room)`

Called each time the player enters a room, the first time after on ready.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room entered, before the player is put where they arrive in it (arrive). |

#### `announces_item_later(self, item, announced)`

Whether `item`, just taken, is announced (`announced`, with its type's message) only once the player is done taking it, the player then announcing it: its pickup ends at once, and what the player does on taking it plays out before its sound and message. No by default: the item is announced as it is taken, and its pickup ends once its message has been shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `item` | item | The item taken. |
| `announced` | something of the game's own, to keep and to give back | How it is announced. |

**Gives** boolean: whether the player announces it themselves, later.

#### `collect_equipment(self, equipment)`

Takes the equipment an item grants as it is taken. Plainly it is the player's at once; a game whose equipment becomes its player's later holds it back here.

| Given | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment's name. |

#### `on_item_collected(self, item?)`

Called as an item becomes the player's: what it grants is theirs, and its message, if it has one, has yet to be shown. `item` is the item taken, still showing; none where nothing in the room was taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `item` | item; may be left out | The item taken; null where nothing in the room was. |

#### `on_item_pickup_ended(self)`

Called as an item's pickup ends: its message has been shown, and the update it was collected on goes on.

#### `resume_sounds_after_silence(self)`

Asks again for the sounds of what the player is doing, after something cut off every sound: called as play resumes once the messages that cut them off have handed back, and by a game's own screens that cut them off.

#### `is_seen_doing(self, doing)`

Whether the player is doing what `doing` names, by one of the game's names for what a look may ask they are doing, as running: for a look alone, which nothing of play asks.

| Given | Written as | What it is |
| --- | --- | --- |
| `doing` | text | The name asked about. |

**Gives** boolean: whether they are.

#### `charge_shown(self)`

The visual that shows the charge the player's weapon gathers, at its muzzle, the one in front of those that do; none while no charge shows: for a look alone, which nothing of play asks.

**Gives** something of the game's own, to keep and to give back or nil.

#### `visuals(self)`

The visuals of the player's body and of the weapon's charge, in the order they are drawn, those hidden now among them: what a mod's look is handed the pictures of. None for a player that does not say which are theirs.

**Gives** something of the game's own, to keep and to give back.

#### `arrive(self, place_x, place_y, velocity_x, velocity_y, facing)`

Puts the player where they arrive in a room, with the speed and facing they arrive with.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The middle of their body, in the room. Across. |
| `place_y` | number | The middle of their body, in the room. Down. |
| `velocity_x` | number | Their speed across and down, in pixels an update. Across. |
| `velocity_y` | number | Their speed across and down, in pixels an update. Down. |
| `facing` | one of "left", "right" | The way they face. |

#### `begin_unplayed_update(self)`

Begins an update the player does not play, as one a room's sequence holds them through: what their body reaches and meets is counted afresh, as on any update, for whatever moves them on it.

#### `on_update_begun(self)`

An update of the player's has begun with what they are told in it (input), before anything else of it is played. Plainly nothing.

#### `count_moves_afresh(self)`

Starts the update's count of what the player's body has reached and met: nothing yet.

#### `begin_update(self, input)`

Plays the first part of an update, which comes before the room's enemies act: weapons fire from the state, the place and the aim the last update left the player in, and then the input is asked what it wants of that state.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player wants on this update, as the game settled it for play. |

#### `move_from_outside(self, offset_x, offset_y, at_once)`

Moves the player by `offset` at the word of something outside them, as an enemy that carries or pushes them does. While their own move of this update is still to come the offset is given to it ( block move): they are not moved now, and what comes between, the enemies that take their turns later among them, meets them where they were. At any other time, with them not being played or already moved, they are moved at once, as far as `at_once` lets them go. Given to the move to come, each way it gives takes the place of what was given that way before, a block's carry or another's push: the player has one such move each way, which the last to set it decides.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset_x` | number | How far across and down; a part that is nothing gives nothing that way. Across. |
| `offset_y` | number | How far across and down; a part that is nothing gives nothing that way. Down. |
| `at_once` | something of the game's own, to keep and to give back | What stops them when they are moved at once; not used when it is given to the move to come. |

#### `attacks_now(self)`

Whether this update's attack is played: whether the state the player is in can attack, unless the game's player says otherwise, as one does that still owes a shot from the state it has just left.

**Gives** boolean.

#### `holds_own_movement(self)`

Whether the game holds the player's own movement still on this update: their state answers their input, its changes of state and form among it, but its own movement, and another's in its place, does not run, and they stay where they are with the speeds they have, the state's own time going on as under a throw (while moved in its place). A throw still carries them: what is held still is only their ordinary movement and not a knockback's. None of the engine's own: a game's player says so, as one may who holds time still about their own control.

**Gives** boolean.

#### `finish_update(self)`

Plays the rest of an update, which comes after the room's enemies have acted: the player moves as the state they are in, settles, and whatever change is due takes effect; then active body powers hit what the body touches.

#### `moved_as(self)`

The state the player last moved as: what they were doing through the latest update's movement, whatever they have become since. Nothing before their first.

**Gives** player_state or nil.

#### `moved_with_momentum(self)`

Whether the latest update's movement left the player with momentum, whatever what their input then asked of their state has done to it since: what a game times by that movement reads it, as a run may its stride.

**Gives** boolean.

#### `take_early_move(self, state)`

What the move `state` made in the first part of this update answered (moves before enemies); null when it answered nothing, or made none because the player was put in it since.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state whose turn to move them it now is. |

**Gives** player_state or nil: the answer; null for none.

#### `take_asked(self, state)`

What this update's input asked of `state`, which is about to move the player. A state the player was put into since the input was asked was asked nothing: it carries on.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state the player is in now. |

**Gives** player_state or nil: another state, `state` itself to carry on, or null when the input asked for nothing.

#### `settle_after_moving(self)`

Settles the player where this update's movement left them, before any change of state takes effect: they stand on what is under them, land, are moved by the blocks they are in, splash, and take the room's ongoing damage. A hurt taken here interrupts them on this same update.

#### `speed_across_as_update_began(self)`

The player's speed across as this update began, before the blocks they are in did anything to it: what the input is weighed against where the game decides a pose by the player's momentum before its blocks take it, as the cartridge's input handling comes before the reactions of the blocks Samus is in ($90:E90F, $94:9B60).

**Gives** number.

#### `tried_to_move_across(self)`

Whether a move of the player's own across on this update set out to go anywhere, what carries them included. One of nothing, as a player at rest makes, meets no wall beside them: the cartridge tries no collision for a move of nothing ($94:971E), so what is touched by being run into is not touched by one who stands against it.

**Gives** boolean.

#### `tile_stood_on(self)`

The one tile of the ground that stopped a move down of the player's own on the latest update, in room pixels: the first of those under them that the move, tried where it ends, met, from the side its moves are tried from (tries from right). Null when none did, or it was no single tile. What the player's feet meet so, and not all they stand over, is what asks this.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `on_landed(self)`

Called as the player comes down onto the ground. The engine's player leaves its landing effect at its feet, if its scene names one.

#### `on_movement_settled(self)`

Called as the player's movement of the update is settled, once they have splashed and before the room's ongoing damage and any change of state the movement met: what of the game's player follows from where the movement left them goes then, as lava may end a boosted run before the fall the run met is taken up.

#### `before_state(self)`

Called at the start of each update, before weapons fire and the input is asked.

#### `before_moving(self)`

Called as the second part of each update begins, after the room's enemies have acted and before the player moves.

#### `after_state(self)`

Called at the end of each update, after the player's state, weapons, body powers and ongoing damage.

#### `choose_state(self, current)`

Lets a game's player ask for a state of its own. Called at the start of each update, before the player moves, with the state the player is in; returns the state the input asks for, which is entered once this update's movement is done unless something outranks it, or null to leave the asking to the state itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state the player is in, which is not asked itself where this answers. |

**Gives** player_state or nil: the state asked for; null for none.

#### `entering(self, from, to, unasked)`

Called as the player, having moved with nothing ended, interrupting or met, is about to be in `to`: the state their input asked for, the state they do unasked, or `from` itself when they carry on. A game whose player does something of its own at that moment does it here, and returns the state to be in.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player moved as. |
| `to` | player_state | The state they are about to be in. |
| `unasked` | boolean | Whether this update's input asked for nothing. |

**Gives** player_state: the state to be in.

#### `after_view(self)`

Called once the view has followed the player on an update of play, before the room's sequences play: what a game's player does after the view has seen where they are, it does here. The view follows from where it saw them on its next update, as if a move made here had been made on that one.

#### `step_after_view(self)`

Has the player do what they do once the view has followed them (after view).

#### `entering_from(self, from, to, unasked)`

Tells the game's player that they are about to be in a state, and gives the state to be in.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player moved as. |
| `to` | player_state | The state they are about to be in. |
| `unasked` | boolean | Whether this update's input asked for nothing. |

**Gives** player_state: the state to be in.

#### `leaving(self, from, to)`

Called as the player leaves `from` for `to`, whatever takes them there: what their input asked for, what their movement met, or something that interrupts them. The state has been admitted, and neither has `from` been left nor `to` entered. A game does here what passing between two of its states does to its player however it comes about; what only an asked change does, and whatever names another state, is entering's.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player is still in. |
| `to` | player_state | The state admitted, which they are entered in next. |

#### `admit_and_tell(self, asked)`

Admits a state asked for (admit) and tells the game's player of the change it makes.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | something of the game's own, to keep and to give back | The state the state machine is about to move to. |

**Gives** something of the game's own, to keep and to give back: the state to enter; the one the player is in where they stay.

#### `jump_gathered(self, jump)`

Called as a jump from the ground has gathered itself and is about to rise in the stance it began in. A game whose player does something else at that moment returns the state to be in instead, which takes effect as a state's own end does; null to jump.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump` | jumping_state | The jump, in the stance it began in. |

**Gives** player_state or nil: the state to be in instead; null to jump.

#### `after_gathering(self, jump)`

Tells the game's player that a jump has gathered itself, and gives the state to be in instead, if any.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump` | jumping_state | The jump whose gathering is over. |

**Gives** player_state or nil: the state to be in instead; null to jump.

#### `asked_of(self, state)`

What the player's input asks of `state`: the game's own answer, and failing that the state's. While the input is locked from the state (is input locked from state) the state is not asked: it is kept as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state the player is in. |

**Gives** player_state or nil: the state asked for, the same one to carry on in it, or null where nothing is asked.

#### `is_input_locked_from_state(self)`

Whether what the player's input asks of the state they are in goes unasked: they go on in it as they are, and it still moves them by what is held, for something that locks the player's pose against their input. The lock outlasts what set it, until something lets the input ask again (unlock input to state): a throw that runs out, or a jump buffer armed by a landing or a turn's end that is taken, each of which gives their input back.

**Gives** boolean.

#### `lock_input_from_state(self)`

Locks what the player's input asks of their state (is input locked from state).

#### `unlock_input_to_state(self)`

Lets the player's input ask of their state again.

#### `stops_as_asked(self)`

What the state this update's input asked for holds still from the asking (stops as it is asked): nothing when nothing was asked. The room reads it once the update's first part has been played.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `stops(self)`

What the player holds still in the room: what the state they are in does (stops), and whatever a game's player holds still besides, through whatever state they are in.

**Gives** one of "nothing", "player", "enemies", "player_shots", "objects", "launched", "animations", "colours", "surroundings", "room", "projectiles", "everything".

#### `give_way_as_update_begins(self)`

Lets the state the player is in play its part as an update of play begins (as update begins), and puts the player in the state it gives way to, if it does. Play calls this before it decides anything of the update, and so before the update's first part (begin update). Returns whether the room's opening of this update still waits: a state gave way that holds it as it does (holds opening as it gives way).

**Gives** boolean: whether the room's opening still waits on this update.

#### `interrupt(self, state)`

Interrupts the player with `state` from outside: they are put into it when they have next moved as the state they are in, ahead of whatever that movement met and whatever their input asked for. Asked for before they move on an update, it has waited nothing when it is taken; asked for once they have moved, it waits for their movement on the next and has waited an update by then.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state to be put in, which takes the place of any other waiting. |

#### `withdraw_interruption(self, state)`

Withdraws `state` if it is still waiting to interrupt the player (interrupt): for whoever asked for it, when what the player does before it is taken undoes the asking. Anything else waiting stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The very state that was given to interrupt, not one like it. |

#### `take_interruption(self, from, asked?)`

Takes the state waiting to interrupt the player, who has just moved as `from`, leaving none waiting. Null when none was, when `from` holds it off for another update, when it interrupts no longer (still interrupts): it has waited too long, or gives way to what this update's input asked of `from`, `asked`; or when it waits out what they are doing (waits out), which leaves it waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | The state the player has just moved as. |
| `asked` | player_state; may be left out | What the input asked of it: another state, itself, or null for nothing. |

**Gives** player_state or nil: the state that interrupts; null for none.

#### `wait_to_attack(self)`

Passes an update in a state the player cannot attack in: the wait between their shots counts down all the same. A game with states in which it stands still says so here.

#### `attack(self, input)`

Uses the player's weapons for one update. A game whose player attacks in ways of its own does so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player wants on this update. |

#### `change_state(self, state)`

Puts the player into `state` now. Whatever was waiting to interrupt them is dropped, and a throw carrying them, or anything else moving them in their state's place, is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | The state asked for; the form it is entered in is still fitted, so the player may end in another. |

#### `hold(self)`

Takes hold of the player: they stay where they are put until released.

#### `conditions(self)`

The conditions the player is in: what is done to them that lasts a while and takes something from them.

**Gives** something of the game's own, to keep and to give back.

#### `take_conditions_of(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Puts the player in the conditions their values give for the kinds `hit` carries, as it hurts them.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

#### `use_station(self, facing_out, over_what_they_do)`

Holds the player at a station until released.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_out` | boolean | Whether the player turns to face out of the screen while held. |
| `over_what_they_do` | boolean | Whether the hold is laid over what they were doing, which is kept beneath it and goes on as they are let go (cover with); otherwise letting go puts them in the state at rest. |

#### `turn_to_face_out(self)`

Turns the player to face out of the screen where they stand, as a station they stand in turns them: into the game's own body for it, with what that turn does to their place. Let go so, they are at rest as the game has one facing out (state at rest).

#### `release(self)`

Gives the player back control after being held or at a station: in what they were doing, where the hold kept it (hold as they are), and otherwise in the state at rest.

#### `state_at_rest(self)`

The state the player is in when nothing else has hold of them: on the ground or in the air, upright or in the form they are already in.

**Gives** player_state: the state.

#### `steer(self, moves, heading?)`

Changes the player's own speed across for one update on the ground by `moves`. Steered, the speed gains, and the top speed replaces a speed that reads as past it. Unsteered or reversing, it slows, and a speed slowed past rest is at rest and steered again; one slowed exactly to rest keeps its condition for one update more. The speed then carries the player the way they travel.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |
| `heading` | one of "left", "right"; may be left out | The way the player is headed when that is not the way they face, as walking backwards. |

#### `steered_over_slopes(self, speed, moves, way)`

A speed after one update on the ground by move values that a slope changes (changes on slopes). Steered, it gains up to the top speed, and one already past it loses the slowing each update until it is there; unsteered or reversing it slows. Then, moving, it gains the slope's share where the player travels down sloped ground, up to the most a slope gives, and loses it where they travel up. A player at rest is not set moving by a slope.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |
| `way` | one of "left", "right" | The way the speed carries them. |

**Gives** number: the speed's size.

#### `way_carried(self, heading?)`

The way the player's own speed across carries them.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | one of "left", "right"; may be left out | The way the player is headed, reversed while they reverse; null for the way they travel. |

**Gives** one of "left", "right": the way.

#### `steer_in_air(self, moves)`

Changes the player's own speed across for one update in the air by `moves`. Only a reversal slows there: steered or unsteered, the speed gains. Returns whether the top speed replaced it.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |

**Gives** boolean: whether it did.

#### `gained(self, speed, moves)`

A speed after one update's gain, the top speed in its place when it reads as past it.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `moves` | something of the game's own, to keep and to give back | What gives the gain and the top speed. |

**Gives** speed: number, capped: boolean: the speed, and whether the top speed took its place.

#### `slowed_to_rest(self, speed, moves)`

A speed after one update's slowing; slowed past rest, it is at rest and the player is steered again.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `moves` | something of the game's own, to keep and to give back | What gives the slowing. |

**Gives** number: the speed's size.

#### `carry_across(self, speed, heading?)`

Sets the player's own speed across to a size, carried the way they travel.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed's size, in pixels an update. |
| `heading` | one of "left", "right"; may be left out | The way the player is headed, reversed while they reverse; null for the way they face. |

#### `come_to_rest(self)`

Brings the player's own speed across to rest and makes them steered. A dash is left as it is.

#### `turn_around(self)`

Turns the player to face the other way. Their dash's speed is added into their own, which goes on carrying them the old way, reversing, until it is slowed to rest.

#### `stop_across(self)`

Stops the player's movement across, dash and momentum included, and makes them steered.

#### `clear_speed_across(self)`

Brings the player's own speed across to rest, makes them steered and leaves no dash speed. Their momentum is left as it is, for whatever ends it.

#### `dash_across(self)`

The dash as a speed across: its speed in the way the player's own speed goes, which at rest is the way they travel; less than nothing leftward. What carries the player another way carries their dash that way.

**Gives** number.

#### `speed_across(self)`

How far the player moves across this update: their speed, and their dash on top of it (dash across).

**Gives** number.

#### `fall(self)`

Adds the medium's gravity to the player's speed: to a fall, up to the fastest they fall; to a rise, however far it takes it, which leaves a rise slowed to rest or past it for the state to turn into a fall; and to the speed of a player adrift as to a rise. Nothing on an update whose moves have reached a block that stops speed up and down (stops vertical speed), after it was reached.

#### `gravity_now(self)`

The gravity of the medium the player is in, as a pull an update: nothing once a move of this update has reached a block that stops speed up and down (stops vertical speed), which stops the player's gravity with their speed. For a movement of a game's own that gathers speed by gravity.

**Gives** number.

#### `after_gravity(self, speed, medium)`

The player's speed downward after one update of `medium`'s gravity: how it gains, and where the gain stops, is the game's to say.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Their speed downward. |
| `medium` | something of the game's own, to keep and to give back | What they move in. |

**Gives** number: the speed downward after it.

#### `launch_speed(self, off_wall, form)`

The upward speed a jump from the ground, or off a wall, starts with now, for a body launched in `form`. It is that of the medium the lowest row of that body lies in, about the player's middle, asked afresh: the body a jump is made in is not as tall as the one that stood, so its feet can be clear of a shallow liquid the standing feet were in, and the jump is then one through air.

| Given | Written as | What it is |
| --- | --- | --- |
| `off_wall` | boolean | Whether it is a jump off a wall; otherwise from the ground. |
| `form` | text | The form the body is launched in, by its name. |

**Gives** number: the speed, upward more than nothing.

#### `move_across_by_speed(self, by_dash_alone)`

Moves the player across by their speed and dash. On the ground they climb slopes, which take their share of the move; the state they are in then presses them to the ground (press to ground). Meeting a wall stops them and ends their momentum.

| Given | Written as | What it is |
| --- | --- | --- |
| `by_dash_alone` | boolean | Whether only a dash's speed carries the player this update, their own speed left as it is. |

**Gives** boolean, whether it was stopped: how the move went.

#### `move_across_at(self, speed)`

Moves the player across by `speed`, leftward when it is negative, as their own speed and dash move them (move across): slowed as they are slowed, and stopped at a wall, which ends their momentum. What carries the player by their speed and dash another way than those would go moves them so: a throw carries both the way they are thrown.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The speed, in pixels an update, before the liquid and whatever clings to them slow it. |

**Gives** boolean, whether it was stopped: how the move went.

#### `move_across_by(self, reach)`

Moves the player across by a distance, leftward when it is negative, whatever their speed: every move of their own across is one of these. Slopes ahead take their share of it, an active body power clears the way first, and the body moves as the game has it move. A state that moves the player by a speed of its own, and not their speed across, moves them so.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | number | How far they set out to go, before slopes and before what a block carries them by. |

**Gives** boolean, whether it was stopped: how the move went.

#### `take_block_pull(self)`

Takes what a block that pulls gave the player to go down by this update, to be part of the move being made: the player's own moves down take it themselves, and a state that moves the player up or down by a distance of its own adds it to that distance.

**Gives** number: how far down it is; 0 for no pull.

#### `move_by_given_alone(self)`

Moves the player by what they were given to move by up or down on this update alone, from rest, for a state in which that outranks their own speed, as a bouncing low form goes by sand's pull and not by its rebound: their speed up and down is let go, and a move given downward goes a pixel further, as a press to the ground does.

**Gives** move: boolean, whether it was stopped or nil, downward: boolean or nil: how the move went, and whether it was down, so that what stopped it is ground; null when nothing was given that way, and nothing is moved.

#### `move_by_given(self)`

Moves the player by what they were given to move by up or down on this update, and by nothing of their own speed, which is kept: for an update on which their speed does not move them, as the first of a jump. A move given downward goes a pixel further, as a press to the ground does.

**Gives** move: boolean, whether it was stopped or nil, downward: boolean or nil: how the move went, and whether it was down, so that what stopped it is ground; null when nothing was given that way, and nothing is moved.

#### `on_shot_ended(self, shot)`

Called as one of the player's own shots ends where it is, leaving what its ending leaves: stopped by terrain, spent on what it struck, or run out. One that only leaves the room, or is spent as a dud, is not told. A game in which that changes something of the player says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | shot | The shot, still in the room where it ends. |

#### `turn_shot(self, shot, across, down)`

Something one of the player's shots hit has turned it another way: the player is told (on shot turned), and then the shot, which says what becomes of it (on turned).

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | shot | The shot, where it was turned and not yet sent on. |
| `across` | whole number | -1 for left, 1 for right, 0 for neither. |
| `down` | whole number | -1 for up, 1 for down, 0 for neither. |

#### `on_fired(self, weapon, shots)`

Called as a shot of `weapon` has been launched from the player's weapons, with the projectiles it launched, which count in their pool by now (shot pools) and have not yet had a turn. A game in which firing changes something of the player, or of the shot as it starts, says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | something of the game's own, to keep and to give back | The weapon fired. |
| `shots` | table, a list of shot | The projectiles of the one shot, already in the room. |

#### `on_shot_turned(self, shot)`

Called as something a shot of the player's has hit turns it another way (i turns shots), before the shot is launched anew that way or says what else becomes of it. A game in which a turned shot sets off otherwise than a fired one says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | shot | The shot, where it was turned and not yet sent on. |

#### `on_leaving_room(self, room)`

Called as the room the player is in is left, before they are taken out of it: their shots are still in it, and go with it. A game in which something of them outlasts the room says so here.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room being left, still whole. |

#### `on_body_moved(self, across, asked, moved)`

Called each time the player's own movement has moved their body along one axis: how far it set out to go, negative leftward or upward, and how far it went. A game that keeps a record of their moves keeps it here.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | boolean | Whether the move was across; otherwise up or down. |
| `asked` | number | How far it set out to go. |
| `moved` | number | How far it went before anything stopped it. |

#### `shot_velocity(self, weapon, own_x, own_y, across, down)`

The speed a shot of `weapon` leaves at, fired the way given (-1, 0 or 1 across and down) with `own` as its own speed, for a weapon whose shots inherit the player's movement: what a shot inherits is the game's rule.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | something of the game's own, to keep and to give back | The weapon fired. |
| `own_x` | number | The shot's own speed. Across. |
| `own_y` | number | The shot's own speed. Down. |
| `across` | whole number | The way it is fired across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way it is fired up or down: 1 down, -1 up, 0 neither. |

**Gives** x: number, y: number: the speed it leaves at.

#### `move_down_by_speed(self)`

Moves the player down by their speed, upward when it is negative.

**Gives** boolean, whether it was stopped: how the move went.

#### `move_down_by(self, distance, clears_way)`

Moves the player down by a distance, upward when it is negative, whatever their speed: every move of their own up or down is one of these. A move of some distance that no solid stopped ends the hold sloped ground had taken of them.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far, negative upward. |
| `clears_way` | boolean | Whether an active body power first clears the way, as a move by the player's own speed does. |

**Gives** boolean, whether it was stopped: how the move went.

#### `press_to_ground(self)`

Presses a player on the ground down onto it once they have moved across: down by as far as they set out to move across this update and one pixel more, stopping at ground. Returns whether ground stopped them; when it did not they have walked off it, and are already that far down. A body power that clears its way clears the press's too, so ground it breaks does not stop them. A block that pulls takes the place of the press: the player goes down by what it gave them this update as one standing still does (standing sink), and is on the ground if that was stopped or the block holds them up. A player standing in something that holds them up without being solid and gives them no pull is pressed as any player is, and held by it where the press reaches it, as the cartridge's press meets quicksand's surface ($84:B4C4).

**Gives** boolean: whether ground stopped them.

#### `press(self)`

The press itself (press to ground), saying both whether the player is on the ground after it and whether the move it made was stopped. The two differ for a player something takes upward: they stand as they stood, on the ground, and the move up is stopped only by what is above them. What goes by whether the player's move met anything, as a throw kept low does, asks the second.

**Gives** on_ground: boolean, stopped: boolean: whether they are on the ground after it, and whether the move was stopped.

#### `press_once(self)`

The press itself, before what it found is taken as the player's (press).

**Gives** on_ground: boolean, stopped: boolean: whether they are on the ground after it, and whether the move was stopped.

#### `press_held_by_surface(self, distance)`

How far a press down by `distance` goes when it carries the bottom row of the player's body into a block that pulls down and yet holds up what stands in it, as quicksand's surface does, though it is not solid: the press lands there, held to the block's limit for one standing still (standing limit) and by the whole of it for one on the way up or down, as one a knockback throws is. Null for a press that reaches no such block.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far the press would go down; nothing or less reaches no block. |

**Gives** number or nil: how far the press goes; null where no such surface holds it.

#### `over_slopes(self, distance)`

A distance across after the slopes ahead have taken their share of it. A player with no speed up or down, about to carry the leading edge of their body into sloped ground, moves only the share of the distance each such slope lets through, at each slope in turn, one that lets the whole of it through among them; where the game's rules say so the distance is counted in 256ths of a pixel, the finer part dropped (slope shares counted in256ths). Every move of the player's own across takes it (move across by), and so does one a game's player makes besides, by the body they have as it is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | How far they set out to go, leftward when less than nothing. |

**Gives** number: the distance left.

#### `goes_down_under_gravity(self)`

Whether the player's move under gravity (move down under gravity) would carry them downward now: by the speed they have and what they were given to go down by this update, together, and at rest too. It is the way of the move made that says what stops it, and not the player's own speed: ground stops a move downward, and so lands a player who rises by their own speed while a block pulls them down faster; a ceiling stops a move upward. A state that lands the player or ends their rise asks this before it moves them.

**Gives** boolean.

#### `move_down_under_gravity(self, keeps_speed_when_stopped)`

Moves the player down by the speed they have, upward when it is negative, and lets gravity act on that speed for the next update. Stopped by a floor or a ceiling, their speed up and down is at rest. What holds the body up without being solid stops no move, but a move down that leaves the feet in it is stopped there all the same, the move kept, as on quicksand's surface; one on the way up passes through it, whatever a pull takes them down by.

| Given | Written as | What it is |
| --- | --- | --- |
| `keeps_speed_when_stopped` | boolean | Whether a floor or ceiling that stops the move leaves the speed as gravity left it. |

**Gives** boolean, whether it was stopped: how the move went.

#### `steer_and_move_in_air(self, moves)`

Steers the player for one update in the air by `moves` and moves them across. Steered with neither direction held, they stop across at once and do not move across this update: no move across is made at all, so whatever they were given to move by across (move from outside, a block that carries) is lost with it. Unsteered or reversing, they carry on. Returns the move, or null when there was none.

| Given | Written as | What it is |
| --- | --- | --- |
| `moves` | something of the game's own, to keep and to give back | The move values of what the player is doing. |

**Gives** boolean, whether it was stopped or nil: how the move across went; null where none was made.

#### `steer_afresh(self)`

Sets the player's steering afresh as they take up a stance in the air: unsteered while a dash still carries them, and otherwise steered. Their speed is left as it is.

#### `note_held(self, input)`

Notes what is held on an update the player does not play, as a screen laid over play passes it by: whether the jump was held is taken from it for their next update of play, and how long it has been held stands as it was. So a jump held as play is taken up again goes on counting from where it stood, whatever was let go and pressed meanwhile.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What is held on that update. |

#### `count_held_while_shown(self, input)`

Counts what is held on an update the player is shown and does not play, as a passage between rooms shows them on its waits and its fades: how long the jump has been held goes on counting, as at the end of an update of play, and what of the game's player goes on as they are drawn goes on (while shown unplayed).

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What is held on that update. |

#### `while_shown_unplayed(self)`

Called on each update the player is shown and does not play (count held while shown): what of the game's player goes on as they are drawn goes on then too, as the effects of their own that they count down.

#### `clear_way(self, across, down)`

Delivers the hit of each body power that clears its way (clears way) to the blocks in the way of a move, before the player makes it: a body that is a weapon breaks what it can as it meets it, and is not stopped by what it breaks.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | How far the move goes across, leftward when less than nothing. |
| `down` | number | How far it goes down, upward when less than nothing. |

#### `is_within_reach_of_wall(self, side, reach)`

Whether a wall lies within `reach` pixels of the player's body on the given side. Sloped ground that holds things up by their middle is no wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | one of "left", "right" | The side of the player the wall would be on. |
| `reach` | whole number | How far from the body's edge it may be, in pixels. |

**Gives** boolean: whether one does.

#### `aim_is_held(self)`

Whether the input holds anything that aims the weapon. A game with aiming actions of its own counts them here.

**Gives** boolean.

#### `aim_from_input(self)`

Sets the player's aim from what is held, by the game's own rule for it.

#### `move_by_what_blocks_left(self)`

Moves the player by whatever the blocks gave them to move by this update that their state made no move of: a state that moved them neither across nor down is carried and pulled all the same, by a move of its own, and one with no speed up or down is pulled as one standing still is.

#### `note_blocks_stood_in(self)`

Notes what the blocks the player is in give them to move by on this update ( block move): one that carries, across, and one that pulls, down; of several, the last of them from their feet up, as the blocks the player is in are asked in turn, each giving them what it gives in place of what the one before gave. What such a block does to their speed and their momentum it does now.

#### `is_stopped_outright_below(self, distance)`

Whether a move down by `distance` would leave the bottom row of the player's body, or a move up its top row, in a block that stops outright the bearer of a body power they have active (stops body powers).

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | number | The move, upward when less than nothing. |

**Gives** boolean: whether it would.
