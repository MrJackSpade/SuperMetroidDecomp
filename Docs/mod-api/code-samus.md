# What the game offers mods' code: samus

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## samus

What colours her. Once an update, after she has moved and just before she is shown, each of her glows moves on while what makes it glow holds, and the colouring her suit shows is chosen from what she is doing: the first that holds of her suit's glow as she appears where a saved game is taken up, a drained Samus's glow in the hyper beam's colours, the flash of whatever drains her, a hurt's flash, the shine's glow, the screw attack's glow, the speed booster's, a shot's glow and a full charge's pulse; with none, the colours of the suit she wears. Nothing sets her suit's colouring anywhere else while she is played. A hurt's flash is read from the hurt's own count.

It has all a [player](code-player.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### samus: what you can call

#### `self:grapple_point()`

Where her grapple beam starts: as a shot does, at the places her data gives the line.

**Gives** x: number, y: number.

#### `self:standing_grapple_origin()`

Where the grapple's line leaves a standing body from its place, for the way she faces and aims, with nothing taken off for how high her pose holds her: what a line that holds her in place puts her by.

**Gives** x: number, y: number.

#### `self:origin(origins, moonwalk_runs?, way_facing?, way_aim?)`

The place of `origins` for how she stands, faces and aims, raised by how high her pose holds her arm. Her running places hold while she runs, and while she moonwalks aiming diagonally up. Given a `way`, the place is that of its facing and aim in place of hers.

| Given | Written as | What it is |
| --- | --- | --- |
| `origins` | something of the game's own, to keep and to give back | The places, by stance, facing and aim; where none is given for hers, the engine's own muzzle is taken. |
| `moonwalk_runs` | boolean; may be left out | Whether a moonwalk aiming diagonally up takes the running places. |
| `way_facing` | one of "left", "right"; may be left out | The facing and aim to take in place of hers; null for hers. |
| `way_aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The facing and aim to take in place of hers; null for hers. |

**Gives** x: number, y: number: the place in the room, as she stands now; her own place in the morph ball.

#### `self:holds_arm_out()`

Whether her pose holds her arm cannon out, so that what shows at its end shows: standing, running, crouching, in a plain jump or a fall, moonwalking and turning; not in the ball, a spin or a wall jump, nor while she is thrown, held, facing forward or doing anything else that keeps her from firing.

**Gives** boolean.

#### `self:flare_point()`

Where the flare at the end of her arm cannon lies: at the place her data gives it for how she stands, faces and aims, raised as a shot's start is. Its running places hold only while she runs; while she turns it lies at the place of the aim the turn holds, the same whichever way she turns.

**Gives** x: number, y: number.

#### `self:grapple_flare_point()`

Where the flare of her grapple beam lies, and its line is laid from. Swinging, it is the point her body hangs from. Held in place by the line, it is the place her data gives the flare for a standing body, as it stands. Otherwise, as the line reaches out, it is that place for how she stands, faces and aims, raised as a shot's start is; the running places hold only while she runs.

**Gives** x: number, y: number.

#### `self:raised(offset_x, offset_y, handed_aim?)`

A place her data gives from her own, raised by how high her pose holds her arm; for a shot handed to her turn, by the height of the `handed_aim` it was handed with, as the cartridge's turn took its pose from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset_x` | whole number | How far right and down of her place it is before it is raised, in pixels. Across. |
| `offset_y` | whole number | How far right and down of her place it is before it is raised, in pixels. Down. |
| `handed_aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The aim of the shot handed to her turn; null for how she holds her weapon now. |

**Gives** x: number, y: number: the place in the room.

#### `self:fired(weapon, shots)`

What firing does to her: a beam or a missile holds her own bombs off her for its count.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | text | What was fired, by its name in her arsenal; a bomb holds nothing off. |
| `shots` | table, a list of shot | What the firing launched. |

#### `self:bomb_jump(bomb_x, bomb_y)`

Throws her as a bomb of her own lies against her: straight up when the bomb was beneath her middle, and to the side away from it otherwise. The ball in her control is thrown as it is, and one already being thrown is thrown afresh. Upright she is thrown in a jump's pose from standing, a wall stop, a run, a crouch, a fall, walking backwards, a wall jump or the grapple, where the jump's body fits as the throw is taken (enters in); a jump, a spin, a turn and every other state refuse the throw, an upright throw under way among them. Thrown back by a hurt she is thrown in the knockback's pose once it has run out (waits out).

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb_x` | number | Where the bomb lies in the room, by its whole pixel across. Across. |
| `bomb_y` | number | Where the bomb lies in the room, by its whole pixel across. Down. |

#### `self:withdraw_bomb_throw()`

Withdraws a throw her bombs asked for that has not been taken: a throw that ends by itself on the update a bomb asks for another loses the asking, as the cartridge's end of a bomb jump clears the bomb's request, made earlier in that update, before her pose changes are taken.

#### `self:takes_upright_bomb_jump()`

Whether what she is doing takes a bomb's throw upright: standing, in the front view too, stopped at a wall, running, crouching, falling, walking backwards, a wall jump or the grapple; and a crystal flash going on in the front view a suit left her in, as the cartridge goes by her pose, the suit's standing one, and not by the flash's movement. Every other state turns it down.

**Gives** boolean.

#### `self:breathe()`

Lets a bubble out, on the clock's cadence, while her mouth is under water and no bubble holds it off: the bubble rises from by her head, and a number is drawn for which of its two sounds is heard. In a room with no water her mouth is under unless it is above the room, as the cartridge reads the water's line there.

#### `self:kick_up_wall_jump_dust()`

Leaves a wall jump's dust at the bottom row of her body, behind the way she now faces, as the cartridge does; none with her feet in a liquid, whatever her suit.

#### `self:bomb_spread_throws()`

How each bomb of a spread is thrown, left to right, across and down, in pixels an update.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_bomb_spread_throws(bomb_spread_throws)`

Sets it: how each bomb of a spread is thrown, left to right, across and down, in pixels an update.

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb_spread_throws` | table, a list of something of the game's own, to keep and to give back | How each bomb of a spread is thrown, left to right, across and down, in pixels an update. |

#### `self:charged_for()`

How many updates the shot has been held toward a charged shot; 0 while she charges none.

**Gives** whole number.

#### `self:charge_reaches_spin()`

Whether a charge has been held long enough to make a spin an attack.

**Gives** boolean.

#### `self:charge_is_sounding()`

Whether a charge has been held long enough to have begun to sound.

**Gives** boolean.

#### `self:charge_reaches(updates)`

Whether her beam's charge reads as held for at least `updates` updates, as every rule of hers that asks of it reads it: her weapons' charge, or past every count while a hyper shot's count runs. One update asks whether she holds a charge at all.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How long the attack must have been held charging. |

**Gives** boolean: whether it does.

#### `self:flare_counted_back()`

Her flare has counted its fast ring of sparks back onto its first picture: a hyper shot's count is over, and a charge kept through the gift of the hyper beam is gone with it, as the cartridge clears it.

#### `self:keep_charge_sounding()`

A charge that stands at its sound's count asks for the sound on each update it stands there, whether she attacks or not: the cartridge's charge handler runs on every frame her weapons are run and asks whenever the charge reads that count ($90:BAFC, $90:BB3B), which a spin, holding the charge where it is, has it do again and again.

#### `self:wait_with_weapons()`

What wait to attack does of her weapons, before the charge's sound is asked for.

#### `self:use_weapons(input)`

What attack does of her weapons, before the charge's sound is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player wants on this update. |

#### `self:throw_bomb_spread()`

Throws the five bombs of a spread from where she is, in whole pixels as the cartridge starts them, higher the longer the throw was wound up.

#### `self:ball_uses_up_charge(held, lays_power_bomb)`

Whether the morph ball uses up the beam charge carried into it this update, as the cartridge has it: letting the attack go does; with it held, a bomb refused for want of a fresh press does, unless she has no bombs to lay or a power bomb of hers is still out.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether a shot is held on this update. |
| `lays_power_bomb` | boolean | Whether the shot is a power bomb's. |

**Gives** boolean: whether it does.

#### `self:spend_charge_on_shinespark()`

A shinespark's windup uses up her charge; one that had begun to sound stops her sounds, at a priority that gives way late, as the cartridge does.

#### `self:forget_charge()`

Throws the beam's charge away, and everything that remembers it: a charge dropped so is never hushed later, as the cartridge hushes only a charge let go that fires nothing.

#### `self:weapon_asked(input)`

The weapon she is told to fire: that of the item whose intent she is told, as she now is, and otherwise bombs in the morph ball and the beam anywhere else. The grapple beam is none; nor does anything fire while she is told to look through her scope. A spin jump and a wall jump fire none and leave the charge as it is, as the cartridge's do: the shot straightens a spin out instead, and the jump it becomes fires.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** text: the weapon's name; empty for none.

#### `self:hand_items()`

What she can be armed with, in the order the choice goes round it, with the intent that uses each and what it fires.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:looks_through_scanner()`

Whether what she looks through is the scanner: she has it, and not the X-ray scope that takes its place.

**Gives** boolean.

#### `self:strike_with_charge()`

While the charge's glow is shown at the end of her arm cannon (glow shown) and CHARGE SAW is on, the glow strikes what it touches with her charged spin's hit, the cartridge's pseudo screw attack, which every enemy takes by its own table: a saw of one update at the glow, made again each update the glow is shown. Off while play is held to the cartridge's.

#### `self:charge_saw()`

The charge as a saw: while the charge's glow is shown at the end of the arm cannon, it strikes what it touches as the charged spin does. Off by default.

**Gives** boolean.

#### `self:colours_file()`

The data file her colourings and glows are read from, within the assets tree.

**Gives** text.

#### `self:set_colours_file(colours_file)`

Sets it: the data file her colourings and glows are read from, within the assets tree.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours_file` | text | The data file her colourings and glows are read from, within the assets tree. |

#### `self:colours()`

Her colours.

**Gives** something of the game's own, to keep and to give back.

#### `self:spark_glow_stands()`

Whether something of a spark's glow stands uncounted. It is not seen, and it reads as a shine held for as long as it stands (reads as holding shine): until a windup or a shine stored takes its place.

**Gives** boolean.

#### `self:suit_worn()`

The suit she is seen in, whose colours she shows: the gravity suit's before the varia suit's, and the power suit's with neither on. A suit just collected is not seen until the light that puts it on shows it (show suit put on); what it does for her is hers from the item's touch all the same.

**Gives** text.

#### `self:suit_once_shown()`

The suit she is seen in once the suit being put on is shown on her.

**Gives** text.

#### `self:suit_seen_without(unseen)`

The suit she would be seen in, with one of those she wears left out.

| Given | Written as | What it is |
| --- | --- | --- |
| `unseen` | text | The equipment left out, by its name; empty for none. |

**Gives** text: the suit's name: "gravity", "varia" or "power".

#### `self:show_suit_colours_on(picture)`

Shows the colouring of the suit she is seen in on `picture`, a picture of her that is not her, as the pause screen's wireframe is: the colours it gives that picture's place, none if it gives none.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | something of the game's own, to keep and to give back | What draws the picture, recoloured by where in the assets the picture lies. |

#### `self:is_shown_by_scene()`

Whether a scene is showing her, played from a recording, and she is not being played: the opening's flashbacks do. Her hurt is not heard then. What such a scene looks like is the scene's own affair, not hers.

**Gives** boolean.

#### `self:set_is_shown_by_scene(is_shown_by_scene)`

Sets it: whether a scene is showing her, played from a recording, and she is not being played: the opening's flashbacks do. Her hurt is not heard then. What such a scene looks like is the scene's own affair, not hers.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_shown_by_scene` | boolean | Whether a scene is showing her, played from a recording, and she is not being played: the opening's flashbacks do. Her hurt is not heard then. What such a scene looks like is the scene's own affair, not hers. |

#### `self:beams_owned()`

How many of those beams she owns.

**Gives** whole number.

#### `self:show_beam_colours()`

Shows the colours of the beams she has switched on, in place of whatever coloured her beams and of whatever was laid over them: as she is made ready, as a beam becomes hers, as a pause ends and as a crystal flash's colouring ends.

#### `self:beams_switched_on()`

The name of the beams she has switched on, as her colourings and the folders of her shots' pictures are named for them: the beams' names in their own order, or "power" with none.

**Gives** text.

#### `self:step_crystal_flash_colouring()`

A crystal flash's colouring, laid over her beams' colours, which her pictures draw on while it lasts: the bubble's colourings turn and the body's pulse, each on its own count, the bubble's laid first on an update that reaches both. On the update the flash is done the colours of the beams she has switched on show again.

#### `self:step_hyper_beam_colouring()`

The hyper beam's colours, laid over her beams' colours and so over her shots', from the update after she has it on: each colouring of its cycle in turn, round and round, as the cartridge's colour effect started by the gift of the hyper beam plays from then on.

#### `self:read_colours()`

Reads her colours and shows the suit she wears. Called as she is made ready.

#### `self:show_colours_read()`

Reads her colours from her room's library and shows the suit she wears and her beams' colours.

#### `self:take_up_sprite()`

Takes up the sprite laid over the assets as it is chosen: her colours read again and her pictures loaded again, from it or, with none, from the assets.

#### `self:begin_spark_colouring()`

A shinespark's windup begins: its glow colours her for the windup's length.

#### `self:keep_spark_glow(updates)`

A shinespark flying or crashing keeps its glow going for `updates` more updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How long the glow then has left, in place of what it had. |

#### `self:begin_shot_glow(glow, rainbow)`

A shot of hers starts a glow of her suit: a charged shot's flash, or a hyper shot's rainbow (`rainbow`). It takes the place of one still playing.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow` | text | The glow's name in her colours file. |
| `rainbow` | boolean | Whether it is the hyper beam's, which makes her body shine too. |

#### `self:appear(passed?)`

Has her appear where a saved game is taken up (appearing state): she faces out of the screen in no one's hands but the appearance's, and her suit comes to its colours through the glow of the suit she wears, which plays from her next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `passed` | whole number; may be left out | How many updates of the appearance have passed already: its count and its glow are that far on. |

#### `self:end_shot_glow()`

An elevator's ride setting off ends a charged or hyper shot's glow of her suit where it stands, and starts a full charge's pulse over, as the cartridge's does.

#### `self:forget_charging_sound_resume()`

The grapple beam's firing, like a beam shot, and the gift of the hyper beam take back the asking again of a charge's sound.

#### `self:set_drain_flash(held)`

Something that drains her takes hold of her, or lets her go: while it holds her she flashes, bright on one update and in her suit's colours on the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether it has hold of her; either way the flash starts from its bright colouring. |

#### `self:step_colours(hurt_count)`

Moves her glows on and shows the colouring her suit takes this update, given the count a hurt stood at as it was counted on (none with no hurt), as the cartridge's handling of her colours does ($91:D6F7). While a suit is being put on she shows that suit's colours and nothing glows.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_count` | whole number | How many updates the hurt had been counted for; none where she is not hurt. |

#### `self:leaves_screw_pose()`

Whether her pose changed since the last update out of one of a spin or a wall jump, with the screw attack on: her pose is her state and the way she faces.

**Gives** boolean: whether it did.

#### `self:show_suit_colours()`

Puts her suit's colours on her at once, as the cartridge's loading of them does ($91:DEBA): play resuming after a pause, and a change of what she has selected that drops her charge. What glowed on her is gone, and a glow that keeps her colours as they are keeps the suit's.

#### `self:drained_glow_shade(step)`

The colouring a drained Samus shows while she glows: the hyper beam's colourings, one for each step of her glow, round and round. How long each is held is the drained state's to say.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many steps of her glow have passed (glow step). |

**Gives** text: the colouring's name.

#### `self:charge_pulse_shade()`

A full charge's pulse: with her grapple beam put away, the next colouring of the pulse on every update, in the suit she wears, the charged spin's own while her body is that weapon. Short of a full charge, or with the grapple out, it starts over and shows nothing.

**Gives** text or nil: the colouring's name; null for none.

#### `self:handled_glow_shade(suit)`

The glow that handles her colours this update, as the cartridge's does ($91:D6F7): the shine's while it lasts, and otherwise the screw attack's and the speed booster's ($91:D9B2). It puts her suit's colours or another's on her, or none, or keeps her colours as they are, whatever was put on her this update or what she showed last.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit` | text | The colouring of the suit she is seen in. |

**Gives** loaded: text, holds: boolean, shine: text, screw: text, speed: text: what it puts on her; whether her colours are kept as they are; the shine's colouring, null where no shine glows or a stored one's glow is not shown (stored shine glows); and the screw attack's and the speed booster's, each where that is what is put on her.

#### `self:screw_glow_shade()`

The screw attack's glow: its next colouring, the place going back to the first after the last at once, as the cartridge's does.

**Gives** text or nil: the colouring's name; null for none.

#### `self:body_glow_shade()`

The colouring she shows now that her body glows with: the speed booster's, the screw attack's, the pseudo screw attack's, a full charge's pulse's or a shinespark's, while that is what she shows, and a crystal flash's bubble's through a crystal flash; null otherwise. Presentation alone: nothing of play reads it.

**Gives** text or nil.

#### `self:set_body_glow_shade(body_glow_shade?)`

Sets it: the colouring she shows now that her body glows with: the speed booster's, the screw attack's, the pseudo screw attack's, a full charge's pulse's or a shinespark's, while that is what she shows, and a crystal flash's bubble's through a crystal flash; null otherwise. Presentation alone: nothing of play reads it.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_glow_shade` | text; may be left out | The colouring she shows now that her body glows with: the speed booster's, the screw attack's, the pseudo screw attack's, a full charge's pulse's or a shinespark's, while that is what she shows, and a crystal flash's bubble's through a crystal flash; null otherwise. Presentation alone: nothing of play reads it. |

#### `self:body_shines()`

Whether her body shines as a lamp does now: through a shinespark, a crystal flash and the screw attack's spin, when her colours are the flash's own and are to be seen at their own brightness, not dimmed by the room's dark. Presentation alone: nothing of play reads it.

**Gives** boolean.

#### `self:set_body_shines(body_shines)`

Sets it: whether her body shines as a lamp does now: through a shinespark, a crystal flash and the screw attack's spin, when her colours are the flash's own and are to be seen at their own brightness, not dimmed by the room's dark. Presentation alone: nothing of play reads it.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_shines` | boolean | Whether her body shines as a lamp does now: through a shinespark, a crystal flash and the screw attack's spin, when her colours are the flash's own and are to be seen at their own brightness, not dimmed by the room's dark. Presentation alone: nothing of play reads it. |

#### `self:speed_glow_shade()`

The speed booster's glow moving on at full boost: the colouring at its place, held for its updates.

**Gives** text: the colouring's name.

#### `self:stored_shine_glows()`

Whether a stored shine's glow shows on this update, asked on each it would colour her: where it does not, her suit shows its own colours and the glow goes on beneath from colouring to colouring.

**Gives** boolean.

#### `self:shine_glow_shade()`

The shine's glow: the shinespark's from its windup until its glow runs out, and otherwise the stored shine's for as long as a shine is stored, the next colouring on every update.

**Gives** text or nil: the colouring's name; null for none.

#### `self:drain_flash_shade(suit)`

The flash of something draining her: its bright colouring on one update and her suit's on the next, turn about, for as long as it holds her.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit` | text | The colouring of the suit she is seen in, shown on every other update. |

**Gives** text or nil: the colouring for this update; null where nothing drains her.

#### `self:hurt_flash_shade(hurt_count, suit)`

A hurt's flash, from the count the hurt stood at: through its coloured counts the hurt's colouring and her suit's show turn about, the hurt's on the odd counts; nothing before or after.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_count` | whole number | How many updates the hurt had been counted for; none where she is not hurt. |
| `suit` | text | The colouring of the suit she is seen in, shown on the even counts. |

**Gives** text or nil: the colouring's name; null for none.

#### `self:look_after_shown(shot_held)`

What is looked at once she has been shown: energy found lost since the last look starts a hurt if none is running (a knockback has started its own by then, on thrown), and the charge's sound, if armed, is asked for again while the attack is still held, as `input` holds it: the input of the update she is shown on.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_held` | boolean | Whether a shot is held on that update. |

#### `self:hold_away_from_wall()`

Notes that the jump off a wall the scheme asked for launched her away from it, the way she now faces: the scheme holds that way for her for a while, from what it is told of her on the next update.

#### `self:is_charged_for_special_attack()`

Whether her beam is the weapon she last fired by, charged as far as its special attack asks for.

**Gives** boolean.

#### `self:can_throw_spread()`

Whether she can throw a spread of bombs: she can lay bombs and none of hers is out, a Power Bomb as much as a bomb.

**Gives** boolean.

#### `self:situation_of(held_to_cartridge)`

What the control schemes are given of her as she stands now, with play held to the cartridge's where `held_to_cartridge`: asked as each update's input is read, and as her update begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_to_cartridge` | boolean | Whether play is held to the cartridge's. |

**Gives** something of the game's own, to keep and to give back: how she stands.

#### `self:take_item_commands()`

What the scheme tells her of her items is taken. In another's hands by now, or looking through her scope unless play is held to the cartridge's, she takes none of it, and the controls are told so.

#### `self:begin_crystal_flash_colouring()`

A crystal flash's colouring of her begins.

#### `self:finish_crystal_flash_colouring()`

The crystal flash is done, and its colouring ends at the end of the update after.

#### `self:power_bomb_blast_ended(bomb)`

A power bomb of hers has ended its blast as this update opens: a crystal flash may start this update, if she lies exactly where it lies, and her sounds are then asked for again. The bomb waits to be told. Beneath a message, on an update she does not play, the flash is offered at once, by what was held on the last update she played, as the cartridge offers it whatever the game is doing; nothing is asked for again then.

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb` | power_bomb | The bomb, still in the room until it is told whether a flash takes it. |

#### `self:crystal_flash_blast_ended()`

The blast a crystal flash of hers started has ended: her sounds are asked for again, unless it ended beneath a message, and no flash is offered.

#### `self:begin_crystal_flash_blast()`

The rise of her crystal flash is done: the flash's own blast begins where she has risen to, and the power bomb's hold is let go.

#### `self:give_up_crystal_flash_blast()`

A crystal flash that ends before its rise is done lets the bomb kept for it go.

#### `self:resume_sounds_after_blast()`

As a blast ends, the sounds it turned away are asked for again.

#### `self:start_crystal_flash_if_offered()`

Starts a crystal flash if a power bomb's blast ended where she lies as this update opened, as the cartridge offers one only then; she may be doing anything. Her sounds are then asked for again, by what she is doing once the flash has been offered: a flash begun from a spin asks for the charge's sound, not the spin's.

#### `self:offer_crystal_flash(bomb)`

Offers her the crystal flash as `bomb`'s blast ends: it starts if she lies exactly where the bomb lies and may start one, and otherwise the bomb leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb` | power_bomb | The bomb, by the whole pixel it lies at; kept for the flash's own blast if one starts. |

#### `self:suit_divisor()`

What her suit divides damage by: a hit's, her ongoing damage's and a Metroid's drain.

**Gives** whole number.

#### `self:death_look()`

The look she shows while dying: the one she had as her energy ran out, whose pictures go on while play goes on beneath her death, until her death takes up its own pose.

**Gives** text.

#### `self:set_death_look(death_look)`

Sets it: the look she shows while dying: the one she had as her energy ran out, whose pictures go on while play goes on beneath her death, until her death takes up its own pose.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_look` | text | The look she shows while dying: the one she had as her energy ran out, whose pictures go on while play goes on beneath her death, until her death takes up its own pose. |

#### `self:settle_for_death()`

Her death's last pass of play is done, which the controls are told of: a hurt's flicker ends, and a knockback that carried her through that pass carries her no further.

#### `self:begin_death_pose()`

Her death takes up its pose, which she shows from now. A spin she died in has its sound stopped.

#### `self:show_death_colours(step)`

Shows a step of her death's colours: her suit's, in the suit she wears, and those of her body without it.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | Which step, by its place in her death's colours, from 0. |

#### `self:show_death_whiteout(step)`

Shows a step of her death's whiteout in her beams' colours, which whiten with everything about her.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | Which step, by its place in the whiteout, the same as the cover's about her. |

#### `self:is_drained()`

Whether she is drained now.

**Gives** boolean.

#### `self:can_stand_drained()`

Whether, drained, she has the strength to get up; false while she is not drained.

**Gives** boolean.

#### `self:pose_drained(pose)`

Puts her, drained, in a pose; she is left as she is while she is not drained.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose. |

#### `self:be_drained_in(pose)`

Leaves her drained in a pose: drained already she is put in it, and up again she is drained again, what she was doing going on moving her beneath it.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose. |

#### `self:let_go_from_beam()`

Lets her go from the beam that pinned her; she is left as she is while she is not drained.

#### `self:begin_drained_glow()`

Has her, drained, glow with every colour in turn, each held for an update.

#### `self:slow_drained_glow(most)`

Has each colour of her glow held an update longer, up to a most.

| Given | Written as | What it is |
| --- | --- | --- |
| `most` | whole number | The most updates a colour is held. |

#### `self:end_drained_glow()`

Ends her glow.

#### `self:pin_in_beam(can_stand)`

Pinned by a beam that drains her, as Mother Brain's great beam pins her (pinned), able to get up later as `can_stand` says. A crystal flash she is in is held off beneath it, and goes on as the beam lets her go, as the cartridge's beam sets her pose and holds her movement without taking the flash's.

| Given | Written as | What it is |
| --- | --- | --- |
| `can_stand` | boolean | Whether she has the strength to get up when Up is pressed, once she is let go. |

#### `self:let_fall_drained(can_stand)`

Lets her fall drained, on her knees with her feet where they were, as the cartridge's drained setup raises her by the difference of the two heights as it lets her fall, in the air as on the ground: as the giant Metroid's drain ends and as Mother Brain's beam lets her go, which come to the same setting of her pose. A shinespark's crash still playing out, or a crystal flash, goes on carrying her until her fall comes, as the cartridge's setup leaves her movement to the drained pose's own later command; a crash that ends first stands her up as any crash's end does, and a flash that has not ends there, its colouring kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `can_stand` | boolean | Whether she has the strength to get up when Up is pressed. A spark's crash takes no notice of it. |

#### `self:lose_one_to_drain(amount)`

Takes one of a count that holds any, as Mother Brain's beam drains her: one run below nought, as a crystal flash can leave it, is emptied, and the controls are told that it was, as the cartridge's drain puts the item away.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The count's name, one of her ammunition's. |

#### `self:be_shown_unplayed(shot_held)`

Shows her on an update she is not played on, as a door's waits and fades show her: what is looked at once she has been shown is looked at then too, by whether a shot is held on that update, and by how the last update she was played on began. So a spin that update ended has its sound's stop asked for again on every such update, as the cartridge asks it, and the first of a door's, on which sounds are still let in, puts it in the queue once more.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_held` | boolean | Whether a shot is held on that update, as the controls say. |

#### `self:stop_ended_sounds(shot_held)`

As the cartridge does once she has been shown: on the update her boost ends the speed booster's sound is stopped, and on the update a spin or a wall jump ends the spin's is. Quicksand that stops her momentum forgets the boost's sound without stopping it. The attack is as `input` holds it: the input of the update she is shown on.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_held` | boolean | Whether a shot is held on that update. |

#### `self:middle_of_block_step(distance)`

The middle of the block step a change of `distance` whole pixels ends in: where its first go is tried to.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far the body changes, in whole pixels; less than nothing for up. |

**Gives** whole number: how far it is, in whole pixels; less than nothing for up.

#### `self:hold_name()`

The name of how she holds her weapon, for her looks and the heights her shots leave from: her aim's, or, aiming level, how her arm is held where that has pictures of its own. In a jump steering the way she faces it is "moving"; in a jump or a fall with the attack held, or once it has been held in a run, "arm_out"; in a plain fall that has reached its fast-fall speed, "fast". Seized, it is the grab's own.

**Gives** text.

#### `self:keep_running_arm()`

Keeps whether she runs with her arm held out, as the cartridge's running poses do: the attack held with her aim level takes the pose up, and it is kept, whether or not the attack is still held, until the run ends or aims another way.

#### `self:carry_knockback_on(left, counted_this_update)`

Takes on what is left of the knockback a damage boost was counting as she leaves the boost. It goes on counting at the end of each of her updates, and as it runs out her rise is over, whatever she is doing by then. `counted_this_update` says the boost has counted this update of it already, as one that is let go has and one left by landing has not: it is then next counted on the update after.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number of updates left | The updates of the knockback still to come; one that is over leaves her none to carry. |
| `counted_this_update` | boolean | Whether this update is among those already counted off it. |

#### `self:end_carried_knockback()`

Ends what she carries of a knockback she left a damage boost with, as a shinespark's windup ends a knockback.

#### `self:carried_knockback_ends_now()`

Whether the knockback she carries runs out as this update ends: its last update is this one, not yet counted.

**Gives** boolean.

#### `self:knockback_is_handed_back()`

Whether a knockback she left for a damage boost is still the one she is in. Its movement went back to her pose, but, as the cartridge has it, only its time running out finishes it (or a shinespark's windup, which ends any knockback). Until then no hit knocks her back: a hit's time becomes the time it has left.

**Gives** boolean.

#### `self:note_refill_ended()`

A refill from her reserves has ended as this update begins: she is her own again on it.

#### `self:looks_for_knockback_end()`

Whether the end of a knockback she carries is looked for on this update: on an update of her own, and not while she is refilled from her reserves nor on the update that refill ends on. The cartridge's refill does not run the part of her update that finishes a knockback, though the knockback's time is counted through it; so its last update waits, and a hit taken before she is next her own gives it a hit's time to run again.

**Gives** boolean.

#### `self:grapple()`

Her grapple beam, when her scene gives her one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:line_is_out()`

Whether her grapple beam's line is out.

**Gives** boolean.

#### `self:xray_is_open()`

Whether her X-ray scope's beam is open.

**Gives** boolean.

#### `self:line_holds()`

Whether her grapple beam's line has hold of something.

**Gives** boolean.

#### `self:drop_from_line()`

Has her grapple beam drop her, where she has one.

#### `self:flare()`

The flare at the end of her arm cannon while she holds a charge.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:xray()`

Her X-ray scope, when her scene gives her one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:suit_light()`

The light that puts a suit on her as she collects it, which her scene must give her: it says how long collecting one lasts.

**Gives** something of the game's own, to keep and to give back.

#### `self:visual()`

How she is drawn, when her scene gives her a picture.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:head_turn()`

Where her head is in the turn her picture shows (head turn); null while it shows none.

**Gives** number or nil.

#### `self:parts()`

Her parts, as her scene gives them: found by name the first time any is asked for, and kept, as they never change. Each was found by its name every time it was asked for, several times an update, a Godot path made from the name each time.

**Gives** something of the game's own, to keep and to give back.

#### `self:pour_reserves(most)`

Pours up to `most` of her reserves into her energy, one update's worth of the pouring she is made to do by hand. As the cartridge has it, the pouring that fills her or runs them out leaves them empty, and what they lacked of a whole pouring comes back off her energy. Where her reserves keep the rest (reserves keep the rest), she is given no more than she needs and they keep what is left, and the pouring is over on the first update that gives her nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `most` | whole number | The most poured on one update. |

**Gives** one of "poured", "over": whether something was poured with more to follow, or the pouring is over.

#### `self:end_momentum_turning_in_spin()`

Ends her momentum as a spin turns her, and her boost with it, the dash added into her speed already ($91:DE53).

#### `self:be_released()`

Lets her go as Draygon does: standing.

#### `self:passes_through(enemy, downward)`

Whether she passes through an enemy that would stop a move of hers. The cartridge's never does.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | What stands in her way. |
| `downward` | boolean | Whether the move goes down. |

**Gives** boolean: whether she does.

#### `self:strikes(kind)`

Whether her body is an attack of a kind now.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | text | The kind, one of hit kinds. |

**Gives** boolean: whether it is; not where her data gives her no such power.

#### `self:strike(kind)`

Makes her body an attack of a kind for this update, where her data gives her that power.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | text | The kind, one of hit kinds. |

**Gives** boolean: whether her data does.

#### `self:begin_stage(stage)`

Has her count so many completed strides at a stage of her boost before the stage is done, beginning now.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The stage, from 0. |

#### `self:step_roll()`

Moves the spring ball's roll on the ground on by one update where it counts as a run ($90:F6A0, $90:F6DA): each picture lasts three updates less her dash's whole pixels, seven under water without the gravity suit, at least one; it holds while her own speed across has no part of a pixel; and each roll completed counts as a stride of a run toward her boost.

#### `self:roll_picture_length()`

How long a picture of the spring ball's roll lasts now.

**Gives** whole number.

#### `self:scope_withheld()`

Whether something that has hold of her keeps her from her scope, as the giant Metroid does while it drains her.

**Gives** boolean.

#### `self:set_scope_withheld(scope_withheld)`

Sets it: whether something that has hold of her keeps her from her scope, as the giant Metroid does while it drains her.

| Given | Written as | What it is |
| --- | --- | --- |
| `scope_withheld` | boolean | Whether something that has hold of her keeps her from her scope, as the giant Metroid does while it drains her. |

#### `self:scope_starts(input)`

Whether the X-ray scope starts on this update, asked of a Samus who stands, runs, crouches or is stopped by a wall: she is told to look through it (use xray); time is not held still, as the cartridge's run handler takes the scope up only while it runs; she was so on her update before as well; she is not settling from a landing, nor moving up or down; her grapple beam is put away; nothing that has hold of her withholds it; and no power bomb's blast is under way.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** boolean: whether it does.

#### `self:take_up_scope()`

The scope taken up: she looks through it, unless its beam is still open from before, left on its course or stranded beneath her own control, when taking it up only finishes that beam, as the cartridge's second setup under direct G-Mode does, and she goes on as she is.

**Gives** xray_state or nil: the state she looks through it in; null where she goes on as she is.

#### `self:stand_up_as_the_scope_ends()`

Stands her up as the scope ends that held time still about her own control: a crouched body is left for the crouch, in the scope's state or out of it, and anything else for standing, at once, as the cartridge's end of the scope puts her pose and her movement at rest whatever she was doing (the stand-up glitch), and leaves her speeds as they are. She takes the form outright, her feet where they were and no room felt for it, as the cartridge's end of the scope lifts her middle by as much as the new pose is taller.

#### `self:keep_what_shot_places_hold()`

Has each of her shot places keep the part of a pixel across of what holds it now, for the next shot to take the place: asked as her shots are all cleared at once, when a room is left and when an elevator takes her.

#### `self:start_from_shot_places(weapon, shots)`

Has each shot just fired use up what its place kept, and starts a beam fired straight left a pixel further left unless its place kept enough of a pixel for the move at the muzzle to stay within it.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | something of the game's own, to keep and to give back | What was fired; one whose shots hold none of these places changes nothing. |
| `shots` | table, a list of shot | What the firing launched, at the muzzle still. |

#### `self:special_attack_shots()`

The special attacks, by the one beam she must carry for each: the data file of the shot of its four lights.

**Gives** table of text by text.

#### `self:special_attack_trail_shots()`

The special attacks whose last two lights are shots of their own, by the beam: the data file of that shot.

**Gives** table of text by text.

#### `self:special_attack_beam()`

The beam whose special attack she can let loose: she must carry just one of the wave, ice, spazer and plasma beams. Null when she carries none of them or more than one.

**Gives** text or nil: the beam's name; null for none.

#### `self:let_loose_special_attack(beam)`

Spends a power bomb on a special attack, as the cartridge spends it before the attack is tried, and puts the attack's lights out: the charge is forgotten when they go. With none to spend the attack is had for nothing, as the cartridge's count stops at nought; with none left the last of them is used, whether or not the lights went.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam` | text | The one beam she carries, as special attack beam gives it. |

#### `self:put_out_special_attack(beam)`

The special attack of `beam` puts its four lights out about her, each taking the place of its part among her shots: an attack with a trailing pair lets its last two loose as that shot. It sets her wait to that of her beams' charged shot and sounds. False, and nothing put out, where its kind is refused while a light of its own holds the first place (refused by).

| Given | Written as | What it is |
| --- | --- | --- |
| `beam` | text | The beam whose attack it is, a key of special attack shots. |

**Gives** boolean: whether it was put out.

#### `self:wall_jump_look()`

The look of the wall jump she is in, the spin it has gone into once its launch has been shown; null with no wall jump under way.

**Gives** text or nil.

#### `self:spin_sound()`

The sound of the spin she is in, as the cartridge picks it to ask for again; null when she is in none. A spin jump's is its look's. A wall jump's is the plain spin's through its launch, and from then on that of the spin it went into.

**Gives** text or nil.

#### `self:strike_in_wall_jump()`

A wall jump's body is an attack once its spin is shown, from the update after its launch has run out: the screw attack's where it went into that spin, else the charged spin's where her charge has reached it, whether it went into the plain spin or the space jump's. Its launch is harmless, charged or not. The cartridge's wall jump says so as its movement begins, by how far its pictures have got.

#### `self:body_breaks_bomb_block(power, active)`

Whether her body breaks a block a bomb breaks (body breaks).

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | text | What makes her body an attack, by its name. |
| `active` | boolean | Whether it does now, as her movement left it. |

**Gives** boolean: whether it does.

#### `self:count_wall_jump()`

Counts her wall jump on by one update, as her update ends. As its launch runs out the spin it goes into is chosen, once: the plain one with her head under a liquid and no gravity suit, else the screw attack's, else the space jump's, by what is switched on.

#### `self:restart_wall_jump_spin()`

Play resuming in a wall jump puts her in a spin from its first picture, as the cartridge's handler for a wall jump as play resumes sets her picture whatever it was ($91:E633, $91:E894): the screw attack's spin with the screw attack on (picture 23), else the plain spin (picture 3), whatever else is switched on or wherever she is. So a launch is cut short, a space jump's spin turns plain, and one switched on or off on the pause's pages follows it. The handler sets only her picture, so that picture is held for what the one showing had left. From her next update the spin strikes, glows and sounds as one gone into from the launch does ($90:A734).

#### `self:respin()`

VARIA's respin: a fresh press of jump in a plain jump or a fall starts a spin. Off by default.

**Gives** boolean.

#### `self:speedkeep()`

VARIA's speedkeep: a landing with speed across runs on at that speed. Off by default.

**Gives** boolean.

#### `self:infinite_space_jump()`

VARIA's infinite Space Jump: no window of falling speed for the Space Jump. Off by default.

**Gives** boolean.

#### `self:turn_aiming_down()`

Turning in the air with down held: falling aiming straight down, or with the arm out, down held with the way behind turns Samus, where the cartridge's falls on the way she faces. On by default.

**Gives** boolean.

#### `self:let_fall_updates()`

How many updates the cartridge's drained collapse, begun on its third picture as she is let fall, takes to bring her fall, facing left and facing right: what something else carrying her meanwhile has to end in for her to be taken back from it, and how long one let fall on her knees is held still (let fall drained).

**Gives** whole number: how many updates.

#### `self:give_hyper_beam()`

Gives her the hyper beam: her beam becomes it, with the charge, wave and plasma beams on and the others off. Her charge is kept as it stands, as the cartridge keeps it, until her flare, which the hyper beam counts back from where it stands, has counted its fast ring of sparks back onto its first picture (samus flare).

#### `self:at_rest_from_scope()`

The state she is left in as the scope lets go: crouched if she crouched, else at rest.

**Gives** player_state: the state.

#### `self:crystal_flash_starts()`

Whether a crystal flash can start, as a power bomb's blast ends where she lies: she is asked for one, she is moving neither up nor down, her energy is low, her reserves are empty, and she has enough of every ammunition. What she is doing does not matter.

**Gives** boolean: whether it is so.

#### `self:fly_from_line()`

Moves her through one update of the flight, and says whether it is over: a rise gravity has slowed past rest becomes a fall from rest, and the flight is over, though this update of it is still played; her speed across always slows, and slowed past rest it is at rest; and only a free move upward keeps the flight for another update. A rise at rest is no move upward: the cartridge moves her down by nothing ($90:9127, $90:9440), which ends it.

**Gives** boolean: whether it is so.

#### `self:moonwalk_aim(angle_down_first)`

Her aim in a moonwalk: diagonally as the angle actions ask, level with neither. With both held the one tested first wins: as the cartridge has it, angle-down as a moonwalk is taken up and while she faces left, angle-up while she faces right.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle_down_first` | boolean | Whether angle-down wins where both are held. |

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down": the aim.

#### `self:spin_look()`

The spin she takes up now: the plain one wholly under a liquid that hinders her, else the screw attack's, else the space jump's, by what is switched on.

**Gives** text: "screw_attacking", "space_jumping" or "spin_jumping".

#### `self:faces_wall_within_reach()`

Whether she, spinning, faces a wall within reach of a jump off it, as a move across toward it would find, tried and not made: what a scheme commands the touch controls' wall jump by. Nothing of her is changed by it, as her own feel for the wall changes her, which finds the wall she jumps off.

**Gives** boolean: whether it is so.

#### `self:fall_from_front_view()`

Lets her fall from rest out of the front view, for a movement that goes on beneath it and finds no ground: she faces right, as the cartridge's fall faces left only out of a pose that does, and the front view faces neither way.

**Gives** falling_state: the fall.

#### `self:has_stored_shine()`

Whether she has a shine stored.

**Gives** boolean.

#### `self:reads_as_holding_shine()`

Whether she reads as holding a shine, as a jump into a windup and her body's flicker test it: a stored shine, or a crystal flash's colouring still showing, or what is left of a spark's glow standing uncounted, both of which the cartridge keeps in the stored shine's timer. A finished flash's colouring, ending, is not: the cartridge's finish clears that timer on the update it lets her go.

**Gives** boolean.

#### `self:spends_shine(stance)`

Whether taking up `stance` in a jump spends a stored shine on a shinespark: aiming level with her arm at rest, aiming up, or aiming diagonally up.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance` | something of the game's own, to keep and to give back | How she aims and holds her arm in the jump. |

**Gives** boolean: whether it does.

#### `self:store_shine()`

Stores a shine, as crouching at full boost does.

#### `self:count_stored_shine()`

Counts the stored shine's time down, once an update, and asks for its sound a while after it is stored. As on the cartridge, neither is done while a drained Samus glows, nor on the update a charged shot's or a hyper shot's glow ends and her suit is shown again.

#### `self:spend_shine()`

Ends the stored shine, and with it any crystal flash's colouring that read as one: used up by a shinespark or a crystal flash, or ended as the X-ray's colouring of her takes their place.

#### `self:is_boosting()`

Whether the speed booster has brought her to full speed: she is boosting.

**Gives** boolean.

#### `self:boost_stage()`

How far through the speed booster's stages she is: 0 before the first is done, up to the last when boosting.

**Gives** whole number.

#### `self:stride_picture()`

The picture of her running stride she is at, counted from nought: the stride the boost is counted by, each picture lasting as her dash and the boost's stage have it.

**Gives** whole number.

#### `self:stride_shown_in(steps)`

Which of `steps` pictures shows her stride now, where a timeline draws the one stride in a number of its own, as a mod's may: the one as far through them as she is through the stride play counts, so that a foot comes down where play has it at every pace. Drawn in as many as play counts, it is stride picture. Nothing in play reads it.

| Given | Written as | What it is |
| --- | --- | --- |
| `steps` | whole number | How many pictures the stride is drawn in, one at least; more than it lasts updates, some are passed over. |

**Gives** whole number: the picture, from 0.

#### `self:begin_stride_picture(picture, updates)`

Takes her stride to a picture, to last so many updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | Which picture of the stride, from 0. |
| `updates` | whole number | How many updates it lasts, her slowing among them. |

#### `self:full_boost_stage()`

The last stage of the boost: the one at which she is boosting.

**Gives** whole number.

#### `self:boost_fully()`

Brings her straight to full boost, as a shinespark does.

#### `self:end_boost()`

Ends her boost.

#### `self:step_footsteps()`

Asks for her footsteps' sound on the last update of each picture of her stride that brings a foot down, as the cartridge does: not in a boss's room, not while she holds a shine as the game's tests see it, not once the boost is at its full stage, and not while a scene is showing her. The request counts among the sounds waiting whether or not it is heard.

#### `self:step_stride()`

Moves her running stride on by one update. The speed booster's boost is counted in strides: each one completed with momentum and the dash held counts one off the stage she is at, and with none left the stage is done. How long each picture of the stride lasts depends on what carries her, so the stages come quicker as they go.

#### `self:count_completed_stride()`

Counts a completed stride toward the boost, and says how long the first picture of the next lasts before her slowing. The boost is counted in strides: each one completed with momentum and the dash held counts one off the stage she is at, and with none left the stage is done.

**Gives** whole number: how many updates it lasts.

#### `self:pace_as_boost_begins(admitted, waiting)`

The stage at whose pace her stride starts again as her boost begins: as many as the sounds the echo's request found waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `admitted` | boolean | Whether the echo's sound is to be heard, and was not turned away. |
| `waiting` | whole number | How many sounds it found waiting. |

**Gives** whole number: the stage, from 0; one past the last where as many sounds waited as there are stages.

#### `self:stride_picture_updates(picture)`

How many updates a picture of her stride lasts now: by her dash and the boost's stage while her movement left her momentum, and otherwise its own length, each slowed as she is. As the cartridge animates her before it answers her input, a run whose input asks nothing, which ends her momentum, is timed as she moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | Which picture of the stride, from 0. |

**Gives** whole number: how many updates.

#### `self:stride_slowing()`

The updates added to each picture of her stride that follows another: as many as her pictures are then held longer, by the liquid she is in or by what clings to her, as the cartridge adds its delay to every picture of her animation.

**Gives** whole number.

#### `self:show_suit_put_on()`

The suit being put on is seen on her from now, as its light shows it.

#### `self:has_suit(suit)`

Whether a suit is hers, or held back until its light shows it.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit` | text | The suit's equipment name. |

**Gives** boolean: whether it is.

#### `self:suit_item_picture()`

The picture the item the suit being put on came from showed as she took it; none where it came from no item in the room. Kept for the light's look, which may show it again once the item is gone.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_suit_item_picture(suit_item_picture?)`

Sets it: the picture the item the suit being put on came from showed as she took it; none where it came from no item in the room. Kept for the light's look, which may show it again once the item is gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit_item_picture` | something of the game's own, to keep and to give back; may be left out | The picture the item the suit being put on came from showed as she took it; none where it came from no item in the room. Kept for the light's look, which may show it again once the item is gone. |

#### `self:suit_being_put_on()`

The suit that is hers but not yet seen on her, by its equipment's name; empty when none is.

**Gives** text.

#### `self:waits_to_announce_suit()`

Whether she is still held for the suit's item, held until the suit is on: asked each update from the light going out, it counts the light's wait after it (message after) and announces the item as the wait runs out. No when no item is held.

**Gives** boolean: whether she is.

#### `self:announce_suit_now()`

Announces the suit's item held until it was on, at once, if one is held.

#### `self:turn_to_face_forward()`

What the cartridge's turn to face the screen where she stands does to her place, once she has the front view's form (taken with no feeling for room, as the cartridge sets the front pose outright): unless the body she had was the front view's already, she is lifted three pixels, whatever is above her, and the view takes her to have stood there. Her body keeps the shape it had until her next update, so it still says which she had. The states in which she turns so call it as they are entered.

#### `self:orbit_travel()`

How far a crash's echoes have turned about her, which one crash leaves for the next.

**Gives** something of the game's own, to keep and to give back.

#### `self:followers()`

Those that go by what happens to her: the controls, which find her as she comes into a room, and the achievements. She tells each of them and asks nothing of any.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:is_spin_jumping()`

Whether she is in a spin jump.

**Gives** boolean.

#### `self:is_spinning_in_the_air()`

Whether she spins in the air: in a spin jump, or off a wall.

**Gives** boolean.

#### `self:hears_item_selected()`

Whether a change of the item selected sounds now: not while she spins in the air, looks through the scope or has the grapple's line out.

**Gives** boolean.

#### `self:can_be_carried_off()`

Whether a claw that carries its catch off can take hold of her now: not while she spins, is on the grapple beam (swinging, held in place by it or against a wall by it), is thrown back by a hurt, or is seized already.

**Gives** boolean.

#### `self:stands_at_rest()`

Whether she stands at rest: standing, facing a side or forward.

**Gives** boolean.

#### `self:is_space_jumping()`

Whether she is in a spin jump that sounds as a space jump.

**Gives** boolean.

#### `self:show_beam_colours_on(thing, shown)`

Shows her colours, as they stand, on something that is not hers, or takes them back from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `thing` | something of the game's own, to keep and to give back | What draws the picture. |
| `shown` | boolean | Whether it is shown them; otherwise they are taken back. |

#### `self:power(name)`

The body power of the given name, or null when her data gives her none of that name.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The power's name in her data, one of hit kinds. |

**Gives** something of the game's own, to keep and to give back or nil: the power; null for none.

#### `self:shows_echoes()`

Whether her echoes are shown: not in a shinespark a look shows in the game's place.

**Gives** boolean.

#### `self:medium_last_entered()`

The medium she was in as her last update ended: that of the liquid her feet were then in, whatever her suit makes of it, or air. The cartridge remembers it as her animation runs, and her space jump reads it.

**Gives** something of the game's own, to keep and to give back.

#### `self:body_as_move_down_began()`

Her body as the cartridge's blocks find it as her move up or down meets them: as the first of this update's began, before whatever it and the change of pose a landing makes do to her, as the cartridge reads her place and her half-height as of then ($90:E6B0, $90:EC22); as it is on an update she makes none.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:y_as_move_down_began()`

Where she was up and down as the first move up or down of this update began (body as move down began).

**Gives** number.

#### `self:moves_as_airborne()`

Whether what she is doing is one of the cartridge's movements of the air, which is not whether anything lies under her: a jump, a spin, a fall, a wall jump, the flight out of a swing on the grapple beam, and the ball off the ground. Thrown by a bomb she is as she was thrown (moves as airborne). Thrown back by a hurt or boosted by one, turning about in the air, changing her posture, on the grapple beam, or in any of her special moves she is not, wherever she is. What chooses by her movement and not by her place, as Mother Brain chooses her attacks, asks this.

**Gives** boolean.

#### `self:asks_another_pose(asked?)`

Whether this update's input, which asked `asked` of the state she is in, asks her for a pose other than the one she is in: another state, the same one aiming another way, or a taller form her crouch had no room for, which is asked for all the same. Input that asks for nothing asks for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | player_state; may be left out | What the input asked for; null for nothing, her own state where it goes on. |

**Gives** boolean: whether it does.

#### `self:cap_view_after_placing()`

Has the view take her to have moved no more than placed view cap each way on this update, once something has put her where she now is: the view follows the placement by that much and its one pixel more.

#### `self:cap_view_as_held()`

Holds the view to following her by placed view cap and its one pixel more, each way, once a Yapping Maw or Draygon has placed her, as the cartridge's cap for those two does: where she stands that far or further from where the view takes her to have stood, she is taken to have stood that far off, on the side she moved toward, past her and not behind her. Only the distance reaches the view, which goes the way she went; the side decides which of the two parts of a pixel is taken from the other. A view that has tracked nothing since it was placed is left as it is.

#### `self:launch_shinespark(across, down)`

Launches her in a shinespark at once, whatever she is doing, with no shine stored needed and no windup: she first moves in it on her next update. A shine she has stored is spent. The way she faces is left as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way she flies across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way she flies up or down: -1 up, 0 neither. |

#### `self:first_shot_stands()`

Where what holds the first of her shots' places stands, a shot or what a shot left there, and the room's corner when nothing holds it. The cartridge's Metroids, struck by a shot or a bomb, are pushed away from here, and not from what struck them.

**Gives** x: number, y: number.

#### `self:highest_shot_stands(flying_only)`

Where what holds the highest of her shots' places that holds anything stands; null when none does. The cartridge's pirates watch that one alone, and look no lower when it is far off: a walking pirate counts a shot and what a shot left, a ninja only a shot still flying (`flying_only`).

| Given | Written as | What it is |
| --- | --- | --- |
| `flying_only` | boolean | Whether a place held only by what a shot left behind it is passed over. |

**Gives** x: number or nil, y: number or nil: the place; null for none.

#### `self:clear_shot_place(place)`

Empties one of her shots' places, counted from nought: what holds it is gone with no ending of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | The place, from 0. |

#### `self:shot_places()`

The numbered places her shots hold.

**Gives** something of the game's own, to keep and to give back.

#### `self:shots_pool()`

The pool her beams, missiles and super missiles share their places in.

**Gives** text.

#### `self:in_a_jumps_pose()`

Whether she is in a jump's or a fall's pose: jumping, falling, or thrown upright by a bomb, which keeps her jump's pose.

**Gives** boolean.

#### `self:is_angle_held(input)`

Whether `input` asks for an aim that is not one of the directions: either angle, or up.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on an update. |

**Gives** boolean: whether it does.

#### `self:next_run_pose(already_running)`

The pose she runs in next: as she aims; else with her arm out once she has fired, for as long as she runs on without aiming; a run just begun has not fired yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `already_running` | boolean | Whether she was running on the update before. |

**Gives** one of "plain", "firing", "aimed_up", "aimed_straight_up", "aimed_down": the pose.

#### `self:first_jump_aim(from)`

The aim of the first pose of a jump from the ground, as the cartridge chooses it on the press: from standing, up with up held, else diagonally up with the angle-up action or aiming up held, else diagonally down with the angle-down action held, else level; from anything else, level.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | What she jumps from. |

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down": the aim.

#### `self:hold_hurt_for_spark()`

A flying shinespark holds a hurt at its own count: none is heard while it flies, nor colours her.

#### `self:end_hurt()`

A shinespark's windup and its crash end a hurt.

#### `self:count_hurt()`

Counts a hurt on, once an update, just before her colours are chosen, and says the count it stood at, which her colours read for its flash (none with no hurt): on its count of the sound she is heard to be hurt; the count it reaches for recovery asks again for the sound the hurt cut short; and it ends on reaching its last. While a suit is being put on it is not counted, as nothing but the suit colours her.

**Gives** whole number: the count it stood at.

#### `self:recover_sound_after_hurt()`

Asks again, at the priority that gives way late, for the sound a hurt cut short: her spin's while she spins, or else arms the charge's sound to be asked for again where a charge has begun to sound and the attack is held; with her grapple beam out, the grapple's own sound and nothing else. A wall jump asks for neither: which of the spin's sounds is its own is not kept.

#### `self:reconcile_after_pause()`

What follows, as a pause ends, from what was switched on or off on its pages. Her beams show the colours of those now switched on. With the speed booster switched on, a run that has its momentum and no boost begun begins one; with it switched off her boost and her run's momentum end and her echoes are gone at once. With the spring ball switched either way, the ball is taken to be on the ground where it is.

#### `self:forget_moves_shots_take()`

Clears the record of her moves that a shot takes its share of her speed from, as the cartridge does once her shots have been fired and have moved, before the enemies act ($90:EB05). It is cleared as she comes to move; what becomes a shot of hers on an enemy's turn before that, turned another way, has it cleared first, and so takes nothing of her movement. Not while her reserves refill her or she is dying: the cartridge clears it only where it handles her firing, which it does not then (it does under the X-ray scope), so what her last moves recorded is still there for the first shot afterwards.

#### `self:show_new_beam_colours()`

Shows the colours of the beams she has switched on, if she owns a beam she did not when this last looked.

#### `self:choose_own_state(current)`

What this update's input asks of the state she is in where she answers it in a way of her own; null to leave the asking to the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state she is in. |

**Gives** player_state or nil: the state asked for; null for none of her own.

#### `self:keeps_landing_aim(current)`

Whether she keeps, on this update, the aim she landed in: she is settling from a landing she came down aiming up or diagonally in, and nothing is held that the landing's pose answers (no direction, no aim, no fresh jump and no fresh press of down; the attack alone is nothing to it), as the cartridge's aimed landings keep their aim until they end in the aimed stand. On the update the landing's own end falls the standing state asks nothing of her aim itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | What she is doing; only a stand still settling keeps an aim so. |

**Gives** boolean: whether she does.

#### `self:raised_by_dash(speed, off_wall)`

A jump's launch speed raised by her dash (launch speed).

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The jump's own speed up. |
| `off_wall` | boolean | Whether she jumps off a wall, and not off the ground. |

**Gives** number: the speed up, in pixels an update.

#### `self:grapple_asked(input)`

Whether she is told to fire the grapple's line: pressed afresh on this update or kept from the one before, as the cartridge's line, out of reach of the pose a press found her in, as a turn's, fires on the next update if her pose then lets it. A line out takes no second press.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** boolean: whether she is.

#### `self:grapple_asked_afresh(input)`

Whether she is told to fire the grapple's line by a press of this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** boolean: whether she is.

#### `self:is_moonwalk_jump_turn(state)`

Whether `state` is the turn a moonwalk made with the jump.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | What she is in, or was: only that very turn is, not another like it. |

**Gives** boolean: whether it is.

#### `self:handed_way()`

The way the shot handed to the turn she is in leaves; none when she is in no such turn.

**Gives** facing: one of "left", "right" or nil, aim: one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `self:note_elevator_stand(under_left, under_top, under_width, under_height)`

Her step down was stopped over `under`, the row of pixels beneath her feet: when what stopped it first is the blocks an elevator rests on, she has stood at its door, which the elevator hears of on its next turn. Her blocks are tried from the left on an even update and from the right on an odd one.

| Given | Written as | What it is |
| --- | --- | --- |
| `under_left` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |
| `under_top` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |
| `under_width` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |
| `under_height` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |

#### `self:stand_up_refused(to)`

Whether a crouch the input asked to carry on, `to`, is a stand-up refused for want of room: a fresh press of up, or the way she faces held, asks a crouch to stand.

| Given | Written as | What it is |
| --- | --- | --- |
| `to` | player_state | What the input leaves her in; anything but a crouch was not refused so. |

**Gives** boolean: whether it is.

#### `self:silence_low_energy_warning()`

Turns the low-energy warning off and stops what sounds on its channel, as a save station that fills her does as it begins (save refill): while her energy is still low the warning starts again on her next update.

#### `self:grapple_origins()`

Where the grapple beam starts from her place, in pixels: by stance, facing and aim, as shots do.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_grapple_origins(grapple_origins)`

Sets it: where the grapple beam starts from her place, in pixels: by stance, facing and aim, as shots do.

| Given | Written as | What it is |
| --- | --- | --- |
| `grapple_origins` | something of the game's own, to keep and to give back | Where the grapple beam starts from her place, in pixels: by stance, facing and aim, as shots do. |

#### `self:flare_places()`

Where the flare at the end of her arm cannon lies from her place: by stance, facing and aim, and while she turns by the aim the turn holds.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_flare_places(flare_places)`

Sets it: where the flare at the end of her arm cannon lies from her place: by stance, facing and aim, and while she turns by the aim the turn holds.

| Given | Written as | What it is |
| --- | --- | --- |
| `flare_places` | something of the game's own, to keep and to give back | Where the flare at the end of her arm cannon lies from her place: by stance, facing and aim, and while she turns by the aim the turn holds. |

#### `self:flare_turning_places()`

Where that flare lies from her place while she turns, by how the turn holds her arm: "up", "neutral" or "down".

**Gives** something of the game's own, to keep and to give back.

#### `self:grapple_flare_places()`

Where the grapple's flare lies from her place, and so where its line is laid from: by stance, facing and aim.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_grapple_flare_places(grapple_flare_places)`

Sets it: where the grapple's flare lies from her place, and so where its line is laid from: by stance, facing and aim.

| Given | Written as | What it is |
| --- | --- | --- |
| `grapple_flare_places` | something of the game's own, to keep and to give back | Where the grapple's flare lies from her place, and so where its line is laid from: by stance, facing and aim. |

#### `self:shot_heights()`

How many pixels higher than her places say her arm is held, by her look, or by her look and her hold with "_" between.

**Gives** table of whole number by text.

#### `self:bombs_held_off()`

What is left of the hold a shot of hers put on her own bombs.

**Gives** whole number of updates left.

#### `self:set_bombs_held_off(bombs_held_off)`

Sets it: what is left of the hold a shot of hers put on her own bombs.

| Given | Written as | What it is |
| --- | --- | --- |
| `bombs_held_off` | whole number of updates left | What is left of the hold a shot of hers put on her own bombs. |

#### `self:bomb_throw_asked()`

The throw her bombs last asked for, which may still wait to be taken (bomb jump).

**Gives** bomb_jumping_state or nil.

#### `self:set_bomb_throw_asked(bomb_throw_asked?)`

Sets it: the throw her bombs last asked for, which may still wait to be taken (bomb jump).

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb_throw_asked` | bomb_jumping_state; may be left out | The throw her bombs last asked for, which may still wait to be taken (bomb jump). |

#### `self:bomb_throw_waiting()`

Where the bomb lay that asked to throw her while she was in another's hands, asked again as she is let go.

**Gives** x: number or nil, y: number or nil.

#### `self:set_bomb_throw_waiting(x?, y?)`

Sets it: where the bomb lay that asked to throw her while she was in another's hands, asked again as she is let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number; may be left out | Where the bomb lay that asked to throw her while she was in another's hands, asked again as she is let go. Across. |
| `y` | number; may be left out | Where the bomb lay that asked to throw her while she was in another's hands, asked again as she is let go. Down. |

#### `self:step_bubbles()`

The bubbles that rise where she steps running under water; none in the editor.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_step_bubbles(step_bubbles?)`

Sets it: the bubbles that rise where she steps running under water; none in the editor.

| Given | Written as | What it is |
| --- | --- | --- |
| `step_bubbles` | something of the game's own, to keep and to give back; may be left out | The bubbles that rise where she steps running under water; none in the editor. |

#### `self:bubble_wait()`

The updates left before another bubble may rise.

**Gives** whole number of updates left.

#### `self:set_bubble_wait(bubble_wait)`

Sets it: the updates left before another bubble may rise.

| Given | Written as | What it is |
| --- | --- | --- |
| `bubble_wait` | whole number of updates left | The updates left before another bubble may rise. |

#### `self:spread_wound()`

For how many updates she has been told to wind a spread of bombs up higher (bomb spread).

**Gives** whole number.

#### `self:set_spread_wound(spread_wound)`

Sets it: for how many updates she has been told to wind a spread of bombs up higher (bomb spread).

| Given | Written as | What it is |
| --- | --- | --- |
| `spread_wound` | whole number | For how many updates she has been told to wind a spread of bombs up higher (bomb spread). |

#### `self:ball_charge()`

Whether she carries a beam's charge in the morph ball, which the ball has yet to use up.

**Gives** boolean.

#### `self:set_ball_charge(ball_charge)`

Sets it: whether she carries a beam's charge in the morph ball, which the ball has yet to use up.

| Given | Written as | What it is |
| --- | --- | --- |
| `ball_charge` | boolean | Whether she carries a beam's charge in the morph ball, which the ball has yet to use up. |

#### `self:charge_sounds()`

Whether the sound of a charge she holds was asked for, and is hushed if the charge is let go with nothing fired.

**Gives** boolean.

#### `self:set_charge_sounds(charge_sounds)`

Sets it: whether the sound of a charge she holds was asked for, and is hushed if the charge is let go with nothing fired.

| Given | Written as | What it is |
| --- | --- | --- |
| `charge_sounds` | boolean | Whether the sound of a charge she holds was asked for, and is hushed if the charge is let go with nothing fired. |

#### `self:hyper_shot_counts()`

Whether a hyper shot's count runs: from the shot until her flare has counted its fast ring of sparks back onto its first picture (samus flare), the cartridge counts her as past every charge.

**Gives** boolean.

#### `self:set_hyper_shot_counts(hyper_shot_counts)`

Sets it: whether a hyper shot's count runs: from the shot until her flare has counted its fast ring of sparks back onto its first picture (samus flare), the cartridge counts her as past every charge.

| Given | Written as | What it is |
| --- | --- | --- |
| `hyper_shot_counts` | boolean | Whether a hyper shot's count runs: from the shot until her flare has counted its fast ring of sparks back onto its first picture (samus flare), the cartridge counts her as past every charge. |

#### `self:colours_field()`

Her colours, read as she is made ready and again as a sprite is taken up; null before.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_colours_field(colours_field?)`

Sets it: her colours, read as she is made ready and again as a sprite is taken up; null before.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours_field` | something of the game's own, to keep and to give back; may be left out | Her colours, read as she is made ready and again as a sprite is taken up; null before. |

#### `self:energy_at_last_check()`

Her energy when it was last looked at for a loss, after she was shown.

**Gives** whole number.

#### `self:set_energy_at_last_check(energy_at_last_check)`

Sets it: her energy when it was last looked at for a loss, after she was shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `energy_at_last_check` | whole number | Her energy when it was last looked at for a loss, after she was shown. |

#### `self:spark_glow()`

How many more updates the shinespark's glow lasts.

**Gives** whole number of updates left.

#### `self:set_spark_glow(spark_glow)`

Sets it: how many more updates the shinespark's glow lasts.

| Given | Written as | What it is |
| --- | --- | --- |
| `spark_glow` | whole number of updates left | How many more updates the shinespark's glow lasts. |

#### `self:spark_glow_counts()`

Whether the spark's glow is hers to show and count down: from a windup's beginning until the glow runs out. A spark that keeps its glow going after that counts nothing, as the cartridge counts the glow only while its colouring is hers and takes that colouring up only as a windup begins: one launched from a windup left standing longer than its glow lasts goes on setting the glow's time, and what its crash leaves of it stands.

**Gives** boolean.

#### `self:set_spark_glow_counts(spark_glow_counts)`

Sets it: whether the spark's glow is hers to show and count down: from a windup's beginning until the glow runs out. A spark that keeps its glow going after that counts nothing, as the cartridge counts the glow only while its colouring is hers and takes that colouring up only as a windup begins: one launched from a windup left standing longer than its glow lasts goes on setting the glow's time, and what its crash leaves of it stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `spark_glow_counts` | boolean | Whether the spark's glow is hers to show and count down: from a windup's beginning until the glow runs out. A spark that keeps its glow going after that counts nothing, as the cartridge counts the glow only while its colouring is hers and takes that colouring up only as a windup begins: one launched from a windup left standing longer than its glow lasts goes on setting the glow's time, and what its crash leaves of it stands. |

#### `self:shine_glow_place()`

Where the shine's glow stands in its colourings; the stored shine's and the shinespark's each start it over.

**Gives** whole number.

#### `self:set_shine_glow_place(shine_glow_place)`

Sets it: where the shine's glow stands in its colourings; the stored shine's and the shinespark's each start it over.

| Given | Written as | What it is |
| --- | --- | --- |
| `shine_glow_place` | whole number | Where the shine's glow stands in its colourings; the stored shine's and the shinespark's each start it over. |

#### `self:cycle_place()`

Where the screw attack's glow and the speed booster's stand in their colourings: one place for both, as the cartridge keeps one ($0ACE). A spin or a wall jump whose glow has not begun starts it over; the speed booster's goes on from wherever it finds it, and her momentum's beginning starts it over.

**Gives** whole number.

#### `self:set_cycle_place(cycle_place)`

Sets it: where the screw attack's glow and the speed booster's stand in their colourings: one place for both, as the cartridge keeps one ($0ACE). A spin or a wall jump whose glow has not begun starts it over; the speed booster's goes on from wherever it finds it, and her momentum's beginning starts it over.

| Given | Written as | What it is |
| --- | --- | --- |
| `cycle_place` | whole number | Where the screw attack's glow and the speed booster's stand in their colourings: one place for both, as the cartridge keeps one ($0ACE). A spin or a wall jump whose glow has not begun starts it over; the speed booster's goes on from wherever it finds it, and her momentum's beginning starts it over. |

#### `self:speed_glow_left()`

The updates the speed booster's glow holds its colouring yet, its first moving on at once ($0ACC).

**Gives** whole number.

#### `self:set_speed_glow_left(speed_glow_left)`

Sets it: the updates the speed booster's glow holds its colouring yet, its first moving on at once ($0ACC).

| Given | Written as | What it is |
| --- | --- | --- |
| `speed_glow_left` | whole number | The updates the speed booster's glow holds its colouring yet, its first moving on at once ($0ACC). |

#### `self:cycle_loaded()`

The colouring the screw attack's glow or the speed booster's last put on her, which her body glows with while her colours stay as they are.

**Gives** text or nil.

#### `self:set_cycle_loaded(cycle_loaded?)`

Sets it: the colouring the screw attack's glow or the speed booster's last put on her, which her body glows with while her colours stay as they are.

| Given | Written as | What it is |
| --- | --- | --- |
| `cycle_loaded` | text; may be left out | The colouring the screw attack's glow or the speed booster's last put on her, which her body glows with while her colours stay as they are. |

#### `self:pose()`

Her pose as her colours were last handled, her state and the way she faced; none before the first.

**Gives** item1: something of the game's own, to keep and to give back or nil, item2: one of "left", "right" or nil.

#### `self:set_pose(item1?, item2?)`

Sets it: her pose as her colours were last handled, her state and the way she faced; none before the first.

| Given | Written as | What it is |
| --- | --- | --- |
| `item1` | something of the game's own, to keep and to give back; may be left out | Her pose as her colours were last handled, her state and the way she faced; none before the first. |
| `item2` | one of "left", "right"; may be left out | Her pose as her colours were last handled, her state and the way she faced; none before the first. |

#### `self:pose_screws()`

Whether that pose was one of a spin or a wall jump.

**Gives** boolean.

#### `self:set_pose_screws(pose_screws)`

Sets it: whether that pose was one of a spin or a wall jump.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose_screws` | boolean | Whether that pose was one of a spin or a wall jump. |

#### `self:handled_apart()`

Whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's.

**Gives** boolean.

#### `self:set_handled_apart(handled_apart)`

Sets it: whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's.

| Given | Written as | What it is |
| --- | --- | --- |
| `handled_apart` | boolean | Whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's. |

#### `self:handled_by_shine()`

Whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's.

**Gives** boolean.

#### `self:set_handled_by_shine(handled_by_shine)`

Sets it: whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's.

| Given | Written as | What it is |
| --- | --- | --- |
| `handled_by_shine` | boolean | Whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's. |

#### `self:charge_pulse_place()`

Where the pulse of a full charge stands in its colourings; it starts over whenever she is not fully charged.

**Gives** whole number.

#### `self:set_charge_pulse_place(charge_pulse_place)`

Sets it: where the pulse of a full charge stands in its colourings; it starts over whenever she is not fully charged.

| Given | Written as | What it is |
| --- | --- | --- |
| `charge_pulse_place` | whole number | Where the pulse of a full charge stands in its colourings; it starts over whenever she is not fully charged. |

#### `self:shot_glow()`

The glow a charged shot or a hyper shot started, until it has shown its last colouring; none otherwise.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shot_glow(shot_glow?)`

Sets it: the glow a charged shot or a hyper shot started, until it has shown its last colouring; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_glow` | something of the game's own, to keep and to give back; may be left out | The glow a charged shot or a hyper shot started, until it has shown its last colouring; none otherwise. |

#### `self:shot_glow_is_rainbow()`

Whether the shot's glow is the hyper beam's rainbow, which shines and lights what is about her.

**Gives** boolean.

#### `self:set_shot_glow_is_rainbow(shot_glow_is_rainbow)`

Sets it: whether the shot's glow is the hyper beam's rainbow, which shines and lights what is about her.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_glow_is_rainbow` | boolean | Whether the shot's glow is the hyper beam's rainbow, which shines and lights what is about her. |

#### `self:hyper_beam_cycle()`

The hyper beam's colour cycle, played while she has the hyper beam switched on; none otherwise.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_hyper_beam_cycle(hyper_beam_cycle?)`

Sets it: the hyper beam's colour cycle, played while she has the hyper beam switched on; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `hyper_beam_cycle` | something of the game's own, to keep and to give back; may be left out | The hyper beam's colour cycle, played while she has the hyper beam switched on; none otherwise. |

#### `self:appearance_glow()`

The glow of her suit coming to its colours as she appears where a saved game is taken up, until it has shown its last colouring; none otherwise.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_appearance_glow(appearance_glow?)`

Sets it: the glow of her suit coming to its colours as she appears where a saved game is taken up, until it has shown its last colouring; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `appearance_glow` | something of the game's own, to keep and to give back; may be left out | The glow of her suit coming to its colours as she appears where a saved game is taken up, until it has shown its last colouring; none otherwise. |

#### `self:drain_flashing()`

Whether something that drains her has hold of her, and whether its flash shows its bright colouring this update.

**Gives** boolean.

#### `self:set_drain_flashing(drain_flashing)`

Sets it: whether something that drains her has hold of her, and whether its flash shows its bright colouring this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `drain_flashing` | boolean | Whether something that drains her has hold of her, and whether its flash shows its bright colouring this update. |

#### `self:drain_flash_bright()`

Whether something that drains her has hold of her, and whether its flash shows its bright colouring this update.

**Gives** boolean.

#### `self:set_drain_flash_bright(drain_flash_bright)`

Sets it: whether something that drains her has hold of her, and whether its flash shows its bright colouring this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `drain_flash_bright` | boolean | Whether something that drains her has hold of her, and whether its flash shows its bright colouring this update. |

#### `self:charging_sound_armed()`

Whether the charge's sound is to be asked for again at the next look after she is shown.

**Gives** boolean.

#### `self:set_charging_sound_armed(charging_sound_armed)`

Sets it: whether the charge's sound is to be asked for again at the next look after she is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `charging_sound_armed` | boolean | Whether the charge's sound is to be asked for again at the next look after she is shown. |

#### `self:beams_owned_field()`

How many of those beams she owned when last looked at, to tell one newly hers.

**Gives** whole number.

#### `self:set_beams_owned_field(beams_owned_field)`

Sets it: how many of those beams she owned when last looked at, to tell one newly hers.

| Given | Written as | What it is |
| --- | --- | --- |
| `beams_owned_field` | whole number | How many of those beams she owned when last looked at, to tell one newly hers. |

#### `self:flash_body()`

The glows of a crystal flash, each counting its own colourings, while one colours her.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_flash_body(flash_body?)`

Sets it: the glows of a crystal flash, each counting its own colourings, while one colours her.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_body` | something of the game's own, to keep and to give back; may be left out | The glows of a crystal flash, each counting its own colourings, while one colours her. |

#### `self:flash_bubble()`

The glows of a crystal flash, each counting its own colourings, while one colours her.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_flash_bubble(flash_bubble?)`

Sets it: the glows of a crystal flash, each counting its own colourings, while one colours her.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_bubble` | something of the game's own, to keep and to give back; may be left out | The glows of a crystal flash, each counting its own colourings, while one colours her. |

#### `self:boost_colours_left()`

Whether quicksand ended her boost and nothing has loaded her suit's colours since: with no boost the cartridge's handler keeps her colours as they are ($91:D9B2), so she shows the boost's until something puts others on her.

**Gives** boolean.

#### `self:set_boost_colours_left(boost_colours_left)`

Sets it: whether quicksand ended her boost and nothing has loaded her suit's colours since: with no boost the cartridge's handler keeps her colours as they are ($91:D9B2), so she shows the boost's until something puts others on her.

| Given | Written as | What it is |
| --- | --- | --- |
| `boost_colours_left` | boolean | Whether quicksand ended her boost and nothing has loaded her suit's colours since: with no boost the cartridge's handler keeps her colours as they are ($91:D9B2), so she shows the boost's until something puts others on her. |

#### `self:launched_away()`

The way she was launched away from a wall by the jump off it the scheme asked for, on this update; none otherwise.

**Gives** one of "left", "right" or nil.

#### `self:set_launched_away(launched_away?)`

Sets it: the way she was launched away from a wall by the jump off it the scheme asked for, on this update; none otherwise.

| Given | Written as | What it is |
| --- | --- | --- |
| `launched_away` | one of "left", "right"; may be left out | The way she was launched away from a wall by the jump off it the scheme asked for, on this update; none otherwise. |

#### `self:charge_forgotten()`

Whether her charge has been forgotten since the scheme was last told how she stands.

**Gives** boolean.

#### `self:set_charge_forgotten(charge_forgotten)`

Sets it: whether her charge has been forgotten since the scheme was last told how she stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `charge_forgotten` | boolean | Whether her charge has been forgotten since the scheme was last told how she stands. |

#### `self:took_shot()`

Whether her weapons took the shot of her last update, held or let go.

**Gives** boolean.

#### `self:set_took_shot(took_shot)`

Sets it: whether her weapons took the shot of her last update, held or let go.

| Given | Written as | What it is |
| --- | --- | --- |
| `took_shot` | boolean | Whether her weapons took the shot of her last update, held or let go. |

#### `self:crystal_flash_colouring()`

Where the colouring of the last crystal flash is: none, running, or running out.

**Gives** one of "none", "showing", "ending_next", "ending".

#### `self:set_crystal_flash_colouring(crystal_flash_colouring)`

Sets it: where the colouring of the last crystal flash is: none, running, or running out.

| Given | Written as | What it is |
| --- | --- | --- |
| `crystal_flash_colouring` | one of "none", "showing", "ending_next", "ending" | Where the colouring of the last crystal flash is: none, running, or running out. |

#### `self:blast_ended()`

The power bomb of hers whose blast ended as this update opened; none if none.

**Gives** power_bomb or nil.

#### `self:set_blast_ended(blast_ended?)`

Sets it: the power bomb of hers whose blast ended as this update opened; none if none.

| Given | Written as | What it is |
| --- | --- | --- |
| `blast_ended` | power_bomb; may be left out | The power bomb of hers whose blast ended as this update opened; none if none. |

#### `self:flash_bomb()`

The power bomb kept for the crystal flash its blast started, until the flash's own blast begins.

**Gives** power_bomb or nil.

#### `self:set_flash_bomb(flash_bomb?)`

Sets it: the power bomb kept for the crystal flash its blast started, until the flash's own blast begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_bomb` | power_bomb; may be left out | The power bomb kept for the crystal flash its blast started, until the flash's own blast begins. |

#### `self:assists()`

The session's tester's assists, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_assists(assists)`

Sets it: the session's tester's assists, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `assists` | something of the game's own, to keep and to give back | The session's tester's assists, handed as this is made. |

#### `self:journey()`

The session's elevator's journey, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_journey(journey)`

Sets it: the session's elevator's journey, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `journey` | something of the game's own, to keep and to give back | The session's elevator's journey, handed as this is made. |

#### `self:drain_count()`

The session's count the escape and the drain share, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drain_count(drain_count)`

Sets it: the session's count the escape and the drain share, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `drain_count` | something of the game's own, to keep and to give back | The session's count the escape and the drain share, handed as this is made. |

#### `self:stride_pace()`

The session's pace of a stride the cartridge left over, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_stride_pace(stride_pace)`

Sets it: the session's pace of a stride the cartridge left over, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `stride_pace` | something of the game's own, to keep and to give back | The session's pace of a stride the cartridge left over, handed as this is made. |

#### `self:schemes()`

The session's control schemes, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_schemes(schemes)`

Sets it: the session's control schemes, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `schemes` | something of the game's own, to keep and to give back | The session's control schemes, handed as this is made. |

#### `self:powers()`

What may make her body an attack, the screw attack, the boost and the like, by the kind of hit each is named for.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:low_from_start()`

Whether she was crouched or in the low form as the update began: one who is then neither, and ends it crouching down, has crouched down on it.

**Gives** boolean.

#### `self:set_low_from_start(low_from_start)`

Sets it: whether she was crouched or in the low form as the update began: one who is then neither, and ends it crouching down, has crouched down on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `low_from_start` | boolean | Whether she was crouched or in the low form as the update began: one who is then neither, and ends it crouching down, has crouched down on it. |

#### `self:liquid_last_entered()`

The name of the liquid's type her feet were in as her last update ended; null for the air.

**Gives** text or nil.

#### `self:set_liquid_last_entered(liquid_last_entered?)`

Sets it: the name of the liquid's type her feet were in as her last update ended; null for the air.

| Given | Written as | What it is |
| --- | --- | --- |
| `liquid_last_entered` | text; may be left out | The name of the liquid's type her feet were in as her last update ended; null for the air. |

#### `self:aim_at_update_start()`

Her aim as the update began, before its input was read: a jump from a crouch and a moonwalk's shot go by it.

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down".

#### `self:set_aim_at_update_start(aim_at_update_start)`

Sets it: her aim as the update began, before its input was read: a jump from a crouch and a moonwalk's shot go by it.

| Given | Written as | What it is |
| --- | --- | --- |
| `aim_at_update_start` | one of "forward", "diagonal_up", "up", "diagonal_down", "down" | Her aim as the update began, before its input was read: a jump from a crouch and a moonwalk's shot go by it. |

#### `self:gathering_jump()`

The jump from the ground she is in while it gathers itself; none once it has gathered.

**Gives** jumping_state or nil.

#### `self:set_gathering_jump(gathering_jump?)`

Sets it: the jump from the ground she is in while it gathers itself; none once it has gathered.

| Given | Written as | What it is |
| --- | --- | --- |
| `gathering_jump` | jumping_state; may be left out | The jump from the ground she is in while it gathers itself; none once it has gathered. |

#### `self:shots_land()`

Whether the enemies' shots are being tried against her, all of which land once the trying has begun.

**Gives** boolean.

#### `self:set_shots_land(shots_land)`

Sets it: whether the enemies' shots are being tried against her, all of which land once the trying has begun.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots_land` | boolean | Whether the enemies' shots are being tried against her, all of which land once the trying has begun. |

#### `self:lands_regardless()`

Whether the hit being taken lands on her safe or not, for as long as take hit regardless takes it.

**Gives** boolean.

#### `self:set_lands_regardless(lands_regardless)`

Sets it: whether the hit being taken lands on her safe or not, for as long as take hit regardless takes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `lands_regardless` | boolean | Whether the hit being taken lands on her safe or not, for as long as take hit regardless takes it. |

#### `self:drawn_shinespark()`

Her shinespark, as a thing a look shows in the game's place; none where no look gives the function that draws it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_drawn_shinespark(drawn_shinespark?)`

Sets it: her shinespark, as a thing a look shows in the game's place; none where no look gives the function that draws it.

| Given | Written as | What it is |
| --- | --- | --- |
| `drawn_shinespark` | something of the game's own, to keep and to give back; may be left out | Her shinespark, as a thing a look shows in the game's place; none where no look gives the function that draws it. |

#### `self:shows_own_shinespark()`

Whether her shinespark is shown as the game shows it, her suit glowing and echoes behind her, not left to a look that shows it in its place.

**Gives** boolean.

#### `self:set_shows_own_shinespark(shows_own_shinespark)`

Sets it: whether her shinespark is shown as the game shows it, her suit glowing and echoes behind her, not left to a look that shows it in its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_own_shinespark` | boolean | Whether her shinespark is shown as the game shows it, her suit glowing and echoes behind her, not left to a look that shows it in its place. |

#### `self:move_down_began()`

The update, by the room's count, of her last move up or down, and her body and place up and down as it began.

**Gives** update: whole number, body_left: whole number, body_top: whole number, body_width: whole number, body_height: whole number, y: number.

#### `self:set_move_down_began(update, body_left, body_top, body_width, body_height, y)`

Sets it: the update, by the room's count, of her last move up or down, and her body and place up and down as it began.

| Given | Written as | What it is |
| --- | --- | --- |
| `update` | whole number | The update, by the room's count, of her last move up or down, and her body and place up and down as it began. |
| `body_left` | whole number | The update, by the room's count, of her last move up or down, and her body and place up and down as it began. |
| `body_top` | whole number | The update, by the room's count, of her last move up or down, and her body and place up and down as it began. |
| `body_width` | whole number | The update, by the room's count, of her last move up or down, and her body and place up and down as it began. |
| `body_height` | whole number | The update, by the room's count, of her last move up or down, and her body and place up and down as it began. |
| `y` | number | The update, by the room's count, of her last move up or down, and her body and place up and down as it began. Down. |

#### `self:run_pose()`

The pose she last ran in.

**Gives** one of "plain", "firing", "aimed_up", "aimed_straight_up", "aimed_down".

#### `self:set_run_pose(run_pose)`

Sets it: the pose she last ran in.

| Given | Written as | What it is |
| --- | --- | --- |
| `run_pose` | one of "plain", "firing", "aimed_up", "aimed_straight_up", "aimed_down" | The pose she last ran in. |

#### `self:hurt()`

The count of the updates of a hurt: none while she is not hurt. A knockback starts it at one, and so does energy found lost after she is shown while there is none; a flying shinespark holds it, and its windup and its crash end it.

**Gives** whole number.

#### `self:set_hurt(hurt)`

Sets it: the count of the updates of a hurt: none while she is not hurt. A knockback starts it at one, and so does energy found lost after she is shown while there is none; a flying shinespark holds it, and its windup and its crash end it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt` | whole number | The count of the updates of a hurt: none while she is not hurt. A knockback starts it at one, and so does energy found lost after she is shown while there is none; a flying shinespark holds it, and its windup and its crash end it. |

#### `self:spring_ball_was_on()`

Whether the spring ball was switched on in the last update she played: what a pause's end compares with.

**Gives** boolean.

#### `self:set_spring_ball_was_on(spring_ball_was_on)`

Sets it: whether the spring ball was switched on in the last update she played: what a pause's end compares with.

| Given | Written as | What it is |
| --- | --- | --- |
| `spring_ball_was_on` | boolean | Whether the spring ball was switched on in the last update she played: what a pause's end compares with. |

#### `self:shot_inheritance()`

The record of her moves on this update, which a shot fired takes its share of her speed from.

**Gives** something of the game's own, to keep and to give back.

#### `self:shot_handed()`

Whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this.

**Gives** boolean.

#### `self:set_shot_handed(shot_handed)`

Sets it: whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_handed` | boolean | Whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this. |

#### `self:shot_handed_now()`

Whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this.

**Gives** boolean.

#### `self:set_shot_handed_now(shot_handed_now)`

Sets it: whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_handed_now` | boolean | Whether a shot has been handed by a change of pose on this update for the next one's firing, and whether the last one's handed one to this. |

#### `self:way_handed()`

The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims.

**Gives** facing: one of "left", "right" or nil, aim: one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `self:set_way_handed(facing?, aim?)`

Sets it: the way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right"; may be left out | The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims. |
| `aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims. |

#### `self:way_handed_now()`

The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims.

**Gives** facing: one of "left", "right" or nil, aim: one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `self:set_way_handed_now(facing?, aim?)`

Sets it: the way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing` | one of "left", "right"; may be left out | The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims. |
| `aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and handed by the last; none for a jump's, which leaves the way she aims. |

#### `self:moonwalk_jump_turn()`

The last turn a moonwalk made with the jump, which has a look of its own and its shots' heights with it.

**Gives** turning_state or nil.

#### `self:set_moonwalk_jump_turn(moonwalk_jump_turn?)`

Sets it: the last turn a moonwalk made with the jump, which has a look of its own and its shots' heights with it.

| Given | Written as | What it is |
| --- | --- | --- |
| `moonwalk_jump_turn` | turning_state; may be left out | The last turn a moonwalk made with the jump, which has a look of its own and its shots' heights with it. |

#### `self:energy_fraction()`

The part of one energy she holds beyond her whole energy, which ongoing damage is taken from first.

**Gives** something of the game's own, to keep and to give back.

#### `self:died_spinning()`

Whether she was in a spin jump as her energy ran out.

**Gives** boolean.

#### `self:set_died_spinning(died_spinning)`

Sets it: whether she was in a spin jump as her energy ran out.

| Given | Written as | What it is |
| --- | --- | --- |
| `died_spinning` | boolean | Whether she was in a spin jump as her energy ran out. |

#### `self:spun_at_start()`

Whether she was in a spin or a wall jump as the update began, whose sound is stopped if she is then in neither.

**Gives** boolean.

#### `self:set_spun_at_start(spun_at_start)`

Sets it: whether she was in a spin or a wall jump as the update began, whose sound is stopped if she is then in neither.

| Given | Written as | What it is |
| --- | --- | --- |
| `spun_at_start` | boolean | Whether she was in a spin or a wall jump as the update began, whose sound is stopped if she is then in neither. |

#### `self:boost_sounding()`

Whether the speed booster's sound was asked for as she reached full boost, and is still to be stopped as the boost ends.

**Gives** boolean.

#### `self:set_boost_sounding(boost_sounding)`

Sets it: whether the speed booster's sound was asked for as she reached full boost, and is still to be stopped as the boost ends.

| Given | Written as | What it is |
| --- | --- | --- |
| `boost_sounding` | boolean | Whether the speed booster's sound was asked for as she reached full boost, and is still to be stopped as the boost ends. |

#### `self:runs_arm_out()`

Whether she runs with her arm held out: the attack was held in a run aiming level, and the run has aimed level since.

**Gives** boolean.

#### `self:set_runs_arm_out(runs_arm_out)`

Sets it: whether she runs with her arm held out: the attack was held in a run aiming level, and the run has aimed level since.

| Given | Written as | What it is |
| --- | --- | --- |
| `runs_arm_out` | boolean | Whether she runs with her arm held out: the attack was held in a run aiming level, and the run has aimed level since. |

#### `self:falls_fast()`

Whether a plain fall has reached that speed, and has been a plain fall since.

**Gives** boolean.

#### `self:set_falls_fast(falls_fast)`

Sets it: whether a plain fall has reached that speed, and has been a plain fall since.

| Given | Written as | What it is |
| --- | --- | --- |
| `falls_fast` | boolean | Whether a plain fall has reached that speed, and has been a plain fall since. |

#### `self:knockback_carried()`

What is left of a knockback she left a damage boost with, which still runs out.

**Gives** whole number of updates left.

#### `self:set_knockback_carried(knockback_carried)`

Sets it: what is left of a knockback she left a damage boost with, which still runs out.

| Given | Written as | What it is |
| --- | --- | --- |
| `knockback_carried` | whole number of updates left | What is left of a knockback she left a damage boost with, which still runs out. |

#### `self:knockback_counted_this_update()`

Whether the boost she left has counted this update of the knockback she carries already.

**Gives** boolean.

#### `self:set_knockback_counted_this_update(knockback_counted_this_update)`

Sets it: whether the boost she left has counted this update of the knockback she carries already.

| Given | Written as | What it is |
| --- | --- | --- |
| `knockback_counted_this_update` | boolean | Whether the boost she left has counted this update of the knockback she carries already. |

#### `self:refill_ended_this_update()`

Whether a refill from her reserves ended as this update began.

**Gives** boolean.

#### `self:set_refill_ended_this_update(refill_ended_this_update)`

Sets it: whether a refill from her reserves ended as this update began.

| Given | Written as | What it is |
| --- | --- | --- |
| `refill_ended_this_update` | boolean | Whether a refill from her reserves ended as this update began. |

#### `self:parts_field()`

The parts found; null until any is first asked for.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_parts_field(parts_field?)`

Sets it: the parts found; null until any is first asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts_field` | something of the game's own, to keep and to give back; may be left out | The parts found; null until any is first asked for. |

#### `self:roll_at()`

The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.

**Gives** whole number.

#### `self:set_roll_at(roll_at)`

Sets it: the picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll_at` | whole number | The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left. |

#### `self:roll_left()`

The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.

**Gives** whole number.

#### `self:set_roll_left(roll_left)`

Sets it: the picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll_left` | whole number | The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left. |

#### `self:rolled_from_start()`

Whether she began this update rolling on the ground in the spring ball where the roll counts as a run, counting the boost's stages.

**Gives** boolean.

#### `self:set_rolled_from_start(rolled_from_start)`

Sets it: whether she began this update rolling on the ground in the spring ball where the roll counts as a run, counting the boost's stages.

| Given | Written as | What it is |
| --- | --- | --- |
| `rolled_from_start` | boolean | Whether she began this update rolling on the ground in the spring ball where the roll counts as a run, counting the boost's stages. |

#### `self:at_rest_for_scope()`

Whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope closed may be taken up again on the update it lets go.

**Gives** boolean.

#### `self:set_at_rest_for_scope(at_rest_for_scope)`

Sets it: whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope closed may be taken up again on the update it lets go.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_rest_for_scope` | boolean | Whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope closed may be taken up again on the update it lets go. |

#### `self:at_rest_for_scope_before()`

Whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope closed may be taken up again on the update it lets go.

**Gives** boolean.

#### `self:set_at_rest_for_scope_before(at_rest_for_scope_before)`

Sets it: whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope closed may be taken up again on the update it lets go.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_rest_for_scope_before` | boolean | Whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope closed may be taken up again on the update it lets go. |

#### `self:shot_place_keeps()`

The part of a pixel across each of her shot places keeps for the next shot to take it, in fractions per pixelths.

**Gives** table, a list of whole number.

#### `self:set_shot_place_keeps(shot_place_keeps)`

Sets it: the part of a pixel across each of her shot places keeps for the next shot to take it, in fractions per pixelths.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_place_keeps` | table, a list of whole number | The part of a pixel across each of her shot places keeps for the next shot to take it, in fractions per pixelths. |

#### `self:wall_jump_seen()`

The wall jump last counted, to tell a new one from the one going on; null with none under way.

**Gives** wall_jumping_state or nil.

#### `self:set_wall_jump_seen(wall_jump_seen?)`

Sets it: the wall jump last counted, to tell a new one from the one going on; null with none under way.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_jump_seen` | wall_jumping_state; may be left out | The wall jump last counted, to tell a new one from the one going on; null with none under way. |

#### `self:wall_jump_screws()`

Whether her wall jump made her body the screw attack this update: it stays the wall jump's though she lands within the update, as the cartridge's pose did as she met the blocks in her way.

**Gives** boolean.

#### `self:set_wall_jump_screws(wall_jump_screws)`

Sets it: whether her wall jump made her body the screw attack this update: it stays the wall jump's though she lands within the update, as the cartridge's pose did as she met the blocks in her way.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_jump_screws` | boolean | Whether her wall jump made her body the screw attack this update: it stays the wall jump's though she lands within the update, as the cartridge's pose did as she met the blocks in her way. |

#### `self:wall_jump_launch()`

The pictures left of its launch, each held the longer in a liquid as any of hers is.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_wall_jump_launch(wall_jump_launch)`

Sets it: the pictures left of its launch, each held the longer in a liquid as any of hers is.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_jump_launch` | something of the game's own, to keep and to give back | The pictures left of its launch, each held the longer in a liquid as any of hers is. |

#### `self:wall_jump_spin()`

The spin her wall jump has gone into, chosen once as its launch runs out.

**Gives** one of "none", "plain", "space", "screw".

#### `self:set_wall_jump_spin(wall_jump_spin)`

Sets it: the spin her wall jump has gone into, chosen once as its launch runs out.

| Given | Written as | What it is |
| --- | --- | --- |
| `wall_jump_spin` | one of "none", "plain", "space", "screw" | The spin her wall jump has gone into, chosen once as its launch runs out. |

#### `self:shine()`

How many more updates a stored shine lasts; over while she has none.

**Gives** whole number of updates left.

#### `self:set_shine(shine)`

Sets it: how many more updates a stored shine lasts; over while she has none.

| Given | Written as | What it is |
| --- | --- | --- |
| `shine` | whole number of updates left | How many more updates a stored shine lasts; over while she has none. |

#### `self:boost_stage_field()`

The stage of the speed booster's boost she is at, from 0; -1 while no boost has begun.

**Gives** whole number.

#### `self:set_boost_stage_field(boost_stage_field)`

Sets it: the stage of the speed booster's boost she is at, from 0; -1 while no boost has begun.

| Given | Written as | What it is |
| --- | --- | --- |
| `boost_stage_field` | whole number | The stage of the speed booster's boost she is at, from 0; -1 while no boost has begun. |

#### `self:stride_at()`

The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done.

**Gives** whole number.

#### `self:set_stride_at(stride_at)`

Sets it: the picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `stride_at` | whole number | The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done. |

#### `self:stride_left()`

The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done.

**Gives** whole number.

#### `self:set_stride_left(stride_left)`

Sets it: the picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `stride_left` | whole number | The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done. |

#### `self:strides_left()`

The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done.

**Gives** whole number.

#### `self:set_strides_left(strides_left)`

Sets it: the picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done.

| Given | Written as | What it is |
| --- | --- | --- |
| `strides_left` | whole number | The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to complete before the boost's stage is done. |

#### `self:stride_lasts()`

How many updates the picture of her stride she is at lasts in all, by which what shows her knows how far through it she is.

**Gives** whole number.

#### `self:set_stride_lasts(stride_lasts)`

Sets it: how many updates the picture of her stride she is at lasts in all, by which what shows her knows how far through it she is.

| Given | Written as | What it is |
| --- | --- | --- |
| `stride_lasts` | whole number | How many updates the picture of her stride she is at lasts in all, by which what shows her knows how far through it she is. |

#### `self:ran_from_start()`

Whether she was running as the update began, so that her stride moves on though she leaves the run on it.

**Gives** boolean.

#### `self:set_ran_from_start(ran_from_start)`

Sets it: whether she was running as the update began, so that her stride moves on though she leaves the run on it.

| Given | Written as | What it is |
| --- | --- | --- |
| `ran_from_start` | boolean | Whether she was running as the update began, so that her stride moves on though she leaves the run on it. |

#### `self:wore_varia()`

Whether she owned the Varia suit when that was last looked at, by which one just collected is told.

**Gives** boolean.

#### `self:set_wore_varia(wore_varia)`

Sets it: whether she owned the Varia suit when that was last looked at, by which one just collected is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `wore_varia` | boolean | Whether she owned the Varia suit when that was last looked at, by which one just collected is told. |

#### `self:wore_gravity()`

Whether she owned the Gravity suit when that was last looked at, by which one just collected is told.

**Gives** boolean.

#### `self:set_wore_gravity(wore_gravity)`

Sets it: whether she owned the Gravity suit when that was last looked at, by which one just collected is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `wore_gravity` | boolean | Whether she owned the Gravity suit when that was last looked at, by which one just collected is told. |

#### `self:suit_to_put_on()`

Whether an item collected this update gave her a suit, which is put on as the item's message closes.

**Gives** boolean.

#### `self:set_suit_to_put_on(suit_to_put_on)`

Sets it: whether an item collected this update gave her a suit, which is put on as the item's message closes.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit_to_put_on` | boolean | Whether an item collected this update gave her a suit, which is put on as the item's message closes. |

#### `self:suit_unseen()`

The suit that is hers but is not seen on her yet: one just collected, from the item's touch until the light that puts it on shows it. Empty when every suit she wears is seen.

**Gives** text.

#### `self:set_suit_unseen(suit_unseen)`

Sets it: the suit that is hers but is not seen on her yet: one just collected, from the item's touch until the light that puts it on shows it. Empty when every suit she wears is seen.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit_unseen` | text | The suit that is hers but is not seen on her yet: one just collected, from the item's touch until the light that puts it on shows it. Empty when every suit she wears is seen. |

#### `self:suit_held_back()`

The suit whose item she has taken that becomes hers only as its light shows it (suit is hers once on); empty for none.

**Gives** text.

#### `self:set_suit_held_back(suit_held_back)`

Sets it: the suit whose item she has taken that becomes hers only as its light shows it (suit is hers once on); empty for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit_held_back` | text | The suit whose item she has taken that becomes hers only as its light shows it (suit is hers once on); empty for none. |

#### `self:announce_once_on()`

The suit's item's message and announcement, held until the suit is on; none when none is held, as where play is held to the cartridge's (cartridge play), which shows the message first and puts the suit on as it closes. Heard from no one place then, as the item is gone by the time it comes.

**Gives** message: text or nil, announced: something of the game's own, to keep and to give back or nil.

#### `self:set_announce_once_on(message?, announced?)`

Sets it: the suit's item's message and announcement, held until the suit is on; none when none is held, as where play is held to the cartridge's (cartridge play), which shows the message first and puts the suit on as it closes. Heard from no one place then, as the item is gone by the time it comes.

| Given | Written as | What it is |
| --- | --- | --- |
| `message` | text; may be left out | The suit's item's message and announcement, held until the suit is on; none when none is held, as where play is held to the cartridge's (cartridge play), which shows the message first and puts the suit on as it closes. Heard from no one place then, as the item is gone by the time it comes. |
| `announced` | something of the game's own, to keep and to give back; may be left out | The suit's item's message and announcement, held until the suit is on; none when none is held, as where play is held to the cartridge's (cartridge play), which shows the message first and puts the suit on as it closes. Heard from no one place then, as the item is gone by the time it comes. |

#### `self:announce_in()`

Updates left before the suit's held item is announced; below nought while no count runs.

**Gives** whole number.

#### `self:set_announce_in(announce_in)`

Sets it: updates left before the suit's held item is announced; below nought while no count runs.

| Given | Written as | What it is |
| --- | --- | --- |
| `announce_in` | whole number | Updates left before the suit's held item is announced; below nought while no count runs. |

### samus: what your code may give

#### `grapple_point(self)`

Where her grapple beam starts: as a shot does, at the places her data gives the line.

**Gives** x: number, y: number.

#### `standing_grapple_origin(self)`

Where the grapple's line leaves a standing body from its place, for the way she faces and aims, with nothing taken off for how high her pose holds her: what a line that holds her in place puts her by.

**Gives** x: number, y: number.

#### `origin(self, origins, moonwalk_runs, way_facing?, way_aim?)`

The place of `origins` for how she stands, faces and aims, raised by how high her pose holds her arm. Her running places hold while she runs, and while she moonwalks aiming diagonally up. Given a `way`, the place is that of its facing and aim in place of hers.

| Given | Written as | What it is |
| --- | --- | --- |
| `origins` | something of the game's own, to keep and to give back | The places, by stance, facing and aim; where none is given for hers, the engine's own muzzle is taken. |
| `moonwalk_runs` | boolean | Whether a moonwalk aiming diagonally up takes the running places. |
| `way_facing` | one of "left", "right"; may be left out | The facing and aim to take in place of hers; null for hers. |
| `way_aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The facing and aim to take in place of hers; null for hers. |

**Gives** x: number, y: number: the place in the room, as she stands now; her own place in the morph ball.

#### `holds_arm_out(self)`

Whether her pose holds her arm cannon out, so that what shows at its end shows: standing, running, crouching, in a plain jump or a fall, moonwalking and turning; not in the ball, a spin or a wall jump, nor while she is thrown, held, facing forward or doing anything else that keeps her from firing.

**Gives** boolean.

#### `flare_point(self)`

Where the flare at the end of her arm cannon lies: at the place her data gives it for how she stands, faces and aims, raised as a shot's start is. Its running places hold only while she runs; while she turns it lies at the place of the aim the turn holds, the same whichever way she turns.

**Gives** x: number, y: number.

#### `grapple_flare_point(self)`

Where the flare of her grapple beam lies, and its line is laid from. Swinging, it is the point her body hangs from. Held in place by the line, it is the place her data gives the flare for a standing body, as it stands. Otherwise, as the line reaches out, it is that place for how she stands, faces and aims, raised as a shot's start is; the running places hold only while she runs.

**Gives** x: number, y: number.

#### `raised(self, offset_x, offset_y, handed_aim?)`

A place her data gives from her own, raised by how high her pose holds her arm; for a shot handed to her turn, by the height of the `handed_aim` it was handed with, as the cartridge's turn took its pose from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `offset_x` | whole number | How far right and down of her place it is before it is raised, in pixels. Across. |
| `offset_y` | whole number | How far right and down of her place it is before it is raised, in pixels. Down. |
| `handed_aim` | one of "forward", "diagonal_up", "up", "diagonal_down", "down"; may be left out | The aim of the shot handed to her turn; null for how she holds her weapon now. |

**Gives** x: number, y: number: the place in the room.

#### `fired(self, weapon, shots)`

What firing does to her: a beam or a missile holds her own bombs off her for its count.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | text | What was fired, by its name in her arsenal; a bomb holds nothing off. |
| `shots` | table, a list of shot | What the firing launched. |

#### `bomb_jump(self, bomb_x, bomb_y)`

Throws her as a bomb of her own lies against her: straight up when the bomb was beneath her middle, and to the side away from it otherwise. The ball in her control is thrown as it is, and one already being thrown is thrown afresh. Upright she is thrown in a jump's pose from standing, a wall stop, a run, a crouch, a fall, walking backwards, a wall jump or the grapple, where the jump's body fits as the throw is taken (enters in); a jump, a spin, a turn and every other state refuse the throw, an upright throw under way among them. Thrown back by a hurt she is thrown in the knockback's pose once it has run out (waits out).

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb_x` | number | Where the bomb lies in the room, by its whole pixel across. Across. |
| `bomb_y` | number | Where the bomb lies in the room, by its whole pixel across. Down. |

#### `withdraw_bomb_throw(self)`

Withdraws a throw her bombs asked for that has not been taken: a throw that ends by itself on the update a bomb asks for another loses the asking, as the cartridge's end of a bomb jump clears the bomb's request, made earlier in that update, before her pose changes are taken.

#### `takes_upright_bomb_jump(self)`

Whether what she is doing takes a bomb's throw upright: standing, in the front view too, stopped at a wall, running, crouching, falling, walking backwards, a wall jump or the grapple; and a crystal flash going on in the front view a suit left her in, as the cartridge goes by her pose, the suit's standing one, and not by the flash's movement. Every other state turns it down.

**Gives** boolean.

#### `breathe(self)`

Lets a bubble out, on the clock's cadence, while her mouth is under water and no bubble holds it off: the bubble rises from by her head, and a number is drawn for which of its two sounds is heard. In a room with no water her mouth is under unless it is above the room, as the cartridge reads the water's line there.

#### `kick_up_wall_jump_dust(self)`

Leaves a wall jump's dust at the bottom row of her body, behind the way she now faces, as the cartridge does; none with her feet in a liquid, whatever her suit.

#### `bomb_spread_throws(self)`

How each bomb of a spread is thrown, left to right, across and down, in pixels an update.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `charged_for(self)`

How many updates the shot has been held toward a charged shot; 0 while she charges none.

**Gives** whole number.

#### `charge_reaches_spin(self)`

Whether a charge has been held long enough to make a spin an attack.

**Gives** boolean.

#### `charge_is_sounding(self)`

Whether a charge has been held long enough to have begun to sound.

**Gives** boolean.

#### `charge_reaches(self, updates)`

Whether her beam's charge reads as held for at least `updates` updates, as every rule of hers that asks of it reads it: her weapons' charge, or past every count while a hyper shot's count runs. One update asks whether she holds a charge at all.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How long the attack must have been held charging. |

**Gives** boolean: whether it does.

#### `flare_counted_back(self)`

Her flare has counted its fast ring of sparks back onto its first picture: a hyper shot's count is over, and a charge kept through the gift of the hyper beam is gone with it, as the cartridge clears it.

#### `keep_charge_sounding(self)`

A charge that stands at its sound's count asks for the sound on each update it stands there, whether she attacks or not: the cartridge's charge handler runs on every frame her weapons are run and asks whenever the charge reads that count ($90:BAFC, $90:BB3B), which a spin, holding the charge where it is, has it do again and again.

#### `wait_with_weapons(self)`

What wait to attack does of her weapons, before the charge's sound is asked for.

#### `use_weapons(self, input)`

What attack does of her weapons, before the charge's sound is asked for.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What the player wants on this update. |

#### `throw_bomb_spread(self)`

Throws the five bombs of a spread from where she is, in whole pixels as the cartridge starts them, higher the longer the throw was wound up.

#### `ball_uses_up_charge(self, held, lays_power_bomb)`

Whether the morph ball uses up the beam charge carried into it this update, as the cartridge has it: letting the attack go does; with it held, a bomb refused for want of a fresh press does, unless she has no bombs to lay or a power bomb of hers is still out.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether a shot is held on this update. |
| `lays_power_bomb` | boolean | Whether the shot is a power bomb's. |

**Gives** boolean: whether it does.

#### `spend_charge_on_shinespark(self)`

A shinespark's windup uses up her charge; one that had begun to sound stops her sounds, at a priority that gives way late, as the cartridge does.

#### `forget_charge(self)`

Throws the beam's charge away, and everything that remembers it: a charge dropped so is never hushed later, as the cartridge hushes only a charge let go that fires nothing.

#### `weapon_asked(self, input)`

The weapon she is told to fire: that of the item whose intent she is told, as she now is, and otherwise bombs in the morph ball and the beam anywhere else. The grapple beam is none; nor does anything fire while she is told to look through her scope. A spin jump and a wall jump fire none and leave the charge as it is, as the cartridge's do: the shot straightens a spin out instead, and the jump it becomes fires.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** text: the weapon's name; empty for none.

#### `hand_items(self)`

What she can be armed with, in the order the choice goes round it, with the intent that uses each and what it fires.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `looks_through_scanner(self)`

Whether what she looks through is the scanner: she has it, and not the X-ray scope that takes its place.

**Gives** boolean.

#### `strike_with_charge(self)`

While the charge's glow is shown at the end of her arm cannon (glow shown) and CHARGE SAW is on, the glow strikes what it touches with her charged spin's hit, the cartridge's pseudo screw attack, which every enemy takes by its own table: a saw of one update at the glow, made again each update the glow is shown. Off while play is held to the cartridge's.

#### `charge_saw(self)`

The charge as a saw: while the charge's glow is shown at the end of the arm cannon, it strikes what it touches as the charged spin does. Off by default.

**Gives** boolean.

#### `colours_file(self)`

The data file her colourings and glows are read from, within the assets tree.

**Gives** text.

#### `colours(self)`

Her colours.

**Gives** something of the game's own, to keep and to give back.

#### `spark_glow_stands(self)`

Whether something of a spark's glow stands uncounted. It is not seen, and it reads as a shine held for as long as it stands (reads as holding shine): until a windup or a shine stored takes its place.

**Gives** boolean.

#### `suit_worn(self)`

The suit she is seen in, whose colours she shows: the gravity suit's before the varia suit's, and the power suit's with neither on. A suit just collected is not seen until the light that puts it on shows it (show suit put on); what it does for her is hers from the item's touch all the same.

**Gives** text.

#### `suit_once_shown(self)`

The suit she is seen in once the suit being put on is shown on her.

**Gives** text.

#### `suit_seen_without(self, unseen)`

The suit she would be seen in, with one of those she wears left out.

| Given | Written as | What it is |
| --- | --- | --- |
| `unseen` | text | The equipment left out, by its name; empty for none. |

**Gives** text: the suit's name: "gravity", "varia" or "power".

#### `show_suit_colours_on(self, picture)`

Shows the colouring of the suit she is seen in on `picture`, a picture of her that is not her, as the pause screen's wireframe is: the colours it gives that picture's place, none if it gives none.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | something of the game's own, to keep and to give back | What draws the picture, recoloured by where in the assets the picture lies. |

#### `is_shown_by_scene(self)`

Whether a scene is showing her, played from a recording, and she is not being played: the opening's flashbacks do. Her hurt is not heard then. What such a scene looks like is the scene's own affair, not hers.

**Gives** boolean.

#### `beams_owned(self)`

How many of those beams she owns.

**Gives** whole number.

#### `show_beam_colours(self)`

Shows the colours of the beams she has switched on, in place of whatever coloured her beams and of whatever was laid over them: as she is made ready, as a beam becomes hers, as a pause ends and as a crystal flash's colouring ends.

#### `beams_switched_on(self)`

The name of the beams she has switched on, as her colourings and the folders of her shots' pictures are named for them: the beams' names in their own order, or "power" with none.

**Gives** text.

#### `step_crystal_flash_colouring(self)`

A crystal flash's colouring, laid over her beams' colours, which her pictures draw on while it lasts: the bubble's colourings turn and the body's pulse, each on its own count, the bubble's laid first on an update that reaches both. On the update the flash is done the colours of the beams she has switched on show again.

#### `step_hyper_beam_colouring(self)`

The hyper beam's colours, laid over her beams' colours and so over her shots', from the update after she has it on: each colouring of its cycle in turn, round and round, as the cartridge's colour effect started by the gift of the hyper beam plays from then on.

#### `read_colours(self)`

Reads her colours and shows the suit she wears. Called as she is made ready.

#### `show_colours_read(self)`

Reads her colours from her room's library and shows the suit she wears and her beams' colours.

#### `take_up_sprite(self)`

Takes up the sprite laid over the assets as it is chosen: her colours read again and her pictures loaded again, from it or, with none, from the assets.

#### `begin_spark_colouring(self)`

A shinespark's windup begins: its glow colours her for the windup's length.

#### `keep_spark_glow(self, updates)`

A shinespark flying or crashing keeps its glow going for `updates` more updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How long the glow then has left, in place of what it had. |

#### `begin_shot_glow(self, glow, rainbow)`

A shot of hers starts a glow of her suit: a charged shot's flash, or a hyper shot's rainbow (`rainbow`). It takes the place of one still playing.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow` | text | The glow's name in her colours file. |
| `rainbow` | boolean | Whether it is the hyper beam's, which makes her body shine too. |

#### `appear(self, passed)`

Has her appear where a saved game is taken up (appearing state): she faces out of the screen in no one's hands but the appearance's, and her suit comes to its colours through the glow of the suit she wears, which plays from her next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `passed` | whole number | How many updates of the appearance have passed already: its count and its glow are that far on. |

#### `end_shot_glow(self)`

An elevator's ride setting off ends a charged or hyper shot's glow of her suit where it stands, and starts a full charge's pulse over, as the cartridge's does.

#### `forget_charging_sound_resume(self)`

The grapple beam's firing, like a beam shot, and the gift of the hyper beam take back the asking again of a charge's sound.

#### `set_drain_flash(self, held)`

Something that drains her takes hold of her, or lets her go: while it holds her she flashes, bright on one update and in her suit's colours on the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `held` | boolean | Whether it has hold of her; either way the flash starts from its bright colouring. |

#### `step_colours(self, hurt_count)`

Moves her glows on and shows the colouring her suit takes this update, given the count a hurt stood at as it was counted on (none with no hurt), as the cartridge's handling of her colours does ($91:D6F7). While a suit is being put on she shows that suit's colours and nothing glows.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_count` | whole number | How many updates the hurt had been counted for; none where she is not hurt. |

#### `leaves_screw_pose(self)`

Whether her pose changed since the last update out of one of a spin or a wall jump, with the screw attack on: her pose is her state and the way she faces.

**Gives** boolean: whether it did.

#### `show_suit_colours(self)`

Puts her suit's colours on her at once, as the cartridge's loading of them does ($91:DEBA): play resuming after a pause, and a change of what she has selected that drops her charge. What glowed on her is gone, and a glow that keeps her colours as they are keeps the suit's.

#### `drained_glow_shade(self, step)`

The colouring a drained Samus shows while she glows: the hyper beam's colourings, one for each step of her glow, round and round. How long each is held is the drained state's to say.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | How many steps of her glow have passed (glow step). |

**Gives** text: the colouring's name.

#### `charge_pulse_shade(self)`

A full charge's pulse: with her grapple beam put away, the next colouring of the pulse on every update, in the suit she wears, the charged spin's own while her body is that weapon. Short of a full charge, or with the grapple out, it starts over and shows nothing.

**Gives** text or nil: the colouring's name; null for none.

#### `handled_glow_shade(self, suit)`

The glow that handles her colours this update, as the cartridge's does ($91:D6F7): the shine's while it lasts, and otherwise the screw attack's and the speed booster's ($91:D9B2). It puts her suit's colours or another's on her, or none, or keeps her colours as they are, whatever was put on her this update or what she showed last.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit` | text | The colouring of the suit she is seen in. |

**Gives** loaded: text, holds: boolean, shine: text, screw: text, speed: text: what it puts on her; whether her colours are kept as they are; the shine's colouring, null where no shine glows or a stored one's glow is not shown (stored shine glows); and the screw attack's and the speed booster's, each where that is what is put on her.

#### `screw_glow_shade(self)`

The screw attack's glow: its next colouring, the place going back to the first after the last at once, as the cartridge's does.

**Gives** text or nil: the colouring's name; null for none.

#### `body_glow_shade(self)`

The colouring she shows now that her body glows with: the speed booster's, the screw attack's, the pseudo screw attack's, a full charge's pulse's or a shinespark's, while that is what she shows, and a crystal flash's bubble's through a crystal flash; null otherwise. Presentation alone: nothing of play reads it.

**Gives** text or nil.

#### `body_shines(self)`

Whether her body shines as a lamp does now: through a shinespark, a crystal flash and the screw attack's spin, when her colours are the flash's own and are to be seen at their own brightness, not dimmed by the room's dark. Presentation alone: nothing of play reads it.

**Gives** boolean.

#### `speed_glow_shade(self)`

The speed booster's glow moving on at full boost: the colouring at its place, held for its updates.

**Gives** text: the colouring's name.

#### `stored_shine_glows(self)`

Whether a stored shine's glow shows on this update, asked on each it would colour her: where it does not, her suit shows its own colours and the glow goes on beneath from colouring to colouring.

**Gives** boolean.

#### `shine_glow_shade(self)`

The shine's glow: the shinespark's from its windup until its glow runs out, and otherwise the stored shine's for as long as a shine is stored, the next colouring on every update.

**Gives** text or nil: the colouring's name; null for none.

#### `drain_flash_shade(self, suit)`

The flash of something draining her: its bright colouring on one update and her suit's on the next, turn about, for as long as it holds her.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit` | text | The colouring of the suit she is seen in, shown on every other update. |

**Gives** text or nil: the colouring for this update; null where nothing drains her.

#### `hurt_flash_shade(self, hurt_count, suit)`

A hurt's flash, from the count the hurt stood at: through its coloured counts the hurt's colouring and her suit's show turn about, the hurt's on the odd counts; nothing before or after.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_count` | whole number | How many updates the hurt had been counted for; none where she is not hurt. |
| `suit` | text | The colouring of the suit she is seen in, shown on the even counts. |

**Gives** text or nil: the colouring's name; null for none.

#### `look_after_shown(self, shot_held)`

What is looked at once she has been shown: energy found lost since the last look starts a hurt if none is running (a knockback has started its own by then, on thrown), and the charge's sound, if armed, is asked for again while the attack is still held, as `input` holds it: the input of the update she is shown on.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_held` | boolean | Whether a shot is held on that update. |

#### `hold_away_from_wall(self)`

Notes that the jump off a wall the scheme asked for launched her away from it, the way she now faces: the scheme holds that way for her for a while, from what it is told of her on the next update.

#### `is_charged_for_special_attack(self)`

Whether her beam is the weapon she last fired by, charged as far as its special attack asks for.

**Gives** boolean.

#### `can_throw_spread(self)`

Whether she can throw a spread of bombs: she can lay bombs and none of hers is out, a Power Bomb as much as a bomb.

**Gives** boolean.

#### `situation_of(self, held_to_cartridge)`

What the control schemes are given of her as she stands now, with play held to the cartridge's where `held_to_cartridge`: asked as each update's input is read, and as her update begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `held_to_cartridge` | boolean | Whether play is held to the cartridge's. |

**Gives** something of the game's own, to keep and to give back: how she stands.

#### `take_item_commands(self)`

What the scheme tells her of her items is taken. In another's hands by now, or looking through her scope unless play is held to the cartridge's, she takes none of it, and the controls are told so.

#### `begin_crystal_flash_colouring(self)`

A crystal flash's colouring of her begins.

#### `finish_crystal_flash_colouring(self)`

The crystal flash is done, and its colouring ends at the end of the update after.

#### `power_bomb_blast_ended(self, bomb)`

A power bomb of hers has ended its blast as this update opens: a crystal flash may start this update, if she lies exactly where it lies, and her sounds are then asked for again. The bomb waits to be told. Beneath a message, on an update she does not play, the flash is offered at once, by what was held on the last update she played, as the cartridge offers it whatever the game is doing; nothing is asked for again then.

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb` | power_bomb | The bomb, still in the room until it is told whether a flash takes it. |

#### `crystal_flash_blast_ended(self)`

The blast a crystal flash of hers started has ended: her sounds are asked for again, unless it ended beneath a message, and no flash is offered.

#### `begin_crystal_flash_blast(self)`

The rise of her crystal flash is done: the flash's own blast begins where she has risen to, and the power bomb's hold is let go.

#### `give_up_crystal_flash_blast(self)`

A crystal flash that ends before its rise is done lets the bomb kept for it go.

#### `resume_sounds_after_blast(self)`

As a blast ends, the sounds it turned away are asked for again.

#### `start_crystal_flash_if_offered(self)`

Starts a crystal flash if a power bomb's blast ended where she lies as this update opened, as the cartridge offers one only then; she may be doing anything. Her sounds are then asked for again, by what she is doing once the flash has been offered: a flash begun from a spin asks for the charge's sound, not the spin's.

#### `offer_crystal_flash(self, bomb)`

Offers her the crystal flash as `bomb`'s blast ends: it starts if she lies exactly where the bomb lies and may start one, and otherwise the bomb leaves.

| Given | Written as | What it is |
| --- | --- | --- |
| `bomb` | power_bomb | The bomb, by the whole pixel it lies at; kept for the flash's own blast if one starts. |

#### `suit_divisor(self)`

What her suit divides damage by: a hit's, her ongoing damage's and a Metroid's drain.

**Gives** whole number.

#### `death_look(self)`

The look she shows while dying: the one she had as her energy ran out, whose pictures go on while play goes on beneath her death, until her death takes up its own pose.

**Gives** text.

#### `settle_for_death(self)`

Her death's last pass of play is done, which the controls are told of: a hurt's flicker ends, and a knockback that carried her through that pass carries her no further.

#### `begin_death_pose(self)`

Her death takes up its pose, which she shows from now. A spin she died in has its sound stopped.

#### `show_death_colours(self, step)`

Shows a step of her death's colours: her suit's, in the suit she wears, and those of her body without it.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | Which step, by its place in her death's colours, from 0. |

#### `show_death_whiteout(self, step)`

Shows a step of her death's whiteout in her beams' colours, which whiten with everything about her.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | Which step, by its place in the whiteout, the same as the cover's about her. |

#### `is_drained(self)`

Whether she is drained now.

**Gives** boolean.

#### `can_stand_drained(self)`

Whether, drained, she has the strength to get up; false while she is not drained.

**Gives** boolean.

#### `pose_drained(self, pose)`

Puts her, drained, in a pose; she is left as she is while she is not drained.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose. |

#### `be_drained_in(self, pose)`

Leaves her drained in a pose: drained already she is put in it, and up again she is drained again, what she was doing going on moving her beneath it.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose. |

#### `let_go_from_beam(self)`

Lets her go from the beam that pinned her; she is left as she is while she is not drained.

#### `begin_drained_glow(self)`

Has her, drained, glow with every colour in turn, each held for an update.

#### `slow_drained_glow(self, most)`

Has each colour of her glow held an update longer, up to a most.

| Given | Written as | What it is |
| --- | --- | --- |
| `most` | whole number | The most updates a colour is held. |

#### `end_drained_glow(self)`

Ends her glow.

#### `pin_in_beam(self, can_stand)`

Pinned by a beam that drains her, as Mother Brain's great beam pins her (pinned), able to get up later as `can_stand` says. A crystal flash she is in is held off beneath it, and goes on as the beam lets her go, as the cartridge's beam sets her pose and holds her movement without taking the flash's.

| Given | Written as | What it is |
| --- | --- | --- |
| `can_stand` | boolean | Whether she has the strength to get up when Up is pressed, once she is let go. |

#### `let_fall_drained(self, can_stand)`

Lets her fall drained, on her knees with her feet where they were, as the cartridge's drained setup raises her by the difference of the two heights as it lets her fall, in the air as on the ground: as the giant Metroid's drain ends and as Mother Brain's beam lets her go, which come to the same setting of her pose. A shinespark's crash still playing out, or a crystal flash, goes on carrying her until her fall comes, as the cartridge's setup leaves her movement to the drained pose's own later command; a crash that ends first stands her up as any crash's end does, and a flash that has not ends there, its colouring kept.

| Given | Written as | What it is |
| --- | --- | --- |
| `can_stand` | boolean | Whether she has the strength to get up when Up is pressed. A spark's crash takes no notice of it. |

#### `lose_one_to_drain(self, amount)`

Takes one of a count that holds any, as Mother Brain's beam drains her: one run below nought, as a crystal flash can leave it, is emptied, and the controls are told that it was, as the cartridge's drain puts the item away.

| Given | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The count's name, one of her ammunition's. |

#### `be_shown_unplayed(self, shot_held)`

Shows her on an update she is not played on, as a door's waits and fades show her: what is looked at once she has been shown is looked at then too, by whether a shot is held on that update, and by how the last update she was played on began. So a spin that update ended has its sound's stop asked for again on every such update, as the cartridge asks it, and the first of a door's, on which sounds are still let in, puts it in the queue once more.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_held` | boolean | Whether a shot is held on that update, as the controls say. |

#### `stop_ended_sounds(self, shot_held)`

As the cartridge does once she has been shown: on the update her boost ends the speed booster's sound is stopped, and on the update a spin or a wall jump ends the spin's is. Quicksand that stops her momentum forgets the boost's sound without stopping it. The attack is as `input` holds it: the input of the update she is shown on.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot_held` | boolean | Whether a shot is held on that update. |

#### `middle_of_block_step(self, distance)`

The middle of the block step a change of `distance` whole pixels ends in: where its first go is tried to.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far the body changes, in whole pixels; less than nothing for up. |

**Gives** whole number: how far it is, in whole pixels; less than nothing for up.

#### `hold_name(self)`

The name of how she holds her weapon, for her looks and the heights her shots leave from: her aim's, or, aiming level, how her arm is held where that has pictures of its own. In a jump steering the way she faces it is "moving"; in a jump or a fall with the attack held, or once it has been held in a run, "arm_out"; in a plain fall that has reached its fast-fall speed, "fast". Seized, it is the grab's own.

**Gives** text.

#### `keep_running_arm(self)`

Keeps whether she runs with her arm held out, as the cartridge's running poses do: the attack held with her aim level takes the pose up, and it is kept, whether or not the attack is still held, until the run ends or aims another way.

#### `carry_knockback_on(self, left, counted_this_update)`

Takes on what is left of the knockback a damage boost was counting as she leaves the boost. It goes on counting at the end of each of her updates, and as it runs out her rise is over, whatever she is doing by then. `counted_this_update` says the boost has counted this update of it already, as one that is let go has and one left by landing has not: it is then next counted on the update after.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number of updates left | The updates of the knockback still to come; one that is over leaves her none to carry. |
| `counted_this_update` | boolean | Whether this update is among those already counted off it. |

#### `end_carried_knockback(self)`

Ends what she carries of a knockback she left a damage boost with, as a shinespark's windup ends a knockback.

#### `carried_knockback_ends_now(self)`

Whether the knockback she carries runs out as this update ends: its last update is this one, not yet counted.

**Gives** boolean.

#### `knockback_is_handed_back(self)`

Whether a knockback she left for a damage boost is still the one she is in. Its movement went back to her pose, but, as the cartridge has it, only its time running out finishes it (or a shinespark's windup, which ends any knockback). Until then no hit knocks her back: a hit's time becomes the time it has left.

**Gives** boolean.

#### `note_refill_ended(self)`

A refill from her reserves has ended as this update begins: she is her own again on it.

#### `looks_for_knockback_end(self)`

Whether the end of a knockback she carries is looked for on this update: on an update of her own, and not while she is refilled from her reserves nor on the update that refill ends on. The cartridge's refill does not run the part of her update that finishes a knockback, though the knockback's time is counted through it; so its last update waits, and a hit taken before she is next her own gives it a hit's time to run again.

**Gives** boolean.

#### `grapple(self)`

Her grapple beam, when her scene gives her one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `line_is_out(self)`

Whether her grapple beam's line is out.

**Gives** boolean.

#### `xray_is_open(self)`

Whether her X-ray scope's beam is open.

**Gives** boolean.

#### `line_holds(self)`

Whether her grapple beam's line has hold of something.

**Gives** boolean.

#### `drop_from_line(self)`

Has her grapple beam drop her, where she has one.

#### `flare(self)`

The flare at the end of her arm cannon while she holds a charge.

**Gives** something of the game's own, to keep and to give back or nil.

#### `xray(self)`

Her X-ray scope, when her scene gives her one.

**Gives** something of the game's own, to keep and to give back or nil.

#### `suit_light(self)`

The light that puts a suit on her as she collects it, which her scene must give her: it says how long collecting one lasts.

**Gives** something of the game's own, to keep and to give back.

#### `visual(self)`

How she is drawn, when her scene gives her a picture.

**Gives** something of the game's own, to keep and to give back or nil.

#### `head_turn(self)`

Where her head is in the turn her picture shows (head turn); null while it shows none.

**Gives** number or nil.

#### `parts(self)`

Her parts, as her scene gives them: found by name the first time any is asked for, and kept, as they never change. Each was found by its name every time it was asked for, several times an update, a Godot path made from the name each time.

**Gives** something of the game's own, to keep and to give back.

#### `pour_reserves(self, most)`

Pours up to `most` of her reserves into her energy, one update's worth of the pouring she is made to do by hand. As the cartridge has it, the pouring that fills her or runs them out leaves them empty, and what they lacked of a whole pouring comes back off her energy. Where her reserves keep the rest (reserves keep the rest), she is given no more than she needs and they keep what is left, and the pouring is over on the first update that gives her nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `most` | whole number | The most poured on one update. |

**Gives** one of "poured", "over": whether something was poured with more to follow, or the pouring is over.

#### `end_momentum_turning_in_spin(self)`

Ends her momentum as a spin turns her, and her boost with it, the dash added into her speed already ($91:DE53).

#### `be_released(self)`

Lets her go as Draygon does: standing.

#### `passes_through(self, enemy, downward)`

Whether she passes through an enemy that would stop a move of hers. The cartridge's never does.

| Given | Written as | What it is |
| --- | --- | --- |
| `enemy` | enemy | What stands in her way. |
| `downward` | boolean | Whether the move goes down. |

**Gives** boolean: whether she does.

#### `strikes(self, kind)`

Whether her body is an attack of a kind now.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | text | The kind, one of hit kinds. |

**Gives** boolean: whether it is; not where her data gives her no such power.

#### `strike(self, kind)`

Makes her body an attack of a kind for this update, where her data gives her that power.

| Given | Written as | What it is |
| --- | --- | --- |
| `kind` | text | The kind, one of hit kinds. |

**Gives** boolean: whether her data does.

#### `begin_stage(self, stage)`

Has her count so many completed strides at a stage of her boost before the stage is done, beginning now.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | whole number | The stage, from 0. |

#### `step_roll(self)`

Moves the spring ball's roll on the ground on by one update where it counts as a run ($90:F6A0, $90:F6DA): each picture lasts three updates less her dash's whole pixels, seven under water without the gravity suit, at least one; it holds while her own speed across has no part of a pixel; and each roll completed counts as a stride of a run toward her boost.

#### `roll_picture_length(self)`

How long a picture of the spring ball's roll lasts now.

**Gives** whole number.

#### `scope_withheld(self)`

Whether something that has hold of her keeps her from her scope, as the giant Metroid does while it drains her.

**Gives** boolean.

#### `scope_starts(self, input)`

Whether the X-ray scope starts on this update, asked of a Samus who stands, runs, crouches or is stopped by a wall: she is told to look through it (use xray); time is not held still, as the cartridge's run handler takes the scope up only while it runs; she was so on her update before as well; she is not settling from a landing, nor moving up or down; her grapple beam is put away; nothing that has hold of her withholds it; and no power bomb's blast is under way.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** boolean: whether it does.

#### `take_up_scope(self)`

The scope taken up: she looks through it, unless its beam is still open from before, left on its course or stranded beneath her own control, when taking it up only finishes that beam, as the cartridge's second setup under direct G-Mode does, and she goes on as she is.

**Gives** xray_state or nil: the state she looks through it in; null where she goes on as she is.

#### `stand_up_as_the_scope_ends(self)`

Stands her up as the scope ends that held time still about her own control: a crouched body is left for the crouch, in the scope's state or out of it, and anything else for standing, at once, as the cartridge's end of the scope puts her pose and her movement at rest whatever she was doing (the stand-up glitch), and leaves her speeds as they are. She takes the form outright, her feet where they were and no room felt for it, as the cartridge's end of the scope lifts her middle by as much as the new pose is taller.

#### `keep_what_shot_places_hold(self)`

Has each of her shot places keep the part of a pixel across of what holds it now, for the next shot to take the place: asked as her shots are all cleared at once, when a room is left and when an elevator takes her.

#### `start_from_shot_places(self, weapon, shots)`

Has each shot just fired use up what its place kept, and starts a beam fired straight left a pixel further left unless its place kept enough of a pixel for the move at the muzzle to stay within it.

| Given | Written as | What it is |
| --- | --- | --- |
| `weapon` | something of the game's own, to keep and to give back | What was fired; one whose shots hold none of these places changes nothing. |
| `shots` | table, a list of shot | What the firing launched, at the muzzle still. |

#### `special_attack_shots(self)`

The special attacks, by the one beam she must carry for each: the data file of the shot of its four lights.

**Gives** table of text by text.

#### `special_attack_trail_shots(self)`

The special attacks whose last two lights are shots of their own, by the beam: the data file of that shot.

**Gives** table of text by text.

#### `special_attack_beam(self)`

The beam whose special attack she can let loose: she must carry just one of the wave, ice, spazer and plasma beams. Null when she carries none of them or more than one.

**Gives** text or nil: the beam's name; null for none.

#### `let_loose_special_attack(self, beam)`

Spends a power bomb on a special attack, as the cartridge spends it before the attack is tried, and puts the attack's lights out: the charge is forgotten when they go. With none to spend the attack is had for nothing, as the cartridge's count stops at nought; with none left the last of them is used, whether or not the lights went.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam` | text | The one beam she carries, as special attack beam gives it. |

#### `put_out_special_attack(self, beam)`

The special attack of `beam` puts its four lights out about her, each taking the place of its part among her shots: an attack with a trailing pair lets its last two loose as that shot. It sets her wait to that of her beams' charged shot and sounds. False, and nothing put out, where its kind is refused while a light of its own holds the first place (refused by).

| Given | Written as | What it is |
| --- | --- | --- |
| `beam` | text | The beam whose attack it is, a key of special attack shots. |

**Gives** boolean: whether it was put out.

#### `wall_jump_look(self)`

The look of the wall jump she is in, the spin it has gone into once its launch has been shown; null with no wall jump under way.

**Gives** text or nil.

#### `spin_sound(self)`

The sound of the spin she is in, as the cartridge picks it to ask for again; null when she is in none. A spin jump's is its look's. A wall jump's is the plain spin's through its launch, and from then on that of the spin it went into.

**Gives** text or nil.

#### `strike_in_wall_jump(self)`

A wall jump's body is an attack once its spin is shown, from the update after its launch has run out: the screw attack's where it went into that spin, else the charged spin's where her charge has reached it, whether it went into the plain spin or the space jump's. Its launch is harmless, charged or not. The cartridge's wall jump says so as its movement begins, by how far its pictures have got.

#### `body_breaks_bomb_block(self, power, active)`

Whether her body breaks a block a bomb breaks (body breaks).

| Given | Written as | What it is |
| --- | --- | --- |
| `power` | text | What makes her body an attack, by its name. |
| `active` | boolean | Whether it does now, as her movement left it. |

**Gives** boolean: whether it does.

#### `count_wall_jump(self)`

Counts her wall jump on by one update, as her update ends. As its launch runs out the spin it goes into is chosen, once: the plain one with her head under a liquid and no gravity suit, else the screw attack's, else the space jump's, by what is switched on.

#### `restart_wall_jump_spin(self)`

Play resuming in a wall jump puts her in a spin from its first picture, as the cartridge's handler for a wall jump as play resumes sets her picture whatever it was ($91:E633, $91:E894): the screw attack's spin with the screw attack on (picture 23), else the plain spin (picture 3), whatever else is switched on or wherever she is. So a launch is cut short, a space jump's spin turns plain, and one switched on or off on the pause's pages follows it. The handler sets only her picture, so that picture is held for what the one showing had left. From her next update the spin strikes, glows and sounds as one gone into from the launch does ($90:A734).

#### `respin(self)`

VARIA's respin: a fresh press of jump in a plain jump or a fall starts a spin. Off by default.

**Gives** boolean.

#### `speedkeep(self)`

VARIA's speedkeep: a landing with speed across runs on at that speed. Off by default.

**Gives** boolean.

#### `infinite_space_jump(self)`

VARIA's infinite Space Jump: no window of falling speed for the Space Jump. Off by default.

**Gives** boolean.

#### `turn_aiming_down(self)`

Turning in the air with down held: falling aiming straight down, or with the arm out, down held with the way behind turns Samus, where the cartridge's falls on the way she faces. On by default.

**Gives** boolean.

#### `let_fall_updates(self)`

How many updates the cartridge's drained collapse, begun on its third picture as she is let fall, takes to bring her fall, facing left and facing right: what something else carrying her meanwhile has to end in for her to be taken back from it, and how long one let fall on her knees is held still (let fall drained).

**Gives** whole number: how many updates.

#### `give_hyper_beam(self)`

Gives her the hyper beam: her beam becomes it, with the charge, wave and plasma beams on and the others off. Her charge is kept as it stands, as the cartridge keeps it, until her flare, which the hyper beam counts back from where it stands, has counted its fast ring of sparks back onto its first picture (samus flare).

#### `at_rest_from_scope(self)`

The state she is left in as the scope lets go: crouched if she crouched, else at rest.

**Gives** player_state: the state.

#### `crystal_flash_starts(self)`

Whether a crystal flash can start, as a power bomb's blast ends where she lies: she is asked for one, she is moving neither up nor down, her energy is low, her reserves are empty, and she has enough of every ammunition. What she is doing does not matter.

**Gives** boolean: whether it is so.

#### `fly_from_line(self)`

Moves her through one update of the flight, and says whether it is over: a rise gravity has slowed past rest becomes a fall from rest, and the flight is over, though this update of it is still played; her speed across always slows, and slowed past rest it is at rest; and only a free move upward keeps the flight for another update. A rise at rest is no move upward: the cartridge moves her down by nothing ($90:9127, $90:9440), which ends it.

**Gives** boolean: whether it is so.

#### `moonwalk_aim(self, angle_down_first)`

Her aim in a moonwalk: diagonally as the angle actions ask, level with neither. With both held the one tested first wins: as the cartridge has it, angle-down as a moonwalk is taken up and while she faces left, angle-up while she faces right.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle_down_first` | boolean | Whether angle-down wins where both are held. |

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down": the aim.

#### `spin_look(self)`

The spin she takes up now: the plain one wholly under a liquid that hinders her, else the screw attack's, else the space jump's, by what is switched on.

**Gives** text: "screw_attacking", "space_jumping" or "spin_jumping".

#### `faces_wall_within_reach(self)`

Whether she, spinning, faces a wall within reach of a jump off it, as a move across toward it would find, tried and not made: what a scheme commands the touch controls' wall jump by. Nothing of her is changed by it, as her own feel for the wall changes her, which finds the wall she jumps off.

**Gives** boolean: whether it is so.

#### `fall_from_front_view(self)`

Lets her fall from rest out of the front view, for a movement that goes on beneath it and finds no ground: she faces right, as the cartridge's fall faces left only out of a pose that does, and the front view faces neither way.

**Gives** falling_state: the fall.

#### `has_stored_shine(self)`

Whether she has a shine stored.

**Gives** boolean.

#### `reads_as_holding_shine(self)`

Whether she reads as holding a shine, as a jump into a windup and her body's flicker test it: a stored shine, or a crystal flash's colouring still showing, or what is left of a spark's glow standing uncounted, both of which the cartridge keeps in the stored shine's timer. A finished flash's colouring, ending, is not: the cartridge's finish clears that timer on the update it lets her go.

**Gives** boolean.

#### `spends_shine(self, stance)`

Whether taking up `stance` in a jump spends a stored shine on a shinespark: aiming level with her arm at rest, aiming up, or aiming diagonally up.

| Given | Written as | What it is |
| --- | --- | --- |
| `stance` | something of the game's own, to keep and to give back | How she aims and holds her arm in the jump. |

**Gives** boolean: whether it does.

#### `store_shine(self)`

Stores a shine, as crouching at full boost does.

#### `count_stored_shine(self)`

Counts the stored shine's time down, once an update, and asks for its sound a while after it is stored. As on the cartridge, neither is done while a drained Samus glows, nor on the update a charged shot's or a hyper shot's glow ends and her suit is shown again.

#### `spend_shine(self)`

Ends the stored shine, and with it any crystal flash's colouring that read as one: used up by a shinespark or a crystal flash, or ended as the X-ray's colouring of her takes their place.

#### `is_boosting(self)`

Whether the speed booster has brought her to full speed: she is boosting.

**Gives** boolean.

#### `boost_stage(self)`

How far through the speed booster's stages she is: 0 before the first is done, up to the last when boosting.

**Gives** whole number.

#### `stride_picture(self)`

The picture of her running stride she is at, counted from nought: the stride the boost is counted by, each picture lasting as her dash and the boost's stage have it.

**Gives** whole number.

#### `stride_shown_in(self, steps)`

Which of `steps` pictures shows her stride now, where a timeline draws the one stride in a number of its own, as a mod's may: the one as far through them as she is through the stride play counts, so that a foot comes down where play has it at every pace. Drawn in as many as play counts, it is stride picture. Nothing in play reads it.

| Given | Written as | What it is |
| --- | --- | --- |
| `steps` | whole number | How many pictures the stride is drawn in, one at least; more than it lasts updates, some are passed over. |

**Gives** whole number: the picture, from 0.

#### `begin_stride_picture(self, picture, updates)`

Takes her stride to a picture, to last so many updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | Which picture of the stride, from 0. |
| `updates` | whole number | How many updates it lasts, her slowing among them. |

#### `full_boost_stage(self)`

The last stage of the boost: the one at which she is boosting.

**Gives** whole number.

#### `boost_fully(self)`

Brings her straight to full boost, as a shinespark does.

#### `end_boost(self)`

Ends her boost.

#### `step_footsteps(self)`

Asks for her footsteps' sound on the last update of each picture of her stride that brings a foot down, as the cartridge does: not in a boss's room, not while she holds a shine as the game's tests see it, not once the boost is at its full stage, and not while a scene is showing her. The request counts among the sounds waiting whether or not it is heard.

#### `step_stride(self)`

Moves her running stride on by one update. The speed booster's boost is counted in strides: each one completed with momentum and the dash held counts one off the stage she is at, and with none left the stage is done. How long each picture of the stride lasts depends on what carries her, so the stages come quicker as they go.

#### `count_completed_stride(self)`

Counts a completed stride toward the boost, and says how long the first picture of the next lasts before her slowing. The boost is counted in strides: each one completed with momentum and the dash held counts one off the stage she is at, and with none left the stage is done.

**Gives** whole number: how many updates it lasts.

#### `pace_as_boost_begins(self, admitted, waiting)`

The stage at whose pace her stride starts again as her boost begins: as many as the sounds the echo's request found waiting.

| Given | Written as | What it is |
| --- | --- | --- |
| `admitted` | boolean | Whether the echo's sound is to be heard, and was not turned away. |
| `waiting` | whole number | How many sounds it found waiting. |

**Gives** whole number: the stage, from 0; one past the last where as many sounds waited as there are stages.

#### `stride_picture_updates(self, picture)`

How many updates a picture of her stride lasts now: by her dash and the boost's stage while her movement left her momentum, and otherwise its own length, each slowed as she is. As the cartridge animates her before it answers her input, a run whose input asks nothing, which ends her momentum, is timed as she moved.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | whole number | Which picture of the stride, from 0. |

**Gives** whole number: how many updates.

#### `stride_slowing(self)`

The updates added to each picture of her stride that follows another: as many as her pictures are then held longer, by the liquid she is in or by what clings to her, as the cartridge adds its delay to every picture of her animation.

**Gives** whole number.

#### `show_suit_put_on(self)`

The suit being put on is seen on her from now, as its light shows it.

#### `has_suit(self, suit)`

Whether a suit is hers, or held back until its light shows it.

| Given | Written as | What it is |
| --- | --- | --- |
| `suit` | text | The suit's equipment name. |

**Gives** boolean: whether it is.

#### `suit_item_picture(self)`

The picture the item the suit being put on came from showed as she took it; none where it came from no item in the room. Kept for the light's look, which may show it again once the item is gone.

**Gives** something of the game's own, to keep and to give back or nil.

#### `suit_being_put_on(self)`

The suit that is hers but not yet seen on her, by its equipment's name; empty when none is.

**Gives** text.

#### `waits_to_announce_suit(self)`

Whether she is still held for the suit's item, held until the suit is on: asked each update from the light going out, it counts the light's wait after it (message after) and announces the item as the wait runs out. No when no item is held.

**Gives** boolean: whether she is.

#### `announce_suit_now(self)`

Announces the suit's item held until it was on, at once, if one is held.

#### `turn_to_face_forward(self)`

What the cartridge's turn to face the screen where she stands does to her place, once she has the front view's form (taken with no feeling for room, as the cartridge sets the front pose outright): unless the body she had was the front view's already, she is lifted three pixels, whatever is above her, and the view takes her to have stood there. Her body keeps the shape it had until her next update, so it still says which she had. The states in which she turns so call it as they are entered.

#### `orbit_travel(self)`

How far a crash's echoes have turned about her, which one crash leaves for the next.

**Gives** something of the game's own, to keep and to give back.

#### `followers(self)`

Those that go by what happens to her: the controls, which find her as she comes into a room, and the achievements. She tells each of them and asks nothing of any.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `is_spin_jumping(self)`

Whether she is in a spin jump.

**Gives** boolean.

#### `is_spinning_in_the_air(self)`

Whether she spins in the air: in a spin jump, or off a wall.

**Gives** boolean.

#### `hears_item_selected(self)`

Whether a change of the item selected sounds now: not while she spins in the air, looks through the scope or has the grapple's line out.

**Gives** boolean.

#### `can_be_carried_off(self)`

Whether a claw that carries its catch off can take hold of her now: not while she spins, is on the grapple beam (swinging, held in place by it or against a wall by it), is thrown back by a hurt, or is seized already.

**Gives** boolean.

#### `stands_at_rest(self)`

Whether she stands at rest: standing, facing a side or forward.

**Gives** boolean.

#### `is_space_jumping(self)`

Whether she is in a spin jump that sounds as a space jump.

**Gives** boolean.

#### `show_beam_colours_on(self, thing, shown)`

Shows her colours, as they stand, on something that is not hers, or takes them back from it.

| Given | Written as | What it is |
| --- | --- | --- |
| `thing` | something of the game's own, to keep and to give back | What draws the picture. |
| `shown` | boolean | Whether it is shown them; otherwise they are taken back. |

#### `power(self, name)`

The body power of the given name, or null when her data gives her none of that name.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The power's name in her data, one of hit kinds. |

**Gives** something of the game's own, to keep and to give back or nil: the power; null for none.

#### `take_hit_regardless(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Lands a hit on her whether or not a hit a moment ago has made her safe: the few things of the cartridge that test for her themselves and do not ask, as Mother Brain's rings. She is hurt, safe afresh and knocked back as by any hit.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched": what came of it.

#### `shows_echoes(self)`

Whether her echoes are shown: not in a shinespark a look shows in the game's place.

**Gives** boolean.

#### `medium_last_entered(self)`

The medium she was in as her last update ended: that of the liquid her feet were then in, whatever her suit makes of it, or air. The cartridge remembers it as her animation runs, and her space jump reads it.

**Gives** something of the game's own, to keep and to give back.

#### `body_as_move_down_began(self)`

Her body as the cartridge's blocks find it as her move up or down meets them: as the first of this update's began, before whatever it and the change of pose a landing makes do to her, as the cartridge reads her place and her half-height as of then ($90:E6B0, $90:EC22); as it is on an update she makes none.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `y_as_move_down_began(self)`

Where she was up and down as the first move up or down of this update began (body as move down began).

**Gives** number.

#### `moves_as_airborne(self)`

Whether what she is doing is one of the cartridge's movements of the air, which is not whether anything lies under her: a jump, a spin, a fall, a wall jump, the flight out of a swing on the grapple beam, and the ball off the ground. Thrown by a bomb she is as she was thrown (moves as airborne). Thrown back by a hurt or boosted by one, turning about in the air, changing her posture, on the grapple beam, or in any of her special moves she is not, wherever she is. What chooses by her movement and not by her place, as Mother Brain chooses her attacks, asks this.

**Gives** boolean.

#### `asks_another_pose(self, asked?)`

Whether this update's input, which asked `asked` of the state she is in, asks her for a pose other than the one she is in: another state, the same one aiming another way, or a taller form her crouch had no room for, which is asked for all the same. Input that asks for nothing asks for none.

| Given | Written as | What it is |
| --- | --- | --- |
| `asked` | player_state; may be left out | What the input asked for; null for nothing, her own state where it goes on. |

**Gives** boolean: whether it does.

#### `cap_view_after_placing(self)`

Has the view take her to have moved no more than placed view cap each way on this update, once something has put her where she now is: the view follows the placement by that much and its one pixel more.

#### `cap_view_as_held(self)`

Holds the view to following her by placed view cap and its one pixel more, each way, once a Yapping Maw or Draygon has placed her, as the cartridge's cap for those two does: where she stands that far or further from where the view takes her to have stood, she is taken to have stood that far off, on the side she moved toward, past her and not behind her. Only the distance reaches the view, which goes the way she went; the side decides which of the two parts of a pixel is taken from the other. A view that has tracked nothing since it was placed is left as it is.

#### `launch_shinespark(self, across, down)`

Launches her in a shinespark at once, whatever she is doing, with no shine stored needed and no windup: she first moves in it on her next update. A shine she has stored is spent. The way she faces is left as it is.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | The way she flies across: 1 right, -1 left, 0 neither. |
| `down` | whole number | The way she flies up or down: -1 up, 0 neither. |

#### `first_shot_stands(self)`

Where what holds the first of her shots' places stands, a shot or what a shot left there, and the room's corner when nothing holds it. The cartridge's Metroids, struck by a shot or a bomb, are pushed away from here, and not from what struck them.

**Gives** x: number, y: number.

#### `highest_shot_stands(self, flying_only)`

Where what holds the highest of her shots' places that holds anything stands; null when none does. The cartridge's pirates watch that one alone, and look no lower when it is far off: a walking pirate counts a shot and what a shot left, a ninja only a shot still flying (`flying_only`).

| Given | Written as | What it is |
| --- | --- | --- |
| `flying_only` | boolean | Whether a place held only by what a shot left behind it is passed over. |

**Gives** x: number or nil, y: number or nil: the place; null for none.

#### `clear_shot_place(self, place)`

Empties one of her shots' places, counted from nought: what holds it is gone with no ending of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `place` | whole number | The place, from 0. |

#### `shot_places(self)`

The numbered places her shots hold.

**Gives** something of the game's own, to keep and to give back.

#### `shots_pool(self)`

The pool her beams, missiles and super missiles share their places in.

**Gives** text.

#### `in_a_jumps_pose(self)`

Whether she is in a jump's or a fall's pose: jumping, falling, or thrown upright by a bomb, which keeps her jump's pose.

**Gives** boolean.

#### `is_angle_held(self, input)`

Whether `input` asks for an aim that is not one of the directions: either angle, or up.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on an update. |

**Gives** boolean: whether it does.

#### `next_run_pose(self, already_running)`

The pose she runs in next: as she aims; else with her arm out once she has fired, for as long as she runs on without aiming; a run just begun has not fired yet.

| Given | Written as | What it is |
| --- | --- | --- |
| `already_running` | boolean | Whether she was running on the update before. |

**Gives** one of "plain", "firing", "aimed_up", "aimed_straight_up", "aimed_down": the pose.

#### `first_jump_aim(self, from)`

The aim of the first pose of a jump from the ground, as the cartridge chooses it on the press: from standing, up with up held, else diagonally up with the angle-up action or aiming up held, else diagonally down with the angle-down action held, else level; from anything else, level.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | player_state | What she jumps from. |

**Gives** one of "forward", "diagonal_up", "up", "diagonal_down", "down": the aim.

#### `hold_hurt_for_spark(self)`

A flying shinespark holds a hurt at its own count: none is heard while it flies, nor colours her.

#### `end_hurt(self)`

A shinespark's windup and its crash end a hurt.

#### `count_hurt(self)`

Counts a hurt on, once an update, just before her colours are chosen, and says the count it stood at, which her colours read for its flash (none with no hurt): on its count of the sound she is heard to be hurt; the count it reaches for recovery asks again for the sound the hurt cut short; and it ends on reaching its last. While a suit is being put on it is not counted, as nothing but the suit colours her.

**Gives** whole number: the count it stood at.

#### `recover_sound_after_hurt(self)`

Asks again, at the priority that gives way late, for the sound a hurt cut short: her spin's while she spins, or else arms the charge's sound to be asked for again where a charge has begun to sound and the attack is held; with her grapple beam out, the grapple's own sound and nothing else. A wall jump asks for neither: which of the spin's sounds is its own is not kept.

#### `reconcile_after_pause(self)`

What follows, as a pause ends, from what was switched on or off on its pages. Her beams show the colours of those now switched on. With the speed booster switched on, a run that has its momentum and no boost begun begins one; with it switched off her boost and her run's momentum end and her echoes are gone at once. With the spring ball switched either way, the ball is taken to be on the ground where it is.

#### `forget_moves_shots_take(self)`

Clears the record of her moves that a shot takes its share of her speed from, as the cartridge does once her shots have been fired and have moved, before the enemies act ($90:EB05). It is cleared as she comes to move; what becomes a shot of hers on an enemy's turn before that, turned another way, has it cleared first, and so takes nothing of her movement. Not while her reserves refill her or she is dying: the cartridge clears it only where it handles her firing, which it does not then (it does under the X-ray scope), so what her last moves recorded is still there for the first shot afterwards.

#### `show_new_beam_colours(self)`

Shows the colours of the beams she has switched on, if she owns a beam she did not when this last looked.

#### `choose_own_state(self, current)`

What this update's input asks of the state she is in where she answers it in a way of her own; null to leave the asking to the state.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | The state she is in. |

**Gives** player_state or nil: the state asked for; null for none of her own.

#### `keeps_landing_aim(self, current)`

Whether she keeps, on this update, the aim she landed in: she is settling from a landing she came down aiming up or diagonally in, and nothing is held that the landing's pose answers (no direction, no aim, no fresh jump and no fresh press of down; the attack alone is nothing to it), as the cartridge's aimed landings keep their aim until they end in the aimed stand. On the update the landing's own end falls the standing state asks nothing of her aim itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `current` | player_state | What she is doing; only a stand still settling keeps an aim so. |

**Gives** boolean: whether she does.

#### `raised_by_dash(self, speed, off_wall)`

A jump's launch speed raised by her dash (launch speed).

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | The jump's own speed up. |
| `off_wall` | boolean | Whether she jumps off a wall, and not off the ground. |

**Gives** number: the speed up, in pixels an update.

#### `grapple_asked(self, input)`

Whether she is told to fire the grapple's line: pressed afresh on this update or kept from the one before, as the cartridge's line, out of reach of the pose a press found her in, as a turn's, fires on the next update if her pose then lets it. A line out takes no second press.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** boolean: whether she is.

#### `grapple_asked_afresh(self, input)`

Whether she is told to fire the grapple's line by a press of this update.

| Given | Written as | What it is |
| --- | --- | --- |
| `input` | something of the game's own, to keep and to give back | What she is told on this update. |

**Gives** boolean: whether she is.

#### `is_moonwalk_jump_turn(self, state)`

Whether `state` is the turn a moonwalk made with the jump.

| Given | Written as | What it is |
| --- | --- | --- |
| `state` | player_state | What she is in, or was: only that very turn is, not another like it. |

**Gives** boolean: whether it is.

#### `handed_way(self)`

The way the shot handed to the turn she is in leaves; none when she is in no such turn.

**Gives** facing: one of "left", "right" or nil, aim: one of "forward", "diagonal_up", "up", "diagonal_down", "down" or nil.

#### `note_elevator_stand(self, under_left, under_top, under_width, under_height)`

Her step down was stopped over `under`, the row of pixels beneath her feet: when what stopped it first is the blocks an elevator rests on, she has stood at its door, which the elevator hears of on its next turn. Her blocks are tried from the left on an even update and from the right on an odd one.

| Given | Written as | What it is |
| --- | --- | --- |
| `under_left` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |
| `under_top` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |
| `under_width` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |
| `under_height` | whole number | That row, a pixel tall and as wide as her body, in the room's pixels. |

#### `stand_up_refused(self, to)`

Whether a crouch the input asked to carry on, `to`, is a stand-up refused for want of room: a fresh press of up, or the way she faces held, asks a crouch to stand.

| Given | Written as | What it is |
| --- | --- | --- |
| `to` | player_state | What the input leaves her in; anything but a crouch was not refused so. |

**Gives** boolean: whether it is.

#### `silence_low_energy_warning(self)`

Turns the low-energy warning off and stops what sounds on its channel, as a save station that fills her does as it begins (save refill): while her energy is still low the warning starts again on her next update.
