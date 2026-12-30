# What the game offers mods' code: mother_brain_baby

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## mother_brain_baby

The giant Metroid that comes to Samus's aid against Mother Brain. It swoops in as her last beam fires, latches onto her head and drains her until she stands lifeless; then it flies to Samus and gives her energy back. When Mother Brain wakes and fires on them it shields Samus until it can take no more, lets go, and charges; her last volley kills it. As it falls Samus takes in what it leaves her, the hyper beam.

It has all a [enemy](code-enemy.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### mother_brain_baby: what you can call

#### `self:fade_to_black()`

Once it has sunk far enough it fades to black. Returns whether it has gone.

**Gives** boolean: true once it is black and gone.

#### `self:show_own_colours()`

Shows it in the colours it arrives in, with its fade to black over them once that has begun, as soon as it shows a picture to work them out by.

#### `self:fly_toward(target_x, target_y, divisor, wrong_way_kick)`

Draws it toward a place.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room. Across. |
| `target_y` | number | The place in the room. Down. |
| `divisor` | whole number | How gently it is drawn, from 1, the hardest, to 16: its pull is its distance from the place over this. |
| `wrong_way_kick` | number | What more turns it about each update it flies away from the place across, out of view. |

#### `self:is_at(place_x, place_y, reach)`

Whether it is over a place, give or take `reach` pixels beyond its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The place in the room. Across. |
| `place_y` | number | The place in the room. Down. |
| `reach` | whole number | How far past its own size the place may lie, across and down, in pixels. |

**Gives** boolean: true while it is over the place.

#### `self:close_on(target_x, target_y, gain)`

Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns whether it is there, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, whose whole pixels are asked. Across. |
| `target_y` | number | The place in the room, whose whole pixels are asked. Down. |
| `gain` | number | How much speed it gains toward the place each update, across and down apart, up to five pixels. |

**Gives** boolean: true once it is there.

#### `self:swoop(turn, target, speed)`

Flies it along a heading that turns toward a heading and stops there, at a speed that moves toward a speed. Headings are in 256ths of a 256th of a turn, from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How much is taken off its heading this update, which turns it back toward straight down. |
| `target` | whole number | The heading it turns no further than. |
| `speed` | number | The speed it moves toward, by an eighth of a pixel an update. |

#### `self:rise_to_ceiling(samus, head_x, head_y)`

It rises from her head to the ceiling, and from there sets off for Samus, who sinks to her knees.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, put on her knees once it is there. |
| `head_x` | number | Where Mother Brain's head is, straight above which it rises. Across. |
| `head_y` | number | Where Mother Brain's head is, straight above which it rises. Down. |

#### `self:step_samus_glow(samus)`

Samus begins to glow once it has fallen nearly to her, and the glow slows as it goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player; one no longer drained has no glow from it. |

#### `self:samus_theme_music()`

The music that plays once it is dead, by name.

**Gives** text.

#### `self:set_samus_theme_music(samus_theme_music)`

Sets it: the music that plays once it is dead, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus_theme_music` | text | The music that plays once it is dead, by name. |

#### `self:arrival_place()`

Where it comes in, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_arrival_place(x, y)`

Sets it: where it comes in, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where it comes in, in the room's pixels. Across. |
| `y` | whole number | Where it comes in, in the room's pixels. Down. |

#### `self:is_spent()`

Whether it can take no more of Mother Brain's rings.

**Gives** boolean.

#### `self:come_for(mother)`

Says whose fight it has come to.

| Given | Written as | What it is |
| --- | --- | --- |
| `mother` | mother_brain | The Mother Brain it drains, told as she makes it. |

#### `self:covers(area_left, area_top, area_width, area_height)`

Whether it is in the way of something filling `area`.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | What the thing takes up of the room, in pixels. |
| `area_top` | whole number | What the thing takes up of the room, in pixels. |
| `area_width` | whole number | What the thing takes up of the room, in pixels. |
| `area_height` | whole number | What the thing takes up of the room, in pixels. |

**Gives** boolean: true where the two overlap.

#### `self:take_ring(damage)`

Takes one of Mother Brain's rings.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | What the ring would take from Samus, taken from what it can still bear. |

#### `self:place_at(at_x, at_y)`

Puts it at the whole pixels of `at`, keeping the parts of a pixel it had, as the cartridge places it where it holds on: on her head, on Samus, and where it was struck. The parts it kept tell once it flies again.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room. Across. |
| `at_y` | number | The place in the room. Down. |

#### `self:step_phase(mother, samus, head_x, head_y)`

Plays one step of what it is doing. Returns whether the next step is to be played at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `mother` | mother_brain | The Mother Brain it has come for, told what it does to her. |
| `samus` | player | The player it heals and shields. |
| `head_x` | number | Where Mother Brain's head is as this update begins. Across. |
| `head_y` | number | Where Mother Brain's head is as this update begins. Down. |

**Gives** boolean: true where the next step is played on this update too.

#### `self:put_samus(samus, pose)`

Puts a drained Samus in a pose; one who had got up is drained again, the cartridge setting only her pose: what she was doing goes on moving her beneath it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, drained already or up again, who is left drained. |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose of a drained Samus they are put in. |

#### `self:touches(samus)`

Whether it touches Samus. One who has just been hurt it cannot touch.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose body's rectangle is measured from her middle against its reach. |

**Gives** boolean: true while it touches her.

#### `self:leave(effect, at_x, at_y)`

Leaves an effect, if it is named: its dust and its blasts, each one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free. It is gone on an update of its own that finds it outside the view, as the cartridge's dust and blasts are.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for nothing to be left. |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |

#### `self:arrived()`

Its colours as it arrives, and each step of its fade to black ("colours": "arrived" and "fade").

**Gives** something of the game's own, to keep and to give back.

#### `self:set_arrived(arrived)`

Sets it: its colours as it arrives, and each step of its fade to black ("colours": "arrived" and "fade").

| Given | Written as | What it is |
| --- | --- | --- |
| `arrived` | something of the game's own, to keep and to give back | Its colours as it arrives, and each step of its fade to black ("colours": "arrived" and "fade"). |

#### `self:fade()`

The changes of its colours that fade it to black, a step each, laid over those it arrived in.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:fade_shown()`

The step of its fade it shows, or none before its fade.

**Gives** whole number or nil.

#### `self:set_fade_shown(fade_shown?)`

Sets it: the step of its fade it shows, or none before its fade.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_shown` | whole number; may be left out | The step of its fade it shows, or none before its fade. |

#### `self:colours_changed()`

Whether its colours have changed since it was last shown them.

**Gives** boolean.

#### `self:set_colours_changed(colours_changed)`

Sets it: whether its colours have changed since it was last shown them.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours_changed` | boolean | Whether its colours have changed since it was last shown them. |

#### `self:death_scatter()`

Where it bursts as it dies, from its own place, taken in turn (death scatter); none until its data is read.

**Gives** table, a list of table of `x`, `y`.

#### `self:on_her_head()`

Where it sits on Mother Brain's head, from the head's place (on her head).

**Gives** x: number, y: number.

#### `self:set_on_her_head(x, y)`

Sets it: where it sits on Mother Brain's head, from the head's place (on her head).

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it sits on Mother Brain's head, from the head's place (on her head). Across. |
| `y` | number | Where it sits on Mother Brain's head, from the head's place (on her head). Down. |

#### `self:on_samus()`

Where it sits on Samus, from her place (on samus).

**Gives** x: number, y: number.

#### `self:set_on_samus(x, y)`

Sets it: where it sits on Samus, from her place (on samus).

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it sits on Samus, from her place (on samus). Across. |
| `y` | number | Where it sits on Samus, from her place (on samus). Down. |

#### `self:mother()`

The Mother Brain whose fight it has come to; null until it is told.

**Gives** mother_brain or nil.

#### `self:set_mother(mother?)`

Sets it: the Mother Brain whose fight it has come to; null until it is told.

| Given | Written as | What it is |
| --- | --- | --- |
| `mother` | mother_brain; may be left out | The Mother Brain whose fight it has come to; null until it is told. |

#### `self:phase()`

What it is doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:again()`

Whether the step of its stage asked for the next to be played on this update too.

**Gives** boolean.

#### `self:set_again(again)`

Sets it: whether the step of its stage asked for the next to be played on this update too.

| Given | Written as | What it is |
| --- | --- | --- |
| `again` | boolean | Whether the step of its stage asked for the next to be played on this update too. |

#### `self:mother_head()`

Where Mother Brain's head was as this update began.

**Gives** x: number, y: number.

#### `self:set_mother_head(x, y)`

Sets it: where Mother Brain's head was as this update began.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where Mother Brain's head was as this update began. Across. |
| `y` | number | Where Mother Brain's head was as this update began. Down. |

#### `self:timer()`

How many more updates it goes on with what it is doing, where that has a length.

**Gives** whole number.

#### `self:set_timer(timer)`

Sets it: how many more updates it goes on with what it is doing, where that has a length.

| Given | Written as | What it is |
| --- | --- | --- |
| `timer` | whole number | How many more updates it goes on with what it is doing, where that has a length. |

#### `self:energy_left()`

How much more of Mother Brain's rings it can take before it lets go of Samus, and later before it dies.

**Gives** whole number.

#### `self:set_energy_left(energy_left)`

Sets it: how much more of Mother Brain's rings it can take before it lets go of Samus, and later before it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `energy_left` | whole number | How much more of Mother Brain's rings it can take before it lets go of Samus, and later before it dies. |

#### `self:leg()`

The number in route of the place it is making for on its way to Samus.

**Gives** whole number.

#### `self:set_leg(leg)`

Sets it: the number in route of the place it is making for on its way to Samus.

| Given | Written as | What it is |
| --- | --- | --- |
| `leg` | whole number | The number in route of the place it is making for on its way to Samus. |

#### `self:speed()`

How fast it swoops as it comes in, along its heading.

**Gives** number.

#### `self:set_speed(speed)`

Sets it: how fast it swoops as it comes in, along its heading.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | How fast it swoops as it comes in, along its heading. |

#### `self:heading()`

The way it swoops as it comes in, in 256ths of a 256th of a turn from straight down toward the right.

**Gives** whole number.

#### `self:set_heading(heading)`

Sets it: the way it swoops as it comes in, in 256ths of a 256th of a turn from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `heading` | whole number | The way it swoops as it comes in, in 256ths of a 256th of a turn from straight down toward the right. |

#### `self:ring_shake()`

How many more updates a ring that struck it shakes it.

**Gives** whole number.

#### `self:set_ring_shake(ring_shake)`

Sets it: how many more updates a ring that struck it shakes it.

| Given | Written as | What it is |
| --- | --- | --- |
| `ring_shake` | whole number | How many more updates a ring that struck it shakes it. |

#### `self:pending_cries()`

How many rings have struck it since it last cried out.

**Gives** whole number.

#### `self:set_pending_cries(pending_cries)`

Sets it: how many rings have struck it since it last cried out.

| Given | Written as | What it is |
| --- | --- | --- |
| `pending_cries` | whole number | How many rings have struck it since it last cried out. |

#### `self:struck_at()`

Where it was as the last ring killed it, which it shakes about.

**Gives** x: number, y: number.

#### `self:set_struck_at(x, y)`

Sets it: where it was as the last ring killed it, which it shakes about.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it was as the last ring killed it, which it shakes about. Across. |
| `y` | number | Where it was as the last ring killed it, which it shakes about. Down. |

#### `self:fade_step()`

The step of its fade to black that comes next.

**Gives** whole number.

#### `self:set_fade_step(fade_step)`

Sets it: the step of its fade to black that comes next.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_step` | whole number | The step of its fade to black that comes next. |

#### `self:fade_wait()`

How many more updates until that step.

**Gives** whole number.

#### `self:set_fade_wait(fade_wait)`

Sets it: how many more updates until that step.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_wait` | whole number | How many more updates until that step. |

#### `self:blasts()`

What sets off the blasts of its death, one every few updates at each place about it in turn.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_blasts(blasts)`

Sets it: what sets off the blasts of its death, one every few updates at each place about it in turn.

| Given | Written as | What it is |
| --- | --- | --- |
| `blasts` | something of the game's own, to keep and to give back | What sets off the blasts of its death, one every few updates at each place about it in turn. |

#### `self:lights_shown()`

How many steps of the room's lights' coming back have been shown.

**Gives** whole number.

#### `self:set_lights_shown(lights_shown)`

Sets it: how many steps of the room's lights' coming back have been shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `lights_shown` | whole number | How many steps of the room's lights' coming back have been shown. |

#### `self:samus_glow()`

How the glow it gives Samus stands, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:glow_part()`

How far on the glow is toward holding each colour an update longer, in 256ths.

**Gives** whole number.

#### `self:set_glow_part(glow_part)`

Sets it: how far on the glow is toward holding each colour an update longer, in 256ths.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_part` | whole number | How far on the glow is toward holding each colour an update longer, in 256ths. |

### mother_brain_baby: what your code may give

#### `fade_to_black(self)`

Once it has sunk far enough it fades to black. Returns whether it has gone.

**Gives** boolean: true once it is black and gone.

#### `show_own_colours(self)`

Shows it in the colours it arrives in, with its fade to black over them once that has begun, as soon as it shows a picture to work them out by.

#### `fly_toward(self, target_x, target_y, divisor, wrong_way_kick)`

Draws it toward a place.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room. Across. |
| `target_y` | number | The place in the room. Down. |
| `divisor` | whole number | How gently it is drawn, from 1, the hardest, to 16: its pull is its distance from the place over this. |
| `wrong_way_kick` | number | What more turns it about each update it flies away from the place across, out of view. |

#### `is_at(self, place_x, place_y, reach)`

Whether it is over a place, give or take `reach` pixels beyond its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `place_x` | number | The place in the room. Across. |
| `place_y` | number | The place in the room. Down. |
| `reach` | whole number | How far past its own size the place may lie, across and down, in pixels. |

**Gives** boolean: true while it is over the place.

#### `close_on(self, target_x, target_y, gain)`

Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns whether it is there, across and down.

| Given | Written as | What it is |
| --- | --- | --- |
| `target_x` | number | The place in the room, whose whole pixels are asked. Across. |
| `target_y` | number | The place in the room, whose whole pixels are asked. Down. |
| `gain` | number | How much speed it gains toward the place each update, across and down apart, up to five pixels. |

**Gives** boolean: true once it is there.

#### `swoop(self, turn, target, speed)`

Flies it along a heading that turns toward a heading and stops there, at a speed that moves toward a speed. Headings are in 256ths of a 256th of a turn, from straight down toward the right.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn` | whole number | How much is taken off its heading this update, which turns it back toward straight down. |
| `target` | whole number | The heading it turns no further than. |
| `speed` | number | The speed it moves toward, by an eighth of a pixel an update. |

#### `rise_to_ceiling(self, samus, head_x, head_y)`

It rises from her head to the ceiling, and from there sets off for Samus, who sinks to her knees.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, put on her knees once it is there. |
| `head_x` | number | Where Mother Brain's head is, straight above which it rises. Across. |
| `head_y` | number | Where Mother Brain's head is, straight above which it rises. Down. |

#### `step_samus_glow(self, samus)`

Samus begins to glow once it has fallen nearly to her, and the glow slows as it goes on.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player; one no longer drained has no glow from it. |

#### `samus_theme_music(self)`

The music that plays once it is dead, by name.

**Gives** text.

#### `arrival_place(self)`

Where it comes in, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `is_spent(self)`

Whether it can take no more of Mother Brain's rings.

**Gives** boolean.

#### `come_for(self, mother)`

Says whose fight it has come to.

| Given | Written as | What it is |
| --- | --- | --- |
| `mother` | mother_brain | The Mother Brain it drains, told as she makes it. |

#### `covers(self, area_left, area_top, area_width, area_height)`

Whether it is in the way of something filling `area`.

| Given | Written as | What it is |
| --- | --- | --- |
| `area_left` | whole number | What the thing takes up of the room, in pixels. |
| `area_top` | whole number | What the thing takes up of the room, in pixels. |
| `area_width` | whole number | What the thing takes up of the room, in pixels. |
| `area_height` | whole number | What the thing takes up of the room, in pixels. |

**Gives** boolean: true where the two overlap.

#### `take_ring(self, damage)`

Takes one of Mother Brain's rings.

| Given | Written as | What it is |
| --- | --- | --- |
| `damage` | whole number | What the ring would take from Samus, taken from what it can still bear. |

#### `place_at(self, at_x, at_y)`

Puts it at the whole pixels of `at`, keeping the parts of a pixel it had, as the cartridge places it where it holds on: on her head, on Samus, and where it was struck. The parts it kept tell once it flies again.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | The place in the room. Across. |
| `at_y` | number | The place in the room. Down. |

#### `step_phase(self, mother, samus, head_x, head_y)`

Plays one step of what it is doing. Returns whether the next step is to be played at once.

| Given | Written as | What it is |
| --- | --- | --- |
| `mother` | mother_brain | The Mother Brain it has come for, told what it does to her. |
| `samus` | player | The player it heals and shields. |
| `head_x` | number | Where Mother Brain's head is as this update begins. Across. |
| `head_y` | number | Where Mother Brain's head is as this update begins. Down. |

**Gives** boolean: true where the next step is played on this update too.

#### `put_samus(self, samus, pose)`

Puts a drained Samus in a pose; one who had got up is drained again, the cartridge setting only her pose: what she was doing goes on moving her beneath it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, drained already or up again, who is left drained. |
| `pose` | one of "pinned", "kneeling", "struggling", "getting_up", "standing", "frozen", "released" | The pose of a drained Samus they are put in. |

#### `touches(self, samus)`

Whether it touches Samus. One who has just been hurt it cannot touch.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus, whose body's rectangle is measured from her middle against its reach. |

**Gives** boolean: true while it touches her.

#### `leave(self, effect, at_x, at_y)`

Leaves an effect, if it is named: its dust and its blasts, each one of the enemies' shots on the cartridge, which holds one of the room's places while it plays and is not made with none free. It is gone on an update of its own that finds it outside the view, as the cartridge's dust and blasts are.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline; empty for nothing to be left. |
| `at_x` | number | Where in the room it is left. Across. |
| `at_y` | number | Where in the room it is left. Down. |
