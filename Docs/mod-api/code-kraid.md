# What the game offers mods' code: kraid

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## kraid

Kraid. It rises out of the floor in a hail of rocks, and at first shows only its upper half: it thinks, roars and spits rocks, lunges forward and backs off, and swings its arm. Shots at its body do nothing but make its eye glow and its mouth open; only what goes into the open mouth hurts. With an eighth of its health gone it rises to its full height through the ceiling, and from then on walks to and fro, fires the spikes from its belly, which can be ridden, and flicks its nails across the room. Dead, it sinks back into the floor, the platforms crumbling after it.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### kraid: what you can call

#### `self:arm_position()`

Where its arm is.

**Gives** x: number, y: number.

#### `self:arm_takes_shots()`

Whether the pieces of its arm stop shots at the moment.

**Gives** boolean.

#### `self:is_arm_shield(part)`

Whether a part is one of the pieces of its arm that shots meet.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for a piece of its arm.

#### `self:arm_poses()`

Its arm's poses.

**Gives** something of the game's own, to keep and to give back.

#### `self:fade_count()`

The count every gradual fade shares, by which his backdrop's fades are over.

**Gives** something of the game's own, to keep and to give back.

#### `self:step_backdrop_fade(fade)`

Takes one step of a fade of its room's backdrop by the count every fade shares, showing the room's colours as far as the fade's own steps have taken it: its first step shows the room unmoved. Once the count has passed the fade's last step the fade is done and the room keeps the colours it ends on, however few steps it took, as a door's fade sharing the count makes it. Returns whether it is done. A step of one of its own four fades is shown by what it tells of its room (told of room), told the fade and the step's number; a fade that is none of those, which only a mod can give it, it shows on the room itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The room's colours at each step of the fade, the last those it ends on. |

**Gives** boolean: true once the fade is over.

#### `self:ejection_limit_y()`

How high Samus can be pushed up out of its body: no higher than this, in the room's pixels. It is its values' for it sunk from when they are read, and theirs for it grown once it has risen.

**Gives** whole number.

#### `self:set_ejection_limit_y(ejection_limit_y)`

Sets it: how high Samus can be pushed up out of its body: no higher than this, in the room's pixels. It is its values' for it sunk from when they are read, and theirs for it grown once it has risen.

| Given | Written as | What it is |
| --- | --- | --- |
| `ejection_limit_y` | whole number | How high Samus can be pushed up out of its body: no higher than this, in the room's pixels. It is its values' for it sunk from when they are read, and theirs for it grown once it has risen. |

#### `self:left_edge_at(y)`

The left edge of its body, in the room's pixels, at a height in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `y` | whole number | The height, in the room's pixels. |

**Gives** whole number: how far across the room the edge is, in pixels.

#### `self:push_samus_out(samus)`

Pushes Samus out of its body, up and to the left, and hurts her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, left alone while no part of her is past its left edge at her height. |

#### `self:glow_eyes()`

Its eye's glow: its head plays on and each eye's red and green brighten a step, and once every one is at its brightest its eyes begin to dim.

#### `self:dim_eyes(band)`

Dims each eye's red and green a step toward `band`'s where they differ, one at none going round to the brightest. Returns whether its eyes' red and green were already the band's.

| Given | Written as | What it is |
| --- | --- | --- |
| `band` | table, a list of something of the game's own, to keep and to give back | The colour of each eye at the health it has, which they dim to. |

**Gives** boolean: true once they are all as that band has them.

#### `self:show_own_colours()`

Shows the colours it is in on its body, head, arm and foot at once, and its parts' on the spikes and nails of its room; over its body's and head's, its eyes' colours, save as it dies. A change is worked out for a visual by the pictures it shows, so one that shows none yet is shown it once it does.

#### `self:show_part_colours_on(nail)`

Shows its parts' colours on a nail of its room made since its turn, so that it never shows its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `nail` | kraid_nail | The nail, which asks this as it first comes out. |

#### `self:show_on(visual, colours)`

Shows a change of colours on one of its visuals, in place of the one shown there before.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | The visual, which must show a picture by now. |
| `colours` | something of the game's own, to keep and to give back | The change; nothing is done where it is the one last shown there. |

#### `self:eye_swaps(shown)`

Its eyes' colours as swaps over `shown`, the colours its body's change shows on a visual: every colour that change shows as one its eyes are pictured in, and that colour itself where the change leaves it, is shown as that eye is now.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | table, a list of something of the game's own, to keep and to give back | The colours its body's change shows in place of others on the visual. |

**Gives** table, a list of something of the game's own, to keep and to give back: the swaps, one for each colour of its eyes.

#### `self:eyes_shown()`

The colour each of its eyes is pictured in and the one it shows now, for the glow of its eyes (kraid eye glow, #3999); none as it dies, when its eyes take its body's colours. Presentation alone.

**Gives** table, a list of table of `pictured_red`, `pictured_green`, `pictured_blue`, `pictured_alpha`, `now_red`, `now_green`, `now_blue`, `now_alpha`.

#### `self:colour_of(eye)`

A colour of its eyes as it is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye` | something of the game's own, to keep and to give back | The colour, by the steps of its channels. |

**Gives** red: number, 0 to 1, green: number, 0 to 1, blue: number, 0 to 1, alpha: number, 0 to 1: the colour, as a picture has one.

#### `self:read_eyes(given, name)`

The colours of his eyes `given` under `name`; at least one.

| Given | Written as | What it is |
| --- | --- | --- |
| `given` | table, a list of text | The colours as its data writes them, one for each eye. |
| `name` | text | The name they have in its data, for the error where there are none. |

**Gives** table, a list of something of the game's own, to keep and to give back: the colours, in the order given.

#### `self:read_eye(text)`

The colour of an eye `text` names, by the steps of a channel of colour.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | Six hexadecimal digits, red, green and blue, each of which must be one of the channel's steps. |

**Gives** something of the game's own, to keep and to give back: the colour, by its steps.

#### `self:band_shade()`

The colours of its body and head and of its parts as hurt as it is, and the colours of its eyes there.

**Gives** body: something of the game's own, to keep and to give back, parts: something of the game's own, to keep and to give back, eyes: table, a list of something of the game's own, to keep and to give back: the change of its body's colours, that of its parts', and its eyes' colours.

#### `self:step_colours()`

Moves the flash of a hit in the mouth on, and shows its hurt colours while the flash says so and the colours of its band as hurt as it is otherwise. Each time the flash shows other colours its eyes take that set's colours at once, as they do on every update once its health is gone.

#### `self:step_death()`

Its death: a last cry in the dark, and then it sinks, the platforms crumbling after it.

#### `self:step_sunk()`

Once it has sunk the room comes back out of the dark, and it is gone.

#### `self:is_foot_shield(part)`

Whether a part is one of the pieces of its foot, which stop shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for a piece of its foot.

#### `self:place_before_stride()`

Where it stood before its foot moved it on this update: what its arm and its spikes go by, as the cartridge's take their turns before its foot's, which moves it.

**Gives** x: number, y: number.

#### `self:set_place_before_stride(x, y)`

Sets it: where it stood before its foot moved it on this update: what its arm and its spikes go by, as the cartridge's take their turns before its foot's, which moves it.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where it stood before its foot moved it on this update: what its arm and its spikes go by, as the cartridge's take their turns before its foot's, which moves it. Across. |
| `y` | number | Where it stood before its foot moved it on this update: what its arm and its spikes go by, as the cartridge's take their turns before its foot's, which moves it. Down. |

#### `self:step_foot()`

What its legs are doing: lunging and backing off at first, and walking to and fro once it has grown.

#### `self:walk_to(target, think_updates, from)`

Sets it walking toward a place, to think for a while once it is there.

| Given | Written as | What it is |
| --- | --- | --- |
| `target` | whole number | How far across the room it walks to, in pixels. |
| `think_updates` | whole number | How many updates it stands there before its next walk. |
| `from` | whole number | How far across the room it stands, in pixels, which says which way it walks. |

#### `self:choose_walk(from)`

Picks where it walks next from where it stands, by chance and by the weights its data gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | How far across the room it stands, in pixels; where its data gives no walks from there, those from the place its values name are taken. |

**Gives** something of the game's own, to keep and to give back: the walk: where to, and how it goes there.

#### `self:foot_poses()`

Its foot's poses.

**Gives** something of the game's own, to keep and to give back.

#### `self:step_growth()`

Its rising to its full height through the ceiling.

#### `self:try_begin_growth()`

With an eighth of its health gone it stops what it is doing and rises to its full height.

**Gives** boolean: true where it began to rise.

#### `self:drop_ceiling_rock(x)`

Lets a rock fall from the ceiling.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across the room it falls, in pixels. |

#### `self:mark_mouth_hit()`

A hit in the mouth, harmful or not, sets its colours flashing and marks an opening yet to come.

#### `self:step_fight()`

Its fight: thinking, then its mouth opening, by itself to spit rocks or after its eye has glowed.

#### `self:begin_first_thinking()`

Begins a spell of thinking, and sets its spikes back at their heights.

#### `self:thinking_updates()`

How long it thinks: a chance number of steps from one to seven, or two when chance gives none.

**Gives** whole number: how many updates it thinks for.

#### `self:close_mouth()`

Closes its mouth. If it has openings yet to come and was hit in the mouth, its eye soon glows again.

#### `self:show_mouth(mouth, updates)`

Sets how far its mouth is open: where it can be hurt, and where its head and body turn shots away, go with it. Wide open, it stays so for `updates` updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `mouth` | text | How far it is open: "closed", "opening", "wider" or "open". |
| `updates` | whole number | How long it stays wide open; nothing is made of it for the other three. |

#### `self:step_head()`

Moves its head's timeline on by one update.

#### `self:wait_before_rising(updates)`

Has it wait `updates` updates before it rises, in place of its own wait: the demonstration that plays in its room shortens it.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates it waits from now. |

#### `self:step_rise(samus)`

Its rising out of the floor: Samus is kept to the first screen while rocks fly and it comes up, but not in a randomizer game, where she may come in by the door of the second and is let go back out by it, as Map Rando has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, kept to the first screen. |

#### `self:throw_rising_rock()`

Throws a rock up out of the floor near it.

#### `self:told_when_grown()`

The things told when it grows to its full height, so that the view may follow it up.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_grown(told_when_grown)`

Sets it: the things told when it grows to its full height, so that the view may follow it up.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_grown` | something of the game's own, to keep and to give back | The things told when it grows to its full height, so that the view may follow it up. |

#### `self:grown_message()`

What they are told.

**Gives** text.

#### `self:set_grown_message(grown_message)`

Sets it: what they are told.

| Given | Written as | What it is |
| --- | --- | --- |
| `grown_message` | text | What they are told. |

#### `self:told_when_sunk()`

What keeps Samus in the view for it. It is told "set_up" as its room is set up, where it is not sunk already: its fight keeps her where a boss's does. It is told "sunk" once it has sunk out of sight, dead: the room is given back its own place for her.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_when_sunk(told_when_sunk)`

Sets it: what keeps Samus in the view for it. It is told "set_up" as its room is set up, where it is not sunk already: its fight keeps her where a boss's does. It is told "sunk" once it has sunk out of sight, dead: the room is given back its own place for her.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_when_sunk` | something of the game's own, to keep and to give back | What keeps Samus in the view for it. It is told "set_up" as its room is set up, where it is not sunk already: its fight keeps her where a boss's does. It is told "sunk" once it has sunk out of sight, dead: the room is given back its own place for her. |

#### `self:told_of_room()`

What changes its room for it. It is told "dying" on the update of the shot that kills it: the spikes of the floor start to crumble. It is told "ceiling_rock_" and a rock's number, counted from none in the order they break, as that rock breaks its piece of the ceiling: the piece crumbles, and the filled pieces that break with it. It is told "sink_crumble_" and a number, counted from none in the order its data lists them, as it sinks to the height of that piece of the platforms: the piece crumbles. It is told "backdrop_", the name of a fade of its room's backdrop ("growing", "dying", "dying_before_grown", "sunk"), "_" and a step's number, counted from none, as that fade takes each step: the room is shown in that step's colours.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_room(told_of_room)`

Sets it: what changes its room for it. It is told "dying" on the update of the shot that kills it: the spikes of the floor start to crumble. It is told "ceiling_rock_" and a rock's number, counted from none in the order they break, as that rock breaks its piece of the ceiling: the piece crumbles, and the filled pieces that break with it. It is told "sink_crumble_" and a number, counted from none in the order its data lists them, as it sinks to the height of that piece of the platforms: the piece crumbles. It is told "backdrop_", the name of a fade of its room's backdrop ("growing", "dying", "dying_before_grown", "sunk"), "_" and a step's number, counted from none, as that fade takes each step: the room is shown in that step's colours.

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_room` | something of the game's own, to keep and to give back | What changes its room for it. It is told "dying" on the update of the shot that kills it: the spikes of the floor start to crumble. It is told "ceiling_rock_" and a rock's number, counted from none in the order they break, as that rock breaks its piece of the ceiling: the piece crumbles, and the filled pieces that break with it. It is told "sink_crumble_" and a number, counted from none in the order its data lists them, as it sinks to the height of that piece of the platforms: the piece crumbles. It is told "backdrop_", the name of a fade of its room's backdrop ("growing", "dying", "dying_before_grown", "sunk"), "_" and a step's number, counted from none, as that fade takes each step: the room is shown in that step's colours. |

#### `self:rise_start()`

Where it waits under the floor, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `self:set_rise_start(x, y)`

Sets it: where it waits under the floor, in the room's pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | Where it waits under the floor, in the room's pixels. Across. |
| `y` | whole number | Where it waits under the floor, in the room's pixels. Down. |

#### `self:risen_y()`

How far down the room it has risen to at first.

**Gives** whole number.

#### `self:set_risen_y(risen_y)`

Sets it: how far down the room it has risen to at first.

| Given | Written as | What it is |
| --- | --- | --- |
| `risen_y` | whole number | How far down the room it has risen to at first. |

#### `self:grown_y()`

How far down the room it stands at its full height.

**Gives** whole number.

#### `self:set_grown_y(grown_y)`

Sets it: how far down the room it stands at its full height.

| Given | Written as | What it is |
| --- | --- | --- |
| `grown_y` | whole number | How far down the room it stands at its full height. |

#### `self:sunk_y()`

How far down the room it has sunk away.

**Gives** whole number.

#### `self:set_sunk_y(sunk_y)`

Sets it: how far down the room it has sunk away.

| Given | Written as | What it is |
| --- | --- | --- |
| `sunk_y` | whole number | How far down the room it has sunk away. |

#### `self:sunk()`

Whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having those colours already; but a door's fade in, sharing the count, lasts the longer for it.

**Gives** boolean.

#### `self:set_sunk(sunk)`

Sets it: whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having those colours already; but a door's fade in, sharing the count, lasts the longer for it.

| Given | Written as | What it is |
| --- | --- | --- |
| `sunk` | boolean | Whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having those colours already; but a door's fade in, sharing the count, lasts the longer for it. |

#### `self:lunge_reach_x()`

How far across the room its lunge carries it.

**Gives** whole number.

#### `self:set_lunge_reach_x(lunge_reach_x)`

Sets it: how far across the room its lunge carries it.

| Given | Written as | What it is |
| --- | --- | --- |
| `lunge_reach_x` | whole number | How far across the room its lunge carries it. |

#### `self:second_phase_start_x()`

How far across the room it starts its second walk from.

**Gives** whole number.

#### `self:set_second_phase_start_x(second_phase_start_x)`

Sets it: how far across the room it starts its second walk from.

| Given | Written as | What it is |
| --- | --- | --- |
| `second_phase_start_x` | whole number | How far across the room it starts its second walk from. |

#### `self:has_grown()`

Whether it stands at its full height and its spikes and nails are in play.

**Gives** boolean.

#### `self:set_has_grown(has_grown)`

Sets it: whether it stands at its full height and its spikes and nails are in play.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_grown` | boolean | Whether it stands at its full height and its spikes and nails are in play. |

#### `self:is_finished()`

Whether it is dying or gone: its spikes and nails go with it.

**Gives** boolean.

#### `self:lints_placed()`

The count that moves on each time its spikes are set back at their heights; they follow it.

**Gives** whole number.

#### `self:set_lints_placed(lints_placed)`

Sets it: the count that moves on each time its spikes are set back at their heights; they follow it.

| Given | Written as | What it is |
| --- | --- | --- |
| `lints_placed` | whole number | The count that moves on each time its spikes are set back at their heights; they follow it. |

#### `self:has_begun_growing()`

Whether it has begun to rise to its full height: its spikes are out of sight from then until each next comes out.

**Gives** boolean.

#### `self:set_has_begun_growing(has_begun_growing)`

Sets it: whether it has begun to rise to its full height: its spikes are out of sight from then until each next comes out.

| Given | Written as | What it is |
| --- | --- | --- |
| `has_begun_growing` | boolean | Whether it has begun to rise to its full height: its spikes are out of sight from then until each next comes out. |

#### `self:shown_at_rest(content)`

What it shows, as a picture of its room shows it: not as the room is entered, when it waits hidden under the floor, but as it fights once it has risen: its body, its head, its arm and its foot, each at the first picture of what it plays as it rises, where it stands risen. Sunk, as a room where it has been beaten has it, it shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: its body and its parts, its body beneath them.

#### `self:step_limbs()`

Its arm and its foot, after the step of every stage but its last: the arm's pictures first, as the cartridge's arm takes its turn before its foot's, whose turn may set the arm a timeline that it then first steps on the next update.

#### `self:take_arm_pose(pose)`

Puts the pieces of its arm where a pose of it has them, from where it stood before its stride, and keeps those that meet shots off while its arm lets shots through.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | The pose's name. |

#### `self:show_shields()`

Switches off the pieces of its arm that shots meet while its arm lets them through, and the pieces of its foot once it is dying.

#### `self:set_x(x)`

Moves it to a place across the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across, in whole pixels; no part of a pixel is kept. |

#### `self:set_part_depth(part, depth)`

Sets the depth in the room one of its visuals is drawn at, its body ("Visual") or a part, whatever depth it has as a whole: each takes its own as the fight goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The name of the visual. |
| `depth` | whole number | The depth, one of room depth's. |

#### `self:step_own_part(part)`

Moves one of its parts' timelines on, acts on its cues, and shows it. An arm its own cue has slowed shows its slow swing from its next step, and none of the cues left of the step it was on come.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |

#### `self:arm_poses_field()`

Where its arm's pieces are for each of its arm's pictures; null until its values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_arm_poses_field(arm_poses_field?)`

Sets it: where its arm's pieces are for each of its arm's pictures; null until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `arm_poses_field` | something of the game's own, to keep and to give back; may be left out | Where its arm's pieces are for each of its arm's pictures; null until its values are read. |

#### `self:swing()`

How the swing of its arm stands.

**Gives** one of "away", "before_pause", "past_pause".

#### `self:set_swing(swing)`

Sets it: how the swing of its arm stands.

| Given | Written as | What it is |
| --- | --- | --- |
| `swing` | one of "away", "before_pause", "past_pause" | How the swing of its arm stands. |

#### `self:arm_harmless()`

Whether its arm neither hurts nor stops shots, as while it grows.

**Gives** boolean.

#### `self:set_arm_harmless(arm_harmless)`

Sets it: whether its arm neither hurts nor stops shots, as while it grows.

| Given | Written as | What it is |
| --- | --- | --- |
| `arm_harmless` | boolean | Whether its arm neither hurts nor stops shots, as while it grows. |

#### `self:arm_lag()`

How far its arm stands from where it is now: back where it stood before its foot's stride on this update (place before stride).

**Gives** x: whole number, y: whole number.

#### `self:set_arm_lag(x, y)`

Sets it: how far its arm stands from where it is now: back where it stood before its foot's stride on this update (place before stride).

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far its arm stands from where it is now: back where it stood before its foot's stride on this update (place before stride). Across. |
| `y` | whole number | How far its arm stands from where it is now: back where it stood before its foot's stride on this update (place before stride). Down. |

#### `self:arm_slowed_now()`

Whether the cue of its arm's being acted on has slowed its swing on this step.

**Gives** boolean.

#### `self:set_arm_slowed_now(arm_slowed_now)`

Sets it: whether the cue of its arm's being acted on has slowed its swing on this step.

| Given | Written as | What it is |
| --- | --- | --- |
| `arm_slowed_now` | boolean | Whether the cue of its arm's being acted on has slowed its swing on this step. |

#### `self:growing_backdrop()`

Its room's colours at each step of its backdrop's fades: into its colours as it grows; to black as it dies, from its colours or, killed before its room has faded into them, from the room's own; and back once it has sunk.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:dying_backdrop()`

Its room's colours at each step of its backdrop's fades: into its colours as it grows; to black as it dies, from its colours or, killed before its room has faded into them, from the room's own; and back once it has sunk.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:dying_ungrown_backdrop()`

Its room's colours at each step of its backdrop's fades: into its colours as it grows; to black as it dies, from its colours or, killed before its room has faded into them, from the room's own; and back once it has sunk.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:sunk_backdrop()`

Its room's colours at each step of its backdrop's fades: into its colours as it grows; to black as it dies, from its colours or, killed before its room has faded into them, from the room's own; and back once it has sunk.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:growing_words()`

For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

**Gives** table, a list of text.

#### `self:set_growing_words(growing_words)`

Sets it: for each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `growing_words` | table, a list of text | For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room). |

#### `self:dying_words()`

For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

**Gives** table, a list of text.

#### `self:set_dying_words(dying_words)`

Sets it: for each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `dying_words` | table, a list of text | For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room). |

#### `self:dying_ungrown_words()`

For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

**Gives** table, a list of text.

#### `self:set_dying_ungrown_words(dying_ungrown_words)`

Sets it: for each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `dying_ungrown_words` | table, a list of text | For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room). |

#### `self:sunk_words()`

For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

**Gives** table, a list of text.

#### `self:set_sunk_words(sunk_words)`

Sets it: for each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room).

| Given | Written as | What it is |
| --- | --- | --- |
| `sunk_words` | table, a list of text | For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of the fade, by the step's number (told of room). |

#### `self:backdrop_step()`

How many steps the backdrop's fade under way has taken of its own.

**Gives** whole number.

#### `self:set_backdrop_step(backdrop_step)`

Sets it: how many steps the backdrop's fade under way has taken of its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `backdrop_step` | whole number | How many steps the backdrop's fade under way has taken of its own. |

#### `self:body_edge()`

Where its body's left edge lies from its place, in pixels: each is so for heights at or below "From" of its place that none before it takes, the lowest down the room first.

**Gives** table, a list of table of `from`, `left`.

#### `self:health_shades()`

Most health first, the colours of its body and head and of its parts at each least health, and of its eyes there.

**Gives** something of the game's own, to keep and to give back.

#### `self:hurt_body()`

The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_hurt_body(hurt_body)`

Sets it: the colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_body` | something of the game's own, to keep and to give back | The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies. |

#### `self:hurt_parts()`

The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_hurt_parts(hurt_parts)`

Sets it: the colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_parts` | something of the game's own, to keep and to give back | The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies. |

#### `self:death_colours()`

The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_death_colours(death_colours)`

Sets it: the colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_colours` | something of the game's own, to keep and to give back | The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies. |

#### `self:body_colours()`

The colours its body and head, and its parts, show while it lives.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_body_colours(body_colours)`

Sets it: the colours its body and head, and its parts, show while it lives.

| Given | Written as | What it is |
| --- | --- | --- |
| `body_colours` | something of the game's own, to keep and to give back | The colours its body and head, and its parts, show while it lives. |

#### `self:part_colours()`

The colours its body and head, and its parts, show while it lives.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_part_colours(part_colours)`

Sets it: the colours its body and head, and its parts, show while it lives.

| Given | Written as | What it is |
| --- | --- | --- |
| `part_colours` | something of the game's own, to keep and to give back | The colours its body and head, and its parts, show while it lives. |

#### `self:shown_colours()`

For each of its visuals, the colours last shown on it.

**Gives** something of the game's own, to keep and to give back.

#### `self:channel_steps()`

The values a channel of its eyes' colours goes through as they glow and dim, of 255, darkest first.

**Gives** table, a list of whole number.

#### `self:pictured_eyes()`

The colours its pictures have its eyes in, one for each eye, which its eyes' colours are shown in place of.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_pictured_eyes(pictured_eyes)`

Sets it: the colours its pictures have its eyes in, one for each eye, which its eyes' colours are shown in place of.

| Given | Written as | What it is |
| --- | --- | --- |
| `pictured_eyes` | table, a list of something of the game's own, to keep and to give back | The colours its pictures have its eyes in, one for each eye, which its eyes' colours are shown in place of. |

#### `self:hurt_eyes()`

The colour of each eye in the flash of a hit in the mouth.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_hurt_eyes(hurt_eyes)`

Sets it: the colour of each eye in the flash of a hit in the mouth.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_eyes` | table, a list of something of the game's own, to keep and to give back | The colour of each eye in the flash of a hit in the mouth. |

#### `self:eyes()`

The colour each eye shows now.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:set_eyes(eyes)`

Sets it: the colour each eye shows now.

| Given | Written as | What it is |
| --- | --- | --- |
| `eyes` | table, a list of something of the game's own, to keep and to give back | The colour each eye shows now. |

#### `self:hurt_flash()`

The steps of the flash a hit in the mouth sets off: whether each shows its hurt colours, and for how many updates.

**Gives** table, a list of table of `hurt`, `updates`.

#### `self:hurt_flash_wait()`

How many updates pass between a hit in the mouth and the first step of its flash.

**Gives** whole number.

#### `self:set_hurt_flash_wait(hurt_flash_wait)`

Sets it: how many updates pass between a hit in the mouth and the first step of its flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `hurt_flash_wait` | whole number | How many updates pass between a hit in the mouth and the first step of its flash. |

#### `self:flash_step()`

The number of the flash's step that comes next; -1 while it does not flash.

**Gives** whole number.

#### `self:set_flash_step(flash_step)`

Sets it: the number of the flash's step that comes next; -1 while it does not flash.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_step` | whole number | The number of the flash's step that comes next; -1 while it does not flash. |

#### `self:flash_left()`

How many updates are left before that step.

**Gives** whole number.

#### `self:set_flash_left(flash_left)`

Sets it: how many updates are left before that step.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_left` | whole number | How many updates are left before that step. |

#### `self:flash_shows_hurt()`

Whether the flash's step under way shows its hurt colours.

**Gives** boolean.

#### `self:set_flash_shows_hurt(flash_shows_hurt)`

Sets it: whether the flash's step under way shows its hurt colours.

| Given | Written as | What it is |
| --- | --- | --- |
| `flash_shows_hurt` | boolean | Whether the flash's step under way shows its hurt colours. |

#### `self:fade_count_field()`

The session's count of steps the gradual fades share, handed as this is made.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_fade_count_field(fade_count_field)`

Sets it: the session's count of steps the gradual fades share, handed as this is made.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade_count_field` | something of the game's own, to keep and to give back | The session's count of steps the gradual fades share, handed as this is made. |

#### `self:stage()`

The part of its fight it is in, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:rise()`

The step of its rise it is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:fight()`

What its head is doing in the fight, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:growth()`

The step of its growth it is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:death()`

The step of its death it is at, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:sinking()`

The step it is at once sunk, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:foot()`

What its legs are doing, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:wait()`

The updates left of the wait its stage is in: before and through its rise, before its eye glows, before it grows and once it has sunk.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: the updates left of the wait its stage is in: before and through its rise, before its eye glows, before it grows and once it has sunk.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | The updates left of the wait its stage is in: before and through its rise, before its eye glows, before it grows and once it has sunk. |

#### `self:left_dud()`

Whether the hit being taken did it no harm and left its own sign of that where the shot was.

**Gives** boolean.

#### `self:set_left_dud(left_dud)`

Sets it: whether the hit being taken did it no harm and left its own sign of that where the shot was.

| Given | Written as | What it is |
| --- | --- | --- |
| `left_dud` | boolean | Whether the hit being taken did it no harm and left its own sign of that where the shot was. |

#### `self:initial_health()`

The health it began its fight with, by eighths of which it grows and its arm slows.

**Gives** whole number.

#### `self:set_initial_health(initial_health)`

Sets it: the health it began its fight with, by eighths of which it grows and its arm slows.

| Given | Written as | What it is |
| --- | --- | --- |
| `initial_health` | whole number | The health it began its fight with, by eighths of which it grows and its arm slows. |

#### `self:scattered_drops()`

What it scatters when it has sunk.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_scattered_drops(scattered_drops)`

Sets it: what it scatters when it has sunk.

| Given | Written as | What it is |
| --- | --- | --- |
| `scattered_drops` | something of the game's own, to keep and to give back | What it scatters when it has sunk. |

#### `self:death_spikes()`

The crumbling of the floor's spikes as it dies; null until its values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_death_spikes(death_spikes?)`

Sets it: the crumbling of the floor's spikes as it dies; null until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `death_spikes` | something of the game's own, to keep and to give back; may be left out | The crumbling of the floor's spikes as it dies; null until its values are read. |

#### `self:sink_crumbles()`

The pieces of the platforms that crumble as it sinks, each at its height.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:sink_sound()`

How many more updates until its sinking is next heard.

**Gives** whole number.

#### `self:set_sink_sound(sink_sound)`

Sets it: how many more updates until its sinking is next heard.

| Given | Written as | What it is |
| --- | --- | --- |
| `sink_sound` | whole number | How many more updates until its sinking is next heard. |

#### `self:foot_poses_field()`

Where its foot's pieces are for each of its foot's pictures; null until its values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_foot_poses_field(foot_poses_field?)`

Sets it: where its foot's pieces are for each of its foot's pictures; null until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `foot_poses_field` | something of the game's own, to keep and to give back; may be left out | Where its foot's pieces are for each of its foot's pictures; null until its values are read. |

#### `self:foot_place()`

How far its foot is moved from its usual place, in pixels, as its timeline's last "place:" had it.

**Gives** x: whole number, y: whole number.

#### `self:set_foot_place(x, y)`

Sets it: how far its foot is moved from its usual place, in pixels, as its timeline's last "place:" had it.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far its foot is moved from its usual place, in pixels, as its timeline's last "place:" had it. Across. |
| `y` | whole number | How far its foot is moved from its usual place, in pixels, as its timeline's last "place:" had it. Down. |

#### `self:walks()`

The walks it may take next from each place it may stand, by how far across the room that is, in pixels.

**Gives** something of the game's own, to keep and to give back.

#### `self:foot_wait()`

How many more updates its legs stand before a lunge, a retreat or its first walk.

**Gives** whole number.

#### `self:set_foot_wait(foot_wait)`

Sets it: how many more updates its legs stand before a lunge, a retreat or its first walk.

| Given | Written as | What it is |
| --- | --- | --- |
| `foot_wait` | whole number | How many more updates its legs stand before a lunge, a retreat or its first walk. |

#### `self:foot_think()`

How many more updates its legs stand between walks.

**Gives** whole number.

#### `self:set_foot_think(foot_think)`

Sets it: how many more updates its legs stand between walks.

| Given | Written as | What it is |
| --- | --- | --- |
| `foot_think` | whole number | How many more updates its legs stand between walks. |

#### `self:walk_end()`

Whether its foot's timeline has come to the end of a stride, where it may stop or start another.

**Gives** boolean.

#### `self:set_walk_end(walk_end)`

Sets it: whether its foot's timeline has come to the end of a stride, where it may stop or start another.

| Given | Written as | What it is |
| --- | --- | --- |
| `walk_end` | boolean | Whether its foot's timeline has come to the end of a stride, where it may stop or start another. |

#### `self:walk_target()`

How far across the room its walk ends, in pixels.

**Gives** whole number.

#### `self:set_walk_target(walk_target)`

Sets it: how far across the room its walk ends, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `walk_target` | whole number | How far across the room its walk ends, in pixels. |

#### `self:ceiling_rocks()`

The pieces of the ceiling it breaks as it grows, in order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:next_ceiling_rock()`

The number in ceiling rocks of the piece of ceiling that breaks next.

**Gives** whole number.

#### `self:set_next_ceiling_rock(next_ceiling_rock)`

Sets it: the number in ceiling rocks of the piece of ceiling that breaks next.

| Given | Written as | What it is |
| --- | --- | --- |
| `next_ceiling_rock` | whole number | The number in ceiling rocks of the piece of ceiling that breaks next. |

#### `self:spit_speeds()`

The eight speeds across that chance picks each spat rock's from.

**Gives** table, a list of number.

#### `self:head_poses()`

Where its mouth, head and body can be hit for each way its mouth is open; null until its values are read.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_head_poses(head_poses?)`

Sets it: where its mouth, head and body can be hit for each way its mouth is open; null until its values are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_poses` | something of the game's own, to keep and to give back; may be left out | Where its mouth, head and body can be hit for each way its mouth is open; null until its values are read. |

#### `self:spit_from()`

Where the rocks it spits leave it, from its place.

**Gives** x: number, y: number.

#### `self:set_spit_from(x, y)`

Sets it: where the rocks it spits leave it, from its place.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where the rocks it spits leave it, from its place. Across. |
| `y` | number | Where the rocks it spits leave it, from its place. Down. |

#### `self:spit_rise()`

The speed down its spat rocks start with; up, where less than nothing.

**Gives** number.

#### `self:set_spit_rise(spit_rise)`

Sets it: the speed down its spat rocks start with; up, where less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit_rise` | number | The speed down its spat rocks start with; up, where less than nothing. |

#### `self:mouth()`

How far its mouth is open: "closed", "opening", "wider" or "open".

**Gives** text.

#### `self:set_mouth(mouth)`

Sets it: how far its mouth is open: "closed", "opening", "wider" or "open".

| Given | Written as | What it is |
| --- | --- | --- |
| `mouth` | text | How far its mouth is open: "closed", "opening", "wider" or "open". |

#### `self:thinking()`

How many more updates its head thinks before it roars.

**Gives** whole number.

#### `self:set_thinking(thinking)`

Sets it: how many more updates its head thinks before it roars.

| Given | Written as | What it is |
| --- | --- | --- |
| `thinking` | whole number | How many more updates its head thinks before it roars. |

#### `self:open_left()`

How many more updates its mouth stays wide open, by which it spits.

**Gives** whole number.

#### `self:set_open_left(open_left)`

Sets it: how many more updates its mouth stays wide open, by which it spits.

| Given | Written as | What it is |
| --- | --- | --- |
| `open_left` | whole number | How many more updates its mouth stays wide open, by which it spits. |

#### `self:mouth_reopens()`

How many times its mouth is yet to open for a charged shot at its body, the opening under way among them; none otherwise. Its arm holds still while there are any.

**Gives** whole number.

#### `self:set_mouth_reopens(mouth_reopens)`

Sets it: how many times its mouth is yet to open for a charged shot at its body, the opening under way among them; none otherwise. Its arm holds still while there are any.

| Given | Written as | What it is |
| --- | --- | --- |
| `mouth_reopens` | whole number | How many times its mouth is yet to open for a charged shot at its body, the opening under way among them; none otherwise. Its arm holds still while there are any. |

#### `self:mouth_reopen_marked()`

Whether a hit in the mouth has earned the next of those openings: without one they are over as its mouth closes.

**Gives** boolean.

#### `self:set_mouth_reopen_marked(mouth_reopen_marked)`

Sets it: whether a hit in the mouth has earned the next of those openings: without one they are over as its mouth closes.

| Given | Written as | What it is |
| --- | --- | --- |
| `mouth_reopen_marked` | boolean | Whether a hit in the mouth has earned the next of those openings: without one they are over as its mouth closes. |

#### `self:head_over()`

Whether its head's timeline has played to its end, or has yet to be stepped.

**Gives** boolean.

#### `self:set_head_over(head_over)`

Sets it: whether its head's timeline has played to its end, or has yet to be stepped.

| Given | Written as | What it is |
| --- | --- | --- |
| `head_over` | boolean | Whether its head's timeline has played to its end, or has yet to be stepped. |

#### `self:rocks_wait()`

How many more updates rocks fly up at the pace they do now, while it rises.

**Gives** whole number.

#### `self:set_rocks_wait(rocks_wait)`

Sets it: how many more updates rocks fly up at the pace they do now, while it rises.

| Given | Written as | What it is |
| --- | --- | --- |
| `rocks_wait` | whole number | How many more updates rocks fly up at the pace they do now, while it rises. |

### kraid: what your code may give

#### `arm_position(self)`

Where its arm is.

**Gives** x: number, y: number.

#### `arm_takes_shots(self)`

Whether the pieces of its arm stop shots at the moment.

**Gives** boolean.

#### `is_arm_shield(self, part)`

Whether a part is one of the pieces of its arm that shots meet.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for a piece of its arm.

#### `arm_poses(self)`

Its arm's poses.

**Gives** something of the game's own, to keep and to give back.

#### `fade_count(self)`

The count every gradual fade shares, by which his backdrop's fades are over.

**Gives** something of the game's own, to keep and to give back.

#### `step_backdrop_fade(self, fade)`

Takes one step of a fade of its room's backdrop by the count every fade shares, showing the room's colours as far as the fade's own steps have taken it: its first step shows the room unmoved. Once the count has passed the fade's last step the fade is done and the room keeps the colours it ends on, however few steps it took, as a door's fade sharing the count makes it. Returns whether it is done. A step of one of its own four fades is shown by what it tells of its room (told of room), told the fade and the step's number; a fade that is none of those, which only a mod can give it, it shows on the room itself.

| Given | Written as | What it is |
| --- | --- | --- |
| `fade` | table, a list of something of the game's own, to keep and to give back | The room's colours at each step of the fade, the last those it ends on. |

**Gives** boolean: true once the fade is over.

#### `ejection_limit_y(self)`

How high Samus can be pushed up out of its body: no higher than this, in the room's pixels. It is its values' for it sunk from when they are read, and theirs for it grown once it has risen.

**Gives** whole number.

#### `left_edge_at(self, y)`

The left edge of its body, in the room's pixels, at a height in the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `y` | whole number | The height, in the room's pixels. |

**Gives** whole number: how far across the room the edge is, in pixels.

#### `push_samus_out(self, samus)`

Pushes Samus out of its body, up and to the left, and hurts her.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, left alone while no part of her is past its left edge at her height. |

#### `glow_eyes(self)`

Its eye's glow: its head plays on and each eye's red and green brighten a step, and once every one is at its brightest its eyes begin to dim.

#### `dim_eyes(self, band)`

Dims each eye's red and green a step toward `band`'s where they differ, one at none going round to the brightest. Returns whether its eyes' red and green were already the band's.

| Given | Written as | What it is |
| --- | --- | --- |
| `band` | table, a list of something of the game's own, to keep and to give back | The colour of each eye at the health it has, which they dim to. |

**Gives** boolean: true once they are all as that band has them.

#### `show_own_colours(self)`

Shows the colours it is in on its body, head, arm and foot at once, and its parts' on the spikes and nails of its room; over its body's and head's, its eyes' colours, save as it dies. A change is worked out for a visual by the pictures it shows, so one that shows none yet is shown it once it does.

#### `show_part_colours_on(self, nail)`

Shows its parts' colours on a nail of its room made since its turn, so that it never shows its own.

| Given | Written as | What it is |
| --- | --- | --- |
| `nail` | kraid_nail | The nail, which asks this as it first comes out. |

#### `show_on(self, visual, colours)`

Shows a change of colours on one of its visuals, in place of the one shown there before.

| Given | Written as | What it is |
| --- | --- | --- |
| `visual` | something of the game's own, to keep and to give back | The visual, which must show a picture by now. |
| `colours` | something of the game's own, to keep and to give back | The change; nothing is done where it is the one last shown there. |

#### `eye_swaps(self, shown)`

Its eyes' colours as swaps over `shown`, the colours its body's change shows on a visual: every colour that change shows as one its eyes are pictured in, and that colour itself where the change leaves it, is shown as that eye is now.

| Given | Written as | What it is |
| --- | --- | --- |
| `shown` | table, a list of something of the game's own, to keep and to give back | The colours its body's change shows in place of others on the visual. |

**Gives** table, a list of something of the game's own, to keep and to give back: the swaps, one for each colour of its eyes.

#### `eyes_shown(self)`

The colour each of its eyes is pictured in and the one it shows now, for the glow of its eyes (kraid eye glow, #3999); none as it dies, when its eyes take its body's colours. Presentation alone.

**Gives** table, a list of table of `pictured_red`, `pictured_green`, `pictured_blue`, `pictured_alpha`, `now_red`, `now_green`, `now_blue`, `now_alpha`.

#### `colour_of(self, eye)`

A colour of its eyes as it is shown.

| Given | Written as | What it is |
| --- | --- | --- |
| `eye` | something of the game's own, to keep and to give back | The colour, by the steps of its channels. |

**Gives** red: number, 0 to 1, green: number, 0 to 1, blue: number, 0 to 1, alpha: number, 0 to 1: the colour, as a picture has one.

#### `read_eyes(self, given, name)`

The colours of his eyes `given` under `name`; at least one.

| Given | Written as | What it is |
| --- | --- | --- |
| `given` | table, a list of text | The colours as its data writes them, one for each eye. |
| `name` | text | The name they have in its data, for the error where there are none. |

**Gives** table, a list of something of the game's own, to keep and to give back: the colours, in the order given.

#### `read_eye(self, text)`

The colour of an eye `text` names, by the steps of a channel of colour.

| Given | Written as | What it is |
| --- | --- | --- |
| `text` | text | Six hexadecimal digits, red, green and blue, each of which must be one of the channel's steps. |

**Gives** something of the game's own, to keep and to give back: the colour, by its steps.

#### `band_shade(self)`

The colours of its body and head and of its parts as hurt as it is, and the colours of its eyes there.

**Gives** body: something of the game's own, to keep and to give back, parts: something of the game's own, to keep and to give back, eyes: table, a list of something of the game's own, to keep and to give back: the change of its body's colours, that of its parts', and its eyes' colours.

#### `step_colours(self)`

Moves the flash of a hit in the mouth on, and shows its hurt colours while the flash says so and the colours of its band as hurt as it is otherwise. Each time the flash shows other colours its eyes take that set's colours at once, as they do on every update once its health is gone.

#### `step_death(self)`

Its death: a last cry in the dark, and then it sinks, the platforms crumbling after it.

#### `step_sunk(self)`

Once it has sunk the room comes back out of the dark, and it is gone.

#### `is_foot_shield(self, part)`

Whether a part is one of the pieces of its foot, which stop shots.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | Any collider of its own, told by its name. |

**Gives** boolean: true for a piece of its foot.

#### `place_before_stride(self)`

Where it stood before its foot moved it on this update: what its arm and its spikes go by, as the cartridge's take their turns before its foot's, which moves it.

**Gives** x: number, y: number.

#### `step_foot(self)`

What its legs are doing: lunging and backing off at first, and walking to and fro once it has grown.

#### `walk_to(self, target, think_updates, from)`

Sets it walking toward a place, to think for a while once it is there.

| Given | Written as | What it is |
| --- | --- | --- |
| `target` | whole number | How far across the room it walks to, in pixels. |
| `think_updates` | whole number | How many updates it stands there before its next walk. |
| `from` | whole number | How far across the room it stands, in pixels, which says which way it walks. |

#### `choose_walk(self, from)`

Picks where it walks next from where it stands, by chance and by the weights its data gives.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | How far across the room it stands, in pixels; where its data gives no walks from there, those from the place its values name are taken. |

**Gives** something of the game's own, to keep and to give back: the walk: where to, and how it goes there.

#### `foot_poses(self)`

Its foot's poses.

**Gives** something of the game's own, to keep and to give back.

#### `step_growth(self)`

Its rising to its full height through the ceiling.

#### `try_begin_growth(self)`

With an eighth of its health gone it stops what it is doing and rises to its full height.

**Gives** boolean: true where it began to rise.

#### `drop_ceiling_rock(self, x)`

Lets a rock fall from the ceiling.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across the room it falls, in pixels. |

#### `mark_mouth_hit(self)`

A hit in the mouth, harmful or not, sets its colours flashing and marks an opening yet to come.

#### `step_fight(self)`

Its fight: thinking, then its mouth opening, by itself to spit rocks or after its eye has glowed.

#### `begin_first_thinking(self)`

Begins a spell of thinking, and sets its spikes back at their heights.

#### `thinking_updates(self)`

How long it thinks: a chance number of steps from one to seven, or two when chance gives none.

**Gives** whole number: how many updates it thinks for.

#### `close_mouth(self)`

Closes its mouth. If it has openings yet to come and was hit in the mouth, its eye soon glows again.

#### `show_mouth(self, mouth, updates)`

Sets how far its mouth is open: where it can be hurt, and where its head and body turn shots away, go with it. Wide open, it stays so for `updates` updates.

| Given | Written as | What it is |
| --- | --- | --- |
| `mouth` | text | How far it is open: "closed", "opening", "wider" or "open". |
| `updates` | whole number | How long it stays wide open; nothing is made of it for the other three. |

#### `step_head(self)`

Moves its head's timeline on by one update.

#### `wait_before_rising(self, updates)`

Has it wait `updates` updates before it rises, in place of its own wait: the demonstration that plays in its room shortens it.

| Given | Written as | What it is |
| --- | --- | --- |
| `updates` | whole number | How many updates it waits from now. |

#### `step_rise(self, samus)`

Its rising out of the floor: Samus is kept to the first screen while rocks fly and it comes up, but not in a randomizer game, where she may come in by the door of the second and is let go back out by it, as Map Rando has it.

| Given | Written as | What it is |
| --- | --- | --- |
| `samus` | player | The player, kept to the first screen. |

#### `throw_rising_rock(self)`

Throws a rock up out of the floor near it.

#### `told_when_grown(self)`

The things told when it grows to its full height, so that the view may follow it up.

**Gives** something of the game's own, to keep and to give back.

#### `grown_message(self)`

What they are told.

**Gives** text.

#### `told_when_sunk(self)`

What keeps Samus in the view for it. It is told "set_up" as its room is set up, where it is not sunk already: its fight keeps her where a boss's does. It is told "sunk" once it has sunk out of sight, dead: the room is given back its own place for her.

**Gives** something of the game's own, to keep and to give back.

#### `told_of_room(self)`

What changes its room for it. It is told "dying" on the update of the shot that kills it: the spikes of the floor start to crumble. It is told "ceiling_rock_" and a rock's number, counted from none in the order they break, as that rock breaks its piece of the ceiling: the piece crumbles, and the filled pieces that break with it. It is told "sink_crumble_" and a number, counted from none in the order its data lists them, as it sinks to the height of that piece of the platforms: the piece crumbles. It is told "backdrop_", the name of a fade of its room's backdrop ("growing", "dying", "dying_before_grown", "sunk"), "_" and a step's number, counted from none, as that fade takes each step: the room is shown in that step's colours.

**Gives** something of the game's own, to keep and to give back.

#### `rise_start(self)`

Where it waits under the floor, in the room's pixels.

**Gives** x: whole number, y: whole number.

#### `risen_y(self)`

How far down the room it has risen to at first.

**Gives** whole number.

#### `grown_y(self)`

How far down the room it stands at its full height.

**Gives** whole number.

#### `sunk_y(self)`

How far down the room it has sunk away.

**Gives** whole number.

#### `sunk(self)`

Whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having those colours already; but a door's fade in, sharing the count, lasts the longer for it.

**Gives** boolean.

#### `lunge_reach_x(self)`

How far across the room its lunge carries it.

**Gives** whole number.

#### `second_phase_start_x(self)`

How far across the room it starts its second walk from.

**Gives** whole number.

#### `has_grown(self)`

Whether it stands at its full height and its spikes and nails are in play.

**Gives** boolean.

#### `is_finished(self)`

Whether it is dying or gone: its spikes and nails go with it.

**Gives** boolean.

#### `lints_placed(self)`

The count that moves on each time its spikes are set back at their heights; they follow it.

**Gives** whole number.

#### `has_begun_growing(self)`

Whether it has begun to rise to its full height: its spikes are out of sight from then until each next comes out.

**Gives** boolean.

#### `shown_at_rest(self, content)`

What it shows, as a picture of its room shows it: not as the room is entered, when it waits hidden under the floor, but as it fights once it has risen: its body, its head, its arm and its foot, each at the first picture of what it plays as it rises, where it stands risen. Sunk, as a room where it has been beaten has it, it shows nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: its body and its parts, its body beneath them.

#### `step_limbs(self)`

Its arm and its foot, after the step of every stage but its last: the arm's pictures first, as the cartridge's arm takes its turn before its foot's, whose turn may set the arm a timeline that it then first steps on the next update.

#### `take_arm_pose(self, pose)`

Puts the pieces of its arm where a pose of it has them, from where it stood before its stride, and keeps those that meet shots off while its arm lets shots through.

| Given | Written as | What it is |
| --- | --- | --- |
| `pose` | text | The pose's name. |

#### `show_shields(self)`

Switches off the pieces of its arm that shots meet while its arm lets them through, and the pieces of its foot once it is dying.

#### `set_x(self, x)`

Moves it to a place across the room.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | whole number | How far across, in whole pixels; no part of a pixel is kept. |

#### `set_part_depth(self, part, depth)`

Sets the depth in the room one of its visuals is drawn at, its body ("Visual") or a part, whatever depth it has as a whole: each takes its own as the fight goes.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The name of the visual. |
| `depth` | whole number | The depth, one of room depth's. |

#### `step_own_part(self, part)`

Moves one of its parts' timelines on, acts on its cues, and shows it. An arm its own cue has slowed shows its slow swing from its next step, and none of the cues left of the step it was on come.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text | The part's name. |
