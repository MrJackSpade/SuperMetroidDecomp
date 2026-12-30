# What the game offers mods' code: mother_brain

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain

Mother Brain. At first she is a brain in a glass tank, behind the Zebetites, with her turrets and Rinkas firing; only missiles hurt her, and they must break the tank too. Beaten there, she seems to die: the room goes grey, her tank's pipes fall away, and she drops to the floor, where a body rises under her. Then she walks, and attacks with rings from her mouth, bombs, a beam from her eye and a beam from her hand, until what happens next is told in the rest of her fight.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain: what you can call

#### `self:step_death(samus)`

Plays one step of her death and of the escape's beginning.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, let go of as the escape begins if she is still on her knees. |

**Gives** boolean: whether the next step is played within this update too.

#### `self:burst(mixed)`

She bursts every so often at the next group of places in turn: smoke at two of them early on; later, at all four, smoke mostly, a small blast sometimes and now and then a big one.

| Given | Written as | What it is |
| --- | --- | --- |
| `mixed` | boolean | Whether it is the later kind, at all four places of a group and nearly twice as often. |

#### `self:step_body_blasts()`

Her bursts stay on her body as it moves.

#### `self:rot_corpse()`

Her corpse crumbles from the bottom up, a row at a time, each leaving a puff of dust beside it. Returns whether any of it is left.

**Gives** boolean: true while any of it is left.

#### `self:step_drain()`

Plays one step of her being drained by the giant Metroid.

**Gives** boolean: whether the next step is played within this update too.

#### `self:step_stagger()`

Her stagger: forward and back across the room, more slowly each time, with a pause at each end. Returns whether the last of it is done.

**Gives** boolean: true once the last of it is over.

#### `self:keep_shaking()`

The room does not stop shaking once the alarm has started: whenever something has given its shake a length and that has run out, it shakes on again with no length, with whatever look the room's shake has by then.

#### `self:burst_at_escape_door()`

Dust and blasts go off at the way out, at its places in turn.

#### `self:step_flying_fragments()`

The pieces of the way out fly into the room, slowing and falling, and end in dust.

#### `self:told_when_locked()`

What is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_locked(told_when_locked)`

Sets it: what is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_locked` | something of the game's own, to keep and to give back | What is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall. |

#### `self:stopped_as_she_falls()`

What is told "stop" as she seems to die: her Rinkas' sources.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_stopped_as_she_falls(stopped_as_she_falls)`

Sets it: what is told "stop" as she seems to die: her Rinkas' sources.

| Given | Written as | What it is |
| --- | --- | --- |
| `stopped_as_she_falls` | something of the game's own, to keep and to give back | What is told "stop" as she seems to die: her Rinkas' sources. |

#### `self:told_of_room()`

What changes her room for her. It is told "set_up" as her room is set up: the acid is sent on its rise. It is told "wall_off" as her seeming death begins: the way back is walled off, and her way out too where it stands open. It is told "flash_begins" as her room begins to flash: the ceiling's patch is laid and the acid drains. It is told "pipe_falls_" and a pipe's number, counted from none in the order they let go, the update after that pipe lets go: where it stood is cleared. It is told "brain_lands" as her brain comes to rest on the floor: the acid lies still. It is told "mural_shows_" and a row's number, counted from none, as that row of the wall behind her shows through. It is told "escape_begins" as the dust at her way out ends, after her death: the escape is recorded as started. It is told "way_out_opens" as she blows her way out open: the way out's patch is laid. It is told "flash_" and an image's number, counted from none, each update her room flashes: the room is shown in that image's colours, and "brain_lands" has it keep its steady grey. It is told "lights_out" as the giant Metroid is struck its last, and "lights_back_" and a step's number, counted from none, as the room's lights come back a step at a time.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_room(told_of_room)`

Sets it: what changes her room for her. It is told "set_up" as her room is set up: the acid is sent on its rise. It is told "wall_off" as her seeming death begins: the way back is walled off, and her way out too where it stands open. It is told "flash_begins" as her room begins to flash: the ceiling's patch is laid and the acid drains. It is told "pipe_falls_" and a pipe's number, counted from none in the order they let go, the update after that pipe lets go: where it stood is cleared. It is told "brain_lands" as her brain comes to rest on the floor: the acid lies still. It is told "mural_shows_" and a row's number, counted from none, as that row of the wall behind her shows through. It is told "escape_begins" as the dust at her way out ends, after her death: the escape is recorded as started. It is told "way_out_opens" as she blows her way out open: the way out's patch is laid. It is told "flash_" and an image's number, counted from none, each update her room flashes: the room is shown in that image's colours, and "brain_lands" has it keep its steady grey. It is told "lights_out" as the giant Metroid is struck its last, and "lights_back_" and a step's number, counted from none, as the room's lights come back a step at a time.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_room` | something of the game's own, to keep and to give back | What changes her room for her. It is told "set_up" as her room is set up: the acid is sent on its rise. It is told "wall_off" as her seeming death begins: the way back is walled off, and her way out too where it stands open. It is told "flash_begins" as her room begins to flash: the ceiling's patch is laid and the acid drains. It is told "pipe_falls_" and a pipe's number, counted from none in the order they let go, the update after that pipe lets go: where it stood is cleared. It is told "brain_lands" as her brain comes to rest on the floor: the acid lies still. It is told "mural_shows_" and a row's number, counted from none, as that row of the wall behind her shows through. It is told "escape_begins" as the dust at her way out ends, after her death: the escape is recorded as started. It is told "way_out_opens" as she blows her way out open: the way out's patch is laid. It is told "flash_" and an image's number, counted from none, each update her room flashes: the room is shown in that image's colours, and "brain_lands" has it keep its steady grey. It is told "lights_out" as the giant Metroid is struck its last, and "lights_back_" and a step's number, counted from none, as the room's lights come back a step at a time. |

#### `self:part_of_a_pixel_left_in_first_place()`

The part of a pixel, down, left in the first of those places, which the giant Metroid takes last of all and arrives with: none where no pipe has held it since her fall began.

**Gives** whole number.

#### `self:set_part_of_a_pixel_left_in_first_place(part_of_a_pixel_left_in_first_place)`

Sets it: the part of a pixel, down, left in the first of those places, which the giant Metroid takes last of all and arrives with: none where no pipe has held it since her fall began.

| Given | Written as | What it is |
| --- | --- | --- |
| `part_of_a_pixel_left_in_first_place` | whole number | The part of a pixel, down, left in the first of those places, which the giant Metroid takes last of all and arrives with: none where no pipe has held it since her fall began. |

#### `self:step_room_flash()`

Shows her room's flash one update further on, by telling what changes her room the image it has come to (told of room). Its images are counted from the update it starts, which shows none, so the first is seen one update less than the rest.

#### `self:read_fake_death_values()`

Takes what her values give of her seeming death and her rising, and then of the fights after them.

#### `self:begin_descent()`

Begins her seeming death: the way back is walled off, and so is her way out again where a randomizer's world has it stand open before her death opens it.

#### `self:step_descent(samus)`

Moves her seeming death on by one update; a pause that is set counts its first update at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, held still for a part of it. |

#### `self:step_fake_death_explosions()`

A blast goes off every few updates, at places that come round in turn; as often as not it is only smoke.

#### `self:step_tube_collapse()`

The pipes of her tank let go one after another; where each stood is cleared the update after it falls.

#### `self:step_falling_tubes()`

Lets the falling pipes fall, once her own step and her push are over: on the cartridge each is an enemy of its own, taking its turn after hers. The main one carries her brain down; where it lands, her body is waiting.

#### `self:solid_for(drop)`

The solid a pipe that falls as one of the cartridge's enemies stands as, solid to Samus by its radius about where it starts; none for a pipe from the top, which is one of the cartridge's shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop` | something of the game's own, to keep and to give back | The pipe, whose half size is the solid's. |

**Gives** text, the name of the part or nil: the solid; none for a pipe that stands as nothing.

#### `self:keep_solid_on(tube)`

Keeps a falling pipe's solid about the pipe, wherever she herself is.

| Given | Written as | What it is |
| --- | --- | --- |
| `tube` | something of the game's own, to keep and to give back | The pipe; one with no solid is left as it is. |

#### `self:land_brain()`

Her brain comes to rest on the floor, and the room is still.

#### `self:step_ascent()`

Moves her rising on by one update, at the end of which her second fight begins.

#### `self:step_finish_off(samus)`

Plays one step of her finishing off a weak Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she toys with. |

**Gives** boolean: whether the next step is played within this update too.

#### `self:toy_with_samus(samus)`

With Samus on her knees she mostly watches, now and then leaning down over her or standing again, and now and then spitting rings or a bomb, though never what would kill. Once four rings would nearly do it, she stops.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked how much energy they have and would lose to her shots. |

#### `self:hit_of(shot)`

The hit of one of her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot's name in her data. |

**Gives** damage: whole number, kinds: text, the hit's kinds with a space between each: the hit, as the shot would do it.

#### `self:maybe_change_posture(roll)`

One time in four she changes how she stands: leaning down if upright, and upright if leaning.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll` | whole number | The number drawn, whose lowest eight binary digits decide it. |

#### `self:call_baby()`

Brings the giant Metroid into the room.

#### `self:begin_extending_neck()`

Has her head bob slowly for a while, after which she gathers the beam.

#### `self:retract_head()`

Draws her head back.

#### `self:step_rainbow(samus)`

Plays one step of her great beam.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it is fired at. |

**Gives** boolean: whether the next step is played within this update too.

#### `self:beam_is_firing()`

Whether the great beam is firing.

**Gives** boolean.

#### `self:start_active_beam(samus)`

The beam takes hold of Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, pinned in the beam from now, and able to stand after it with energy enough. |

#### `self:widen_beam()`

Widens the beam by one update's worth, up to its widest.

#### `self:aim_beam(samus)`

Turns the beam toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it is aimed at. |

#### `self:continue_beam(samus, widening)`

What the beam does every update it fires: its sound, her colours, its aim, and a blast on Samus every few updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds, about whom its blasts go off. |
| `widening` | boolean | Whether it widens as well, as it does until it is let run out. |

#### `self:go_on_after_pause()`

The pause hushed her great beam's sound, which sounds on while the beam holds Samus and while the Metroid drains her: it is asked for again, as her unpause hook asks for it ($A9:8763, #5642).

#### `self:stop_beam_sound()`

Ends the beam's sound, with the sound her data names for that.

#### `self:step_following_blasts(samus)`

The blasts of the beam stay on Samus as she is thrown about.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player they stay on. |

#### `self:throw_samus_toward_wall(samus)`

Throws Samus along the beam toward the far wall. Returns whether she is against it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player; one the beam no longer holds counts as being there. |

**Gives** boolean: true once she is against the wall.

#### `self:move_samus_across(samus, by)`

Moves Samus across by the beam's push. Returns whether she has reached the wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, moved with no terrain asked. |
| `by` | number | How far right; left, where less than nothing. |

**Gives** boolean: true once she has reached the wall.

#### `self:move_samus_down(samus, by)`

Moves Samus up or down by the beam's push. Returns whether she has reached the ceiling or the floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, moved with no terrain asked. |
| `by` | number | How far down; up, where less than nothing. |

**Gives** boolean: true once she has reached the ceiling or the floor.

#### `self:drain_samus(samus)`

The beam takes Samus's energy every update, and her missiles and bombs as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, who loses half as much energy with equipment that protects her from it. |

#### `self:drop_samus(samus)`

Lets Samus drop from the wall, drifting back from it. Returns whether she has landed.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player; one no longer on her knees counts as having landed. |

**Gives** boolean: true once she has landed.

#### `self:show_beam()`

Shows the beam as a wedge from her mouth, as wide as it has grown.

#### `self:step_third_phase()`

Plays one step of her fight in her last form.

**Gives** boolean: whether the next step is played within this update too.

#### `self:step_third_walk(roll)`

Her walking in her last form. Left alone she earns her way to a step forward and then keeps coming; with her advance spent by Samus's shots she backs off fast, then a little more, and starts again.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll` | whole number | The number last drawn, whose second binary digit says how fast a step forward is. |

#### `self:step_third_neck()`

Her neck in her last form: it bobs, and after the hyper beam throws her head back, swings down again for a volley.

#### `self:baby()`

The definition of the giant Metroid that comes to Samus's aid, a data file of the assets.

**Gives** text.

#### `self:set_baby(baby)`

Sets it: the definition of the giant Metroid that comes to Samus's aid, a data file of the assets.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby` | text | The definition of the giant Metroid that comes to Samus's aid, a data file of the assets. |

#### `self:told_when_escape_begins()`

What is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_escape_begins(told_when_escape_begins)`

Sets it: what is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_escape_begins` | something of the game's own, to keep and to give back | What is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for. |

#### `self:late_stage()`

The part of her late fight she is in.

**Gives** one of "rainbow_beam", "finishing_off", "drained", "reviving", "third_phase", "dying".

#### `self:set_late_stage(late_stage)`

Sets it: the part of her late fight she is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `late_stage` | one of "rainbow_beam", "finishing_off", "drained", "reviving", "third_phase", "dying" | The part of her late fight she is in. |

#### `self:rainbow_stage()`

The step of her rainbow beam she is at.

**Gives** one of "extend_neck", "start_charging", "retract_neck", "wait_for_charge", "extend_neck_down", "start_firing", "move_samus_toward_wall", "pin_samus_to_wall", "start_draining_samus", "draining_samus", "finish_firing", "let_samus_fall", "wait_for_samus_to_land", "lower_head", "decide_next_action".

#### `self:set_rainbow_stage(rainbow_stage)`

Sets it: the step of her rainbow beam she is at.

| Given | Written as | What it is |
| --- | --- | --- |
| `rainbow_stage` | one of "extend_neck", "start_charging", "retract_neck", "wait_for_charge", "extend_neck_down", "start_firing", "move_samus_toward_wall", "pin_samus_to_wall", "start_draining_samus", "draining_samus", "finish_firing", "let_samus_fall", "wait_for_samus_to_land", "lower_head", "decide_next_action" | The step of her rainbow beam she is at. |

#### `self:baby_there()`

The giant Metroid while it is in the room, alive and not on its way out, as her rings ask, which it shields Samus from; null otherwise.

**Gives** mother_brain_baby or nil.

#### `self:is_drained_lifeless()`

Whether the Metroid has drained the life from her; she stays so until she wakes.

**Gives** boolean.

#### `self:read_late_fight_values()`

Takes what her values give of her great beam, and then of her death.

#### `self:begin_late_fight()`

Her second health is gone: she begins to gather her great beam.

#### `self:step_late_fight(samus)`

Moves her late fight on by one update: a step that says so goes straight on into the next within it. Her colours and her beam are shown after.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she fights. |

#### `self:on_late_fight_head_cue(parts, samus)`

Acts on the cues of her brain's timelines that only her late fight gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |
| `samus` | player | Samus, whom she strikes at. |

#### `self:is_dark()`

Whether her glows give off nothing now: they shine only while her colours go round the rainbow as she fires her beam, her body flashing every colour in turn with it.

**Gives** boolean.

#### `self:step_late_colours()`

Her colours: every colour in turn while her beam fires, and by her health once she has come back.

#### `self:step_revival()`

Plays one step of her coming back to life and of her killing the giant Metroid.

**Gives** boolean: whether the next step is played within this update too.

#### `self:mouth_offset()`

Where her mouth is from her head.

**Gives** x: number, y: number.

#### `self:bomb_count()`

How many of her bombs are still bouncing.

**Gives** whole number.

#### `self:step_second_phase(samus)`

Moves her second fight on by one update.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she fights. |

#### `self:think()`

Decides what to do next: with her health gone, the end of this part of her fight; otherwise to pace, attack, or fire from her hand.

#### `self:pace()`

Her pacing. Each turn of thought earns her a little toward a step forward; a shot at her head takes it away, and with none left she backs off.

#### `self:step_forward()`

Takes a step forward, unless she is as far forward as she comes, and leaves her half way to earning the next.

#### `self:walk_forward(target_x, speed)`

Walks forward toward a place. Returns whether she is there, or can go no further.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | whole number | How far across the room she is to pass, in pixels. |
| `speed` | text | How fast she steps, as the walks are named: "really_fast", "fast", "medium", "slow" or "really_slow". |

**Gives** boolean: true once she is there, or can go no further.

#### `self:walk_backward(target_x, speed)`

Walks backward toward a place. Returns whether she is there, or can go no further.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | whole number | How far across the room she is to come back to, in pixels. |
| `speed` | text | How fast she steps, as the walks are named: "really_fast", "fast", "medium", "slow" or "really_slow". |

**Gives** boolean: true once she is there, or can go no further.

#### `self:try_crouch()`

Has her crouch, beginning as she stands still.

**Gives** boolean: whether she is crouched.

#### `self:try_stand()`

Has her get to her feet, from a crouch or from leaning; anything else she is doing is left to end.

**Gives** boolean: whether she stands.

#### `self:choose_attack(samus)`

Picks an attack by where Samus is and by chance, and then rests a while.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked whether they move as in the air and how high they are. |

#### `self:decide_bomb_walk()`

Before a bomb she nearly always backs off a little way first.

#### `self:decide_bomb_crouch()`

As often as not she throws the bomb standing; otherwise she crouches first.

#### `self:throw_bomb()`

Starts her brain on the throw of a bomb, which its timeline's cue lets go.

#### `self:aim_laser_quickly(samus)`

Swings her head toward Samus's height, fast, before the laser.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she aims at. |

#### `self:step_hand_beam()`

The beam from her hand: she backs right off, waits for her bombs to be gone, and fires.

#### `self:begin_hand_beam()`

Gathers the beam at her hand and aims it at Samus. With no place free in the room for its glow there is no beam, and what a beam still laying itself down goes by is left as it was.

#### `self:lay_hand_beam_piece()`

Lays down the next piece of the beam from her hand: a step further along its line and knocked a little off it by chance. One that lands outside the fighting floor blows up instead. With no place free in the room for it nothing is laid down, nothing blows up and no number is drawn, and the beam goes on from where it was.

#### `self:on_head_cue(cue, samus)`

Acts on a cue of her brain's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, its parts divided by colons; one not known here is left to the late fight's. |
| `samus` | player | The player her rings are aimed at. |

#### `self:aim_rings(target_x, target_y)`

Aims her rings at a place: at it if it lies ahead of and a little below or above her mouth, and otherwise as near as she can turn them. Angles here are in 256ths of a turn from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, Samus's or the giant Metroid's. Across. |
| `target_y` | number | The place in the room, Samus's or the giant Metroid's. Down. |

#### `self:escape_music()`

The music of the escape, by name.

**Gives** text.

#### `self:set_escape_music(escape_music)`

Sets it: the music of the escape, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape_music` | text | The music of the escape, by name. |

#### `self:escape_door_place()`

Where the way out is, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_escape_door_place(x, y)`

Sets it: where the way out is, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where the way out is, in the room's pixels. Across. |
| `y` | whole number | Where the way out is, in the room's pixels. Down. |

#### `self:read_death_values()`

Takes what her values give of her death and of the way out.

#### `self:triggered(what)`

Told a word by a trigger of the room, a rule or another thing of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; one she does not know is an error. |

#### `self:stumble_from_baby()`

The Metroid has flown into her face: she stumbles back a step.

#### `self:be_drained_by_baby()`

The Metroid has latched on and begun to drain her.

#### `self:prepare_for_last_baby_attack()`

The Metroid, hurt, has let go of Samus: she backs off for her last volley at it.

#### `self:fire_last_baby_attack()`

The Metroid is coming at her: she fires her last volley at it.

#### `self:begin_third_phase()`

The Metroid is dead and Samus has its gift: her last form's fight begins.

#### `self:put_lights_out()`

Puts her room's lights out, by telling what changes her room (told of room): the room's own pictures in the colours her data gives for it.

#### `self:lights_back_steps()`

How many steps her room's lights come back by.

**Gives** whole number.

#### `self:show_lights_back(step)`

Shows one step of her room's lights coming back, by telling what changes her room (told of room); the last stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step, counted from none and less than lights back steps. |

#### `self:push_unhittable_updates()`

How many updates a push of hers leaves Samus unhittable, as the cartridge's push does whether or not she already was.

**Gives** whole number.

#### `self:set_push_unhittable_updates(push_unhittable_updates)`

Sets it: how many updates a push of hers leaves Samus unhittable, as the cartridge's push does whether or not she already was.

| Given | Written as | What it is |
| --- | --- | --- |
| `push_unhittable_updates` | whole number | How many updates a push of hers leaves Samus unhittable, as the cartridge's push does whether or not she already was. |

#### `self:push_knockback_updates()`

How many updates a push of hers knocks Samus back for.

**Gives** whole number.

#### `self:set_push_knockback_updates(push_knockback_updates)`

Sets it: how many updates a push of hers knocks Samus back for.

| Given | Written as | What it is |
| --- | --- | --- |
| `push_knockback_updates` | whole number | How many updates a push of hers knocks Samus back for. |

#### `self:standing_place()`

Where her body stands once it has risen, in the room's pixels, before it rises.

**Gives** x: whole number, y: whole number.

#### `self:set_standing_place(x, y)`

Sets it: where her body stands once it has risen, in the room's pixels, before it rises.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where her body stands once it has risen, in the room's pixels, before it rises. Across. |
| `y` | whole number | Where her body stands once it has risen, in the room's pixels, before it rises. Down. |

#### `self:risen_y()`

How far down the room her body has risen to.

**Gives** whole number.

#### `self:set_risen_y(risen_y)`

Sets it: how far down the room her body has risen to.

| Given | Written as | What it is |
| --- | --- | --- |
| `risen_y` | whole number | How far down the room her body has risen to. |

#### `self:current_form()`

The form she is in.

**Gives** one of "glass", "fake_death", "second_phase", "drained", "third_phase".

#### `self:set_current_form(current_form)`

Sets it: the form she is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `current_form` | one of "glass", "fake_death", "second_phase", "drained", "third_phase" | The form she is in. |

#### `self:current_stage()`

The stage of her fight up to its last part.

**Gives** one of "glass", "descent", "ascent", "second_phase", "late_fight".

#### `self:set_current_stage(current_stage)`

Sets it: the stage of her fight up to its last part.

| Given | Written as | What it is |
| --- | --- | --- |
| `current_stage` | one of "glass", "descent", "ascent", "second_phase", "late_fight" | The stage of her fight up to its last part. |

#### `self:current_pose()`

How her body stands.

**Gives** one of "standing", "walking", "crouching", "crouched", "death_beam", "leaning".

#### `self:set_current_pose(current_pose)`

Sets it: how her body stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `current_pose` | one of "standing", "walking", "crouching", "crouched", "death_beam", "leaning" | How her body stands. |

#### `self:head_health()`

What is left of her brain's health.

**Gives** whole number.

#### `self:set_head_health(head_health)`

Sets it: what is left of her brain's health.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_health` | whole number | What is left of her brain's health. |

#### `self:brain_on_neck()`

Whether her brain is shown on her neck.

**Gives** boolean.

#### `self:set_brain_on_neck(brain_on_neck)`

Sets it: whether her brain is shown on her neck.

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_on_neck` | boolean | Whether her brain is shown on her neck. |

#### `self:body_touches()`

Whether her body pushes Samus away.

**Gives** boolean.

#### `self:set_body_touches(body_touches)`

Sets it: whether her body pushes Samus away.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_touches` | boolean | Whether her body pushes Samus away. |

#### `self:brain_touches()`

Whether her brain pushes Samus away.

**Gives** boolean.

#### `self:set_brain_touches(brain_touches)`

Sets it: whether her brain pushes Samus away.

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_touches` | boolean | Whether her brain pushes Samus away. |

#### `self:neck_touches()`

Whether her neck pushes Samus away.

**Gives** boolean.

#### `self:set_neck_touches(neck_touches)`

Sets it: whether her neck pushes Samus away.

| Given | Written as | What it is |
| --- | --- | --- |
| `neck_touches` | boolean | Whether her neck pushes Samus away. |

#### `self:phase_timer()`

The count of the phase she is in.

**Gives** whole number.

#### `self:set_phase_timer(phase_timer)`

Sets it: the count of the phase she is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `phase_timer` | whole number | The count of the phase she is in. |

#### `self:brain_shake()`

For how many more updates her brain shakes.

**Gives** whole number.

#### `self:set_brain_shake(brain_shake)`

Sets it: for how many more updates her brain shakes.

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_shake` | whole number | For how many more updates her brain shakes. |

#### `self:lower_neck()`

The angle of the lower part of her neck, in 256ths of a step of angle.

**Gives** whole number.

#### `self:set_lower_neck(lower_neck)`

Sets it: the angle of the lower part of her neck, in 256ths of a step of angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `lower_neck` | whole number | The angle of the lower part of her neck, in 256ths of a step of angle. |

#### `self:upper_neck()`

The angle of the upper part of her neck, in 256ths of a step of angle.

**Gives** whole number.

#### `self:set_upper_neck(upper_neck)`

Sets it: the angle of the upper part of her neck, in 256ths of a step of angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `upper_neck` | whole number | The angle of the upper part of her neck, in 256ths of a step of angle. |

#### `self:neck_turn()`

How fast her neck turns, in 256ths of a step of angle an update: its steady speed from when her values are read, until something sets it.

**Gives** whole number.

#### `self:set_neck_turn(neck_turn)`

Sets it: how fast her neck turns, in 256ths of a step of angle an update: its steady speed from when her values are read, until something sets it.

| Given | Written as | What it is |
| --- | --- | --- |
| `neck_turn` | whole number | How fast her neck turns, in 256ths of a step of angle an update: its steady speed from when her values are read, until something sets it. |

#### `self:neck_moves()`

Whether her neck moves.

**Gives** boolean.

#### `self:set_neck_moves(neck_moves)`

Sets it: whether her neck moves.

| Given | Written as | What it is |
| --- | --- | --- |
| `neck_moves` | boolean | Whether her neck moves. |

#### `self:lower_neck_move()`

What the lower part of her neck is doing.

**Gives** one of "none", "bob_down", "bob_up", "lower", "raise".

#### `self:set_lower_neck_move(lower_neck_move)`

Sets it: what the lower part of her neck is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `lower_neck_move` | one of "none", "bob_down", "bob_up", "lower", "raise" | What the lower part of her neck is doing. |

#### `self:upper_neck_move()`

What the upper part of her neck is doing.

**Gives** one of "none", "bob_down", "bob_up", "lower", "raise".

#### `self:set_upper_neck_move(upper_neck_move)`

Sets it: what the upper part of her neck is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `upper_neck_move` | one of "none", "bob_down", "bob_up", "lower", "raise" | What the upper part of her neck is doing. |

#### `self:walk_credit()`

What her walking has counted toward her next step.

**Gives** whole number.

#### `self:set_walk_credit(walk_credit)`

Sets it: what her walking has counted toward her next step.

| Given | Written as | What it is |
| --- | --- | --- |
| `walk_credit` | whole number | What her walking has counted toward her next step. |

#### `self:drools()`

Whether she drools.

**Gives** boolean.

#### `self:set_drools(drools)`

Sets it: whether she drools.

| Given | Written as | What it is |
| --- | --- | --- |
| `drools` | boolean | Whether she drools. |

#### `self:breathes()`

Whether she breathes out her small purple breath.

**Gives** boolean.

#### `self:set_breathes(breathes)`

Sets it: whether she breathes out her small purple breath.

| Given | Written as | What it is |
| --- | --- | --- |
| `breathes` | boolean | Whether she breathes out her small purple breath. |

#### `self:colours()`

Her colours as her fight changes them, read with her data.

**Gives** something of the game's own, to keep and to give back.

#### `self:head_position()`

Where her head is.

**Gives** x: number, y: number.

#### `self:set_head_position(x, y)`

Sets it: where her head is.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where her head is. Across. |
| `y` | number | Where her head is. Down. |

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: her brain alone, in her glass where she is placed: her body is not shown until it rises.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:step_glass(samus)`

In her tank. Once the glass is gone and her health with it, and Samus has come close, she seems to die.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, whose place across the room is asked. |

#### `self:seem_to_die()`

She seems to die: her turrets are put out, her Rinkas' sources stop, the music falls silent and she sinks.

#### `self:place_head(samus)`

Moves her head with her neck, when she has one, and puts her brain's shape where her head is. What shakes her brain moves only its picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, whose height her neck's bobbing goes by. |

#### `self:place_brain_shape()`

Puts her brain's shape where her head is.

#### `self:step_closing(room)`

Her brain's part of the update's end: it breathes, plays its timeline and is shown, once everything in the room has had its turn. So what a cue of her brain's fires first takes a turn on the next update, and a cue that reads the random number reads the update's last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room she is in, whose player her brain's cues act on. |

#### `self:play_head(timeline)`

Starts her brain on a timeline. Started in her own turn, one that opens with a picture counts the start as that picture's first update, and one that opens with a cue waits for her brain's part of the update's end. Started by a cue of her brain's, it is gone straight on into there.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name of the timeline, begun again where her brain is playing it already. |

#### `self:play_brain(samus)`

Plays one update of her brain's timeline and acts on the cues it reaches, going on into a timeline a cue starts. Gives the step that update belongs to, which is the picture her brain shows; null with no timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, whom some of the cues aim at. |

**Gives** something of the game's own, to keep and to give back or nil: the step to show; none while her brain plays nothing.

#### `self:step_neck_angles(samus)`

Turns the two parts of her neck, each as it has been told.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player: her head bobs up again once it is as low as they are. |

#### `self:place_neck()`

Lays the joints of her neck out from her shoulder; angles are from straight down toward the right.

#### `self:push_samus_away(samus)`

Pushes Samus away from whichever part of her she has walked into, and hurts her if she is past the body's front.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, pushed by one part of her at most: her body first, then her brain, then her neck. |

#### `self:pushes(samus, part, origin_x, origin_y)`

Pushes Samus to the right and knocks her back if a part of her reaches her, and hurts her past the front of the body.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose body is measured against the part and who is moved if it reaches her. |
| `part` | text | The part, by its name among her contacts: "body", "brain" or "neck". |
| `origin_x` | number | Where that part is in the room, from which its rectangles lie. Across. |
| `origin_y` | number | Where that part is in the room, from which its rectangles lie. Down. |

**Gives** boolean: whether it reached her.

#### `self:shapes()`

The parts of her body that stop shots, as her data places them for each picture of it.

**Gives** something of the game's own, to keep and to give back.

#### `self:leave(effect, at_x, at_y)`

Leaves dust, smoke or a blast, if it is named: each is one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free. It is gone on an update of its own that finds it outside the view, as the cartridge's dust and blasts are.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for nothing to be left. |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

#### `self:leave_holding_place(effect, at_x, at_y, standing?, stays_within?)`

Leaves an effect that is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays, and with none free it is not made. Returns it, or null when it was not made.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | Its file. |
| `at_x` | number | Where it is left. Across. |
| `at_y` | number | Where it is left. Down. |
| `standing` | one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost"; may be left out | Where it stands against the player; null for where what is launched and left lies. |
| `stays_within` | whole number; may be left out | The side of the square of the view it must lie in to go on (stays within); null for none. |

**Gives** something of the game's own, to keep and to give back or nil: the effect; none where the room had no place for it.

#### `self:speed_left_by_following(from_x, from_y)`

The speed a blast that follows something leaves in the place it holds among the room's: how far from that thing it lies, each pixel of it a 256th of a pixel an update. The blast never moves by it; whatever next takes the place and sets no speed of its own starts with it, as on the cartridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_x` | number | How far the blast lies from what it follows; its whole pixels alone count. Across. |
| `from_y` | number | How far the blast lies from what it follows; its whole pixels alone count. Down. |

**Gives** x: number, y: number: the speed left.

#### `self:contacts()`

The rectangles that push Samus away, by the part they belong to: "body", "brain" and "neck".

**Gives** table of table, a list of something of the game's own, to keep and to give back by text.

#### `self:neck()`

Where the joints of her neck are in the room, from her shoulder to her head.

**Gives** table, a list of table of `x`, `y`.

#### `self:shapes_field()`

What shapes gives; null until her values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_shapes_field(shapes_field?)`

Sets it: what shapes gives; null until her values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `shapes_field` | something of the game's own, to keep and to give back; may be left out | What shapes gives; null until her values are read. |

#### `self:brain_rect()`

Her brain's hurtbox as her scene has it, taken to lie from her head and not from her body.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:set_brain_rect(left, top, width, height)`

Sets it: her brain's hurtbox as her scene has it, taken to lie from her head and not from her body.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | Her brain's hurtbox as her scene has it, taken to lie from her head and not from her body. |
| `top` | whole number | Her brain's hurtbox as her scene has it, taken to lie from her head and not from her body. |
| `width` | whole number | Her brain's hurtbox as her scene has it, taken to lie from her head and not from her body. |
| `height` | whole number | Her brain's hurtbox as her scene has it, taken to lie from her head and not from her body. |

#### `self:head_timeline()`

What her brain is playing; null before it first plays anything.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_head_timeline(head_timeline?)`

Sets it: what her brain is playing; null before it first plays anything.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_timeline` | something of the game's own, to keep and to give back; may be left out | What her brain is playing; null before it first plays anything. |

#### `self:head_playing()`

The name of the timeline her brain last started, for the errors that name it.

**Gives** text.

#### `self:set_head_playing(head_playing)`

Sets it: the name of the timeline her brain last started, for the errors that name it.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_playing` | text | The name of the timeline her brain last started, for the errors that name it. |

#### `self:brain_playing()`

Whether her brain is playing its part of the update's end, where a timeline it starts goes straight on.

**Gives** boolean.

#### `self:set_brain_playing(brain_playing)`

Sets it: whether her brain is playing its part of the update's end, where a timeline it starts goes straight on.

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_playing` | boolean | Whether her brain is playing its part of the update's end, where a timeline it starts goes straight on. |

#### `self:head_shown()`

Whether her brain is seen, as it is until her corpse has crumbled away.

**Gives** boolean.

#### `self:set_head_shown(head_shown)`

Sets it: whether her brain is seen, as it is until her corpse has crumbled away.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_shown` | boolean | Whether her brain is seen, as it is until her corpse has crumbled away. |

#### `self:head_safe_updates()`

For how many more updates her head is safe from hits, counted down as each ends, the one it was hit on among them.

**Gives** whole number.

#### `self:set_head_safe_updates(head_safe_updates)`

Sets it: for how many more updates her head is safe from hits, counted down as each ends, the one it was hit on among them.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_safe_updates` | whole number | For how many more updates her head is safe from hits, counted down as each ends, the one it was hit on among them. |

#### `self:colours_field()`

What colours gives; null until her values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_colours_field(colours_field?)`

Sets it: what colours gives; null until her values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours_field` | something of the game's own, to keep and to give back; may be left out | What colours gives; null until her values are read. |

#### `self:head_flash()`

The colours her brain shows in her hurt flash.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_head_flash(head_flash)`

Sets it: the colours her brain shows in her hurt flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_flash` | something of the game's own, to keep and to give back | The colours her brain shows in her hurt flash. |

#### `self:liquid_rise()`

Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room).

**Gives** height: whole number, speed: number, delay: whole number.

#### `self:set_liquid_rise(height, speed, delay)`

Sets it: where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | whole number | Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room). |
| `speed` | number | Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room). |
| `delay` | whole number | Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room). |

#### `self:liquid_drain()`

Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room).

**Gives** height: whole number, speed: number, delay: whole number.

#### `self:set_liquid_drain(height, speed, delay)`

Sets it: where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `height` | whole number | Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room). |
| `speed` | number | Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room). |
| `delay` | whole number | Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid": "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many updates it waits first. She keeps them and sends it on neither: what she tells sends it on its rise and on its drain, by her room's own numbers (told of room). |

#### `self:head_to_place()`

Whether her head is to be placed once her body's timeline has moved her on this turn.

**Gives** boolean.

#### `self:set_head_to_place(head_to_place)`

Sets it: whether her head is to be placed once her body's timeline has moved her on this turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_to_place` | boolean | Whether her head is to be placed once her body's timeline has moved her on this turn. |

#### `self:brain_meets_shots()`

Whether Samus's shots are being tried against her brain, once her body's turn is over (after timeline).

**Gives** boolean.

#### `self:set_brain_meets_shots(brain_meets_shots)`

Sets it: whether Samus's shots are being tried against her brain, once her body's turn is over (after timeline).

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_meets_shots` | boolean | Whether Samus's shots are being tried against her brain, once her body's turn is over (after timeline). |

#### `self:death_explosions()`

Where she bursts as she dies, from her body, in groups of four taken in turn.

**Gives** table, a list of table, a list of table of `x`, `y`.

#### `self:body_blasts()`

The bursts of her death still playing, each with where it stays from her body.

**Gives** table, a list of table of `blast`, `from_x`, `from_y`.

#### `self:next_burst()`

The number in death explosions of the group she next bursts at.

**Gives** whole number.

#### `self:set_next_burst(next_burst)`

Sets it: the number in death explosions of the group she next bursts at.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_burst` | whole number | The number in death explosions of the group she next bursts at. |

#### `self:fade_step()`

The step of her body's fading, or of her brain's greying, that comes next.

**Gives** whole number.

#### `self:set_fade_step(fade_step)`

Sets it: the step of her body's fading, or of her brain's greying, that comes next.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_step` | whole number | The step of her body's fading, or of her brain's greying, that comes next. |

#### `self:fade_wait()`

How many more updates until that step.

**Gives** whole number.

#### `self:set_fade_wait(fade_wait)`

Sets it: how many more updates until that step.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_wait` | whole number | How many more updates until that step. |

#### `self:brain_fall()`

How fast her brain falls to the floor, its whole pixels alone moving it.

**Gives** number.

#### `self:set_brain_fall(brain_fall)`

Sets it: how fast her brain falls to the floor, its whole pixels alone moving it.

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_fall` | number | How fast her brain falls to the floor, its whole pixels alone moving it. |

#### `self:brain_detached()`

Whether her brain has come away from her body; nothing asks it.

**Gives** boolean.

#### `self:set_brain_detached(brain_detached)`

Sets it: whether her brain has come away from her body; nothing asks it.

| Given | Written as | What it is |
| --- | --- | --- |
| `brain_detached` | boolean | Whether her brain has come away from her body; nothing asks it. |

#### `self:rot()`

The crumbling of her corpse's rows; null until it begins.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_rot(rot?)`

Sets it: the crumbling of her corpse's rows; null until it begins.

| Given | Written as | What it is |
| --- | --- | --- |
| `rot` | something of the game's own, to keep and to give back; may be left out | The crumbling of her corpse's rows; null until it begins. |

#### `self:stagger()`

The number in staggers of the stage of her stagger she is at.

**Gives** whole number.

#### `self:set_stagger(stagger)`

Sets it: the number in staggers of the stage of her stagger she is at.

| Given | Written as | What it is |
| --- | --- | --- |
| `stagger` | whole number | The number in staggers of the stage of her stagger she is at. |

#### `self:stagger_pause()`

How many more updates she pauses at the end of that stage; none while she walks.

**Gives** whole number.

#### `self:set_stagger_pause(stagger_pause)`

Sets it: how many more updates she pauses at the end of that stage; none while she walks.

| Given | Written as | What it is |
| --- | --- | --- |
| `stagger_pause` | whole number | How many more updates she pauses at the end of that stage; none while she walks. |

#### `self:stagger_speed()`

How fast she staggers, as the walks are named, taken from the stage once a turn of it has begun.

**Gives** text.

#### `self:set_stagger_speed(stagger_speed)`

Sets it: how fast she staggers, as the walks are named, taken from the stage once a turn of it has begun.

| Given | Written as | What it is |
| --- | --- | --- |
| `stagger_speed` | text | How fast she staggers, as the walks are named, taken from the stage once a turn of it has begun. |

#### `self:escape_door_dust()`

Where the dust and blasts go off at the way out, in the room, taken in turn.

**Gives** table, a list of table of `x`, `y`.

#### `self:door_fragments()`

The pieces the way out is blown into, all thrown at once.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:flying_fragments()`

The pieces of the way out in flight now.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:escape_door_change()`

The change to the terrain that opens the way out; null until her values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_escape_door_change(escape_door_change?)`

Sets it: the change to the terrain that opens the way out; null until her values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape_door_change` | something of the game's own, to keep and to give back; may be left out | The change to the terrain that opens the way out; null until her values are read. |

#### `self:next_door_dust()`

The number in escape door dust of the place the way out next bursts at.

**Gives** whole number.

#### `self:set_next_door_dust(next_door_dust)`

Sets it: the number in escape door dust of the place the way out next bursts at.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_door_dust` | whole number | The number in escape door dust of the place the way out next bursts at. |

#### `self:escape_text_done()`

Whether she has been told that the escape's warning is written out.

**Gives** boolean.

#### `self:set_escape_text_done(escape_text_done)`

Sets it: whether she has been told that the escape's warning is written out.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape_text_done` | boolean | Whether she has been told that the escape's warning is written out. |

#### `self:tube_drops()`

The pipes of her tank that let go, in order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:falling_tubes()`

The pipes on their way down now, those from the top, which are her shots, left out.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:pipe_places()`

The enemy places her falling pipes take, in the cartridge's order: each pipe that falls as an enemy takes the first one free as it is made, and with her Zebetites gone those are the same few places each time. A place is given only whole pixels by what takes it, and a pipe that bursts is removed and not killed, so each pipe that takes a place starts with the part of a pixel the last one left there.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:fake_death_explosions()`

Where the blasts of her seeming death go off in the room, taken in turn over and over.

**Gives** table, a list of table of `x`, `y`.

#### `self:fake_death_blasts()`

What sets off the blasts of her fake death, one every few updates at each of its places in turn.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_fake_death_blasts(fake_death_blasts)`

Sets it: what sets off the blasts of her fake death, one every few updates at each of its places in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `fake_death_blasts` | something of the game's own, to keep and to give back | What sets off the blasts of her fake death, one every few updates at each of its places in turn. |

#### `self:ascent_dust()`

Where the dust of her rising is left in the room, taken in turn over and over.

**Gives** table, a list of table of `x`, `y`.

#### `self:sealed_wall_dust()`

Where the wall shut behind Samus raises dust, all at once.

**Gives** table, a list of table of `x`, `y`.

#### `self:sealed_wall_patches()`

The terrain patches that shut the wall behind Samus, which what she tells lays (told of room).

**Gives** table, a list of text.

#### `self:mural_patches()`

The terrain patches that have the wall behind her show through, a row each, in order, which what she tells lays (told of room): she goes through as many rows as there are of them.

**Gives** table, a list of text.

#### `self:ceiling_patch()`

The terrain patch of the ceiling, which what she tells lays as the room begins to flash (told of room).

**Gives** text.

#### `self:set_ceiling_patch(ceiling_patch)`

Sets it: the terrain patch of the ceiling, which what she tells lays as the room begins to flash (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `ceiling_patch` | text | The terrain patch of the ceiling, which what she tells lays as the room begins to flash (told of room). |

#### `self:descent()`

The step of her seeming death she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:lock()`

The hold her tubes' falling has on Samus, who can do nothing meanwhile.

**Gives** something of the game's own, to keep and to give back.

#### `self:ascent()`

The step of her rising she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:next_tube()`

The number in tube drops of the pipe that lets go next, or has and is yet to be cleared from the terrain.

**Gives** whole number.

#### `self:set_next_tube(next_tube)`

Sets it: the number in tube drops of the pipe that lets go next, or has and is yet to be cleared from the terrain.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_tube` | whole number | The number in tube drops of the pipe that lets go next, or has and is yet to be cleared from the terrain. |

#### `self:next_dust()`

The number in ascent dust of the place the next dust is left at.

**Gives** whole number.

#### `self:set_next_dust(next_dust)`

Sets it: the number in ascent dust of the place the next dust is left at.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_dust` | whole number | The number in ascent dust of the place the next dust is left at. |

#### `self:tube_fallen()`

Whether that pipe has let go, so that where it stood is cleared on the next update.

**Gives** boolean.

#### `self:set_tube_fallen(tube_fallen)`

Sets it: whether that pipe has let go, so that where it stood is cleared on the next update.

| Given | Written as | What it is |
| --- | --- | --- |
| `tube_fallen` | boolean | Whether that pipe has let go, so that where it stood is cleared on the next update. |

#### `self:tube_wait()`

How many more updates until the next pipe lets go.

**Gives** whole number.

#### `self:set_tube_wait(tube_wait)`

Sets it: how many more updates until the next pipe lets go.

| Given | Written as | What it is |
| --- | --- | --- |
| `tube_wait` | whole number | How many more updates until the next pipe lets go. |

#### `self:next_mural()`

The number in mural patches of the next row to show through.

**Gives** whole number.

#### `self:set_next_mural(next_mural)`

Sets it: the number in mural patches of the next row to show through.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_mural` | whole number | The number in mural patches of the next row to show through. |

#### `self:grey_step()`

The step of her greying that comes next, and as her colours return how many steps of that are left.

**Gives** whole number.

#### `self:set_grey_step(grey_step)`

Sets it: the step of her greying that comes next, and as her colours return how many steps of that are left.

| Given | Written as | What it is |
| --- | --- | --- |
| `grey_step` | whole number | The step of her greying that comes next, and as her colours return how many steps of that are left. |

#### `self:grey_wait()`

How many more updates until that step.

**Gives** whole number.

#### `self:set_grey_wait(grey_wait)`

Sets it: how many more updates until that step.

| Given | Written as | What it is |
| --- | --- | --- |
| `grey_wait` | whole number | How many more updates until that step. |

#### `self:flashing()`

Whether the room flashes, from after the pauses until her brain lands.

**Gives** boolean.

#### `self:set_flashing(flashing)`

Sets it: whether the room flashes, from after the pauses until her brain lands.

| Given | Written as | What it is |
| --- | --- | --- |
| `flashing` | boolean | Whether the room flashes, from after the pauses until her brain lands. |

#### `self:room_flash()`

Her room's colours at each image of the flash her false death starts, each shown for room flash image updates updates, over and over, and the steady grey the room keeps once her brain lands ("room_flash": "images", "image_updates" and "grey").

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:room_flash_image_updates()`

How many updates each image of the room's flash is shown for.

**Gives** whole number.

#### `self:set_room_flash_image_updates(room_flash_image_updates)`

Sets it: how many updates each image of the room's flash is shown for.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_flash_image_updates` | whole number | How many updates each image of the room's flash is shown for. |

#### `self:room_grey()`

The steady grey the room keeps once her brain has landed.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_room_grey(room_grey)`

Sets it: the steady grey the room keeps once her brain has landed.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_grey` | something of the game's own, to keep and to give back | The steady grey the room keeps once her brain has landed. |

#### `self:room_flashed()`

How many updates her room has flashed.

**Gives** whole number.

#### `self:set_room_flashed(room_flashed)`

Sets it: how many updates her room has flashed.

| Given | Written as | What it is |
| --- | --- | --- |
| `room_flashed` | whole number | How many updates her room has flashed. |

#### `self:room_flash_words()`

The word that has her room shown in each image of its flash, by the image's number (told of room).

**Gives** table, a list of text.

#### `self:set_room_flash_words(room_flash_words)`

Sets it: the word that has her room shown in each image of its flash, by the image's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `room_flash_words` | table, a list of text | The word that has her room shown in each image of its flash, by the image's number (told of room). |

#### `self:rainbow_explosions()`

Where the blasts of her great beam go off, from Samus, taken in turn over and over.

**Gives** table, a list of table of `x`, `y`.

#### `self:following_blasts()`

The beam's blasts still playing, each with where it stays from Samus.

**Gives** table, a list of table of `blast`, `from_x`, `from_y`.

#### `self:beam_width()`

How wide the beam is, in halves of a step of angle.

**Gives** whole number.

#### `self:set_beam_width(beam_width)`

Sets it: how wide the beam is, in halves of a step of angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam_width` | whole number | How wide the beam is, in halves of a step of angle. |

#### `self:beam_angle()`

The way the beam points, in 256ths of a turn from straight down toward the right.

**Gives** whole number.

#### `self:set_beam_angle(beam_angle)`

Sets it: the way the beam points, in 256ths of a turn from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam_angle` | whole number | The way the beam points, in 256ths of a turn from straight down toward the right. |

#### `self:beam_blasts()`

What sets off the blasts along her rainbow beam, one every few updates at each of its places in turn.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_beam_blasts(beam_blasts)`

Sets it: what sets off the blasts along her rainbow beam, one every few updates at each of its places in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam_blasts` | something of the game's own, to keep and to give back | What sets off the blasts along her rainbow beam, one every few updates at each of its places in turn. |

#### `self:beam_sounding()`

Whether the beam's sound has been asked for and not stopped.

**Gives** boolean.

#### `self:set_beam_sounding(beam_sounding)`

Sets it: whether the beam's sound has been asked for and not stopped.

| Given | Written as | What it is |
| --- | --- | --- |
| `beam_sounding` | boolean | Whether the beam's sound has been asked for and not stopped. |

#### `self:samus_fall()`

How fast Samus drops from the wall once the beam lets her go: down faster and faster, and left ever more slowly.

**Gives** x: number, y: number.

#### `self:set_samus_fall(x, y)`

Sets it: how fast Samus drops from the wall once the beam lets her go: down faster and faster, and left ever more slowly.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How fast Samus drops from the wall once the beam lets her go: down faster and faster, and left ever more slowly. Across. |
| `y` | number | How fast Samus drops from the wall once the beam lets her go: down faster and faster, and left ever more slowly. Down. |

#### `self:samus_can_stand()`

Whether Samus, as the beam let her go, had the strength to get to her feet once she is on her knees.

**Gives** boolean.

#### `self:set_samus_can_stand(samus_can_stand)`

Sets it: whether Samus, as the beam let her go, had the strength to get to her feet once she is on her knees.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus_can_stand` | boolean | Whether Samus, as the beam let her go, had the strength to get to her feet once she is on her knees. |

#### `self:third()`

What she is doing in her last form, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:third_walk()`

How she walks in her last form, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:walk_roll()`

The number her last walk was given this update, whose second binary digit says how fast a step forward is.

**Gives** whole number.

#### `self:set_walk_roll(walk_roll)`

Sets it: the number her last walk was given this update, whose second binary digit says how fast a step forward is.

| Given | Written as | What it is |
| --- | --- | --- |
| `walk_roll` | whole number | The number her last walk was given this update, whose second binary digit says how fast a step forward is. |

#### `self:third_neck()`

What her neck does in her last form, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:third_neck_timer()`

How many more updates her neck is thrown back, or swings down after it.

**Gives** whole number.

#### `self:set_third_neck_timer(third_neck_timer)`

Sets it: how many more updates her neck is thrown back, or swings down after it.

| Given | Written as | What it is |
| --- | --- | --- |
| `third_neck_timer` | whole number | How many more updates her neck is thrown back, or swings down after it. |

#### `self:third_target_x()`

How far across the room her step takes her in her last form, in pixels.

**Gives** whole number.

#### `self:set_third_target_x(third_target_x)`

Sets it: how far across the room her step takes her in her last form, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `third_target_x` | whole number | How far across the room her step takes her in her last form, in pixels. |

#### `self:lights_out()`

Her room's colours with its lights out, and at each step of their coming back, as her data gives them ("room_lights": "out", and the list "back", whose last stays).

**Gives** something of the game's own, to keep and to give back.

#### `self:set_lights_out(lights_out)`

Sets it: her room's colours with its lights out, and at each step of their coming back, as her data gives them ("room_lights": "out", and the list "back", whose last stays).

| Given | Written as | What it is |
| --- | --- | --- |
| `lights_out` | something of the game's own, to keep and to give back | Her room's colours with its lights out, and at each step of their coming back, as her data gives them ("room_lights": "out", and the list "back", whose last stays). |

#### `self:lights_back()`

Her room's colours at each step of its lights coming back, in order; the last stays.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:lights_back_words()`

The word that has her room shown at each step of its lights coming back, by the step's number (told of room).

**Gives** table, a list of text.

#### `self:set_lights_back_words(lights_back_words)`

Sets it: the word that has her room shown at each step of its lights coming back, by the step's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `lights_back_words` | table, a list of text | The word that has her room shown at each step of its lights coming back, by the step's number (told of room). |

#### `self:finish_off()`

The step of her finishing off Samus she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:again()`

Whether the step of her late fight's stage asked for the next to be played on this update too.

**Gives** boolean.

#### `self:set_again(again)`

Sets it: whether the step of her late fight's stage asked for the next to be played on this update too.

| Given | Written as | What it is |
| --- | --- | --- |
| `again` | boolean | Whether the step of her late fight's stage asked for the next to be played on this update too. |

#### `self:drain()`

The step of her draining she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:revival()`

The step of her coming back she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:baby_called()`

Whether the giant Metroid has been brought into the room and is not known to be dead, by which she picks the volley she fires.

**Gives** boolean.

#### `self:set_baby_called(baby_called)`

Sets it: whether the giant Metroid has been brought into the room and is not known to be dead, by which she picks the volley she fires.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_called` | boolean | Whether the giant Metroid has been brought into the room and is not known to be dead, by which she picks the volley she fires. |

#### `self:baby_field()`

The giant Metroid; null before it comes and once it is dead.

**Gives** mother_brain_baby or nil.

#### `self:set_baby_field(baby_field?)`

Sets it: the giant Metroid; null before it comes and once it is dead.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_field` | mother_brain_baby; may be left out | The giant Metroid; null before it comes and once it is dead. |

#### `self:baby_brought()`

The giant Metroid she brought, kept for as long as it is in the room, whatever her fight has come to.

**Gives** mother_brain_baby or nil.

#### `self:set_baby_brought(baby_brought?)`

Sets it: the giant Metroid she brought, kept for as long as it is in the room, whatever her fight has come to.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_brought` | mother_brain_baby; may be left out | The giant Metroid she brought, kept for as long as it is in the room, whatever her fight has come to. |

#### `self:baby_attacks()`

How many volleys she has fired at the Metroid since her timeline last began the count again, up to twelve.

**Gives** whole number.

#### `self:set_baby_attacks(baby_attacks)`

Sets it: how many volleys she has fired at the Metroid since her timeline last began the count again, up to twelve.

| Given | Written as | What it is |
| --- | --- | --- |
| `baby_attacks` | whole number | How many volleys she has fired at the Metroid since her timeline last began the count again, up to twelve. |

#### `self:is_corpse()`

Whether she stands grey and lifeless.

**Gives** boolean.

#### `self:set_is_corpse(is_corpse)`

Sets it: whether she stands grey and lifeless.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_corpse` | boolean | Whether she stands grey and lifeless. |

#### `self:has_revived()`

Whether she has come back to life.

**Gives** boolean.

#### `self:set_has_revived(has_revived)`

Sets it: whether she has come back to life.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_revived` | boolean | Whether she has come back to life. |

#### `self:shows_health()`

Whether her colours go by the health she has left, as from her coming back until her brain comes away.

**Gives** boolean.

#### `self:set_shows_health(shows_health)`

Sets it: whether her colours go by the health she has left, as from her coming back until her brain comes away.

| Given | Written as | What it is |
| --- | --- | --- |
| `shows_health` | boolean | Whether her colours go by the health she has left, as from her coming back until her brain comes away. |

#### `self:rainbow_colours()`

Whether her colours go round the rainbow on this update: put out as each begins and set again by what fires her beam.

**Gives** boolean.

#### `self:set_rainbow_colours(rainbow_colours)`

Sets it: whether her colours go round the rainbow on this update: put out as each begins and set again by what fires her beam.

| Given | Written as | What it is |
| --- | --- | --- |
| `rainbow_colours` | boolean | Whether her colours go round the rainbow on this update: put out as each begins and set again by what fires her beam. |

#### `self:rainbow_colour()`

The number of the rainbow's colour she shows next, counted on without end.

**Gives** whole number.

#### `self:set_rainbow_colour(rainbow_colour)`

Sets it: the number of the rainbow's colour she shows next, counted on without end.

| Given | Written as | What it is |
| --- | --- | --- |
| `rainbow_colour` | whole number | The number of the rainbow's colour she shows next, counted on without end. |

#### `self:bombs()`

The bombs she has thrown, those gone left in until they are next counted (bomb count).

**Gives** table, a list of shot.

#### `self:fight()`

What she is doing in her second fight, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:attack()`

The step of her attack she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:hand_beam()`

The step of her hand's beam she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:attack_cooldown()`

How many more updates she rests after an attack.

**Gives** whole number.

#### `self:set_attack_cooldown(attack_cooldown)`

Sets it: how many more updates she rests after an attack.

| Given | Written as | What it is |
| --- | --- | --- |
| `attack_cooldown` | whole number | How many more updates she rests after an attack. |

#### `self:body_target_x()`

How far across the room she backs off to before a bomb, in pixels.

**Gives** whole number.

#### `self:set_body_target_x(body_target_x)`

Sets it: how far across the room she backs off to before a bomb, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_target_x` | whole number | How far across the room she backs off to before a bomb, in pixels. |

#### `self:ring_angle()`

The way her rings fly, in 256ths of a turn from straight down toward the right, as she last aimed them.

**Gives** whole number.

#### `self:set_ring_angle(ring_angle)`

Sets it: the way her rings fly, in 256ths of a turn from straight down toward the right, as she last aimed them.

| Given | Written as | What it is |
| --- | --- | --- |
| `ring_angle` | whole number | The way her rings fly, in 256ths of a turn from straight down toward the right, as she last aimed them. |

#### `self:next_drool_point()`

The number in drool mouth points of the point the next drool hangs from.

**Gives** whole number.

#### `self:set_next_drool_point(next_drool_point)`

Sets it: the number in drool mouth points of the point the next drool hangs from.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_drool_point` | whole number | The number in drool mouth points of the point the next drool hangs from. |

#### `self:small_breath()`

Her last small breath, another of which is not breathed until it has gone; null before the first, or where the room had no place for it.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_small_breath(small_breath?)`

Sets it: her last small breath, another of which is not breathed until it has gone; null before the first, or where the room had no place for it.

| Given | Written as | What it is |
| --- | --- | --- |
| `small_breath` | something of the game's own, to keep and to give back; may be left out | Her last small breath, another of which is not breathed until it has gone; null before the first, or where the room had no place for it. |

#### `self:hand_beam_at()`

Where the last piece of her hand's beam was laid on its line, before it was knocked off it.

**Gives** x: number, y: number.

#### `self:set_hand_beam_at(x, y)`

Sets it: where the last piece of her hand's beam was laid on its line, before it was knocked off it.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the last piece of her hand's beam was laid on its line, before it was knocked off it. Across. |
| `y` | number | Where the last piece of her hand's beam was laid on its line, before it was knocked off it. Down. |

#### `self:hand_beam_speed()`

How far along its line each piece of her hand's beam lies from the last, across and down.

**Gives** x: number, y: number.

#### `self:set_hand_beam_speed(x, y)`

Sets it: how far along its line each piece of her hand's beam lies from the last, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | How far along its line each piece of her hand's beam lies from the last, across and down. Across. |
| `y` | number | How far along its line each piece of her hand's beam lies from the last, across and down. Down. |

#### `self:hand_beam_angle()`

The way her hand's beam runs, in 256ths of a turn from straight down toward the right.

**Gives** whole number.

#### `self:set_hand_beam_angle(hand_beam_angle)`

Sets it: the way her hand's beam runs, in 256ths of a turn from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand_beam_angle` | whole number | The way her hand's beam runs, in 256ths of a turn from straight down toward the right. |

#### `self:escape()`

The session's escape's countdown, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_escape(escape)`

Sets it: the session's escape's countdown, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `escape` | something of the game's own, to keep and to give back | The session's escape's countdown, handed as this is made. |

#### `self:death()`

The step of her death she is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:burst_wait()`

How many more updates until she next bursts, or the way out does.

**Gives** whole number.

#### `self:set_burst_wait(burst_wait)`

Sets it: how many more updates until she next bursts, or the way out does.

| Given | Written as | What it is |
| --- | --- | --- |
| `burst_wait` | whole number | How many more updates until she next bursts, or the way out does. |

### mother_brain: what your code may give

#### `step_death(self, samus)`

Plays one step of her death and of the escape's beginning.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, let go of as the escape begins if she is still on her knees. |

**Gives** boolean: whether the next step is played within this update too.

#### `burst(self, mixed)`

She bursts every so often at the next group of places in turn: smoke at two of them early on; later, at all four, smoke mostly, a small blast sometimes and now and then a big one.

| Given | Written as | What it is |
| --- | --- | --- |
| `mixed` | boolean | Whether it is the later kind, at all four places of a group and nearly twice as often. |

#### `step_body_blasts(self)`

Her bursts stay on her body as it moves.

#### `rot_corpse(self)`

Her corpse crumbles from the bottom up, a row at a time, each leaving a puff of dust beside it. Returns whether any of it is left.

**Gives** boolean: true while any of it is left.

#### `step_drain(self)`

Plays one step of her being drained by the giant Metroid.

**Gives** boolean: whether the next step is played within this update too.

#### `step_stagger(self)`

Her stagger: forward and back across the room, more slowly each time, with a pause at each end. Returns whether the last of it is done.

**Gives** boolean: true once the last of it is over.

#### `keep_shaking(self)`

The room does not stop shaking once the alarm has started: whenever something has given its shake a length and that has run out, it shakes on again with no length, with whatever look the room's shake has by then.

#### `burst_at_escape_door(self)`

Dust and blasts go off at the way out, at its places in turn.

#### `step_flying_fragments(self)`

The pieces of the way out fly into the room, slowing and falling, and end in dust.

#### `told_when_locked(self)`

What is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall.

**Gives** something of the game's own, to keep and to give back.

#### `stopped_as_she_falls(self)`

What is told "stop" as she seems to die: her Rinkas' sources.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_room(self)`

What changes her room for her. It is told "set_up" as her room is set up: the acid is sent on its rise. It is told "wall_off" as her seeming death begins: the way back is walled off, and her way out too where it stands open. It is told "flash_begins" as her room begins to flash: the ceiling's patch is laid and the acid drains. It is told "pipe_falls_" and a pipe's number, counted from none in the order they let go, the update after that pipe lets go: where it stood is cleared. It is told "brain_lands" as her brain comes to rest on the floor: the acid lies still. It is told "mural_shows_" and a row's number, counted from none, as that row of the wall behind her shows through. It is told "escape_begins" as the dust at her way out ends, after her death: the escape is recorded as started. It is told "way_out_opens" as she blows her way out open: the way out's patch is laid. It is told "flash_" and an image's number, counted from none, each update her room flashes: the room is shown in that image's colours, and "brain_lands" has it keep its steady grey. It is told "lights_out" as the giant Metroid is struck its last, and "lights_back_" and a step's number, counted from none, as the room's lights come back a step at a time.

**Gives** something of the game's own, to keep and to give back.

#### `part_of_a_pixel_left_in_first_place(self)`

The part of a pixel, down, left in the first of those places, which the giant Metroid takes last of all and arrives with: none where no pipe has held it since her fall began.

**Gives** whole number.

#### `step_room_flash(self)`

Shows her room's flash one update further on, by telling what changes her room the image it has come to (told of room). Its images are counted from the update it starts, which shows none, so the first is seen one update less than the rest.

#### `read_fake_death_values(self)`

Takes what her values give of her seeming death and her rising, and then of the fights after them.

#### `begin_descent(self)`

Begins her seeming death: the way back is walled off, and so is her way out again where a randomizer's world has it stand open before her death opens it.

#### `step_descent(self, samus)`

Moves her seeming death on by one update; a pause that is set counts its first update at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, held still for a part of it. |

#### `step_fake_death_explosions(self)`

A blast goes off every few updates, at places that come round in turn; as often as not it is only smoke.

#### `step_tube_collapse(self)`

The pipes of her tank let go one after another; where each stood is cleared the update after it falls.

#### `step_falling_tubes(self)`

Lets the falling pipes fall, once her own step and her push are over: on the cartridge each is an enemy of its own, taking its turn after hers. The main one carries her brain down; where it lands, her body is waiting.

#### `solid_for(self, drop)`

The solid a pipe that falls as one of the cartridge's enemies stands as, solid to Samus by its radius about where it starts; none for a pipe from the top, which is one of the cartridge's shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop` | something of the game's own, to keep and to give back | The pipe, whose half size is the solid's. |

**Gives** text, the name of the part or nil: the solid; none for a pipe that stands as nothing.

#### `keep_solid_on(self, tube)`

Keeps a falling pipe's solid about the pipe, wherever she herself is.

| Given | Written as | What it is |
| --- | --- | --- |
| `tube` | something of the game's own, to keep and to give back | The pipe; one with no solid is left as it is. |

#### `land_brain(self)`

Her brain comes to rest on the floor, and the room is still.

#### `step_ascent(self)`

Moves her rising on by one update, at the end of which her second fight begins.

#### `step_finish_off(self, samus)`

Plays one step of her finishing off a weak Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she toys with. |

**Gives** boolean: whether the next step is played within this update too.

#### `toy_with_samus(self, samus)`

With Samus on her knees she mostly watches, now and then leaning down over her or standing again, and now and then spitting rings or a bomb, though never what would kill. Once four rings would nearly do it, she stops.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked how much energy they have and would lose to her shots. |

#### `hit_of(self, shot)`

The hit of one of her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot's name in her data. |

**Gives** damage: whole number, kinds: text, the hit's kinds with a space between each: the hit, as the shot would do it.

#### `maybe_change_posture(self, roll)`

One time in four she changes how she stands: leaning down if upright, and upright if leaning.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll` | whole number | The number drawn, whose lowest eight binary digits decide it. |

#### `call_baby(self)`

Brings the giant Metroid into the room.

#### `begin_extending_neck(self)`

Has her head bob slowly for a while, after which she gathers the beam.

#### `retract_head(self)`

Draws her head back.

#### `step_rainbow(self, samus)`

Plays one step of her great beam.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it is fired at. |

**Gives** boolean: whether the next step is played within this update too.

#### `beam_is_firing(self)`

Whether the great beam is firing.

**Gives** boolean.

#### `start_active_beam(self, samus)`

The beam takes hold of Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, pinned in the beam from now, and able to stand after it with energy enough. |

#### `widen_beam(self)`

Widens the beam by one update's worth, up to its widest.

#### `aim_beam(self, samus)`

Turns the beam toward Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it is aimed at. |

#### `continue_beam(self, samus, widening)`

What the beam does every update it fires: its sound, her colours, its aim, and a blast on Samus every few updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player it holds, about whom its blasts go off. |
| `widening` | boolean | Whether it widens as well, as it does until it is let run out. |

#### `go_on_after_pause(self)`

The pause hushed her great beam's sound, which sounds on while the beam holds Samus and while the Metroid drains her: it is asked for again, as her unpause hook asks for it ($A9:8763, #5642).

#### `stop_beam_sound(self)`

Ends the beam's sound, with the sound her data names for that.

#### `step_following_blasts(self, samus)`

The blasts of the beam stay on Samus as she is thrown about.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player they stay on. |

#### `throw_samus_toward_wall(self, samus)`

Throws Samus along the beam toward the far wall. Returns whether she is against it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player; one the beam no longer holds counts as being there. |

**Gives** boolean: true once she is against the wall.

#### `move_samus_across(self, samus, by)`

Moves Samus across by the beam's push. Returns whether she has reached the wall.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, moved with no terrain asked. |
| `by` | number | How far right; left, where less than nothing. |

**Gives** boolean: true once she has reached the wall.

#### `move_samus_down(self, samus, by)`

Moves Samus up or down by the beam's push. Returns whether she has reached the ceiling or the floor.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, moved with no terrain asked. |
| `by` | number | How far down; up, where less than nothing. |

**Gives** boolean: true once she has reached the ceiling or the floor.

#### `drain_samus(self, samus)`

The beam takes Samus's energy every update, and her missiles and bombs as it goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, who loses half as much energy with equipment that protects her from it. |

#### `drop_samus(self, samus)`

Lets Samus drop from the wall, drifting back from it. Returns whether she has landed.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player; one no longer on her knees counts as having landed. |

**Gives** boolean: true once she has landed.

#### `show_beam(self)`

Shows the beam as a wedge from her mouth, as wide as it has grown.

#### `step_third_phase(self)`

Plays one step of her fight in her last form.

**Gives** boolean: whether the next step is played within this update too.

#### `step_third_walk(self, roll)`

Her walking in her last form. Left alone she earns her way to a step forward and then keeps coming; with her advance spent by Samus's shots she backs off fast, then a little more, and starts again.

| Given | Written as | What it is |
| --- | --- | --- |
| `roll` | whole number | The number last drawn, whose second binary digit says how fast a step forward is. |

#### `step_third_neck(self)`

Her neck in her last form: it bobs, and after the hyper beam throws her head back, swings down again for a volley.

#### `baby(self)`

The definition of the giant Metroid that comes to Samus's aid, a data file of the assets.

**Gives** text.

#### `told_when_escape_begins(self)`

What is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for.

**Gives** something of the game's own, to keep and to give back.

#### `late_stage(self)`

The part of her late fight she is in.

**Gives** one of "rainbow_beam", "finishing_off", "drained", "reviving", "third_phase", "dying".

#### `rainbow_stage(self)`

The step of her rainbow beam she is at.

**Gives** one of "extend_neck", "start_charging", "retract_neck", "wait_for_charge", "extend_neck_down", "start_firing", "move_samus_toward_wall", "pin_samus_to_wall", "start_draining_samus", "draining_samus", "finish_firing", "let_samus_fall", "wait_for_samus_to_land", "lower_head", "decide_next_action".

#### `baby_there(self)`

The giant Metroid while it is in the room, alive and not on its way out, as her rings ask, which it shields Samus from; null otherwise.

**Gives** mother_brain_baby or nil.

#### `is_drained_lifeless(self)`

Whether the Metroid has drained the life from her; she stays so until she wakes.

**Gives** boolean.

#### `read_late_fight_values(self)`

Takes what her values give of her great beam, and then of her death.

#### `begin_late_fight(self)`

Her second health is gone: she begins to gather her great beam.

#### `step_late_fight(self, samus)`

Moves her late fight on by one update: a step that says so goes straight on into the next within it. Her colours and her beam are shown after.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she fights. |

#### `on_late_fight_head_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, missile)`

What a hit on her head does to her advance in the late fight.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `missile` | boolean | Whether it is a missile's or a super missile's, which takes all of her advance. |

#### `on_late_fight_head_cue(self, parts, samus)`

Acts on the cues of her brain's timelines that only her late fight gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `parts` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |
| `samus` | player | Samus, whom she strikes at. |

#### `is_dark(self)`

Whether her glows give off nothing now: they shine only while her colours go round the rainbow as she fires her beam, her body flashing every colour in turn with it.

**Gives** boolean.

#### `step_late_colours(self)`

Her colours: every colour in turn while her beam fires, and by her health once she has come back.

#### `step_revival(self)`

Plays one step of her coming back to life and of her killing the giant Metroid.

**Gives** boolean: whether the next step is played within this update too.

#### `mouth_offset(self)`

Where her mouth is from her head.

**Gives** x: number, y: number.

#### `bomb_count(self)`

How many of her bombs are still bouncing.

**Gives** whole number.

#### `step_second_phase(self, samus)`

Moves her second fight on by one update.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she fights. |

#### `think(self)`

Decides what to do next: with her health gone, the end of this part of her fight; otherwise to pace, attack, or fire from her hand.

#### `pace(self)`

Her pacing. Each turn of thought earns her a little toward a step forward; a shot at her head takes it away, and with none left she backs off.

#### `step_forward(self)`

Takes a step forward, unless she is as far forward as she comes, and leaves her half way to earning the next.

#### `walk_forward(self, target_x, speed)`

Walks forward toward a place. Returns whether she is there, or can go no further.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | whole number | How far across the room she is to pass, in pixels. |
| `speed` | text | How fast she steps, as the walks are named: "really_fast", "fast", "medium", "slow" or "really_slow". |

**Gives** boolean: true once she is there, or can go no further.

#### `walk_backward(self, target_x, speed)`

Walks backward toward a place. Returns whether she is there, or can go no further.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | whole number | How far across the room she is to come back to, in pixels. |
| `speed` | text | How fast she steps, as the walks are named: "really_fast", "fast", "medium", "slow" or "really_slow". |

**Gives** boolean: true once she is there, or can go no further.

#### `try_crouch(self)`

Has her crouch, beginning as she stands still.

**Gives** boolean: whether she is crouched.

#### `try_stand(self)`

Has her get to her feet, from a crouch or from leaning; anything else she is doing is left to end.

**Gives** boolean: whether she stands.

#### `choose_attack(self, samus)`

Picks an attack by where Samus is and by chance, and then rests a while.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, asked whether they move as in the air and how high they are. |

#### `decide_bomb_walk(self)`

Before a bomb she nearly always backs off a little way first.

#### `decide_bomb_crouch(self)`

As often as not she throws the bomb standing; otherwise she crouches first.

#### `throw_bomb(self)`

Starts her brain on the throw of a bomb, which its timeline's cue lets go.

#### `aim_laser_quickly(self, samus)`

Swings her head toward Samus's height, fast, before the laser.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player she aims at. |

#### `step_hand_beam(self)`

The beam from her hand: she backs right off, waits for her bombs to be gone, and fires.

#### `begin_hand_beam(self)`

Gathers the beam at her hand and aims it at Samus. With no place free in the room for its glow there is no beam, and what a beam still laying itself down goes by is left as it was.

#### `lay_hand_beam_piece(self)`

Lays down the next piece of the beam from her hand: a step further along its line and knocked a little off it by chance. One that lands outside the fighting floor blows up instead. With no place free in the room for it nothing is laid down, nothing blows up and no number is drawn, and the beam goes on from where it was.

#### `on_head_cue(self, cue, samus)`

Acts on a cue of her brain's timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | text | The cue, its parts divided by colons; one not known here is left to the late fight's. |
| `samus` | player | The player her rings are aimed at. |

#### `aim_rings(self, target_x, target_y)`

Aims her rings at a place: at it if it lies ahead of and a little below or above her mouth, and otherwise as near as she can turn them. Angles here are in 256ths of a turn from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, Samus's or the giant Metroid's. Across. |
| `target_y` | number | The place in the room, Samus's or the giant Metroid's. Down. |

#### `escape_music(self)`

The music of the escape, by name.

**Gives** text.

#### `escape_door_place(self)`

Where the way out is, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `read_death_values(self)`

Takes what her values give of her death and of the way out.

#### `triggered(self, what)`

Told a word by a trigger of the room, a rule or another thing of it.

| Given | Written as | What it is |
| --- | --- | --- |
| `what` | text | The word; one she does not know is an error. |

#### `stumble_from_baby(self)`

The Metroid has flown into her face: she stumbles back a step.

#### `be_drained_by_baby(self)`

The Metroid has latched on and begun to drain her.

#### `prepare_for_last_baby_attack(self)`

The Metroid, hurt, has let go of Samus: she backs off for her last volley at it.

#### `fire_last_baby_attack(self)`

The Metroid is coming at her: she fires her last volley at it.

#### `begin_third_phase(self)`

The Metroid is dead and Samus has its gift: her last form's fight begins.

#### `put_lights_out(self)`

Puts her room's lights out, by telling what changes her room (told of room): the room's own pictures in the colours her data gives for it.

#### `lights_back_steps(self)`

How many steps her room's lights come back by.

**Gives** whole number.

#### `show_lights_back(self, step)`

Shows one step of her room's lights coming back, by telling what changes her room (told of room); the last stays.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step, counted from none and less than lights back steps. |

#### `push_unhittable_updates(self)`

How many updates a push of hers leaves Samus unhittable, as the cartridge's push does whether or not she already was.

**Gives** whole number.

#### `push_knockback_updates(self)`

How many updates a push of hers knocks Samus back for.

**Gives** whole number.

#### `standing_place(self)`

Where her body stands once it has risen, in the room's pixels, before it rises.

**Gives** x: whole number, y: whole number.

#### `risen_y(self)`

How far down the room her body has risen to.

**Gives** whole number.

#### `current_form(self)`

The form she is in.

**Gives** one of "glass", "fake_death", "second_phase", "drained", "third_phase".

#### `current_stage(self)`

The stage of her fight up to its last part.

**Gives** one of "glass", "descent", "ascent", "second_phase", "late_fight".

#### `current_pose(self)`

How her body stands.

**Gives** one of "standing", "walking", "crouching", "crouched", "death_beam", "leaning".

#### `head_health(self)`

What is left of her brain's health.

**Gives** whole number.

#### `brain_on_neck(self)`

Whether her brain is shown on her neck.

**Gives** boolean.

#### `body_touches(self)`

Whether her body pushes Samus away.

**Gives** boolean.

#### `brain_touches(self)`

Whether her brain pushes Samus away.

**Gives** boolean.

#### `neck_touches(self)`

Whether her neck pushes Samus away.

**Gives** boolean.

#### `phase_timer(self)`

The count of the phase she is in.

**Gives** whole number.

#### `brain_shake(self)`

For how many more updates her brain shakes.

**Gives** whole number.

#### `lower_neck(self)`

The angle of the lower part of her neck, in 256ths of a step of angle.

**Gives** whole number.

#### `upper_neck(self)`

The angle of the upper part of her neck, in 256ths of a step of angle.

**Gives** whole number.

#### `neck_turn(self)`

How fast her neck turns, in 256ths of a step of angle an update: its steady speed from when her values are read, until something sets it.

**Gives** whole number.

#### `neck_moves(self)`

Whether her neck moves.

**Gives** boolean.

#### `lower_neck_move(self)`

What the lower part of her neck is doing.

**Gives** one of "none", "bob_down", "bob_up", "lower", "raise".

#### `upper_neck_move(self)`

What the upper part of her neck is doing.

**Gives** one of "none", "bob_down", "bob_up", "lower", "raise".

#### `walk_credit(self)`

What her walking has counted toward her next step.

**Gives** whole number.

#### `drools(self)`

Whether she drools.

**Gives** boolean.

#### `breathes(self)`

Whether she breathes out her small purple breath.

**Gives** boolean.

#### `colours(self)`

Her colours as her fight changes them, read with her data.

**Gives** something of the game's own, to keep and to give back.

#### `head_position(self)`

Where her head is.

**Gives** x: number, y: number.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: her brain alone, in her glass where she is placed: her body is not shown until it rises.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `on_later_head_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, missile)`

What a hit on her head does to her walking, once she is out of the tank.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `missile` | boolean | Whether it is a missile's or a super missile's. |

#### `step_glass(self, samus)`

In her tank. Once the glass is gone and her health with it, and Samus has come close, she seems to die.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, whose place across the room is asked. |

#### `seem_to_die(self)`

She seems to die: her turrets are put out, her Rinkas' sources stop, the music falls silent and she sinks.

#### `place_head(self, samus)`

Moves her head with her neck, when she has one, and puts her brain's shape where her head is. What shakes her brain moves only its picture.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, whose height her neck's bobbing goes by. |

#### `place_brain_shape(self)`

Puts her brain's shape where her head is.

#### `step_closing(self, room)`

Her brain's part of the update's end: it breathes, plays its timeline and is shown, once everything in the room has had its turn. So what a cue of her brain's fires first takes a turn on the next update, and a cue that reads the random number reads the update's last.

| Given | Written as | What it is |
| --- | --- | --- |
| `room` | room | The room she is in, whose player her brain's cues act on. |

#### `play_head(self, timeline)`

Starts her brain on a timeline. Started in her own turn, one that opens with a picture counts the start as that picture's first update, and one that opens with a cue waits for her brain's part of the update's end. Started by a cue of her brain's, it is gone straight on into there.

| Given | Written as | What it is |
| --- | --- | --- |
| `timeline` | text | The name of the timeline, begun again where her brain is playing it already. |

#### `play_brain(self, samus)`

Plays one update of her brain's timeline and acts on the cues it reaches, going on into a timeline a cue starts. Gives the step that update belongs to, which is the picture her brain shows; null with no timeline.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, whom some of the cues aim at. |

**Gives** something of the game's own, to keep and to give back or nil: the step to show; none while her brain plays nothing.

#### `step_neck_angles(self, samus)`

Turns the two parts of her neck, each as it has been told.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player: her head bobs up again once it is as low as they are. |

#### `place_neck(self)`

Lays the joints of her neck out from her shoulder; angles are from straight down toward the right.

#### `push_samus_away(self, samus)`

Pushes Samus away from whichever part of her she has walked into, and hurts her if she is past the body's front.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, pushed by one part of her at most: her body first, then her brain, then her neck. |

#### `pushes(self, samus, part, origin_x, origin_y)`

Pushes Samus to the right and knocks her back if a part of her reaches her, and hurts her past the front of the body.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose body is measured against the part and who is moved if it reaches her. |
| `part` | text | The part, by its name among her contacts: "body", "brain" or "neck". |
| `origin_x` | number | Where that part is in the room, from which its rectangles lie. Across. |
| `origin_y` | number | Where that part is in the room, from which its rectangles lie. Down. |

**Gives** boolean: whether it reached her.

#### `shapes(self)`

The parts of her body that stop shots, as her data places them for each picture of it.

**Gives** something of the game's own, to keep and to give back.

#### `leave(self, effect, at_x, at_y)`

Leaves dust, smoke or a blast, if it is named: each is one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free. It is gone on an update of its own that finds it outside the view, as the cartridge's dust and blasts are.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for nothing to be left. |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

#### `leave_holding_place(self, effect, at_x, at_y, standing?, stays_within?)`

Leaves an effect that is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays, and with none free it is not made. Returns it, or null when it was not made.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | Its file. |
| `at_x` | number | Where it is left. Across. |
| `at_y` | number | Where it is left. Down. |
| `standing` | one of "rearmost", "far_behind", "behind", "just_behind", "in_front", "frontmost", "hindmost", "foremost", "topmost"; may be left out | Where it stands against the player; null for where what is launched and left lies. |
| `stays_within` | whole number; may be left out | The side of the square of the view it must lie in to go on (stays within); null for none. |

**Gives** something of the game's own, to keep and to give back or nil: the effect; none where the room had no place for it.

#### `speed_left_by_following(self, from_x, from_y)`

The speed a blast that follows something leaves in the place it holds among the room's: how far from that thing it lies, each pixel of it a 256th of a pixel an update. The blast never moves by it; whatever next takes the place and sets no speed of its own starts with it, as on the cartridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `from_x` | number | How far the blast lies from what it follows; its whole pixels alone count. Across. |
| `from_y` | number | How far the blast lies from what it follows; its whole pixels alone count. Down. |

**Gives** x: number, y: number: the speed left.
