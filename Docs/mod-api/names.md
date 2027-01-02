# The names

Written by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.
[All of the reference](README.md) · [How mods are made](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/How-mods-are-made)

What data and code call things by.

## Abilities

The names of what Samus's equipment lets her do, which the game's code asks for (can). Which piece grants which is in `equipment.json`, and data that needs one names it.

| Name | What it is |
| --- | --- |
| `heat_protection` | Heat does her no harm. |
| `lava_protection` | Lava does her no harm. |
| `free_in_liquid` | She moves in liquid and quicksand as out of it. |
| `varia_armour` | What hurts her hurts less, by the Varia suit's share. |
| `gravity_armour` | What hurts her hurts less, by the Gravity suit's share, which goes before the Varia suit's. |
| `drain_protection` | The baby Metroid and Mother Brain's beam drain her at half the rate. |
| `suited` | She wears a suit over her power suit. |
| `varia_look` | She is seen in the Varia suit's colours. |
| `gravity_look` | She is seen in the Gravity suit's colours, before the Varia suit's. |
| `morph` | She curls up into the ball. |
| `lay_bombs` | She lays bombs in the ball. |
| `jump_in_ball` | She jumps in the ball. |
| `screw_attack` | Her spin jump strikes. |
| `high_jump` | Her jumps are higher. |
| `space_jump` | She jumps again in the air out of a spin. |
| `speed_boost` | Her run builds up to the boost, and the boost to a shinespark. |
| `grapple` | She grapples, with what grants it in her hand. |
| `xray` | She sees through the room, with what grants it in her hand. |
| `charge_shots` | Her beam charges. |
| `ice_shots` | Her beam freezes. |
| `wave_shots` | Her beam goes through walls. |
| `spazer_shots` | Her beam is three. |
| `plasma_shots` | Her beam goes through what it kills. |
| `hyper_shots` | Her beam is the hyper beam. |
| `auto_reserves` | Her reserves fill her as her energy runs out. |

## Actions

Something the player can ask for, such as jumping, by name: an intent. Play and the menus read these, never buttons; a control scheme says which the player's inputs ask for (control scheme). The engine names the ones its own states and menus need, and a game adds its own.

| Name | What it is |
| --- | --- |
| `left` | Move or aim left. |
| `right` | Move or aim right. |
| `up` | Aim up, or move up where that means something, in play. |
| `down` | Crouch or aim down, or move down where that means something. |
| `jump` | Jump. |
| `attack` | Use the selected weapon. |
| `morph` | To take the form a player crawls in: the command a control scheme gives where the player means it, which the player's states carry out. Its name is "morph", as control files, recordings and mods write it. |
| `pause` | Pause the game. |
| `confirm` | Accept, in a menu or a message. |
| `cancel` | Go back, in a menu or a message. |
| `menu_up` | Move up in a menu. The menus read their own directions, never the player's: a player may put the player's directions on other buttons, and the menus are still moved about (menu buttons of). |
| `menu_down` | Move down in a menu. |
| `menu_left` | Move left in a menu. |
| `menu_right` | Move right in a menu. |
| `face_left` | Turn to face left without moving, as the on-screen stick's inner zone asks. |
| `face_right` | Turn to face right without moving (face left). |
| `menu_` | What the name of an intent only the menus read begins with, but for confirming and going back. |

## Amounts

The names of the amounts Samus's inventory counts, each with a capacity. Energy is the engine's own.

| Name | What it is |
| --- | --- |
| `energy` | Energy. |
| `reserve_energy` | Energy held in reserve tanks. |
| `missiles` | Missiles. |
| `super_missiles` | Super missiles. |
| `power_bombs` | Power bombs. |

## Areas

The names of the areas of the world, as rooms, maps and progress give them.

| Name | What it is |
| --- | --- |
| `crateria` | Crateria. |
| `brinstar` | Brinstar. |
| `norfair` | Norfair. |
| `wrecked_ship` | The Wrecked Ship. |
| `maridia` | Maridia. |
| `tourian` | Tourian. |
| `ceres` | Ceres Station. |

## Bosses

The names of the bosses and mini-bosses. Each one's defeat is a fact in progress.

| Name | What it is |
| --- | --- |
| `bomb_torizo` | The Bomb Torizo, in Crateria. |
| `spore_spawn` | Spore Spawn, in Brinstar. |
| `kraid` | Kraid, in Brinstar. |
| `crocomire` | Crocomire, in Norfair. |
| `phantoon` | Phantoon, in the Wrecked Ship. |
| `botwoon` | Botwoon, in Maridia. |
| `draygon` | Draygon, in Maridia. |
| `golden_torizo` | The Golden Torizo, in Norfair. |
| `ridley` | Ridley, in Norfair. |
| `ceres_ridley` | Ridley, on Ceres Station. |
| `mother_brain` | Mother Brain, in Tourian. |

## Conditions

The questions a condition can ask.

| Name | What it is |
| --- | --- |
| `fact_recorded` | Has the named fact been recorded in progress? |
| `room_has_no_enemies` | Does this room have no live enemies? |
| `player_collected` | Has the world given the player the named piece of equipment? What they carried over from another world does not count (carry over). |
| `placed_thing_gone` | Is the named thing placed in this room gone: dead, or opened? |
| `all` | Are all of the listed conditions true? |
| `any` | Is any of the listed conditions true? |
| `none` | Is none of the listed conditions true? |
| `player_carries` | The player can carry some of a named amount that the world has given: they have found at least one of what holds it in this world, whatever they carried over from another. |
| `enemies_killed` | Have at least so many enemies been killed in this room since it was set up? The number is what the condition is about. |
| `entered_at` | Was this room entered at the named entry point? |
| `player_is_above` | Is the player's middle above a height in this room? The height, in pixels from the room's top, is what the condition is about. |
| `enemy_hurt` | Has the named enemy been hurt in this room since it was set up, whether or not the hurt cost it health? |
| `item_taken` | Has the player taken an item in this room since it was set up? It is about nothing named. |
| `block_broken` | Is the block at a place in this room broken, nothing solid there now? The place, "x,y" in pixels from the room's top left, is what the condition is about: a part of a room hidden until the block that opens the way to it is broken. |
| `layer_on` | Is the named layer of this room on (room layer)? One asked to be switched during an update is as it was until the update ends. |
| `conversation_had` | Has the conversation of the named file been had to its end since the game was started, whether or not the game played has begun again since, as after a death? What is said to one who comes back may so be other than what was said first. |
| `play_is_held` | Is play held to the game's own (holds play to its own)? It is about nothing named: for what a room has beyond the game it is made after. |

## Decisions

The decisions of how a player moves (decision). Each is answered the plain way (plainly) unless the game answers it itself (own answers) or a mod answers it.

The decisions of play that are this game's own (decision), beside those of any player's (player decisions). Each is answered no by the game itself, which is the cartridge's way. What Samus or a state of hers does another way is none of these: a mod's code takes the place of the member that does it.

| Name | What it is |
| --- | --- |
| `landing_holds_still` | A landing holds the player still on the first update they settle: they neither move nor slow, keeping their dash for whatever they do next. Their own speed across is brought to rest as any landing brings it. A stand straight out of a crouch makes no standing movement for as long as they stand aiming as they rose. |
| `fall_keeps_speed_off_floor` | One who walks or rolls off a floor keeps the size of the speed up or down they had, on the way down, in place of falling from rest; a low form thrown off the ground falls under gravity on its first move after the throw; and one taken to be on the ground in the air that finds no floor under it falls from rest with gravity's first step taken on that move. |
| `rolling_builds_dash` | The low form, where it may jump, rolling on the ground with the dash action held builds the dash as a run does. |
| `low_form_falls_as_jump` | The low form, where it may jump, falls as it moves in a jump of its own. |
| `jump_gathers_unheard` | A jump gathering itself listens to nothing before its last update. |
| `wall_jump_steered` | A wall jump is steered as any jump is, with no push of its own away from the wall. |
| `safety_outlasts_attack` | The safety a hurt left the player outlasts an attack of their body on what it touches. |
| `both_across_read_as_one_way` | Left and right held together are read as one way, the way ahead or the way behind, as the state the player is in says (reads both across): they go on or turn. Otherwise they are read as neither. |
| `fall_aims_before_turning` | A fall with the arm held out level, or aiming straight down, reads up and down before the way behind: held with either, the way behind does not turn the player (passes over behind). |
| `throw_keeps_low_forms_pose` | A throw takes the low form as on the ground or in the air by what it was doing as the update the throw began on began, and keeps it so through the throw. Otherwise it is on the ground when ground is under it. |
| `thrown_answers_input` | A jump or the low form that a throw carries, its input asking nothing, answers that of its speed across on each update of the throw but the last, as it does moving by itself. Otherwise the throw alone moves it. |
| `jump_at_rest_lets_aim_go` | A jump asked nothing, by a player who had no speed across as the update began, lets an aim up or on a slant go for the stance of steering the way they face. Otherwise it keeps the aim it has. |
| `knockback_low_holding_ahead` | A knockback is kept low when the player was holding the way they face as it began. |
| `heavy_spikes_hurt_unpowered` | A heavy spike of an area without power hurts, as the Wrecked Ship's do before Phantoon is beaten. |
| `grapple_attaches` | Whether the grapple beam takes hold of what its end meets, asked about each thing it meets: the room's terrain, an enemy, or one of the room's things. Code answers by `grapple_attaches(room, met, beneath)`, given a `GrappleMet` and the game's own answer, which is yes for the blocks and enemies made to be grappled. A yes has the line hold where it met the thing, moving with it, until it is gone, in place of whatever the line would have done to it; a no has the line do what it does to a thing it cannot hold. |
| `suit_is_hers_once_on` | A suit becomes hers as its light first shows it on her, and not as its item is taken. Redux's lists of the suits' items give them nothing ($84:E2CA, $84:E2FF), and the light's own step gives them ($88:E320, $88:E361), as the cartridge's gives them a second time. |
| `fall_takes_angle_before_behind` | An angle held is read before the way behind in a fall with her arm held out level or aiming straight down, as up is: she aims and does not turn. Redux's lists of those poses take its angle button before the way behind ($B8:AF7A, $B8:B0EC), where the cartridge's turn her first. |
| `aimed_turn_is_not_kept` | A turn aimed diagonally is not kept by the new way held: she reverses for its first update alone. Redux's lists of those poses hold no entry for the way held ($B8:B4B2, $B8:B4C0), where the cartridge's keep the turn by it ($91:AD1C, $91:AD44). |
| `super_missile_tries_ahead` | A fast super missile tries, once its middle is clear, the point the lead on from where its move ended, and bursts there where that strikes: it has no second point of its own. Redux's missile moves again from the lead behind it where the cartridge's sets its link there ($90:B366, $90:B406). |
| `reserves_keep_the_rest` | Her reserves keep what is left once she is full: a refill, by itself or poured on the pause screen, takes from them only what she needed and ends on the update after the last it gave, the first to give her nothing. The cartridge's empties them of the rest as she becomes full ($82:DC31, $82:AF4F). |
| `pouring_can_stop` | The pouring of her reserves on the pause screen can be stopped: it stops as the selector leaves its line, not to go on by itself when the selector comes back, and at a press of confirm while it pours, the selector going back to the line above. The cartridge's goes on where it left off, and a press does nothing to it ($82:AF4F). |
| `suit_search_reaches_last` | Looking down the pause screen's suits for something she has can find the last of them, the Screw Attack. The cartridge's search gives up before it once it passes one she has not got ($82:B4C4). |
| `scope_shows_rock_behind` | The X-ray scope shows in its cone, under the room's tiles, the backdrops that scroll with the room, the rock a room draws behind itself, in any room whose blocks it sees. The cartridge's shows none. |
| `scope_sees_through_darkened_rooms` | The X-ray scope sees the blocks of a room its Firefleas darken as of any other, lifting their dark while it looks. The cartridge's sees none there ($91:D143). Such a room draws its rock behind itself, which the scope hides in a room it sees through unless it shows the rock behind too. |
| `hud_tells_work_done` | A station's message that its work is done goes unsaid where the HUD's style tells of it (a look of the HUD's `tells_done`), and play goes on without waiting for it. Asked only with such a style. |
| `ridley_getaway_leaves_samus_be` | Ridley flying off from Ceres passes Samus by and throws her not aside. The cartridge's throws her toward the nearer side of the screen as he passes ($A6:AAD7). |

## Display conditions

What a look may ask of the display, by name: each holds as the player has GRAPHICS now (display shows).

| Name | What it is |
| --- | --- |
| `lighting` | LIGHTING is on, and the game is not held to the cartridge's look. |
| `effects_3d` | The effects are drawn in depth: 3D EFFECTS is on, with the lighting that lights them. |
| `reduced_motion` | REDUCED MOTION is on. |
| `flashing` | FLASHING is on: what flashes in the game comes and goes, where it is shown steady with it off. |
| `soft_flashes` | SOFT FLASHES is on: every light of the game's that flashes moves by a fifth of its peak an update at most. |
| `hud_classic` | The HUD's style is CLASSIC, the cartridge's strip. |
| `hud_floating` | The HUD's style is FLOATING. |

## Equipment

The names of the equipment Samus can own and switch on, as the inventory, data files and saves write them.

| Name | What it is |
| --- | --- |
| `varia_suit` | The Varia suit. |
| `gravity_suit` | The Gravity suit. |
| `morph_ball` | The morph ball. |
| `bombs` | Bombs. |
| `spring_ball` | The spring ball. |
| `screw_attack` | The screw attack. |
| `hi_jump_boots` | The hi-jump boots. |
| `space_jump` | The space jump. |
| `speed_booster` | The speed booster. |
| `grapple_beam` | The grapple beam. |
| `xray_scope` | The X-ray scope. |
| `charge_beam` | The charge beam. |
| `ice_beam` | The ice beam. |
| `wave_beam` | The wave beam. |
| `spazer` | The spazer. |
| `plasma_beam` | The plasma beam. |
| `scanner` | The scanner, this game's own and none of the cartridge's: it is looked through as the X-ray scope is, and reads the creature its beam rests on (creature scan), but sees nothing the room hides. The scope takes its place, and reads them too for a Samus who found it; for one who did not, the scope is the cartridge's alone. |
| `reserve_tank` | The reserve tanks. Switched on, they refill Samus's energy by themselves when it runs out. |
| `hyper_beam` | The hyper beam, which Samus is given in her last fight and never collects or switches herself; her beam's data says what it fires while this is on. |

## Facts

The names of the story events: things that happen once and are remembered as facts in progress.

| Name | What it is |
| --- | --- |
| `game_completed` | The game has been played through to its end: recorded in the save written at the ending's last screen, as the player leaves it for the title. It changes nothing of play. |
| `zebes_awake` | Zebes has woken: the planet is no longer quiet. |
| `baby_metroid_ate_sidehopper` | The baby Metroid has drained the Sidehopper in Tourian. |
| `mother_brain_glass_destroyed` | Mother Brain's glass has been broken. |
| `phantoon_statue_grey` | Phantoon's statue at the Tourian entrance has turned grey. |
| `ridley_statue_grey` | Ridley's statue at the Tourian entrance has turned grey. |
| `draygon_statue_grey` | Draygon's statue at the Tourian entrance has turned grey. |
| `kraid_statue_grey` | Kraid's statue at the Tourian entrance has turned grey. |
| `tourian_unlocked` | The way into Tourian is open. |
| `maridia_tube_broken` | The glass tube into Maridia has been broken. |
| `lower_norfair_acid_lowered` | The Chozo statue in Lower Norfair has lowered the acid. |
| `bowling_statue_used` | The Chozo statue of the Bowling Alley has been used. |
| `shaktool_cleared_path` | Shaktool has dug its path through. |
| `escape_started` | The countdown to the destruction of Zebes has begun. |
| `animals_escaped` | The animals were let out during the escape. |
| `first_metroid_hall_cleared` | The first Metroid hall has been cleared. |
| `first_metroid_shaft_cleared` | The first Metroid shaft has been cleared. |
| `second_metroid_hall_cleared` | The second Metroid hall has been cleared. |
| `second_metroid_shaft_cleared` | The second Metroid shaft has been cleared. |
| `baby_metroid_music_skipped` | The music of the baby Metroid encounter has been heard once and is skipped after. |
| `outran_lava_quake` | Samus outran the rising lava after the speed booster. |
| `ceres_ridley_escaped` | Ridley is gone from Ceres: he has left with the capsule, or was killed there (ceres ridley killed). |
| `ceres_ridley_killed` | Ridley was killed aboard Ceres, as he can be where play is not held to the cartridge's: the game ends as the station blows up. |
| `ceres_self_destruct_started` | Ceres's self-destruct has begun. |
| `ceres_elevator_door_destroyed` | The way to Ceres's elevator has been blown open. |
| `all_items_spawn` | The game is a randomizer's, in which every item lies in every state of its room, as Map Rando's All Items Spawn patch has it: the items the cartridge's rooms hold only once Phantoon is defeated, Zebes is awake or Samus has the Morph Ball and missiles (the rooms' files). Recorded as a randomizer game begins, and by no other game. |

## Figures

The figures of the game so far that the words of a screen may write, each by its name in braces where it goes (`"{play_hours}:{play_minutes}"`): how much of what there is to find has been found, and the time played. A game adds its own (add figures).

| Name | What it is |
| --- | --- |
| `items_found_percent` | The share of the places items lie in the world whose items the player has found, out of a hundred, as three figures, a stop and a tenth: `045.0`. |
| `play_hours` | The hours of the time, in two figures, held at 99: of the time played, or on the ending of the time it shows. |
| `play_minutes` | The minutes of the time past its hours, in two figures. |
| `play_seconds` | The seconds of the time past its minutes, in two figures. |

## HUD depths

Where a pen of a look of the HUD draws, by name.

| Name | What it is |
| --- | --- |
| `under_hud` | Under the HUD, over the room and all that is shown with it. A pen here may read the room beneath it (`reads_beneath`), one for a look: all the look draws here is then drawn in the game's picture, the room's, so that the pause screen, the screen's fades and the player's filter are laid over it, where otherwise it is drawn with the HUD, over them. |
| `over_covers` | Under the HUD, over all the game shows beneath it, its covers too, as the one that darkens all but the player as they die: drawn with the HUD, in its own picture, whatever a pen at under hud reads. |
| `on_hud` | With the HUD, just in front of what the game draws of it: in the HUD's picture, where a pen of the look reads that (`reads_hud`). |
| `over_hud` | In front of the HUD. |

## Instruments

The names of the cartridge's instruments that hold a note, each the name of its file in the instruments folder, which music written as its notes is played on.

| Name | What it is |
| --- | --- |
| `brass` | The brass of the cartridge's fanfares. |
| `whistle` | A pure, bright tone. |
| `bass` | A steady tone, which the title screen's music has deep under it. |
| `flute` | A soft, nearly pure tone. |
| `choir` | Many voices together, a little apart in pitch. |

## Intents

The intents this game adds to the engine's own: what play and the menus read, never buttons.

| Name | What it is |
| --- | --- |
| `run` | Run. |
| `toggle_run` | Run from now on without the run held, or, pressed again, stop: with AUTO RUN on, the first press has her walk and the next run again. |
| `item_select` | Move on to the next item. |
| `item_cancel` | Put the selected item away. |
| `angle_up` | Aim diagonally up. |
| `angle_down` | Aim diagonally down. |
| `choose_missile` | Choose the Missiles, or, chosen already, put them away for the beam. |
| `choose_super_missile` | Choose the Super Missiles, or, chosen already, put them away for the beam. |
| `choose_power_bomb` | Choose the Power Bombs, or, chosen already, put them away for the beam. |
| `choose_xray` | Choose the X-ray scope, or, chosen already, put it away for the beam. |
| `choose_grapple` | Choose the grapple beam, or, chosen already, put it away for the beam. |
| `use_missile` | Fire a Missile at once, whatever is chosen. |
| `use_super_missile` | Fire a Super Missile at once, whatever is chosen. |
| `use_power_bomb` | Lay a Power Bomb at once, whatever is chosen. |
| `use_xray` | Look through the X-ray scope while this is held, whatever is chosen. |
| `use_grapple` | Fire the grapple beam, and keep it out while this is held, whatever is chosen. |
| `use_in_hand` | Use what is armed: its shot, the beam's or a bomb with nothing armed, or, for the X-ray scope, looking through it. It is what a scheme's own shot button gives; `attack` fires the beam or lays a bomb, whatever is armed. |
| `special_attack` | Let loose the special attack of the one beam she carries, fully charged, for a Power Bomb. |
| `bomb_spread` | Throw a spread of bombs in the ball, her beam charged for one: held, it is wound up to be thrown higher, and pressed, it is thrown. |
| `crystal_flash` | A crystal flash, asked for as a power bomb's blast ends about her. |
| `aim_up` | Aim up, and nothing else: straight up on the ground, and as near to it as her pose has elsewhere. Where `up` stands her up out of a crouch too, and with the way she faces held she sets off or stands, this does neither. |
| `ready_ammunition` | Have ammunition out while this is held: the Power Bombs rolled up in the ball, and otherwise the Missiles or the Super Missiles. |
| `stand_still` | On the ground, stand and not walk: the directions turn her and aim. In the air she steers as ever. |
| `wall_jump` | Jump off the wall within reach that she spins toward, with no turn away from it first. |
| `pause_on_equipment` | With the pause, pause on the equipment page and not the map. |
| `menu_page_left` | Turn the pause screen's page back. |
| `menu_page_right` | Turn the pause screen's page on. |
| `menu_previous` | Go to the title's menu before the one shown, round past the first: the saves, the settings and the mods. |
| `menu_next` | Go to the title's menu after the one shown, round past the last: the saves, the settings and the mods. |
| `menu_other` | The menus' other button, the cartridge's SELECT: what it does is each screen's own. |
| `menu_third` | The menus' third button, the cartridge's X: what it does is each screen's own. |
| `menu_fourth` | The menus' fourth button, the cartridge's Y: what it does is each screen's own. |

## Kinds of hit

A named kind of damage. The engine names the two it deals itself; a game names the rest. What can be hit lists its reactions by kind, and barriers and blocks list the kinds they accept.

The names of this game's kinds of damage, beside the engine's own two. A hit carries a set of them: an ice-wave beam shot is beam, ice and wave.

| Name | What it is |
| --- | --- |
| `contact` | Touching something that hurts to touch. |
| `hazard` | A hazard of the room itself. |
| `beam` | Any shot of the beam. |
| `charged` | A charged shot. |
| `ice` | The ice beam. |
| `wave` | The wave beam. |
| `spazer` | The spazer. |
| `plasma` | The plasma beam. |
| `missile` | A missile. |
| `super_missile` | A super missile. |
| `bomb` | A bomb. |
| `power_bomb` | A power bomb. |
| `screw_attack` | Samus's body during a screw attack. |
| `speed_boost` | Samus's body at full speed-booster run. |
| `shinespark` | Samus's body during a shinespark. |
| `charged_spin` | Samus's body spin jumping with a charged beam. |
| `grapple` | The grapple beam. |
| `xray` | Being seen by the X-ray scope; it reveals and never damages. |
| `saw` | A digging machine's saw, which cuts what only it can cut. |
| `escape_beam` | The hyper beam through a randomizer game's escape, which opens what else takes a super missile, a power bomb or a bomb (beam also carries). |

## Liquids

The names of the kinds of liquid a room may hold, each the name of its liquid type.

| Name | What it is |
| --- | --- |
| `water` | Water. |
| `lava` | Lava. |
| `acid` | Acid. |

## Look depths

Where a look's pen draws among a room's pictures, by name: just in front of what lies at that depth of the room (room depth) as the room's looks begin, and behind whatever lies at the next. A thing that comes into the room later, as a shot, is drawn over a pen at its own depth, as it is drawn over whatever else came there before it.

| Name | What it is |
| --- | --- |
| `backdrop` | In front of the picture behind the room, and behind its tiles. |
| `mid_ground` | In front of the room's mid-ground, its open tiles with pictures that the player walks in front of, and behind its wall tiles: a pen here that reads beneath reads all that lies behind the room's wall tiles, the picture behind the room among it. |
| `tiles` | In front of the room's wall tiles, and behind everything standing in the room. |
| `things` | In front of everything standing in the room but the player, who is in front of it. |
| `just_behind_player` | In front of everything standing in the room at its own depth, and just behind the player. |
| `in_front_of_things` | In front of the player and of what stands in front of them, and behind what is launched and left. |
| `launched` | Where what is launched and left in the room in play lies (shots, and what a shot or a death leaves, as the big dust cloud): in front of everything standing in the room, behind what comes there after the looks begin, and behind the room's own front. |
| `behind_tiles_in_front` | In front of everything launched and standing in the room, and behind the part of the room's tiles that lies in front of it: a pen here that reads beneath reads the room without its tiles in front, as what is in sand that is drawn over it, and so does a pen at tiles in front that reads beneath at this depth (`reads_beneath_at`). |
| `tiles_in_front` | In front of the part of the room's tiles that lies in front of the things standing in it. |
| `blasts` | Where a weapon's blast lies, over every tile, those in front of the room's things too: behind a blast that comes after the looks begin. |
| `in_front_of_room` | In front of what lies in front of every tile of the room and of a weapon's blast, as a drop left to be taken, whether it was there as the room was entered or came since, and behind the room's liquid. |
| `liquid` | In front of the room's liquid, which lies over the room and all in it. |
| `overlay` | In front of what is laid over the whole room. |
| `under_fog` | Just under the fog laid over the room, in front of all the room has drawn and what is laid over it: where the game's own heat shimmer bends all the room has drawn. |
| `over_room` | In front of everything the room draws, its fog and the covers of its hidden areas among it, and behind everything that is not the room's: what changes how the whole room is seen, as a scope's darkening, and all that lies over the room. |

## Look light kinds

The kinds of light of the game's that may fall on what a look draws, by name: which of them its pen or its kind of bit takes is said in its data (`lit_by`). One that says nothing takes the room's own light alone, and one that names none takes no light, as the picture far behind the room takes none.

| Name | What it is |
| --- | --- |
| `room` | The room's own light: its lamps, a shot's or a blast's, a light a look makes, and every other that is neither of those below. |
| `glows` | The light a glowing thing throws about it, as a ship's windows or a lamp set in the room's tiles. |
| `behind_front` | The light thrown from among the room's things, behind the tiles drawn in front of them: the player's own, as a lamp in a helmet. |

## Look signals

What the game tells looks has happened, by name, each answered by a look's code that gives `on_<name>`: for a look alone, as nothing of play follows them. A look is told them after the update they happened in. Each is given where it happened and then one table of its facts, as they were when it happened: `on_<name>(self, x, y, facts)`. What the game shows by a name of its own choosing, as a bridge breaking, is a cue (shows), answered by `on_cue`.

| Name | What it is |
| --- | --- |
| `player_landed` | The player came down onto the ground, at their feet: `on_player_landed(self, x, y, landing)`, how fast (landing facts). |
| `player_wall_jumped` | The player jumped off a wall, at the bottom of their body on the side of the wall, which is behind the way they face: `on_player_wall_jumped(self, x, y, jump)`, with their body as they jumped (wall jump facts). |
| `player_entered_liquid` | The player's feet went into the room's liquid, where they crossed its surface: `on_player_entered_liquid(self, x, y, liquid)`, its kind (liquid facts). |
| `player_left_liquid` | The player's feet came out of the room's liquid, where they crossed its surface: `on_player_left_liquid(self, x, y, liquid)`, its kind (liquid facts). |
| `player_burned` | The room hurt the player by its heat or its liquid, told once for each update it does, at the middle of their body: `on_player_burned(self, x, y, burn)`, with what of the room hurt them (burn facts). |
| `block_broke` | A block of the room's terrain broke, told once for each of its tiles, at the tile's middle: `on_block_broke(self, x, y, breaking)`, with the picture the tile stood in and its colours, and the kinds of the hit that broke it (break facts). |
| `enemy_died` | An enemy died, where it stood: `on_enemy_died(self, x, y, death)`, with its body, its definition and the death its remains play (death facts). |
| `enemy_frozen` | An enemy was frozen, where it stands: `on_enemy_frozen(self, x, y, enemy)`, with its body and colours (thing facts). |
| `enemy_thawed` | An enemy stopped being frozen and lives on, where it stands: `on_enemy_thawed(self, x, y, enemy)`, with its body and colours (thing facts). One that dies frozen is told its death alone. |
| `item_taken` | An item the player took left the room, as its message closed, at the middle of where it lay: `on_item_taken(self, x, y, item)`, with what of the room it took up and its colours (thing facts). |
| `drop_made` | A drop was left in the room, at the middle of what of the room it takes up: `on_drop_made(self, x, y, made)`, with the drop as a look sees it and the enemy it came from, where one did (drop facts). |
| `drop_taken` | The player took a drop, at the middle of where it lay: `on_drop_taken(self, x, y, drop)`, with what of the room it took up and its colours (thing facts). One whose time ran out is told drop ran out. |
| `drop_ran_out` | A drop's time ran out, untaken, at the middle of where it lay: `on_drop_ran_out(self, x, y, drop)`, with what of the room it took up and its colours (thing facts). |

## Message depths

Where a pen of a look of a message draws, by name.

| Name | What it is |
| --- | --- |
| `on_message` | In the band's picture of its words, in front of them and of what is drawn among them, as a button's key. |

## Moments

The moments of any room (moment).

The moments that are this game's own (moment), beside those of any room (room moments): points its enemies and bosses come to in its story. A mod's rules may follow them, and a room's own: Kraid's room shows what lies above its false roof as Kraid grows.

| Name | What it is |
| --- | --- |
| `room_entered` | The room has been set up and the player stands in it; by the entry point they came in by, or the room's own path. |
| `enemy_died` | An enemy has died; by its name in the room, or its definition. |
| `item_collected` | An item has been taken; by the name its place is remembered by, or its definition. |
| `player_hurt` | The player has been hurt; by the name of what hurt them. |
| `cue_reached` | An enemy's timeline has reached a cue; by the cue, or the enemy's name in the room. |
| `trigger_entered` | The player has come into a trigger's region from outside it, while the trigger's condition holds; by the trigger's name in the room. Once for each time they come in, however long they stay. |
| `trigger_used` | The player has used a trigger that is used by a press (used by), while its condition holds; by the trigger's name in the room. Once for each press. |
| `amount_spent` | A rule of the player's has taken the last of an amount (amount rule data); by the amount's name. |
| `baby_metroid_let_go` | The baby Metroid has drained Samus almost to nothing and lets her go, as her energy falls below 2 ($A9:F29A); by its name in the room, or its definition. |
| `kraid_grows` | Kraid, an eighth of its health gone, begins to rise to its full height through the room's false roof; by its name in the room, or its definition. |

## Music

The names of the pieces of music, each the name of its file in the music folder.

| Name | What it is |
| --- | --- |
| `samus_fanfare` | Samus's fanfare. |
| `item_fanfare` | The fanfare of collecting an item. |
| `elevator` | An elevator ride. |
| `statue_hall` | The hall before a Chozo statue. |
| `title_opening` | The opening of the title sequence. |
| `title_screen` | The title screen. |
| `crateria_arrival` | Crateria on first arriving. |
| `crateria_arrival_zebes_awake` | Crateria once Zebes has woken. |
| `blue_brinstar_arrival` | Blue Brinstar on first arriving. |
| `lower_crateria` | Lower Crateria. |
| `tourian_statues` | The statues at the Tourian entrance. |
| `samus_theme` | Samus's theme. |
| `green_brinstar` | Green Brinstar. |
| `red_brinstar` | Red Brinstar. |
| `upper_norfair` | Upper Norfair. |
| `lower_norfair` | Lower Norfair. |
| `east_maridia` | East Maridia. |
| `west_maridia` | West Maridia. |
| `wrecked_ship_powered_down` | The Wrecked Ship without power. |
| `wrecked_ship_powered_up` | The Wrecked Ship with power. |
| `tourian` | Tourian. |
| `silent_song` | The piece that is silence. |
| `mother_brain_battle` | The fight with Mother Brain. |
| `ridley_and_draygon_battle` | The fights with Ridley and with Draygon. |
| `torizo_awakening` | A Torizo waking. |
| `escape` | The escape. |
| `kraid_and_phantoon_battle` | The fights with Kraid and with Phantoon. |
| `boss_room_tension` | A boss room before its fight. |
| `mini_boss_battle` | A fight with a mini-boss. |
| `baby_metroid_theme` | The baby Metroid. |
| `ceres_flight` | The flight to Ceres. |
| `ceres_station` | Ceres Station. |
| `ceres_explosion` | Ceres exploding. |
| `ceres_explosion_with_samus_aboard` | Ceres exploding with Samus still aboard. |
| `zebes_explosion` | Zebes exploding. |
| `introduction` | The introduction. |
| `samus_death` | Samus's death. |
| `credits` | The credits. |
| `last_metroid_in_captivity` | The last Metroid is in captivity. |
| `galaxy_at_peace` | The galaxy is at peace. |

## Music sets

The names of the sets of music the cartridge loads, each asked for as a scene or a fight comes to it.

| Name | What it is |
| --- | --- |
| `title_sequence` | The title sequence's. |
| `intro` | The intro's. |
| `galaxy_at_peace` | The galaxy at peace, of the intro. |
| `last_metroid_in_captivity` | The last Metroid in captivity, of the intro. |
| `ceres` | Ceres station's. |
| `mother_brain` | Mother Brain's. |
| `ridley_and_draygon_battles` | The battles with Ridley and Draygon, which Mother Brain's last fight takes up. |
| `samus_theme_upper_crateria` | Samus's theme, of upper Crateria. |
| `zebes_explosion` | The planet's explosion. |
| `credits` | The credits'. |

## Pages in the HUD's style

The pages of words shown in the style of the HUD, by the name a look of the HUD is told each by.

| Name | What it is |
| --- | --- |
| `game_over` | The game over page: its title, its picture, its lines, and each answer with the cursor's place beside it. |
| `escape_warning` | The warning as an escape begins: its heading, and then the words that are typed under it. |
| `save_map` | The map of a saved game as it is loaded: the planet, the map of the area saved in, the time played and the player's energy, and the answers. |

## Room effects

The names of the effects a room lays over itself that play asks for by name.

| Name | What it is |
| --- | --- |
| `heat` | The heat of a hot room, which harms her without a suit that keeps it off. |

## Rules of a control scheme

The rules a control scheme may play by, as a mod's scheme lists them under `rules` in its data: how its inputs are read, and how Samus is played under it, for as long as it is in use. None is an intent: no player asks for one, none is held or has a button, and none reaches Samus. The scheme settles by them (samus scheme).

| Name | What it is |
| --- | --- |
| `never_moonwalks` | She never walks backwards, though the player's MOONWALK is on: she turns round when the way behind her is asked for, whatever is held. |
| `aims_running` | With a way held down only aims: pressed, it does not crouch her out of a run or as she sets off. Running at full boost, she crouches and stores a shinespark as the way is let go with down held, pressed afresh then or not. |
| `shoots_as_aimed` | A shot out of a spin jump leaves the way she is asked to aim, and not always level. |
| `keeps_angle` | While a diagonal is asked for she keeps to it: up and down do not aim her away from it, but crouch her and stand her up once she aims that way already, and a spin jump goes on spinning. Rolled up in the ball it is both diagonals, as a crystal flash asks for. |
| `readies_ammunition` | Ammunition is out only while `ready_ammunition` is held, with nothing to choose first: the next item is then the other of the Missiles and the Super Missiles, and asked for with a full charge it lets loose the beam's special attack. |
| `settles_running` | The scheme says itself whether she runs, by `run`: the player's AUTO RUN is not added to it, and the run toggled has her walk where it says she runs. |
| `turns_run_about` | The player's AUTO RUN turns `run` about, at rest too: she runs while it is not held, and walks while it is, as Super Metroid Redux's AUTO RUN turns the dash button about ($90:FB9F). Only her play is settled so: what reads the intents, as a message does, is told of `run` as it is held. |
| `shows_its_choice` | The HUD shows what the scheme's code says is chosen (its `shown`), as Redux's shows the item its next item chose whether or not it is armed ($80:9C56), and sounds as that changes: arming it or putting it away sounds nothing. |

## Sounds

The names of the sounds this game's code asks for, each the name of its file in the sounds folder: the old game's name for the sound, after which of its three libraries it is in ("samus_", "enemy_" or "room_"). A sound a data file names (a weapon's shot, an enemy's cry) is named there and not here.

| Name | What it is |
| --- | --- |
| `samus_stop` | Stops everything Samus's library is sounding. A stop is asked for like a sound and waits its turn like one. |
| `samus_stop_spin_jump` | Stops a spin jump's sound. |
| `samus_stop_screw_attack` | Stops the screw attack's sound. |
| `samus_resumed_spin_jump` | A spin jump's sound taken up again as she leaves water. |
| `room_stop_speed_booster_or_elevator` | Stops the speed booster's sound, or an elevator's. |
| `enemy_stop` | Stops everything the enemies' library is sounding. |
| `room_stop` | Stops everything the room's library is sounding. |
| `samus_power_bomb_explosion` | A power bomb's blast. |
| `samus_spin_jump` | A spin jump turning over. |
| `samus_space_jump` | A spin jump with the space jump. |
| `samus_screw_attack` | A spin jump with the screw attack. |
| `samus_underwater_space_jump` | A spin jump under water. |
| `room_landing` | Landing on the ground. |
| `room_hard_landing` | Landing hard from a long fall. |
| `samus_samus_damaged` | Samus being hurt. |
| `room_low_health_beep` | The warning while energy is low. |
| `room_speed_booster` | The speed booster reaching full speed. |
| `room_resumed_speed_booster` | The speed booster's sound at full boost going on sounding after something silenced it. |
| `room_stored_shinespark` | A shine being stored. |
| `room_shinespark` | A shinespark launching. |
| `room_shinespark_end` | A shinespark ending against something. |
| `samus_charging_beam` | The beam charging. |
| `samus_resume_charging_beam` | The beam's charge going on sounding after something silenced it. |
| `samus_hud_weapon_select` | The selected item changing. |
| `samus_grapple_start` | The grapple beam firing. |
| `samus_grappling` | The grapple beam latching on. |
| `samus_grapple_end` | The grapple beam letting go. |
| `samus_xray_start` | The X-ray scope switching on. |
| `samus_stop_xray` | The X-ray scope switching off. |
| `room_incremental_energy` | Energy being refilled a point at a time. |
| `enemy_dud_shot` | A shot stopped by something it cannot hurt. |
| `enemy_contact_kill` | Samus's body striking an enemy. |
| `room_enemy_frozen` | An enemy being frozen. |
| `samus_menu_cursor` | A menu's cursor moving. |
| `samus_menu_confirm` | Something chosen in a menu, and a creature scanned. |
| `samus_map_scroll` | Going back a page of a menu, in the menus' modern look: the map's scrolling, as short as the cursor's and lower. |
| `samus_map_expand` | The settings' sheet dropping over the pause screen: the map opening out, which rises. |
| `samus_map_return` | The settings' sheet going back up: the map closing in, which falls. |
| `room_footsteps` | A foot of her run coming down. |
| `enemy_suit_acquired` | A suit becoming hers. |

## Weapons

The names of Samus's weapons, as her weapon data files name them.

| Name | What it is |
| --- | --- |
| `beam` | The beam, with whatever beam equipment is switched on. |
| `missile` | A missile. |
| `super_missile` | A super missile. |
| `bomb` | A bomb, laid in the morph ball. |
| `power_bomb` | A power bomb, laid in the morph ball. |

## What the player is doing

What a look may ask Samus is doing, by name (is seen doing): for a look alone, which nothing of play asks.

| Name | What it is |
| --- | --- |
| `running` | She runs along the ground. |
| `rolling` | She rolls along the ground in the Morph Ball. |
| `spin_jumping` | She spins in the air, as she jumps on the move. |
| `boosting` | Her Speed Booster runs at its full speed. |
| `shinesparking` | She flies in a Shinespark, wound up and not yet crashed. |
| `showing_shinespark` | She flies in a Shinespark the game shows: not one a look shows in its place (`draw_shinespark`), which gives off what it does of its own. |
| `screw_attacking` | Her Screw Attack strikes what touches her. |
| `crystal_flashing` | She gathers a Crystal Flash, before it ends. |
