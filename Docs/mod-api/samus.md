# Data: samus

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes.

## Aim

Where a weapon points, relative to the way its holder faces. Held apart from facing.

| Word | What it is |
| --- | --- |
| `forward` | Straight ahead. |
| `diagonal_up` | Ahead and upward. |
| `up` | Straight up. |
| `diagonal_down` | Ahead and downward. |
| `down` | Straight down. |

## AmountEmptyHitData

The hit a player takes while an amount would drain and there is none left.

| Value | Written as | What it is |
| --- | --- | --- |
| `damage` | a whole number | How much damage it does. |
| `kinds` | a list, each text | The kinds it carries, by name. |
| `every` | a whole number; may be left out | How many updates with none left pass from one hit to the next; none for a hit every update. |

## AmountRuleData

A rule by which one of the player's amounts drains and fills as play goes on, and what follows when there is none of it left to drain: air that is used up under a liquid and comes back above it, say.

| Value | Written as | What it is |
| --- | --- | --- |
| `amount` | text | The amount, by its name in the inventory. |
| `drains_when` | a [PlayerWhenData](#playerwhendata); may be left out | When it drains; none for one that this rule never drains. |
| `drain` | a whole number; may be left out | How much is taken each time it drains; none for one. |
| `drain_every` | a whole number; may be left out | How many updates of draining pass from one taking to the next; none for one taken every update. |
| `fills_when` | a [PlayerWhenData](#playerwhendata); may be left out | When it fills, on an update it does not drain; none for whenever it does not drain. |
| `fill` | a whole number; may be left out | How much is put back each time it fills; none for one that this rule never fills. |
| `fill_every` | a whole number; may be left out | How many updates of filling pass from one putting back to the next; none for one put back every update. |
| `with` | a list, each a [AmountRuleNumbersData](#amountrulenumbersdata); may be left out | Other numbers for the rule while the player can do something, the first whose ability they have standing: a piece of equipment that makes the amount last longer. None for a rule whose numbers nothing changes. |
| `empty_hit` | a [AmountEmptyHitData](#amountemptyhitdata); may be left out | The hit the player takes while it would drain and there is none left; none for no hit. |
| `empty_condition` | text; may be left out | The condition the player is kept in while it would drain and there is none left, by its name in their values; none for none. |

## AmountRuleNumbersData

A rule's numbers while the player can do something.

| Value | Written as | What it is |
| --- | --- | --- |
| `needs` | text | What the player must be able to do for these to stand, by its name in the inventory. |
| `drain` | a whole number; may be left out | How much is taken each time it drains; none for the rule's own. |
| `drain_every` | a whole number; may be left out | How many updates of draining pass from one taking to the next; none for the rule's own. |
| `fill` | a whole number; may be left out | How much is put back each time it fills; none for the rule's own. |
| `fill_every` | a whole number; may be left out | How many updates of filling pass from one putting back to the next; none for the rule's own. |

## ArmCannonAimData

How the cover of Samus's arm cannon is shown at one aim.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | a list, each text | Its pictures, from slightly to fully open, which other aims may show turned otherwise. |
| `turn` | a whole number | The turn they are shown by, as the number of its flags; 0 as they lie. |

## ArmCannonData

The cover of Samus's arm cannon.

| Value | Written as | What it is |
| --- | --- | --- |
| `steady_updates` | a whole number | How many updates it is held steady. |
| `offset` | a [Point](shared.md#point) | Where the corner of its pictures lies from its middle, which they are turned about. |
| `opened_by` | a list, each text | The weapons that open it. |
| `aims` | an object, each name with a [ArmCannonAimData](#armcannonaimdata) | How it is shown at each aim, each with as many pictures. |
| `places` | an object, each name with a list, each a [ArmCannonPlaceData](#armcannonplacedata) | Where its middle lies at each step of each timeline, by the timeline. |

## ArmCannonPlaceData

Where the middle of the cover of Samus's arm cannon lies at one step of a timeline; nowhere when it gives nothing.

| Value | Written as | What it is |
| --- | --- | --- |
| `x` | a whole number; may be left out | How far across it lies. |
| `y` | a whole number; may be left out | How far down it lies. |
| `aim` | text; may be left out | The aim it is shown at; it is not shown when not given. |
| `in_front` | true or false; may be left out | Whether it is drawn in front of her. |

## ArmourData

An armour of the player's: what a hit's damage is divided by while they can do what it is named for.

| Value | Written as | What it is |
| --- | --- | --- |
| `ability` | text | The ability that is the armour: it counts while equipment switched on grants it. |
| `divides_by` | a whole number | What damage is divided by with it, 1 or more. |

## BallRollData

The roll of Samus's ball.

| Value | Written as | What it is |
| --- | --- | --- |
| `look` | text | The look it rolls in. |
| `radius` | a whole number | Its radius. |

## BodyPowerData

A power of Samus's body: the harm it does, and its kinds of hit.

| Value | Written as | What it is |
| --- | --- | --- |
| `damage` | a whole number | The damage it does. |
| `kinds` | a list, each text | Its kinds of hit. |

## CartridgeInkData

An ink of a colouring as the cartridge gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `address` | text; may be left out | The address in the cartridge its colour is read from, in hexadecimal. |
| `colour` | text; may be left out | Its colour, as six hexadecimal digits. |

## ChargeFlareData

The values of Samus's charge flare.

| Value | Written as | What it is |
| --- | --- | --- |
| `shows_from` | a whole number | The charge it shows from. |
| `sparks_from` | a whole number | The charge it sparks from. |
| `hyper_picture_updates` | a whole number | How many updates each step of the hyper beam's count back is held. |
| `hyper_first_picture_updates` | a whole number | How many updates the first step of the hyper beam's count back is held. |
| `pictures` | an object, each name with a [FlarePicturesData](#flarepicturesdata) | Where its pictures lie, by the beams. |
| `main` | a [TimelineData](shared.md#timelinedata) | The timeline of its glow; it loops, and the grapple's glow takes it up where it loops to. |
| `slow_right` | a [TimelineData](shared.md#timelinedata) | The timeline of its slow sparks, facing right. |
| `slow_left` | a [TimelineData](shared.md#timelinedata) | The timeline of its slow sparks, facing left, each step as long as the same step facing right. |
| `fast_right` | a [TimelineData](shared.md#timelinedata) | The timeline of its fast sparks, facing right. |
| `fast_left` | a [TimelineData](shared.md#timelinedata) | The timeline of its fast sparks, facing left, each step as long as the same step facing right. |
| `places` | an object, each name with an object, each name with an object, each name with a [Point](shared.md#point); may be left out | Where it is shown, by stance, facing and aim. |
| `grapple_places` | an object, each name with an object, each name with an object, each name with a [Point](shared.md#point); may be left out | Where it is shown while she grapples, by stance, facing and aim. |
| `turning_places` | an object, each name with a [Point](shared.md#point) | Where it is shown while she turns, by the way held. |

## DeathData

How Samus's death plays: its fades, its music, her pose, the flash and the whiteout.

| Value | Written as | What it is |
| --- | --- | --- |
| `fade_parts` | a whole number | The parts of the fade of everything but her. |
| `music_set` | text | The set of music its music is in. |
| `music` | text | Its music. |
| `music_wait` | a whole number | How many updates pass before its music. |
| `pose_first_updates` | a whole number | How long her pose's first picture shows. |
| `before_flash_updates` | a whole number | How long her pose shows before the flash. |
| `flash_updates` | a whole number | How long the flash lasts. |
| `flash_first_wait` | a whole number | The updates before the flash's first colouring. |
| `flash` | a list, each a [DeathFlashStepData](#deathflashstepdata) | The flash's colourings, in turn. |
| `flash_last_shade` | a whole number | The step of her death's colours shown on the flash's last update. |
| `whiteout` | a list, each text | The colours everything whitens through, in turn. |
| `whiteout_resting` | a whole number | The step of the whiteout it rests at. |
| `whiteout_last` | a whole number | The last step of the whiteout. |
| `final_fade_wait` | a whole number | The wait before the final fade. |

## DeathFlashStepData

A step of the flash of Samus's death.

| Value | Written as | What it is |
| --- | --- | --- |
| `shade` | a whole number | The step of her death's colours shown. |
| `updates` | a whole number | How many updates it shows for. |

## DodgeHitData

The hit the player's body delivers through a dodge, to each thing it passes through once.

| Value | Written as | What it is |
| --- | --- | --- |
| `damage` | a whole number | How much damage it does before its target's reaction. |
| `kinds` | a list, each text | The kinds it carries, by name. |
| `knockback` | a number; may be left out | How many pixels an update what it hurts is pushed back; none for no knockback. |
| `knockback_updates` | a whole number; may be left out | How many updates what it hurts is pushed back for; none for no knockback. |

## FlarePicturesData

Where the pictures of the charge flare of some beams lie.

| Value | Written as | What it is |
| --- | --- | --- |
| `folder` | text | The folder of the pictures of its glow and of its sparks facing left, which are in the beams' colours. |
| `x` | a whole number | How far across they lie. |
| `y` | a whole number | How far down they lie. |
| `sparks_right` | a [FlareSparksData](#flaresparksdata) | Where the pictures of its sparks facing right lie, which are in the same colours whatever the beams. |

## FlareSparksData

Where the pictures of the charge flare's sparks facing right lie, for some beams.

| Value | Written as | What it is |
| --- | --- | --- |
| `folder` | text | The folder of the pictures. |
| `x` | a whole number | How far across they lie. |
| `y` | a whole number | How far down they lie. |

## GrappleLineData

The pictures of the grapple beam's line.

| Value | Written as | What it is |
| --- | --- | --- |
| `spacing` | a whole number | How far apart its pictures lie. |
| `picture_updates` | a whole number | How many updates each picture is held. |
| `first_picture_updates` | a whole number | How many updates the first picture is held. |
| `rope` | a list, each a [GrappleRopeWayData](#grappleropewaydata) | The ways the rope is shown. |
| `rope_of_angle` | a list, each a whole number | The way the rope is shown at each angle, by its place in the list of them from 0: 256 angles to a turn, clockwise from straight up. |
| `end` | a list, each text | The pictures of its end. |
| `end_updates` | a whole number | How many updates each picture of its end is held. |
| `offset` | a [Point](shared.md#point) | Where its pictures lie from its points, about which the rope's are turned. |

## GrappleRopeWayData

One way the rope of the grapple beam's line is shown, by how the line lies.

| Value | Written as | What it is |
| --- | --- | --- |
| `pictures` | a list, each text | Its pictures, in the order they are gone through, which other ways may show turned otherwise. |
| `turn` | a whole number | The turn they are shown by, as the number of its flags; 0 as they lie. |

## GrappleStopData

An exact angle at which a swing stopped by Samus's hand on the shortest line leaves her in a pose of its own.

| Value | Written as | What it is |
| --- | --- | --- |
| `angle` | a whole number | The angle, in 65536ths of a turn. |
| `kind` | text | The pose: held crouched ("held") or against a wall ("wall"). |
| `facing` | text | The way she faces: "left" or "right". |
| `x` | a whole number | How far across her place lies from what holds the line. |
| `y` | a whole number | How far down her place lies from what holds the line. |

## GrappleSwingData

The numbers of the grapple beam's swing, as the cartridge has them. Speeds of turning are in 256ths of an angle step an update, a step being a 256th of a turn; lengths are in pixels.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a whole number | What swings her back toward hanging straight down each update, in the lower half of the turn. |
| `push` | a whole number | What a held direction adds to the swing each update. |
| `correction` | a whole number | What is added besides when the swing turns against the side she hangs on. |
| `most_turning` | a whole number | The fastest the swing turns, either way. |
| `jump_kick` | a whole number | The kick a fresh press of the jump gives the swing while a bounce off the ground lasts. |
| `kick_decay` | a whole number | How much of that kick each update that meets nothing takes away. |
| `still_kick` | a whole number | The turning a held direction kicks a still swing hanging straight down to. |
| `resting_turning` | a whole number | A swing hanging straight down that turns slower than this stops. |
| `submerged_share` | a whole number | The share of gravity, of the push and of the jump's kick a swing under a liquid takes: one part in so many. |
| `submerged_turn_share` | a whole number | The parts of its turning, out of submerged turn parts, a swing under a liquid turns through each update. |
| `submerged_turn_parts` | a whole number | The parts a swing's turning under a liquid divides into. |
| `upper_share` | a whole number | The share of gravity and of the correction the swing takes above the level of what holds it: one part in so many. |
| `bounce_updates` | a whole number | The updates after a bounce off the ground in which the jump adds its kick. |
| `length_step` | a whole number | How far a press of up or down draws the line in or lets it out each update. |
| `shortest` | a whole number | The shortest the line is drawn in to. |
| `longest_let_out` | a whole number | The longest down lets the line out to. |
| `length_cap` | a whole number | Down cuts a line this long or longer to this length instead of letting it out. |
| `shortening_probe` | a whole number | How far beyond the line's end the point a shortening line tests lies: her hand's end. |
| `lengthening_probe` | a whole number | How far beyond the line's end the point a lengthening line tests lies: her feet's end. |
| `body_point_spacing` | a whole number | How far apart the points along her body a swing tests are, the first this far beyond her hand. |
| `body_points` | a whole number | How many points along her body a swing tests, from her hand toward her feet. |
| `stopping_points` | a whole number | The points nearest her hand whose strike, on the shortest line, stops the swing instead of bouncing it. |
| `anchor_toward_positive` | a whole number | How far into its block what holds the line sits on an axis the line does not run back along. |
| `anchor_toward_negative` | a whole number | How far into its block what holds the line sits on an axis the line runs back along. |
| `release_lead` | a whole number | The angle steps a still release's speed across leads the line by. |
| `release_lead_per_step` | a whole number | The angle steps that lead loses for each whole step of the swing's turning. |
| `retraction` | a whole number | How the line's length changes each update from the moment it takes hold: it draws itself in. |
| `long_line` | a whole number | A line this long or longer as it takes hold is shortened by long line shortening. |
| `long_line_shortening` | a whole number | How much a long line is shortened as it takes hold. |
| `fast_turning` | a whole number | While the swing turns this fast or faster, either way, the view follows her slowly. |
| `wall_jump_window` | a whole number | The updates after a wall held by the line is let go in which the jump still jumps off it. |
| `wall_jump_probe` | a whole number | How far, in pixels, a wall is felt for on the side she faces in that window. |
| `stops` | a list, each a [GrappleStopData](#grapplestopdata) | The exact angles at which a swing stopped by her hand on the shortest line leaves her in a pose of its own. |
| `body_left` | a list, each a [Point](shared.md#point) | Where her place lies from the end of the line she holds, facing left, for each way the line can run counted round from straight up. |
| `body_right` | a list, each a [Point](shared.md#point) | Where her place lies from the end of the line she holds, facing right, for each way the line can run counted round from straight up. |

## HandItemData

Something the controls can be armed with: what a shot with it armed fires.

| Value | Written as | What it is |
| --- | --- | --- |
| `used_by` | text; may be left out | The intent that uses it, by name: what its own button gives, and what the shot is with it armed. An item with none cannot be used. |
| `fires` | text; may be left out | The weapon fired with it armed; empty for none, and the beam when not given. |
| `fires_in_ball` | text; may be left out | The weapon laid with it armed in the morph ball; empty for none, and the bomb when not given. |

## HitConditionData

A condition a hit of some kind puts the player in as it hurts them.

| Value | Written as | What it is |
| --- | --- | --- |
| `condition` | text | The condition, by its name in the player's values. |
| `updates` | a whole number | How many updates it holds for. |

## MoveData

How the player gains and loses speed across in one state of moving.

| Value | Written as | What it is |
| --- | --- | --- |
| `acceleration` | a number | The speed gained each update, in pixels. |
| `top_speed` | a number | The speed gained no more than. |
| `deceleration` | a number | The speed lost each update once nothing moves the player on. |
| `slope_acceleration` | a number; may be left out | The speed gained each update the player travels down sloped ground, and lost each update they travel up it; none for values a slope changes nothing of. With it, a speed past the top speed is not cut to it at once: it loses the deceleration each update until it is there. |
| `slope_top_speed` | a number; may be left out | The most speed a slope's gain takes the player to; none for the top speed. |

## PlayerConditionData

A condition the player may be put in, by its name in their values: what it takes from them while it holds. One that says nothing takes nothing, and is only a fact about them that what shows them, and anything else, may ask.

| Value | Written as | What it is |
| --- | --- | --- |
| `takes_control` | true or false; may be left out | Whether it takes their control: what they hold and press asks nothing of them. None for one that leaves it. |
| `swaps` | an object, each name with text; may be left out | The actions it swaps, each by name with the one it is read as: left as right and right as left reverses their steering. None for one that swaps nothing. |
| `steers_toward` | true or false; may be left out | Whether it steers them toward the place it was given as it began: the way toward that place is held for them, whatever they hold of left and right. None for one that does not. |
| `speed_halvings` | a whole number; may be left out | How many times it halves the distance their own movement takes them across each update; none for none. |
| `shows` | text; may be left out | What it asks to have shown, by a name of the game's own, which only what draws reads; none for nothing. |

## PlayerMediumData

How the player moves in one medium: air, water, lava and the like.

| Value | Written as | What it is |
| --- | --- | --- |
| `gravity` | a number | The speed gained falling, each update. |
| `fall_speed_limit` | a number | The speed of falling gained no more than. |
| `jump_speed` | a number | The speed up a jump begins with. |
| `boosted_jump_speed` | a number; may be left out | The speed up a boosted jump begins with; a plain jump's when not given. |
| `wall_jump_speed` | a number; may be left out | The speed up a wall jump begins with; a plain jump's when not given. |
| `boosted_wall_jump_speed` | a number; may be left out | The speed up a boosted wall jump begins with; a wall jump's when not given. |
| `knockback_up_speed` | a number; may be left out | The speed up a knockback begins with; none when not given. |
| `moves` | an object, each name with a [MoveData](#movedata) | How the player moves across in each state of moving, by its name. |
| `moves_with` | an object, each name with an object, each name with a [MoveData](#movedata); may be left out | Move values that stand in place of a state's own while the player can do something, by the name of what they must be able to do and then the state's name: a piece of equipment that, switched on, changes how they gain and lose speed. Of several they can do, the first written that names the state stands. None for a medium whose moves nothing changes. |
| `speeds` | an object, each name with a number; may be left out | The other speeds of the medium, each by its name. |
| `picture_hold` | a whole number; may be left out | How many updates each picture is held longer in the medium. |

## PlayerValues

What the data file of a player gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `code` | text; may be left out | The file of code, by its path in the mod, whose functions take the place of the player's own of their names; what it has none of goes on as the player's own. |
| `states` | an object, each name with text; may be left out | The file of code of each of the player's states that has one, by the state's name in the reference, as "running_state": its functions take the place of the state's own of their names, from the next time the state is begun. |
| `half_width` | a whole number | How far the body reaches to each side of its middle, in pixels. |
| `knockback_updates` | a whole number | How many updates a knockback lasts. |
| `most_whole_across` | a whole number | The most whole pixels one move of the player's own across goes, either way: its own speed with whatever is given it from outside, a carry or a push, counted together. Only the whole pixels are held to it; the move's part of a pixel is kept. |
| `invincible_updates` | a whole number | How many updates after being hurt the player cannot be hurt again. |
| `turn_pictures` | a list, each a whole number | How many updates each picture of turning around on the ground is held, in order: the turn lasts as long as they do. None turns at once. |
| `land_effect` | text | The effect left at the player's feet on landing, by the data file of its timeline; empty for none. |
| `climb_per_pixel` | a whole number | The most pixels climbed for each pixel moved across a slope. |
| `starting_energy` | a whole number | The energy the player starts a new game able to hold, and with. |
| `starting_capacities` | an object, each name with a whole number; may be left out | The most of each other amount the player starts a new game able to hold, by the amount's name, holding none of it: a currency, or an item held by count. None for a player who starts able to hold energy alone. |
| `amount_rules` | a list, each a [AmountRuleData](#amountruledata); may be left out | The rules by which the player's amounts drain and fill as play goes on, applied in the order written; none for a player whose amounts change only as they are spent and given. |
| `light` | a [LightData](shared.md#lightdata); may be left out | The light the player carries, while they have the ability it needs; none for a player who carries none. |
| `loadout_slots` | a whole number; may be left out | How many slots the player's loadout has; none for no loadout. |
| `ledge_grace_updates` | a whole number; may be left out | For how many updates after walking off a floor the jump pressed still jumps as from the ground; none for no such grace. |
| `jump_press_buffer_updates` | a whole number; may be left out | A jump pressed in the air, held on or let go, counts as pressed afresh on the update after the player lands when it was pressed no more than this many updates before that update; none for a press that is not kept. |
| `dash_ends_when_let_go` | true or false; may be left out | Whether a dash that has become momentum is lost as the dash action is let go; none for one that is kept. |
| `dodge_action` | text; may be left out | The action whose press dodges, by name: a short burst ahead during which no hit lands on the player. None for no dodge. |
| `dodge_speed` | a number; may be left out | How many pixels an update a dodge moves; none for no dodge. |
| `dodge_updates` | a whole number; may be left out | How many updates a dodge lasts; none for no dodge. |
| `dodge_needs` | text; may be left out | What the player must be able to do to dodge, by its name in the inventory; none for nothing. |
| `conditions` | an object, each name with a [PlayerConditionData](#playerconditiondata); may be left out | The conditions the player may be put in, by name, each saying what it takes from them while it holds. None for a player who is put in none. |
| `hit_conditions` | an object, each name with a [HitConditionData](#hitconditiondata); may be left out | The condition a hit puts the player in as it hurts them, by the name of a kind the hit carries; none for none. |
| `dodge_wait_updates` | a whole number; may be left out | How many updates pass after a dodge ends before the next may begin; none for no wait. |
| `dodge_hit` | a [DodgeHitData](#dodgehitdata); may be left out | The hit the player's body delivers through a dodge; none for a dodge that hurts nothing. |
| `swing` | a [SwingData](#swingdata); may be left out | The player's swing; none for a player who has none. |
| `swings` | an object, each name with a [SwingData](#swingdata); may be left out | The player's other swings, by name, asked after swing and in the order written: the first whose action is pressed as it asks (asked), where the player is as it needs them (in air), is struck. None for a player with no more than the one. |
| `can_crouch` | true or false | Whether the player can crouch. |
| `crouch_while_running` | true or false | Whether pressing down while running crouches; when not, the player runs on. |
| `can_crawl` | true or false | Whether the player can take the low form. |
| `can_jump_while_crawling` | true or false | Whether the player can jump while in the low form. |
| `crawl_needs` | text | The equipment that must be switched on for the player to take the low form; empty when none is needed. |
| `jump_while_crawling_needs` | text | The equipment that must be switched on for the player to jump while in the low form; empty when none is needed. |
| `wall_jump_reach` | a whole number | How near a wall must be, in pixels, for the player to jump off it. A game's player may find the wall its own way. |
| `stored_dash_updates` | a whole number; may be left out | For how many updates a dash at its full speed, once stored, is kept to launch the player; none for a player who stores no dash. |
| `stored_dash_launch_speed` | a number; may be left out | The speed a stored dash launches the player at, in pixels an update. |
| `own_blast_throw_updates` | a whole number; may be left out | For how many updates a blast of the player's own throws them, as a knockback throws them, without hurting; none for not at all. |
| `can_wall_jump` | true or false; may be left out | Whether the player, in the air with a wall within wall jump reach, jumps off it as the jump is pressed. |
| `wall_jump_needs` | text; may be left out | What the player must be able to do to jump off a wall, by its name in the inventory; none for nothing. |
| `air_jumps` | a whole number; may be left out | How many times the player may jump again in the air before they next stand on the ground; none for never. |
| `air_jump_needs` | text; may be left out | What the player must be able to do to jump again in the air, by its name in the inventory; none for nothing. |
| `crouch_pictures` | a list, each a whole number | How many updates each picture of crouching down is held, in order; none crouches at once. |
| `stand_pictures` | a list, each a whole number | How many updates each picture of standing up from a crouch is held, in order; none stands at once. |
| `crawl_enter_pictures` | a list, each a whole number | How many updates each picture of taking the low form is held, in order; none takes it at once. |
| `crawl_leave_pictures` | a list, each a whole number | How many updates each picture of leaving the low form is held, in order; none leaves it at once. |
| `landing_pictures` | a list, each a whole number | How many updates each picture of the player's settling after landing on their feet is held, in order. Settled, a jump already held may once more count as pressed afresh, where the game gives the player that. |
| `jump_start_pictures` | a list, each a whole number | How many updates each picture of a jump's gathering is held, in order: a jump from the ground gathers itself that long, moving nothing, before it rises. |
| `jump_buffer_updates` | a whole number | A jump still held as the player lands or finishes a turn counts as pressed afresh on the next update when it has been held for fewer updates than this; zero for no such thing. |
| `jump_cut_speed` | a number | The upward speed a jump is cut to when the jump action is let go early, as a number of pixels. |
| `crawl_bounce_speed` | a number | The upward speed the low form bounces with on landing from a fast fall; zero for no bounce. |
| `crawl_second_bounce_speed` | a number | The upward speed of the low form's second bounce, which follows its first. |
| `crawl_bounce_fall_speed` | a whole number | The least falling speed, in whole pixels, at which the low form bounces on landing. |
| `jump_boost_needs` | text | The equipment that, switched on, gives jumps their boosted speeds; empty when nothing does. |
| `dash_action` | text | The action that, held while running, builds a dash: speed on top of running that is kept as momentum through the air. Empty when the player cannot dash. |
| `dash_acceleration` | a number | The speed a dash gains each update, as a number of pixels. |
| `dash_cap` | a number | The most speed a dash adds. |
| `dash_boost_needs` | text | The equipment that, switched on, raises the most speed a dash adds; empty when nothing does. |
| `boosted_dash_cap` | a number | The most speed a dash adds while that equipment is switched on. |
| `forms` | an object, each name with a whole number | How far the body reaches above and below its middle in each form, in pixels, by the form's name. The engine's states use "standing", "crouching" and "crawling"; a game's own states may add forms. |
| `mediums` | an object, each name with a [PlayerMediumData](#playermediumdata) | How the player moves in each medium, by its name. One of them is named "air". |
| `jumpless_turn_aims` | a list, each one of [Aim](#aim) | The aims in which a turn begun standing takes no jump: a jump pressed during it starts none, and the turn runs its time out. The way held still keeps it reversing, as in any turn. |
| `timelines` | an object, each name with a [TimelineData](shared.md#timelinedata); may be left out | The timelines the player is shown by, each by its name: a look's, then the way faced, then the aim ("standing_right_up"), or with less of that where there is none so exact, and those passed through from one look to another ("falling_to_standing_right"). |
| `muzzles` | an object, each name with an object, each name with an object, each name with a [Point](shared.md#point); may be left out | Where the player's shots leave them, from their own place, by stance, facing and aim; a shot for which none is given leaves from the edge of the body. The plain player's stances are "standing" and "running". |
| `armours` | a list, each a [ArmourData](#armourdata); may be left out | The player's armours, the strongest first: the first whose ability they have divides the damage of a hit and of what goes on hurting them. None for a player without armour. |
| `low_energy` | a whole number | The energy at or below which the player is low on it, and is warned. |
| `reserve_amount` | text; may be left out | The amount that is the player's reserve: with their energy gone and any of it left, it is poured into their energy and they live. None for a player with none. |
| `ongoing_damage_cancelled_by` | an object, each name with a list, each text; may be left out | For each source of ongoing damage, the equipment any of which, switched on, cancels it. |

## PlayerWhenData

A question asked of the player as they are on an update: everything it gives must hold, and one that gives nothing always holds.

| Value | Written as | What it is |
| --- | --- | --- |
| `submerged` | true or false; may be left out | Whether their head must be under the room's liquid, or must not be; none for either. |
| `in_liquid` | true or false; may be left out | Whether their feet must be in the room's liquid, or must not be; none for either. |
| `medium` | text; may be left out | The medium they must be moving in, by its name; none for any. |
| `on_ground` | true or false; may be left out | Whether they must be on the ground, or must not be; none for either. |
| `can` | text; may be left out | What they must be able to do, by its name in the inventory; none for nothing. |

## PowerBombValues

What the data file of a power bomb gives it.

| Value | Written as | What it is |
| --- | --- | --- |
| `fuse_updates` | a whole number | How many updates the bomb lies there before its blast begins. |
| `blast_reaches` | a list, each a whole number | How far the blast reaches across on each of its updates, in pixels. |
| `flash_blast_reaches` | a list, each a whole number | How far the blast a crystal flash starts reaches across on each of its updates, in pixels, from the update it begins. |
| `height_parts` | a whole number | The blast reaches this many parts up and down… |
| `width_parts` | a whole number | …for every this many parts it reaches across: to the nearest pixel for what it hits, rounded down for the terrain. |
| `rehit_after` | a whole number | How many updates after the blast's hit has landed on something that is not an enemy it can land on it again. An enemy it is the enemy's own wait after the hit that keeps it off. |
| `reach_after_respawning_kill` | a whole number | How far the blast reaches across, for the rest of an update's sweep of the enemies, once it has killed one that comes back: the cartridge's sweep keeps its reach across where a death leaves that enemy's mark of coming back, which is this much, or nothing for an enemy that stays dead. |
| `oval_points` | a whole number | How many points the oval's outline is drawn with. |
| `blast_ovals` | a list, each a whole number | How far across the oval shown on each update of the blast is, in pixels; nought shows none. |
| `blast_glows` | a list, each a whole number | The colour the blast adds inside its oval on each of its updates: red, green and blue in one number. |
| `flash_blast_ovals` | a list, each a whole number | How far across the oval shown on each update of a crystal flash's blast is. |
| `flash_blast_glows` | a list, each a whole number | The colour a crystal flash's blast adds inside its oval on each of its updates. |

## SamusCartridgeColoursData

How the cartridge colours Samus's pictures, by which a sprite sheet made for it is coloured.

| Value | Written as | What it is |
| --- | --- | --- |
| `shades` | an object, each name with an object, each name with a [CartridgeInkData](#cartridgeinkdata) | Each colouring's inks, by the ink's number, by the colouring. |
| `pictured` | an object, each name with a list, each text | The colourings each picture is stored in, by the picture. |
| `unpictured` | text | The colouring her body is stored in. |
| `frames` | an object, each name with a list, each a list, each a whole number | The cartridge's poses and animation frames that draw each picture, by the picture. |

## SamusColoursData

Samus's colourings: what each shows, and which she shows for her suits, beams, hurts and death.

| Value | Written as | What it is |
| --- | --- | --- |
| `starting` | text | The colouring of her suit at the start. |
| `starting_beams` | text | The colouring of her beams at the start. |
| `beams` | an object, each name with text | The colouring of each set of beams, by the beams. |
| `suits` | an object, each name with text | The colouring of each suit, by the suit. |
| `hurt` | text | The colouring of a hurt's flash. |
| `drain_flash` | an object, each name with text | The colouring she flashes while something drains her, by the suit. |
| `death` | a [SamusDeathColoursData](#samusdeathcoloursdata) | The colourings of her death. |
| `glows` | an object, each name with a [SamusGlowData](#samusglowdata) | Her glows, by name. |
| `shades` | an object, each name with an object, each name with an object, each name with text | Each colouring's colours, by the place it colours, by the colouring. |
| `cartridge` | a [SamusCartridgeColoursData](#samuscartridgecoloursdata) | How the cartridge colours her pictures. |

## SamusDeathColoursData

The colourings Samus shows as she dies.

| Value | Written as | What it is |
| --- | --- | --- |
| `suits` | an object, each name with a list, each text | The colourings of each suit, in turn, by the suit. |
| `suitless` | a list, each text | The colourings of her without her suit, in turn. |
| `whiteout` | a list, each text | The colourings of the whiteout, in turn. |

## SamusGlowData

One of Samus's glows: the colourings it shows in turn.

| Value | Written as | What it is |
| --- | --- | --- |
| `steps` | a list, each a [SamusGlowStepData](#samusglowstepdata) | Its steps, in order. |
| `loops_from` | a whole number; may be left out | The step it goes back to after its last; it ends there when not given. |
| `past_end` | a list, each a [SamusGlowStepData](#samusglowstepdata) | The colourings a place past its last step reads, in order from the first such place: what the cartridge finds past the end of the glow's table, where another glow it shares its place with has left that place. None for a glow that shares its place with nothing that goes further. |

## SamusGlowStepData

One step of a glow of Samus's.

| Value | Written as | What it is |
| --- | --- | --- |
| `shade` | text | The colouring it shows, by name. |
| `updates` | a whole number | How many updates it shows for. |

## SamusGrappleData

The values of Samus's grapple beam.

| Value | Written as | What it is |
| --- | --- | --- |
| `extend_speed` | a [Pixels](shared.md#pixels) | How fast it extends straight. |
| `extend_diagonal_speed` | a [Pixels](shared.md#pixels) | How fast it extends diagonally. |
| `length_each_update` | a whole number | How much longer it grows each update. |
| `substeps` | a whole number | The substeps of each update it is moved in. |
| `pickup_reach` | a whole number | How near it picks up a pickup. |
| `pickup_delay` | a whole number | How many updates pass before it picks up. |
| `shock_invincible_updates` | a whole number | How many updates she is unhittable after a shock. |
| `shock_knockback_updates` | a whole number | How many updates a shock knocks her back. |
| `reach` | a whole number | How far it reaches. |
| `refire_updates` | a whole number | How many updates from its firing a line still reaching out is fired afresh when she aims another way. |
| `damage` | a whole number | The damage it does. |
| `firing_beams` | text | The beams it fires as. |
| `swing` | a [GrappleSwingData](#grappleswingdata) | The numbers of its swing. |
| `line` | a [GrappleLineData](#grapplelinedata) | The pictures of its line. |

## SamusValues

What the data file of a samus gives it.

It has all a [PlayerValues](#playervalues) has, and:

| Value | Written as | What it is |
| --- | --- | --- |
| `hurt_flash_coloured_counts` | a whole number | The counts of a hurt, from its first, that colour her with its flash: the hurt's colouring and her suit's turn about. |
| `spark_windup_glow_updates` | a whole number | How many updates a shinespark's glow lasts from its windup's start. |
| `spark_glow_updates` | a whole number | How many updates a shinespark's glow lasts from each update it flies or crashes. |
| `spark_finished_glow_updates` | a whole number | How many updates a shinespark's glow lasts from the end of its crash. |
| `weapons` | an object, each name with text | The data files of her weapons, each by the weapon's name. |
| `hand_items` | an object, each name with a [HandItemData](#handitemdata); may be left out | What the controls can be armed with, by name, equipment or an amount she carries, in the order the choice goes round them, with what each fires. With nothing armed she fires the beam, and lays bombs in the ball. |
| `varia_damage_over` | a whole number | With the Varia suit on, a hit does its damage over this many. |
| `gravity_damage_over` | a whole number | With the Gravity suit on, a hit does its damage over this many. |
| `run_stride_updates` | a list, each a whole number | How many updates each picture of her running stride lasts, from its first to its last. |
| `dash_stride_updates` | a list, each a whole number | How many updates each picture of the stride lasts while a dash carries her, with the speed booster off. |
| `boost_stride_updates` | a list, each a whole number | How many updates each picture of the stride lasts while the speed booster's dash carries her, at each stage of its boost: a stride's worth for the first stage, then the next stage's, to the last, at which she is boosting. |
| `boost_stride_counts` | a list, each a whole number | How many strides she must complete, dashing, at each stage of the boost before the stage is done. |
| `boost_stage_step` | a whole number | How many stages one done stage of the boost climbs, to the last at most. |
| `standing_turn_pictures` | a list, each a whole number | How many updates each picture of her turn standing with her arm level is held, in order; every other turn's are the turn's own. |
| `stored_shine_updates` | a whole number | How many updates a stored shine lasts. |
| `stored_shine_sound_updates` | a whole number | How many updates after a shine is stored its sound is heard. |
| `hurt_sound_count` | a whole number | The count of a hurt on which it is heard. |
| `hurt_recovery_count` | a whole number | The count a hurt reaches on which the sound it cut short is asked for again. |
| `hurt_end_count` | a whole number | The count a hurt ends on reaching. |
| `spark_hurt_count` | a whole number | The count a flying shinespark holds a hurt at, on every update it moves her. |
| `shinespark_lift` | a whole number | How many pixels a shinespark begun out of a jump lifts her as its windup starts. |
| `shinespark_windup_updates` | a whole number | How many updates a shinespark winds up for before it launches straight up by itself. |
| `shinespark_speed` | a number | The speed across a shinespark launches at, as a number of pixels. |
| `shinespark_top_speed` | a number | The most speed a shinespark reaches across; it gains the pull of gravity each update. |
| `shinespark_rise_gain` | a number | The upward speed a rising shinespark gains in its first update; the gain itself grows by the pull of gravity each update. |
| `shinespark_most_rise` | a whole number | The most whole pixels a shinespark rises in one update. |
| `shinespark_least_energy` | a whole number | The energy below which a shinespark ends. |
| `bomb_spread_wind_up_updates` | a whole number | How long holding down can go on winding a bomb spread up. |
| `bomb_spread_updates_per_pixel` | a whole number | How many updates of winding a bomb spread up throw it a pixel an update higher. |
| `bomb_spread_fuses` | a list, each a whole number | How long each bomb of a spread lies before it bursts, left to right. |
| `charge_sound_updates` | a whole number | How many updates into a charge its sound begins. |
| `special_attack_updates` | a whole number | How many updates the attack must be held, with a beam that charges, before a special attack is let loose. |
| `breath_bubble_effect` | text | The bubble her breath lets out under water, by the data file of its timeline; empty for none. |
| `breath_bubble_every` | a whole number | A bubble may rise on every count of the clock that this divides. |
| `breath_bubble_hold_updates` | a whole number | How many updates a bubble holds the next one off. |
| `breath_mouth_above_top` | a whole number | How far above the top of her body her mouth is taken to be, when it is asked whether it is under water. |
| `breath_bubble_below_top` | a whole number | How far below the top of her body a bubble starts. |
| `breath_low_sound` | text | The two sounds of a bubble, by name; a number drawn picks one. |
| `breath_high_sound` | text | The two sounds of a bubble, by name; a number drawn picks one. |
| `wall_jump_effect` | text | The dust a wall jump kicks up as it begins, by the data file of its timeline; empty for none. |
| `wall_jump_effect_behind` | a whole number | How many pixels behind her middle a wall jump's dust is left. |
| `shinespark_echo_shot` | text | The echoes a shinespark throws off as it ends, by the data file of their shot; empty for none. |
| `shinespark_echo_pool` | text | The pool of her weapons' places an echo let go takes one of, by name. |
| `hazard_invincible_updates` | a whole number | How many updates after something of the room itself hurts her, as a spike does, she cannot be hurt again. |
| `room_damage_sound` | text | The sound of the room's heat or liquid wearing her down, by name; empty for none. |
| `room_damage_sound_every` | a whole number | That sound is heard on every so many updates of the game's clock. |
| `room_damage_sound_least_energy` | a whole number | The least energy she must have for that sound to be heard. |
| `hazard_knockback_updates` | a whole number | How many updates such a hurt throws her back for. |
| `bomb_jump_fuse_left` | a whole number | How many updates of its fuse a bomb she laid has left when it throws the morph ball lying against it. |
| `hard_landing_speed` | a whole number | The least falling speed, in whole pixels, at which her landing is a hard one, with its own sound. |
| `shinespark_crash_updates` | a whole number | How many updates she is held where a shinespark ended. |
| `shinespark_crash_radius_step` | a whole number | How far the echoes of a shinespark's crash move out or in each update, in pixels. |
| `shinespark_crash_circling_radius` | a whole number | How far out the echoes of a shinespark's crash circle from, in pixels. |
| `shinespark_crash_turn` | a whole number | How far each echo of a shinespark's crash turns an update. |
| `shinespark_view_lag_across` | a whole number | How far behind her flight across, in whole pixels, the view takes her to have stood at most in a shinespark. |
| `shinespark_view_lag_up` | a whole number | How far behind her flight upward, in whole pixels, the view takes her to have stood at most in a shinespark. |
| `shove_fall_speed` | a whole number | How fast she falls as she is shoved aside, in pixels each update. |
| `beam_holds_bombs_off_updates` | a whole number | How many updates a fired beam keeps her own bombs from throwing her: the update it is fired on and those after it. |
| `missile_holds_bombs_off_updates` | a whole number | How many updates a fired missile or super missile keeps her own bombs from throwing her. |
| `wall_jump_effect_raised` | a whole number | How many pixels above where it is left a wall jump's dust is drawn: left where the cartridge leaves it, at the bottom row of her body, it showed too far beneath her as she rose. Its place, which says when it leaves the view, is the cartridge's; only its picture is raised. |
| `scope_shot_wait` | a whole number | The wait between her shots that the X-ray scope holds her weapons at, on every update its time stands still. |
| `smallest_upright_half_height` | a whole number | The least half height of an upright body, in pixels. With no room above or below, a body shorter than this, the ball's, stays as it is where an upright one is put in the crouch. |
| `two_go_growth` | a whole number | How much a body must grow, in pixels, for the blocks to be felt for in two goes: such a growth is first tried to the middle of the block step it ends in, and stops there when that is blocked. |
| `foot_contacts` | a list, each a whole number | The pictures of her stride on which a foot comes down, counted from nought. |
| `pace_after_echo_turned_away` | a whole number | The stage whose pace the stride takes after the boost's echo was turned away: the cartridge picks it by the number the echo's sound has, which is what the request leaves where it would leave how many were waiting. |
| `front_view_lift` | a whole number | How far the cartridge's turn to face the screen lifts her, out of a body of another height, in pixels. |
| `unfelt_damage` | a whole number | The damage, once her suit has lessened it, that the cartridge takes for none at all where a shot of her own lands on her ($91:DF51). |
| `weapon_flash_updates` | a whole number | How many updates longer a weapon's hit makes an enemy flash than a blow of her body does. |
| `missile_impact_wait` | a whole number | The longest wait between her shots a missile's explosion leaves. |
| `echo_every` | a whole number | How many updates pass between one echo of hers being left and the next. |
| `echo_departure_speed` | a whole number | How fast her echoes close on her when she slows, in pixels an update. |
| `echo_levelling` | a whole number | How fast her echoes draw level with her, in pixels an update. |
| `drained_landing_counts` | a whole number | How many counts her landing on her knees, drained, holds for, the update she lands on counting the first: Up is taken only once they have run out, as the cartridge's drained crouch takes it only from its held kneel, after its landing. |
| `wall_jump_shake_updates` | a whole number | For how many updates an enemy she launches a wall jump from is shown shaken. |
| `suit_collect_screen_place` | a [Point](shared.md#point) | Where on the screen she is put as she collects a suit, in pixels from the view's corner. |
| `bomb_burst_beam_explosion_size` | a whole number | The width and height of a beam's explosion that the burst of a bomb is sent on as, in pixels. The cartridge's beam's explosion is its middle point alone; this is the least a projectile that meets anything may be. |
| `bomb_burst_missile_explosion_size` | a whole number | The width and height of a missile's explosion that the burst of a bomb is sent on as, in pixels. |
| `visor_below_body_top` | a whole number | How far below the top of her body a standing figure's visor is, in pixels, where her visor's light stands before any picture of hers has shown one. |
| `visor_toward_facing` | a whole number | How far toward the way she faces, from the middle of her body, a standing figure's visor is, in pixels. |
| `spacetime_pinch_reach_least` | a number | How far the tear of the Spacetime Beam reaches about her as the beam is pressed, in pixels of the game. |
| `spacetime_pinch_reach_gathered` | a number | How far the tear of the Spacetime Beam reaches about her as the warp's second ends, in pixels of the game. |
| `spacetime_pinch_reach_charged` | a number | How far the tear of the Spacetime Beam reaches about her at the reset, in pixels of the game. |
| `step_bubble_footfalls` | a list, each a whole number | The pictures of her stride, counted from nought, on which a foot comes down ahead of her and bubbles rise from it under water. |
| `body_glow_shining_strength` | a number | How strongly her body's light falls about her while her body shines. |
| `body_glow_flash_strength` | a number | How strongly her body's light falls about her through a crystal flash, the brightest of them. |
| `body_glow_shining_reach` | a number | How far her body's light reaches while her body shines, as a scale of its picture. |
| `body_glow_flash_reach` | a number | How far her body's light reaches through a crystal flash, as a scale of its picture. |
| `reserve_refill_per_update` | a whole number | How much energy the reserve tanks give back each update while refilling her. |
| `crystal_flash_energy_below` | a whole number | The energy below which a crystal flash can start. |
| `crystal_flash_ammunition` | a whole number | How much of each kind of ammunition a crystal flash uses up. |
| `crystal_flash_energy_each` | a whole number | How much energy each piece of ammunition becomes in a crystal flash. |
| `crystal_flash_drain_every` | a whole number | How many updates pass between one piece of ammunition and the next in a crystal flash. |
| `crystal_flash_rise_updates` | a whole number | How many updates she rises for as a crystal flash begins. |
| `crystal_flash_rise_step` | a whole number | How far she rises in each of them, in pixels. |
| `crystal_flash_finish_updates` | a whole number | How many updates a crystal flash's finish goes on for after the one that takes the last of her ammunition: its three pictures end on the eighth, which shows her standing, and the ninth lets her go. |
| `crouch_jump_lift` | a whole number | How many pixels a jump from a crouch with her arm level lifts her before it begins. |
| `spin_landing_pictures` | a list, each a whole number | How many updates each picture of her settling after landing from a spin or a wall jump is held, in order. |
| `wall_jump_ready_pictures` | a list, each a whole number | How many updates each picture of a spin that has found a wall to jump from is held, in order: the spin stays ready to jump off the wall as long as they last. |
| `charged_spin_updates` | a whole number | How many updates of the charge it takes for a spin jump to hurt what it touches. |
| `charge_pulse_updates` | a whole number | How many updates of the charge it takes for her suit to pulse with a full charge. |
| `bomb_spread_charge_updates` | a whole number | How many updates of the charge it takes for a bomb spread to be let loose from the ball. |
| `ice_special_attack_circle_radius` | a whole number | How far from her, in pixels, the ice special attack's lights circle her. |
| `ice_special_attack_circle_hold_updates` | a whole number | How long she is kept from firing each update the ice special attack's lights circle her. |
| `wave_special_attack_starts` | a list, each a [Point](shared.md#point) | Where each of the wave special attack's four lights starts, from her, in pixels. |
| `xray_widening_step` | a number | How much faster the X-ray scope's cone opens each update, in 256ths of a turn: it opens by nothing at first, and each update by this much more than the update before. |
| `xray_aim_bands` | a list, each a whole number | The angles of the X-ray scope from straight up, in 256ths of a turn, at which her look changes: from looking up to raised, to level, to lowered, to looking down. |
| `xray_warm_up_updates` | a whole number | How many updates the X-ray scope takes to open, in which the run action is not looked at. |
| `xray_closing_updates` | a whole number | How many more updates the X-ray scope holds her and the room once the run action is found let go; the update after them lets go. |
| `xray_widest_half_width` | a whole number | The widest the X-ray scope's cone opens to each side of its middle, in 256ths of a turn. |
| `xray_swing_step` | a whole number | How far the X-ray scope's cone swings each update up or down is held, in 256ths of a turn. |
| `xray_reach` | a whole number | How far the X-ray scope sees, in pixels. |
| `xray_standing_eye_height` | a whole number | How far above her middle the scope looks from while she stands, in pixels. |
| `xray_crouching_eye_height` | a whole number | How far above her middle the scope looks from while she crouches, in pixels. |
| `xray_eye_ahead` | a whole number | How far ahead of her middle, the way she faces, the scope looks from, in pixels. |
| `fast_fall_look_speed` | a whole number | The whole pixels an update a plain fall must reach for its fast-fall pictures to be shown. |
| `wall_jump_launch_pictures` | a list, each a whole number | How many updates each picture of a wall jump's launch is held, in order, before its spin begins. |
| `spin_start_updates` | a whole number | How many updates a spin jump shows its first picture for, before it turns. |
| `spin_turn_pictures` | a list, each a whole number | How many updates each picture of a turn of the plain spin is held, in order: they come round after its first. |
| `space_jump_turn_pictures` | a list, each a whole number | How many updates each picture of a turn of the space jump's spin is held, in order. |
| `screw_attack_turn_pictures` | a list, each a whole number | How many updates each picture of a turn of the screw attack's spin is held, in order. |
| `underwater_spin_sound_pictures` | a list, each a whole number | The pictures of a spin, counted from its first (nothing) and on through its turns as they come round (a turn's first being one), on whose last update a spin wholly under a liquid that hinders her asks for the underwater spin's sound, as the cartridge's spin movement asks for it by the frame her pose's animation is on. |
| `body_powers` | an object, each name with a [BodyPowerData](#bodypowerdata); may be left out | The powers of her body, each by its name. |
| `grapple_origins` | an object, each name with an object, each name with an object, each name with a [Point](shared.md#point); may be left out | Where her grapple leaves her, by stance, facing and aim. |
| `shot_heights` | an object, each name with a whole number; may be left out | The height of her shots, by her look. |
| `grapple` | a [SamusGrappleData](#samusgrappledata); may be left out | Her grapple beam. |
| `charge_flare` | a [ChargeFlareData](#chargeflaredata); may be left out | Her charge flare. |
| `arm_cannon` | a [ArmCannonData](#armcannondata); may be left out | The cover of her arm cannon. |
| `ball_roll` | a [BallRollData](#ballrolldata); may be left out | The roll of her ball. |
| `suit_light` | a [SuitLightData](#suitlightdata) | The light of her suit as she takes one up. |
| `special_attacks` | an object, each name with text; may be left out | The special attacks, by the one beam she must carry for each: the data file of the shot of its four lights. |
| `bomb_spread_throws` | a list, each a [FinePoint](shared.md#finepoint) | How each bomb of a spread is thrown, left to right, across and down, in pixels an update. |
| `special_attack_trails` | an object, each name with text | The special attacks whose last two lights are shots of their own, by the beam: the data file of that shot. |

## ScanEntryData

What the scan log shows of a creature, or of a power-up, beside its text.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text; may be left out | The words that name a power-up, its message's title; none for a creature, whose name is its entry's own. |
| `had_with` | text; may be left out | What she has once she has found a power-up: the equipment, or the amount it lets her carry more of. None for a creature. |
| `figures` | an object, each name with text; may be left out | A power-up's figures as they are written, by the name of each, whose words are "scan_figure_" and that name. |
| `width` | a whole number | How wide the creature is as the log shows it, in pixels: what of its pictures lies outside is not shown. |
| `height` | a whole number | How tall it is, in the same. |
| `pieces` | a list, each a [ScanPieceData](#scanpiecedata) | The pictures it is made of, the hindmost first. |
| `shaded_by` | text; may be left out | The data file of a Torizo whose colours at its full health the pictures are shown in; none for the pictures' own. |
| `health` | a whole number; may be left out | Its health; none for one that has none to show. |
| `contact` | a whole number; may be left out | What touching it costs; none for one that has none to show. |
| `attacks` | an object, each name with a whole number; may be left out | What its attacks cost, by the name of each, whose words are "scan_attack_" and that name. |
| `takes` | an object, each name with a number; may be left out | How much of a weapon's harm it takes, by the weapon: 1 for all of it, 2 for twice it. One not here does it none. |

## ScanPieceData

One of the pictures a creature is made of in the scan log.

| Value | Written as | What it is |
| --- | --- | --- |
| `picture` | text | The picture, by its path in the assets. |
| `x` | a whole number; may be left out | How far across its corner lies from the creature's, in pixels; none for at it. |
| `y` | a whole number; may be left out | How far down it lies. |

## ScannedCreaturesData

Which creatures the scanner reads, what each is told of as, those that differ only in colour or size being one, and what the scan log has of each.

| Value | Written as | What it is |
| --- | --- | --- |
| `creatures` | an object, each name with text | The name of the creature's entry, by the data file its values are read from. One not here is not read. |
| `entries` | an object, each name with a [ScanEntryData](#scanentrydata) | What the scan log shows of each entry, by its name. Its own name and its text are words, "scan_name_" and "scan_text_" with the entry's name after. |
| `items` | an object, each name with a [ScanEntryData](#scanentrydata) | What the scan log shows of each of her power-ups, by its entry's name, whose text is "scan_text_" and that name; one is listed once she has it. |

## SidesData

A pair of places across, left and right.

| Value | Written as | What it is |
| --- | --- | --- |
| `left` | a whole number | The left. |
| `right` | a whole number | The right. |

## SuitFlairData

The suit put on her piece by piece from the item she took as she takes one up, in place of the light's look, which the cartridge has not. The light lasts as long as the cartridge's does and she is where the cartridge puts her; only where the item's message waits for the suit to be on (message after) is she held longer.

| Value | Written as | What it is |
| --- | --- | --- |
| `pieces` | an object, each name with a list, each a whole number | The pieces the suit comes in, each by name: its part of her front view, as [left, top, width, height] in her pixels from the middle of her picture. |
| `order` | a list, each a list, each text | The pieces by name in the order they come to her, the pieces of one step coming together. |
| `walk_speed` | a number | How fast she is shown walking from where she stood to where the light puts her, which the cartridge does at once, in pixels an update. |
| `walk_most` | a whole number | The most updates that walk takes: from further away she is shown walking faster. |
| `hop` | a whole number | How many updates she is shown hopping up at the end of that walk, where the light puts her higher than she stood, and how high over her way she hops, in pixels. |
| `hop_height` | a whole number | How many updates she is shown hopping up at the end of that walk, where the light puts her higher than she stood, and how high over her way she hops, in pixels. |
| `turn` | a whole number | How many updates she is shown turning to face the screen once there. |
| `stride` | a whole number | How many updates each picture of her stride is shown as she walks. |
| `glows` | an object, each name with text | The colour each suit, by name, glows in, as hex; a suit it does not name glows in the mean of the colours it gives her, which for one of mixed hues is paler or redder than it looks. |
| `dim` | a number | How dark the room is made while the suit is put on her, nought to one: darkening as the item rises out of her and lit again as the last pieces close the suit on her. |
| `rise` | a whole number | How many updates the item she took takes to rise out of her to its place over her, once she stands there. |
| `lead` | a whole number | How many updates pass before the first piece sets out. |
| `every` | a whole number | How many updates pass between one step's pieces setting out and the next's. |
| `travel` | a whole number | How many updates a piece takes to come to her. |
| `settle` | a whole number | How many updates a piece glows in the suit's colour once it is on her. |
| `finale_pause` | a whole number | How many more updates pass before the last step's pieces set out, which end it. |
| `finale_travel` | a whole number | How many updates the last step's pieces take to come to her. |
| `finale_updates` | a whole number | How many updates the burst lasts as the last pieces come on, and how far it reaches, in pixels. |
| `finale_reach` | a whole number | How many updates the burst lasts as the last pieces come on, and how far it reaches, in pixels. |
| `hangs_at` | a list, each a whole number | Where the item hangs over her, as [across, down] in pixels from the middle of her picture. |
| `afterglow` | a list, each a whole number | The levels of her outline's pulses once she is let go, of the light's full level. |
| `afterglow_every` | a whole number | How many updates pass from one pulse of her outline to the next; it shows for the first half of them. |
| `message_after` | a whole number | How many updates pass after the light goes out before the item's sound and message come, where its announcement waits for the suit to be on: she is held where she was put until then, as play goes on about her. |
| `rise_sound` | text | The sound heard as the item begins to rise out of her, by its name among the game's sounds; none when empty. |
| `piece_sound` | text | The sound heard as each step's pieces come on her, by its name among the game's sounds; none when empty. |
| `piece_rise` | a number | How much higher each step's piece sound is pitched than the step's before, of its own pitch. |
| `finale_sound` | text | The sound heard as the last step's pieces close the suit on her, in place of the piece sound; the piece sound when empty. |

## SuitLevelsData

The levels of a suit's light.

| Value | Written as | What it is |
| --- | --- | --- |
| `starts` | a list, each a whole number | The levels of red, green and blue it starts at. |
| `settles` | a list, each a whole number | The levels of red, green and blue it settles at. |
| `music_as_it_ends` | text; may be left out | The music its light asks for again as it goes out, behind whatever music waits; none for a light that asks for none. |

## SuitLightData

The light of Samus's suit as she takes one up.

| Value | Written as | What it is |
| --- | --- | --- |
| `wait` | a whole number | How many updates pass before it. |
| `lines` | a whole number | Its lines. |
| `appearing_lines` | a whole number | Its lines appearing. |
| `narrow` | a whole number | How narrow it is. |
| `even_until` | a whole number | Where it is even until. |
| `curve_from` | a [SidesData](#sidesdata) | Where its curve starts, left and right. |
| `curve_width` | a whole number | The width of its curve. |
| `thinning_from` | a [SidesData](#sidesdata) | Where its thinning starts, left and right. |
| `thinning_step` | a whole number | The step of its thinning. |
| `thinned_at` | a whole number | Where it is thinned. |
| `speed` | a whole number | The speed it starts at. |
| `speed_gain` | a whole number | The speed it gains. |
| `speed_loss` | a whole number | The speed it loses. |
| `least_speed` | a whole number | The least of its speed. |
| `whitening` | a whole number | Its whitening. |
| `settling` | a whole number | Its settling. |
| `full_level` | a whole number | The level of it full. |
| `white` | a list, each a whole number | The levels of red, green and blue of white. |
| `suits` | an object, each name with a [SuitLevelsData](#suitlevelsdata) | The levels of each suit's light, by the suit. |
| `flair` | a [SuitFlairData](#suitflairdata); may be left out | The suit put on her piece by piece in place of the light's own look; none has the light show as the cartridge's does. |

## SwingAsk

How the press of a swing's action asks for the swing.

| Word | What it is |
| --- | --- |
| `pressed` | At the press itself. |
| `tapped` | As the action is let go, having been held for fewer updates than the swing says. |
| `held` | As the action has been held for as many updates as the swing says. |

## SwingData

A swing of the player's: a blow struck from where they stand, through poses, each with the box it strikes in.

| Value | Written as | What it is |
| --- | --- | --- |
| `action` | text | The action whose press swings, by name. |
| `needs` | text; may be left out | What the player must be able to do to swing, by its name in the inventory; none for nothing. |
| `asked` | one of [SwingAsk](#swingask); may be left out | How the press of its action asks for it; none for at the press itself. |
| `held_updates` | a whole number; may be left out | For one asked for by holding, how many updates the action is held before it is struck; for one asked for by a tap, the updates a press must be shorter than. None for a tap of any length. |
| `in_air` | true or false; may be left out | Whether it is struck in the air and not from standing: the player goes on moving as one falling does through it, and it ends as they land. None for one struck standing. |
| `bounce` | a number; may be left out | The speed upward, in pixels an update, the player is given as one struck in the air hurts something; none for no bounce. |
| `damage` | a whole number | How much damage it does before its target's reaction. |
| `kinds` | a list, each text | The kinds its hit carries, by name. |
| `poses` | a list, each a [SwingPoseData](#swingposedata) | Its poses, in order; the swing ends with the last. |
| `knockback` | a number; may be left out | How many pixels an update what it hurts is pushed back; none for no knockback. |
| `knockback_updates` | a whole number; may be left out | How many updates what it hurts is pushed back for; none for no knockback. |
| `stop_updates` | a whole number; may be left out | How many updates play stops for as it lands; none for no stop. |

## SwingPoseData

One pose of a swing: how long it is held, and the box it strikes in, from the player's own place as they face right.

| Value | Written as | What it is |
| --- | --- | --- |
| `updates` | a whole number | How many updates it is held. |
| `x` | a whole number | How far ahead of the player's place the box begins; behind, below nought. |
| `y` | a whole number | How far below the player's place the box begins; above, below nought. |
| `width` | a whole number | How wide the box is; nought for a pose that strikes nothing. |
| `height` | a whole number | How tall the box is; nought for a pose that strikes nothing. |

## WeaponPropertyData

What a piece of equipment adds to a weapon's hit.

| Value | Written as | What it is |
| --- | --- | --- |
| `equipment` | text | The equipment. |
| `kinds` | a list, each text; may be left out | The kinds of hit it adds. |
| `damage` | a whole number; may be left out | The damage it adds. |

## WeaponShotData

One shot a weapon's variant fires.

| Value | Written as | What it is |
| --- | --- | --- |
| `side` | a whole number; may be left out | The side it leaves from. |
| `projectile` | a [ProjectileData](shared.md#projectiledata); may be left out | Its projectile; the weapon's when not given. |
| `scene` | text; may be left out | Its scene. |

## WeaponStatsData

A weapon: what it fires, what that does, and what it costs.

| Value | Written as | What it is |
| --- | --- | --- |
| `name` | text | Its name. |
| `damage` | a whole number | Its damage. |
| `kinds` | a list, each text | Its kinds of hit. |
| `speed` | a [Pixels](shared.md#pixels) | The speed of its shots. |
| `diagonal_speed` | a [Pixels](shared.md#pixels); may be left out | The speed of its shots diagonally. |
| `inherits_speed` | true or false; may be left out | Whether its shots take the speed of the one firing. |
| `cooldown` | a whole number; may be left out | Its cooldown. |
| `charged_cooldown` | a whole number; may be left out | Its cooldown charged; its plain one when not given. |
| `repeats_every` | a whole number; may be left out | How often it repeats held. |
| `held_cooldown` | a whole number; may be left out | Its cooldown held. |
| `part_charge_fires` | true or false; may be left out | Whether a part charge fires. |
| `press_carries_over` | true or false; may be left out | Whether a press carries over. |
| `unwaited_with_none_out` | a list, each text; may be left out | The pools it does not wait on with none out. |
| `max_live` | a whole number; may be left out | The most of its shots live at once. |
| `pool` | text; may be left out | Its pool; its name when not given. |
| `most_out` | a whole number; may be left out | The most of its pool out at once. |
| `places` | a whole number; may be left out | The places each shot takes. |
| `places_left_held` | a whole number; may be left out | The places left held; its places when not given. |
| `costs` | text; may be left out | The amount it costs. |
| `cost` | a whole number; may be left out | How much it costs. |
| `requires` | text; may be left out | What it requires. |
| `charge_updates` | a whole number; may be left out | How many updates it takes to charge. |
| `charge_needs` | text; may be left out | What its charge needs. |
| `charged_damage_times` | a whole number; may be left out | What its damage is multiplied by charged; 1 when not given. |
| `charged_kind` | text; may be left out | Its kind of hit charged. |
| `sound` | text; may be left out | Its sound. |
| `charged_sound` | text; may be left out | Its sound charged. |
| `scene` | text; may be left out | Its scene. |
| `properties` | a list, each a [WeaponPropertyData](#weaponpropertydata); may be left out | What equipment adds to it. |
| `variants` | an object, each name with a [WeaponVariantData](#weaponvariantdata); may be left out | The forms it takes with equipment, each by a name of its own, so that a mod may change one by its name. |
| `projectile` | a [ProjectileData](shared.md#projectiledata); may be left out | Its projectile. |
| `charged_shots` | a list, each a [WeaponShotData](#weaponshotdata); may be left out | The shots it fires charged where no variant applies; one of its projectile when not given. |

## WeaponVariantData

A form a weapon takes with some equipment.

| Value | Written as | What it is |
| --- | --- | --- |
| `when` | a list, each text | The equipment that makes it. |
| `damage` | a whole number | Its damage. |
| `kinds` | a list, each text | Its kinds of hit. |
| `cooldown` | a whole number; may be left out | Its cooldown; the weapon's when not given. |
| `shots` | a list, each a [WeaponShotData](#weaponshotdata); may be left out | The shots it fires; one of the weapon's projectile when not given. |
| `charged_shots` | a list, each a [WeaponShotData](#weaponshotdata); may be left out | The shots it fires charged; its plain shots when not given. |
| `held_cooldown` | a whole number; may be left out | Its cooldown held; the weapon's when not given. |
| `sound` | text; may be left out | Its sound. |
| `charged_sound` | text; may be left out | Its sound charged. |
| `charges` | true or false; may be left out | Whether it charges; it does when not given. |
| `charged_damage` | a whole number; may be left out | Its damage charged. |
| `speed` | a [Pixels](shared.md#pixels); may be left out | The speed of its shots straight; the weapon's when not given. |
| `diagonal_speed` | a [Pixels](shared.md#pixels); may be left out | The speed of its shots diagonally, along each axis; the weapon's when not given. |
