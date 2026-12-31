# Data: bosses

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## BombTorizoCrumbleStepData

One step of the Bomb Torizo's hand crumbling.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture shown. |
| `updates` | a whole number | How many updates it lasts. |
| `fragment` | text | The fragment that falls from it, by name. |

## BombTorizoFragmentData

A fragment that falls from the Bomb Torizo's hand.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it falls from, from the hand's place. |
| `y` | a whole number | How far down it falls from, from the hand's place. |
| `shot` | text | The shot it falls as, by its data file. |

## BombTorizoHandValues

What the data file of a bomb torizo hand gives it.

It has all a [RoomObjectValues](shared.md#roomobjectvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `debris_look` | text | The look Bomb Torizo's body takes on as the hand begins to crumble. |
| `crumble` | a list, each a [BombTorizoCrumbleStepData](#bombtorizocrumblestepdata) | The steps of its crumbling, in order; at least one. |
| `fragments` | an object, each name with a [BombTorizoFragmentData](#bombtorizofragmentdata) | The fragments that fall from it, each by its name. |
| `fragment_fall_speed` | a whole number | How fast a piece it throws starts to fall, in pixels an update. |

## BotwoonPathData

A path Botwoon takes from one hole to another.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The hole it starts at. |
| `to` | a whole number | The hole it ends at. |
| `inside_wall` | true or false | Whether it runs inside the wall. |
| `steps` | text | Its steps, each a digit of the eight ways, 0 through 7. |

## BotwoonStageData

One stage of Botwoon's fight: how fast it moves and spits, and how closely its body follows.

| Value | Written as | What it is |
| --- | --- | --- |
| `speed` | a whole number | How many steps of a path, or pixels toward a hole, it goes each update. |
| `spacing` | a whole number | How many updates of its trail lie between one segment and the next. |
| `spit_speed` | a whole number | How fast its spit flies, in pixels an update. |

## BotwoonValues

What the data file of a botwoon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `segments` | a whole number | How many segments its body has behind its head; its scene has a visual for each. |
| `trail_length` | a whole number | How many of its head's places its trail keeps for its body to follow, the oldest written over once it is full. |
| `head_trail_length` | a whole number | How many of the last steps its head followed its movement it points from: from where it was that many steps ago to where it is. |
| `opening_delay` | a whole number | How many updates pass before it first moves. |
| `floor_y` | a whole number | How far down the room its floor is, in pixels: where its pieces land. |
| `pre_fall_wait` | a whole number | How many updates pass between its death and its head falling. |
| `wall_updates` | a whole number | How many updates the wall takes to come down. |
| `wall_drops` | a whole number | How many things it drops as the wall comes down. |
| `wall_x` | a whole number | How far across the room the wall is, in pixels: where its explosions are. |
| `fall_step` | a whole number | How far along the speed curve a falling piece goes each update, in 256ths of a mark. |
| `segment_fall_wait` | a whole number | How many updates a segment in the first of the room's places waits before it falls. |
| `segment_fall_wait_less_per_place` | a whole number | How many updates fewer a segment waits for each place of the room's its own is past the first. |
| `path_rolls_of_eight` | a whole number | Whole and out of its wall, how many of a roll of eight send it on another path, in place of a stop to spit. |
| `second_stage_below_part` | a whole number | Its second stage is below the health it began with divided by this. |
| `third_stage_below_part` | a whole number | Its third stage is below the health it began with divided by this. |
| `spit_shots` | a whole number | How many gobs of spit one volley fans out. |
| `spit_shots_to_one_side` | a whole number | How many of them fly to one side of its aim. |
| `spit_angle_between` | a whole number | The angle between one of them and the next, in the steps of an angle a whole turn has 256 of. |
| `spit_cooldown_updates` | a whole number | How many updates it stays as it is once it has spat. |
| `hole_mouth_reach` | a whole number | How far up and left of a hole's middle its mouth begins, in pixels. |
| `hole_mouth_size` | a whole number | How wide and tall a hole's mouth is, in pixels. |
| `wall_drop_scatter` | a [ScatterData](shared.md#scatterdata) | The box of the room what its wall drops is scattered about in. |
| `wall_bursts_from_update` | a whole number | From which update of the wall's fall explosions and smoke work down it. |
| `wall_bursts_above` | a whole number | How many pixels above as far down the room as the fall's updates count they begin. |
| `wall_explosion_every` | a whole number | How many updates apart the explosions on the falling wall are. |
| `wall_explosion_across_digits` | a whole number | How many digits of a number drawn at random are how far right of the wall an explosion is, in pixels. |
| `wall_explosion_down_digits` | a whole number | How many digits of another are how far down from there it is. |
| `wall_smoke_every` | a whole number | How many updates apart the puffs of smoke on the falling wall are. |
| `wall_smoke_puffs` | a whole number | How many puffs come at once. |
| `wall_smoke_left` | a whole number | How far left of the wall the puffs begin, in pixels. |
| `wall_smoke_across_digits` | a whole number | How many digits of a number drawn at random are how far right of there a puff is, in pixels. |
| `wall_smoke_down_digits` | a whole number | How many digits of another are how far down it is. |
| `stages` | a list, each a [BotwoonStageData](#botwoonstagedata) | The three stages of the fight, by how hurt it is: whole, below half, below a quarter. |
| `explosion_effect` | text | The effect of an explosion, by the data file of its timeline. |
| `wall_explosion_effect` | text | The effect of an explosion on its wall as it falls. |
| `smoke_effect` | text | The effect of a puff of smoke. |
| `explosion_sound` | text | The sound of an explosion, by name. |
| `speed_curve` | text | The data file of the speed curve its falls follow. |
| `holes` | a list, each a [Point](shared.md#point) | Its four holes: left, bottom, top, right. |
| `paths` | a list, each a [BotwoonPathData](#botwoonpathdata) | The paths it takes. |
| `health_shades` | a list, each a [HealthShadeData](#healthshadedata) | The shades it is shown in below each health. |
| `wall_crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The crumbling of the wall it breaks out of. |

## CrocomireFragmentsData

The fragments of the bridge Crocomire breaks.

| Value | Written as | What it is |
| --- | --- | --- |
| `y` | a whole number | The height they fall from. |
| `slowest_fall` | a [Pixels](shared.md#pixels) | The slowest of their falls. |
| `xs` | a list, each a whole number | Where each lies across. |

## CrocomireMeltLookData

The look of a row of Crocomire melting.

| Value | Written as | What it is |
| --- | --- | --- |
| `from_y` | a whole number | The height it holds from. |
| `timeline` | text | Its timeline. |

## CrocomirePoseData

One pose of Crocomire's colliders, with its mouth.

It has all a [ColliderPoseData](shared.md#colliderposedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `mouth` | text | The state of its mouth in the pose. |

## CrocomireRumbleData

One rumble of Crocomire's.

| Value | Written as | What it is |
| --- | --- | --- |
| `return` | a whole number | Where it returns to. |
| `extreme` | a whole number | Its extreme. |
| `repeats` | a whole number | How many times it repeats. |
| `speed` | a whole number | Its speed. |

## CrocomireSpikePieceData

One piece of the spike wall Crocomire breaks.

| Value | Written as | What it is |
| --- | --- | --- |
| `depth` | a whole number | Its depth. |
| `growth` | a [Pixels](shared.md#pixels) | Its growth. |
| `most` | a [Pixels](shared.md#pixels) | The most it grows. |
| `fastest` | a whole number | Its fastest. |
| `sound` | text | Its sound. |

## CrocomireSpikePiecesData

The pieces of the spike wall Crocomire breaks.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | Where the wall's top lies across. |
| `y` | a whole number | Where the wall's top lies down. |
| `launch_speed` | a [Pixels](shared.md#pixels) | The speed the pieces are launched at. |
| `gravity` | a [Pixels](shared.md#pixels) | The speed they gain falling, each update. |
| `landing_y` | a whole number | The height they land at. |
| `pieces` | a list, each a [CrocomireSpikePieceData](#crocomirespikepiecedata) | The pieces. |

## CrocomireSpitData

Where Crocomire's spit leaves it.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across. |
| `y` | a whole number | How far down. |
| `first_step` | a whole number | The first step of its flight. |

## CrocomireValues

What the data file of a crocomire gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `wake_distance` | a whole number | How near across Samus must come, in pixels, to wake it. |
| `spike_wall_charge_x` | a whole number | How far across the room, in pixels, it charges the spike wall from. |
| `bridge_approach_x` | a whole number | How far across the room the bridge begins to crumble under it, in pixels. |
| `bridge_collapse_x` | a whole number | How far across the room the bridge gives way under it, in pixels. |
| `sunken_y` | a whole number | How far down the room it sinks to in the acid, and rises back to, in pixels. |
| `risen_y` | a whole number | How far down the room it rises to out of the acid, in pixels. |
| `submerged_pause` | a whole number | How many updates it rests under the acid between heaves. |
| `melt_updates` | a whole number | How many updates each of its two meltings takes. |
| `acid_sound_updates` | a whole number | How many updates apart the acid is heard burning it. |
| `acid_smoke_updates` | a whole number | How many updates apart the acid smokes about it while it sinks, rises and melts. |
| `acid_smoke_depth` | a whole number | How far below the acid's surface its smoke starts before its rise, in pixels. |
| `wall_approach_x` | a whole number | How far across the room Samus must have come back, in pixels, for its skeleton to break out. |
| `sinking_half_height` | a whole number | How far above and below its middle it is solid to Samus once the bridge has given way under it, in pixels. |
| `latched_flash_updates` | a whole number | How many updates it flashes as Samus's grapple takes hold of it. |
| `spiked_wall_updates` | a whole number | How many updates the wall shows its spikes after it has rumbled, before the skeleton breaks through. |
| `fall_delay` | a whole number | How many updates its skeleton waits, broken out, before it falls. |
| `death_drops` | a whole number | How many things it drops when its skeleton falls apart. |
| `step_back_screen_reach` | a whole number | How far past the left of the view its near edge may be for a step back to move it, in pixels. |
| `mouth_shot_screen_reach` | a whole number | How far past the left of the view its near edge may be for a shot in the mouth to count for what it is, in pixels. |
| `mouth_shot_hold` | a whole number | How many updates a shot in the mouth holds it as it is. |
| `mouth_shot_flash` | a whole number | How many updates a shot in the mouth makes it flash. |
| `power_bomb_flash` | a whole number | How many updates a power bomb makes it flash. |
| `charged_beam_steps` | a whole number | How many steps back a charged beam in the mouth drives it. |
| `missile_steps` | a whole number | How many steps back a missile in the mouth drives it. |
| `super_missile_steps` | a whole number | How many steps back a super missile in the mouth drives it. |
| `power_bomb_steps` | a whole number | How many steps a power bomb sets it charging. |
| `claw_push` | a whole number | How far a claw's touch knocks Samus back, in pixels; left, when less than nothing. |
| `tongue_across` | a whole number | How far right of its place its tongue is, in pixels. |
| `dust_effect` | text | The effect of a cloud of dust, by the data file of its timeline. |
| `acid_smoke_effect` | text | The effect of the smoke the acid raises about it. |
| `dud_effect` | text | The effect of a shot bursting harmlessly on it. |
| `big_dud_effect` | text | The effect of a super missile bursting harmlessly on it. |
| `spit_sound` | text | The sound of it spitting fire, by name. |
| `shake_sound` | text | The sound of its step shaking the room. |
| `bridge_sound` | text | The sound of the bridge giving way. |
| `acid_sound` | text | The sound of the acid burning it. |
| `rumble_sound` | text | The sound of the wall rumbling before its skeleton breaks out. |
| `explosion_sound` | text | The sound of a big explosion. |
| `crumble_sound` | text | The sound of the wall crumbling as its skeleton breaks through. |
| `wall_break_sound` | text | The sound of the spike wall breaking apart. |
| `poses` | an object, each name with a [CrocomirePoseData](#crocomireposedata) | The poses of its colliders, each by its name. |
| `volley` | a [CrocomireVolleyData](#crocomirevolleydata) | Its volley of spit. |
| `spit` | a [CrocomireSpitData](#crocomirespitdata) | Where its spit leaves it. |
| `rumbles` | a list, each a [CrocomireRumbleData](#crocomirerumbledata) | Its rumbles. |
| `acid_script` | a list, each text | What it does in the acid, each step a word and its numbers, parted by colons; it begins with a sink. |
| `melt_looks` | an object, each name with a list, each a [CrocomireMeltLookData](#crocomiremeltlookdata) | The looks of its rows melting, by its body. |
| `bridge_fragments` | a [CrocomireFragmentsData](#crocomirefragmentsdata) | The fragments of the bridge it breaks. |
| `spike_pieces` | a [CrocomireSpikePiecesData](#crocomirespikepiecesdata) | The pieces of the spike wall it breaks. |
| `bridge_left_shut_from_x` | a whole number | How far across its room Samus is when the screen left of the bridge is shut to the view. |
| `shake_strength` | a whole number | How hard the room shakes at its timeline's cue "shake", counted from one, the lightest. |
| `shake_updates` | a whole number | How many updates the room shakes at its timeline's cue "shake". |
| `wall_charge_step` | a whole number | How far it steps at each cue of its charge near the spike wall, in pixels; left, where less than nothing. |
| `wall_charge_dust_across` | a whole number | How far to one side of its middle or the other a step of that charge raises dust, in pixels, before what chance adds. |
| `dust_above_feet` | a whole number | How far above its feet the dust it raises lies, in pixels. |
| `block_push` | a [Point](shared.md#point) | How far Samus is pushed, across and down, when she comes up against it, in pixels. |
| `power_bomb_charge_least_steps` | a whole number | A power bomb's charge goes on while it has at least this many steps left to charge after the one it takes. |
| `bridge_stage_width` | a whole number | How far apart the stages of its coming onto the bridge are, and the dust each raises, in pixels. |
| `bridge_dust_y` | a whole number | How far down the room the dust of its coming onto the bridge is raised, in pixels. |
| `bridge_collapse_puff_spacing` | a whole number | How far apart across the puffs of dust are as the bridge gives way, from where the bridge begins, in pixels. |
| `bridge_collapse_puff_ys` | a list, each a whole number | How far down the room each puff of dust is as the bridge gives way, in pixels, from where the bridge begins on; one for each puff. |
| `sink_quickening_from_rest` | a [Pixels](shared.md#pixels) | The quickening its sinking begins with from rest, as the bridge gives way under it and once a melt is over. |
| `sink_quickening_growth` | a [Pixels](shared.md#pixels) | How much the quickening of its sinking grows each update. |
| `most_sink_quickening` | a [Pixels](shared.md#pixels) | The most the quickening of its sinking grows to. |
| `fastest_sink` | a whole number | The most whole pixels an update it sinks at: past it, its speed keeps this many with its own part of a pixel. |
| `rise_start_speed` | a whole number | How fast it begins to rise once it has rested under the acid, in pixels an update. |
| `rise_slowing_growth` | a [Pixels](shared.md#pixels) | How much the slowing of its rise grows each update. |
| `most_rise_slowing` | a [Pixels](shared.md#pixels) | The most the slowing of its rise grows to. |
| `rise_speed_once_spent` | a [Pixels](shared.md#pixels) | The speed its rise takes on an update its slowing would have turned it back. |
| `river_speed` | a whole number | How fast its skeleton drifts back along the river, in pixels an update. |
| `river_y` | a whole number | How far down the room its skeleton drifts along the river, in pixels. |
| `behind_wall_place` | a [Point](shared.md#point) | Where its skeleton waits behind the hidden wall, and breaks through from, in the room's pixels: it has drifted there once it is left of it. |
| `skeleton_quickening` | a [Pixels](shared.md#pixels) | How much faster across its skeleton falls each update. |
| `skeleton_fastest_across` | a whole number | The most whole pixels an update its skeleton falls across at: past it, its speed keeps this many with its own part of a pixel. |
| `skeleton_fall_speed` | a [Pixels](shared.md#pixels) | How fast its skeleton falls down as it falls forward. |
| `skeleton_lands_x` | a whole number | How far across the room its skeleton lands and falls apart, in pixels. |
| `dead_shift` | a [Point](shared.md#point) | How far its dead skeleton lies from where it fell apart, in pixels. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its dead skeleton leaves is scattered. |
| `settling_updates` | a whole number | How many updates after its skeleton lies dead the fight counts as won; the way on opens on the first of them. |
| `final_dust_across` | a whole number | How far either side of its middle the last dust is raised as the fight is won, in pixels. |

## CrocomireVolleyData

Crocomire's volley of spit.

| Value | Written as | What it is |
| --- | --- | --- |
| `reach` | a whole number | How far it reaches. |
| `gradients` | a list, each a whole number | Its gradients. |

## CuedProjectileValues

What the data file of a projectile that changes as its timelines cue it gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `timelines` | an object, each name with text; may be left out | The timelines it changes to, each by the data file of the timeline, under the name its class uses. |

## DoorFragmentData

One fragment of the door of Mother Brain's room breaking for the escape.

| Value | Written as | What it is |
| --- | --- | --- |
| `down` | a whole number | How far down it lies. |
| `rise` | a [Pixels](shared.md#pixels) | Its speed up. |

## DraygonBurierData

One of the brood that buries Draygon.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it starts. |
| `y` | a whole number | How far down it starts. |
| `heading` | a whole number | The way it heads. |
| `effect` | text | The effect it is shown as. |

## DraygonCannonOffsetsData

Where a cannon's pictures lie from its place facing each way.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a [Point](shared.md#point) | Where they lie facing left. |
| `right` | a [Point](shared.md#point) | Where they lie facing right. |

## DraygonCannonShotValues

What the data file of a draygon cannon shot gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `chamber_size` | a whole number | How wide and how tall the chamber is, from the room's corner, in pixels: a shot outside it is gone. |

## DraygonCannonTurnData

The turn of a cannon a draw of Draygon's choice of cannon stands for.

| Value | Written as | What it is |
| --- | --- | --- |
| `cannon` | text | The cannon, by name. |
| `x` | a whole number | How far across the room the cannon's shot appears, in pixels. |
| `y` | a whole number | How far down the room the cannon's shot appears, in pixels. |

## DraygonCannonValues

What the data file of a draygon cannon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `grapple_drain` | a whole number | How much energy it drains each update from Samus while her grapple beam holds it, in hundredths. |
| `picture_offsets` | a [DraygonCannonOffsetsData](#draygoncannonoffsetsdata) | Where its pictures lie from its place facing each way. |

## DraygonFacingCollidersData

The sizes of Draygon's colliders facing each way, each by its name.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | an object, each name with a [Box](shared.md#box) | Their sizes facing left. |
| `right` | an object, each name with a [Box](shared.md#box) | Their sizes facing right. |

## DraygonGoopValues

What the data file of a draygon goop gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `reach_across` | a whole number | How near Samus it must come across, in pixels, to stick. |
| `reach_down` | a whole number | How near Samus it must come up or down, in pixels, to stick. |
| `most_stuck` | a whole number | The most that can be stuck to her at once; one more does not stick. |
| `stuck_updates` | a whole number | How many updates one stays stuck. |
| `stack_top` | a whole number | How far below her middle the first stuck one sits, in pixels; it may be above. |
| `stack_spacing` | a whole number | How far below the one before each stuck one sits, in pixels. |
| `chamber_size` | a whole number | The size of the chamber, in pixels each way; one that flies out of it is gone. |
| `stuck_timeline` | text | The timeline of one stuck to her. |

## DraygonValues

What the data file of a draygon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `swim_line_y` | a whole number | How far down the room the line it swims along is, in pixels. |
| `right_side_distance` | a whole number | How far across the room it turns back on the right, in pixels; a goop pass leaves the room there. |
| `intro_updates` | a whole number | How many updates pass before its brood begins to dance. |
| `intro_dance_updates` | a whole number | How many updates its brood dances for before it first comes at Samus. |
| `swoop_quickening` | a number | The speed its swoop gains each update to start with, as a number of pixels. |
| `swoop_quickening_per_hit` | a number | How much more its swoop gains each update for every hit it takes. |
| `swoop_quickening_limit` | a number | What its swoop's gain each update must stay under. |
| `goop_range` | a whole number | How near across Samus must be, in pixels, for it to start spitting goop. |
| `goops_per_pass` | a whole number | How many goops it spits in one pass at most. |
| `chase_speed` | a whole number | How fast it chases a slowed Samus, and carries her, in pixels an update. |
| `escape_presses` | a whole number | How many times Samus must press a new way on the pad to struggle free. |
| `grapple_shock_damage` | a whole number | The harm the current does it each time it runs through, while Samus holds a broken cannon. |
| `whip_shake_strength` | a whole number | How hard the room shakes when its tail lands. |
| `death_drops` | a whole number | How many things it drops when it has sunk away. |
| `cannon_every` | a whole number | On every how manieth update of the clock one of its wall cannons, or none, is picked to fire. |
| `breath_every` | a whole number | On every how manieth update of its own its breath bubbles up, while it breathes. |
| `breath_offset` | a [Point](shared.md#point) | Where its breath bubbles up from, from its place, in pixels. |
| `eye_bubble_every` | a whole number | On every how manieth update of its own bubbles rise from by its eye, while its eye follows Samus. |
| `eye_offset` | a [Point](shared.md#point) | Where its eye is from its place as it looks out to the right, in pixels; as far the other way across as it looks out to the left. |
| `mouth_offset` | a [Point](shared.md#point) | Where its mouth is from its place as it faces right, in pixels; as far the other way across as it faces left. |
| `goop_from_right` | a [Point](shared.md#point) | Where a goop leaves from, from its place, on a pass to the right, in pixels. |
| `goop_from_left` | a [Point](shared.md#point) | Where a goop leaves from, from its place, on a pass to the left, in pixels. |
| `left_side_x` | a whole number | How far across the room it has left the chamber on the left, in pixels: a pass of goop to the right begins there. |
| `swim_speed` | a whole number | How fast it swims along a pass of goop, in pixels an update. |
| `bob_reach` | a whole number | How far above and below the swim line it bobs on a pass of goop, in pixels. |
| `bob_turn` | a whole number | How far its bobbing turns each update, in turns of 256. |
| `after_goop_right_x` | a whole number | How far across the room it is put once a pass of goop to the right has left the chamber, in pixels. |
| `after_goop_left_x` | a whole number | How far across the room it is put once a pass of goop to the left has left the chamber, in pixels. |
| `after_goop_y` | a whole number | How far down the room it is put once a pass of goop has left the chamber, in pixels. |
| `arms_reach_at` | a whole number | The place in a swoop, counted from the swim line, at which its arms reach out on the way down and draw back on the way up. |
| `claw_across` | a whole number | How far across from its place its claws are, in pixels, on the side it faces. |
| `grab_nearness` | a whole number | How near its claws must come to Samus, across and down, to close on her: nearer than this many pixels. |
| `held_below` | a whole number | How far below its place it holds Samus, in pixels. |
| `spiral_middle` | a [Point](shared.md#point) | The middle of the chamber, where it carries Samus to and its spiral winds about, in the room's pixels. |
| `carry_nearness` | a whole number | How near the middle it must carry her, across and down, for its spiral to begin: nearer than this many pixels. |
| `spiral_start_angle` | a whole number | The angle its spiral begins at, in turns of 256, none right and a quarter turn up. |
| `spiral_start_turn` | a whole number | How far it turns along its spiral each update to begin with, in 256ths of a turn of 256. |
| `spiral_turn_slowing` | a whole number | By how much its turning along its spiral lessens each update, in 256ths of a turn of 256. |
| `spiral_widening` | a number | How much wider its spiral grows each update, as a number of pixels. |
| `spiral_widest` | a whole number | How wide its spiral is, in pixels from the middle, when it ends in its last lashes. |
| `spiral_flatness` | a whole number | How many times as wide as it is tall its spiral is. |
| `spiral_rise` | a number | How far its spiral rises each update, as a number of pixels. |
| `spiral_top` | a whole number | How far down the room its spiral ends in its last lashes, once it has risen above it, in pixels. |
| `spiral_foam_every` | a whole number | On every how manieth update of its own foam leaves its mouth as it spirals. |
| `tail_whip_updates` | a whole number | How many updates it hangs in its spiral for a lash of its tail. |
| `fly_up_speed` | a whole number | How fast it flies up out of the chamber, in pixels an update. |
| `grapple_shock_every` | a whole number | On every how manieth update of its own the current harms it, while it is hurt and Samus's grapple beam is on a live wire. |
| `whip_shake_updates` | a whole number | How many updates the room shakes when its tail lands. |
| `whip_dust_offset` | a [Point](shared.md#point) | Where the dust of its tail's blow is left, from Samus's place, in pixels. |
| `dancers_start_x` | a whole number | How far across the room its brood waits to dance, in pixels. |
| `dying_foam_every` | a whole number | On every how manieth update of its own foam leaves its mouth as it drifts down dying. |
| `resting_place` | a [Point](shared.md#point) | Where it drifts to and lies, dead, in the room's pixels. |
| `resting_nearness` | a whole number | How near where it will lie it must drift, across and down, to lie there: nearer than this many pixels. |
| `dying_drift_speed` | a whole number | How fast it drifts to where it will lie, in pixels an update. |
| `burial_brood_speed` | a whole number | How fast each of the brood that buries it drifts, in pixels an update. |
| `burial_updates` | a whole number | How many updates it lies on the floor while its brood gathers, before it sinks. |
| `sink_speed` | a whole number | How fast it sinks away, in pixels an update. |
| `sunk_y` | a whole number | How far down the room it has sunk away, in pixels: it is gone there. |
| `smoke_every` | a whole number | On every how manieth update of the clock smoke is left over where it lies. |
| `smoke_corner` | a [Point](shared.md#point) | The corner of where the smoke over it is scattered, in the room's pixels. |
| `dancer_effect` | text | The effect that shows one of its brood dancing, by the data file of its timeline. |
| `foam_effect` | text | The effect of the foam at its mouth. |
| `bubble_effect` | text | The effect of its breath bubbling up. |
| `eye_bubble_effect` | text | The effect of the bubbles that rise from by its eye. |
| `dust_effect` | text | The effect of dust where its tail strikes. |
| `smoke_effect` | text | The effect of the smoke over where it lies. |
| `intro_dance` | a list, each a [Point](shared.md#point) | The steps of the dance of its coming. |
| `intro_dancer_delays` | a list, each a whole number | The delays of the dancers of its coming. |
| `burial_brood` | a list, each a [DraygonBurierData](#draygonburierdata) | The brood that buries it. |
| `facing_colliders` | a [DraygonFacingCollidersData](#draygonfacingcollidersdata) | The sizes of its colliders facing each way. |
| `health_bands` | a list, each a whole number | The bands of its health; at least one. |
| `cannon_choice` | a [DigitFieldData](shared.md#digitfielddata) | The digits of the draw that choose a cannon. |
| `cannon_turns` | a list, each a [DraygonCannonTurnData](#draygoncannonturndata) | The cannon's turn for every number its choice of cannon can draw. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What its death scatters. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its death leaves is scattered. |
| `dying_scatter` | a [ScatterData](shared.md#scatterdata) | Where its dying is scattered. |

## FakeKraidValues

What the data file of a fake kraid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `step_pixels` | a whole number | How far each step carries it, in pixels. |
| `death_drops` | a whole number | How many things it scatters when killed. |
| `cry_sound` | text | Its cry, by name. |
| `spike_sound` | text | The sound of a spike flying, by name. |
| `spike_heights` | a list, each a whole number | How far below its place each row of spikes flies from: top, middle, bottom. |
| `spike_start_delays` | a list, each a whole number | How long after it starts each row first fires. |
| `least_first_wait` | a whole number | The least it waits at first, in steps, before it turns about and before it spits, which each row's first wait is added to; chance adds to it. |
| `least_spike_wait` | a whole number | The fewest times a row of spikes is looked at between its firings; chance adds to it. |
| `least_steps_before_turn` | a whole number | The fewest steps it takes before it turns about of itself; chance adds to it. |
| `least_steps_before_spit` | a whole number | The fewest steps it takes before it next stops to spit; chance adds to it. |
| `spit_from` | a [Point](shared.md#point) | Where its gobs of spit leave it from its place, in pixels, facing right; mirrored across facing left. |
| `spit_speeds` | a list, each a whole number | How fast each gob of spit sets off across, in pixels an update. |
| `spit_rise` | a whole number | The speed down its gobs of spit start with, in pixels an update; up, where less than nothing. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | The box about its place what it drops is scattered in. |

## GlassStageData

One stage of the breaking of Mother Brain's glass.

| Value | Written as | What it is |
| --- | --- | --- |
| `patch` | text | The patch shown at it. |
| `cells` | a list, each a [Point](shared.md#point) | The cells of the glass it shows broken. |
| `hits` | a whole number | How many hits it takes. |
| `first` | a list, each a whole number; may be left out | The shards that burst first at it; none when not given. |
| `second` | a list, each a whole number; may be left out | The shards that burst second at it; none when not given. |

## HealthShadeData

The shade a boss is shown in below a health.

| Value | Written as | What it is |
| --- | --- | --- |
| `below` | a whole number | The health it is shown below. |
| `shade` | text | The shade's name. |

## KraidBackdropFadesData

The fades of Kraid's backdrop.

| Value | Written as | What it is |
| --- | --- | --- |
| `growing` | a list, each an object, each name with an object, each name with text | Its fade as he grows. |
| `dying` | a list, each an object, each name with an object, each name with text | Its fade as he dies. |
| `dying_before_grown` | a list, each an object, each name with an object, each name with text | Its fade as he dies before he has grown. |
| `sunk` | a list, each an object, each name with an object, each name with text | Its fade once he has sunk. |

## KraidEdgeData

A row of Kraid's body's edge.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The height it holds from. |
| `left` | a whole number | Where the edge lies across. |

## KraidEyeColoursData

The colours of Kraid's eyes.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictured` | a list, each text | The colours of his eyes as pictured, each six hexadecimal digits. |
| `hurt` | a list, each text | The colours of his eyes hurt. |
| `steps` | a list, each a whole number | The steps of a channel of colour, from the darkest to the brightest. |

## KraidFlashStepData

One step of Kraid's flash on being hurt.

| Value | Written as | What it is |
| --- | --- | --- |
| `hurt` | true or false | Whether he is shown hurt in it. |
| `updates` | a whole number | How many updates it lasts. |

## KraidHurtColoursData

Kraid's colours as he is hit in the mouth.

| Value | Written as | What it is |
| --- | --- | --- |
| `body` | an object, each name with an object, each name with text | The colours of his body. |
| `parts` | an object, each name with an object, each name with text | The colours of his parts. |

## KraidHurtFlashData

Kraid's flash on being hurt.

| Value | Written as | What it is |
| --- | --- | --- |
| `wait` | a whole number | How many updates pass before it. |
| `steps` | a list, each a [KraidFlashStepData](#kraidflashstepdata) | Its steps. |

## KraidLedgeData

A ledge of Kraid's body that a nail can land on.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | a whole number | How far down its top lies from Kraid's place. |
| `left` | a whole number | How far across its left end lies from Kraid's place. |

## KraidLintValues

What the data file of a kraid lint gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `emerge_pixels` | a whole number | How far it pushes out of the belly before it gathers, in pixels. |
| `charge_updates` | a whole number | How many updates it gathers for. |
| `fire_speed` | a number | How fast it flies, as a number of pixels an update. |
| `harmless_x` | a whole number | Left of here, in the room's pixels, it can no longer hurt. |
| `return_x` | a whole number | Left of here it is gone, to be loaded again. |
| `reload_updates` | a whole number | How many updates pass before a fired one comes out again. |
| `fire_sound` | text | The sound of its firing, by name. |
| `point_x` | a whole number | How far its point lies from its place, in pixels; left, when less than nothing. |
| `point_above` | a whole number | How far above its height its point begins, in pixels. |
| `point_height` | a whole number | How tall its point is, in pixels. |
| `knock_past_half_samus` | a whole number | How far past half her own width its point knocks Samus to the left, in pixels. |

## KraidNailValues

What the data file of a kraid nail gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `launch_delay` | a whole number | How many updates one that follows another waits before it sets off. |
| `below_arm` | a whole number | How far below Kraid's arm it sets off from, in pixels. |
| `launch_reach` | a whole number | How far left of Kraid's place it sets off from beside the body, in pixels, before it is put on a block's edge. |
| `past_ledges_left` | a whole number | The left edge of Kraid's body that turns back one above every ledge, from Kraid's place, in pixels. |
| `flight_speed` | a whole number | How fast it flies each way, in pixels an update. |
| `spike_passed_x` | a whole number | One that starts from the far left waits there until the top spike is at or right of here, in the room's pixels. |
| `second_death_effect` | text | The effect of the second death the cartridge gives one a blow of Samus's own body has killed while another is to follow it. |
| `ledges` | a list, each a [KraidLedgeData](#kraidledgedata) | The ledges of Kraid's body it can land on; at least one. |

## KraidRockData

A rock of the ceiling that crumbles as Kraid rises.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | Where it lies across. |
| `crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | Its crumbling. |
| `also` | a list, each a [PatchSequenceData](shared.md#patchsequencedata); may be left out | The crumblings made with it; none when not given. |

## KraidRockValues

What the data file of a kraid rock gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `drift` | a number | The speed across to the right it gains each update; nothing for one that falls straight. |
| `drift_limit` | a number | The speed to the right at which its drift starts over, flying left as fast. |

## KraidShadeData

Kraid's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health they are shown from. |
| `body` | an object, each name with an object, each name with text | The colours of his body. |
| `parts` | an object, each name with an object, each name with text | The colours of his parts. |
| `eyes` | a list, each text | The colours of his eyes. |

## KraidSinkCrumbleData

A crumbling of the floor as Kraid sinks.

| Value | Written as | What it is |
| --- | --- | --- |
| `y` | a whole number | The height it is made at. |
| `x` | a whole number | Where it lies across. |
| `crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The crumbling. |

## KraidSpitData

Kraid's spit.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it leaves him. |
| `y` | a whole number | How far down it leaves him. |
| `rise` | a [Pixels](shared.md#pixels) | Its speed up. |
| `speeds` | a list, each a [Pixels](shared.md#pixels) | The eight speeds across its roll of eight picks from. |

## KraidValues

What the data file of a kraid gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `rise_wait_updates` | a whole number | How many updates it waits under the floor. |
| `lunge_delay_updates` | a whole number | How many updates pass between its lunges. |
| `thinking_step_updates` | a whole number | How many updates each step of its thinking lasts; chance says how many steps. |
| `spit_cadence_updates` | a whole number | How many updates apart the rocks leave its wide-open mouth. |
| `backdrop_fade_steps` | a whole number | How many steps the room's backdrop takes to fade. |
| `death_drops` | a whole number | How many things it drops when it has sunk. |
| `dud_effect` | text | The effect of a shot that does it no harm, by the data file of its timeline. |
| `big_dud_effect` | text | The effect of a super missile or a power bomb that does it no harm. |
| `mouth_dud_effect` | text | The effect of a shot in its mouth that does it no harm, by the data file of its timeline. |
| `dud_sound` | text | The sound of a shot that does it no harm, by name. |
| `rock_sound` | text | The sound of a rock flying, and of its rumbling as it sinks, by name. |
| `head_poses` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The poses of his head's colliders, each by its name. |
| `arm_poses` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The poses of his arm's colliders, each by its name. |
| `foot_poses` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The poses of his foot's colliders, each by its name. |
| `eye_colours` | a [KraidEyeColoursData](#kraideyecoloursdata) | The colours of his eyes. |
| `health_shades` | a list, each a [KraidShadeData](#kraidshadedata) | His colours from each health down; at least one. |
| `mouth_hit_colours` | a [KraidHurtColoursData](#kraidhurtcoloursdata) | His colours as he is hit in the mouth. |
| `death_colours` | an object, each name with an object, each name with text | His colours as he dies. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What his death scatters. |
| `backdrop_fades` | a [KraidBackdropFadesData](#kraidbackdropfadesdata) | The fades of his backdrop. |
| `hurt_flash` | a [KraidHurtFlashData](#kraidhurtflashdata) | His flash on being hurt. |
| `spit` | a [KraidSpitData](#kraidspitdata) | His spit. |
| `death_spikes` | a [PatchSequenceData](shared.md#patchsequencedata) | The spikes that show as he dies. |
| `body_edge` | a list, each a [KraidEdgeData](#kraidedgedata) | The rows of his body's edge; at least one. |
| `ceiling_rocks` | a list, each a [KraidRockData](#kraidrockdata) | The rocks of the ceiling that crumble as he rises. |
| `sink_crumbles` | a list, each a [KraidSinkCrumbleData](#kraidsinkcrumbledata) | The crumblings of the floor as he sinks. |
| `walks` | a list, each a [KraidWalksData](#kraidwalksdata) | The walks he may take, by the place they start at. |
| `eye_glow_strength` | a number | How strongly his eyes glow on themselves, the world's dark undone. |
| `eye_light_strength` | a number | How strongly his eyes' light falls about them at their brightest. |
| `eye_light_height` | a number | How high his eyes' light stands over what it lights, in pixels. |
| `eye_light_reach` | a number | How far his eyes' softened shape is spread past its own size, for their light. |
| `charged_shot_mouth_openings` | a whole number | How many times its mouth opens for a charged shot at its body. |
| `samus_knock` | a [Point](shared.md#point) | How far its arm, and its body as it pushes her out, knock Samus, in pixels: across and down. |
| `arm_place` | a [Point](shared.md#point) | Where its arm is from its place, in pixels. |
| `foot_place` | a [Point](shared.md#point) | Where its foot is from its place, in pixels, before its timeline moves it. |
| `health_parts` | a whole number | How many parts the health it begins with is cut into, by which it grows and its arm slows. |
| `arm_slows_below_parts` | a whole number | Below how many of those parts of its health the swing of its arm slows. |
| `grows_below_parts` | a whole number | Below how many of those parts of its health it rises to its full height. |
| `stride_pixels` | a whole number | How far a step of its foot carries it across, in pixels. |
| `body_lift_pixels` | a whole number | How far its body rises and falls with a step, in pixels. |
| `footfall_shake_strength` | a whole number | How strongly the room shakes as its body comes down on a step. |
| `footfall_shake_updates` | a whole number | How many updates the room shakes as its body comes down on a step. |
| `pushed_out_past_x` | a whole number | At or right of here, in the room's pixels, Samus is moved left as its body pushes her out. |
| `push_out_across` | a whole number | How far left its body moves Samus as it pushes her out, in pixels. |
| `push_out_up` | a whole number | How far up its body moves Samus as it pushes her out, in pixels. |
| `sunk_ejection_limit_y` | a whole number | Sunk in the floor, how high Samus can be pushed up out of its body: no higher than this, in the room's pixels. |
| `grown_ejection_limit_y` | a whole number | Grown, how high Samus can be pushed up out of its body: no higher than this, in the room's pixels. |
| `rise_shake_strength` | a whole number | How strongly the room shakes as it rises out of the floor. |
| `rise_shake_updates` | a whole number | How many updates the room shakes as it rises out of the floor. |
| `rise_holds_samus_left_of` | a whole number | At or right of here, in the room's pixels, Samus is held back while it rises. |
| `slow_rocks_updates` | a whole number | How many updates rocks fly up at their slow pace as its rise begins. |
| `slow_rock_every` | a whole number | On every how manieth of those updates a rock flies up. |
| `fast_rocks_updates` | a whole number | How many updates rocks then fly up at their fast pace, before its body comes up. |
| `fast_rock_every` | a whole number | On every how manieth of those updates a rock flies up. |
| `rise_speed` | a number | How fast its body comes up out of the floor, as a number of pixels an update. |
| `rising_rock_y` | a whole number | How far down the room the rocks that fly up out of the floor start, in pixels. |
| `rising_rock_rise` | a whole number | The speed down those rocks start with, in pixels an update; up, where less than nothing. |
| `thinking_steps_for_none` | a whole number | How many steps it thinks for when chance gives none. |
| `mouth_reopen_wait_updates` | a whole number | How many updates it waits, hit in the mouth with openings yet to come, before its eye glows again. |
| `lunge_hold_updates` | a whole number | How many updates it stands where its lunge has carried it before it backs off. |
| `growth_wait_updates` | a whole number | How many updates pass, an eighth of its health gone, before it rises to its full height. |
| `growth_shake_strength` | a whole number | How strongly the room shakes as it rises to its full height. |
| `growth_shake_updates` | a whole number | How many updates the room shakes as it rises to its full height. |
| `growth_pixels` | a whole number | How far it rises each update as it grows, in pixels. |
| `growth_rock_every` | a whole number | On every how manieth update a rock flies up out of the floor as it grows. |
| `ceiling_rock_every_pixels` | a whole number | At every how manieth pixel of its height a piece of the ceiling breaks as it grows. |
| `ceiling_rock_fall` | a number | The slowest a rock of the ceiling starts to fall, as a number of pixels an update; chance adds to it. |
| `ceiling_rock_y` | a whole number | How far down the room the rocks of the ceiling fall from, in pixels. |
| `walk_start_wait_updates` | a whole number | Grown, how many updates it stands where its walks begin before its first walk. |
| `first_walk_to` | a whole number | How far across the room its first walk ends, in pixels. |
| `first_walk_think_updates` | a whole number | How many updates it thinks once its first walk is done. |
| `walks_elsewhere_from` | a whole number | The place whose walks are taken where it stands at none its walks are given from, in pixels across the room. |
| `sink_first_sound_updates` | a whole number | How many updates after it starts to sink its sinking is first heard. |
| `sink_sound_updates` | a whole number | How many updates apart its sinking is heard after that. |
| `sink_shake_strength` | a whole number | How strongly the room shakes as it sinks. |
| `sink_shake_updates` | a whole number | How many updates the room shakes as it sinks. |
| `sink_pixels` | a whole number | How far it sinks each update, in pixels. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | The box of the room what it drops is scattered about in. |
| `sunk_wait_updates` | a whole number | How many updates pass in the dark once it has sunk, before the room comes back. |

## KraidWalkData

A walk Kraid may take from a place.

| Value | Written as | What it is |
| --- | --- | --- |
| `weight` | a whole number | How likely it is beside the others. |
| `to` | a whole number | Where it ends. |
| `updates` | a whole number | How many updates it takes. |

## KraidWalksData

The walks Kraid may take from a place.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The place. |
| `to` | a list, each a [KraidWalkData](#kraidwalkdata) | The walks. |

## LiquidMotionData

One motion of a room's liquid.

| Value | Written as | What it is |
| --- | --- | --- |
| `height` | a whole number | The height it heads for. |
| `speed` | a [Pixels](shared.md#pixels) | How fast it moves. |
| `delay` | a whole number | How many updates pass before it moves. |

## LiquidMotionsData

The rise and drain of a room's liquid.

| Value | Written as | What it is |
| --- | --- | --- |
| `rise` | a [LiquidMotionData](#liquidmotiondata) | Its rise. |
| `drain` | a [LiquidMotionData](#liquidmotiondata) | Its drain. |

## MotherBrainBabyColoursData

The colours of the baby Metroid at Mother Brain.

| Value | Written as | What it is |
| --- | --- | --- |
| `arrived` | an object, each name with an object, each name with text | Its colours once it has come. |
| `fade` | a list, each an object, each name with an object, each name with text | The steps of its colours fading as it dies, in order. |

## MotherBrainBabyLegData

One place on the way Mother Brain's baby takes to Samus.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across the room the place is, in pixels. |
| `y` | a whole number | How far down the room the place is, in pixels. |
| `kick` | a [Pixels](shared.md#pixels) | What turns it about when it strays out of view on the way there, in pixels an update. |

## MotherBrainBabyValues

What the data file of a mother brain baby gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `cry_sound` | text | Its cry. |
| `remorse_cry_sound` | text | The cry it gives now and then as it comes to Samus. |
| `death_sound` | text | The sound of its death. |
| `heal_sound` | text | The sound of the energy it gives Samus. |
| `explosion_sound` | text | The sound of the blasts of its death. |
| `dust_effect` | text | The effect of the dust it leaves as it lets go of Mother Brain. |
| `explosion_effect` | text | The effect of the blasts of its death. |
| `shielding_health` | a whole number | How much of Mother Brain's rings it can take while it shields Samus. |
| `route` | a list, each a [MotherBrainBabyLegData](#motherbrainbabylegdata) | The way it takes to Samus, a place after another. |
| `release_dust` | a list, each a [Point](shared.md#point) | Where the dust of its letting go is left, from Mother Brain's head. |
| `death_blast_every` | a whole number | How many updates pass from one blast of its death to the next. |
| `death_scatter` | a list, each a [Point](shared.md#point) | Where it bursts as it dies, from its own place, taken in turn. |
| `on_her_head` | a [Point](shared.md#point) | Where it sits on Mother Brain's head, from the head's place. |
| `on_samus` | a [Point](shared.md#point) | Where it sits on Samus, from her place. |
| `gentle_kick` | a [Pixels](shared.md#pixels) | What turns it about a little when it strays out of view, and the speed it gains each update as it settles on Samus, in pixels an update. |
| `hard_kick` | a [Pixels](shared.md#pixels) | What turns it about at once when it strays out of view, in pixels an update. |
| `reach` | a whole number | How far it reaches from its middle, across and down, in pixels. |
| `colours` | a [MotherBrainBabyColoursData](#motherbrainbabycoloursdata) | Its colours as it comes and as it dies. |
| `arrival_wait_updates` | a whole number | How many updates it waits out of view before it swoops in. |
| `ring_shake_updates` | a whole number | How many updates a ring that strikes it shakes it. |
| `ring_flash_updates` | a whole number | How many updates a ring that strikes it flashes it. |
| `fades_below` | a whole number | How far down the room it must have sunk to fade to black, in pixels. |
| `fade_step_updates` | a whole number | How many updates each step of its fade to black takes. |
| `drawn_gently` | a whole number | How gently it is drawn toward a place it flies to: its pull is its distance from the place over this. |
| `near_enough` | a whole number | How far past its own reach a place it flies to may lie for it to be there, in pixels. |
| `stare_left_of_samus` | a whole number | How far left of Samus it rises over her before its last charge, in pixels. |
| `stare_y` | a whole number | How far down the room it rises to over Samus, in pixels. |
| `right_edge` | a [Point](shared.md#point) | Where it flies to at the room's right edge before its last charge. |
| `charge_start` | a [Point](shared.md#point) | Where its last charge starts. |
| `charge_health` | a whole number | How much of Mother Brain's rings it can take in its last charge. |
| `charge_aim` | a [Point](shared.md#point) | Where it sets off toward as its last charge begins. |
| `charge_aim_draw` | a whole number | How gently it is drawn toward where its last charge sets off for. |
| `charge_at_head` | a [Point](shared.md#point) | Where it charges at, from Mother Brain's head. |
| `charge_draw` | a whole number | How gently it is drawn toward her head as it charges. |
| `fatal_blow_updates` | a whole number | How many updates it shakes where it was struck its last. |
| `fatal_blow_lift` | a [Pixels](shared.md#pixels) | The speed up it gains each update it shakes where it was struck, in pixels an update. |
| `before_theme_updates` | a whole number | How many updates it sinks before the music that plays for Samus is asked for. |
| `before_samus_held_updates` | a whole number | How many updates more pass before Samus is held still. |
| `sink_drag` | a [Pixels](shared.md#pixels) | The speed across it loses each update as it sinks, in pixels an update. |
| `sink_gravity` | a [Pixels](shared.md#pixels) | The speed down it gains each update as it sinks, in pixels an update. |
| `after_fade_updates` | a whole number | How many updates pass once it has faded from sight. |
| `glow_updates` | a whole number | How many updates more Samus glows on before the room's lights come back. |
| `swoop_speed_step` | a [Pixels](shared.md#pixels) | How much its speed changes each update as it swoops in, in pixels an update. |
| `swoop_heading` | a whole number | The way it swoops in at first, in 256ths of a turn from straight down toward the right. |
| `swoop_speed` | a [Pixels](shared.md#pixels) | How fast it swoops in at first, in pixels an update. |
| `curve_updates` | a whole number | How many updates it curves slowly as it swoops in. |
| `curve_turn` | a whole number | How much its slow curve turns it each update, in 256ths of a 256th of a turn. |
| `curve_heading` | a whole number | The heading its slow curve turns it no further than, in 256ths of a turn. |
| `curve_speed` | a [Pixels](shared.md#pixels) | The speed its slow curve moves it toward, in pixels an update. |
| `face_updates` | a whole number | How many updates at most it curves hard up toward Mother Brain's head. |
| `face_turn` | a whole number | How much its hard curve turns it each update, in 256ths of a 256th of a turn. |
| `face_heading` | a whole number | The heading its hard curve turns it no further than, in 256ths of a turn. |
| `face_speed` | a [Pixels](shared.md#pixels) | The speed its hard curve moves it toward, in pixels an update. |
| `on_head_near_enough` | a whole number | How far past its own reach its place on her head may lie for it to have latched on, in pixels. |
| `head_closing_gain` | a [Pixels](shared.md#pixels) | The speed it gains each update as it closes the last of the way to her head, in pixels an update. |
| `holds_on_updates` | a whole number | How many updates it holds on to her once she is lifeless. |
| `let_go_updates` | a whole number | How many updates pass before it lets go of her with its dust. |
| `remorse_cry_chance` | a whole number | On its way to Samus it cries when the number drawn, of 4096, is this or more. |
| `heal_sound_from_energy` | a whole number | The energy Samus must have for the sound of its healing to be heard. |
| `heal_sound_every` | a whole number | How many of the enemies' turns pass between the sounds of its healing. |
| `heal_each_update` | a whole number | The energy it gives Samus each update. |
| `last_health` | a whole number | How much of Mother Brain's rings it can take once it has let go of Samus. |
| `glow_when_within` | a whole number | How far above Samus it may still be for her to begin to glow, in pixels. |
| `glow_slowing` | a whole number | How much nearer each update brings her glow to holding each colour an update longer, in 256ths. |
| `glow_slowest` | a whole number | The most updates her glow comes to hold each colour. |

## MotherBrainBombValues

What the data file of a mother brain bomb gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `flare` | text | The data file of the shot of the fire it leaves. |
| `flame_damage` | a whole number | The damage the flames of the fire it leaves deal: that of the fire of its room's area. |
| `dust_effect` | text | The effect it leaves when one of Samus's bombs destroys it. |
| `explosion_effect` | text | The effect of its burst. |
| `explosion_sound` | text | The sound of its burst. |
| `floor` | a whole number | How far down the room the floor it bounces on is. |
| `right_wall` | a whole number | How far across the room the wall it turns back at is. |
| `fall_acceleration` | a [Pixels](shared.md#pixels) | The speed down it gains each update of its first fall. |
| `fall_drag` | a [Pixels](shared.md#pixels) | The speed across it loses each update of its first fall. |
| `bounce_rise` | a [Pixels](shared.md#pixels) | The speed down each bounce starts with, which is up. |
| `bounce_speed` | a [Pixels](shared.md#pixels) | The speed across of every bounce, whichever way it goes. |
| `bounce_gravities` | a list, each a [Pixels](shared.md#pixels) | How hard each bounce in turn is pulled back down; after the last it bursts. |

## MotherBrainCeilingPipeValues

What the data file of a mother brain ceiling pipe gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `floor` | a whole number | How far down the room it ends, in pixels. |

## MotherBrainColoursData

Mother Brain's colours as her fight changes them.

| Value | Written as | What it is |
| --- | --- | --- |
| `phase_two` | an object, each name with an object, each name with text | Her colours in her second phase. |
| `fake_death_to_grey` | a list, each an object, each name with an object, each name with text | The steps of her going grey in her seeming death. |
| `fake_death_from_grey` | a list, each an object, each name with an object, each name with text | The steps of her coming back from grey after her seeming death. |
| `rainbow` | a list, each an object, each name with an object, each name with text | The steps of her rainbow. |
| `drained_rainbow` | a whole number | The step of her rainbow left after her beam runs out. |
| `restored` | an object, each name with an object, each name with text | Her colours restored. |
| `to_grey` | a list, each an object, each name with an object, each name with text | The steps of her going grey. |
| `from_grey` | a list, each an object, each name with an object, each name with text | The steps of her coming back from grey. |
| `health` | a list, each a [MotherBrainHealthColoursData](#motherbrainhealthcoloursdata) | Her colours of how hurt she is, the last holding all health down to none. |
| `death` | a list, each an object, each name with an object, each name with text | The steps of her death. |
| `corpse` | a list, each an object, each name with an object, each name with text | The steps of her corpse. |

## MotherBrainDroolValues

What the data file of a mother brain drool gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `floor` | a whole number | How far down the room the floor it splashes on is. |
| `release_drop` | a whole number | How far it drops as it lets go, in pixels. |
| `splash_rise` | a whole number | How far above where it lands its splash is shown, in pixels. |
| `splash_timeline` | text | The timeline of its splash, by its data file. |
| `gravity` | a [Pixels](shared.md#pixels) | The speed down it gains each update as it falls. |

## MotherBrainFlashData

The flash of Mother Brain's room as she seems to die.

| Value | Written as | What it is |
| --- | --- | --- |
| `images` | a list, each an object, each name with an object, each name with text | The images of the flash. |
| `image_updates` | a whole number | How many updates each image lasts. |
| `grey` | an object, each name with an object, each name with text | The room's colours grey. |

## MotherBrainGlassShardValues

What the data file of a mother brain glass shard gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `bottom` | a whole number | How far down the room it is gone, in pixels. |
| `sparkle_effect` | text | The effect of a sparkle it sheds, by the data file of its timeline. |
| `sparkle_spread` | a whole number | How many pixels across, and down, the places a sparkle may show at span: a power of two. |
| `sparkle_centre` | a whole number | How far into that span its own place lies, each way. |

## MotherBrainGlassValues

What the data file of a mother brain glass gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `shard_drop` | a whole number | How far below its place shards fly from, in pixels. |
| `shatter_sound` | text | The sound of a pane bursting, by name. |
| `burst_updates` | a whole number | How many updates pass between the two throws of shards of one burst. |
| `shatter_updates` | a whole number | How many updates the shattered tank shows before the glass is gone for good. |
| `shard_arcs` | a whole number | How many arcs of the turn it has a shard's shot for. |
| `stages` | a list, each a [GlassStageData](#glassstagedata) | The stages of its breaking, in order; the last of them bursts. |
| `shard_across_speed` | a whole number | The most speed across a shard is thrown with, in 256ths of a pixel an update. |
| `shard_down_speed` | a whole number | The most speed up or down a shard is thrown with, in 256ths of a pixel an update. |
| `shard_scatter` | a whole number | How far left of and above the place it is thrown from a shard may start, in pixels: chance moves it right and down from there. |

## MotherBrainHealthColoursData

Mother Brain's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `least` | a whole number | The least health they are shown at. |
| `colours` | an object, each name with an object, each name with text | The colours. |

## MotherBrainLightsData

The lights of Mother Brain's room.

| Value | Written as | What it is |
| --- | --- | --- |
| `out` | an object, each name with an object, each name with text | Its colours with the lights out. |
| `back` | a list, each an object, each name with an object, each name with text | The steps of the lights coming back. |

## MotherBrainRingValues

What the data file of a mother brain ring gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `mouth_updates` | a whole number | How many updates it sits at her mouth. |
| `top` | a whole number | How far down the room the fighting floor's top is; a ring above it bursts. |
| `floor` | a whole number | How far down the room the fighting floor is; a ring at or below it bursts. |
| `view_right` | a whole number | How far across the view a ring may go before it bursts. |
| `burst_shake_strength` | a whole number | How hard a ring that bursts at the edge of the fighting floor shakes the room. |
| `burst_shake_updates` | a whole number | How many updates a ring that bursts at the edge of the fighting floor shakes the room. |

## MotherBrainStaggerData

One stage of Mother Brain's stagger as the Metroid drains her: how she walks, how fast her neck turns, and how long she then pauses.

| Value | Written as | What it is |
| --- | --- | --- |
| `speed` | text | How fast she steps, as the walks are named: "really_fast" through "really_slow". |
| `neck_turn` | a whole number | How fast her neck turns, in 256ths of a step of angle an update. |
| `pause` | a whole number | How many updates she pauses at the end of it. |
| `forward` | true or false | Whether she staggers forward, or back. |
| `beam_runs_out` | true or false | Whether her beam gives out as it begins. |

## MotherBrainTurretBulletValues

What the data file of a mother brain turret bullet gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `smoke_timeline` | text | The timeline of the smoke it becomes when it is shot or touches Samus. |

## MotherBrainTurretValues

What the data file of a mother brain turret gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `least_turn_wait` | a whole number | The least number of updates between one turn and the next; chance may make it up to 255. |
| `least_fire_wait` | a whole number | The least number of updates between one shot and the next; chance may make it up to 255. |
| `smoke_effect` | text | The effect it leaves when it is put out, by the data file of its timeline. |
| `view_across` | a whole number | How far right of its place the point lies that must be in view for it to turn and fire. |
| `view_down` | a whole number | How far below its place that point lies. |
| `view_width` | a whole number | How far from the view's left edge that point may lie. |
| `view_height` | a whole number | How far from the view's top that point may lie. |
| `muzzles` | a list, each a [Point](shared.md#point) | Where its shots leave it for each of the eight ways it can point, from its place. |

## MotherBrainValues

What the data file of a mother brain gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `first_phase_health` | a whole number | Her health in the tank. |
| `second_phase_health` | a whole number | Her health once she has her body. |
| `third_phase_health` | a whole number | Her health once she has come back to life. |
| `full_strength_health` | a whole number | At or above this health, with her body, she mostly walks and only now and then attacks. |
| `explosion_sound` | text | The sound of one of her blasts, by name. |
| `dust_effect` | text | The effects she leaves, by the data files of their timelines: small dust, a small blast, smoke, a big blast. |
| `explosion_effect` | text | The effect of a small blast. |
| `smoke_effect` | text | The effect of smoke. |
| `big_explosion_effect` | text | The effect of a big blast. |
| `big_dust_effect` | text | The effect of the bigger dust her rising throws up as often as not. |
| `fake_death_grey_step_updates` | a whole number | How many updates each step of a change of her colours takes when she seems to die. |
| `from_grey_step_updates` | a whole number | How many updates each step of her colours coming back takes. |
| `ascent_dust_sound` | text | The sound of the dust of her rising, by name. |
| `rainbow_beam_sound` | text | The sound of her great beam while it fires, by name. |
| `rainbow_beam_stop_sound` | text | The sound that takes the place of her great beam's when it stops. |
| `charge_stop_sound` | text | The sound that takes the place of her gathering her beam when she has gathered it. |
| `attack_cry_sound` | text | Her cry as she attacks the giant Metroid. |
| `samus_stands_energy` | a whole number | With at least this much energy Samus can get up after the beam. |
| `finish_off_energy` | a whole number | With less than this much energy after the beam, she is finished off rather than fired on again. |
| `drained_grey_step_updates` | a whole number | How many updates each step of her colours takes as she is drained grey and as she comes back. |
| `hand_beam_sound` | text | The sound of the beam from her hand. |
| `laser_sound` | text | The sound of the laser from her eye. |
| `charge_sound` | text | The sound of her gathering her great beam. |
| `small_breath_effect` | text | The effect of the little breath at her mouth, by the data file of its timeline. |
| `big_breath_effect` | text | The effect of the big breath at her mouth. |
| `corpse_dust_effect` | text | The effect of the dust her corpse crumbles into. |
| `corpse_dust_sound` | text | The sound of her corpse crumbling. |
| `door_fragment_effect` | text | The effect that shows a piece thrown from the way out. |
| `contacts` | an object, each name with a list, each a [EdgesData](shared.md#edgesdata) | The boxes each part of her touches with, by the part, each by its edges. |
| `shapes` | an object, each name with a [ColliderPoseData](shared.md#colliderposedata) | The shapes of her colliders, each by its name. |
| `colours` | a [MotherBrainColoursData](#motherbraincoloursdata) | Her colours as her fight changes them. |
| `room_lights` | a [MotherBrainLightsData](#motherbrainlightsdata) | The lights of her room. |
| `liquid` | a [LiquidMotionsData](#liquidmotionsdata) | The rise and drain of her room's liquid. |
| `tube_drops` | a list, each a [TubeDropData](#tubedropdata) | The drops of her room's tubes as she seems to die. |
| `fake_death_explosions` | a list, each a [Point](shared.md#point) | Where the explosions of her seeming death are shown. |
| `ascent_dust` | a list, each a [Point](shared.md#point) | Where the dust of her ascent is shown. |
| `sealed_wall_dust` | a list, each a [Point](shared.md#point) | Where the dust of the sealed wall is shown. |
| `sealed_wall_patches` | a list, each text | The patches of the sealed wall. |
| `mural_patches` | a list, each text | The patches of the mural. |
| `ceiling_patch` | text | The patch of the ceiling. |
| `room_flash` | a [MotherBrainFlashData](#motherbrainflashdata) | The flash of her room as she seems to die. |
| `rainbow_explosions` | a list, each a [Point](shared.md#point) | Where the explosions of her rainbow beam are shown, from her place. |
| `death_explosions` | a list, each a list, each a [Point](shared.md#point) | The groups of four places the explosions of her death are shown at, from her place. |
| `escape_door_dust` | a list, each a [Point](shared.md#point) | Where the dust of the escape door is shown. |
| `escape_door_fragments` | a list, each a [DoorFragmentData](#doorfragmentdata) | The fragments of the escape door. |
| `escape_door_change` | a [PatchSequenceData](shared.md#patchsequencedata) | The change of the escape door. |
| `neck_lower_lengths` | a list, each a whole number | How far along the lower part of her neck each of its three joints lies from her shoulder, in pixels. |
| `neck_upper_lengths` | a list, each a whole number | How far along the upper part of her neck each of its two joints lies from the lower part's end, in pixels. |
| `neck_steady` | a whole number | How fast her neck turns before anything sets it, and after her laser. |
| `mouth_from_head` | a [Point](shared.md#point) | Where her mouth is from her head: where her rings leave her. |
| `fake_death_blast_every` | a whole number | How many updates pass from one blast of her seeming death to the next. |
| `beam_blast_every` | a whole number | How many updates pass from one blast along her great beam to the next. |
| `beam_lamps_at` | a list, each a number | How far along the great beam from her mouth the lamps that throw its light stand, in pixels. |
| `beam_lamp_energy` | a number | How strong each of the great beam's lamps is, at the full share of light given. |
| `beam_covers` | a number | How much of what lies behind the great beam its colour covers, of 1. |
| `beam_narrowest_lamp` | a number | The narrowest a lamp of the great beam's light is spread, in pixels across, where the beam is no wider than a line. |
| `beam_light_throw` | a number | How far past the great beam's own width its light is thrown, as a share of that width. |
| `fragment_flight_updates` | a whole number | How many updates a piece of the way out flies before it ends in dust. |
| `neck_slow` | a whole number | How fast her neck turns at its slowest, in 256ths of a step of angle an update, as all its speeds are. |
| `neck_rising` | a whole number | How fast her neck turns as she rises. |
| `neck_quick` | a whole number | How fast her neck turns when it turns quickly. |
| `neck_fast` | a whole number | How fast her neck turns when it turns fast. |
| `neck_taken_aback` | a whole number | How fast her neck turns as she is taken aback. |
| `neck_recoil` | a whole number | How fast her neck turns as her head recoils. |
| `neck_dying_drool` | a whole number | The speed of her neck's turning from which her drool is that of her dying. |
| `drool_mouth_points` | a list, each a [Point](shared.md#point) | The points of her mouth her drool hangs from, from her head, taken in turn; at least one. |
| `neck_bobbing` | a whole number | How fast her neck turns as it bobs in her last form. |
| `most_brain_switches` | a whole number | How many times in one update her brain's timelines may start one another before that is taken for a mistake in them. |
| `staggers` | a list, each a [MotherBrainStaggerData](#motherbrainstaggerdata) | The stages of her stagger as the Metroid drains her, in order: each speed forward and then back, slower and slower. |
| `beam_wall_x` | a whole number | How far across the room Samus is thrown to and held by the great beam, in pixels. |
| `beam_ceiling` | a whole number | The highest the great beam holds Samus, in the room's pixels. |
| `beam_floor` | a whole number | The lowest the great beam holds Samus, in the room's pixels. |
| `beam_middle_y` | a whole number | The height the great beam draws Samus toward, in the room's pixels. |
| `beam_narrowest` | a whole number | The narrowest the great beam gets, in halves of a step of angle. |
| `beam_widest` | a whole number | The widest the great beam gets, in halves of a step of angle. |
| `beam_widening` | a whole number | How fast the great beam widens, in halves of a step of angle an update. |
| `top_tube_dust_below` | a whole number | How far below a pipe from the top its dust shows as it starts to fall, in pixels. |
| `tube_smoke_across` | a list, each a whole number | How far from a falling pipe's middle each puff of its dust is left, in pixels right, the places taken in turn. |
| `hyper_beam_cost` | a whole number | What a shot of the hyper beam costs her advance. |
| `corpse_rows` | a whole number | How many rows of her corpse crumble away. |
| `shot_walk_cost` | a whole number | What a shot at her head that is no missile takes off her advance. |
| `footfall_shake_strength` | a whole number | How hard a footfall of hers shakes the room. |
| `footfall_shake_updates` | a whole number | How many updates a footfall of hers shakes the room. |
| `fake_death_samus_x` | a whole number | How far across the room Samus must have come short of for her to seem to die, in pixels. |
| `head_from_neck` | a [Point](shared.md#point) | Where her head is, from the last joint of her neck. |
| `breath_from_head` | a [Point](shared.md#point) | Where her breath is left, from her head. |
| `neck_lower_bob_lowest` | a whole number | The angle the lower part of her neck bobs down to, in steps of angle. |
| `neck_lower_bob_highest` | a whole number | The angle the lower part of her neck bobs up to, in steps of angle. |
| `neck_lower_lowered` | a whole number | The angle the lower part of her neck is lowered to, in steps of angle. |
| `neck_lower_raised` | a whole number | The angle the lower part of her neck is raised to, in steps of angle. |
| `neck_bob_ceiling` | a whole number | How far down the room her head must be for the lower part of her neck to bob up, in pixels. |
| `neck_upper_lead` | a whole number | How far past the lower part of her neck the upper part turns up at most, in steps of angle. |
| `neck_upper_bob_lowest` | a whole number | The angle the upper part of her neck bobs down to, in steps of angle. |
| `neck_upper_lowered` | a whole number | The angle the upper part of her neck is lowered to, in steps of angle. |
| `head_level_below` | a whole number | How far below her head the height lies that is measured against Samus, in pixels. |
| `shoulder_from_body` | a [Point](shared.md#point) | Where her neck begins, from her body. |
| `push_turns_back_above` | a whole number | How far down the room Samus must be short of for a push to turn her rise back, in pixels. |
| `body_front_across` | a whole number | How far right of her body its front is, past which her push hurts, in pixels. |
| `stretch_updates` | a whole number | How many updates she stretches her neck before her head bobs. |
| `stretch_bob_updates` | a whole number | How many updates her head bobs before she fights. |
| `laser_fired_updates` | a whole number | How many updates pass from her firing the laser until her head bobs again. |
| `attack_rest_updates` | a whole number | How many updates she rests after an attack. |
| `bomb_thrown_updates` | a whole number | How many updates she waits once she has begun to throw a bomb. |
| `laser_aim_updates` | a whole number | How many updates her head swings toward Samus before the laser. |
| `full_strength_attack_chance` | a whole number | At full strength she attacks when the number drawn, of 65536, is under this, and paces otherwise. |
| `worn_pace_chance` | a whole number | Worn down she paces when the number drawn, of 65536, is under this. |
| `worn_attack_chance` | a whole number | Worn down she attacks when the number drawn, of 65536, is this or more; between the two she fires from her hand. |
| `walk_credit_start` | a whole number | What her advance begins again at once it is spent. |
| `back_wall_x` | a whole number | How far across the room she must be to step back, in pixels. |
| `pace_credit` | a whole number | What each turn of thought earns her toward a step forward. |
| `walk_credit_for_step` | a whole number | What her advance must reach for her to step forward. |
| `pace_step_chance` | a whole number | She steps forward unearned when the number drawn, of 4096, is this or more. |
| `walk_credit_after_step` | a whole number | What a step forward leaves of her advance. |
| `front_wall_x` | a whole number | How far across the room she comes forward at most, in pixels. |
| `airborne_rings_chance` | a whole number | With Samus in the air she fires rings when the number drawn, of 256, is this or more, and the laser otherwise. |
| `bomb_chance` | a whole number | With Samus on the ground she throws a bomb when the number drawn, of 256, is this or more and none of hers is bouncing. |
| `level_within` | a whole number | How near her head's height Samus must be to count as level with it, in pixels. |
| `level_neutral_chance` | a whole number | Level with Samus she does nothing when the number drawn, of 256, is under this. |
| `level_rings_chance` | a whole number | Level with Samus she fires rings when the number drawn, of 256, is under this. |
| `level_laser_chance` | a whole number | Level with Samus she fires the laser when the number drawn, of 256, is under this, and throws a bomb otherwise. |
| `even_choice_span` | a whole number | How much of the number drawn, of 256, each of her four attacks takes when Samus is not level with her. |
| `bomb_back_off_chance` | a whole number | Before a bomb she backs off when the number drawn, of 65536, is under this. |
| `bomb_short_back_off_chance` | a whole number | Before a bomb she backs off the shorter way when the number drawn, of 65536, is under this. |
| `bomb_short_back_off_x` | a whole number | How far across the room she backs off to the shorter way, in pixels. |
| `bomb_long_back_off_x` | a whole number | How far across the room she backs off to the longer way, in pixels. |
| `back_of_room_x` | a whole number | How far across the room the back of it is, which she backs off to, in pixels. |
| `hand_from_body` | a [Point](shared.md#point) | Where the beam from her hand begins, from her body. |
| `hand_beam_top` | a whole number | How far down the room a piece of her hand's beam must lie not to blow up, in pixels. |
| `hand_beam_floor` | a whole number | How far down the room a piece of her hand's beam blows up from, in pixels. |
| `hand_beam_left` | a whole number | How far across the room a piece of her hand's beam must lie not to blow up, in pixels. |
| `hand_beam_right` | a whole number | How far across the room a piece of her hand's beam blows up from, in pixels. |
| `hand_beam_burst_shake_strength` | a whole number | How hard a piece of her hand's beam that blows up shakes the room. |
| `hand_beam_burst_shake_updates` | a whole number | How many updates a piece of her hand's beam that blows up shakes the room. |
| `brain_shake_updates` | a whole number | How many updates her brain shakes when her fight has it shake. |
| `eye_from_head` | a [Point](shared.md#point) | Where her eye is, from her head: her laser leaves it and her great beam is aimed from it. |
| `bomb_from_head` | a [Point](shared.md#point) | Where a bomb leaves her, from her head. |
| `bomb_throw_across` | a [Pixels](shared.md#pixels) | The speed across a bomb is thrown with, in pixels an update. |
| `bomb_throw_down` | a [Pixels](shared.md#pixels) | The speed down a bomb is thrown with, in pixels an update. |
| `hold_look_chance` | a whole number | She holds her look a while before the next when the number drawn, of 16, is under this. |
| `late_hold_look_chance` | a whole number | Her damaged head holds its look when the number drawn, of 4096, is under this. |
| `drool_again_chance` | a whole number | Dying she drools again when the number drawn, of 4096, is this or more. |
| `ring_aim_lowest` | a whole number | The lowest angle she turns her rings to, in 256ths of a turn from straight down toward the right. |
| `ring_aim_highest` | a whole number | The highest angle she turns her rings to, short of which an aim is kept as it is. |
| `ring_aim_behind` | a whole number | The angle short of which an aim past the highest is taken as the highest; any other is taken as the lowest. |
| `sealed_pause_updates` | a whole number | How many updates pass from the wall shutting behind Samus until she is held still. |
| `locked_pause_updates` | a whole number | How many updates Samus is held still before the music stops. |
| `music_pause_updates` | a whole number | How many updates pass from the music stopping until Samus is let go. |
| `unlocked_pause_updates` | a whole number | How many updates pass from Samus being let go until the room flashes. |
| `fake_death_smoke_chance` | a whole number | A blast of her seeming death is only smoke when the number drawn, of 65536, is under this. |
| `tube_gravity` | a [Pixels](shared.md#pixels) | The speed down a falling pipe of her tank gains each update, in pixels an update. |
| `main_tube_hidden_below` | a whole number | How far down the room the pipe that carries her brain is no longer shown from, in pixels. |
| `brain_above_main_tube` | a whole number | How far above the pipe that carries it her brain rides, in pixels. |
| `brain_floor` | a whole number | How far down the room her brain rests on the floor, in pixels. |
| `tube_smoke_every` | a whole number | How many updates pass between the puffs of dust a falling pipe trails. |
| `tube_smoke_y` | a whole number | How far down the room the dust a falling pipe trails is left, in pixels. |
| `brain_lands_shake_strength` | a whole number | How hard her brain's landing shakes the room. |
| `brain_lands_shake_updates` | a whole number | How many updates her brain's landing shakes the room. |
| `landed_lower_neck` | a whole number | The angle of the lower part of her neck as her brain lands, in steps of angle. |
| `landed_upper_neck` | a whole number | The angle of the upper part of her neck as her brain lands, in steps of angle. |
| `mural_rows_an_update` | a whole number | How many rows of the wall behind her show through each update. |
| `suspense_updates` | a whole number | How many updates nothing stirs once her brain is set on her neck. |
| `before_head_shows_updates` | a whole number | How many updates more pass before her brain shows as a whole head. |
| `head_shown_updates` | a whole number | How many updates pass from her head showing until the long pause before she rises. |
| `before_rising_updates` | a whole number | How many updates the long pause before she rises lasts. |
| `rising_shake_strength` | a whole number | How hard her rising shakes the room. |
| `rising_shake_updates` | a whole number | How many updates her rising shakes the room at most. |
| `rise_every` | a whole number | How many updates pass between the steps of her rising. |
| `rise_step` | a whole number | How far she rises at each step of it, in pixels. |
| `risen_pause_updates` | a whole number | How many updates she waits, her colours back, before she stretches. |
| `most_baby_attacks_counted` | a whole number | The most volleys at the Metroid she counts. |
| `silent_baby_attack` | a whole number | The count of volleys at the Metroid at which she gives no cry. |
| `beam_bob_updates` | a whole number | How many updates her head bobs before she gathers her great beam. |
| `beam_charge_updates` | a whole number | How many updates her great beam gathers, her head drawn back. |
| `beam_weapons_wait` | a whole number | How many updates at least Samus cannot fire as the great beam is about to fire, and again as it lets her go. |
| `beam_aim_updates` | a whole number | How many updates she aims her great beam before it fires. |
| `pinned_shake_strength` | a whole number | How hard the room shakes as the great beam pins Samus to the wall. |
| `pinned_shake_updates` | a whole number | How many updates the room shakes as the great beam pins Samus to the wall. |
| `beam_drain_updates` | a whole number | How many updates the great beam drains Samus at the wall. |
| `beam_drain_shake_strength` | a whole number | How hard the room shakes while the great beam drains Samus. |
| `beam_drain_shake_updates` | a whole number | How many updates the room shakes while the great beam drains Samus. |
| `beam_drift` | a [Pixels](shared.md#pixels) | How fast the great beam draws Samus toward its middle height as it drains her, in pixels an update. |
| `beam_let_go_across` | a [Pixels](shared.md#pixels) | The speed across Samus drops from the wall with as the great beam lets her go, in pixels an update; left, being less than nothing. |
| `after_beam_updates` | a whole number | How many updates pass from Samus landing until she decides what comes next. |
| `finish_off_step` | a whole number | How far forward she comes to finish Samus off, in pixels. |
| `beam_push` | a [Pixels](shared.md#pixels) | How fast the great beam throws Samus toward the wall, in pixels an update. |
| `beam_drain` | a whole number | The energy the great beam takes from Samus each update. |
| `beam_drain_protected` | a whole number | The energy the great beam takes each update from a Samus protected from it. |
| `beam_missiles_every` | a whole number | How many of the enemies' turns pass between the missiles the great beam takes. |
| `beam_fall_drag` | a [Pixels](shared.md#pixels) | The speed across Samus loses each update as she drops from the wall, in pixels an update. |
| `beam_fall_gravity` | a [Pixels](shared.md#pixels) | The speed down Samus gains each update as she drops from the wall, in pixels an update. |
| `beam_mouth_from_head` | a [Point](shared.md#point) | Where the great beam is drawn from, from her head. |
| `beam_length` | a whole number | How far the great beam is drawn out, in pixels. |
| `beam_colours` | a whole number | How many colours of the rainbow the great beam is drawn in, in turn. |
| `death_bursting_updates` | a whole number | How many updates she stands bursting at the back of the room. |
| `death_stumble_x` | a whole number | How far across the room she stumbles forward to as she dies, in pixels. |
| `head_hangs_updates` | a whole number | How many updates her head hangs before her brain comes away. |
| `death_fade_step_updates` | a whole number | How many updates each step of her dying body's fade takes. |
| `last_bursts_updates` | a whole number | How many updates the last bursts go off once her body is gone. |
| `brain_fall_gravity` | a [Pixels](shared.md#pixels) | The speed down her brain gains each update as it drops, in pixels an update. |
| `brain_drops_shake_strength` | a whole number | How hard her brain's drop to the floor shakes the room. |
| `brain_drops_shake_updates` | a whole number | How many updates her brain's drop to the floor shakes the room. |
| `brain_settles_updates` | a whole number | How many updates her brain takes to come to rest. |
| `brain_lies_updates` | a whole number | How many updates her brain lies still in its own colours. |
| `corpse_tips_updates` | a whole number | How many updates her corpse lies tipped over before it crumbles. |
| `escape_music_pause_updates` | a whole number | How many updates pass once her corpse is gone, the escape's music being loaded. |
| `mixed_burst_every` | a whole number | How many updates pass between her later bursts. |
| `burst_every` | a whole number | How many updates pass between her early bursts. |
| `early_burst_places` | a whole number | At how many places of a group she bursts early on. |
| `burst_blast_chance` | a whole number | A later burst is a small blast when the number drawn, of 8, is under this. |
| `burst_smoke_chance` | a whole number | A later burst is smoke when the number drawn, of 8, is under this, and a big blast otherwise. |
| `corpse_dust_from_head` | a [Point](shared.md#point) | Where the dust of her corpse is left, from her head, before chance moves it right. |
| `corpse_dust_sound_every` | a whole number | How many of the enemies' turns pass between the sounds of her corpse crumbling. |
| `taken_aback_updates` | a whole number | How many updates her head is held back as the Metroid latches on. |
| `slumped_updates` | a whole number | How many updates she is slumped before she greys. |
| `stagger_forward_x` | a whole number | How far across the room she staggers forward to, in pixels. |
| `before_alarm_updates` | a whole number | How many updates more pass before the alarm. |
| `alarm_start_updates` | a whole number | How many updates pass before the alarm begins. |
| `alarm_shake_strength` | a whole number | How hard the room shakes once the alarm has begun. |
| `escape_door_burst_updates` | a whole number | How many updates dust and blasts go off at the way out before it is blown open. |
| `escape_door_burst_every` | a whole number | How many updates pass between the bursts at the way out. |
| `escape_door_smoke_chance` | a whole number | A burst at the way out is only smoke when the number drawn, of 65536, is under this. |
| `fragment_drag` | a [Pixels](shared.md#pixels) | The speed across a piece of the way out loses each update, in pixels an update. |
| `fragment_gravity` | a [Pixels](shared.md#pixels) | The speed down a piece of the way out gains each update, in pixels an update. |
| `fragment_dust_above` | a whole number | How far above where a piece of the way out ends its dust is left, in pixels. |
| `fragment_speed_across` | a whole number | How fast a piece of the way out flies across as it is blown off, in pixels an update. |
| `admire_updates` | a whole number | How many updates she looks on, on her feet, before she stretches. |
| `last_stretch_updates` | a whole number | How many updates she stretches before she gathers her last beam. |
| `before_baby_updates` | a whole number | How many updates pass from her gathering her last beam until the giant Metroid comes. |
| `last_beam_charge_updates` | a whole number | How many updates her last beam gathers. |
| `toy_rings` | a whole number | How many rings must nearly kill Samus for her to stop toying with her. |
| `toy_energy_margin` | a whole number | The energy over what her shots would take that Samus must keep for her to go on toying. |
| `toy_watch_chance` | a whole number | Toying with Samus she only watches when the number drawn, of 4096, is under this. |
| `posture_every` | a whole number | How many updates pass between the times she may change how she stands as she watches. |
| `toy_bomb_chance` | a whole number | Toying with Samus she spits a bomb and not rings when the number drawn, of 4096, is this or more. |
| `posture_kept_chance` | a whole number | She keeps how she stands when the number drawn, of 256, is under this. |
| `last_form_pause_updates` | a whole number | How many updates she pauses, the Metroid dead, before she fights on. |
| `last_form_retreat` | a whole number | How far back each of her retreats in her last form takes her, in pixels. |
| `last_form_attack_chance` | a whole number | In her last form she attacks when the number drawn, of 65536, is this or more. |
| `last_form_bomb_chance` | a whole number | In her last form her attack is a bomb when the number drawn, of 256, is under this, and rings otherwise. |
| `last_form_rest_updates` | a whole number | How many updates she rests after an attack in her last form. |
| `last_form_credit` | a whole number | What each update earns her toward a step forward in her last form. |
| `last_form_advance` | a whole number | How far forward a step in her last form is to take her at least, in pixels. |
| `walk_credit_after_retreat` | a whole number | What her advance begins again at after her retreat in her last form. |
| `recoil_recovery_updates` | a whole number | How many updates her head swings down again after the hyper beam threw it back. |
| `recoil_updates` | a whole number | How many updates the hyper beam throws her head back. |
| `lifeless_updates` | a whole number | How many updates she stands grey and lifeless. |
| `before_colours_return_updates` | a whole number | How many updates she breathes again before her colours begin to come back. |
| `waking_updates` | a whole number | How many updates her head swings down as she wakes. |
| `wake_stretch_updates` | a whole number | How many updates she stretches once awake. |
| `baby_approach_x` | a whole number | How far across the room she walks up to the Metroid and Samus, in pixels. |
| `baby_attack_chance` | a whole number | She fires a volley at the Metroid when the number drawn, of 65536, is this or more. |
| `baby_attack_rest_updates` | a whole number | How many updates she rests after a volley at the Metroid. |
| `last_baby_attack_x` | a whole number | How far across the room she backs off to for her last volley at the Metroid, in pixels. |
| `stumble_back` | a whole number | How far back she stumbles as the Metroid flies into her face, in pixels. |

## PhantoonExplosionData

One explosion of Phantoon's death.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across from its middle it is. |
| `y` | a whole number | How far down from its middle it is. |
| `big` | true or false | Whether it is a big one. |
| `wait` | a whole number | How many updates pass after it before the next. |

## PhantoonFlameValues

What the data file of a phantoon flame gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update falling, as a number of pixels. |
| `ring_radius` | a whole number | The radius of the ring the opening flames keep, in pixels. |
| `ring_hold_updates` | a whole number | How many updates the opening ring keeps its size before it closes in. |
| `landing_drop` | a whole number | How far a landed flame sinks into the floor, in pixels. |
| `landing_pause` | a whole number | How many updates a dropped flame rests where it lands before it leaps up. |
| `leap_speed` | a whole number | The upward speed a dropped flame leaps with, and the speed of its next two bounces, in pixels an update. |
| `drift_speed` | a number | How fast a leaping flame drifts across, as a number of pixels an update. |
| `bounces` | a whole number | How many times a dropped flame bounces before it burns out, its last bounce the one it comes to rest on. |
| `ring_turn` | a whole number | How far round its ring a flame of the opening ring goes each update, in 256ths of a turn. |
| `spiral_turn` | a whole number | How far round a flame that spirals out from Phantoon goes each update, in 256ths of a turn. |
| `spiral_speed` | a whole number | How far out a flame that spirals out from Phantoon goes each update, in pixels. |
| `rage_speed` | a whole number | How far out a flame of Phantoon's rage goes each update, in pixels. |
| `falling_timeline` | text | The timeline of a flame falling from Phantoon's mouth. |
| `landing_timeline` | text | The timeline of a dropped flame hitting the ground. |
| `burning_timeline` | text | The timeline of a flame burning. |
| `resting_timeline` | text | The timeline of a flame burning out where it came to rest. |
| `rain_impact_timeline` | text | The timeline of a rained flame bursting on the ground. |
| `rain_sound` | text | The sound of a rained flame starting to fall, and landing, by name. |

## PhantoonRainData

One pattern of Phantoon's flame rain.

| Value | Written as | What it is |
| --- | --- | --- |
| `path_place` | a whole number | The place on its path it rains from. |
| `x` | a whole number | How far across it rains from. |
| `y` | a whole number | How far down it rains from. |

## PhantoonValues

What the data file of a phantoon gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_steps` | a whole number | How many steps a fade in or out takes; it takes one every other update. |
| `round_damage` | a whole number | The harm, in one opening of its eye, that makes it shut and go. |
| `death_drops` | a whole number | How many things it drops when it dies. |
| `big_explosion_effect` | text | The effect of a big explosion, by the data file of its timeline. |
| `small_explosion_effect` | text | The effect of a small explosion. |
| `flame_sound` | text | The sound of a flame, by name. |
| `spiral_sound` | text | The sound of the spiral of eight flames it throws out as its eye opens, by name. |
| `shot_cry` | text | Its cry when shot, by name. |
| `dying_cry` | text | Its cry as it dies. |
| `rage_sound` | text | The sound of a wave of its rage. |
| `big_explosion_sound` | text | The sound of a big explosion on it as it dies. |
| `small_explosion_sound` | text | The sound of a small explosion on it as it dies. |
| `path` | text | Its path, each step a way on a number pad. |
| `cleared_place` | a [Point](shared.md#point) | The place it clears. |
| `rain_patterns` | a list, each a [PhantoonRainData](#phantoonraindata) | Its eight rain patterns. |
| `appear_sounds` | a list, each text | The sounds of its appearing; at least one. |
| `health_bands` | a list, each a whole number | The bands of its health; at least one. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What its death scatters. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its death leaves is scattered. |
| `power_on` | a list, each an object, each name with an object, each name with text | The steps of the ship's power coming back; at least one. |
| `rain_fade_steps` | a whole number | How many steps it takes to come back into view over its rain of flames. |
| `waver_updates` | a whole number | How long it wavers as it first appears, in updates. |
| `waver_settling_updates` | a whole number | How long the wavering then takes to die away, in updates: twelve pixels of it, a quarter of a pixel an update, and the update that finds it gone. |
| `wave_turn` | a whole number | How many 256ths of a turn an update the angle of its body's wave turns: a sine down the screen, as the cartridge moves the lines of the layer its body is drawn on. |
| `appearing_wave_lines` | a whole number | How many lines of the screen one whole wave of its body takes as it appears, as the cartridge moves the lines of the layer its body is drawn on. |
| `dying_wave_lines` | a whole number | How many lines of the screen one whole wave takes as it dies. |
| `appearing_wave_quarters` | a whole number | How wide the wave is at its widest as it appears, in quarters of a pixel. |
| `dying_wave_growth` | a whole number | By how many quarters of a pixel an update the wave grows wider as it dies. |
| `dying_wave_quarters` | a whole number | How wide the wave grows to as it dies, in quarters of a pixel. |
| `dissolve_sizes` | a whole number | Dead, its body breaks up into ever larger blocks before it fades: how many sizes of block. |
| `dissolve_every` | a whole number | On every how manieth update of the clock its dead body's blocks grow a size. |
| `power_wait_updates` | a whole number | How long after its body is gone the ship's power begins to come back, in updates. |
| `power_step_every` | a whole number | On every how manieth update of the clock the ship's power coming back takes a step. |
| `vulnerable_windows` | a list, each a whole number | How many updates its eye tracks Samus, open to harm, chance picking one of the eight. |
| `eye_closed_waits` | a list, each a whole number | How many updates its eye stays shut as it drifts, chance picking one of the eight, and the clock one of the first four for its first round. |
| `rain_hiding_waits` | a list, each a whole number | How many updates it stays out of sight before a rain of flames, chance picking one of the eight. |
| `flame_bursts` | a list, each a list, each a whole number | The bursts of flames it may drop as it drifts, each the updates before each of its flames, chance picking one of the four. |
| `death_explosions` | a list, each a [PhantoonExplosionData](#phantoonexplosiondata) | The explosions of its death, in order; the first five come once, and those after them go round three times. |
| `flame_centre_down` | a whole number | How far below its middle the middle of the circles its flames turn in is, in pixels. |
| `mouth_down` | a whole number | How far below its middle its mouth is, where its flames fall and fan out from, in pixels. |
| `first_flame_wait` | a whole number | How many updates pass, as it comes into its room, before the first flame of its opening ring is lit. |
| `ring_flames` | a whole number | How many flames its opening ring has, shared out evenly round the turn. |
| `ring_flame_every` | a whole number | How many updates pass from one flame of its opening ring being lit to the next, and from the last to the ring's hanging. |
| `ring_hang_updates` | a whole number | How many updates its opening ring turns and closes in before it fades into sight. |
| `before_first_round_updates` | a whole number | How many updates it stands, once it has first come into sight, before its first round. |
| `fade_every` | a whole number | On every how manieth update of the clock a fade takes a step. |
| `spiral_flames` | a whole number | How many flames spiral out from it as its eye opens, shared out evenly round the turn. |
| `spiral_first_angle` | a whole number | The way the first of those flames sets off, in 256ths of a turn clockwise from straight up; each after it sets off a share of the turn before. |
| `before_swoop_updates` | a whole number | Hurt with its eye open, how many updates pass once the eye's time is up before it turns solid and swoops. |
| `round_wait_updates` | a whole number | The wait it is given as a round is set up, in updates. |
| `swoop_above_target` | a whole number | How far above Samus's middle the height its swoop is pulled toward is, in pixels. |
| `hidden_updates` | a whole number | How many updates it stays out of sight after a swoop, and after its rage. |
| `hidden_before_rage_updates` | a whole number | How many updates it stays out of sight before its rage. |
| `appears_right` | a [PhantoonRainData](#phantoonraindata) | Where it comes back into sight at the right of the room, and the place on its path it drifts on from. |
| `appears_left` | a [PhantoonRainData](#phantoonraindata) | Where it comes back into sight at the left of the room, and the place on its path it drifts on from. |
| `rain_window_updates` | a whole number | How many updates it hangs in sight beneath a rain of flames, its eye open to harm. |
| `rage_place` | a [Point](shared.md#point) | Where it comes into sight for its rage, at the top of the room. |
| `before_rage_updates` | a whole number | How many updates pass, once it is in sight for its rage, before the first wave of flames. |
| `rage_waves` | a whole number | How many waves of flame its rage throws. |
| `rage_wave_updates` | a whole number | How many updates pass from one wave of its rage to the next. |
| `rage_flames_even` | a whole number | How many flames every other wave of its rage has, the first wave among them. |
| `rage_flames_odd` | a whole number | How many flames the waves between have. |
| `rage_even_first_angle` | a whole number | The way the first flame of the first wave, and of every other one after, sets off, in 256ths of a turn clockwise from straight up; each after it that much less rage flame apart. |
| `rage_flame_apart` | a whole number | How far apart the flames of a wave set off, in 256ths of a turn. |
| `rage_flame_turn` | a whole number | How far round a flame of its rage goes each update, in 256ths of a turn: clockwise in the first wave and every other one after, the other way in those between. |
| `hurt_window_updates` | a whole number | First hurt with its eye open, its eye stays open no more than this many updates more. |
| `drift_easing` | a [Pixels](shared.md#pixels) | How many steps of its figure of eight an update it gains each update as its drifting eases in. |
| `drift_surge` | a [Pixels](shared.md#pixels) | How many steps an update it gains each update as its drifting surges, and loses as it settles. |
| `drift_surges_at` | a whole number | At this many whole steps an update its drifting stops easing in and surges. |
| `drift_settles_at` | a whole number | At this many whole steps an update its drifting stops surging and settles. |
| `drift_most_forward` | a whole number | How many steps an update it settles from, going forward. |
| `drift_most_backward` | a whole number | How many steps an update it settles from, going backward: less than nothing. |
| `burst_pause_updates` | a whole number | How many updates pass after a burst of flames before the next is picked. |
| `rain_left` | a whole number | How far across the room the first column a rain of flames may hang in is, in pixels. |
| `rain_column_width` | a whole number | How far apart the columns of a rain are, in pixels. |
| `rain_columns` | a whole number | How many columns a rain may hang in, the row wrapping round them. |
| `rain_flames` | a whole number | How many flames a rain has. |
| `rain_height` | a whole number | How far down the room a rain hangs, in pixels. |
| `rain_hang_step` | a whole number | How many updates longer each flame of a rain hangs than the one before it, the first hanging this long. |
| `swoop_start_across` | a [Pixels](shared.md#pixels) | How fast it moves across as a swoop begins, in pixels an update. |
| `swoop_start_down` | a [Pixels](shared.md#pixels) | How fast it moves down as a swoop begins, in pixels an update. |
| `swoop_updates` | a whole number | How many updates a swoop lasts. |
| `swoop_spot_step` | a whole number | How far an update the spot its swoop is pulled after moves across the room, in pixels. |
| `swoop_spot_most` | a whole number | How far across the room that spot goes before it turns back, in pixels. |
| `swoop_most_left` | a [Pixels](shared.md#pixels) | Pulled leftward, its swoop gains speed that way while its speed across is no less than this, in pixels an update. |
| `swoop_most_right` | a [Pixels](shared.md#pixels) | Pulled rightward, its swoop gains speed that way while its speed across is less than this, in pixels an update. |
| `swoop_gain_across` | a [Pixels](shared.md#pixels) | The speed across its swoop gains each update, in pixels an update. |
| `swoop_most_up` | a [Pixels](shared.md#pixels) | Pulled upward, its swoop gains speed that way while its speed down is no less than this, in pixels an update. |
| `swoop_most_down` | a [Pixels](shared.md#pixels) | Pulled downward, its swoop gains speed that way while its speed down is less than this, in pixels an update. |
| `swoop_gain_down` | a [Pixels](shared.md#pixels) | The speed up or down its swoop gains each update, in pixels an update. |
| `swoop_bounds` | a [EdgesData](shared.md#edgesdata) | The whole pixels its swoop keeps its middle within, by their edges. |
| `look_level_within` | a whole number | With Samus less than this many pixels above or below it, its eye looks straight across. |
| `look_above_within` | a whole number | Otherwise, with Samus less than this many pixels left or right of it, its eye looks straight up or down. |
| `fatal_swoop_height` | a whole number | Killed in a swoop, the height in the room its last swoop is pulled toward, in pixels. |
| `fatal_swoop_ends_from` | a whole number | Its last swoop ends once its middle is at this place across the room or right of it, and left of fatal swoop ends below. |
| `fatal_swoop_ends_below` | a whole number | The place across the room its middle must be left of for its last swoop to end. |
| `dying_fade_count` | a whole number | How many fades it makes as it dies, out of sight and back into it counted apart. |
| `before_explosions_updates` | a whole number | How many updates pass after those fades before its first explosion. |
| `repeated_explosions_from` | a whole number | The number in death explosions, from nothing, of the first explosion that goes round again. |
| `explosion_passes` | a whole number | How many times its explosions are gone through to the last. |

## RidleyAcrossData

A place across Ridley's room that depends on the way he faces.

| Value | Written as | What it is |
| --- | --- | --- |
| `facing_left` | a whole number | The place as he faces left, in pixels. |
| `turning` | a whole number | The place while he turns about, in pixels. |
| `facing_right` | a whole number | The place as he faces right, in pixels. |

## RidleyArenaData

The colours of Ridley's arena in Norfair.

| Value | Written as | What it is |
| --- | --- | --- |
| `hidden` | an object, each name with an object, each name with text | Its colours hidden. |
| `reveal` | a list, each an object, each name with an object, each name with text | The steps of its reveal. |

## RidleyBandData

A band of Ridley's health, or aboard Ceres of the hits he has taken.

| Value | Written as | What it is |
| --- | --- | --- |
| `hits` | a whole number; may be left out | Aboard Ceres, the hits taken from which the band holds. |
| `below` | a whole number; may be left out | In Norfair, the health below which the band holds; it holds unhurt when not given. |
| `hover_divisor` | a whole number; may be left out | In Norfair, the divisor of his hovering. |
| `grab_divisor` | a whole number; may be left out | In Norfair, the divisor of his grabbing. |
| `colours` | an object, each name with an object, each name with text | His colours in the band. |
| `pogo` | a list, each a [RidleyPogoData](#ridleypogodata); may be left out | In Norfair, his four pogo launches. |

## RidleyColoursData

Ridley's colours as he shows himself.

| Value | Written as | What it is |
| --- | --- | --- |
| `hidden` | an object, each name with an object, each name with text | His colours hidden. |
| `eyes` | a list, each an object, each name with an object, each name with text | His eyes' colours at each step of their showing. |
| `body` | a list, each an object, each name with an object, each name with text | His body's colours at each step of its showing but the last. |
| `own` | an object, each name with an object, each name with text; may be left out | His own colours aboard Ceres. |

## RidleyFireballValues

What the data file of Ridley's fire gives each piece of it: a fireball, a flare or a flame.

| Value | Written as | What it is |
| --- | --- | --- |
| `flare_across` | text | The data file of the shot of a flare whose flames run across, left where a fireball strikes a floor. |
| `flare_down` | text | The data file of the shot of a flare whose flames run up and down, left where a fireball strikes a wall. |
| `flame` | text | The data file of the shot of a flame. |
| `final_timeline` | text | The timeline of a flame dying where its surface ends. |
| `flame_speed` | a whole number | How fast a flame races away, in pixels an update. |

## RidleyPieceData

One piece of Ridley's breakup.

| Value | Written as | What it is |
| --- | --- | --- |
| `effect` | text | Its effect. |
| `x` | a whole number; may be left out | How far across it lies from his place; none when not given. |
| `y` | a whole number; may be left out | How far down it lies from his place; none when not given. |
| `tail` | a whole number; may be left out | The link of his tail it lies at; none when not given. |
| `updates` | a whole number | How many updates pass before it shows. |

## RidleyPogoData

One launch of Ridley's pogo.

| Value | Written as | What it is |
| --- | --- | --- |
| `across` | a [Pixels](shared.md#pixels) | Its speed across. |
| `up` | a [Pixels](shared.md#pixels) | Its speed up. |
| `rise_gain` | a [Pixels](shared.md#pixels) | The speed gained rising, each update. |
| `fall_gain` | a [Pixels](shared.md#pixels) | The speed gained falling, each update. |

## RidleySwoopLegData

One leg of a swoop of Ridley's.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates the leg lasts. |
| `turn` | a whole number | How far his heading turns each update of it, in 256ths of a 256th of a turn. |
| `heading` | a whole number | The heading he turns no further than in it, in the same, from straight down toward the right. |

## RidleyTailData

Ridley's tail as it is made: its links, its swings and its limits. Angles are in 256ths of a turn from straight down, growing toward the right.

| Value | Written as | What it is |
| --- | --- | --- |
| `links` | a list, each a [RidleyTailLinkData](#ridleytaillinkdata) | Its links, from its base to its tip. |
| `slow_swing` | a whole number | How far each link swings in an update of a slow sway. |
| `fast_swing` | a whole number | How far each link swings in an update of a fast sway. |
| `whip_swing` | a whole number | How far each link swings in an update of a lash. |
| `stab_swing` | a whole number | How far each link swings in an update of a stab. |
| `first_stagger` | a whole number | How far through its wait each link begins as the tail is made: at its spacing or beyond, a link swings the moment it is set in motion. |
| `lash_stretch` | a [Pixels](shared.md#pixels) | How far a link that is lashing out stretches toward, in pixels. |
| `spacing` | a whole number | How far a link swings before the next sets off, as the tail is made. |
| `extension_speed` | a [Pixels](shared.md#pixels) | How fast a link stretches out, as the tail is made, in pixels an update. |
| `sway_ahead` | a whole number | How far it sways the way Ridley faces. |
| `sway_behind` | a whole number | How far it sways the way Ridley does not face. |
| `body_arc_start` | a whole number | The angle to a place at which a lash to it would begin to pass through Ridley's body; the lash is made to this angle instead as he faces right. |
| `body_arc_end` | a whole number | The angle to a place at which a lash to it no longer passes through Ridley's body; the lash is made to this angle instead as he faces left. |
| `knockback_updates` | a whole number | How many updates its tip's hit knocks Samus back for, whatever her own knockback lasts ($A6:DF70, $A6:E003). |

## RidleyTailLinkData

One link of Ridley's tail as it is made.

| Value | Written as | What it is |
| --- | --- | --- |
| `rest` | a [Pixels](shared.md#pixels) | How far it is from the link before it at rest, in pixels. |
| `longest` | a [Pixels](shared.md#pixels) | The farthest it stretches from the link before it, in pixels. |
| `angle` | a whole number | The angle it starts at, in 256ths of a turn from straight down, growing toward the right. |

## RidleyValues

What the data file of a ridley gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hits_to_drive_off` | a whole number | How many hits drive it off; where play is not held to the cartridge's, own play hits times as many kill it. |
| `own_play_hits_times` | a whole number | How many times the hits given here it takes where play is not held to the cartridge's: those that kill it, and those its bands' looks come at. |
| `samus_low_energy` | a whole number | Below this energy of Samus's it stops fighting and goes. |
| `roar_hold_updates` | a whole number | How many updates its opening roar holds it on the ground. |
| `hit_flash_updates` | a whole number | How many updates each hit makes it flash. |
| `baby_cry_sound` | text | The capsule's cry, by name. |
| `reveal_delay` | a whole number | How many updates pass, once Samus is in the room, before its eyes show. |
| `fade_steps` | a whole number | How many steps its eyes, and then its body, take to come out of the dark. |
| `eye_fade_step_updates` | a whole number | How many updates each step of its eyes' showing lasts. |
| `eye_hold_updates` | a whole number | How many updates its eyes glow alone before the rest of it begins to show. |
| `body_fade_step_updates` | a whole number | How many updates each step of its body's showing lasts. |
| `tail_tip_arc_start` | a whole number | The angle the first of its tail tip's pictures begins at, in 256ths of a turn from straight down toward the right. |
| `before_roar_updates` | a whole number | How many updates pass between its body showing and its roar. |
| `tail_damage` | a whole number | The harm its tail's tip does. |
| `roar_sound` | text | Its roar, by name. |
| `arena_reveal_updates` | a whole number | How many updates the room takes to come out of the dark as it roars. |
| `arena_reveal_step_updates` | a whole number | How many updates each step of the room's coming out of the dark shows. |
| `wounded_health` | a whole number | Below this health it no longer waits for Samus to be low in the room to bounce. |
| `death_lunges` | a whole number | How many lunges it makes with its health gone before it dies without taking hold of her. |
| `death_roar_updates` | a whole number | How long its death roar lasts, in updates. |
| `death_explosions_updates` | a whole number | How long the blasts break out over it before it breaks up, in updates. |
| `death_explosion_every` | a whole number | How many updates pass from one blast of its death to the next. |
| `wing_paces` | a list, each a whole number | How much its wings' count runs down an update as it climbs, for each quarter of a pixel an update it flies, the last for every speed beyond; half of it as it does not climb. |
| `most_speed` | a [Pixels](shared.md#pixels) | The fastest it flies toward a place, each way, in pixels an update. |
| `hover_point` | a [Point](shared.md#point) | Aboard Ceres, where it hovers between its attacks. |
| `retreat_point` | a [Point](shared.md#point) | Aboard Ceres, where it makes for as it leaves, above the room. |
| `arena_entry` | a [Point](shared.md#point) | In Norfair, where it makes for as it leaves the ground, and its fight begins. |
| `death_spot` | a [Point](shared.md#point) | In Norfair, where it dies, in the middle of the room. |
| `arena_map_rows` | a whole number | In Norfair, how many of the map's rows its arena takes, from its room's own cell down: the cartridge marks them explored as it begins. |
| `turn_held_updates` | a whole number | In Norfair, how many updates the picture it shows is held before its turn's own pictures begin. |
| `start_place` | a [Point](shared.md#point) | Where its middle is as it comes into its room, in the room's pixels. |
| `claws_behind` | a whole number | How far behind its middle its claws are, in pixels; turning about, they are under its middle. |
| `claws_down_standing` | a whole number | How far below its middle its claws are with its legs drawn up, or as it stands, in pixels. |
| `claws_down_half` | a whole number | How far below its middle its claws are with its legs half out, in pixels. |
| `claws_down_extended` | a whole number | How far below its middle its claws are with its legs all the way out, in pixels. |
| `wing_beat_count` | a whole number | The count its wings' beat runs down from, at the end of which they go on to their next picture. |
| `first_wing_count` | a whole number | The count its wings' beat begins at, as it comes into its room. |
| `take_off_wing_count` | a whole number | The count its wings' beat is given as it takes off. |
| `fireball_afterburns` | a whole number | How many afterburns the fireball of a burst that leaves any leaves where it lands. |
| `lift_off_velocity` | a [Pixels](shared.md#pixels) | How fast it moves down as it leaves the ground, in pixels an update; less than nothing is up. |
| `muzzle` | a [Point](shared.md#point) | Where its fireballs leave its mouth, from its middle, as it faces right; as far the other way across as it faces left. |
| `fireball_steepest_left` | a whole number | Facing left, the aim of its fireball nearest to straight down, in 256ths of a turn from straight down toward the right; an aim past it, or behind it, is held to it. |
| `fireball_shallowest_left` | a whole number | Facing left, the aim of its fireball farthest from straight down, in the same; an aim past it is held to it. |
| `fireball_behind_left` | a whole number | Facing left, an aim below this angle is behind it, in the same. |
| `fireball_steepest_right` | a whole number | Facing right, the aim of its fireball nearest to straight down, in the same; an aim short of it, or behind it, is held to it. |
| `fireball_shallowest_right` | a whole number | Facing right, the aim of its fireball farthest from straight down, in the same; an aim past it is held to it. |
| `fireball_behind_right` | a whole number | Facing right, an aim at this angle or beyond is behind it, in the same. |
| `gentlest_pull_divisor` | a whole number | The greatest number its distance from a place it flies toward is divided by to give its pull: the gentlest pull. |
| `reversal_check` | a [Pixels](shared.md#pixels) | What is taken off a speed carrying it away from a place it flies toward, besides the pull, in pixels an update. |
| `swoop_speed_gain` | a [Pixels](shared.md#pixels) | By how much an update its speed along a swoop moves toward the speed asked of it, in pixels an update. |
| `tail_whip_chance` | a whole number | Of the 256 numbers chance gives, those from this up have its swaying tail lash a whole turn round. |
| `tail_whip_nearness` | a whole number | Within this many pixels across of Samus its swaying tail lashes at her. |
| `tail_slow_sway_left_of` | a whole number | With Samus left of this place across the room its tail, come to rest, sways slowly; otherwise fast. |
| `tail_aim_below_samus` | a whole number | How far below Samus's middle a lash of its tail is aimed, in pixels. |
| `tail_missile_reach` | a whole number | How near its tail's tip a missile of hers must be, each way beyond the missile's own half size, for the lash to be aimed at it, in pixels. |
| `tail_root` | a [Point](shared.md#point) | Where its tail hangs from, from its middle, as it faces left; as far the other way across as it faces right, and under its middle as it turns about. |
| `tail` | a [RidleyTailData](#ridleytaildata) | Its tail as it is made: its links, its swings and its limits. |
| `tail_tip_reach` | a whole number | How far each way from its tail's tip the tip hurts Samus, in pixels. |
| `tail_tip_armour_reach` | a whole number | How far each way from its tail's tip the armour there stops shots, in pixels. |
| `tail_joint_armour_reach` | a whole number | How far each way from the link before its tail's tip the armour there stops shots, in pixels. |
| `piece_drag` | a [Pixels](shared.md#pixels) | How much a piece of its breakup slows across each update, and how much faster it falls, in pixels an update. |
| `arrival_reach` | a whole number | How near a place it makes for it must come to have reached it, each way beyond half its body's size, in pixels. |
| `swoop_start_divisor` | a whole number | How gently it is pulled to where its swoop starts: its pull is the distance over this. |
| `death_divisor` | a whole number | How gently it is pulled to where it roars its last, in the same way. |
| `hurt_acts_every` | a whole number | In Norfair, hurt, it acts on every how manieth update. |
| `hurt_lag_most` | a whole number | In Norfair, the most its hurt loosens its grip, which grows by one each update it is hurt: only at this does it move Samus with it while hurt. |
| `hurt_lag_ease` | a whole number | In Norfair, by how much its grip tightens again each update it is not hurt. |
| `arena_entry_divisor` | a whole number | In Norfair, how gently it is pulled to where its fight begins: its pull is the distance over this. |
| `hover_updates` | a whole number | In Norfair, how many updates it may take to reach its hovering place after a lunge that missed. |
| `hover_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room it hovers. |
| `hover_height` | a whole number | In Norfair, how far down the room it hovers, in pixels. |
| `swoop_start_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room its swoop starts. |
| `swoop_start_height` | a whole number | In Norfair, how far down the room its swoop starts, in pixels. |
| `swoop_drop` | a [RidleySwoopLegData](#ridleyswooplegdata) | In Norfair, the first leg of its swoop: its drop, all but straight down. Its heading is for when it faces right. |
| `swoop_across` | a [RidleySwoopLegData](#ridleyswooplegdata) | In Norfair, the second leg of its swoop: its drop turns across the room. |
| `swoop_turn_up` | a [RidleySwoopLegData](#ridleyswooplegdata) | In Norfair, the third leg of its swoop: it turns upward. |
| `swoop_climb` | a [RidleySwoopLegData](#ridleyswooplegdata) | In Norfair, the fourth leg of its swoop: it climbs. |
| `swoop_recover` | a [RidleySwoopLegData](#ridleyswooplegdata) | In Norfair, the last leg of its swoop: it slows as it climbs on. |
| `swoop_drop_speed` | a number | In Norfair, the speed its swoop's drop moves toward, as a number of pixels an update. |
| `swoop_across_speed` | a number | In Norfair, the speed its swoop moves toward as it turns across the room, as a number of pixels an update. |
| `swoop_turn_up_speed` | a number | In Norfair, the speed its swoop moves toward as it turns upward, as a number of pixels an update. |
| `swoop_climb_speed` | a number | In Norfair, the speed its swoop moves toward as it climbs, as a number of pixels an update. |
| `swoop_recover_speed` | a number | In Norfair, the speed its swoop slows toward as it climbs on, as a number of pixels an update. |
| `sweep_tail_spacing` | a whole number | In Norfair, how far a link of its tail swings before the next sets off as it sweeps from wall to wall. |
| `sweep_tail_extension` | a [Pixels](shared.md#pixels) | In Norfair, how fast a link of its tail stretches out as it sweeps from wall to wall, in pixels an update. |
| `sweep_first_updates` | a whole number | In Norfair, the least updates its first sweep lasts; chance adds to it. |
| `sweep_updates` | a whole number | In Norfair, how many updates each sweep after the first lasts. |
| `sweep_behind_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room it sweeps to at the wall at its back. |
| `sweep_ahead_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room it sweeps to at the wall it faces. |
| `sweep_lowest` | a whole number | In Norfair, the lowest it follows Samus down the room as it sweeps, in pixels. |
| `sweep_fire_chance` | a whole number | In Norfair, of the 256 numbers chance gives, those from this up have it breathe fire as it sweeps. |
| `samus_low_in_room` | a whole number | In Norfair, how far down the room Samus counts as low in it, in pixels: there it bounces on its tail. |
| `pogo_height` | a whole number | In Norfair, how far down the room it starts bouncing from, in pixels. |
| `pogo_side_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room it makes for before it bounces. |
| `pogo_divisor` | a whole number | In Norfair, how gently it is pulled to where it starts bouncing from: its pull is the distance over this. |
| `pogo_settle_updates` | a whole number | In Norfair, how many updates it settles at the height it starts bouncing from. |
| `pogo_updates` | a whole number | In Norfair, the least updates its bouncing lasts; chance adds to it. |
| `pogo_snatch_reach` | a [Point](shared.md#point) | In Norfair, how far beyond Samus's body's side, and above or below it, its claws may be to snatch her up as it falls, in pixels. |
| `snatch_lift` | a [Pixels](shared.md#pixels) | In Norfair, the least speed it rises with as it snatches her up, in pixels an update. |
| `pogo_most_fall` | a [Pixels](shared.md#pixels) | In Norfair, the fastest it falls toward a bounce, in pixels an update. |
| `pogo_dust_below_tip` | a whole number | In Norfair, how far below its tail's tip the dust of a bounce is left, in pixels. |
| `pogo_shake_strength` | a whole number | In Norfair, how hard a bounce shakes the room, in pixels. |
| `pogo_shake_updates` | a whole number | In Norfair, how many updates a bounce shakes the room. |
| `bounce_link_length` | a [Pixels](shared.md#pixels) | In Norfair, the length each link of its tail stretches toward as it bounces, in pixels. |
| `stab_link_length` | a [Pixels](shared.md#pixels) | In Norfair, the length each link of its tail is drawn to as it readies a stab, in pixels. |
| `bounces_to_fire` | a whole number | In Norfair, on every how manieth bounce it breathes fire. |
| `grab_past_samus` | a whole number | In Norfair, how far past Samus across its lunge may carry it before it has missed, in pixels. |
| `grab_claws_down` | a whole number | In Norfair, how far below its middle its claws count as being as it lunges: level with Samus's middle or lower, the lunge has missed. |
| `grab_aim` | a [Point](shared.md#point) | In Norfair, where its lunge makes for, from Samus's middle, as it faces right or turns; as far the other way across as it faces left. |
| `grab_claw_reach` | a [Point](shared.md#point) | In Norfair, how far beyond Samus's body's side, and above or below it, its claws may be to seize her as it lunges, in pixels. |
| `carry_updates` | a whole number | In Norfair, how many updates it carries Samus toward a side of the room. |
| `carry_rise_updates` | a whole number | In Norfair, how many updates it then carries her up. |
| `carry_divisor` | a whole number | In Norfair, how gently it is pulled along as it carries her, and as it flies clear of her: its pull is the distance over this. |
| `carry_height` | a whole number | In Norfair, how far down the room it carries her up to, in pixels. |
| `carry_high_above` | a whole number | In Norfair, taking hold of her above this place down the room it carries her to carry height; at it or lower, carry lift above where it took hold. |
| `carry_lift` | a whole number | In Norfair, how far above where it took hold of her low in the room it carries her first, in pixels. |
| `carry_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room it carries her to. |
| `grip_draw_in` | a whole number | In Norfair, by how many pixels an update, each way, Samus is drawn in to its claws. |
| `release_tail_spacing` | a whole number | In Norfair, how far a link of its tail swings before the next sets off once it has let her go. |
| `tail_spacing` | a whole number | In Norfair, how far a link of its tail swings before the next sets off as a rule. |
| `tail_extension` | a [Pixels](shared.md#pixels) | In Norfair, how fast a link of its tail stretches out as a rule, in pixels an update. |
| `carry_release_updates` | a whole number | In Norfair, how many updates it flies clear of her once it has let her go. |
| `release_across` | a [RidleyAcrossData](#ridleyacrossdata) | In Norfair, where across the room it flies to, clear of her. |
| `release_height` | a whole number | In Norfair, how far down the room it flies to, clear of her, in pixels. |
| `death_reversal_boost` | a [Pixels](shared.md#pixels) | In Norfair, what more is taken off a speed carrying it away from where it dies, in pixels an update. |
| `death_spot_reach` | a whole number | In Norfair, how near where it dies it must come to roar its last, each way beyond half its body's size, in pixels. |
| `pieces_fall_updates` | a whole number | In Norfair, how many updates pass from its breaking up until the room is still. |
| `death_still_updates` | a whole number | In Norfair, how many updates the room is still before it scatters its drops and is gone. |
| `wounded_pogo_chances` | a whole number | In Norfair, wounded, of eight chances how many are to bounce; the rest are to swoop. |
| `grab_chances` | a whole number | In Norfair, able to take hold of Samus, of eight chances how many are to lunge; the rest are to bounce. |
| `pogo_chances` | a whole number | In Norfair, otherwise, of eight chances how many are to bounce; the rest are to swoop. |
| `room_middle` | a whole number | In Norfair, the middle of its room across, in pixels: it turns to face it, and bounces toward it from a standstill. |
| `pogo_away_chance` | a whole number | In Norfair, of the 65536 numbers chance gives, those below this have its next bounce go away from Samus. |
| `tail_tip_floor_reach` | a whole number | In Norfair, how far below its tail's tip the floor is felt for, in pixels. |
| `tail_links_probed` | a whole number | In Norfair, how many links of its tail before the tip feel for the floor too. |
| `tail_link_floor_reach` | a whole number | In Norfair, how far below each of those links the floor is felt for, in pixels. |
| `dodge_split` | a [Point](shared.md#point) | In Norfair, the place in the room a power bomb is told by: right of it or left, below it or above. |
| `dodge_top_left` | a [Point](shared.md#point) | In Norfair, where it keeps from a power bomb to the right of that place (across) and below it (down). |
| `dodge_bottom_right` | a [Point](shared.md#point) | In Norfair, where it keeps from a power bomb to the left of that place (across) and above it (down). |
| `baby_in_arms` | a [Point](shared.md#point) | Aboard Ceres, where the capsule is in its arms, from its middle. |
| `baby_in_feet` | a [Point](shared.md#point) | Aboard Ceres, where the capsule is in its feet, from its middle. |
| `retrieve_from` | a [Point](shared.md#point) | Aboard Ceres, how far left of and above the fallen capsule the place it makes for is, to take it up. |
| `retrieve_reach` | a whole number | Aboard Ceres, how near its feet the capsule must be, each way, for it to take it up, in pixels. |
| `retrieve_velocity` | a [Pixels](shared.md#pixels) | Aboard Ceres, how fast it moves down as it takes the capsule up, in pixels an update; less than nothing is up. |
| `retrieve_divisor` | a whole number | Aboard Ceres, how gently it is pulled down to the fallen capsule: its pull is the distance over this. |
| `fire_cut_short_updates` | a whole number | Aboard Ceres, how many updates it goes on once its fire is cut short. |
| `wall_shake_speed` | a [Pixels](shared.md#pixels) | Aboard Ceres, how fast it must fly into the left wall to shake the room, in pixels an update. |
| `wall_shake_strength` | a whole number | Aboard Ceres, how hard that shakes the room, in pixels. |
| `wall_shake_updates` | a whole number | Aboard Ceres, how many updates that shakes the room. |
| `curl_least_spacing` | a whole number | Aboard Ceres, the least a link of its tail swings before the next sets off when chance curls it; chance adds to it. |
| `lift_off_gain` | a [Pixels](shared.md#pixels) | Aboard Ceres, the speed up it gains each update as it rises from the floor, in pixels an update. |
| `lift_off_slows_above` | a whole number | Aboard Ceres, above this place down the room its rise begins to slow. |
| `lift_off_slowing` | a [Pixels](shared.md#pixels) | Aboard Ceres, the speed up it loses each update as its rise slows, in pixels an update. |
| `lift_off_ends_above` | a whole number | Aboard Ceres, above this place down the room its rise is over and its fight begins. |
| `ceres_hover_divisor` | a whole number | Aboard Ceres, how gently it is pulled to where it hovers: its pull is the distance over this. |
| `hover_wait_updates` | a whole number | Aboard Ceres, how many updates it hovers, unless it comes to its hovering place first. |
| `lunge_roll_from` | a whole number | Aboard Ceres, of the sixteen numbers chance gives, the first that has it lunge. |
| `lunge_roll_below` | a whole number | Aboard Ceres, the first of them past those that have it lunge. |
| `swoop_roll_from` | a whole number | Aboard Ceres, of the sixteen numbers chance gives, the first that has it swoop. |
| `swoop_roll_below` | a whole number | Aboard Ceres, the first of them past those that have it swoop; any other has it breathe fire. |
| `fireball_wait_updates` | a whole number | Aboard Ceres, how many updates it may spend too high to breathe fire before it swoops instead. |
| `fireball_least_speed` | a [Pixels](shared.md#pixels) | Aboard Ceres, the least speed up or down it keeps as it goes to the height it breathes fire from, in pixels an update. |
| `fireball_height` | a whole number | Aboard Ceres, how far down the room it makes for to breathe fire, in pixels. |
| `fireball_too_high` | a whole number | Aboard Ceres, above this place down the room it is too high to breathe fire. |
| `fireball_too_low` | a whole number | Aboard Ceres, at this place down the room or lower it is too low to breathe fire. |
| `fireball_updates` | a whole number | Aboard Ceres, how many updates it wavers breathing fire. |
| `fireball_divisor` | a whole number | Aboard Ceres, how gently it is pulled to where it breathes fire: its pull is the distance over this. |
| `lunge_updates` | a whole number | Aboard Ceres, how many updates a lunge may last. |
| `lunge_high_samus` | a whole number | Aboard Ceres, with Samus above this place down the room its lunge makes for lunge highest. |
| `lunge_highest` | a whole number | Aboard Ceres, how far down the room its lunge makes for over a Samus that high, in pixels. |
| `lunge_above_samus` | a whole number | Aboard Ceres, how far above Samus's middle its lunge makes for otherwise, in pixels. |
| `lunge_divisor` | a whole number | Aboard Ceres, how hard it is pulled as it lunges: its pull is the distance over this. |
| `lunge_reach` | a whole number | Aboard Ceres, how near where its lunge makes for it must come to end it, each way beyond half its body's size, in pixels. |
| `swoop_start_point` | a [Point](shared.md#point) | Aboard Ceres, where its swoop starts. |
| `swoop_begins_above` | a whole number | Aboard Ceres, above this place down the room it begins its swoop's dive. |
| `ceres_swoop_dive` | a [RidleySwoopLegData](#ridleyswooplegdata) | Aboard Ceres, the first leg of its swoop: its dive, its heading turned a little leftward. |
| `ceres_swoop_sweep` | a [RidleySwoopLegData](#ridleyswooplegdata) | Aboard Ceres, the second leg of its swoop: it sweeps leftward across the room. |
| `ceres_swoop_climb` | a [RidleySwoopLegData](#ridleyswooplegdata) | Aboard Ceres, the third leg of its swoop: it turns upward. |
| `ceres_swoop_final_climb` | a [RidleySwoopLegData](#ridleyswooplegdata) | Aboard Ceres, the last leg of its swoop: it turns the last of the way up. |
| `ceres_swoop_speed` | a [Pixels](shared.md#pixels) | Aboard Ceres, the speed its swoop moves toward, in pixels an update. |
| `fake_retreat_point` | a [Point](shared.md#point) | Aboard Ceres, beaten, where it makes for as if to leave. |
| `fake_retreat_across` | a whole number | Aboard Ceres, at this place across the room or right of it, it rises as if to leave. |
| `retreat_divisor` | a whole number | Aboard Ceres, how gently it is pulled as it leaves, and as it makes as if to: its pull is the distance over this. |
| `drops_baby_above` | a whole number | Aboard Ceres, above this place down the room it lets the capsule drop. |
| `before_retrieving_updates` | a whole number | Aboard Ceres, how many updates it hangs without the capsule before it goes down after it. |
| `gone_above` | a whole number | Aboard Ceres, above this place down the room, which is above the room, it is out of it. |
| `gone_delay_updates` | a whole number | Aboard Ceres, how many updates it is out of the room before it is gone. |
| `retreat_ceiling` | a whole number | Aboard Ceres, how far above the room's top it may fly as it leaves, in pixels. |
| `baby_fall_gain` | a [Pixels](shared.md#pixels) | Aboard Ceres, the speed down the fallen capsule gains each update, in pixels an update. |
| `baby_floor` | a whole number | Aboard Ceres, how far down the room the floor the capsule falls to is, in pixels. |
| `dust_effect` | text | The effect of dust where its tail strikes the floor, by the data file of its timeline. |
| `explosion_effect` | text | The effect of one of the blasts of its death. |
| `piece_end_effect` | text | What a piece of it goes off as when it has lasted its time, by the data file of its timeline. |
| `bounce_sound` | text | The sound of its tail striking the floor, by name. |
| `explosion_sound` | text | The sound of one of the blasts of its death. |
| `death_drops` | a whole number | How many things it drops when it is gone. |
| `touch_margin_across` | a whole number | How far left of the view's corner the window in which it meets Samus begins, in pixels. |
| `touch_margin_down` | a whole number | How far above the view's corner that window begins, in pixels. |
| `touch_window_width` | a whole number | How wide that window is, in pixels. |
| `touch_window_height` | a whole number | How tall that window is, in pixels. |
| `wing_pictures` | a list, each text | His wing pictures. |
| `tail_pictures` | a list, each text | A picture for each link of his tail but the tip. |
| `tail_tip_pictures` | a list, each text | The pictures of his tail's tip. |
| `pose_boxes` | an object, each name with a list, each a [Box](shared.md#box) | The boxes of each of his poses, by the pose's picture. |
| `flight_bounds` | a [EdgesData](shared.md#edgesdata) | The bounds of his flight, by their edges. |
| `colours` | a [RidleyColoursData](#ridleycoloursdata) | His colours as he shows himself. |
| `health_bands` | a list, each a [RidleyBandData](#ridleybanddata) | The bands of his health, or aboard Ceres of the hits he has taken. |
| `arena_colours` | a [RidleyArenaData](#ridleyarenadata); may be left out | In Norfair, the colours of his arena. |
| `death_explosions` | a list, each a [Point](shared.md#point); may be left out | Where his death's explosions are shown, from his place. |
| `breakup` | a list, each a [RidleyPieceData](#ridleypiecedata); may be left out | The pieces of his breakup. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata); may be left out | In Norfair, what his death scatters. |
| `piece_drops` | a [DropTableData](shared.md#droptabledata); may be left out | In Norfair, what the pieces of his breakup leave; nothing when not given. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata); may be left out | In Norfair, where what his death leaves is scattered. |

## SporeEmitterData

A place Spore Spawn's spores are emitted from.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies from Spore Spawn's place. |
| `y` | a whole number | How far down it lies from Spore Spawn's place. |
| `drift` | text | The way its spores drift: "left" or "right". |

## SporeSpawnHardeningData

One step of Spore Spawn's hardening.

| Value | Written as | What it is |
| --- | --- | --- |
| `shade` | text | The shade it is shown in. |
| `body` | an object, each name with an object, each name with text | The colours of its body. |
| `stalk` | an object, each name with an object, each name with text | The colours of its stalk. |
| `room` | an object, each name with an object, each name with text | The colours of the room. |

## SporeSpawnPoseData

One pose of Spore Spawn's colliders, and whether its core takes shots in it.

It has all a [ColliderPoseData](shared.md#colliderposedata) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `core_takes_shots` | true or false | Whether its core takes shots in the pose. |

## SporeSpawnScatterData

Where something Spore Spawn leaves lies about a place: some binary digits of one number drawn at random each way, less a centring.

| Value | Written as | What it is |
| --- | --- | --- |
| `across_digits` | a whole number | How many digits of the draw, from its lowest, are how far across it lies, in pixels. |
| `down_digits` | a whole number | How many digits of the draw, from its ninth, are how far down it lies, in pixels. |
| `left` | a whole number | How many pixels are taken off how far across it lies. |
| `up` | a whole number | How many pixels are taken off how far down it lies. |

## SporeSpawnShadeData

Spore Spawn's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health they are shown from. |
| `body` | an object, each name with an object, each name with text | The colours of its body. |
| `stalk` | an object, each name with an object, each name with text | The colours of its stalk. |

## SporeSpawnSporeValues

What the data file of a spore spawn spore gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `fall_distance` | a whole number | How far below where it started it is gone, in pixels. |
| `burst_timeline` | text | The timeline of its burst when it is shot, by its data file. |
| `drift` | a list, each a [Point](shared.md#point) | The steps of its drift, each how far it moves; at least one. |

## SporeSpawnValues

What the data file of a spore spawn gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `start_rise` | a whole number | How far above where it hangs for the fight it waits to begin, in pixels. |
| `descent_speed` | a whole number | How far it lowers itself each update, in pixels. |
| `ceiling_above` | a whole number | How far above where it hangs the ceiling end of its stalk is, in pixels. |
| `stalk_anchor_above` | a whole number | How far above where it hangs its stalk's bend starts from, in pixels. |
| `stalk_links` | a whole number | How many links its stalk has; its scene has a visual for each, the first at the ceiling and the rest a quarter, a half and three quarters of the way to its body. |
| `stalk_body_gap` | a whole number | How far above its middle its stalk joins it, in pixels. |
| `vertical_sway_narrowing` | a whole number | How much narrower its swing is up and down than across, in pixels. |
| `widened_sway_limit` | a whole number | The widest its swing grows to, in pixels. |
| `sway_widening` | a whole number | How much wider each closing makes its swing, in pixels. |
| `fast_swing_below` | a whole number | The health below which it swings fast. |
| `fast_sway_step` | a whole number | How many angle steps a fast swing turns each update. |
| `death_drops` | a whole number | How many things it drops when it dies, scattered below it. |
| `dust_effect` | text | The effect of the dust that bursts about it as it hardens, by the data file of its timeline. |
| `ceiling_dust_effect` | text | The effect of the dust that falls from the ceiling while it drifts back to the middle. |
| `explosion_effect` | text | The effect of the explosions on it as it dies. |
| `hardening_sound` | text | The sound of dust falling as it hardens, by name. |
| `explosion_sound` | text | The sound of an explosion on it as it dies, by name. |
| `swing_start_angle` | a whole number | The angle its swing begins at as it comes down, in the steps of an angle a whole turn has 256 of. |
| `death_drift_speed` | a whole number | How fast it drifts back to the middle once killed, in whole pixels an update. |
| `death_arrival_within` | a whole number | Within how many pixels of the middle, each way, its drift back ends. |
| `ceiling_dust_every` | a whole number | On every how manieth update of the room's clock dust falls from the ceiling while it drifts back. |
| `ceiling_dust_scatter` | a [SporeSpawnScatterData](#sporespawnscatterdata) | Where that dust falls from, about where it hangs. |
| `hardening_dust_scatter` | a [SporeSpawnScatterData](#sporespawnscatterdata) | Where the dust that bursts about it as it hardens lies, about where it is. |
| `dying_explosion_scatter` | a [SporeSpawnScatterData](#sporespawnscatterdata) | Where the explosions on it as it dies lie, about where it is. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | The box what it drops is scattered about in, from where it hangs. |
| `emitters` | a list, each a [SporeEmitterData](#sporeemitterdata) | The places its spores are emitted from. |
| `poses` | an object, each name with a [SporeSpawnPoseData](#sporespawnposedata) | The poses of its colliders, each by its name. |
| `ceiling_crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The crumbling of the ceiling it comes down from. |
| `health_shades` | a list, each a [SporeSpawnShadeData](#sporespawnshadedata) | Its colours from each health down. |
| `hardening_colours` | a list, each a [SporeSpawnHardeningData](#sporespawnhardeningdata) | The steps of its hardening; at least one. |

## TorizoDroolValues

What the data file of a torizo drool gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `drag` | a number | The speed across it loses each update. |
| `drift` | a number | The speed across it is left with once the drag has carried it past rest. |
| `floor_impact_rise` | a whole number | How far it is lifted as it lands on a floor, in pixels. |

## TorizoEggValues

What the data file of a torizo egg gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hatch_updates` | a whole number | How many updates it bounces before it hatches. |
| `quickening` | a number | The speed it gains each update, falling or charging, as a number of pixels. |
| `bounce_drag` | a number | The speed across a bounce on the floor costs it. |
| `hatch_speed` | a whole number | How fast across it moves as it hatches, in pixels an update, the way it faces. |

## TorizoEyeBeamValues

What the data file of a torizo eye beam gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `floor_impact_depth` | a whole number | How far down the block of the floor it meets it bursts, in pixels from the block's top. |

## TorizoHealthColouringData

A Torizo's colours from a health down.

| Value | Written as | What it is |
| --- | --- | --- |
| `health` | a whole number | The health they are shown from. |
| `colours` | an object, each name with an object, each name with text | The colours. |

## TorizoOrbValues

What the data file of a torizo orb gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `bounces` | true or false | Whether it bounces rather than bursting at once. |
| `bounce_drag` | a number | The speed across a bounce on the floor costs it. |
| `bounce_rise_divisor` | a whole number | One part in this many of its fall comes back as rise when it bounces. |
| `least_bounce_rise` | a number | A bounce that would rise no faster than this, as a number of pixels an update, is its landing. |
| `floor_impact_depth` | a whole number | How far down the block of the floor it lands on it bursts, in pixels from the block's top. |

## TorizoSonicBoomValues

What the data file of a torizo sonic boom gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `quickening` | a number | The speed it gains each update, as a number of pixels. |

## TorizoSuperMissileValues

What the data file of a torizo super missile gives it.

It has all a [CuedProjectileValues](#cuedprojectilevalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `throw_speed` | a whole number | The speed it is thrown at, in pixels an update. |
| `gravity` | a number | The downward speed it gains each update, as a number of pixels. |
| `held_offset` | a [Point](shared.md#point) | Where it is held, from the Torizo's place as the Torizo faces right, in pixels; as far the other way across as it faces left. |

## TorizoValues

What the data file of a torizo gives it.

It has all a [EnemyValues](shared.md#enemyvalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `start_timeline` | text | The timeline it starts on. |
| `awakening_timeline` | text | The timeline of its waking. |
| `start_look` | text | The look its body starts with. |
| `start_colouring` | text | The colouring it starts with, by name. |
| `gut_health` | a whole number | Below this health it drools, and Bomb Torizo's gut blows up. |
| `face_health` | a whole number | Below this health Bomb Torizo's face blows up. |
| `first_attack_missiles` | a whole number | With fewer missiles than this, Samus always gets its first attack. |
| `turn_delay` | a whole number | How many updates it walks on with Samus behind it before it turns. |
| `orbs_per_burst` | a whole number | How many orbs it spews at a time. |
| `orb_speed_across` | a number | The speed across of an orb as it is spewed, before chance has its say, as a number of pixels. |
| `orb_speed_up` | a number | The upward speed of an orb as it is spewed, before chance has its say. |
| `close_in_front` | a whole number | How near in front Samus must be for it to jump back, in pixels. |
| `close_behind` | a whole number | How near behind Samus must be for Bomb Torizo to swipe, in pixels. |
| `eggs_health` | a whole number | At this health or less the golden one may let out its eggs. |
| `stagger_health` | a whole number | Above this health the golden one staggers when stunned. |
| `space_jump_updates` | a whole number | How long Samus must have been in the space jump's spin, in updates, for the golden one to leap at her whatever she does. |
| `repeated_jump_steps` | a whole number | How many steps the golden one takes before it jumps back wherever Samus is. |
| `shared_fade_last_step` | a whole number | The last value of the fades' shared count at which a step of its body's fade counts as one: the step after completes a fade by that count, whatever its own steps show. Its fade's colours move in as many parts, one for each of its own steps after its first. |
| `farthest_ground_reach` | a whole number | The farthest down it ever feels for the ground as it walks, in pixels. |
| `standing_ground_reach` | a whole number | How far down it feels for the ground before it has taken a step, and as it begins to fall, in pixels. |
| `resting_fall` | a number | The speed down it presses on the ground with at rest, in pixels an update. |
| `statue_gravity` | a number | The speed down it gains each update as it falls, in pixels an update. |
| `leap_gravity` | a number | The speed down it gains each update of a leap, in pixels an update. |
| `landing_shake_strength` | a whole number | How hard the room shakes when it lands. |
| `landing_shake_updates` | a whole number | How many updates the room shakes when it lands. |
| `landing_dust_offset` | a [Point](shared.md#point) | Where the dust of its landing is left by its right foot, from its place, in pixels; as far the other way across by its left. |
| `death_explosion_flash` | a whole number | How many updates each explosion of its death flashes it. |
| `orb_from` | a [Point](shared.md#point) | Where an orb leaves it, from its place as it faces right, in pixels; as far the other way across as it faces left. |
| `sonic_boom_from_high` | a [Point](shared.md#point) | Where the higher of its sonic booms leaves it, from its place as it faces right, in pixels. |
| `sonic_boom_from_low` | a [Point](shared.md#point) | Where the lower of its sonic booms leaves it, from its place as it faces right, in pixels. |
| `jump_back_speed_across` | a whole number | How fast across it jumps back, in pixels an update. |
| `jump_back_fall` | a number | The speed down its jump back begins with, as a number of pixels an update; less than nothing, as it rises. |
| `mouth_offset` | a [Point](shared.md#point) | Where its mouth is, which it drools from, from its place as it faces right, in pixels; as far the other way across as it faces left. |
| `drool_least_fall` | a whole number | The slowest a drop of its drool starts to fall, in 256ths of a pixel an update, before what chance adds. |
| `drool_heading` | a whole number | The heading a gob from its broken gut flies along as it faces right, in turns of 256 from straight up, before what chance adds; mirrored as it faces left. |
| `drool_speed` | a whole number | How fast a gob from its broken gut flies, in 256ths of a pixel an update. |
| `gut_explosion_site` | a [Point](shared.md#point) | Where the explosions of Bomb Torizo's gut blowing up are, from its place as it faces right, in pixels. |
| `face_explosion_site` | a [Point](shared.md#point) | Where the explosions of Bomb Torizo's face blowing up are, from its place as it faces right, in pixels. |
| `low_health_explosions` | a whole number | How many explosions there are as Bomb Torizo's gut or face blows up. |
| `low_health_explosion_flash` | a whole number | How many updates those explosions flash it. |
| `gut_pieces` | a whole number | How many gobs Bomb Torizo's gut throws as it blows up. |
| `egg_from` | a [Point](shared.md#point) | Where the golden one's egg leaves it, from its place as it faces right, in pixels. |
| `egg_speed_across` | a number | How fast across the golden one's egg leaves it, as a number of pixels an update. |
| `egg_speed_up` | a number | How fast upward the golden one's egg leaves it, as a number of pixels an update. |
| `super_missile_from` | a [Point](shared.md#point) | Where the super missile the golden one has caught appears, from its place as it faces right, in pixels. |
| `eye_beam_from` | a [Point](shared.md#point) | Where the golden one's eye beam leaves it, from its place as it faces right, in pixels. |
| `eye_beam_heading` | a whole number | The heading the golden one's eye beam flies along as it faces right, in turns of 256 from straight up, before what chance adds; mirrored as it faces left. |
| `eye_beam_nearest` | a whole number | The nearest across Samus may be for the golden one to fire its eye beam, in pixels. |
| `eye_beam_farthest` | a whole number | How far across Samus must be nearer than for the golden one to fire its eye beam, in pixels. |
| `sit_nearest` | a whole number | The nearest across behind it a rolled-up Samus may be for the golden one to sit on her, in pixels. |
| `sit_farthest` | a whole number | How far across behind it a rolled-up Samus must be nearer than for the golden one to sit on her, in pixels. |
| `leap_nearest` | a whole number | The nearest across Samus may be for the golden one to leap at her, in pixels. |
| `leap_speed_across` | a whole number | How fast across the golden one leaps at her, in pixels an update. |
| `leap_fall` | a number | The speed down the golden one's leap begins with, as a number of pixels an update; less than nothing, as it rises. |
| `code_energy` | a whole number | The energy the golden one's secret code gives, held and in all. |
| `code_reserve_energy` | a whole number | The reserve energy the golden one's secret code gives, held and in all. |
| `code_missiles` | a whole number | The missiles the golden one's secret code gives, held and in all. |
| `code_super_missiles` | a whole number | The super missiles the golden one's secret code gives, held and in all. |
| `code_power_bombs` | a whole number | The power bombs the golden one's secret code gives, held and in all. |
| `death_drops` | a whole number | How many things it drops when it is gone. |
| `colourings` | an object, each name with an object, each name with an object, each name with text | Its colourings, each by its name. |
| `health_colourings` | a list, each a [TorizoHealthColouringData](#torizohealthcolouringdata); may be left out | Its colours from each health down; none when not given. |
| `glowing_bellies` | an object, each name with an object, each name with an object, each name with text | The colours of its belly glowing, each by its name. |
| `belly_glow` | a [ColourStepsData](shared.md#colourstepsdata) | The steps of its belly's glow. |
| `scattered_drops` | a [DropTableData](shared.md#droptabledata) | What its death scatters. |
| `drop_scatter` | a [ScatterData](shared.md#scatterdata) | Where what its death leaves is scattered. |
| `fight_body` | a [Box](shared.md#box); may be left out | The box of its body in its fight; none when not given. |

## TubeDropData

One drop of the tubes of Mother Brain's room as she seems to die.

| Value | Written as | What it is |
| --- | --- | --- |
| `effect` | text; may be left out | The effect shown; none when not given. |
| `shot` | text; may be left out | The shot it falls as; none when not given. |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `floor` | a whole number; may be left out | The floor it falls to; none when not given. |
| `patch` | text | The patch that takes the tube away. |
| `wait` | a whole number | How many updates pass before it. |
| `main` | true or false; may be left out | Whether it is the main drop. |
| `delay` | a whole number; may be left out | How many updates it is delayed; none when not given. |
| `half_width` | a whole number; may be left out | How far it reaches across from its middle; it has no box when not given. |
| `half_height` | a whole number; may be left out | How far it reaches up and down from its middle. |
