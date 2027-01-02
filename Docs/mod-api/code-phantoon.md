# What the game offers mods' code: phantoon

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## phantoon

Phantoon: the ghost that haunts the Wrecked Ship. It fades in among a ring of flames, then drifts in a figure of eight dropping flames, unseen to shots, until it opens its eye; only then can it be hurt. Hurt, it turns solid and swoops at Samus; left alone, it shuts its eye and comes back with a rain of flames. A Super Missile in the eye enrages it into throwing rings of flame from the top of the room. Dead, it bursts and fades, and the ship's power comes back.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### phantoon: what you can call

#### `self:resume_fade()`

Lets the fade run again. Its count is not started over: as on the cartridge, his fades share one count that only a fade running to its end starts over, so a fade broken off leaves the next to go on from where it stopped.

#### `self:fade_in(clock, steps)`

Takes a step of fading in over `steps` on the updates it fades on, and returns whether the fade is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: a fade moves on the even ones. |
| `steps` | whole number | How many steps the whole fade takes. |

**Gives** boolean: true once it is wholly in sight.

#### `self:fade_out(clock)`

Takes a step of fading out on the updates it fades on, and returns whether the fade is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: a fade moves on the even ones. |

**Gives** boolean: true once it is wholly out of sight.

#### `self:fade(clock, steps, appearing)`

Takes a step of a fade. A fade's count runs from nothing to one past its length, the first step moving nothing and the last reaching its end, and the step after finishes it and starts the count over. A fade that goes on from a count left by one broken off starts from how solid he is and gets there over the steps it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: a fade moves on the even ones. |
| `steps` | whole number | How many steps the whole fade takes. |
| `appearing` | boolean | Whether he fades into sight, or from it. |

**Gives** boolean: whether the fade is over, as it stays until it is let run again.

#### `self:set_fight_door(walled)`

Has the room's door drawn for the fight, or as it was: what he lists of the door (told of door) is told "close" or "open", and changes the room's blocks where the door is not so already. The door changes as the room's objects take their turn on this update, not in his own: until then, through Samus's move and the enemies' shots, the top block of its column is solid and the rest is as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `walled` | boolean | Whether the door is drawn shut for the fight, or as it was. |

#### `self:centre()`

The one pixel at its middle.

**Gives** text, the name of the part.

#### `self:has_flown_into_rage()`

Whether he has flown into a rage at a super missile since he came into his room.

**Gives** boolean.

#### `self:set_has_flown_into_rage(has_flown_into_rage)`

Sets it: whether he has flown into a rage at a super missile since he came into his room.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_flown_into_rage` | boolean | Whether he has flown into a rage at a super missile since he came into his room. |

#### `self:set_hurt_areas(eye, body, touch)`

Says which of it shots can land on, and whether its touch hurts.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye` | boolean | Whether its eye is there to be met. |
| `body` | boolean | Whether its body and tentacles are. |
| `touch` | boolean | Whether what is there hurts Samus as she touches it. |

#### `self:whole()`

The group his visuals are drawn in as one picture, which is faded, drawn out and broken up as a whole.

**Gives** something of the game's own, to keep and to give back.

#### `self:health_band()`

Which band of its health it is in, from nothing up: it changes colour as it is worn down.

**Gives** whole number.

#### `self:coloured(picture)`

One of its pictures, in the colours of the health it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture's path, which may hold "{health}". |

**Gives** text: the picture's path in those colours.

#### `self:shown_at_rest(content)`

What he shows, as a picture of his room shows him: not as the room is entered, when he is not yet seen, but as he first appears, whole, in the colours of his full health: his body, his tentacles, his mouth and his closed eye, each part's first picture of what it plays as the room is set up.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library his definition is read from, drawn with his room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: his parts, his body beneath them.

#### `self:show_whole()`

Shows the whole of him as he now is. While his hurt flash shows he is white. His parts take the colours of the health he has left as his body does, on the update it changes. And he is seen through, his colours added to the room's, but for the two windows in which he is solid: his swoop, and his turn in a flame rain.

#### `self:show_whole_faded(alpha)`

Shows him as solid as `alpha` at once; a fade after it starts from there.

| Given | Written as | What it is |
| --- | --- | --- |
| `alpha` | number | How solid, from 0 unseen to 1. |

#### `self:set_visible(alpha)`

Shows it as solid as `alpha`, parts and all: the opacity is of the whole picture its parts make together, so its eye covers its body where it lies over it, as on the cartridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `alpha` | number | How solid it is, from 0, not seen, to 1, wholly solid. |

#### `self:close_after_damage()`

Shuts its eye after it has taken enough; whoever asked sends it off by its way out.

#### `self:begin_tracking()`

Begins to track Samus, for a time picked by chance. Its eye opens to harm on its next turn; on the update between, as on the cartridge, the one pixel at its middle is all of it a shot can meet.

#### `self:second_round_settings(clock)`

Sets up its next round: how long its eye stays shut, and which way round its figure of eight goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: on an odd one it goes backward. |

#### `self:step_figure_eight()`

Moves it one update along its figure of eight: easing in, surging, and settling, over and over.

#### `self:step_flame_bursts()`

Moves on the bursts of flames it drops as it drifts: a burst picked by chance, then a long pause.

#### `self:rain(across)`

Lets the flames of a rain hang in a row across the room, to fall one after another, for it at `across`.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far across the room it is taken to be, in pixels, which says the column that falls first. |

#### `self:begin_swoop()`

Starts a swoop.

#### `self:swoop(target_y)`

Moves it one update of a swoop: pulled back and forth across the room after a spot that sweeps it, and toward a height.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_y` | whole number | The height in the room it is pulled toward, in pixels. |

#### `self:look_at_samus()`

Turns its eye to Samus: straight across or up and down when she is nearly level or nearly above, and slantwise otherwise.

#### `self:step_wave()`

One update of the wave, before anything else of his update, as the cartridge runs it with the room's effects: a wave asked for is only set up, its angle a step short of nought; one set up turns its angle and is made anew with the width his last update left it. His body is then shown by it.

#### `self:wave_shift_at(line)`

How far the wave moves the row of his body on a line of the screen: the cartridge's sine at the wave's angle turned on by the line's share of a whole wave, times the wave's width, what is less than a pixel dropped. The cartridge moves the layer's view, so the row moves the other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `line` | whole number | The line of the screen, counted from its top. |

**Gives** whole number: how far right the row moves, in pixels; left, where less than nothing.

#### `self:told_of_door()`

What draws the room's door for the fight and as it was again. It is told "close" once his first flames are all lit, and holds the top block of the door's column solid at once and draws the door shut as the room's objects take their turn, unless that is done or begun already; and "open" as what is left of him is cleared away, and draws the door as it was at that turn, if it is drawn shut. It puts the door's cap out of sight on "close" too, in whose place the door is drawn shut, and shows it again on "open": the cap still stands there through the fight, sealed, and is what stops Samus and her shots.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_door(told_of_door)`

Sets it: what draws the room's door for the fight and as it was again. It is told "close" once his first flames are all lit, and holds the top block of the door's column solid at once and draws the door shut as the room's objects take their turn, unless that is done or begun already; and "open" as what is left of him is cleared away, and draws the door as it was at that turn, if it is drawn shut. It puts the door's cap out of sight on "close" too, in whose place the door is drawn shut, and shows it again on "open": the cap still stands there through the fight, sealed, and is what stops Samus and her shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_door` | something of the game's own, to keep and to give back | What draws the room's door for the fight and as it was again. It is told "close" once his first flames are all lit, and holds the top block of the door's column solid at once and draws the door shut as the room's objects take their turn, unless that is done or begun already; and "open" as what is left of him is cleared away, and draws the door as it was at that turn, if it is drawn shut. It puts the door's cap out of sight on "close" too, in whose place the door is drawn shut, and shows it again on "open": the cap still stands there through the fight, sealed, and is what stops Samus and her shots. |

#### `self:told_of_room()`

What changes its room for it. Once it is gone it is told "power_" and a step's number, counted from none, as the ship's power comes back over the room a step at a time: the room's own pictures are shown in that step's colours.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_room(told_of_room)`

Sets it: what changes its room for it. Once it is gone it is told "power_" and a step's number, counted from none, as the ship's power comes back over the room a step at a time: the room's own pictures are shown in that step's colours.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_room` | something of the game's own, to keep and to give back | What changes its room for it. Once it is gone it is told "power_" and a step's number, counted from none, as the ship's power comes back over the room a step at a time: the room's own pictures are shown in that step's colours. |

#### `self:starting_flames_close()`

Whether its opening ring of flames has been told to close in on it.

**Gives** boolean.

#### `self:flame_centre()`

The middle of the circles its flames turn in.

**Gives** x: number, y: number.

#### `self:ends()`

Counts its wait down by one update, and returns whether that ended it.

**Gives** boolean: true on the update the wait ends.

#### `self:step_own_parts()`

Moves its parts' timelines on, and acts on their cues. Each part shows the step of the timeline that was moved on, as soon as its cues are done: one a cue began on another timeline shows that one from its next step.

#### `self:path()`

The steps of its figure of eight, a pixel or none each way, taken round and round.

**Gives** table, a list of table of `x`, `y`.

#### `self:rain_patterns()`

The eight places it may hang a rain of flames from: where it then is in the room, and the place in path it drifts on from.

**Gives** table, a list of table of `place`, `x`, `y`.

#### `self:appear_sounds()`

The sounds of its coming into sight, by name, heard in turn over and over.

**Gives** table, a list of text.

#### `self:health_bands()`

The set of its pictures, by number, that each band of its health shows.

**Gives** something of the game's own, to keep and to give back.

#### `self:scattered_drops()`

What it scatters when it is gone.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_scattered_drops(scattered_drops)`

Sets it: what it scatters when it is gone.

| Given | Written as | What it is |
| --- | --- | --- |
| `scattered_drops` | something of the game's own, to keep and to give back | What it scatters when it is gone. |

#### `self:drop_scatter()`

Where about it its drops are scattered.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_drop_scatter(drop_scatter)`

Sets it: where about it its drops are scattered.

| Given | Written as | What it is |
| --- | --- | --- |
| `drop_scatter` | something of the game's own, to keep and to give back | Where about it its drops are scattered. |

#### `self:appearances()`

How many times it has been heard coming into sight.

**Gives** whole number.

#### `self:set_appearances(appearances)`

Sets it: how many times it has been heard coming into sight.

| Given | Written as | What it is |
| --- | --- | --- |
| `appearances` | whole number | How many times it has been heard coming into sight. |

#### `self:phase()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:wait()`

How many more updates it goes on with that, where it has a length.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: how many more updates it goes on with that, where it has a length.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | How many more updates it goes on with that, where it has a length. |

#### `self:eye_closed_wait()`

How many more updates its eye stays shut as it drifts.

**Gives** whole number.

#### `self:set_eye_closed_wait(eye_closed_wait)`

Sets it: how many more updates its eye stays shut as it drifts.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye_closed_wait` | whole number | How many more updates its eye stays shut as it drifts. |

#### `self:round_damage()`

The harm done it since its eye last opened: with enough of it, it breaks off.

**Gives** whole number.

#### `self:set_round_damage(round_damage)`

Sets it: the harm done it since its eye last opened: with enough of it, it breaks off.

| Given | Written as | What it is |
| --- | --- | --- |
| `round_damage` | whole number | The harm done it since its eye last opened: with enough of it, it breaks off. |

#### `self:swoop_after_window()`

Whether it was hurt while its eye was open, and so swoops once that is over.

**Gives** boolean.

#### `self:set_swoop_after_window(swoop_after_window)`

Sets it: whether it was hurt while its eye was open, and so swoops once that is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_after_window` | boolean | Whether it was hurt while its eye was open, and so swoops once that is over. |

#### `self:next_is_rain()`

Whether its eye, once shut, is followed by a rain of flames in place of another drift.

**Gives** boolean.

#### `self:set_next_is_rain(next_is_rain)`

Sets it: whether its eye, once shut, is followed by a rain of flames in place of another drift.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_is_rain` | boolean | Whether its eye, once shut, is followed by a rain of flames in place of another drift. |

#### `self:dying()`

Whether it has been killed, after which nothing of it can be met.

**Gives** boolean.

#### `self:set_dying(dying)`

Sets it: whether it has been killed, after which nothing of it can be met.

| Given | Written as | What it is |
| --- | --- | --- |
| `dying` | boolean | Whether it has been killed, after which nothing of it can be met. |

#### `self:turning_solid()`

Whether its eye opens to harm on its next turn, its middle alone being met until then.

**Gives** boolean.

#### `self:set_turning_solid(turning_solid)`

Sets it: whether its eye opens to harm on its next turn, its middle alone being met until then.

| Given | Written as | What it is |
| --- | --- | --- |
| `turning_solid` | boolean | Whether its eye opens to harm on its next turn, its middle alone being met until then. |

#### `self:rage_waves()`

How many waves of flame its rage has thrown.

**Gives** whole number.

#### `self:set_rage_waves(rage_waves)`

Sets it: how many waves of flame its rage has thrown.

| Given | Written as | What it is |
| --- | --- | --- |
| `rage_waves` | whole number | How many waves of flame its rage has thrown. |

#### `self:power_words()`

The word that has its room shown at each step of the ship's power coming back, by the step's number (told of room).

**Gives** table, a list of text.

#### `self:set_power_words(power_words)`

Sets it: the word that has its room shown at each step of the ship's power coming back, by the step's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `power_words` | table, a list of text | The word that has its room shown at each step of the ship's power coming back, by the step's number (told of room). |

#### `self:fade_cycles()`

How many of its dying fades are done, out of sight and back into it counted apart.

**Gives** whole number.

#### `self:set_fade_cycles(fade_cycles)`

Sets it: how many of its dying fades are done, out of sight and back into it counted apart.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_cycles` | whole number | How many of its dying fades are done, out of sight and back into it counted apart. |

#### `self:explosion()`

The number in death explosions of the explosion that comes next.

**Gives** whole number.

#### `self:set_explosion(explosion)`

Sets it: the number in death explosions of the explosion that comes next.

| Given | Written as | What it is |
| --- | --- | --- |
| `explosion` | whole number | The number in death explosions of the explosion that comes next. |

#### `self:explosion_passes()`

How many times its explosions have been gone through to the last.

**Gives** whole number.

#### `self:set_explosion_passes(explosion_passes)`

Sets it: how many times its explosions have been gone through to the last.

| Given | Written as | What it is |
| --- | --- | --- |
| `explosion_passes` | whole number | How many times its explosions have been gone through to the last. |

#### `self:dissolve()`

The size of the blocks its dead body has broken up into, from one.

**Gives** whole number.

#### `self:set_dissolve(dissolve)`

Sets it: the size of the blocks its dead body has broken up into, from one.

| Given | Written as | What it is |
| --- | --- | --- |
| `dissolve` | whole number | The size of the blocks its dead body has broken up into, from one. |

#### `self:power_on()`

The room's own colours at each step of the ship's power coming back, the last of which stays, and how many steps have been taken.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:power_step()`

How many steps of the ship's power coming back have been taken.

**Gives** whole number.

#### `self:set_power_step(power_step)`

Sets it: how many steps of the ship's power coming back have been taken.

| Given | Written as | What it is |
| --- | --- | --- |
| `power_step` | whole number | How many steps of the ship's power coming back have been taken. |

#### `self:cleared_place()`

Where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place").

**Gives** x: whole number, y: whole number.

#### `self:set_cleared_place(x, y)`

Sets it: where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place").

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place"). Across. |
| `y` | whole number | Where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place"). Down. |

#### `self:fade_field()`

The count his fades share, and whether the last fade has finished and waits to be let run again.

**Gives** whole number.

#### `self:set_fade_field(fade_field)`

Sets it: the count his fades share, and whether the last fade has finished and waits to be let run again.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_field` | whole number | The count his fades share, and whether the last fade has finished and waits to be let run again. |

#### `self:fade_done()`

Whether the last fade has finished, so that nothing fades until it is let run again (resume fade).

**Gives** boolean.

#### `self:set_fade_done(fade_done)`

Sets it: whether the last fade has finished, so that nothing fades until it is let run again (resume fade).

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_done` | boolean | Whether the last fade has finished, so that nothing fades until it is let run again (resume fade). |

#### `self:shown_fade()`

The fade he shows: toward being seen or not, and from how solid he was as it began over the steps of the count it had left. Null once a fade has finished or he has been shown at a set strength.

**Gives** appearing: boolean or nil, fade: something of the game's own, to keep and to give back or nil.

#### `self:set_shown_fade(appearing?, fade?)`

Sets it: the fade he shows: toward being seen or not, and from how solid he was as it began over the steps of the count it had left. Null once a fade has finished or he has been shown at a set strength.

| Given | Written as | What it is |
| --- | --- | --- |
| `appearing` | boolean; may be left out | The fade he shows: toward being seen or not, and from how solid he was as it began over the steps of the count it had left. Null once a fade has finished or he has been shown at a set strength. |
| `fade` | something of the game's own, to keep and to give back; may be left out | The fade he shows: toward being seen or not, and from how solid he was as it began over the steps of the count it had left. Null once a fade has finished or he has been shown at a set strength. |

#### `self:path_place()`

The number in path of the step it takes next.

**Gives** whole number.

#### `self:set_path_place(path_place)`

Sets it: the number in path of the step it takes next.

| Given | Written as | What it is |
| --- | --- | --- |
| `path_place` | whole number | The number in path of the step it takes next. |

#### `self:path_backward()`

Whether it takes its figure of eight backward.

**Gives** boolean.

#### `self:set_path_backward(path_backward)`

Sets it: whether it takes its figure of eight backward.

| Given | Written as | What it is |
| --- | --- | --- |
| `path_backward` | boolean | Whether it takes its figure of eight backward. |

#### `self:path_speed()`

How many steps of its figure of eight it takes an update, the whole of them alone taken; less than nothing going backward.

**Gives** number.

#### `self:set_path_speed(path_speed)`

Sets it: how many steps of its figure of eight it takes an update, the whole of them alone taken; less than nothing going backward.

| Given | Written as | What it is |
| --- | --- | --- |
| `path_speed` | number | How many steps of its figure of eight it takes an update, the whole of them alone taken; less than nothing going backward. |

#### `self:path_stage()`

How its drifting stands: 0 easing in, 1 surging, 2 settling.

**Gives** whole number.

#### `self:set_path_stage(path_stage)`

Sets it: how its drifting stands: 0 easing in, 1 surging, 2 settling.

| Given | Written as | What it is |
| --- | --- | --- |
| `path_stage` | whole number | How its drifting stands: 0 easing in, 1 surging, 2 settling. |

#### `self:burst()`

The burst of flames it is dropping, one of flame bursts; empty before its first.

**Gives** table, a list of whole number.

#### `self:set_burst(burst)`

Sets it: the burst of flames it is dropping, one of flame bursts; empty before its first.

| Given | Written as | What it is |
| --- | --- | --- |
| `burst` | table, a list of whole number | The burst of flames it is dropping, one of flame bursts; empty before its first. |

#### `self:burst_at()`

The number in the burst of the flame that falls next; -1 before its first burst.

**Gives** whole number.

#### `self:set_burst_at(burst_at)`

Sets it: the number in the burst of the flame that falls next; -1 before its first burst.

| Given | Written as | What it is |
| --- | --- | --- |
| `burst_at` | whole number | The number in the burst of the flame that falls next; -1 before its first burst. |

#### `self:burst_wait()`

How many more updates until that flame falls, or another burst is picked.

**Gives** whole number.

#### `self:set_burst_wait(burst_wait)`

Sets it: how many more updates until that flame falls, or another burst is picked.

| Given | Written as | What it is |
| --- | --- | --- |
| `burst_wait` | whole number | How many more updates until that flame falls, or another burst is picked. |

#### `self:swoop_target_x()`

How far across the room the spot is that its swoop is pulled after, in pixels, sweeping to and fro.

**Gives** whole number.

#### `self:set_swoop_target_x(swoop_target_x)`

Sets it: how far across the room the spot is that its swoop is pulled after, in pixels, sweeping to and fro.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_target_x` | whole number | How far across the room the spot is that its swoop is pulled after, in pixels, sweeping to and fro. |

#### `self:swoop_target_returning()`

Whether that spot is on its way back to the left.

**Gives** boolean.

#### `self:set_swoop_target_returning(swoop_target_returning)`

Sets it: whether that spot is on its way back to the left.

| Given | Written as | What it is |
| --- | --- | --- |
| `swoop_target_returning` | boolean | Whether that spot is on its way back to the left. |

#### `self:starting_flame()`

How many flames of the opening ring are lit.

**Gives** whole number.

#### `self:set_starting_flame(starting_flame)`

Sets it: how many flames of the opening ring are lit.

| Given | Written as | What it is |
| --- | --- | --- |
| `starting_flame` | whole number | How many flames of the opening ring are lit. |

#### `self:wave_asked()`

The wave asked for, which the next update only sets up: the lines one whole wave takes. Null when none waits.

**Gives** whole number or nil.

#### `self:set_wave_asked(wave_asked?)`

Sets it: the wave asked for, which the next update only sets up: the lines one whole wave takes. Null when none waits.

| Given | Written as | What it is |
| --- | --- | --- |
| `wave_asked` | whole number; may be left out | The wave asked for, which the next update only sets up: the lines one whole wave takes. Null when none waits. |

#### `self:waving()`

Whether a wave has been set up and not ended, the lines one whole wave of it takes, and its angle.

**Gives** boolean.

#### `self:set_waving(waving)`

Sets it: whether a wave has been set up and not ended, the lines one whole wave of it takes, and its angle.

| Given | Written as | What it is |
| --- | --- | --- |
| `waving` | boolean | Whether a wave has been set up and not ended, the lines one whole wave of it takes, and its angle. |

#### `self:wave_lines()`

How many lines of the screen one whole wave takes, which is those of its appearing from when its values are read (read values), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning.

**Gives** whole number.

#### `self:set_wave_lines(wave_lines)`

Sets it: how many lines of the screen one whole wave takes, which is those of its appearing from when its values are read (read values), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning.

| Given | Written as | What it is |
| --- | --- | --- |
| `wave_lines` | whole number | How many lines of the screen one whole wave takes, which is those of its appearing from when its values are read (read values), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning. |

#### `self:wave_angle()`

How many lines of the screen one whole wave takes, which is those of its appearing from when its values are read (read values), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning.

**Gives** whole number.

#### `self:set_wave_angle(wave_angle)`

Sets it: how many lines of the screen one whole wave takes, which is those of its appearing from when its values are read (read values), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning.

| Given | Written as | What it is |
| --- | --- | --- |
| `wave_angle` | whole number | How many lines of the screen one whole wave takes, which is those of its appearing from when its values are read (read values), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning. |

#### `self:wave_quarters()`

How wide the wave is to be, in quarters of a pixel: what the next update's wave is made with.

**Gives** whole number.

#### `self:set_wave_quarters(wave_quarters)`

Sets it: how wide the wave is to be, in quarters of a pixel: what the next update's wave is made with.

| Given | Written as | What it is |
| --- | --- | --- |
| `wave_quarters` | whole number | How wide the wave is to be, in quarters of a pixel: what the next update's wave is made with. |

#### `self:wave_shown()`

The wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel.

**Gives** angle: whole number, quarters: whole number.

#### `self:set_wave_shown(angle, quarters)`

Sets it: the wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel.

| Given | Written as | What it is |
| --- | --- | --- |
| `angle` | whole number | The wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel. |
| `quarters` | whole number | The wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel. |

### phantoon: what your code may give

#### `resume_fade(self)`

Lets the fade run again. Its count is not started over: as on the cartridge, his fades share one count that only a fade running to its end starts over, so a fade broken off leaves the next to go on from where it stopped.

#### `fade_in(self, clock, steps)`

Takes a step of fading in over `steps` on the updates it fades on, and returns whether the fade is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: a fade moves on the even ones. |
| `steps` | whole number | How many steps the whole fade takes. |

**Gives** boolean: true once it is wholly in sight.

#### `fade_out(self, clock)`

Takes a step of fading out on the updates it fades on, and returns whether the fade is over.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: a fade moves on the even ones. |

**Gives** boolean: true once it is wholly out of sight.

#### `fade(self, clock, steps, appearing)`

Takes a step of a fade. A fade's count runs from nothing to one past its length, the first step moving nothing and the last reaching its end, and the step after finishes it and starts the count over. A fade that goes on from a count left by one broken off starts from how solid he is and gets there over the steps it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: a fade moves on the even ones. |
| `steps` | whole number | How many steps the whole fade takes. |
| `appearing` | boolean | Whether he fades into sight, or from it. |

**Gives** boolean: whether the fade is over, as it stays until it is let run again.

#### `set_fight_door(self, walled)`

Has the room's door drawn for the fight, or as it was: what he lists of the door (told of door) is told "close" or "open", and changes the room's blocks where the door is not so already. The door changes as the room's objects take their turn on this update, not in his own: until then, through Samus's move and the enemies' shots, the top block of its column is solid and the rest is as it was.

| Given | Written as | What it is |
| --- | --- | --- |
| `walled` | boolean | Whether the door is drawn shut for the fight, or as it was. |

#### `centre(self)`

The one pixel at its middle.

**Gives** text, the name of the part.

#### `has_flown_into_rage(self)`

Whether he has flown into a rage at a super missile since he came into his room.

**Gives** boolean.

#### `answer_shot(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, damage)`

His answer to a shot that meets him hurt, with the damage it did.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `damage` | whole number | The harm it did him; none for one that did not hurt. |

#### `set_hurt_areas(self, eye, body, touch)`

Says which of it shots can land on, and whether its touch hurts.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye` | boolean | Whether its eye is there to be met. |
| `body` | boolean | Whether its body and tentacles are. |
| `touch` | boolean | Whether what is there hurts Samus as she touches it. |

#### `whole(self)`

The group his visuals are drawn in as one picture, which is faded, drawn out and broken up as a whole.

**Gives** something of the game's own, to keep and to give back.

#### `health_band(self)`

Which band of its health it is in, from nothing up: it changes colour as it is worn down.

**Gives** whole number.

#### `coloured(self, picture)`

One of its pictures, in the colours of the health it has left.

| Given | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture's path, which may hold "{health}". |

**Gives** text: the picture's path in those colours.

#### `shown_at_rest(self, content)`

What he shows, as a picture of his room shows him: not as the room is entered, when he is not yet seen, but as he first appears, whole, in the colours of his full health: his body, his tentacles, his mouth and his closed eye, each part's first picture of what it plays as the room is set up.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library his definition is read from, drawn with his room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: his parts, his body beneath them.

#### `show_whole(self)`

Shows the whole of him as he now is. While his hurt flash shows he is white. His parts take the colours of the health he has left as his body does, on the update it changes. And he is seen through, his colours added to the room's, but for the two windows in which he is solid: his swoop, and his turn in a flame rain.

#### `show_whole_faded(self, alpha)`

Shows him as solid as `alpha` at once; a fade after it starts from there.

| Given | Written as | What it is |
| --- | --- | --- |
| `alpha` | number | How solid, from 0 unseen to 1. |

#### `set_visible(self, alpha)`

Shows it as solid as `alpha`, parts and all: the opacity is of the whole picture its parts make together, so its eye covers its body where it lies over it, as on the cartridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `alpha` | number | How solid it is, from 0, not seen, to 1, wholly solid. |

#### `close_after_damage(self)`

Shuts its eye after it has taken enough; whoever asked sends it off by its way out.

#### `begin_tracking(self)`

Begins to track Samus, for a time picked by chance. Its eye opens to harm on its next turn; on the update between, as on the cartridge, the one pixel at its middle is all of it a shot can meet.

#### `second_round_settings(self, clock)`

Sets up its next round: how long its eye stays shut, and which way round its figure of eight goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `clock` | whole number | The session's count of updates: on an odd one it goes backward. |

#### `step_figure_eight(self)`

Moves it one update along its figure of eight: easing in, surging, and settling, over and over.

#### `step_flame_bursts(self)`

Moves on the bursts of flames it drops as it drifts: a burst picked by chance, then a long pause.

#### `rain(self, across)`

Lets the flames of a rain hang in a row across the room, to fall one after another, for it at `across`.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far across the room it is taken to be, in pixels, which says the column that falls first. |

#### `begin_swoop(self)`

Starts a swoop.

#### `swoop(self, target_y)`

Moves it one update of a swoop: pulled back and forth across the room after a spot that sweeps it, and toward a height.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_y` | whole number | The height in the room it is pulled toward, in pixels. |

#### `look_at_samus(self)`

Turns its eye to Samus: straight across or up and down when she is nearly level or nearly above, and slantwise otherwise.

#### `step_wave(self)`

One update of the wave, before anything else of his update, as the cartridge runs it with the room's effects: a wave asked for is only set up, its angle a step short of nought; one set up turns its angle and is made anew with the width his last update left it. His body is then shown by it.

#### `wave_shift_at(self, line)`

How far the wave moves the row of his body on a line of the screen: the cartridge's sine at the wave's angle turned on by the line's share of a whole wave, times the wave's width, what is less than a pixel dropped. The cartridge moves the layer's view, so the row moves the other way.

| Given | Written as | What it is |
| --- | --- | --- |
| `line` | whole number | The line of the screen, counted from its top. |

**Gives** whole number: how far right the row moves, in pixels; left, where less than nothing.

#### `told_of_door(self)`

What draws the room's door for the fight and as it was again. It is told "close" once his first flames are all lit, and holds the top block of the door's column solid at once and draws the door shut as the room's objects take their turn, unless that is done or begun already; and "open" as what is left of him is cleared away, and draws the door as it was at that turn, if it is drawn shut. It puts the door's cap out of sight on "close" too, in whose place the door is drawn shut, and shows it again on "open": the cap still stands there through the fight, sealed, and is what stops Samus and her shots.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_room(self)`

What changes its room for it. Once it is gone it is told "power_" and a step's number, counted from none, as the ship's power comes back over the room a step at a time: the room's own pictures are shown in that step's colours.

**Gives** something of the game's own, to keep and to give back.

#### `starting_flames_close(self)`

Whether its opening ring of flames has been told to close in on it.

**Gives** boolean.

#### `flame_centre(self)`

The middle of the circles its flames turn in.

**Gives** x: number, y: number.

#### `ends(self)`

Counts its wait down by one update, and returns whether that ended it.

**Gives** boolean: true on the update the wait ends.

#### `step_own_parts(self)`

Moves its parts' timelines on, and acts on their cues. Each part shows the step of the timeline that was moved on, as soon as its cues are done: one a cue began on another timeline shows that one from its next step.
