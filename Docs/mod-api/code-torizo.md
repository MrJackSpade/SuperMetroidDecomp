# What the game offers mods' code: torizo

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## torizo

A Torizo: a Chozo statue that comes to life, of which there are two, each a class of its own that says what is its alone (bomb torizo, golden torizo). Bomb Torizo sits holding the Bombs until its hand crumbles; Golden Torizo drops from above when Samus walks under it. Both walk at her, turning when she gets behind them, and from their timelines spew orbs, throw sonic booms and jump back when she comes close. Bomb Torizo swipes at her when she is behind it, and loses its gut and then its face as its health runs down. Golden Torizo dodges missiles, catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps jumping, fires beams from its eyes, staggers when stunned, and near death lets eggs out of its chest.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### torizo: what you can call

#### `self:step_belly_glow()`

Moves its belly's glow on, as the update begins and before anything of its own: once lit, its first step shows, and each step after when the one before has had its updates, round and round; on the first update it has no health it ends, and the step it was on stays shown.

#### `self:show_glow_step(step)`

Shows step `step` of its belly's glow for that step's updates; a fade running goes on over it afresh.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step's number in belly glow steps. |

#### `self:show_colouring(colouring)`

Shows `colouring` at once: a fade running goes on from it on its next step, and its belly's glow shows over it unless it is the white of its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `colouring` | something of the game's own, to keep and to give back | The change of its pictures' colours. |

#### `self:fade_toward(colouring)`

Names the colouring its fade runs toward; unless one has moved already, the fade starts from the colours shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `colouring` | text | The colouring's name in its data. |

#### `self:step_fade()`

Takes a step of its fade by the count every gradual fade shares, which his waking leaves at one. The step the count completes a fade on leaves it in the colouring faded toward, or in a colouring its hurt showed since its last step; on any other, its first step shows the colours it starts from and each one after moves a part more.

#### `self:show_own_colours()`

Shows its colours on its visual, once they have changed and it shows a picture to change them on.

#### `self:colours_on(visual)`

The colours it shows on `visual` now: its colouring, or its fade's part of the way from it to the colouring faded toward; and over that, but for the white of its flash, its belly's glow, which a moving fade takes toward the glowing colours of the colouring faded toward, from the step of the glow showing, by the parts the fade has moved since it first stepped over that step.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | What draws it, by whose picture the changes are worked out. |

**Gives** table, a list of something of the game's own, to keep and to give back: the colours, each with what it is shown as.

#### `self:colouring_between_flashes()`

The colouring it shows between the white of its hurt flash.

**Gives** something of the game's own, to keep and to give back: the change of colours.

#### `self:colouring(name)`

The colouring of a name from its data.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name; one its data does not have throws. |

**Gives** something of the game's own, to keep and to give back: the change of colours.

#### `self:faces_right()`

Whether it faces right.

**Gives** boolean.

#### `self:ahead(facing_right_x, facing_right_y)`

A place given for when it faces right, turned to the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_right_x` | number | How far the place lies from it when it faces right. Across. |
| `facing_right_y` | number | How far the place lies from it when it faces right. Down. |

**Gives** x: number, y: number: the place, for the way it faces.

#### `self:faces_samus()`

Whether it faces Samus; one facing left faces her when she is level with it too.

**Gives** boolean: true while it does.

#### `self:faces_away_from_samus()`

Whether Samus is behind it; behind one facing right is anywhere left of it, behind one facing left anywhere not left of it.

**Gives** boolean: true while she is behind it.

#### `self:turn_about()`

The timeline that turns it about, for the kind of Torizo it is now.

**Gives** text: the timeline's name.

#### `self:turning_kind()`

What begins the names of the timelines a whole one of its kind turns about by.

**Gives** text.

#### `self:side()`

The way it faces, as its timelines name it.

**Gives** text.

#### `self:side_named(side)`

The way a cue names.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | text | "left" or "right"; anything else throws. |

**Gives** one of "left", "right": the way.

#### `self:set_box(box_left?, box_top?, box_width?, box_height?, sitting)`

Gives it the part of it that can be touched and shot, which changes with its pose; none for a pose that has none. Its sitting and standing-up poses take shots another way from the rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `box_left` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `box_top` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `box_width` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `box_height` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `sitting` | boolean | Whether the pose is one of its sitting or standing-up ones. |

#### `self:move_body()`

Moves its body as what it is doing says.

#### `self:apply_gravity()`

Lets it fall, faster and faster; landing from a real fall shakes the room.

#### `self:set_fall(speed)`

Sets its speed down; any speed but the one it rests at means it is really falling.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed down from now; up, where less than nothing. |

#### `self:fall_at_rest()`

Leaves it pressing down on the ground at rest.

#### `self:leap(across, down, timeline)`

Has it leave the ground, feeling as far for the ground as it ever does until its next step.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | Its speed across. |
| `down` | number | Its speed down as it leaves; up, being less than nothing. |
| `timeline` | text | The timeline it leaps by. |

#### `self:maybe_drool()`

Now and then, when its health is low, a drop falls from it.

#### `self:drool()`

Lets a drop fall from about its middle; with no place free in the room none falls, and no number is drawn for it.

#### `self:spew_drool()`

Throws a gob out of its broken gut; with no place free in the room none is thrown, and no number is drawn for it.

#### `self:spew_orb(shot, from_x, from_y, across, up)`

Spews something ahead of it, up and forward, with chance nudging its speed each way, and returns it. With no place free in the room nothing is spewed and no number is drawn for it, and this returns null.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot's name in its data: "orb" or "egg". |
| `from_x` | number | Where it leaves the Torizo, from its place, as when it faces right. Across. |
| `from_y` | number | Where it leaves the Torizo, from its place, as when it faces right. Down. |
| `across` | number | Its speed the way the Torizo faces, before chance's nudge of up to half a pixel. |
| `up` | number | Its speed up, before the same. |

**Gives** shot or nil: the shot; none where the room had no place for it.

#### `self:stand_idle()`

Has it do nothing of itself, its timeline alone moving it.

#### `self:hand()`

The hand that holds its item (i crumbling hand): it sits until the hand has crumbled away, and takes the look the hand asks of it as the hand goes. Empty for one that waits on none.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_hand(hand)`

Sets it: the hand that holds its item (i crumbling hand): it sits until the hand has crumbled away, and takes the look the hand asks of it as the hand goes. Empty for one that waits on none.

| Given | Written as | What it is |
| --- | --- | --- |
| `hand` | something of the game's own, to keep and to give back | The hand that holds its item (i crumbling hand): it sits until the hand has crumbled away, and takes the look the hand asks of it as the hand goes. Empty for one that waits on none. |

#### `self:awakening_music()`

The music as it wakes, by name.

**Gives** text.

#### `self:set_awakening_music(awakening_music)`

Sets it: the music as it wakes, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `awakening_music` | text | The music as it wakes, by name. |

#### `self:wake_corner()`

The golden one wakes when Samus is right of here and below it, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_wake_corner(x, y)`

Sets it: the golden one wakes when Samus is right of here and below it, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | The golden one wakes when Samus is right of here and below it, in the room's pixels. Across. |
| `y` | whole number | The golden one wakes when Samus is right of here and below it, in the room's pixels. Down. |

#### `self:floor_y()`

How far down the room the golden one comes to rest, in pixels.

**Gives** whole number.

#### `self:set_floor_y(floor_y)`

Sets it: how far down the room the golden one comes to rest, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `floor_y` | whole number | How far down the room the golden one comes to rest, in pixels. |

#### `self:eye_beam_flames()`

Whether the flames its eye beams leave on the floor are let burn at the moment.

**Gives** boolean.

#### `self:set_eye_beam_flames(eye_beam_flames)`

Sets it: whether the flames its eye beams leave on the floor are let burn at the moment.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye_beam_flames` | boolean | Whether the flames its eye beams leave on the floor are let burn at the moment. |

#### `self:leading_foot()`

The foot that leads in the step it is in, its right or its left.

**Gives** one of "left", "right".

#### `self:set_leading_foot(leading_foot)`

Sets it: the foot that leads in the step it is in, its right or its left.

| Given | Written as | What it is |
| --- | --- | --- |
| `leading_foot` | one of "left", "right" | The foot that leads in the step it is in, its right or its left. |

#### `self:is_locked()`

Whether its timeline is in a part that shots do not break into.

**Gives** boolean.

#### `self:set_is_locked(is_locked)`

Sets it: whether its timeline is in a part that shots do not break into.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_locked` | boolean | Whether its timeline is in a part that shots do not break into. |

#### `self:is_sitting()`

Whether it is in one of its poses of sitting or standing up, in which it takes shots another way.

**Gives** boolean.

#### `self:set_is_sitting(is_sitting)`

Sets it: whether it is in one of its poses of sitting or standing up, in which it takes shots another way.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_sitting` | boolean | Whether it is in one of its poses of sitting or standing up, in which it takes shots another way. |

#### `self:has_caught()`

Whether it has caught a super missile that its timeline is not yet done with: another shot stuns it meanwhile.

**Gives** boolean.

#### `self:set_has_caught(has_caught)`

Sets it: whether it has caught a super missile that its timeline is not yet done with: another shot stuns it meanwhile.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_caught` | boolean | Whether it has caught a super missile that its timeline is not yet done with: another shot stuns it meanwhile. |

#### `self:is_stunned()`

Whether a shot has stunned it, so that it staggers when its walk next allows.

**Gives** boolean.

#### `self:set_is_stunned(is_stunned)`

Sets it: whether a shot has stunned it, so that it staggers when its walk next allows.

| Given | Written as | What it is |
| --- | --- | --- |
| `is_stunned` | boolean | Whether a shot has stunned it, so that it staggers when its walk next allows. |

#### `self:decisions()`

How many steps it has taken since it last leapt, sat or opened its chest: with enough of them a golden one jumps back wherever Samus is.

**Gives** whole number.

#### `self:set_decisions(decisions)`

Sets it: how many steps it has taken since it last leapt, sat or opened its chest: with enough of them a golden one jumps back wherever Samus is.

| Given | Written as | What it is |
| --- | --- | --- |
| `decisions` | whole number | How many steps it has taken since it last leapt, sat or opened its chest: with enough of them a golden one jumps back wherever Samus is. |

#### `self:take_look(look)`

Gives its body a look.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look's name, which stands in its pictures' names from its next picture on. |

#### `self:shown_at_rest(content)`

What it shows sitting, as a picture of its room shows it: the first picture its start shows, or where that shows none (Bomb Torizo's, whose statue is seen only once its hand begins to crumble), the first its awakening shows, in its first look, facing left as it starts.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `self:watch_samus(samus)`

What it keeps of what Samus does, each update before its stage; nothing, but for the golden one.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus. |

#### `self:enter_stage(stage)`

Enters the stage a timeline names: one of those any Torizo has. Each kind answers its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | text | The stage's name, as the timeline's cue has it. |

#### `self:on_own_cue(cue)`

Called for a cue that is not one both Torizos share.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `self:branch(which, samus)`

Takes one of the ways out of its walk that a timeline offers, if Samus is where that way calls for.

| Given | Written as | What it is |
| --- | --- | --- |
| `which` | text | The way out: "jump_back", "sit" or "leap". |
| `samus` | player | The player, asked where they are and what they are doing. |

#### `self:jumps_back(distance)`

Whether it jumps back now, Samus being `distance` from it across.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far across she is from it, in pixels. |

**Gives** boolean: true where it does.

#### `self:walk_on_from_landing(golden)`

Walks on from a landing its own way, whole; nothing, but for the golden one.

| Given | Written as | What it is |
| --- | --- | --- |
| `golden` | text | The timeline a golden one walks on by. |

#### `self:begin_death()`

Starts its death: it blows apart where it stands.

#### `self:finish_death()`

Ends its death: it scatters what it drops and is gone.

#### `self:glowing_bellies()`

The colours its belly's glow changes as each colouring a fade runs toward shows them, by the colouring's name.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:belly_glow_steps()`

The steps of its belly's glow, each with how many updates it shows for.

**Gives** table, a list of table of `updates`, `colours`.

#### `self:belly_glow_loops_to()`

The number of the step its belly's glow goes on from after its last.

**Gives** whole number.

#### `self:set_belly_glow_loops_to(belly_glow_loops_to)`

Sets it: the number of the step its belly's glow goes on from after its last.

| Given | Written as | What it is |
| --- | --- | --- |
| `belly_glow_loops_to` | whole number | The number of the step its belly's glow goes on from after its last. |

#### `self:belly_glow()`

Where its belly's glow stands, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:glow_step()`

The step of its belly's glow that shows, once it has shown one.

**Gives** whole number.

#### `self:set_glow_step(glow_step)`

Sets it: the step of its belly's glow that shows, once it has shown one.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_step` | whole number | The step of its belly's glow that shows, once it has shown one. |

#### `self:glow_step_left()`

The updates the step of its belly's glow has left to show.

**Gives** whole number.

#### `self:set_glow_step_left(glow_step_left)`

Sets it: the updates the step of its belly's glow has left to show.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_step_left` | whole number | The updates the step of its belly's glow has left to show. |

#### `self:glow_fade_from()`

The parts its fade had moved when it first stepped over the step of the glow showing, or null for none: the glow going on to its next step starts the fade's part over it afresh.

**Gives** whole number or nil.

#### `self:set_glow_fade_from(glow_fade_from?)`

Sets it: the parts its fade had moved when it first stepped over the step of the glow showing, or null for none: the glow going on to its next step starts the fade's part over it afresh.

| Given | Written as | What it is |
| --- | --- | --- |
| `glow_fade_from` | whole number; may be left out | The parts its fade had moved when it first stepped over the step of the glow showing, or null for none: the glow going on to its next step starts the fade's part over it afresh. |

#### `self:colourings()`

Its colourings by name, each a change of the colours of its pictures.

**Gives** table of something of the game's own, to keep and to give back by text.

#### `self:settled()`

The colouring last shown whole: the one it starts in, one its hurt shows, or one a fade reached.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_settled(settled)`

Sets it: the colouring last shown whole: the one it starts in, one its hurt shows, or one a fade reached.

| Given | Written as | What it is |
| --- | --- | --- |
| `settled` | something of the game's own, to keep and to give back | The colouring last shown whole: the one it starts in, one its hurt shows, or one a fade reached. |

#### `self:fade_goal()`

The colouring its fade runs toward, by name: the one it starts in until a timeline names another, so a fade before then runs toward the colours shown.

**Gives** text.

#### `self:set_fade_goal(fade_goal)`

Sets it: the colouring its fade runs toward, by name: the one it starts in until a timeline names another, so a fade before then runs toward the colours shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_goal` | text | The colouring its fade runs toward, by name: the one it starts in until a timeline names another, so a fade before then runs toward the colours shown. |

#### `self:fade_moved()`

How many parts of the way its fade has moved from settled; null while none runs.

**Gives** whole number or nil.

#### `self:set_fade_moved(fade_moved?)`

Sets it: how many parts of the way its fade has moved from settled; null while none runs.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_moved` | whole number; may be left out | How many parts of the way its fade has moved from settled; null while none runs. |

#### `self:colours_to_show()`

Whether its colours have changed since they were last shown.

**Gives** boolean.

#### `self:set_colours_to_show(colours_to_show)`

Sets it: whether its colours have changed since they were last shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `colours_to_show` | boolean | Whether its colours have changed since they were last shown. |

#### `self:fade_count()`

The session's count of steps the gradual fades share, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_fade_count(fade_count)`

Sets it: the session's count of steps the gradual fades share, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_count` | something of the game's own, to keep and to give back | The session's count of steps the gradual fades share, handed as this is made. |

#### `self:eggs()`

The eggs it has laid, those gone left in until it next looks whether any are left.

**Gives** table, a list of shot.

#### `self:stage()`

What it does of itself each update, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:motion()`

How its body moves while it fights, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:breakage()`

How much of it has blown up.

**Gives** one of "whole", "gut_blown_up", "gut_and_face_blown_up".

#### `self:set_breakage(breakage)`

Sets it: how much of it has blown up.

| Given | Written as | What it is |
| --- | --- | --- |
| `breakage` | one of "whole", "gut_blown_up", "gut_and_face_blown_up" | How much of it has blown up. |

#### `self:turning()`

Whether it is turning about, facing out of the screen, until its next step.

**Gives** boolean.

#### `self:set_turning(turning)`

Sets it: whether it is turning about, facing out of the screen, until its next step.

| Given | Written as | What it is |
| --- | --- | --- |
| `turning` | boolean | Whether it is turning about, facing out of the screen, until its next step. |

#### `self:dying()`

Whether its health is gone and it blows apart.

**Gives** boolean.

#### `self:set_dying(dying)`

Sets it: whether its health is gone and it blows apart.

| Given | Written as | What it is |
| --- | --- | --- |
| `dying` | boolean | Whether its health is gone and it blows apart. |

#### `self:look_field()`

The look its body has, put into its pictures' names.

**Gives** text.

#### `self:set_look_field(look_field)`

Sets it: the look its body has, put into its pictures' names.

| Given | Written as | What it is |
| --- | --- | --- |
| `look_field` | text | The look its body has, put into its pictures' names. |

#### `self:left_off_at()`

Where its timeline was as its gut blew up, for it to go on from.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_left_off_at(left_off_at)`

Sets it: where its timeline was as its gut blew up, for it to go on from.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_off_at` | something of the game's own, to keep and to give back | Where its timeline was as its gut blew up, for it to go on from. |

#### `self:shown()`

The last picture its timeline gave, which it goes on showing through steps with none; it may hold "{look}".

**Gives** text.

#### `self:set_shown(shown)`

Sets it: the last picture its timeline gave, which it goes on showing through steps with none; it may hold "{look}".

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | text | The last picture its timeline gave, which it goes on showing through steps with none; it may hold "{look}". |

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

#### `self:fight_body()`

The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it.

**Gives** left: whole number or nil, top: whole number or nil, width: whole number or nil, height: whole number or nil.

#### `self:set_fight_body(left?, top?, width?, height?)`

Sets it: the body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number; may be left out | The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it. |
| `top` | whole number; may be left out | The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it. |
| `width` | whole number; may be left out | The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it. |
| `height` | whole number; may be left out | The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it. |

#### `self:resting_fall()`

Whether its speed down is only its pressing on the ground at rest, so that meeting the ground is no landing.

**Gives** boolean.

#### `self:set_resting_fall(resting_fall)`

Sets it: whether its speed down is only its pressing on the ground at rest, so that meeting the ground is no landing.

| Given | Written as | What it is |
| --- | --- | --- |
| `resting_fall` | boolean | Whether its speed down is only its pressing on the ground at rest, so that meeting the ground is no landing. |

#### `self:ground_reach()`

How far down it feels for the ground as it walks, in pixels: one more than its stride, and as far as it ever feels from a leap until its next step, the speed of the leap being what the old game measures it by. Standing, it is its values' reach for that, from when they are read.

**Gives** whole number.

#### `self:set_ground_reach(ground_reach)`

Sets it: how far down it feels for the ground as it walks, in pixels: one more than its stride, and as far as it ever feels from a leap until its next step, the speed of the leap being what the old game measures it by. Standing, it is its values' reach for that, from when they are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `ground_reach` | whole number | How far down it feels for the ground as it walks, in pixels: one more than its stride, and as far as it ever feels from a leap until its next step, the speed of the leap being what the old game measures it by. Standing, it is its values' reach for that, from when they are read. |

#### `self:turn_toward_samus()`

The updates left before it turns about after a Samus who has got behind it; null while it is not to.

**Gives** whole number of updates left or nil.

#### `self:set_turn_toward_samus(turn_toward_samus?)`

Sets it: the updates left before it turns about after a Samus who has got behind it; null while it is not to.

| Given | Written as | What it is |
| --- | --- | --- |
| `turn_toward_samus` | whole number of updates left; may be left out | The updates left before it turns about after a Samus who has got behind it; null while it is not to. |

#### `self:jump_gravity()`

The speed down it gains each update of the leap it is in.

**Gives** number.

#### `self:set_jump_gravity(jump_gravity)`

Sets it: the speed down it gains each update of the leap it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `jump_gravity` | number | The speed down it gains each update of the leap it is in. |

#### `self:landing()`

The name of the timeline its leap lands with, as its timeline last said.

**Gives** text.

#### `self:set_landing(landing)`

Sets it: the name of the timeline its leap lands with, as its timeline last said.

| Given | Written as | What it is |
| --- | --- | --- |
| `landing` | text | The name of the timeline its leap lands with, as its timeline last said. |

### torizo: what your code may give

#### `step_belly_glow(self)`

Moves its belly's glow on, as the update begins and before anything of its own: once lit, its first step shows, and each step after when the one before has had its updates, round and round; on the first update it has no health it ends, and the step it was on stays shown.

#### `show_glow_step(self, step)`

Shows step `step` of its belly's glow for that step's updates; a fade running goes on over it afresh.

| Given | Written as | What it is |
| --- | --- | --- |
| `step` | whole number | The step's number in belly glow steps. |

#### `show_colouring(self, colouring)`

Shows `colouring` at once: a fade running goes on from it on its next step, and its belly's glow shows over it unless it is the white of its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `colouring` | something of the game's own, to keep and to give back | The change of its pictures' colours. |

#### `fade_toward(self, colouring)`

Names the colouring its fade runs toward; unless one has moved already, the fade starts from the colours shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `colouring` | text | The colouring's name in its data. |

#### `step_fade(self)`

Takes a step of its fade by the count every gradual fade shares, which his waking leaves at one. The step the count completes a fade on leaves it in the colouring faded toward, or in a colouring its hurt showed since its last step; on any other, its first step shows the colours it starts from and each one after moves a part more.

#### `show_own_colours(self)`

Shows its colours on its visual, once they have changed and it shows a picture to change them on.

#### `colours_on(self, visual)`

The colours it shows on `visual` now: its colouring, or its fade's part of the way from it to the colouring faded toward; and over that, but for the white of its flash, its belly's glow, which a moving fade takes toward the glowing colours of the colouring faded toward, from the step of the glow showing, by the parts the fade has moved since it first stepped over that step.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | What draws it, by whose picture the changes are worked out. |

**Gives** table, a list of something of the game's own, to keep and to give back: the colours, each with what it is shown as.

#### `colouring_between_flashes(self)`

The colouring it shows between the white of its hurt flash.

**Gives** something of the game's own, to keep and to give back: the change of colours.

#### `colouring(self, name)`

The colouring of a name from its data.

| Given | Written as | What it is |
| --- | --- | --- |
| `name` | text | The name; one its data does not have throws. |

**Gives** something of the game's own, to keep and to give back: the change of colours.

#### `faces_right(self)`

Whether it faces right.

**Gives** boolean.

#### `ahead(self, facing_right_x, facing_right_y)`

A place given for when it faces right, turned to the way it faces.

| Given | Written as | What it is |
| --- | --- | --- |
| `facing_right_x` | number | How far the place lies from it when it faces right. Across. |
| `facing_right_y` | number | How far the place lies from it when it faces right. Down. |

**Gives** x: number, y: number: the place, for the way it faces.

#### `faces_samus(self)`

Whether it faces Samus; one facing left faces her when she is level with it too.

**Gives** boolean: true while it does.

#### `faces_away_from_samus(self)`

Whether Samus is behind it; behind one facing right is anywhere left of it, behind one facing left anywhere not left of it.

**Gives** boolean: true while she is behind it.

#### `turn_about(self)`

The timeline that turns it about, for the kind of Torizo it is now.

**Gives** text: the timeline's name.

#### `turning_kind(self)`

What begins the names of the timelines a whole one of its kind turns about by.

**Gives** text.

#### `side(self)`

The way it faces, as its timelines name it.

**Gives** text.

#### `side_named(self, side)`

The way a cue names.

| Given | Written as | What it is |
| --- | --- | --- |
| `side` | text | "left" or "right"; anything else throws. |

**Gives** one of "left", "right": the way.

#### `takes_another_way(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, bomb, shot)`

What a hit it does not take as any enemy does comes to, as its kind takes shots and bombs.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `bomb` | boolean | Whether it is a bomb's. |
| `shot` | boolean | Whether it is a shot's: a beam's, a missile's or a super missile's. |

**Gives** one of "ignored", "absorbed", "dud", "hurt", "destroyed", "turned_back", "touched" or nil: what the hit comes to; null for one it takes as any enemy does.

#### `is_projectile_hit(self, hit_damage, hit_kinds, hit_from_x, hit_from_y)`

Whether a hit is a shot's: a beam's, a missile's or a super missile's.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |

**Gives** boolean: true for a shot's hit.

#### `set_box(self, box_left?, box_top?, box_width?, box_height?, sitting)`

Gives it the part of it that can be touched and shot, which changes with its pose; none for a pose that has none. Its sitting and standing-up poses take shots another way from the rest.

| Given | Written as | What it is |
| --- | --- | --- |
| `box_left` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `box_top` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `box_width` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `box_height` | whole number; may be left out | The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none. |
| `sitting` | boolean | Whether the pose is one of its sitting or standing-up ones. |

#### `move_body(self)`

Moves its body as what it is doing says.

#### `apply_gravity(self)`

Lets it fall, faster and faster; landing from a real fall shakes the room.

#### `set_fall(self, speed)`

Sets its speed down; any speed but the one it rests at means it is really falling.

| Given | Written as | What it is |
| --- | --- | --- |
| `speed` | number | Its speed down from now; up, where less than nothing. |

#### `fall_at_rest(self)`

Leaves it pressing down on the ground at rest.

#### `leap(self, across, down, timeline)`

Has it leave the ground, feeling as far for the ground as it ever does until its next step.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | number | Its speed across. |
| `down` | number | Its speed down as it leaves; up, being less than nothing. |
| `timeline` | text | The timeline it leaps by. |

#### `maybe_drool(self)`

Now and then, when its health is low, a drop falls from it.

#### `drool(self)`

Lets a drop fall from about its middle; with no place free in the room none falls, and no number is drawn for it.

#### `spew_drool(self)`

Throws a gob out of its broken gut; with no place free in the room none is thrown, and no number is drawn for it.

#### `spew_orb(self, shot, from_x, from_y, across, up)`

Spews something ahead of it, up and forward, with chance nudging its speed each way, and returns it. With no place free in the room nothing is spewed and no number is drawn for it, and this returns null.

| Given | Written as | What it is |
| --- | --- | --- |
| `shot` | text | The shot's name in its data: "orb" or "egg". |
| `from_x` | number | Where it leaves the Torizo, from its place, as when it faces right. Across. |
| `from_y` | number | Where it leaves the Torizo, from its place, as when it faces right. Down. |
| `across` | number | Its speed the way the Torizo faces, before chance's nudge of up to half a pixel. |
| `up` | number | Its speed up, before the same. |

**Gives** shot or nil: the shot; none where the room had no place for it.

#### `stand_idle(self)`

Has it do nothing of itself, its timeline alone moving it.

#### `hand(self)`

The hand that holds its item (i crumbling hand): it sits until the hand has crumbled away, and takes the look the hand asks of it as the hand goes. Empty for one that waits on none.

**Gives** something of the game's own, to keep and to give back.

#### `awakening_music(self)`

The music as it wakes, by name.

**Gives** text.

#### `wake_corner(self)`

The golden one wakes when Samus is right of here and below it, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `floor_y(self)`

How far down the room the golden one comes to rest, in pixels.

**Gives** whole number.

#### `eye_beam_flames(self)`

Whether the flames its eye beams leave on the floor are let burn at the moment.

**Gives** boolean.

#### `leading_foot(self)`

The foot that leads in the step it is in, its right or its left.

**Gives** one of "left", "right".

#### `is_locked(self)`

Whether its timeline is in a part that shots do not break into.

**Gives** boolean.

#### `is_sitting(self)`

Whether it is in one of its poses of sitting or standing up, in which it takes shots another way.

**Gives** boolean.

#### `has_caught(self)`

Whether it has caught a super missile that its timeline is not yet done with: another shot stuns it meanwhile.

**Gives** boolean.

#### `is_stunned(self)`

Whether a shot has stunned it, so that it staggers when its walk next allows.

**Gives** boolean.

#### `decisions(self)`

How many steps it has taken since it last leapt, sat or opened its chest: with enough of them a golden one jumps back wherever Samus is.

**Gives** whole number.

#### `take_look(self, look)`

Gives its body a look.

| Given | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look's name, which stands in its pictures' names from its next picture on. |

#### `shown_at_rest(self, content)`

What it shows sitting, as a picture of its room shows it: the first picture its start shows, or where that shows none (Bomb Torizo's, whose statue is seen only once its hand begins to crumble), the first its awakening shows, in its first look, facing left as it starts.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the picture.

#### `watch_samus(self, samus)`

What it keeps of what Samus does, each update before its stage; nothing, but for the golden one.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | Samus. |

#### `enter_stage(self, stage)`

Enters the stage a timeline names: one of those any Torizo has. Each kind answers its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `stage` | text | The stage's name, as the timeline's cue has it. |

#### `on_own_cue(self, cue)`

Called for a cue that is not one both Torizos share.

| Given | Written as | What it is |
| --- | --- | --- |
| `cue` | something of the game's own, to keep and to give back | The cue, its name and what follows it. |

#### `branch(self, which, samus)`

Takes one of the ways out of its walk that a timeline offers, if Samus is where that way calls for.

| Given | Written as | What it is |
| --- | --- | --- |
| `which` | text | The way out: "jump_back", "sit" or "leap". |
| `samus` | player | The player, asked where they are and what they are doing. |

#### `jumps_back(self, distance)`

Whether it jumps back now, Samus being `distance` from it across.

| Given | Written as | What it is |
| --- | --- | --- |
| `distance` | whole number | How far across she is from it, in pixels. |

**Gives** boolean: true where it does.

#### `walk_on_from_landing(self, golden)`

Walks on from a landing its own way, whole; nothing, but for the golden one.

| Given | Written as | What it is |
| --- | --- | --- |
| `golden` | text | The timeline a golden one walks on by. |

#### `begin_death(self)`

Starts its death: it blows apart where it stands.

#### `finish_death(self)`

Ends its death: it scatters what it drops and is gone.
