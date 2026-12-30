# What the game offers mods' code: crocomire

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the code](reference.md) · [All of the reference](README.md)

## crocomire

Crocomire: a great beast that cannot be hurt, only driven back. It lumbers toward Samus, spitting fire, and she can never get past it. A shot in its open mouth knocks it back a step or more; driven far enough it steps onto a bridge that gives way and drops it into acid, where it thrashes and melts. Its skeleton then comes down the river, bursts through the spike wall behind Samus, and falls apart.

It has all a [boss](code-boss.md) has.

A mod's code may take the place of any of what is under "what your code may give", for a thing whose data names the code. What it leaves out goes on as the game's own. The game's own of each is called by its name after `base_`, as `self:base_behave()`: given what the function takes, or, where that holds a hit, nothing, as it is given again what your function was. It is for your own thing alone.

### crocomire: what you can call

#### `self:whole256ths(quickening)`

A quickening as a speed takes it: its whole 256ths of a pixel, with what is finer left out.

| Given | Written as | What it is |
| --- | --- | --- |
| `quickening` | number | The quickening, as finely as it is kept. |

**Gives** number: the quickening in whole 256ths of a pixel.

#### `self:step_in_acid()`

Moves one update of what it does in the acid.

#### `self:smoke_acid()`

Each time its wait runs out the acid raises a cloud of smoke about it, by the number last drawn: up to 63 pixels to one side of it, and up to 31 above a line a little under the acid's surface.

#### `self:show_melting()`

Shows as much of its melting body as stands above the acid at the height it is at.

#### `self:next_acid_step()`

Goes on to the next thing it does in the acid, and returns whether there is one; after the last, its skeleton is carried off down the river.

**Gives** boolean: true while there is another.

#### `self:watch_bridge()`

Crumbles the bridge as it steps onto it, and drops it into the acid once it is far enough out.

#### `self:step_death()`

Moves its long death on by one update.

#### `self:decide()`

Decides, at a pause in its timeline, what it does next; returns the timeline to change to, if any.

**Gives** text or nil: the timeline's name; none to go on as it is.

#### `self:take_pending_hit()`

Takes note of a waiting hit, and returns whether there was one.

**Gives** boolean: true where a hit was waiting.

#### `self:step_back_if_hit()`

Steps back if a hit is waiting; the stage that asked goes on to the next where it does.

**Gives** text or nil: the timeline to change to, or null with no hit waiting.

#### `self:spit(gradient)`

Spits one ball of fire, aimed on a slant.

| Given | Written as | What it is |
| --- | --- | --- |
| `gradient` | whole number | How far down it is aimed over the volley's reach to the left, in pixels; up, where less than nothing. |

#### `self:aim_just_spat()`

Gives the fire spat in the last update the speed it is aimed at.

#### `self:stands_in_her_way()`

Whether it stands in Samus's way: solid to her, and something her grapple's line takes hold of. It does from its room's setup until she has come back to the wall its skeleton waits behind; never as a corpse.

**Gives** boolean.

#### `self:can_be_latched()`

Whether the grapple beam can take hold of it now: while it stands in her way, alive.

**Gives** boolean.

#### `self:latch_point()`

Where the grapple beam holds it: at its middle.

**Gives** x: number, y: number.

#### `self:latched(at_x, at_y)`

Her grapple's line taking hold of it makes it flash, as a hit that hurt it does, and no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where the line took hold, which makes no difference to it. Across. |
| `at_y` | number | Where the line took hold, which makes no difference to it. Down. |

#### `self:unlatched()`

Called as the grapple beam lets go of it.

#### `self:shape_solid()`

Puts its solid body as the fight has it: its whole size while it fights, as high as the acid leaves of it once the bridge has given way, and nothing once it no longer stands in her way.

#### `self:block_samus()`

Keeps Samus from ever getting past it: at its near edge she is hurt and thrown back, whether or not a hit a moment ago has made her safe, as the cartridge hurts her here without asking.

#### `self:wall_rumble()`

How far the wall it hides behind is rattled up or down this update, in pixels; zero when it is not.

**Gives** whole number.

#### `self:rumble()`

Shakes the hidden wall up and down, harder and then easing, until its skeleton is ready to break out.

#### `self:corpse()`

Whether this is the skeleton a room where it has been beaten shows: dead and still.

**Gives** boolean.

#### `self:set_corpse(corpse)`

Sets it: whether this is the skeleton a room where it has been beaten shows: dead and still.

| Given | Written as | What it is |
| --- | --- | --- |
| `corpse` | boolean | Whether this is the skeleton a room where it has been beaten shows: dead and still. |

#### `self:bridge_crumbles()`

How many times the bridge crumbles under its steps before it falls.

**Gives** whole number.

#### `self:set_bridge_crumbles(bridge_crumbles)`

Sets it: how many times the bridge crumbles under its steps before it falls.

| Given | Written as | What it is |
| --- | --- | --- |
| `bridge_crumbles` | whole number | How many times the bridge crumbles under its steps before it falls. |

#### `self:told_of_arena()`

The things of its room told what becomes of its arena, which change the room's terrain for it: "bridge_crumbles_1" and so on as it steps onto the bridge, "bridge_fell", "reached_the_wall" as its skeleton comes to the hidden wall, "broke_through", "skeleton_fell", "way_on_opened" and "carried_off".

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_arena(told_of_arena)`

Sets it: the things of its room told what becomes of its arena, which change the room's terrain for it: "bridge_crumbles_1" and so on as it steps onto the bridge, "bridge_fell", "reached_the_wall" as its skeleton comes to the hidden wall, "broke_through", "skeleton_fell", "way_on_opened" and "carried_off".

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_arena` | something of the game's own, to keep and to give back | The things of its room told what becomes of its arena, which change the room's terrain for it: "bridge_crumbles_1" and so on as it steps onto the bridge, "bridge_fell", "reached_the_wall" as its skeleton comes to the hidden wall, "broke_through", "skeleton_fell", "way_on_opened" and "carried_off". |

#### `self:told_of_view()`

The things of its room told where Samus is to be kept in the view: "set_up" as its room is set up, where it is not its skeleton already, from when its fight keeps her where a boss's does; "reached_the_wall" as its skeleton comes to the hidden wall, from when she is kept toward the view's right edge, and "release" as the room's own place for her is given back (release samus in view).

**Gives** something of the game's own, to keep and to give back.

#### `self:set_told_of_view(told_of_view)`

Sets it: the things of its room told where Samus is to be kept in the view: "set_up" as its room is set up, where it is not its skeleton already, from when its fight keeps her where a boss's does; "reached_the_wall" as its skeleton comes to the hidden wall, from when she is kept toward the view's right edge, and "release" as the room's own place for her is given back (release samus in view).

| Given | Written as | What it is |
| --- | --- | --- |
| `told_of_view` | something of the game's own, to keep and to give back | The things of its room told where Samus is to be kept in the view: "set_up" as its room is set up, where it is not its skeleton already, from when its fight keeps her where a boss's does; "reached_the_wall" as its skeleton comes to the hidden wall, from when she is kept toward the view's right edge, and "release" as the room's own place for her is given back (release samus in view). |

#### `self:behind_wall_screens()`

The screens behind its wall, shut while it lives.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_behind_wall_screens(behind_wall_screens)`

Sets it: the screens behind its wall, shut while it lives.

| Given | Written as | What it is |
| --- | --- | --- |
| `behind_wall_screens` | something of the game's own, to keep and to give back | The screens behind its wall, shut while it lives. |

#### `self:arena_screens()`

The screens from the left of its room to the one before the bridge, opened when it is beaten.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_arena_screens(arena_screens)`

Sets it: the screens from the left of its room to the one before the bridge, opened when it is beaten.

| Given | Written as | What it is |
| --- | --- | --- |
| `arena_screens` | something of the game's own, to keep and to give back | The screens from the left of its room to the one before the bridge, opened when it is beaten. |

#### `self:hidden_wall_screens()`

The screen of the hidden wall, shut as its skeleton comes to it.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_hidden_wall_screens(hidden_wall_screens)`

Sets it: the screen of the hidden wall, shut as its skeleton comes to it.

| Given | Written as | What it is |
| --- | --- | --- |
| `hidden_wall_screens` | something of the game's own, to keep and to give back | The screen of the hidden wall, shut as its skeleton comes to it. |

#### `self:bridge_left_screens()`

The screen left of the bridge.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_bridge_left_screens(bridge_left_screens)`

Sets it: the screen left of the bridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `bridge_left_screens` | something of the game's own, to keep and to give back | The screen left of the bridge. |

#### `self:bridge_screens()`

The screen of the bridge.

**Gives** something of the game's own, to keep and to give back.

#### `self:set_bridge_screens(bridge_screens)`

Sets it: the screen of the bridge.

| Given | Written as | What it is |
| --- | --- | --- |
| `bridge_screens` | something of the game's own, to keep and to give back | The screen of the bridge. |

#### `self:tension_music()`

The music while its skeleton comes down the river, and once it is over, by name.

**Gives** text.

#### `self:set_tension_music(tension_music)`

Sets it: the music while its skeleton comes down the river, and once it is over, by name.

| Given | Written as | What it is |
| --- | --- | --- |
| `tension_music` | text | The music while its skeleton comes down the river, and once it is over, by name. |

#### `self:starts_on()`

The timeline it shows as it enters its room: its skeleton's, or its sway as it waits.

**Gives** text.

#### `self:shown_at_rest(content)`

What it shows as its room is entered, before anything in it has played: its skeleton's first picture where it lies beaten, or its sway's as it waits.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `self:release_samus_in_view()`

Has the room given back its own place for Samus in the view, by telling what keeps her there (told of view) "release".

#### `self:shot_of(part)`

What the piece of it a shot has met does with one, in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The piece the shot met. |

**Gives** text: what it does with the shot, in the pose's own words.

#### `self:touch_of(part)`

What the piece of it Samus has met does at her touch, in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The piece Samus met. |

**Gives** text: what it does at her touch, in the pose's own words.

#### `self:leave_holding_place(effect, at_x, at_y)`

Leaves dust or a burst: on the cartridge each is one of the enemies' shots, which holds one of the room's places while it plays and is not made with none free, and is gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline. |
| `at_x` | number | Where in the room it plays. Across. |
| `at_y` | number | Where in the room it plays. Down. |

#### `self:near_edge_is_within(reach)`

Whether its near edge lies less than `reach` pixels right of the view's left edge.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How far right of the view's left edge its near edge may be, in pixels. |

**Gives** boolean: true while it is nearer than that.

#### `self:drawn_in_half_from(from)`

Whether the number last drawn lies in the half of all numbers that begins at `from`.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | The least number of the half, which runs over the 32768 numbers from it. |

**Gives** boolean: true where the number lies in that half.

#### `self:raise_dust(across)`

Raises a puff of dust at its feet, a way across from its middle and up to 7 pixels further right by the number last drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right of its middle, in pixels; left, where less than nothing. |

#### `self:stride(pixels)`

Steps him `pixels` whole pixels across, rightward when more than nothing; returns whether a wall stopped him.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixels` | whole number | How far, in whole pixels; left, where less than nothing. |

**Gives** boolean: true where a wall stopped him.

#### `self:acid_script()`

What it does in the acid, in order.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:melt_looks()`

For each melting body by name, the timeline it shows from each height in the room down, looked through in order.

**Gives** table of table, a list of table of `from_y`, `timeline` by text.

#### `self:acid_step()`

The number of the step of acid script it is on.

**Gives** whole number.

#### `self:set_acid_step(acid_step)`

Sets it: the number of the step of acid script it is on.

| Given | Written as | What it is |
| --- | --- | --- |
| `acid_step` | whole number | The number of the step of acid script it is on. |

#### `self:down_speed()`

How fast it moves up or down in the acid, whichever it is doing.

**Gives** number.

#### `self:set_down_speed(down_speed)`

Sets it: how fast it moves up or down in the acid, whichever it is doing.

| Given | Written as | What it is |
| --- | --- | --- |
| `down_speed` | number | How fast it moves up or down in the acid, whichever it is doing. |

#### `self:down_quickening()`

How much that speed changes by each update, which itself grows.

**Gives** number.

#### `self:set_down_quickening(down_quickening)`

Sets it: how much that speed changes by each update, which itself grows.

| Given | Written as | What it is |
| --- | --- | --- |
| `down_quickening` | number | How much that speed changes by each update, which itself grows. |

#### `self:acid_sound_in()`

How many updates until the acid is next heard burning it.

**Gives** whole number.

#### `self:set_acid_sound_in(acid_sound_in)`

Sets it: how many updates until the acid is next heard burning it.

| Given | Written as | What it is |
| --- | --- | --- |
| `acid_sound_in` | whole number | How many updates until the acid is next heard burning it. |

#### `self:acid_smoke_in()`

How many updates until the acid next smokes about it.

**Gives** whole number.

#### `self:set_acid_smoke_in(acid_smoke_in)`

Sets it: how many updates until the acid next smokes about it.

| Given | Written as | What it is |
| --- | --- | --- |
| `acid_smoke_in` | whole number | How many updates until the acid next smokes about it. |

#### `self:acid_body()`

The body it shows in the acid: "whole", or the name in melt looks of a melting one.

**Gives** text.

#### `self:set_acid_body(acid_body)`

Sets it: the body it shows in the acid: "whole", or the name in melt looks of a melting one.

| Given | Written as | What it is |
| --- | --- | --- |
| `acid_body` | text | The body it shows in the acid: "whole", or the name in melt looks of a melting one. |

#### `self:melt_base_x()`

How far across the room it was as the melt under way began, in pixels, which its shake is about.

**Gives** whole number.

#### `self:set_melt_base_x(melt_base_x)`

Sets it: how far across the room it was as the melt under way began, in pixels, which its shake is about.

| Given | Written as | What it is |
| --- | --- | --- |
| `melt_base_x` | whole number | How far across the room it was as the melt under way began, in pixels, which its shake is about. |

#### `self:melted_for()`

How many updates it has spent melting, all its melts together: its shake goes on from one to the next.

**Gives** whole number.

#### `self:set_melted_for(melted_for)`

Sets it: how many updates it has spent melting, all its melts together: its shake goes on from one to the next.

| Given | Written as | What it is |
| --- | --- | --- |
| `melted_for` | whole number | How many updates it has spent melting, all its melts together: its shake goes on from one to the next. |

#### `self:fragment_xs()`

How far across the room each piece of the fallen bridge starts, in pixels, in the order they fall.

**Gives** table, a list of whole number.

#### `self:fragment_y()`

The height in the room the pieces of the fallen bridge start at, in pixels.

**Gives** whole number.

#### `self:set_fragment_y(fragment_y)`

Sets it: the height in the room the pieces of the fallen bridge start at, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `fragment_y` | whole number | The height in the room the pieces of the fallen bridge start at, in pixels. |

#### `self:fragment_slowest_fall()`

The least speed a piece of the fallen bridge falls at.

**Gives** number.

#### `self:set_fragment_slowest_fall(fragment_slowest_fall)`

Sets it: the least speed a piece of the fallen bridge falls at.

| Given | Written as | What it is |
| --- | --- | --- |
| `fragment_slowest_fall` | number | The least speed a piece of the fallen bridge falls at. |

#### `self:approach_stages()`

How many places along the bridge have crumbled under it since it last stepped onto it; none again once it is off it.

**Gives** whole number.

#### `self:set_approach_stages(approach_stages)`

Sets it: how many places along the bridge have crumbled under it since it last stepped onto it; none again once it is off it.

| Given | Written as | What it is |
| --- | --- | --- |
| `approach_stages` | whole number | How many places along the bridge have crumbled under it since it last stepped onto it; none again once it is off it. |

#### `self:fragments_fallen()`

How many pieces of the fallen bridge have been let fall.

**Gives** whole number.

#### `self:set_fragments_fallen(fragments_fallen)`

Sets it: how many pieces of the fallen bridge have been let fall.

| Given | Written as | What it is |
| --- | --- | --- |
| `fragments_fallen` | whole number | How many pieces of the fallen bridge have been let fall. |

#### `self:mouth_in()`

How far its mouth is open in each of its poses, by the pose's name: "fully_open", "partially_open" or "not_open".

**Gives** table of text by text.

#### `self:phase()`

What it is doing in the fight, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:dying()`

How far its end has gone, each stage of it a state of its own.

**Gives** the name of the state it is in.

#### `self:wait()`

The updates left of whatever wait it is in: a step in the acid, or one between the parts of its end.

**Gives** whole number.

#### `self:set_wait(wait)`

Sets it: the updates left of whatever wait it is in: a step in the acid, or one between the parts of its end.

| Given | Written as | What it is |
| --- | --- | --- |
| `wait` | whole number | The updates left of whatever wait it is in: a step in the acid, or one between the parts of its end. |

#### `self:hold()`

How many more updates its timeline stands still for a shot in its mouth.

**Gives** whole number.

#### `self:set_hold(hold)`

Sets it: how many more updates its timeline stands still for a shot in its mouth.

| Given | Written as | What it is |
| --- | --- | --- |
| `hold` | whole number | How many more updates its timeline stands still for a shot in its mouth. |

#### `self:mouth()`

How far its mouth is open in the pose it is in, by which its answer to a power bomb is chosen.

**Gives** text.

#### `self:set_mouth(mouth)`

Sets it: how far its mouth is open in the pose it is in, by which its answer to a power bomb is chosen.

| Given | Written as | What it is |
| --- | --- | --- |
| `mouth` | text | How far its mouth is open in the pose it is in, by which its answer to a power bomb is chosen. |

#### `self:tongue()`

Its tongue's timeline, which runs on its own; null for a corpse, which has no tongue.

**Gives** something of the game's own, to keep and to give back or nil.

#### `self:set_tongue(tongue?)`

Sets it: its tongue's timeline, which runs on its own; null for a corpse, which has no tongue.

| Given | Written as | What it is |
| --- | --- | --- |
| `tongue` | something of the game's own, to keep and to give back; may be left out | Its tongue's timeline, which runs on its own; null for a corpse, which has no tongue. |

#### `self:skeleton_collapsed()`

Whether its timeline has given the cue that its skeleton has fallen apart.

**Gives** boolean.

#### `self:set_skeleton_collapsed(skeleton_collapsed)`

Sets it: whether its timeline has given the cue that its skeleton has fallen apart.

| Given | Written as | What it is |
| --- | --- | --- |
| `skeleton_collapsed` | boolean | Whether its timeline has given the cue that its skeleton has fallen apart. |

#### `self:decided()`

The timeline the stage of its fight chose as it was last asked, or none where what it shows plays on.

**Gives** text or nil.

#### `self:set_decided(decided?)`

Sets it: the timeline the stage of its fight chose as it was last asked, or none where what it shows plays on.

| Given | Written as | What it is |
| --- | --- | --- |
| `decided` | text; may be left out | The timeline the stage of its fight chose as it was last asked, or none where what it shows plays on. |

#### `self:steps()`

How many steps it has yet to be driven back, or, set off by a power bomb, to charge.

**Gives** whole number.

#### `self:set_steps(steps)`

Sets it: how many steps it has yet to be driven back, or, set off by a power bomb, to charge.

| Given | Written as | What it is |
| --- | --- | --- |
| `steps` | whole number | How many steps it has yet to be driven back, or, set off by a power bomb, to charge. |

#### `self:hit_pending()`

Whether a shot in its mouth has yet to be answered at the next "fight" cue.

**Gives** boolean.

#### `self:set_hit_pending(hit_pending)`

Sets it: whether a shot in its mouth has yet to be answered at the next "fight" cue.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_pending` | boolean | Whether a shot in its mouth has yet to be answered at the next "fight" cue. |

#### `self:volley()`

How far down each ball of fire of a volley is aimed over volley reach, in pixels, in the order they are spat.

**Gives** table, a list of whole number.

#### `self:volley_reach()`

How far left its fire is aimed at, in pixels, over which each ball falls or rises by its gradient: its values', from when they are read.

**Gives** whole number.

#### `self:set_volley_reach(volley_reach)`

Sets it: how far left its fire is aimed at, in pixels, over which each ball falls or rises by its gradient: its values', from when they are read.

| Given | Written as | What it is |
| --- | --- | --- |
| `volley_reach` | whole number | How far left its fire is aimed at, in pixels, over which each ball falls or rises by its gradient: its values', from when they are read. |

#### `self:spit_from()`

Where its fire leaves it, from its middle.

**Gives** x: number, y: number.

#### `self:set_spit_from(x, y)`

Sets it: where its fire leaves it, from its middle.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | Where its fire leaves it, from its middle. Across. |
| `y` | number | Where its fire leaves it, from its middle. Down. |

#### `self:spit_first_step()`

How far across each ball of its fire moves on its first update, in whole pixels, before it takes its aim.

**Gives** whole number.

#### `self:set_spit_first_step(spit_first_step)`

Sets it: how far across each ball of its fire moves on its first update, in whole pixels, before it takes its aim.

| Given | Written as | What it is |
| --- | --- | --- |
| `spit_first_step` | whole number | How far across each ball of its fire moves on its first update, in whole pixels, before it takes its aim. |

#### `self:just_spat()`

The fire spat in the last update, with the speed each is aimed at from its second update on.

**Gives** table, a list of table of `fire`, `aimed_x`, `aimed_y`.

#### `self:shots_spat()`

How many balls of the volley under way it has spat.

**Gives** whole number.

#### `self:set_shots_spat(shots_spat)`

Sets it: how many balls of the volley under way it has spat.

| Given | Written as | What it is |
| --- | --- | --- |
| `shots_spat` | whole number | How many balls of the volley under way it has spat. |

#### `self:solid_whole()`

Its solid body as its data sizes it, before the bridge gives way.

**Gives** left: whole number, top: whole number, width: whole number, height: whole number.

#### `self:set_solid_whole(left, top, width, height)`

Sets it: its solid body as its data sizes it, before the bridge gives way.

| Given | Written as | What it is |
| --- | --- | --- |
| `left` | whole number | Its solid body as its data sizes it, before the bridge gives way. |
| `top` | whole number | Its solid body as its data sizes it, before the bridge gives way. |
| `width` | whole number | Its solid body as its data sizes it, before the bridge gives way. |
| `height` | whole number | Its solid body as its data sizes it, before the bridge gives way. |

#### `self:rumbles()`

The rattles of the wall it hides behind, in order: the heights it goes between, in pixels from where it stands; how many times over; and how many pixels it moves each update.

**Gives** table, a list of table of `return`, `extreme`, `repeats`, `speed`.

#### `self:spike_pieces()`

The pieces the spike wall breaks into, from its top down.

**Gives** table, a list of something of the game's own, to keep and to give back.

#### `self:spike_wall_top()`

The top of the spike wall, which its pieces start below.

**Gives** x: number, y: number.

#### `self:set_spike_wall_top(x, y)`

Sets it: the top of the spike wall, which its pieces start below.

| Given | Written as | What it is |
| --- | --- | --- |
| `x` | number | The top of the spike wall, which its pieces start below. Across. |
| `y` | number | The top of the spike wall, which its pieces start below. Down. |

#### `self:piece_launch_speed()`

The speed down the spike wall's pieces start with; up, where less than nothing.

**Gives** number.

#### `self:set_piece_launch_speed(piece_launch_speed)`

Sets it: the speed down the spike wall's pieces start with; up, where less than nothing.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece_launch_speed` | number | The speed down the spike wall's pieces start with; up, where less than nothing. |

#### `self:piece_gravity()`

The speed down the spike wall's pieces gain each update.

**Gives** number.

#### `self:set_piece_gravity(piece_gravity)`

Sets it: the speed down the spike wall's pieces gain each update.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece_gravity` | number | The speed down the spike wall's pieces gain each update. |

#### `self:piece_landing_y()`

The height in the room the spike wall's pieces land at, in pixels.

**Gives** whole number.

#### `self:set_piece_landing_y(piece_landing_y)`

Sets it: the height in the room the spike wall's pieces land at, in pixels.

| Given | Written as | What it is |
| --- | --- | --- |
| `piece_landing_y` | whole number | The height in the room the spike wall's pieces land at, in pixels. |

#### `self:rumble_field()`

The number of the rattle of rumbles the wall is in.

**Gives** whole number.

#### `self:set_rumble_field(rumble_field)`

Sets it: the number of the rattle of rumbles the wall is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `rumble_field` | whole number | The number of the rattle of rumbles the wall is in. |

#### `self:rumble_repeats()`

How many more times the wall goes through the rattle it is in.

**Gives** whole number.

#### `self:set_rumble_repeats(rumble_repeats)`

Sets it: how many more times the wall goes through the rattle it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `rumble_repeats` | whole number | How many more times the wall goes through the rattle it is in. |

#### `self:rumble_offset()`

How far the wall stands from its own place now, in pixels, down positive.

**Gives** whole number.

#### `self:set_rumble_offset(rumble_offset)`

Sets it: how far the wall stands from its own place now, in pixels, down positive.

| Given | Written as | What it is |
| --- | --- | --- |
| `rumble_offset` | whole number | How far the wall stands from its own place now, in pixels, down positive. |

#### `self:rumble_to_extreme()`

Whether the wall is on its way to its rattle's extreme, or back.

**Gives** boolean.

#### `self:set_rumble_to_extreme(rumble_to_extreme)`

Sets it: whether the wall is on its way to its rattle's extreme, or back.

| Given | Written as | What it is |
| --- | --- | --- |
| `rumble_to_extreme` | boolean | Whether the wall is on its way to its rattle's extreme, or back. |

### crocomire: what your code may give

#### `whole256ths(self, quickening)`

A quickening as a speed takes it: its whole 256ths of a pixel, with what is finer left out.

| Given | Written as | What it is |
| --- | --- | --- |
| `quickening` | number | The quickening, as finely as it is kept. |

**Gives** number: the quickening in whole 256ths of a pixel.

#### `step_in_acid(self)`

Moves one update of what it does in the acid.

#### `smoke_acid(self)`

Each time its wait runs out the acid raises a cloud of smoke about it, by the number last drawn: up to 63 pixels to one side of it, and up to 31 above a line a little under the acid's surface.

#### `show_melting(self)`

Shows as much of its melting body as stands above the acid at the height it is at.

#### `next_acid_step(self)`

Goes on to the next thing it does in the acid, and returns whether there is one; after the last, its skeleton is carried off down the river.

**Gives** boolean: true while there is another.

#### `watch_bridge(self)`

Crumbles the bridge as it steps onto it, and drops it into the acid once it is far enough out.

#### `step_death(self)`

Moves its long death on by one update.

#### `decide(self)`

Decides, at a pause in its timeline, what it does next; returns the timeline to change to, if any.

**Gives** text or nil: the timeline's name; none to go on as it is.

#### `take_pending_hit(self)`

Takes note of a waiting hit, and returns whether there was one.

**Gives** boolean: true where a hit was waiting.

#### `step_back_if_hit(self)`

Steps back if a hit is waiting; the stage that asked goes on to the next where it does.

**Gives** text or nil: the timeline to change to, or null with no hit waiting.

#### `spit(self, gradient)`

Spits one ball of fire, aimed on a slant.

| Given | Written as | What it is |
| --- | --- | --- |
| `gradient` | whole number | How far down it is aimed over the volley's reach to the left, in pixels; up, where less than nothing. |

#### `aim_just_spat(self)`

Gives the fire spat in the last update the speed it is aimed at.

#### `stands_in_her_way(self)`

Whether it stands in Samus's way: solid to her, and something her grapple's line takes hold of. It does from its room's setup until she has come back to the wall its skeleton waits behind; never as a corpse.

**Gives** boolean.

#### `can_be_latched(self)`

Whether the grapple beam can take hold of it now: while it stands in her way, alive.

**Gives** boolean.

#### `latch_point(self)`

Where the grapple beam holds it: at its middle.

**Gives** x: number, y: number.

#### `latched(self, at_x, at_y)`

Her grapple's line taking hold of it makes it flash, as a hit that hurt it does, and no more.

| Given | Written as | What it is |
| --- | --- | --- |
| `at_x` | number | Where the line took hold, which makes no difference to it. Across. |
| `at_y` | number | Where the line took hold, which makes no difference to it. Down. |

#### `unlatched(self)`

Called as the grapple beam lets go of it.

#### `shape_solid(self)`

Puts its solid body as the fight has it: its whole size while it fights, as high as the acid leaves of it once the bridge has given way, and nothing once it no longer stands in her way.

#### `block_samus(self)`

Keeps Samus from ever getting past it: at its near edge she is hurt and thrown back, whether or not a hit a moment ago has made her safe, as the cartridge hurts her here without asking.

#### `wall_rumble(self)`

How far the wall it hides behind is rattled up or down this update, in pixels; zero when it is not.

**Gives** whole number.

#### `rumble(self)`

Shakes the hidden wall up and down, harder and then easing, until its skeleton is ready to break out.

#### `corpse(self)`

Whether this is the skeleton a room where it has been beaten shows: dead and still.

**Gives** boolean.

#### `bridge_crumbles(self)`

How many times the bridge crumbles under its steps before it falls.

**Gives** whole number.

#### `told_of_arena(self)`

The things of its room told what becomes of its arena, which change the room's terrain for it: "bridge_crumbles_1" and so on as it steps onto the bridge, "bridge_fell", "reached_the_wall" as its skeleton comes to the hidden wall, "broke_through", "skeleton_fell", "way_on_opened" and "carried_off".

**Gives** something of the game's own, to keep and to give back.

#### `told_of_view(self)`

The things of its room told where Samus is to be kept in the view: "set_up" as its room is set up, where it is not its skeleton already, from when its fight keeps her where a boss's does; "reached_the_wall" as its skeleton comes to the hidden wall, from when she is kept toward the view's right edge, and "release" as the room's own place for her is given back (release samus in view).

**Gives** something of the game's own, to keep and to give back.

#### `behind_wall_screens(self)`

The screens behind its wall, shut while it lives.

**Gives** something of the game's own, to keep and to give back.

#### `arena_screens(self)`

The screens from the left of its room to the one before the bridge, opened when it is beaten.

**Gives** something of the game's own, to keep and to give back.

#### `hidden_wall_screens(self)`

The screen of the hidden wall, shut as its skeleton comes to it.

**Gives** something of the game's own, to keep and to give back.

#### `bridge_left_screens(self)`

The screen left of the bridge.

**Gives** something of the game's own, to keep and to give back.

#### `bridge_screens(self)`

The screen of the bridge.

**Gives** something of the game's own, to keep and to give back.

#### `tension_music(self)`

The music while its skeleton comes down the river, and once it is over, by name.

**Gives** text.

#### `starts_on(self)`

The timeline it shows as it enters its room: its skeleton's, or its sway as it waits.

**Gives** text.

#### `shown_at_rest(self, content)`

What it shows as its room is entered, before anything in it has played: its skeleton's first picture where it lies beaten, or its sway's as it waits.

| Given | Written as | What it is |
| --- | --- | --- |
| `content` | something of the game's own, to keep and to give back | The library its definition is read from, drawn with its room's graphics. |

**Gives** table, a list of something of the game's own, to keep and to give back: the pictures, the first beneath the others.

#### `release_samus_in_view(self)`

Has the room given back its own place for Samus in the view, by telling what keeps her there (told of view) "release".

#### `shot_of(self, part)`

What the piece of it a shot has met does with one, in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The piece the shot met. |

**Gives** text: what it does with the shot, in the pose's own words.

#### `touch_of(self, part)`

What the piece of it Samus has met does at her touch, in the pose it is in.

| Given | Written as | What it is |
| --- | --- | --- |
| `part` | text, the name of the part | The piece Samus met. |

**Gives** text: what it does at her touch, in the pose's own words.

#### `burst_shot(self, hit_damage, hit_kinds, hit_from_x, hit_from_y, at_x, at_y)`

Leaves the burst of a shot that does it no harm: the big one for a super missile.

| Given | Written as | What it is |
| --- | --- | --- |
| `hit_damage` | whole number | How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it. |
| `hit_kinds` | text, the hit's kinds with a space between each | Every kind the hit carries, with a space between each, as "beam charged ice". |
| `hit_from_x` | number or nil, where it came from | How far across the room the hit came from; nil for one that came from nowhere. |
| `hit_from_y` | number or nil, where it came from | How far down the room the hit came from; nil for one that came from nowhere. |
| `at_x` | number | Where it bursts. Across. |
| `at_y` | number | Where it bursts. Down. |

#### `leave_holding_place(self, effect, at_x, at_y)`

Leaves dust or a burst: on the cartridge each is one of the enemies' shots, which holds one of the room's places while it plays and is not made with none free, and is gone on an update of its own that finds it outside the view its enemies count.

| Given | Written as | What it is |
| --- | --- | --- |
| `effect` | text | The data file of the effect's timeline. |
| `at_x` | number | Where in the room it plays. Across. |
| `at_y` | number | Where in the room it plays. Down. |

#### `near_edge_is_within(self, reach)`

Whether its near edge lies less than `reach` pixels right of the view's left edge.

| Given | Written as | What it is |
| --- | --- | --- |
| `reach` | whole number | How far right of the view's left edge its near edge may be, in pixels. |

**Gives** boolean: true while it is nearer than that.

#### `drawn_in_half_from(self, from)`

Whether the number last drawn lies in the half of all numbers that begins at `from`.

| Given | Written as | What it is |
| --- | --- | --- |
| `from` | whole number | The least number of the half, which runs over the 32768 numbers from it. |

**Gives** boolean: true where the number lies in that half.

#### `raise_dust(self, across)`

Raises a puff of dust at its feet, a way across from its middle and up to 7 pixels further right by the number last drawn.

| Given | Written as | What it is |
| --- | --- | --- |
| `across` | whole number | How far right of its middle, in pixels; left, where less than nothing. |

#### `stride(self, pixels)`

Steps him `pixels` whole pixels across, rightward when more than nothing; returns whether a wall stopped him.

| Given | Written as | What it is |
| --- | --- | --- |
| `pixels` | whole number | How far, in whole pixels; left, where less than nothing. |

**Gives** boolean: true where a wall stopped him.
