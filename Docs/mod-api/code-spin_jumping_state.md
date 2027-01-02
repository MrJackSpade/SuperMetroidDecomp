# What the game offers mods' code: spin_jumping_state

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## spin_jumping_state

A spin jump: the somersault a jump from a run is. It keeps its speed across only while its top speed caps it, while she is reversing, or while the way she faces is held; a dash still carries her whatever is held. It can jump off walls, jumps again in mid-air with the space jump, and hurts what it touches with the screw attack, or with a fully charged beam. Aiming or firing straightens her out of it into a jump; steering the other way turns the spin.

It has all a [player_state](code-player_state.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### spin_jumping_state: what you can call

#### `self:counted_picture()`

The picture of the spin she shows, as play counts it, held as long as her pictures are held where she is: so a spin in water turns as slowly as the cartridge's. Null while the spin's pictures are not counted.

**Gives** whole number or nil.

#### `self:counted_step_of(timeline)`

The step of `timeline` that shows the picture play counts, where the timeline may draw each in several (step at).

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | something of the game's own, to keep and to give back | The spin's timeline, while its pictures are counted. |

**Gives** whole number: the step, from 0.

#### `self:look()`

The look of the spin she is in, or of that spin braced against a wall on the updates it is ready to jump off one: the picture a wall jump is waited for in.

**Gives** text.

#### `self:shown_sound()`

The sound of the spin she shows, asked for again as a door's passage ends: chosen by her look alone, never the underwater one, as the cartridge picks it from her pose.

**Gives** text.

#### `self:straightened(owner, stance)`

Straightens her out into a jump in `stance`. The jump names the form of its stance, which is fitted before the jump is entered: with room for it she straightens out; stopped one way with no room the other she spins on as she was, as the cartridge leaves a spin that cannot grow into the pose asked for; and with no room above or below she is put in the crouch, as the cartridge puts her.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, or the player. |
| `stance` | something of the game's own, to keep and to give back | How she is to aim and hold her arm in the jump. |

**Gives** player_state: the jump.

#### `self:held_shot_aims(owner)`

Whether a shot held, and not pressed afresh, with a way to aim held straightens her aiming that way, before a jump held with the way ahead spins her on: the cartridge's lists of a spin's poses hold those entries ($91:A46E). A game whose lists hold none says no, and the shot held then changes nothing of the spin.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, spinning. |

**Gives** boolean: whether it does.

#### `self:angles_come_before_spinning(owner)`

Whether up with the up angle straightens her aiming up, and the down angle aiming diagonally down, before a jump held with the way ahead spins her on. The cartridge's lists of a spin's poses take the spin first ($91:A46E); a game whose lists take those first says yes.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, spinning. |

**Gives** boolean: whether they do.

#### `self:spinning(owner)`

She spins on, her arm at rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose aim is made level. |

**Gives** spin_jumping_state: the spin.

#### `self:turn(owner)`

Turns the spin: the dash is added into her speed, her momentum ends unless a rule keeps it (end momentum turning in spin), and she reverses. The spin's pictures come round from the first of its turn again, as the cartridge's do with the change of pose ($91:F634), so a spin that was ready to jump off a wall no longer is until it finds one again.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, faced the other way and reversing the speed she has. |

#### `self:is_swamped(owner)`

Whether a liquid keeps the spin from jumping again and from hurting anything: one that hinders her, wholly over her.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, spinning. |

**Gives** boolean: whether it does.

#### `self:jumps_off_wall(owner)`

Whether she jumps off a wall this update. A wall within reach on the side away from the direction held makes the spin ready from the next update, for as long as its ready picture lasts; ready, a fresh press of the jump with the wall still there jumps off it. With the touch controls shown, a fresh press of the jump as she spins toward a wall within reach jumps off it at once, turned from it, with no press of the way away to ready the spin: too hard on a touch screen. The way away is then held for her a while. Not while play is held to the cartridge's.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, once this update has moved her across. |

**Gives** one of "no", "launched", "no_room": whether she does, or takes the crouch for want of room.

#### `self:launch(owner, from?)`

Launches her off the wall, as far as her body lets her: the wall jump's taller body is fitted as the cartridge fits it, so that with room she launches, blocked above and below, where the fitting answers with the crouch, she takes the crouch, and blocked otherwise she spins on. An enemy she launches from, solid or frozen, is shaken for a while where it is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose body is only tried here, not changed. |
| `from` | enemy; may be left out | The enemy that is the wall; null for terrain or anything else. |

**Gives** one of "no", "launched", "no_room": whether she is launched, or takes the crouch for want of room.

#### `self:wall_jump_is_asked(owner)`

Whether she is told to jump off the wall she spins toward (wall jump, #4853): pressed, or held on an update on which her own kept jump counts, as in a spin begun out of a turn with the jump already held.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by what she is told. |

**Gives** boolean: whether it is so.

#### `self:begin_pictures(samus, as_change_begins)`

Shows the spin's first picture, held as long as her pictures are held as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by how long her pictures are held where she is. |
| `as_change_begins` | boolean | Whether the spin begins with it, and does not come back to it from being ready for a wall. |

#### `self:begin_turn_pictures(samus)`

Shows the first picture of the spin's turn, as a spin taken up out of a wall jump or turned does: the cartridge takes a spin's pose up out of either at its second picture ($91:F634).

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by how long her pictures are held where she is. |

#### `self:begin_picture(picture, updates)`

Takes the spin to a picture, to last so many updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | Which picture of the spin. |
| `updates` | whole number | How many updates it lasts. |

#### `self:turn_pictures(samus)`

How many updates each picture of a turn of the spin she is in is held, in order.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose values give them for each kind of spin. |

**Gives** table, a list of whole number: how many updates each picture is held.

#### `self:count_picture(samus, swamped)`

Counts the picture she shows on by an update, where the cartridge's movement reads it: on the last update of one of the pictures that ask for it, a spin wholly under a liquid that hinders her asks for the underwater spin's sound. A picture whose time is up gives way to the next of its turn, and the last of a turn to the turn's first again, held as long as her pictures are held on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose values name the pictures that sound under water. |
| `swamped` | boolean | Whether she is wholly under a liquid that hinders her. |

#### `self:away_from_held(owner)`

The side away from the direction held, which the cartridge feels for a wall on: right when left is held, and otherwise left when right is; none with neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by the directions she holds, whichever way she faces. |

**Gives** one of "left", "right" or nil: the side; null for none.

#### `self:feel_for_wall(owner, side)`

Feels for a wall as the cartridge does: by trying a move of her reach to `side`. Returns the whole pixels between her and what would stop that move, or null when nothing would. The trying leaves her where she is but for her part of a pixel: terrain that would stop her leaves it across as a stop against it would, and a solid she lies exactly against takes it away up and down. It is tried as her move across is made, as the cartridge's is: a block her body power breaks, as the screw attack does a bomb block, is broken by it and stops nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose part of a pixel the trying may change. |
| `side` | one of "left", "right" | The side felt on. |

**Gives** gap: whole number, enemy: enemy: the pixels between, null for no wall; and the enemy that is the wall, null for terrain, anything else, or none.

#### `self:try_space_jump(owner)`

Jumps again in mid-air when the space jump is on: on a fresh press of jump while she is falling, not rising and not adrift, and only while her falling speed is within the window of the medium she was last in, unless the infinite Space Jump takes the window away. The jump sets the spin up again, as a turn does, and so asks for the Space Jump's sound when hers is the Space Jump's spin; the Screw Attack's looping sound, and a plain spin's, go on from where they are, as the cartridge's setting up of a spin from a spin asks for no other ($91:F624).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, sent up afresh at a jump's launch speed where she jumps. |

#### `self:ask_for_spin_sound(owner)`

Asks for the sound of the spin she is in. Wholly under a liquid that hinders her a spin begins, turns and jumps again in silence: the cartridge's choice of spin leaves there before it asks for any sound. The plain spin's is not asked for while a scene is showing her, as the cartridge's cinematics leave it out.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by the liquid she is in and what is switched on. |

#### `self:spin_sound(owner)`

The sound of the spin she is in, out of a liquid.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by whether the screw attack or the space jump is switched on. |

**Gives** text: the sound's name.

#### `self:start()`

How the spin begins, which its entering goes by.

**Gives** one of "from_ground", "after_wall_jump", "turning", "respin", "adrift".

#### `self:looks_for_walls()`

Whether the spin has settled enough to look for a wall to jump from: see unasked.

**Gives** boolean.

#### `self:set_looks_for_walls(looks_for_walls)`

Sets it: whether the spin has settled enough to look for a wall to jump from: see unasked.

| Given | Written as | What it is |
| --- | --- | --- |
| `looks_for_walls` | boolean | Whether the spin has settled enough to look for a wall to jump from: see unasked. |

#### `self:ready()`

The updates left in which the spin is ready to jump off a wall.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_ready(ready)`

Sets it: the updates left in which the spin is ready to jump off a wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `ready` | something of the game's own, to keep and to give back | The updates left in which the spin is ready to jump off a wall. |

#### `self:turn_asked()`

Whether this update's input asked the spin to turn.

**Gives** boolean.

#### `self:set_turn_asked(turn_asked)`

Sets it: whether this update's input asked the spin to turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_asked` | boolean | Whether this update's input asked the spin to turn. |

#### `self:picture()`

The picture of the spin she shows: its first is nothing, and a turn's come round from one. Not counted while the spin shows it is ready for a wall.

**Gives** whole number.

#### `self:set_picture(picture)`

Sets it: the picture of the spin she shows: its first is nothing, and a turn's come round from one. Not counted while the spin shows it is ready for a wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | The picture of the spin she shows: its first is nothing, and a turn's come round from one. Not counted while the spin shows it is ready for a wall. |

#### `self:picture_left()`

The updates left of that picture; nothing while the spin's pictures are not counted.

**Gives** whole number.

#### `self:set_picture_left(picture_left)`

Sets it: the updates left of that picture; nothing while the spin's pictures are not counted.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture_left` | whole number | The updates left of that picture; nothing while the spin's pictures are not counted. |

#### `self:picture_lasts()`

How many updates that picture lasts in all.

**Gives** whole number.

#### `self:set_picture_lasts(picture_lasts)`

Sets it: how many updates that picture lasts in all.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture_lasts` | whole number | How many updates that picture lasts in all. |

#### `self:spin()`

The kind of spin she is in, by its look: the screw attack's, the space jump's or the plain one.

**Gives** text.

#### `self:set_spin(spin)`

Sets it: the kind of spin she is in, by its look: the screw attack's, the space jump's or the plain one.

| Given | Written as | What it is |
| --- | --- | --- |
| `spin` | text | The kind of spin she is in, by its look: the screw attack's, the space jump's or the plain one. |

#### `self:shows_ready()`

Whether this update is one on which the spin is ready to jump off a wall it has found.

**Gives** boolean.

#### `self:set_shows_ready(shows_ready)`

Sets it: whether this update is one on which the spin is ready to jump off a wall it has found.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_ready` | boolean | Whether this update is one on which the spin is ready to jump off a wall it has found. |

### spin_jumping_state: what your code may give

#### `counted_picture(self)`

The picture of the spin she shows, as play counts it, held as long as her pictures are held where she is: so a spin in water turns as slowly as the cartridge's. Null while the spin's pictures are not counted.

**Gives** whole number or nil.

#### `counted_step_of(self, timeline)`

The step of `timeline` that shows the picture play counts, where the timeline may draw each in several (step at).

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | something of the game's own, to keep and to give back | The spin's timeline, while its pictures are counted. |

**Gives** whole number: the step, from 0.

#### `look(self)`

The look of the spin she is in, or of that spin braced against a wall on the updates it is ready to jump off one: the picture a wall jump is waited for in.

**Gives** text.

#### `shown_sound(self)`

The sound of the spin she shows, asked for again as a door's passage ends: chosen by her look alone, never the underwater one, as the cartridge picks it from her pose.

**Gives** text.

#### `straightened(self, owner, stance)`

Straightens her out into a jump in `stance`. The jump names the form of its stance, which is fitted before the jump is entered: with room for it she straightens out; stopped one way with no room the other she spins on as she was, as the cartridge leaves a spin that cannot grow into the pose asked for; and with no room above or below she is put in the crouch, as the cartridge puts her.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, or the player. |
| `stance` | something of the game's own, to keep and to give back | How she is to aim and hold her arm in the jump. |

**Gives** player_state: the jump.

#### `held_shot_aims(self, owner)`

Whether a shot held, and not pressed afresh, with a way to aim held straightens her aiming that way, before a jump held with the way ahead spins her on: the cartridge's lists of a spin's poses hold those entries ($91:A46E). A game whose lists hold none says no, and the shot held then changes nothing of the spin.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, spinning. |

**Gives** boolean: whether it does.

#### `angles_come_before_spinning(self, owner)`

Whether up with the up angle straightens her aiming up, and the down angle aiming diagonally down, before a jump held with the way ahead spins her on. The cartridge's lists of a spin's poses take the spin first ($91:A46E); a game whose lists take those first says yes.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, spinning. |

**Gives** boolean: whether they do.

#### `spinning(self, owner)`

She spins on, her arm at rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose aim is made level. |

**Gives** spin_jumping_state: the spin.

#### `turn(self, owner)`

Turns the spin: the dash is added into her speed, her momentum ends unless a rule keeps it (end momentum turning in spin), and she reverses. The spin's pictures come round from the first of its turn again, as the cartridge's do with the change of pose ($91:F634), so a spin that was ready to jump off a wall no longer is until it finds one again.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, faced the other way and reversing the speed she has. |

#### `is_swamped(self, owner)`

Whether a liquid keeps the spin from jumping again and from hurting anything: one that hinders her, wholly over her.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, spinning. |

**Gives** boolean: whether it does.

#### `jumps_off_wall(self, owner)`

Whether she jumps off a wall this update. A wall within reach on the side away from the direction held makes the spin ready from the next update, for as long as its ready picture lasts; ready, a fresh press of the jump with the wall still there jumps off it. With the touch controls shown, a fresh press of the jump as she spins toward a wall within reach jumps off it at once, turned from it, with no press of the way away to ready the spin: too hard on a touch screen. The way away is then held for her a while. Not while play is held to the cartridge's.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, once this update has moved her across. |

**Gives** one of "no", "launched", "no_room": whether she does, or takes the crouch for want of room.

#### `launch(self, owner, from?)`

Launches her off the wall, as far as her body lets her: the wall jump's taller body is fitted as the cartridge fits it, so that with room she launches, blocked above and below, where the fitting answers with the crouch, she takes the crouch, and blocked otherwise she spins on. An enemy she launches from, solid or frozen, is shaken for a while where it is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose body is only tried here, not changed. |
| `from` | enemy; may be left out | The enemy that is the wall; null for terrain or anything else. |

**Gives** one of "no", "launched", "no_room": whether she is launched, or takes the crouch for want of room.

#### `wall_jump_is_asked(self, owner)`

Whether she is told to jump off the wall she spins toward (wall jump, #4853): pressed, or held on an update on which her own kept jump counts, as in a spin begun out of a turn with the jump already held.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by what she is told. |

**Gives** boolean: whether it is so.

#### `begin_pictures(self, samus, as_change_begins)`

Shows the spin's first picture, held as long as her pictures are held as it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by how long her pictures are held where she is. |
| `as_change_begins` | boolean | Whether the spin begins with it, and does not come back to it from being ready for a wall. |

#### `begin_turn_pictures(self, samus)`

Shows the first picture of the spin's turn, as a spin taken up out of a wall jump or turned does: the cartridge takes a spin's pose up out of either at its second picture ($91:F634).

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, by how long her pictures are held where she is. |

#### `begin_picture(self, picture, updates)`

Takes the spin to a picture, to last so many updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | Which picture of the spin. |
| `updates` | whole number | How many updates it lasts. |

#### `turn_pictures(self, samus)`

How many updates each picture of a turn of the spin she is in is held, in order.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose values give them for each kind of spin. |

**Gives** table, a list of whole number: how many updates each picture is held.

#### `count_picture(self, samus, swamped)`

Counts the picture she shows on by an update, where the cartridge's movement reads it: on the last update of one of the pictures that ask for it, a spin wholly under a liquid that hinders her asks for the underwater spin's sound. A picture whose time is up gives way to the next of its turn, and the last of a turn to the turn's first again, held as long as her pictures are held on this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | samus | Samus, whose values name the pictures that sound under water. |
| `swamped` | boolean | Whether she is wholly under a liquid that hinders her. |

#### `away_from_held(self, owner)`

The side away from the direction held, which the cartridge feels for a wall on: right when left is held, and otherwise left when right is; none with neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by the directions she holds, whichever way she faces. |

**Gives** one of "left", "right" or nil: the side; null for none.

#### `feel_for_wall(self, owner, side)`

Feels for a wall as the cartridge does: by trying a move of her reach to `side`. Returns the whole pixels between her and what would stop that move, or null when nothing would. The trying leaves her where she is but for her part of a pixel: terrain that would stop her leaves it across as a stop against it would, and a solid she lies exactly against takes it away up and down. It is tried as her move across is made, as the cartridge's is: a block her body power breaks, as the screw attack does a bomb block, is broken by it and stops nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, whose part of a pixel the trying may change. |
| `side` | one of "left", "right" | The side felt on. |

**Gives** gap: whole number, enemy: enemy: the pixels between, null for no wall; and the enemy that is the wall, null for terrain, anything else, or none.

#### `try_space_jump(self, owner)`

Jumps again in mid-air when the space jump is on: on a fresh press of jump while she is falling, not rising and not adrift, and only while her falling speed is within the window of the medium she was last in, unless the infinite Space Jump takes the window away. The jump sets the spin up again, as a turn does, and so asks for the Space Jump's sound when hers is the Space Jump's spin; the Screw Attack's looping sound, and a plain spin's, go on from where they are, as the cartridge's setting up of a spin from a spin asks for no other ($91:F624).

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, sent up afresh at a jump's launch speed where she jumps. |

#### `ask_for_spin_sound(self, owner)`

Asks for the sound of the spin she is in. Wholly under a liquid that hinders her a spin begins, turns and jumps again in silence: the cartridge's choice of spin leaves there before it asks for any sound. The plain spin's is not asked for while a scene is showing her, as the cartridge's cinematics leave it out.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by the liquid she is in and what is switched on. |

#### `spin_sound(self, owner)`

The sound of the spin she is in, out of a liquid.

| Given | Written as | What it is |
| --- | --- | --- |
| `owner` | player | Samus, by whether the screw attack or the space jump is switched on. |

**Gives** text: the sound's name.
