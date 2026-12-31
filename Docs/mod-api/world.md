# Data: world

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## BackdropBandData

A band of a banded backdrop.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The row it begins at. |
| `drift` | a [Pixels](shared.md#pixels) | How far it drifts each update. |

## BackdropBandsData

The bands of a banded backdrop, from the top down.

| Value | Written as | What it is |
| --- | --- | --- |
| `bands` | a list, each a [BackdropBandData](#backdropbanddata) | Its bands, from the top down. |
| `to` | a whole number | The row its last band ends at. |

## BackdropWaveStepsData

The steps of a wave through a backdrop's colours.

| Value | Written as | What it is |
| --- | --- | --- |
| `offsets` | a list, each a whole number | The offsets of its table. |
| `updates` | a whole number | How many updates each step lasts. |
| `down` | true or false | Whether it runs down. |
| `below_surface` | true or false | Whether it is shown below the surface. |
| `moves_down` | true or false | Whether it moves down. |
| `shown_at_start` | a whole number | The step shown at its start. |

## BitKindData

A kind of bit a look throws, `looks/<look>/bits/<kind>.json`: sparks, dust, drops, embers. Each bit is a small square of whole pixels, a round puff once it has swelled past two across, or a streak along its way, that cools through its colours as it lives, falls, slows, and meets the room's terrain as the engine works it out.

| Value | Written as | What it is |
| --- | --- | --- |
| `palette` | a list, each a list, each a number | The colours it cools through as it lives, from its first to its last, each red, green, blue and how much of it is drawn, from 0 to 1; a throw may give colours of its own in their place. |
| `cooling` | a whole number | How many updates it lives, where its throw gives no life of its own: it is gone at the end of them. |
| `step` | a whole number; may be left out | How many updates it holds each of its colours, stepping from one to the next and going out over its last 8 updates in quarter steps; where it is left out, it blends from one colour to the next over its whole life. |
| `size` | a number | How big it is as it is thrown, in whole pixels, where its throw gives no size of its own. |
| `depth` | text | Where it is drawn: one of [the depths a look draws at](names.md#look-depths). |
| `gravity` | a number; may be left out | How much faster it falls each update, in pixels an update; none for a bit that does not fall. |
| `drag` | a number; may be left out | The share of its speed it keeps each update, from 0 to 1; all of it where it is left out. |
| `lit` | true or false; may be left out | Whether the room's light falls on it, darkening it as the room is dark; where false it is drawn as it is, as a thing that gives its own light. |
| `lit_by` | a list, each text; may be left out | The kinds of light that fall on one that is lit, each one of [the kinds there are](names.md#look-light-kinds): the room's own alone where it is left out, and none for an empty list. |
| `strike` | text; may be left out | What it does where it strikes the room's terrain: `rest`, falling onto it, lies there until its life is out, and striking it any other way is gone; `gone` is gone; `pass`, or left out, passes through it. |
| `below` | text; may be left out | A line it is gone below once it falls back past it: `liquid`, the surface of the room's liquid, as lava heaved up falls back into it; `thrown`, the line it was thrown from, as sand thrown up off quicksand. None where it is left out. |
| `swell` | a number; may be left out | How many whole pixels bigger it grows each update; it keeps its size where it is left out. |
| `streak` | a number; may be left out | How long a streak it is drawn as, behind it along its way, as a share of its speed; a square where it is left out. |
| `tail` | a whole number; may be left out | How many pixels of tail it draws behind it, back along its way, one whole pixel each, each a step of its colours cooler than the one before (step, which a kind with a tail gives); none where it is left out, or while it is all but still. |

## BlockContact

What a block does to something touching it.

| Word | What it is |
| --- | --- |
| `nothing` | Nothing. |
| `hurts` | It does ongoing damage, as a spike does. |
| `carries` | It carries what stands on it sideways, as a conveyor does. |
| `pulls_down` | It pulls what is in it downward, as sand does. |
| `latch` | It can be latched onto. |
| `latch_once` | It can be latched onto once, and then breaks. |

## BlockEasingData

What eases a block's contact, and how.

| Value | Written as | What it is |
| --- | --- | --- |
| `by` | a list, each text | The equipment that eases it. |
| `contact_speed` | a [Pixels](shared.md#pixels) | Its contact speed eased. |
| `moving_contact_speed` | a [Pixels](shared.md#pixels) | Its moving contact speed eased. |
| `rise_limit` | a [Pixels](shared.md#pixels) | Its rise limit eased. |

## BlockPicturesData

The pictures of a block.

| Value | Written as | What it is |
| --- | --- | --- |
| `intact` | text; may be left out | Its picture intact. |
| `intact_parts` | a list, each text; may be left out | The pictures of its parts intact, for a block drawn in parts. |
| `intact_whole` | a [BlockWholePictureData](#blockwholepicturedata); may be left out | Its one picture intact, for a block of several tiles drawn whole: each tile shows the part of it that lies on it. |
| `hidden` | text; may be left out | Its picture hidden. |

## BlockTypeData

A kind of block: what it is, what breaks it, and what touching it does.

| Value | Written as | What it is |
| --- | --- | --- |
| `solid` | true or false | Whether it is solid. |
| `broken_by` | a list, each text; may be left out | The kinds of hit that break it. |
| `breaks_when_stood_on` | true or false; may be left out | Whether it breaks when stood on. |
| `held_by_room_object` | true or false; may be left out | Whether a room object holds it. |
| `acts_by_room_object` | true or false; may be left out | Whether it acts through a room object. |
| `stood_on_updates` | a whole number; may be left out | How many updates it is stood on before it breaks. |
| `latched_updates` | a whole number; may be left out | How many updates it holds latched. |
| `regrows_after` | a whole number; may be left out | How many updates pass before it regrows; it does not when not given. |
| `blocks_while_crumbling` | true or false; may be left out | Whether it blocks while it crumbles. |
| `records` | text; may be left out | What its breaking records. |
| `hidden_until` | a list, each text; may be left out | The kinds of hit that reveal it. |
| `revealed_by_sight` | true or false; may be left out | Whether sight reveals it. |
| `contact` | one of [BlockContact](#blockcontact); may be left out | What touching it does; nothing when not given. |
| `contact_damage_hundredths` | a whole number; may be left out | The damage touching it does, in hundredths. |
| `contact_hit` | a whole number; may be left out | The hit touching it gives. |
| `spares_body_powers` | true or false; may be left out | Whether its contact spares the powers of the body. |
| `hurts_only_under` | text; may be left out | What its hurt is felt only under. |
| `contact_speed` | a [Pixels](shared.md#pixels); may be left out | The speed its contact gives. |
| `carries_only_level` | true or false; may be left out | Whether it carries only what is level on it. |
| `moving_contact_speed` | a [Pixels](shared.md#pixels); may be left out | The speed its contact gives one moving; its contact speed when not given. |
| `rise_limit` | a [Pixels](shared.md#pixels); may be left out | The limit of the rise it allows. |
| `standing_limit` | a [Pixels](shared.md#pixels); may be left out | The limit of its hold on one standing. |
| `holds_up` | true or false; may be left out | Whether it holds up. |
| `stops_vertical_speed` | true or false; may be left out | Whether it stops speed up and down. |
| `stops_body_powers` | a list, each text; may be left out | The powers of the body it stops. |
| `feet_only` | true or false; may be left out | Whether it pulls by the feet only. |
| `stops_momentum` | true or false; may be left out | Whether it stops momentum. |
| `eased` | a [BlockEasingData](#blockeasingdata); may be left out | What eases its contact, and how. |
| `pictures` | a [BlockPicturesData](#blockpicturesdata); may be left out | Its pictures. |
| `hides_again` | true or false; may be left out | Whether it hides again as it comes back. |
| `stays_solid` | true or false; may be left out | Whether it stays solid as it breaks. |
| `breaking` | a [TimelineData](shared.md#timelinedata); may be left out | Its breaking. |
| `regrowing` | a [TimelineData](shared.md#timelinedata); may be left out | Its regrowing. |
| `break_sound` | text; may be left out | The sound of its breaking. |
| `break_sound_by_kind` | an object, each name with text; may be left out | The sound of its breaking by each kind of hit, in place of its plain one. |

## BlockWholePictureData

The one picture of a block of several tiles, and how the tiles lie on it.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture, as large as the whole block. |
| `across` | a whole number | How many tiles the block is across. |
| `down` | a whole number | How many tiles the block is down. |
| `tile_size` | a whole number | How many pixels a tile is across and down. |

## Boiling

How a hot liquid is drawn where it is drawn boiling: which of the two looks of one it has.

| Word | What it is |
| --- | --- |
| `thick` | Thick and molten, as lava: its own colour added over what lies behind it, slow heavy bubbles, a low splash that cools as it falls. |
| `thin` | Thin and caustic, as acid: what lies behind it seen through it, quick bubbles all through it, fumes, and a splash nearly water's. |

## CeresGetawayData

Ridley's getaway from Ceres: how long he flies, how the floor he flies off over turns, shrinks, drifts and is shaded, how long the warning's heading shows alone, and the colours the heading flashes through.

| Value | Written as | What it is |
| --- | --- | --- |
| `flight_updates` | a whole number | How many updates the flight lasts. |
| `shove_update` | a whole number | The update of the flight on which he throws Samus aside. |
| `shove_shake_strength` | a whole number | How many pixels each way the room is thrown by the shake that begins on that update, and for how many updates. |
| `shove_shake_updates` | a whole number | How many pixels each way the room is thrown by the shake that begins on that update, and for how many updates. |
| `turn_per_update` | a whole number | How far the floor turns each update, in 65536ths of a whole turn. |
| `size_curve` | a list, each a [CeresGetawaySizeData](#ceresgetawaysizedata) | The size the floor is shown at through the flight, a stretch after another. |
| `drift_curve` | a list, each a [CeresGetawayDriftData](#ceresgetawaydriftdata) | How far the floor drifts each update through the flight, a stretch after another. |
| `zoom_colours` | a list, each an object, each name with an object, each name with text | The floor's colours at each whole size it is shown at, from nearest to farthest: each the change of the colours of the floor's pictures, place by place, the farthest for every size past it; empty for none. |
| `heading_held` | a whole number | How many updates the warning's heading shows alone before its words begin to be typed. |
| `alarm_colours` | a list, each an object, each name with an object, each name with text | The colours the warning's heading flashes through, in order, the first after the last: each the change of the colours of the heading's lettering. The heading shows its own colours until its first step, which is the second of these. Empty for none. |

## CeresGetawayDriftData

One stretch of the floor's drift as Ridley flies off, in its own pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `across` | a whole number | How far the floor drifts across each update of the stretch. |
| `down` | a whole number | How far the floor drifts down each update of the stretch. |
| `updates` | a whole number | How many updates the stretch lasts. |

## CeresGetawaySizeData

One stretch of the size the floor is shown at as Ridley flies off, in 256ths of a floor pixel to each screen pixel.

| Value | Written as | What it is |
| --- | --- | --- |
| `from` | a whole number | The size the stretch starts at. |
| `lost_each_update` | a whole number | How much the size loses each update of the stretch. |
| `updates` | a whole number | How many updates the stretch lasts. |

## CountedItemData

An item the player holds a number of and uses up one at a time: which amount counts it, and what one does when used.

| Value | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount of the inventory that is how many the player holds, by its name. |
| `when_used` | a [ItemEffectData](#itemeffectdata) | What one does as it is used. |

## DifficultiesValues

What a game's data file of its difficulties gives: each difficulty a file may be played on, by its name.

| Value | Written as | What it is |
| --- | --- | --- |
| `difficulties` | an object, each name with a [DifficultyData](#difficultydata) | Each difficulty, by its name. A game on none of them is played as the game is. |

## DifficultyData

A difficulty (difficulties): the fact a file on it records, and what it scales.

| Value | Written as | What it is |
| --- | --- | --- |
| `fact` | text | The fact a game on this difficulty records as it begins. |
| `damage_taken` | a [ScalingData](#scalingdata); may be left out | What the damage of a hit on the player is scaled by, before anything of the player's lessens it; as it is when not given. |
| `damage_dealt` | a [ScalingData](#scalingdata); may be left out | What the damage of a hit of the player's on an enemy is scaled by; as it is when not given. |
| `damage_dealt_by` | a list, each text; may be left out | The kinds of hit whose damage on an enemy is scaled; every kind when not given. |
| `drops` | an object, each name with a [ScalingData](#scalingdata); may be left out | What a drop gives of each amount, by the amount it adds to: its quantity scaled, or no drop at all where it is scaled by nothing. |

## DoorLitData

The colours a set of graphics keeps lit through a door's transition.

| Value | Written as | What it is |
| --- | --- | --- |
| `lit` | a list, each text | Those kept lit, each six hexadecimal digits and, after a stroke, a region. |
| `lit_between_common_rooms` | a list, each text | Those kept lit between rooms that show their tiles through it. |

## DoorPassageData

The pace of the passage through every door: how far its scroll moves the view an update, and how many parts its fades out and in change the colours in. What it plays as is the cartridge's, at whatever pace this gives.

| Value | Written as | What it is |
| --- | --- | --- |
| `scroll_step` | a whole number | How far the view moves on each update of the scroll, in pixels: the cartridge's 4 ($80:AE9D). It divides 32, so that the scroll's steps fill a screen across and the play area down. The scroll takes as many updates as that many steps make, and Samus is carried through the doorway that much faster, each door's own step being written for the cartridge's 4. |
| `fade_parts` | a whole number | The parts a door's fade out and its fade in change the colours in: the cartridge's 12 ($82:D962). A fade takes a step an update through its parts and one more, and completes on the update after. |
| `cartridge_view_step` | a whole number | The cartridge's move of the view on each update of the scroll, in pixels, which each door's step for Samus is written for. |
| `elevator_down_wait_updates` | a whole number | How many updates an elevator going down rides on before its door's passage begins. |
| `setup_wait_updates` | a whole number | How many updates pass while the next room is taken to be setting up. |
| `scroll_down` | a whole number | How far down the scroll carries the view through a door up or down, in pixels: the play area's height below the HUD. |
| `upward_view_snap` | a whole number | How far below the next room's screen an upward door's scroll leaves the view, in pixels. |

## DripBlockData

A block of the room's tiles drawn over the water's drips.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number | How far across it lies. |
| `y` | a whole number | How far down it lies. |
| `picture` | text | Its picture. |

## DripsData

Where a room's water drips hang, and the blocks drawn over them.

| Value | Written as | What it is |
| --- | --- | --- |
| `drips` | a list, each a list, each a whole number | Where each drip hangs, across and down. |
| `blocks` | a list, each a [DripBlockData](#dripblockdata) | The blocks drawn over them. |

## DustScatterData

Where dust is thrown about a place.

| Value | Written as | What it is |
| --- | --- | --- |
| `width` | a whole number | How wide the box it is thrown in is. |
| `height` | a whole number | How tall the box it is thrown in is. |
| `middle_x` | a whole number | How far across the box's middle lies from the place. |
| `middle_y` | a whole number | How far down the box's middle lies from the place. |

## EquipmentData

A piece of equipment: what it lets the player do.

| Value | Written as | What it is |
| --- | --- | --- |
| `grants` | an object, each name with true or false | Each ability it grants, by name, as true: a mod laid over the file adds one, or takes one away by giving it as false. |
| `for_slots` | true or false; may be left out | Whether it is a piece for the loadout: it grants what it grants only while it is in a slot, and its switch says nothing. None for a piece that goes by its switch. |

## EquipmentListData

What each piece of a game's equipment lets the player do.

| Value | Written as | What it is |
| --- | --- | --- |
| `equipment` | an object, each name with a [EquipmentData](#equipmentdata) | Each piece of equipment, by its name. |

## GraphicsColouringsData

Which colouring of each thing a set of graphics shows: several sets draw a thing in the same colours, and its pictures are named for the colouring.

| Value | Written as | What it is |
| --- | --- | --- |
| `colourings` | an object, each name with text | The colouring's name, by the thing's. |

## HardModeData

What hard mode does beyond what the game's difficulty scales (`difficulties.json`), which is the engine's to read.

| Value | Written as | What it is |
| --- | --- | --- |
| `save_refills` | a list, each a [SaveRefillData](shared.md#saverefilldata) | What a save station fills in hard mode before it asks to save, as VARIA's refill does, each amount by so much an update. |

## InDepthBlastFormData

A blast a form begins (blast).

| Value | Written as | What it is |
| --- | --- | --- |
| `kind` | text | Which blast it is: "energy", "missile", "super_missile", "bomb", "cluster" or "puff". |
| `updates` | a number | How long it burns, in updates of the game, sixty a second. |

## InDepthBlastsData

The blasts drawn in depth.

| Value | Written as | What it is |
| --- | --- | --- |
| `forms` | an object, each name with a [InDepthBlastFormData](#indepthblastformdata) | Which blast each is and how long it burns, by the name a form begins it by (blast). |

## InDepthData

What the effects drawn in depth are told of the things they are drawn for: what each form a timeline's step names is drawn as, and each effect's form, length and brightness.

| Value | Written as | What it is |
| --- | --- | --- |
| `forms` | an object, each name with a [InDepthFormData](#indepthformdata) | What is drawn for each form, by the name a timeline's step says it by (`form`). A step that names none, or one that is not here, is shown as its picture. |
| `blasts` | a [InDepthBlastsData](#indepthblastsdata) | The blasts: which blast each is, and how long it burns. |
| `flare` | a [InDepthFlareData](#indepthflaredata) | The charge flare at Samus's cannon: what its glow is at each stage. |
| `morph_ball` | a [InDepthMorphBallData](#indepthmorphballdata) | The Morph Ball lying in its room: the colours of each of its looks. |
| `eye_beams` | a [InDepthEyeBeamData](#indeptheyebeamdata) | The space pirates' eye beams: how strong a dim one is, and how wide a flare. |
| `spits` | a [InDepthSpitsData](#indepthspitsdata) | What enemies spit and the energy they leave: what each shows at each stage. |

## InDepthEnergyBallStageData

What an eye door's spit is at one stage of its forming: a ring that tightens and fills into a ball.

| Value | Written as | What it is |
| --- | --- | --- |
| `ring` | a number | How many times its own size its ring is across; 0 for none. |
| `ring_strength` | a number | How strong its ring shows. |
| `core` | a number | The radius of the ball at its heart, in pixels of the game; 0 for none. |
| `shell` | a number | The radius of the shell about its heart, in pixels of the game; 0 for none. |
| `light` | a number | How bright its light is. |

## InDepthEnergyStageData

What the energy an enemy leaves is at one stage of its pulsing.

| Value | Written as | What it is |
| --- | --- | --- |
| `core` | a number | The radius of the ball at its heart, as a share of half its picture's width. |
| `shell` | a number | The radius of the shell about its heart, as a share of half its picture's width. |
| `ring` | a number | How far across the ring of light it throws off is, as a share of its picture's width; 0 for none. |
| `strength` | a number | How strong it shows, the brightest stage being 1. |

## InDepthEyeBeamData

The space pirates' eye beams, drawn in depth.

| Value | Written as | What it is |
| --- | --- | --- |
| `dim_strength` | a number | How strong a dim beam is (dim), a full one being 1. |
| `flare_width` | a number | How many times half its picture's width the knot of a beam's flare (flare) is across. |

## InDepthFlareData

The charge flare at Samus's cannon, drawn in depth.

| Value | Written as | What it is |
| --- | --- | --- |
| `stages` | an object, each name with a [InDepthFlareStageData](#indepthflarestagedata) | What its glow is at each stage, by the stage's picture's file name with no folder or ending. |
| `burst` | text | The stage shown as the burst at her cannon as her grapple beam leaves it, by its name among the stages. |

## InDepthFlareStageData

The flare's glow at one stage, its sizes in game pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `core` | a number | The radius of the ball at its middle. |
| `shell` | a number | The radius of the shell about the ball; none where it has no shell. |
| `straight` | a number | How far its longest spikes reach; none where it has no spikes. |
| `slanted` | a number | How far its shorter spikes reach; none where all its spikes are of one length and half as many. |
| `halo` | a number | How far across its soft glow is. |
| `light` | a number | How strong its light is. |
| `centre` | text | The colour of the ball at its middle: "beam" for the beam's colour, "light" for the beam's lighter colour, "white" for white. |
| `shell_colour` | text | The colour of its shell, said as the colour of the ball at its middle is. |

## InDepthFormData

What the effects in depth draw for a thing that shows a step of a timeline that names this form (`form` on the step): each thing it says is drawn, and what it leaves out is not.

| Value | Written as | What it is |
| --- | --- | --- |
| `blast` | text; may be left out | The blast it begins, by its name among the blasts (forms); left out where it begins none. |
| `eye_beam` | true or false; may be left out | Whether it is a space pirate's eye beam, its flare too. |
| `dim` | true or false; may be left out | Whether an eye beam is a dim one (dim strength). |
| `flare` | true or false; may be left out | Whether an eye beam is its flare: a knot alone, with no bolt. |
| `spit` | text; may be left out | Which spit it is: "fireball", "energy_ball", "blaze", "flame", "orb", "ring", "energy", "blue_ring" or "hand_fire"; left out where it is none. |
| `left` | true or false; may be left out | Whether a Fune's or a Namihe's fireball flies left; one without it flies right. |
| `sparks` | true or false; may be left out | Whether a shot of Draygon's wall cannons is still gathering its sparks. |
| `stage` | text; may be left out | The stage a spit is at, by its name among its kind's stages (energy ball stages, hand fire stages, energy stages); left out for a spit with no stages. |
| `spark` | text; may be left out | What it shows of a Wrecked Ship spark: "crackle", "drop", "skitter" or "trail"; left out where it is none. |
| `large` | true or false; may be left out | Whether a spark's crackle is a large one; one without it is a small one. |
| `beam_shot` | true or false; may be left out | Whether it is the picture of one of Samus's beam shots, which is modelled in depth. |
| `hyper` | true or false; may be left out | Whether a shot whose own timeline begins with it is a hyper shot, which cycles through the rainbow. |
| `ball_look` | text; may be left out | The look of the Morph Ball lying in its room it shows, by its name among the looks (looks); left out where it is none. |

## InDepthHandFireStageData

What a piece of the beam from Mother Brain's hand is at one stage: small and red as it is laid, white as it flares.

| Value | Written as | What it is |
| --- | --- | --- |
| `heat` | a number | How hot it is, which its brightness and whiteness go by. |

## InDepthMorphBallData

The Morph Ball lying in its room, drawn in depth.

| Value | Written as | What it is |
| --- | --- | --- |
| `looks` | an object, each name with a [InDepthMorphBallLookData](#indepthmorphballlookdata) | The item's looks, by the name a form shows each by (ball look). |

## InDepthMorphBallLookData

The colours of one of the Morph Ball's looks, each written as a picture's colour is, "#" and six figures.

| Value | Written as | What it is |
| --- | --- | --- |
| `rim` | text | The shell's colour at its edge. |
| `band` | text | The shell's colour just within its rim. |
| `core` | text | The core's colour, and that of the light it throws. |

## InDepthSpitsData

What enemies spit, and the energy they leave, drawn in depth in flight: what each is at each of its stages, by the stage's name (stage).

| Value | Written as | What it is |
| --- | --- | --- |
| `energy_ball_stages` | an object, each name with a [InDepthEnergyBallStageData](#indepthenergyballstagedata) | What an eye door's spit is at each stage. |
| `hand_fire_stages` | an object, each name with a [InDepthHandFireStageData](#indepthhandfirestagedata) | How hot a piece of the beam from Mother Brain's hand is at each stage. |
| `energy_stages` | an object, each name with a [InDepthEnergyStageData](#indepthenergystagedata) | What the energy an enemy leaves is at each stage. |

## InstrumentData

How one of the instruments music written as its notes is played on sounds, beside its sample's file and named as it is. An instrument needs none.

| Value | Written as | What it is |
| --- | --- | --- |
| `decay` | a number; may be left out | How long a note held takes to fall to a fifth of itself, in seconds, 10 at most; 0, as loud for as long as it is held, if left out. |

## ItemEffectData

What an item does to the one who uses or buys it, named in data: each thing it does is given or left out, and those given are done in the order they stand here.

| Value | Written as | What it is |
| --- | --- | --- |
| `expands` | an object, each name with a whole number; may be left out | The amounts it raises the most of, each by how much, by the amount's name. |
| `adds` | an object, each name with a whole number; may be left out | The amounts it adds to, each by how much, by the amount's name; what there is no room for is not taken. |
| `grants` | a list, each text; may be left out | The equipment it gives, by name. |
| `records` | a list, each text; may be left out | The facts it records. |

## ItemInShellData

How an item held in a shell is heard as it is collected, where that differs from its kind's own.

| Value | Written as | What it is |
| --- | --- | --- |
| `sound` | text; may be left out | Its sound; its kind's own when not given. |
| `fanfare` | text; may be left out | Its fanfare; its kind's own when not given. |

## ItemTypeData

A kind of item: what it grants, and how it is shown and announced.

| Value | Written as | What it is |
| --- | --- | --- |
| `scene` | text; may be left out | The scene a thing placed by this file is made from (definition data); none for values no thing is placed by. |
| `code` | text; may be left out | The file of code, by its path in the mod, whose functions take the place of the item's own of their names; what it has none of goes on as the item's own. |
| `name` | text | Its name. |
| `grants_equipment` | text; may be left out | The equipment it grants. |
| `expands` | text; may be left out | The amount whose capacity it raises. |
| `expands_by` | a whole number; may be left out | How far it raises the capacity. |
| `adds` | a whole number; may be left out | How much of the amount it gives; what it raises the capacity by when not given. |
| `fills` | true or false; may be left out | Whether it fills the amount. |
| `switches_off` | a list, each text; may be left out | The equipment it switches off. |
| `message` | text; may be left out | The message it shows. |
| `first_message` | text; may be left out | The message shown in that one's place the first time an item of this type is taken; that one every time when not given. |
| `picture` | text; may be left out | Its picture. |
| `timeline` | text; may be left out | Its timeline. |
| `fanfare` | text; may be left out | Its fanfare. |
| `message_hold_updates` | a whole number; may be left out | How many updates its message is held. |
| `sound` | text; may be left out | Its sound. |
| `brief_sound` | text; may be left out | The sound it is announced by where it is announced briefly, with no fanfare. |
| `brief_sound_channel` | text; may be left out | The channel its brief sound is heard on; the items' own when not given. |
| `in_shell` | a [ItemInShellData](#iteminshelldata); may be left out | How it is heard when held in a shell; as anywhere else when not given. |
| `struck_by` | a list, each text; may be left out | The kinds of hit that strike it. |

## LiquidTypeData

A kind of liquid: how it slows and harms, and how it is drawn.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name. |
| `speed_times` | a whole number; may be left out | What speed in it is multiplied by; 1 when not given. |
| `speed_over` | a whole number; may be left out | What speed in it is divided by; 1 when not given. |
| `slowing_cancelled_by` | a list, each text; may be left out | The equipment that cancels its slowing. |
| `damage_hundredths` | a whole number; may be left out | The damage it does each update, in hundredths. |
| `damage_cancelled_by` | a list, each text; may be left out | The equipment that cancels its damage. |
| `surface` | a [TimelineData](shared.md#timelinedata); may be left out | Its surface. |
| `body` | a [TimelineData](shared.md#timelinedata); may be left out | Its body. |
| `blend` | one of [OverlayBlend](#overlayblend); may be left out | How it is blended; mixed when not given. |
| `drift` | a [Pixels](shared.md#pixels); may be left out | How far it drifts each update. |
| `splash` | text; may be left out | The effect of a splash into it. |
| `splash_sound` | text; may be left out | The sound of a splash into it. |
| `splash_out_sound` | text; may be left out | The sound of a splash out of it. |
| `boils` | one of [Boiling](#boiling); may be left out | Which look of a hot liquid it has where it is drawn boiling; not given for a liquid that does not boil. |

## LookData

A look: a folder of a mod, `looks/<name>/`, whose `look.json` this is. It says what the look is a look of, the pens it draws with, each at a depth and with a shader of its own, and the file of its code, where it has any. A look sees the game and never changes it, so it stays on while play is held to the game's own.

| Value | Written as | What it is |
| --- | --- | --- |
| `of` | one of [LookOf](#lookof) | What it is a look of. |
| `hud` | a [LookHudData](#lookhuddata); may be left out | For a look of the HUD, what it is as a style of the HUD; none for a look of anything else. |
| `rooms` | a list, each text; may be left out | The rooms it is a look of, each by its file's path; none for every room of the areas it names, or every room. |
| `areas` | a list, each text; may be left out | The areas of whose rooms it is a look, each by its name; none for every area. |
| `display` | an object, each name with true or false; may be left out | What the display must be for it to be shown: each of [the display's conditions](names.md#display-conditions) by its name, with whether it must be so or must not. None for whatever the display is. |
| `pens` | an object, each name with a [LookPenData](#lookpendata) | The pens it draws with, each by a name of its own, which its code asks for it by. |
| `passes` | an object, each name with a [LookPassData](#lookpassdata); may be left out | Its passes, each by a name of its own: pictures of its own that a shader draws anew from what it drew the frame before, as a surface's waves or a trail are worked out, which its pens' shaders read. None for a look with none. |
| `code` | text; may be left out | The file of its code, by its path: one in its own folder, under `looks/`. None for a look that is data and shaders alone. |

## LookHudCountdownData

Where an escape's countdown stands with a mod's style of the HUD.

| Value | Written as | What it is |
| --- | --- | --- |
| `top` | a whole number | How far down it lies at the top of the display's middle. |
| `under_map` | a whole number | How far down it lies under the map, where the icons of what is carried have the middle. |

## LookHudData

What a look of the HUD is as a style of it: the name the player chooses it by, and how the game lays out its own HUD for it. The game draws the energy, what is carried, the map and the countdown as with its own style over the room, and the look's pens draw under it, with it and over it.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | What the player knows the style by, in the menu: the name of some of the game's words or of the mod's own, from its `languages` folder, or the words themselves. |
| `inset` | a whole number | How much further in from the display's edges the HUD is laid than with the game's own styles, in pixels, each way. |
| `glows` | true or false; may be left out | Whether the energy and what is carried are drawn with a faint glow of their own about them; not where it is left out. |
| `countdown` | a [LookHudCountdownData](#lookhudcountdowndata); may be left out | Where an escape's countdown stands; where it is left out, it comes to rest as with the game's own styles. |
| `curves_banners` | true or false; may be left out | Whether the band MODERN BANNERS shows messages on is curved, as glass seen from within; flat where it is left out. |
| `darkens_banners` | true or false; may be left out | Whether that band darkens the corners of the display while it shows, as with the game's own styles; so where it is left out. |
| `tells_done` | a list, each text; may be left out | The messages that a station's work is done, each by its name, that the look tells of itself. The game leaves such a message out only where a mod answers the decision `hud_tells_work_done` yes too, since play goes on without waiting for it. |

## LookOf

What a look is a look of.

| Word | What it is |
| --- | --- |
| `rooms` | Rooms: it is shown in each room it names, as the room is entered, and goes as the room is left. |
| `hud` | The HUD: it is a style of the HUD the player chooses in the menu beside the game's own, shown while it is the one chosen, in whatever room play is in. Its pens draw at [the HUD's depths](names.md#hud-depths), in the HUD's pixels. |
| `message` | A message: it is shown with each message shown on the band of MODERN BANNERS, whatever the HUD, made as the message is and gone with it. Its pens draw [in the band's words](names.md#message-depths), in the pixels of the standard screen. |
| `screen` | The screen over play: it is shown with whatever HUD is shown, in whatever room play is in, and is no style of it, as what a mod's online code receives is drawn over everything, a chat among it. Its pens draw at [the HUD's depths](names.md#hud-depths), in the HUD's pixels. |
| `pause_map` | The pause screen's map page: it is shown over the map while the page is, and its code is asked to `draw_map` each frame, given where the map lies, so that it may mark places on it. Its pens draw in the page's pixels. |

## LookPassData

A pass of a look's: a picture of its own, so many cells across and down, that its shader draws anew each frame in which play has moved on, from what it drew before (`last`), as a simulation steps. It lies over a part of the room, which its shader and every pen of the look are told, and every pen's shader reads it as `pass_<name>`.

| Value | Written as | What it is |
| --- | --- | --- |
| `shader` | text | The shader that draws it, by its file's path: a canvas shader in the look's own folder, a `.gdshader`. |
| `width` | a whole number | How many cells across it is. |
| `height` | a whole number | How many cells down it is. |
| `covers` | one of [PenCovers](#pencovers) | The part of the room it lies over: what the display shows, which moves with the view, or the whole room. |
| `rooms` | a list, each text; may be left out | The rooms of its look's it is made in, each by its file's path, as the look's own are named: none for every room the look is shown in. In any other it is not made, drawn or handed to a shader, and its look's code asks for it there in vain. |
| `precise` | true or false; may be left out | Whether each cell holds more than 8 bits a colour, as a simulation needs that adds small amounts up; not where it is left out. |
| `reads_solid` | true or false; may be left out | Whether its shader is given where the room is solid, a texel a tile (`look:solid`), as a pen's is; not where it is left out. |
| `reads_tiles` | true or false; may be left out | Whether its shader is given the room's tiles and the picture laid behind it as the game draws them (`look:tiles`), made for the room once and shared by every pass that asks; not where it is left out. |
| `values` | an object, each name with a list, each a number; may be left out | What its shader is given at first, each by the name of its uniform, as a pen's are. |
| `rounds` | a whole number; may be left out | How many rounds it is drawn for each update of the look clock, each round from the picture the round before drew, its shader told which round of the frame it is (`pass_round`, from nought) and how many the frame draws (`pass_rounds`): as a simulation that settles a field takes several steps a frame. Where it is left out it is drawn once a frame, however many updates the frame played (`steps`). |
| `at_rest` | true or false; may be left out | Whether it rests until its look's code has it drawn (`pass:set_resting`): its pictures are not made as the room is entered, and it is not drawn. Where it is left out it is drawn from the first. |
| `reads` | a list, each text; may be left out | The other passes of its look whose pictures its shader reads, each by its name, as `pass_<name>` and the part of the room it lies over as `pass_<name>_area`, as a pen's does: one before it in the look's data as drawn this frame, one after it as drawn the frame before. None where it reads none. |

## LookPenData

A pen of a look's: what it draws with at one depth among the room's pictures. It draws with its shader, where it has one, what it covers, and whatever the look's code draws with it.

| Value | Written as | What it is |
| --- | --- | --- |
| `depth` | text | Where it draws among the room's pictures: one of [the depths a look draws at](names.md#look-depths), just in front of what lies there; or, for a look of the HUD, one of [the HUD's](names.md#hud-depths), and for a look of a message [a message's](names.md#message-depths). |
| `shader` | text; may be left out | The shader it draws with, by its file's path: a shader in Godot's shading language in the look's own folder, a `.gdshader`. None to draw as it is told. |
| `lit_by` | a list, each text; may be left out | The kinds of light that fall on what it draws, each one of [the kinds there are](names.md#look-light-kinds): the room's own alone where it is left out, and none for an empty list, as none falls on the picture far behind the room. |
| `covers` | one of [PenCovers](#pencovers); may be left out | What it covers with its shader each frame without being told to; none for a pen that draws only what the look's code draws with it. |
| `reads_beneath` | true or false; may be left out | Whether its shader reads the picture beneath it at its depth (`hint_screen_texture`), which is copied for it; not where it is left out. Of a look of the HUD one pen may, at `under_hud`: what is beneath it is the room as it is drawn, with what the look's pens before it drew there, and none of the HUD, which is drawn in a picture of its own. |
| `reads_beneath_at` | text; may be left out | In place of reading the picture beneath it at its own depth, the depth whose picture its shader reads (`hint_screen_texture`): one of [the depths a look draws at](names.md#look-depths) drawn before its own, at which the picture is copied for it, as a pen there that reads beneath would have it copied; the copy is shared by the pens of its look that read the same depth. No pen shown copies the picture beneath between that copy and this pen, which would be the picture it read: the mod is stopped where one would. None for a pen that reads no other depth's picture. |
| `reads_solid` | true or false; may be left out | Whether its shader is given where the room is solid, a texel a tile (`look:solid`), made for the room once and shared by every pen and pass that asks; not where it is left out. |
| `reads_hud` | true or false; may be left out | For a look of the HUD, whether its shader is given the HUD as the game draws it, with what the look draws on it, as the picture `hud_picture`, as large as the display: the HUD is then drawn in that picture alone, for the pen to show. Not where it is left out. |
| `values` | an object, each name with a list, each a number; may be left out | What its shader is given at first, each by the name of its uniform: one number for a `float`, or two, three or four for a `vec2`, a `vec3` or a `vec4`, always as a list. |

## ModCapsData

What a mod that reaches its host (host) may send and be sent over its connection: its own caps, which the player approves with the host and the game holds it to. A message over one is a failure of the mod, as its code fails.

| Value | Written as | What it is |
| --- | --- | --- |
| `message_out` | a whole number | The most bytes one message the mod sends may hold, or one request's body, as UTF-8; 1 or more. |
| `message_in` | a whole number | The most bytes one message the mod is sent may hold, or one reply to a request, as UTF-8; 1 or more. |
| `per_second_out` | a whole number | The most messages and requests the mod may send in any one second; 1 or more. |
| `per_second_in` | a whole number | The most messages and replies the mod may be sent in any one second; 1 or more. |

## ModManifestData

A mod's manifest, `mod.json` at the top of its archive or folder: what the mod is, who made it, where it is updated from, the options the player switches in it, and the tags and preview pictures it is shown with. A mod has no version. A name it does not know is passed over, as the manifests of mods installed by games before 2.1.0 give their version and the game versions they were made for.

| Value | Written as | What it is |
| --- | --- | --- |
| `id` | text | What the mod is known by: lower-case letters, figures, '-' and '_'. A mod installed under an id already installed takes that one's place. |
| `name` | text | Its name, as the MODS page shows it. |
| `author` | text; may be left out | Who made it; none for a mod that does not say. |
| `description` | text; may be left out | What it does, as the MODS page shows it among its details; none for a mod that does not say. |
| `api` | a whole number; may be left out | The version of what the game offers mods' code that the mod's code is written for; null for a mod with no code. |
| `requires` | a list, each text; may be left out | The mods, by their ids, it needs switched on beside it; none for a mod that needs none. |
| `conflicts` | a list, each text; may be left out | The mods, by their ids, it cannot be switched on beside; none for a mod that has none. |
| `source` | text; may be left out | The GitHub repository whose `Mods` folder holds it, `owner/repository`, which it is updated from; none for a mod with no source to update from. The game writes it for a mod it installs from a repository. |
| `revision` | a whole number; may be left out | Its revision in source as it was installed, which the repository's list of its mods gives: the repository holds an update of it where its revision there is later. None for a mod not installed from a repository. The game writes it with source. |
| `options` | a list, each a [ModOptionData](#modoptiondata); may be left out | The parts of it the player switches on and off on their own (mod option data), in the order the mod's page lists them: an option higher in the list is laid over those below it. None for a mod that has none. |
| `settings` | an object, each name with text; may be left out | The options, by their ids, the game's settings show too, each with the tab of them it is shown on: the same switch as on the mod's page. Only an option of look or sound is shown there. None for a mod with none. |
| `host` | text; may be left out | The one host its code may reach: an exact hostname, as `example.com`, with no wildcard, no port and no address in figures, reached over `wss` and `https` on port 443 alone. None for a mod that reaches nothing. It gives its caps beside it, and the player approves both before its code may reach it. |
| `caps` | a [ModCapsData](#modcapsdata); may be left out | What it may send and be sent over its connection to its host; given exactly where it gives a host. |
| `storage` | a whole number; may be left out | How many bytes its store of its own may hold, keys and values as UTF-8, which the player approves and the game holds it to; none for a mod with no store. |
| `tags` | a list, each text; may be left out | The words it is found by, as the MODS page shows them and as its search and its TAG go by; none for a mod that gives none. |
| `previews` | a list, each text; may be left out | Its preview pictures, in the order the MODS page shows them, each by its path in the mod: a PNG. One larger than the game's standard screen is shown by its middle. None for a mod that gives none. |

## ModNeedsData

What a repository's mod needs to be played with, `needs.json` in its `Release` folder: what its manifest says of it once it is installed. None for a mod that needs nothing.

| Value | Written as | What it is |
| --- | --- | --- |
| `api` | a whole number; may be left out | The version of what the game offers mods' code that its code is written for (api). |
| `requires` | a list, each text; may be left out | The mods it needs switched on beside it (requires). |
| `conflicts` | a list, each text; may be left out | The mods it cannot be beside (conflicts). |

## ModOptionData

An option of a mod: a part of it the player switches on and off on its own, on the mod's page of the MODS page. Its files lie in the mod's folder `options/<id>/`, laid out as the mod's own are, and are laid over the game only while the mod and the option are both on.

| Value | Written as | What it is |
| --- | --- | --- |
| `id` | text | What the option is known by, which names its folder: lower-case letters, figures, '-' and '_'. |
| `name` | text | Its name, as the mod's page shows it. |
| `description` | text; may be left out | What it does, as the mod's page shows it with the cursor on it; none for an option that does not say. |
| `on` | true or false | Whether it is on when the mod is installed, until the player switches it. |

## ModPreviewData

What a mod is shown by where the player looks through their mods: a scene played as it is with the mod on, over and over, in place of its pictures.

| Value | Written as | What it is |
| --- | --- | --- |
| `scene` | a [AttractDemoData](shared.md#attractdemodata) | The scene, written as the demos the title plays are: the room, where Samus starts, what she has, what is pressed and how long it lasts. A few seconds that show what the mod does are enough. It plays by itself, so it is best without what flashes the whole screen, as a Power Bomb does. What is pressed is named as CLASSIC's inputs are, or, for a mod that gives a control scheme, as that scheme's are, which it is played with. |
| `shows_hud` | true or false; may be left out | Whether the whole of the display is shown, with the HUD, and not the room close about Samus; close when not given. |

## ModRepositoryData

A repository's list of its mods, `Mods/mods.json`: each mod it holds, by its id. A mod has no versions: its files are in `Mods/<id>/Release/`, as they are now, and what else is kept in `Mods/<id>/`, beside `Release`, is never downloaded. What a mod needs beside it is in that folder (mod needs data).

| Value | Written as | What it is |
| --- | --- | --- |
| `mods` | an object, each name with a [RepositoryModData](#repositorymoddata) | Each mod, by its id. |

## MovingBackdropData

The pictures a backdrop moves through, in turn.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | a list, each text | Its pictures, in turn. |
| `updates` | a whole number | How many updates each shows. |

## MusicEchoData

The echo of a piece written as its notes: each side's is heard on the other, duller each time.

| Value | Written as | What it is |
| --- | --- | --- |
| `after` | a number | How long after what is played it is heard, in seconds, from 0.001 to 10. |
| `gain` | a number | How many times as loud as what is played it is, 1 at most. |
| `again` | a number; may be left out | How much of it is echoed again, less than 1; 0 if left out. |

## MusicNoteData

A note of a piece written as its notes.

| Value | Written as | What it is |
| --- | --- | --- |
| `voice` | text | The voice that plays it, by the piece's name for it. |
| `pitch` | text | Its pitch: its letter, `#` or `b` if it is sharp or flat, and its octave, as `A4` (440 Hz), `F#5` or `Bb2`. |
| `at` | a number | When it begins, in seconds from the piece's start. |
| `lasts` | a number | How long it is held, in seconds. |
| `gain` | a number; may be left out | How many times as loud it is as a note that leaves this out, 100 at most. It tells only how loud the notes are against each other: the whole piece is played so that its loudest moment is half of the most a sound can be, and a quieter piece is asked for with less gain as it is played. |
| `pan` | a number; may be left out | Which side it is heard on: -1 the left, 1 the right, and 0, the middle, if left out. |

## MusicNotesData

A piece of music written as its notes, which the game plays on the game's instruments or the mod's own. Its times are in seconds, not in updates: sound goes on by its own clock, and a note's coming is far shorter than an update.

| Value | Written as | What it is |
| --- | --- | --- |
| `length` | a number | How long the piece is, in seconds, more than 0 and 10 at most. Whatever still sounds then is cut off. |
| `fade` | a number; may be left out | How long it fades for at its end, in seconds, 10 at most; 0, not at all, if left out. Leave it out of a piece that loops, which would fade before each time round. |
| `echo` | a [MusicEchoData](#musicechodata); may be left out | The echo of the whole piece; none if left out. |
| `voices` | an object, each name with a [MusicVoiceData](#musicvoicedata) | What plays the notes, by the names the piece's notes call them: each an instrument and the way it is played, so one instrument may be several voices. |
| `notes` | a list, each a [MusicNoteData](#musicnotedata) | The notes, in any order. |

## MusicVoiceData

One of the voices of a piece written as its notes: an instrument, and the way it is played.

| Value | Written as | What it is |
| --- | --- | --- |
| `instrument` | text | What it sounds as: one of the game's instruments or the mod's own, by its name. Its file is `instruments/`, the name, and `.wav`: one channel of 16 bits, which at its own rate sounds the A of 440 Hz, A4. It is held by its loop; one with none is played once. |
| `attack` | a number; may be left out | How long a note takes to come, in seconds, 10 at most; 0.004 if left out. |
| `decay` | a number; may be left out | How long a note held takes to fall to a fifth of itself, in seconds, 10 at most, 0 for one as loud for as long as it is held; as [the instrument's own](#instrumentdata) if left out. |
| `release` | a number; may be left out | How long a note takes to fall to a fifth of itself once let go, in seconds, 10 at most; 0.12 if left out. |
| `waver` | a number; may be left out | How far the pitch of a note held for more than a moment wavers, as a share of it, 1 at most; 0, not at all, if left out. |

## OverlayBlend

How a layer drawn over what lies behind it mixes with it.

| Word | What it is |
| --- | --- |
| `mix` | Drawn over it. |
| `add` | Added to it. |
| `subtract` | Taken from it. |

## OverlayLookData

How a layer over a room looks: its pictures, how it drifts, and how it is blended.

| Value | Written as | What it is |
| --- | --- | --- |
| `timeline` | a [TimelineData](shared.md#timelinedata) | Its pictures, in turn. |
| `drift` | a [FinePoint](shared.md#finepoint) | How far it drifts each update. |
| `follows_room` | a [Pixels](shared.md#pixels) | How far it follows the room for each pixel the view moves. |
| `blend` | one of [OverlayBlend](#overlayblend) | How it is blended. |
| `behind` | true or false | Whether it lies behind the room. |
| `winds` | a list, each a [Pixels](shared.md#pixels); may be left out | The winds that may blow it across, one drawn by chance; their number a power of two. |
| `winds_from` | a whole number; may be left out | The bit of the last number drawn the wind is read from. |

## PenCovers

What a pen covers with its shader each frame without being told to.

| Word | What it is |
| --- | --- |
| `view` | All of the room the display shows. |
| `room` | The whole room. |

## PickupTypeData

A kind of pickup: what it adds to, how much, and how long it lasts.

| Value | Written as | What it is |
| --- | --- | --- |
| `code` | text; may be left out | The file of code, by its path in the mod, whose functions take the place of the pickup's own of their names; what it has none of goes on as the pickup's own. |
| `name` | text | Its name. |
| `adds_to` | text | The amount it adds to. |
| `then_to` | text; may be left out | The amount it adds to once the first is full. |
| `quantity` | a whole number | How much it adds. |
| `lasts_updates` | a whole number | How many updates it lasts. |
| `size` | a whole number; may be left out | How big it is; 8 when not given. |
| `picture` | text; may be left out | Its picture. |
| `timeline` | text; may be left out | Its timeline. |
| `sound` | text; may be left out | The sound of picking it up. |

## PictureNameData

A name of a picture: the file that holds what it shows, how that is turned, and its size; or the parts it is drawn from, in place of a file.

| Value | Written as | What it is |
| --- | --- | --- |
| `id` | text; may be left out | The id of the file, as sixteen hexadecimal digits; none for a picture drawn from parts. |
| `turn` | a whole number; may be left out | The turn that makes what it shows from the file, as the number of its flags; none for one drawn from parts. |
| `size` | a list, each a whole number | Its width and height in the game's pixels. |
| `parts` | a list, each a [PicturePartData](#picturepartdata); may be left out | The pictures it is drawn from, each over those before it, within its size, clear where none lies (an empty list draws a clear picture); none for a picture stored in a file. |

## PictureNamesData

The pictures of an assets tree by their names.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | an object, each name with a [PictureNameData](#picturenamedata) | Each picture, by its name. |

## PicturePartData

A part of a picture drawn from parts: another picture, by name, or a piece of one, where it lies and its turn.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The name of the picture drawn, one stored in a file of its own. |
| `x` | a whole number | How far its left edge lies from the left edge of the whole, in the game's pixels. |
| `y` | a whole number | How far its top edge lies from the top edge of the whole, in the game's pixels. |
| `from` | a list, each a whole number; may be left out | The piece of the picture it is, as where its corner lies in it across and down and its width and height, in the game's pixels; the whole of it when not given. |
| `turn` | a whole number; may be left out | The turn it is drawn by, as the number of its flags, over its own name's; none, unturned. |

## RepositoryModData

A mod a repository holds: what it is and who made it.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name, as the MODS page shows it. |
| `author` | text; may be left out | Who made it; none for a mod that does not say. |
| `description` | text; may be left out | What it does, as the page shows it among its details; none for a mod that does not say. |
| `revision` | a whole number; may be left out | Its revision: a count raised by one whenever a file of its `Release` folder changes, which tells the game that it is an update of the one installed. The project's own are raised by its workflow (`.github/workflows/mod-revisions.yml`). None for a repository that does not count its mods' changes, whose mods are never offered as updates. |
| `options` | a list, each a [ModOptionData](#modoptiondata); may be left out | Its options (options); none for a mod that has none. |
| `settings` | an object, each name with text; may be left out | Its options the game's settings show too (settings); none for a mod with none. |
| `tags` | a list, each text; may be left out | Its tags (tags); none for a mod that gives none. |
| `previews` | a list, each text; may be left out | Its preview pictures (previews), each by its path in its `Release` folder; none for a mod that gives none. |
| `files` | an object, each name with a whole number; may be left out | The files of its `Release` folder, each by its path there, with its size in bytes, which its download is measured against. None for a repository that does not list them, whose folder the game asks GitHub's API for: that answers only so many requests an hour. The project's own are written as its mods are published (`.github/workflows/tools/public-sync.py`). |

## ScalingData

A scaling of a whole amount: so many times it, over so many.

| Value | Written as | What it is |
| --- | --- | --- |
| `times` | a whole number | What the amount is multiplied by. |
| `over` | a whole number; may be left out | What it is then divided by; one when not given. |
| `rounds_up` | true or false; may be left out | Whether what is left over of the division rounds the answer up; it is cut off when not given. |

## ScrollLayoutsData

The scroll states the game keeps past some rooms' own screens.

| Value | Written as | What it is |
| --- | --- | --- |
| `layouts` | an object, each name with a list, each one of [ScreenScroll](shared.md#screenscroll) | The states past each room's screens, by the room's layout. |

## ShopData

What a shop sells: each ware by a name, in the order they are offered.

| Value | Written as | What it is |
| --- | --- | --- |
| `wares` | an object, each name with a [WareData](#waredata) | The wares, each by its name. |

## SoundHoldData

How a sound holds the channel it sounds on (holds).

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates it holds its channel for, from the one it starts on; none for a sound that holds nothing. |
| `rank` | a whole number | Its rank: while a channel is held, a sound of a lower rank than its holder's is not heard on it. One of the same rank or a higher cuts in. |

## SoundLayersData

The layers of a sound played as several at once.

| Value | Written as | What it is |
| --- | --- | --- |
| `layers` | a list, each text | The files of its layers. |

## SoundRulesValues

What a game's data file of its sounds' rules gives the plain way with sound: which sounds hold the channel they sound on, and the music of an area whose rooms name none.

| Value | Written as | What it is |
| --- | --- | --- |
| `holds` | an object, each name with a [SoundHoldData](#soundholddata) | The hold of each sound that has one, by the sound's name. A sound not named holds nothing and is of rank 0. |
| `area_music` | an object, each name with text | The music of each area that has its own, by the area: what plays in a room of it whose version names none. |

## SpeedCurveData

A curve of speeds, one at each mark.

| Value | Written as | What it is |
| --- | --- | --- |
| `speeds` | a list, each a [Pixels](shared.md#pixels) | The speed at each mark. |

## SpokenLineStyleData

How the words a thing of a room says over play are shown: their lettering, and where they stand from the thing that says them.

| Value | Written as | What it is |
| --- | --- | --- |
| `font` | text | The data file of the lettering the words are in. |
| `rise` | a whole number | How far above the place of the thing that says them the foot of the words lies, in pixels. |

## StatueBaseData

The base of the statues.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | Its picture. |
| `offset` | a [Point](shared.md#point) | Where it lies from the statue. |

## StatueData

A guardian's statue in the hall: its pictures, where they lie, and what it leaves as it is released.

| Value | Written as | What it is |
| --- | --- | --- |
| `greying_updates` | a list, each a whole number | How long each step of its greying lasts. |
| `in_room` | true or false | Whether it stands in front of the room's tiles; otherwise it lies behind them, and the floor hides it as it sinks. |
| `bright` | text | Its picture with its eyes bright. |
| `dim` | text | Its picture with its eyes dim. |
| `dark` | text | Its picture with its eyes dark. |
| `released` | text | Its picture released. |
| `grey` | text | Its picture grey. |
| `offset` | a [Point](shared.md#point) | Where its pictures lie from the statue. |
| `grey_offset` | a [Point](shared.md#point) | Where its grey picture lies from the statue. |
| `eye_glow` | text | The timeline of its eyes' glow. |
| `particle` | text | The timeline of a particle of it. |
| `tail` | text | The timeline of a particle's tail. |
| `splash` | text | The timeline of a particle's splash. |
| `soul` | text | The timeline of its soul. |

## StatueHallData

The hall of the guardians' statue in front of Tourian: its statues, its base, its dust and its crumbling floor.

| Value | Written as | What it is |
| --- | --- | --- |
| `statues` | an object, each name with a [StatueData](#statuedata) | Each guardian's statue, by the guardian's name in lower case. |
| `base` | a [StatueBaseData](#statuebasedata) | The base of the statues. |
| `dust` | text | The timeline of a puff of dust. |
| `dust_puffs` | a whole number | How many puffs of dust are thrown at once. |
| `dust_rounds` | a whole number | How many rounds of dust are thrown. |
| `dust_updates` | a whole number | How many updates pass between rounds of dust. |
| `dust_scatter` | a [DustScatterData](#dustscatterdata) | Where the dust is thrown. |
| `floor_crumble` | a [PatchSequenceData](shared.md#patchsequencedata) | The floor's crumbling. |
| `quake_sound` | text | The sound of the quake as the statue sinks. |
| `release_sound` | text | The sound of a guardian's release. |
| `eye_glow_updates` | a whole number | How long a light at a guardian's eyes lasts before it bursts, in updates. |
| `sparks` | a whole number | How many sparks a light at a guardian's eyes bursts into. |
| `descent_delay` | a whole number | How long the statue waits once all four guardians are grey, in updates. |
| `descent_distance` | a whole number | How far the statue sinks, in pixels. |
| `descent_step` | a [Pixels](shared.md#pixels) | How far the statue sinks each update, in pixels. |
| `shake_updates` | a whole number | How long a shake is kept going each time it is asked for, in updates. |
| `settle_updates` | a whole number | How long after it is entered the hall may settle, in updates. |

## WareData

One thing a shop sells: what it costs and what the buyer gets.

| Value | Written as | What it is |
| --- | --- | --- |
| `price` | an object, each name with a whole number | What it costs: how much of each currency, by the amount's name. All of it is paid, or nothing is bought. |
| `gives` | a [ItemEffectData](#itemeffectdata) | What the buyer gets. |
