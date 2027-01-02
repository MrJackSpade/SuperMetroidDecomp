# What the project asks of the assets

Written by `dotnet run --project Tests/Tools/GodotRooms -- asset-manifest`; do not edit it by hand. It lists every asset file the
project's scenes, rooms, definitions and scripts name. What lies inside each kind of file is in
[asset-formats.md](../Engine/Godot/content/asset-formats.md).

## Data files given to things

Each is read by the type shown, which takes the listed values from it by name: every value its values
class in Engine/Shared/Core/Values reads, as its JSON reader names them.

| File | Read by | Values by name |
| --- | --- | --- |
| `bosses/bomb_torizo.json` | `BombTorizo` |  |
| `bosses/bomb_torizo_hand.json` | `BombTorizoHand` |  |
| `bosses/botwoon.json` | `Botwoon` |  |
| `bosses/botwoon_segment.json` | `BotwoonSegment` |  |
| `bosses/ceres_ridley.json` | `CeresRidley` |  |
| `bosses/crocomire.json` | `Crocomire` |  |
| `bosses/draygon.json` | `Draygon` |  |
| `bosses/draygon_cannon.json` | `DraygonCannon` |  |
| `bosses/draygon_cannon_shot.json` | `DraygonCannonShot` |  |
| `bosses/draygon_goop.json` | `DraygonGoop` |  |
| `bosses/golden_torizo.json` | `GoldenTorizo` |  |
| `bosses/golden_torizo_drool.json` | `TorizoDrool` |  |
| `bosses/golden_torizo_orb.json` | `TorizoOrb` |  |
| `bosses/golden_torizo_sonic_boom.json` | `TorizoSonicBoom` |  |
| `bosses/kraid.json` | `Kraid` |  |
| `bosses/kraid_ceiling_rock.json` | `KraidRock` |  |
| `bosses/kraid_lint.json` | `KraidLint` |  |
| `bosses/kraid_nail.json` | `KraidNail` |  |
| `bosses/kraid_rock.json` | `KraidRock` |  |
| `bosses/kraid_second_nail.json` | `KraidNail` |  |
| `bosses/mother_brain.json` | `MotherBrain` |  |
| `bosses/mother_brain_baby.json` | `MotherBrainBaby` |  |
| `bosses/mother_brain_bomb.json` | `MotherBrainBomb` |  |
| `bosses/mother_brain_ceiling_pipe.json` | `MotherBrainCeilingPipe` |  |
| `bosses/mother_brain_charge_particle.json` | `MotherBrainDrool` |  |
| `bosses/mother_brain_drool.json` | `MotherBrainDrool` |  |
| `bosses/mother_brain_dying_drool.json` | `MotherBrainDrool` |  |
| `bosses/mother_brain_glass.json` | `MotherBrainGlass` |  |
| `bosses/mother_brain_glass_shard.json` | `MotherBrainGlassShard` |  |
| `bosses/mother_brain_ring.json` | `MotherBrainRing` |  |
| `bosses/mother_brain_turret.json` | `MotherBrainTurret` |  |
| `bosses/mother_brain_turret_bullet.json` | `MotherBrainTurretBullet` |  |
| `bosses/phantoon.json` | `Phantoon` |  |
| `bosses/phantoon_flame.json` | `PhantoonFlame` |  |
| `bosses/ridley.json` | `CeresRidley`, `NorfairRidley` |  |
| `bosses/ridley_fire.json` | `RidleyFireball`, `RidleyFlame`, `RidleyFlare` |  |
| `bosses/spore_spawn.json` | `SporeSpawn` |  |
| `bosses/spore_spawn_spore.json` | `SporeSpawnSpore` |  |
| `bosses/torizo_drool.json` | `TorizoDrool` |  |
| `bosses/torizo_egg.json` | `TorizoEgg` |  |
| `bosses/torizo_eye_beam.json` | `TorizoEyeBeam` |  |
| `bosses/torizo_orb.json` | `TorizoOrb` |  |
| `bosses/torizo_shot.json` | `CuedProjectile` |  |
| `bosses/torizo_sonic_boom.json` | `TorizoSonicBoom` |  |
| `bosses/torizo_super_missile.json` | `TorizoSuperMissile` |  |
| `cinematics/intro_egg.json` | `IntroEgg` |  |
| `cinematics/intro_mother_brain.json` | `IntroMotherBrain` |  |
| `enemies/alcoon.json` | `Alcoon` |  |
| `enemies/alcoon_fireball.json` | `AlcoonFireball` |  |
| `enemies/armored_zoomer.json` | `Crawler` |  |
| `enemies/atomic.json` | `Atomic` | answers, code, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, sees_in_dark, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/baby_metroid.json` | `BabyMetroid` |  |
| `enemies/baby_turtle.json` | `BabyTurtle` |  |
| `enemies/bang.json` | `Bang` |  |
| `enemies/beetom.json` | `Beetom` |  |
| `enemies/boulder.json` | `Boulder` |  |
| `enemies/boyon.json` | `Boyon` | answers, code, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, sees_in_dark, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/bull.json` | `Bull` |  |
| `enemies/cacatac.json` | `Cacatac` |  |
| `enemies/choot.json` | `Choot` |  |
| `enemies/chozo_statue_lower_norfair.json` | `ChozoStatue` |  |
| `enemies/chozo_statue_wrecked_ship.json` | `ChozoStatue` |  |
| `enemies/corpse_ripper_level.json` | `Corpse` |  |
| `enemies/corpse_ripper_tilted.json` | `Corpse` |  |
| `enemies/corpse_skree.json` | `Corpse` |  |
| `enemies/corpse_zoomer_on_its_back.json` | `Corpse` |  |
| `enemies/corpse_zoomer_upright.json` | `Corpse` |  |
| `enemies/covern.json` | `Covern` |  |
| `enemies/dead_sidehopper.json` | `DeadSidehopper` |  |
| `enemies/dead_torizo.json` | `DeadTorizo` |  |
| `enemies/dessgeega.json` | `Hopper` |  |
| `enemies/dessgeega_large.json` | `Hopper` |  |
| `enemies/dragon.json` | `Dragon` |  |
| `enemies/evir.json` | `Evir` |  |
| `enemies/evir_spit.json` | `EvirSpit` |  |
| `enemies/eye_door_eye.json` | `EyeDoorEye` |  |
| `enemies/eye_door_spit.json` | `EyeDoorSpit` |  |
| `enemies/eye_door_sweat.json` | `EyeDoorSweat` |  |
| `enemies/face_block.json` | `FaceBlock` |  |
| `enemies/fake_kraid.json` | `FakeKraid` |  |
| `enemies/falling_spark.json` | `FallingSpark` |  |
| `enemies/fireflea.json` | `Fireflea` |  |
| `enemies/fune.json` | `Fune` |  |
| `enemies/gamet.json` | `Gamet` |  |
| `enemies/geega.json` | `Geega` |  |
| `enemies/geruta.json` | `Swooper`, `SwooperFlames` |  |
| `enemies/geruta_flames.json` | `SwooperFlames` |  |
| `enemies/grapple_ripper.json` | `Ripper` |  |
| `enemies/hibashi.json` | `Hibashi` |  |
| `enemies/holtz.json` | `Swooper` |  |
| `enemies/holtz_flames.json` | `SwooperFlames` |  |
| `enemies/jet_ripper.json` | `Ripper` |  |
| `enemies/kago.json` | `Kago` |  |
| `enemies/kago_bug.json` | `KagoBug` |  |
| `enemies/kamer.json` | `Shutter` |  |
| `enemies/ki_hunter_acid.json` | `KiHunterAcid` |  |
| `enemies/ki_hunter_green.json` | `KiHunter` |  |
| `enemies/ki_hunter_red.json` | `KiHunter` |  |
| `enemies/ki_hunter_yellow.json` | `KiHunter` |  |
| `enemies/kzan.json` | `Kzan` |  |
| `enemies/magdollite.json` | `Magdollite` |  |
| `enemies/mama_turtle.json` | `MamaTurtle` |  |
| `enemies/maridia_fly.json` | `Fly` |  |
| `enemies/mella.json` | `Fly` |  |
| `enemies/mellow.json` | `Fly` |  |
| `enemies/metaree.json` | `Diver` |  |
| `enemies/metroid.json` | `Metroid` |  |
| `enemies/mochtroid.json` | `Mochtroid` |  |
| `enemies/mouth_creature.json` | `MouthCreature` |  |
| `enemies/multiviola.json` | `Multiviola` | answers, code, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, sees_in_dark, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/namihe.json` | `Fune` |  |
| `enemies/ninja_pirate_gold.json` | `NinjaPirate` |  |
| `enemies/ninja_pirate_silver.json` | `NinjaPirate` |  |
| `enemies/nuclear_waffle.json` | `NuclearWaffle` |  |
| `enemies/nuclear_waffle_link.json` | `NuclearWaffleLink` |  |
| `enemies/orange_zoomer.json` | `Crawler` |  |
| `enemies/oum.json` | `Oum` |  |
| `enemies/owtch.json` | `Owtch` |  |
| `enemies/pirate_claw.json` | `PirateClaw` |  |
| `enemies/polyp.json` | `Polyp` |  |
| `enemies/polyp_rock.json` | `PolypRock` |  |
| `enemies/powamp.json` | `Powamp` |  |
| `enemies/puyo.json` | `Puyo` |  |
| `enemies/reflec.json` | `Reflec` |  |
| `enemies/rinka.json` | `Rinka` |  |
| `enemies/rinka_spawner.json` | `RinkaSpawner` | code, colliders, light, picture_offset, scene, timelines |
| `enemies/rio.json` | `Rio` |  |
| `enemies/ripper.json` | `Ripper` |  |
| `enemies/sbug.json` | `Sbug` |  |
| `enemies/sciser.json` | `Crawler` |  |
| `enemies/shaktool.json` | `Shaktool` |  |
| `enemies/shutter_destroyable.json` | `Shutter` |  |
| `enemies/shutter_growing.json` | `GrowingShutter` |  |
| `enemies/shutter_shootable.json` | `Shutter` |  |
| `enemies/sidehopper.json` | `Hopper` |  |
| `enemies/sidehopper_large.json` | `Hopper` |  |
| `enemies/sidehopper_tourian.json` | `Hopper` |  |
| `enemies/skree.json` | `Diver` |  |
| `enemies/skultera.json` | `Skultera` | answers, code, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, sees_in_dark, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sova.json` | `Crawler` |  |
| `enemies/spark.json` | `Spark` |  |
| `enemies/squeept.json` | `Squeept` |  |
| `enemies/squeept_flame.json` | `SqueeptFlame` | code, colliders, light, picture_offset, scene, timelines |
| `enemies/stoke.json` | `Stoke` |  |
| `enemies/suspensor_platform.json` | `Tripper` |  |
| `enemies/tripper.json` | `Tripper` |  |
| `enemies/viola.json` | `Crawler` |  |
| `enemies/walking_pirate_gold.json` | `WalkingPirate` |  |
| `enemies/walking_pirate_green.json` | `WalkingPirate` |  |
| `enemies/walking_pirate_grey.json` | `WalkingPirate` |  |
| `enemies/walking_pirate_magenta.json` | `WalkingPirate` |  |
| `enemies/walking_pirate_red.json` | `WalkingPirate` |  |
| `enemies/walking_pirate_silver.json` | `WalkingPirate` |  |
| `enemies/wall_pirate_gold.json` | `WallPirate` |  |
| `enemies/wall_pirate_grey.json` | `WallPirate` |  |
| `enemies/wall_pirate_magenta.json` | `WallPirate` |  |
| `enemies/wall_pirate_silver.json` | `WallPirate` |  |
| `enemies/waver.json` | `Waver` |  |
| `enemies/work_robot.json` | `WorkRobot` |  |
| `enemies/work_robot_unpowered.json` | `WorkRobot` |  |
| `enemies/yapping_maw.json` | `YappingMaw` |  |
| `enemies/yard.json` | `Yard` |  |
| `enemies/zeb.json` | `PipeBug` |  |
| `enemies/zebbo.json` | `PipeBug` |  |
| `enemies/zebetite.json` | `Zebetite` |  |
| `enemies/zeela.json` | `Crawler` |  |
| `enemies/zero.json` | `Crawler` |  |
| `enemies/zoa.json` | `Zoa` |  |
| `enemies/zoomer.json` | `Crawler` |  |
| `hud/hud.json` | `Hud` |  |
| `items/bombs.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/charge_beam.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/energy_tank.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/grapple_beam.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/gravity_suit.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/hi_jump_boots.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/ice_beam.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/missile_tank.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/morph_ball.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/plasma_beam.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/power_bomb_tank.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/reserve_tank.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/scanner.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/screw_attack.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/space_jump.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/spazer_beam.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/speed_booster.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/spring_ball.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/super_missile_tank.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/varia_suit.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/wave_beam.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `items/xray_scope.json` | `PlacedItem` | code, colliders, light, picture_offset, scene, timelines |
| `objects/atomic_dome.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/atomic_housing_joint.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/atomic_housing_length.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/atomic_housing_ring.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/atomic_housing_tangled_wires.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/atomic_housing_wires.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/attic_chain.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/attic_insulator.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/broken_tank_remains.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/broken_tank_top.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/ceres_door_frame.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/ceres_door_frame_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/ceres_door_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_door_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_elevator_door.json` | `CeresElevatorDoor` |  |
| `objects/ceres_ridley_room_door.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_sign.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/ceres_sign_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/ceres_steam_down.json` | `SteamVent` | code, colliders, hit_damage, hits_without_damage, light, picture_offset, scene, timelines |
| `objects/ceres_steam_left.json` | `SteamVent` | code, colliders, hit_damage, hits_without_damage, light, picture_offset, scene, timelines |
| `objects/ceres_steam_right.json` | `SteamVent` | code, colliders, hit_damage, hits_without_damage, light, picture_offset, scene, timelines |
| `objects/ceres_steam_up.json` | `SteamVent` | code, colliders, hit_damage, hits_without_damage, light, picture_offset, scene, timelines |
| `objects/crate.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/crateria_tunnel_length.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/dachora.json` | `Dachora` |  |
| `objects/dead_soldier.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/demon_head_post.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/demon_head_post_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/door_cap_blue_down.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_up.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_eye_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_eye_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_down.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_up.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_down.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_up.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_down.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_up.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_down.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_left.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_right.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_up.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/doorway_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/doorway_left.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/doorway_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/doorway_up.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/dragon_head.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/elevator.json` | `Elevator` | code, colliders, light, picture_offset, scene, timelines |
| `objects/elevator_frame.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/empty_atomic_dome.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/empty_atomic_dome_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/energy_station.json` | `ArmedStation` | code, colliders, light, picture_offset, refills, scene, timelines, works_when_full |
| `objects/escape_dachora.json` | `EscapeDachora` | code, colliders, light, picture_offset, scene, timelines |
| `objects/escape_etecoon.json` | `EscapeEtecoon` | code, colliders, light, picture_offset, scene, timelines |
| `objects/escape_gate.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/etecoon.json` | `Etecoon` |  |
| `objects/floor_vent.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/gate.json` | `Gate` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch.json` | `GateSwitch` |  |
| `objects/giant_mushroom_cap.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/giant_mushroom_foot.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/giant_mushroom_slope_foot.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/giant_mushroom_stalk.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/giant_mushroom_tall_stalk_left.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/giant_mushroom_tall_stalk_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/glass_tube.json` | `GlassTube` |  |
| `objects/green_brinstar_lamp.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/growing_shutter_housing.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/gunship.json` | `Gunship` |  |
| `objects/hanging_pod.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/hanging_pod_fitting.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/hanging_pod_link.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/headless_idol.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/headless_idol_cut_on_left.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/headless_idol_cut_on_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/item_shell.json` | `Barrier` | any_hit, close_sound, code, colliders, damaged_by, health, hurt_sound, light, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/laboratory_machine_bottom.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/laboratory_machine_top.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/map_station.json` | `ArmedStation` | code, colliders, light, picture_offset, refills, scene, timelines, works_when_full |
| `objects/maridia_pipe_flare.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/maridia_pipe_flare_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/missile_station.json` | `ArmedStation` | code, colliders, light, picture_offset, refills, scene, timelines, works_when_full |
| `objects/morph_ball_eye.json` | `MorphBallEye` |  |
| `objects/mother_brain_escape_door.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/mother_brain_tank.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/mother_brain_tank_rim.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/mother_brain_tube_left.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/mother_brain_tube_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/norfair_ceiling_ornament.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/norfair_claw.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/norfair_claw_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/norfair_pipe_opening.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/objective_barrier.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/phantoon_fight_door.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_cap.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_cap_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_cap_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_cap_upside_down_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_collar.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_flange.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_flange_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_joint.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_joint_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_joint_upside_down_cut_on_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_length.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_length_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_mouth.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_mouth_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_opening.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_opening_facing_left.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/pipe_opening_facing_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/ragged_headless_idol.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/samus_eater_plant.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/samus_eater_plant_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/save_station.json` | `SaveStation` |  |
| `objects/seated_chozo.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/seated_chozo_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/seated_idol.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/spore_spawn_flower.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/standing_chozo.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/statues_hallway_lamp.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/statues_hallway_lamp_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/torn_tube_mouth.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/torn_tube_mouth_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tourian_bulb.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tourian_post.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tourian_post_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tourian_post_upside_down.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tube_mouth.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tube_mouth_mirrored.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tunnel_doorway_left.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/tunnel_doorway_right.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/unpowered_map_station.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/unpowered_save_station.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `objects/warehouse_monster.json` | `Fixture` | code, colliders, light, picture_offset, scene, timelines |
| `samus/power_bomb.json` | `PowerBomb` |  |
| `samus/samus.json` | `Samus` |  |

## Room layouts

Each is a terrain layout. Those with patches listed must hold patches of those names.

| File | Patches |
| --- | --- |
| `rooms/brinstar/alpha_power_bomb_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/below_spazer_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/beta_power_bomb_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/big_pink_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/billy_mays_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/blue_brinstar_boulders_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/blue_brinstar_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/brinstar_pre_map_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/brinstar_reserve_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/caterpillar_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/construction_zone_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/dachora_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/early_supers_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/energy_refill_room_door_on_right_in_blue_refill.json` |  |
| `rooms/brinstar/etecoon_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/etecoon_super_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/first_missile_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_beetoms_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_firefleas_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_main_shaft_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/green_brinstar_main_shaft_in_green_blue_brinstar_way_down.json` |  |
| `rooms/brinstar/green_brinstar_missile_refill_in_yellow_refill.json` |  |
| `rooms/brinstar/green_hill_zone_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/hellway_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/hopper_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/kraid_eye_door_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/kraid_in_kraid.json` | ceiling_clear, ceiling_fill_clear, spikes_clear |
| `rooms/brinstar/kraid_refill_in_yellow_refill.json` |  |
| `rooms/brinstar/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/brinstar/mini_kraid_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/morph_ball_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/noob_bridge_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/pink_brinstar_hoppers_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/pink_brinstar_power_bombs_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/red_brinstar_firefleas_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/red_tower_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/save_room_door_on_left_in_save_station.json` |  |
| `rooms/brinstar/save_room_door_on_right_in_save_station.json` |  |
| `rooms/brinstar/skree_boost_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/spazer_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/spore_spawn_farming_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/spore_spawn_in_green_blue_brinstar.json` | ceiling_open |
| `rooms/brinstar/spore_spawn_kihunters_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/spore_spawn_super_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/varia_suit_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_energy_tank_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_entrance_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_kihunter_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/warehouse_zeela_in_red_brinstar_kraid.json` |  |
| `rooms/brinstar/waterway_energy_tank_in_green_blue_brinstar.json` |  |
| `rooms/brinstar/xray_scope_in_red_brinstar_kraid.json` |  |
| `rooms/ceres/ceres_elevator_in_blue_ceres_elevator.json` |  |
| `rooms/ceres/ceres_elevator_in_white_ceres_elevator.json` |  |
| `rooms/ceres/ceres_ridley_hallway_in_blue_ceres.json` |  |
| `rooms/ceres/ceres_ridley_hallway_in_white_ceres.json` |  |
| `rooms/ceres/ceres_ridley_in_blue_ceres_ridley.json` |  |
| `rooms/ceres/ceres_ridley_in_white_ceres_ridley.json` |  |
| `rooms/ceres/dead_scientist_in_blue_ceres.json` |  |
| `rooms/ceres/dead_scientist_in_white_ceres.json` |  |
| `rooms/ceres/falling_tile_in_blue_ceres.json` |  |
| `rooms/ceres/falling_tile_in_white_ceres.json` |  |
| `rooms/ceres/magnet_stairs_in_blue_ceres.json` |  |
| `rooms/ceres/magnet_stairs_in_white_ceres.json` |  |
| `rooms/crateria/bomb_torizo_in_lower_crateria.json` | wall_shot_blocks |
| `rooms/crateria/bowling_alley_path_in_upper_crateria.json` |  |
| `rooms/crateria/climb_in_lower_crateria.json` |  |
| `rooms/crateria/climb_in_old_tourian.json` |  |
| `rooms/crateria/crab_maze_in_upper_crateria.json` |  |
| `rooms/crateria/crateria_kihunter_in_upper_crateria.json` |  |
| `rooms/crateria/crateria_power_bombs_in_upper_crateria.json` |  |
| `rooms/crateria/crateria_super_in_lower_crateria.json` |  |
| `rooms/crateria/crateria_tube_in_upper_crateria.json` |  |
| `rooms/crateria/east_ocean_in_upper_crateria.json` |  |
| `rooms/crateria/elevator_to_blue_brinstar_in_lower_crateria.json` |  |
| `rooms/crateria/final_missile_bombway_in_lower_crateria.json` |  |
| `rooms/crateria/final_missile_in_lower_crateria.json` |  |
| `rooms/crateria/flyway_in_lower_crateria.json` |  |
| `rooms/crateria/forgotten_highway_elbow_in_upper_crateria.json` |  |
| `rooms/crateria/forgotten_highway_elevator_in_lower_crateria.json` |  |
| `rooms/crateria/forgotten_highway_kagos_in_upper_crateria.json` |  |
| `rooms/crateria/gauntlet_energy_tank_in_upper_crateria.json` |  |
| `rooms/crateria/gauntlet_entrance_in_upper_crateria.json` |  |
| `rooms/crateria/green_brinstar_elevator_in_lower_crateria.json` |  |
| `rooms/crateria/green_pirates_shaft_in_lower_crateria.json` |  |
| `rooms/crateria/landing_site_in_upper_crateria.json` |  |
| `rooms/crateria/lower_mushrooms_in_lower_crateria.json` |  |
| `rooms/crateria/map_station_room_door_on_left_in_map_statues.json` |  |
| `rooms/crateria/moat_in_upper_crateria.json` |  |
| `rooms/crateria/parlor_in_upper_crateria.json` | animals_passage_open |
| `rooms/crateria/pit_in_lower_crateria.json` |  |
| `rooms/crateria/pit_in_old_tourian.json` |  |
| `rooms/crateria/pre_bowling_in_upper_crateria.json` |  |
| `rooms/crateria/pre_map_flyway_in_lower_crateria.json` |  |
| `rooms/crateria/red_brinstar_elevator_in_lower_crateria.json` |  |
| `rooms/crateria/save_room_door_on_right_in_save_station.json` |  |
| `rooms/crateria/statues_hallway_in_statues_hall.json` |  |
| `rooms/crateria/statues_in_map_statues.json` | floor_clear |
| `rooms/crateria/terminator_in_lower_crateria.json` |  |
| `rooms/crateria/west_ocean_in_upper_crateria.json` |  |
| `rooms/maridia/aqueduct_in_sandy_maridia.json` |  |
| `rooms/maridia/below_botwoon_energy_tank_in_sandy_maridia.json` |  |
| `rooms/maridia/botwoon_energy_tank_in_sandy_maridia.json` |  |
| `rooms/maridia/botwoon_hallway_in_sandy_maridia.json` |  |
| `rooms/maridia/botwoon_in_sandy_maridia.json` | wall_down |
| `rooms/maridia/botwoon_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/bug_sand_hole_in_sandy_maridia.json` |  |
| `rooms/maridia/butterfly_in_sandy_maridia.json` |  |
| `rooms/maridia/colosseum_in_sandy_maridia.json` |  |
| `rooms/maridia/crab_hole_in_sandless_maridia.json` |  |
| `rooms/maridia/crab_shaft_in_sandless_maridia.json` |  |
| `rooms/maridia/crab_tunnel_in_sandless_maridia.json` |  |
| `rooms/maridia/draygon_in_draygon.json` | draygon_cannon_lower_left_broken, draygon_cannon_lower_right_broken, draygon_cannon_upper_left_broken, draygon_cannon_upper_right_broken |
| `rooms/maridia/east_aqueduct_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/east_cactus_alley_in_sandy_maridia.json` |  |
| `rooms/maridia/east_pants_in_sandy_maridia.json` |  |
| `rooms/maridia/east_sand_hall_in_sandy_maridia.json` |  |
| `rooms/maridia/east_sand_hole_in_sandy_maridia.json` |  |
| `rooms/maridia/east_tunnel_in_sandless_maridia.json` |  |
| `rooms/maridia/energy_refill_room_door_on_left_in_blue_refill.json` |  |
| `rooms/maridia/fish_tank_in_sandless_maridia.json` |  |
| `rooms/maridia/glass_tunnel_default_in_sandless_maridia.json` |  |
| `rooms/maridia/glass_tunnel_when_maridia_noob_tube_broken_in_sandless_maridia.json` |  |
| `rooms/maridia/halfie_climb_in_sandy_maridia.json` |  |
| `rooms/maridia/kassiuz_in_sandless_maridia.json` |  |
| `rooms/maridia/main_street_in_sandless_maridia.json` |  |
| `rooms/maridia/mama_turtle_in_sandless_maridia.json` |  |
| `rooms/maridia/map_station_room_door_on_left_in_map_statues.json` |  |
| `rooms/maridia/maridia_elevator_in_sandless_maridia.json` |  |
| `rooms/maridia/maridia_missile_refill_in_blue_refill.json` |  |
| `rooms/maridia/mt_everest_in_sandless_maridia.json` |  |
| `rooms/maridia/northwest_maridia_bug_in_sandless_maridia.json` |  |
| `rooms/maridia/oasis_in_sandy_maridia.json` |  |
| `rooms/maridia/pants_in_sandy_maridia.json` |  |
| `rooms/maridia/plasma_beach_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/plasma_in_sandless_maridia.json` |  |
| `rooms/maridia/plasma_spark_in_sandless_maridia.json` |  |
| `rooms/maridia/plasma_tutorial_in_sandless_maridia.json` |  |
| `rooms/maridia/pseudo_plasma_spark_in_sandless_maridia.json` |  |
| `rooms/maridia/red_fish_in_sandless_maridia.json` |  |
| `rooms/maridia/save_room_door_on_left_in_save_station.json` |  |
| `rooms/maridia/save_room_door_on_right_in_save_station.json` |  |
| `rooms/maridia/save_room_doors_on_both_sides_in_save_station.json` |  |
| `rooms/maridia/shaktool_default_in_sandy_maridia.json` |  |
| `rooms/maridia/shaktool_when_shaktool_cleared_path_in_sandy_maridia.json` |  |
| `rooms/maridia/space_jump_in_sandy_maridia.json` |  |
| `rooms/maridia/springball_in_sandy_maridia.json` |  |
| `rooms/maridia/the_precious_in_sandy_maridia.json` |  |
| `rooms/maridia/thread_the_needle_in_sandless_maridia.json` |  |
| `rooms/maridia/toilet_in_sandy_maridia.json` |  |
| `rooms/maridia/watering_hole_in_sandless_maridia.json` |  |
| `rooms/maridia/west_aqueduct_quicksand_in_sandy_maridia.json` |  |
| `rooms/maridia/west_cactus_alley_in_sandy_maridia.json` |  |
| `rooms/maridia/west_sand_hall_in_sandy_maridia.json` |  |
| `rooms/maridia/west_sand_hall_tunnel_in_sandless_maridia.json` |  |
| `rooms/maridia/west_sand_hole_in_sandy_maridia.json` |  |
| `rooms/maridia/west_tunnel_in_sandless_maridia.json` |  |
| `rooms/norfair/acid_snakes_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/acid_statue_in_heated_norfair.json` | chozo_plug_gone |
| `rooms/norfair/amphitheatre_in_heated_norfair.json` |  |
| `rooms/norfair/bat_cave_in_heated_norfair.json` |  |
| `rooms/norfair/bubble_mountain_in_heated_norfair.json` |  |
| `rooms/norfair/business_center_in_unheated_norfair.json` |  |
| `rooms/norfair/cathedral_entrance_in_heated_norfair.json` |  |
| `rooms/norfair/cathedral_in_heated_norfair.json` |  |
| `rooms/norfair/crocomire_escape_in_heated_norfair.json` |  |
| `rooms/norfair/crocomire_in_crocomire.json` | break_through_bridge, bridge_collapsed, bridge_crumbles_1, bridge_crumbles_2, bridge_wall, skeleton_wall, spike_wall_breaking, spike_wall_open |
| `rooms/norfair/crocomire_speedway_in_heated_norfair.json` |  |
| `rooms/norfair/crumble_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/double_chamber_in_heated_norfair.json` |  |
| `rooms/norfair/energy_refill_room_door_on_left_in_blue_refill.json` |  |
| `rooms/norfair/fast_pillars_setup_in_heated_norfair.json` |  |
| `rooms/norfair/fast_ripper_in_heated_norfair.json` |  |
| `rooms/norfair/frog_speedway_in_unheated_norfair.json` |  |
| `rooms/norfair/golden_torizo_in_heated_norfair.json` |  |
| `rooms/norfair/grapple_beam_in_unheated_norfair.json` |  |
| `rooms/norfair/grapple_tutorial1_in_unheated_norfair.json` |  |
| `rooms/norfair/grapple_tutorial2_in_unheated_norfair.json` |  |
| `rooms/norfair/grapple_tutorial3_in_unheated_norfair.json` |  |
| `rooms/norfair/green_bubbles_missiles_in_heated_norfair.json` |  |
| `rooms/norfair/hi_jump_boots_in_unheated_norfair.json` |  |
| `rooms/norfair/hi_jump_energy_tank_in_unheated_norfair.json` |  |
| `rooms/norfair/ice_beam_acid_in_heated_norfair.json` |  |
| `rooms/norfair/ice_beam_gate_in_unheated_norfair.json` |  |
| `rooms/norfair/ice_beam_in_unheated_norfair.json` |  |
| `rooms/norfair/ice_beam_snake_in_heated_norfair.json` |  |
| `rooms/norfair/ice_beam_tutorial_in_heated_norfair.json` |  |
| `rooms/norfair/kronic_boost_in_heated_norfair.json` |  |
| `rooms/norfair/lava_dive_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_elevator_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_escape_power_bombs_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_farming_in_heated_norfair.json` |  |
| `rooms/norfair/lower_norfair_fireflea_in_unheated_norfair.json` |  |
| `rooms/norfair/lower_norfair_spring_ball_maze_in_heated_norfair.json` |  |
| `rooms/norfair/magdollite_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/main_hall_in_heated_norfair.json` |  |
| `rooms/norfair/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/norfair/metal_pirates_in_heated_norfair.json` |  |
| `rooms/norfair/mickey_mouse_in_heated_norfair.json` |  |
| `rooms/norfair/norfair_reserve_tank_in_heated_norfair.json` |  |
| `rooms/norfair/pillar_in_heated_norfair.json` |  |
| `rooms/norfair/plowerhouse_in_heated_norfair.json` |  |
| `rooms/norfair/post_crocomire_farming_in_heated_norfair.json` |  |
| `rooms/norfair/post_crocomire_jump_in_unheated_norfair.json` |  |
| `rooms/norfair/post_crocomire_missile_in_unheated_norfair.json` |  |
| `rooms/norfair/post_crocomire_power_bombs_in_heated_norfair.json` |  |
| `rooms/norfair/post_crocomire_shaft_in_unheated_norfair.json` |  |
| `rooms/norfair/purple_farming_in_heated_norfair.json` |  |
| `rooms/norfair/purple_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/red_kihunter_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/red_pirate_shaft_in_heated_norfair.json` |  |
| `rooms/norfair/ridley_energy_tank_in_heated_norfair.json` |  |
| `rooms/norfair/ridley_in_heated_norfair.json` |  |
| `rooms/norfair/rising_tide_in_heated_norfair.json` |  |
| `rooms/norfair/save_room_door_on_left_in_save_station.json` |  |
| `rooms/norfair/save_room_door_on_right_in_save_station.json` |  |
| `rooms/norfair/save_room_doors_on_both_sides_in_save_station.json` |  |
| `rooms/norfair/screw_attack_in_heated_norfair.json` |  |
| `rooms/norfair/single_chamber_in_heated_norfair.json` |  |
| `rooms/norfair/speed_booster_hall_in_heated_norfair.json` |  |
| `rooms/norfair/speed_booster_in_heated_norfair.json` |  |
| `rooms/norfair/spiky_acid_snakes_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/spiky_platforms_tunnel_in_heated_norfair.json` |  |
| `rooms/norfair/three_musketeers_in_heated_norfair.json` |  |
| `rooms/norfair/upper_norfair_farming_in_heated_norfair.json` |  |
| `rooms/norfair/upper_norfair_refill_in_blue_refill.json` |  |
| `rooms/norfair/volcano_in_heated_norfair.json` |  |
| `rooms/norfair/wasteland_in_heated_norfair.json` |  |
| `rooms/norfair/wave_beam_in_heated_norfair.json` |  |
| `rooms/norfair/worst_room_in_the_game_in_heated_norfair.json` |  |
| `rooms/tourian/big_boy_in_tourian.json` | walls_down, walls_up |
| `rooms/tourian/blue_hopper_in_tourian.json` |  |
| `rooms/tourian/dust_torizo_in_tourian.json` |  |
| `rooms/tourian/metroids1_in_tourian.json` |  |
| `rooms/tourian/metroids2_in_tourian.json` |  |
| `rooms/tourian/metroids3_in_tourian.json` |  |
| `rooms/tourian/metroids4_in_tourian.json` |  |
| `rooms/tourian/mother_brain_in_mother_brain.json` | ceiling_clear, escape_door, glass_cleared, glass_intact, glass_pane_cracked, glass_pane_cracked_through, glass_pane_shifted, glass_pane_shifted_crumbling, glass_pane_shifted_emptying, glass_pane_transition, glass_rim_buckling, glass_rim_bursting, glass_rim_gone, mural_row_1, mural_row_10, mural_row_11, mural_row_12, mural_row_2, mural_row_3, mural_row_4, mural_row_5, mural_row_6, mural_row_7, mural_row_8, mural_row_9, sealed_wall_1, sealed_wall_2, tube_gone_1, tube_gone_2, tube_gone_3, tube_gone_4, tube_gone_5, tube_gone_6, tube_gone_7, tube_gone_8, tube_gone_9 |
| `rooms/tourian/rinka_shaft_in_tourian.json` |  |
| `rooms/tourian/save_room_door_on_left_in_save_station.json` |  |
| `rooms/tourian/save_room_door_on_right_in_save_station.json` |  |
| `rooms/tourian/seaweed_in_tourian.json` |  |
| `rooms/tourian/tourian_escape1_in_tourian.json` |  |
| `rooms/tourian/tourian_escape2_in_tourian.json` |  |
| `rooms/tourian/tourian_escape3_in_tourian.json` |  |
| `rooms/tourian/tourian_escape4_in_tourian.json` |  |
| `rooms/tourian/tourian_eye_door_in_tourian.json` |  |
| `rooms/tourian/tourian_first_in_tourian.json` |  |
| `rooms/tourian/tourian_recharge_in_yellow_refill.json` |  |
| `rooms/wrecked_ship/assembly_line_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/assembly_line_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/attic_default_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/attic_when_area_boss_dead_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/basement_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/basement_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/bowling_alley_in_wrecked_ship_power_off.json` | chozo_plug_10_28, chozo_plug_11_28, chozo_plug_12_28, chozo_plug_13_28, chozo_plug_14_28, chozo_plug_15_28, chozo_plug_16_28, chozo_plug_17_28, chozo_plug_18_28, chozo_plug_19_28, chozo_plug_20_28, chozo_plug_21_28, chozo_plug_22_28, chozo_plug_38_28, chozo_plug_39_28, chozo_plug_40_28, chozo_plug_41_28, chozo_plug_42_28, chozo_plug_43_28, chozo_plug_44_28, chozo_plug_45_28, chozo_plug_46_28, chozo_plug_47_28, chozo_plug_48_28, chozo_plug_49_28, chozo_plug_4_28, chozo_plug_50_28, chozo_plug_50_44, chozo_plug_51_28, chozo_plug_51_44, chozo_plug_52_28, chozo_plug_53_28, chozo_plug_54_28, chozo_plug_55_28, chozo_plug_56_28, chozo_plug_57_28, chozo_plug_58_28, chozo_plug_58_44, chozo_plug_59_28, chozo_plug_59_44, chozo_plug_5_28, chozo_plug_60_28, chozo_plug_61_28, chozo_plug_62_28, chozo_plug_63_28, chozo_plug_64_28, chozo_plug_65_28, chozo_plug_66_28, chozo_plug_67_28, chozo_plug_68_28, chozo_plug_69_28, chozo_plug_6_28, chozo_plug_7_28, chozo_plug_85_19, chozo_plug_85_20, chozo_plug_85_21, chozo_plug_89_19, chozo_plug_89_20, chozo_plug_89_21, chozo_plug_8_28, chozo_plug_93_19, chozo_plug_93_20, chozo_plug_93_21, chozo_plug_9_28, chozo_way_open, chozo_way_shut |
| `rooms/wrecked_ship/bowling_alley_in_wrecked_ship_power_on.json` | chozo_plug_10_28, chozo_plug_11_28, chozo_plug_12_28, chozo_plug_13_28, chozo_plug_14_28, chozo_plug_15_28, chozo_plug_16_28, chozo_plug_17_28, chozo_plug_18_28, chozo_plug_19_28, chozo_plug_20_28, chozo_plug_21_28, chozo_plug_22_28, chozo_plug_38_28, chozo_plug_39_28, chozo_plug_40_28, chozo_plug_41_28, chozo_plug_42_28, chozo_plug_43_28, chozo_plug_44_28, chozo_plug_45_28, chozo_plug_46_28, chozo_plug_47_28, chozo_plug_48_28, chozo_plug_49_28, chozo_plug_4_28, chozo_plug_50_28, chozo_plug_50_44, chozo_plug_51_28, chozo_plug_51_44, chozo_plug_52_28, chozo_plug_53_28, chozo_plug_54_28, chozo_plug_55_28, chozo_plug_56_28, chozo_plug_57_28, chozo_plug_58_28, chozo_plug_58_44, chozo_plug_59_28, chozo_plug_59_44, chozo_plug_5_28, chozo_plug_60_28, chozo_plug_61_28, chozo_plug_62_28, chozo_plug_63_28, chozo_plug_64_28, chozo_plug_65_28, chozo_plug_66_28, chozo_plug_67_28, chozo_plug_68_28, chozo_plug_69_28, chozo_plug_6_28, chozo_plug_7_28, chozo_plug_85_19, chozo_plug_85_20, chozo_plug_85_21, chozo_plug_89_19, chozo_plug_89_20, chozo_plug_89_21, chozo_plug_8_28, chozo_plug_93_19, chozo_plug_93_20, chozo_plug_93_21, chozo_plug_9_28, chozo_way_open, chozo_way_shut |
| `rooms/wrecked_ship/electric_death_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/electric_death_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/gravity_suit_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/gravity_suit_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/wrecked_ship/map_station_room_door_on_right_in_wrecked_ship_map_power_off.json` |  |
| `rooms/wrecked_ship/phantoon_in_wrecked_ship_power_off.json` | fight_door_held |
| `rooms/wrecked_ship/phantoon_in_wrecked_ship_power_on.json` | fight_door_held |
| `rooms/wrecked_ship/save_room_door_on_left_in_map_statues.json` |  |
| `rooms/wrecked_ship/save_room_door_on_left_in_wrecked_ship_map_power_off.json` |  |
| `rooms/wrecked_ship/spiky_death_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/spiky_death_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/sponge_bath_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/sponge_bath_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_east_super_default_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_east_super_when_area_boss_dead_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_energy_tank_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_energy_tank_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_entrance_in_wrecked_ship_power_off.json` | treadmill_leftwards, treadmill_rightwards |
| `rooms/wrecked_ship/wrecked_ship_entrance_in_wrecked_ship_power_on.json` | treadmill_leftwards, treadmill_rightwards |
| `rooms/wrecked_ship/wrecked_ship_main_shaft_default_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_main_shaft_when_area_boss_dead_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/wrecked_ship_west_super_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/wrecked_ship_west_super_in_wrecked_ship_power_on.json` |  |

## Other files named

| File | Named in |
| --- | --- |
| `areas/objective.png` | `engine/world/AreaMapNames.cs` |
| `audio/music_loops.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/music_sets.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/music_sound_effects.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/music_versions.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `audio/sound_hearing.json` | `game/compatibility/HeardLibraries.cs`, `game/data/DataForms.cs` |
| `audio/sound_versions.json` | `game/compatibility/CartridgeSounds.cs`, `game/data/DataForms.cs` |
| `backdrops/blue_ceres/ceres_capsule_hall.png` | `assets/rooms/ceres/ceres_ridley_hallway.room`, `assets/rooms/ceres/falling_tile.room`, `assets/rooms/ceres/magnet_stairs.room` |
| `backdrops/blue_ceres/level_dead_scientist.png` | `assets/rooms/ceres/dead_scientist.room` |
| `backdrops/blue_ceres_elevator/ceres_elevator_dark.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/blue_ceres_elevator/ceres_elevator_lamp.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/blue_ceres_elevator/ceres_elevator_light.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/blue_ceres_elevator/ceres_elevator_shaft.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/blue_ceres_ridley/ceres_baby_horizontal.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_ceres_ridley/ceres_baby_round.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_ceres_ridley/ceres_baby_vertical.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_ceres_ridley/ceres_ridley_floor.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_ceres_ridley/ceres_wings_lowered.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_ceres_ridley/ceres_wings_raised.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_ceres_ridley/level_ceres_ridley.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/blue_refill/station_columns.png` | `assets/rooms/brinstar/dachora_energy_refill.room`, `assets/rooms/brinstar/red_tower_refill.room`, `assets/rooms/maridia/maridia_energy_refill.room` and 3 more |
| `backdrops/green_blue_brinstar/brinstar_dark_pattern.png` | `assets/rooms/brinstar/big_pink.room` |
| `backdrops/green_blue_brinstar/brinstar_horizontal_glow_patches.png` | `assets/rooms/brinstar/etecoon_energy_tank.room`, `assets/rooms/brinstar/etecoon_super.room`, `assets/rooms/brinstar/green_brinstar_beetoms.room` and 2 more |
| `backdrops/green_blue_brinstar/brinstar_large_horizontal_pattern.png` | `assets/rooms/brinstar/brinstar_reserve_tank.room` |
| `backdrops/green_blue_brinstar/brinstar_medium_horizontal_pattern.png` | `assets/rooms/brinstar/brinstar_pre_map.room` |
| `backdrops/green_blue_brinstar/brinstar_small_pattern.png` | `assets/rooms/brinstar/construction_zone.room`, `assets/rooms/brinstar/first_missile.room`, `assets/rooms/brinstar/spore_spawn_super.room` |
| `backdrops/green_blue_brinstar/brinstar_spheres_pattern.png` | `assets/rooms/brinstar/green_hill_zone.room` |
| `backdrops/green_blue_brinstar/brinstar_thin_horizontal_pattern.png` | `assets/rooms/brinstar/early_supers.room`, `assets/rooms/brinstar/pink_brinstar_hoppers.room`, `assets/rooms/brinstar/pink_brinstar_power_bombs.room` and 1 more |
| `backdrops/green_blue_brinstar/brinstar_varied_small_pattern.png` | `assets/rooms/brinstar/billy_mays.room`, `assets/rooms/brinstar/blue_brinstar_boulders.room`, `assets/rooms/brinstar/blue_brinstar_energy_tank.room` and 1 more |
| `backdrops/green_blue_brinstar/brinstar_vertical_glow_patches.png` | `assets/rooms/brinstar/green_brinstar_main_shaft.room` |
| `backdrops/green_blue_brinstar/level_dachora.png` | `assets/rooms/brinstar/dachora.room` |
| `backdrops/green_blue_brinstar/level_green_brinstar_firefleas.png` | `assets/rooms/brinstar/green_brinstar_firefleas.room` |
| `backdrops/green_blue_brinstar/level_hopper_energy_tank.png` | `assets/rooms/brinstar/hopper_energy_tank.room` |
| `backdrops/green_blue_brinstar/level_spore_spawn.png` | `assets/rooms/brinstar/spore_spawn.room` |
| `backdrops/green_blue_brinstar/level_spore_spawn_farming.png` | `assets/rooms/brinstar/spore_spawn_farming.room` |
| `backdrops/heated_norfair/level_bat_cave.png` | `assets/rooms/norfair/bat_cave.room` |
| `backdrops/heated_norfair/level_crocomire_escape.png` | `assets/rooms/norfair/crocomire_escape.room` |
| `backdrops/heated_norfair/level_double_chamber.png` | `assets/rooms/norfair/double_chamber.room` |
| `backdrops/heated_norfair/level_golden_torizo.png` | `assets/rooms/norfair/golden_torizo.room` |
| `backdrops/heated_norfair/level_kronic_boost.png` | `assets/rooms/norfair/kronic_boost.room` |
| `backdrops/heated_norfair/level_post_crocomire_farming.png` | `assets/rooms/norfair/post_crocomire_farming.room` |
| `backdrops/heated_norfair/level_single_chamber.png` | `assets/rooms/norfair/single_chamber.room` |
| `backdrops/heated_norfair/level_upper_norfair_farming.png` | `assets/rooms/norfair/upper_norfair_farming.room` |
| `backdrops/heated_norfair/level_volcano.png` | `assets/rooms/norfair/volcano.room` |
| `backdrops/heated_norfair/norfair_bubbles.png` | `assets/rooms/norfair/bubble_mountain.room`, `assets/rooms/norfair/green_bubbles_missiles.room` |
| `backdrops/heated_norfair/norfair_cavern_horizontal_ruins.png` | `assets/rooms/norfair/worst_room_in_the_game.room` |
| `backdrops/heated_norfair/norfair_cavern_room_pillars.png` | `assets/rooms/norfair/acid_statue.room`, `assets/rooms/norfair/lower_norfair_escape_power_bombs.room`, `assets/rooms/norfair/ridley.room` and 3 more |
| `backdrops/heated_norfair/norfair_cavern_stalactites.png` | `assets/rooms/norfair/acid_snakes_tunnel.room`, `assets/rooms/norfair/lower_norfair_elevator.room`, `assets/rooms/norfair/magdollite_tunnel.room` and 5 more |
| `backdrops/heated_norfair/norfair_cavern_vertical.png` | `assets/rooms/norfair/crumble_shaft.room`, `assets/rooms/norfair/red_pirate_shaft.room` |
| `backdrops/heated_norfair/norfair_cavern_vertical_ruins.png` | `assets/rooms/norfair/fast_ripper.room`, `assets/rooms/norfair/main_hall.room`, `assets/rooms/norfair/pillar.room` |
| `backdrops/heated_norfair/norfair_green_rocks_red_below.png` | `assets/rooms/norfair/cathedral.room`, `assets/rooms/norfair/cathedral_entrance.room` |
| `backdrops/heated_norfair/norfair_purple_patches.png` | `assets/rooms/norfair/lower_norfair_spring_ball_maze.room`, `assets/rooms/norfair/mickey_mouse.room`, `assets/rooms/norfair/norfair_reserve_tank.room` and 3 more |
| `backdrops/heated_norfair/norfair_room_statues.png` | `assets/rooms/norfair/lower_norfair_farming.room`, `assets/rooms/norfair/metal_pirates.room`, `assets/rooms/norfair/plowerhouse.room` |
| `backdrops/heated_norfair/norfair_small_pattern_brown_purple.png` | `assets/rooms/norfair/amphitheatre.room`, `assets/rooms/norfair/crocomire_speedway.room`, `assets/rooms/norfair/ice_beam_snake.room` and 3 more |
| `backdrops/heated_norfair/norfair_small_pattern_brown_purple_bright.png` | `assets/rooms/norfair/ice_beam_acid.room`, `assets/rooms/norfair/ice_beam_tutorial.room`, `assets/rooms/norfair/speed_booster.room` |
| `backdrops/heated_norfair/norfair_vertical_pattern_brick.png` | `assets/rooms/norfair/fast_pillars_setup.room` |
| `backdrops/lower_crateria/crateria_brick_room.png` | `assets/rooms/crateria/final_missile_bombway.room`, `assets/rooms/crateria/green_pirates_shaft.room` |
| `backdrops/lower_crateria/crateria_brick_room_wall_art.png` | `assets/rooms/crateria/pre_map_flyway.room` |
| `backdrops/lower_crateria/crateria_brick_room_wall_art_dark.png` | `assets/rooms/crateria/flyway.room` |
| `backdrops/lower_crateria/crateria_elevator.png` | `assets/rooms/crateria/elevator_to_blue_brinstar.room`, `assets/rooms/crateria/forgotten_highway_elevator.room`, `assets/rooms/crateria/green_brinstar_elevator.room` and 1 more |
| `backdrops/lower_crateria/crateria_mechanical.png` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/crateria_super.room` and 2 more |
| `backdrops/lower_crateria/crateria_purple_rocks.png` | `assets/rooms/crateria/lower_mushrooms.room`, `assets/rooms/crateria/terminator.room` |
| `backdrops/map_statues/station_columns.png` | `assets/rooms/brinstar/green_brinstar_map.room`, `assets/rooms/crateria/crateria_map.room`, `assets/rooms/maridia/maridia_map.room` and 3 more |
| `backdrops/mother_brain/tourian_pipe_room_dark.png` | `assets/rooms/tourian/mother_brain.room` |
| `backdrops/old_tourian/crateria_mechanical.png` | `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/pit.room` |
| `backdrops/red_brinstar_kraid/brinstar_blue_grid_blocks.png` | `assets/rooms/brinstar/alpha_power_bomb.room`, `assets/rooms/brinstar/spazer.room` |
| `backdrops/red_brinstar_kraid/brinstar_mechanical_room.png` | `assets/rooms/brinstar/warehouse_entrance.room` |
| `backdrops/red_brinstar_kraid/brinstar_mechanical_room_spike_floor.png` | `assets/rooms/brinstar/xray_scope.room` |
| `backdrops/red_brinstar_kraid/brinstar_narrow_vertical_tower_brick.png` | `assets/rooms/brinstar/beta_power_bomb.room`, `assets/rooms/brinstar/skree_boost.room` |
| `backdrops/red_brinstar_kraid/brinstar_narrow_vertical_tower_brick_vines.png` | `assets/rooms/brinstar/mini_kraid.room` |
| `backdrops/red_brinstar_kraid/brinstar_vertical_brick.png` | `assets/rooms/brinstar/below_spazer.room` |
| `backdrops/red_brinstar_kraid/brinstar_vertical_tower.png` | `assets/rooms/brinstar/hellway.room` |
| `backdrops/red_brinstar_kraid/brinstar_wide_vertical_tower_brick.png` | `assets/rooms/brinstar/red_tower.room` |
| `backdrops/red_brinstar_kraid/level_caterpillar.png` | `assets/rooms/brinstar/caterpillar.room` |
| `backdrops/red_brinstar_kraid/level_kraid_eye_door.png` | `assets/rooms/brinstar/kraid_eye_door.room` |
| `backdrops/red_brinstar_kraid/level_red_brinstar_firefleas.png` | `assets/rooms/brinstar/red_brinstar_firefleas.room` |
| `backdrops/red_brinstar_kraid/level_varia_suit.png` | `assets/rooms/brinstar/varia_suit.room` |
| `backdrops/red_brinstar_kraid/level_warehouse_energy_tank.png` | `assets/rooms/brinstar/warehouse_energy_tank.room` |
| `backdrops/red_brinstar_kraid/level_warehouse_kihunter.png` | `assets/rooms/brinstar/warehouse_kihunter.room` |
| `backdrops/red_brinstar_kraid/level_warehouse_zeela.png` | `assets/rooms/brinstar/warehouse_zeela.room` |
| `backdrops/sandless_maridia/level_crab_hole.png` | `assets/rooms/maridia/crab_hole.room` |
| `backdrops/sandless_maridia/level_crab_shaft.png` | `assets/rooms/maridia/crab_shaft.room` |
| `backdrops/sandless_maridia/level_east_tunnel.png` | `assets/rooms/maridia/east_tunnel.room` |
| `backdrops/sandless_maridia/level_fish_tank.png` | `assets/rooms/maridia/fish_tank.room` |
| `backdrops/sandless_maridia/level_glass_tunnel.png` | `assets/rooms/maridia/glass_tunnel.room` |
| `backdrops/sandless_maridia/level_kassiuz.png` | `assets/rooms/maridia/kassiuz.room` |
| `backdrops/sandless_maridia/level_main_street.png` | `assets/rooms/maridia/main_street.room` |
| `backdrops/sandless_maridia/level_mama_turtle.png` | `assets/rooms/maridia/mama_turtle.room` |
| `backdrops/sandless_maridia/level_maridia_elevator.png` | `assets/rooms/maridia/maridia_elevator.room` |
| `backdrops/sandless_maridia/level_mt_everest.png` | `assets/rooms/maridia/mt_everest.room` |
| `backdrops/sandless_maridia/level_northwest_maridia_bug.png` | `assets/rooms/maridia/northwest_maridia_bug.room` |
| `backdrops/sandless_maridia/level_plasma.png` | `assets/rooms/maridia/plasma.room` |
| `backdrops/sandless_maridia/level_plasma_spark.png` | `assets/rooms/maridia/plasma_spark.room`, `assets/rooms/maridia/toilet.room` |
| `backdrops/sandless_maridia/level_plasma_tutorial.png` | `assets/rooms/maridia/plasma_tutorial.room` |
| `backdrops/sandless_maridia/level_pseudo_plasma_spark.png` | `assets/rooms/maridia/pseudo_plasma_spark.room`, `assets/rooms/maridia/toilet.room` |
| `backdrops/sandless_maridia/level_red_fish.png` | `assets/rooms/maridia/red_fish.room` |
| `backdrops/sandless_maridia/level_thread_the_needle.png` | `assets/rooms/maridia/thread_the_needle.room` |
| `backdrops/sandless_maridia/level_watering_hole.png` | `assets/rooms/maridia/watering_hole.room` |
| `backdrops/sandless_maridia/level_west_sand_hall_tunnel.png` | `assets/rooms/maridia/west_sand_hall_tunnel.room` |
| `backdrops/sandless_maridia/level_west_tunnel.png` | `assets/rooms/maridia/west_tunnel.room` |
| `backdrops/sandless_maridia/maridia_brown_wall.png` | `assets/rooms/maridia/crab_tunnel.room` |
| `backdrops/sandy_maridia/level_aqueduct.png` | `assets/rooms/maridia/aqueduct.room`, `assets/rooms/maridia/toilet.room` |
| `backdrops/sandy_maridia/level_below_botwoon_energy_tank.png` | `assets/rooms/maridia/below_botwoon_energy_tank.room` |
| `backdrops/sandy_maridia/level_botwoon.png` | `assets/rooms/maridia/botwoon.room` |
| `backdrops/sandy_maridia/level_botwoon_energy_tank.png` | `assets/rooms/maridia/botwoon_energy_tank.room` |
| `backdrops/sandy_maridia/level_botwoon_hallway.png` | `assets/rooms/maridia/botwoon_hallway.room`, `assets/rooms/maridia/toilet.room` |
| `backdrops/sandy_maridia/level_botwoon_quicksand.png` | `assets/rooms/maridia/botwoon_quicksand.room` |
| `backdrops/sandy_maridia/level_bug_sand_hole.png` | `assets/rooms/maridia/bug_sand_hole.room` |
| `backdrops/sandy_maridia/level_butterfly.png` | `assets/rooms/maridia/butterfly.room` |
| `backdrops/sandy_maridia/level_colosseum.png` | `assets/rooms/maridia/colosseum.room` |
| `backdrops/sandy_maridia/level_east_cactus_alley.png` | `assets/rooms/maridia/east_cactus_alley.room` |
| `backdrops/sandy_maridia/level_east_pants.png` | `assets/rooms/maridia/east_pants.room` |
| `backdrops/sandy_maridia/level_east_sand_hole.png` | `assets/rooms/maridia/east_sand_hole.room`, `assets/rooms/maridia/toilet.room` |
| `backdrops/sandy_maridia/level_halfie_climb.png` | `assets/rooms/maridia/halfie_climb.room` |
| `backdrops/sandy_maridia/level_oasis.png` | `assets/rooms/maridia/oasis.room` |
| `backdrops/sandy_maridia/level_pants.png` | `assets/rooms/maridia/pants.room` |
| `backdrops/sandy_maridia/level_plasma_beach_quicksand.png` | `assets/rooms/maridia/plasma_beach_quicksand.room` |
| `backdrops/sandy_maridia/level_shaktool.png` | `assets/rooms/maridia/shaktool.room` |
| `backdrops/sandy_maridia/level_space_jump.png` | `assets/rooms/maridia/space_jump.room` |
| `backdrops/sandy_maridia/level_springball.png` | `assets/rooms/maridia/springball.room` |
| `backdrops/sandy_maridia/level_the_precious.png` | `assets/rooms/maridia/the_precious.room` |
| `backdrops/sandy_maridia/level_toilet.png` | `assets/rooms/maridia/toilet.room` |
| `backdrops/sandy_maridia/level_west_cactus_alley.png` | `assets/rooms/maridia/west_cactus_alley.room` |
| `backdrops/sandy_maridia/level_west_sand_hole.png` | `assets/rooms/maridia/toilet.room`, `assets/rooms/maridia/west_sand_hole.room` |
| `backdrops/sandy_maridia/maridia_falling_sand.png` | `assets/rooms/maridia/east_aqueduct_quicksand.room`, `assets/rooms/maridia/toilet.room`, `assets/rooms/maridia/west_aqueduct_quicksand.room` |
| `backdrops/sandy_maridia/maridia_green_wall.png` | `assets/rooms/maridia/east_sand_hall.room`, `assets/rooms/maridia/west_sand_hall.room` |
| `backdrops/save_station/station_columns.png` | `assets/rooms/brinstar/big_pink_save_room.room`, `assets/rooms/brinstar/etecoon_save.room`, `assets/rooms/brinstar/green_brinstar_save.room` and 15 more |
| `backdrops/scrolling_sky_bands.json` | `assets/rooms/crateria/east_ocean.room`, `assets/rooms/crateria/landing_site.room`, `assets/rooms/crateria/pre_bowling.room` and 2 more |
| `backdrops/statues_hall/statues_hallway_grey_tower_brick.png` | `assets/rooms/crateria/statues_hallway.room` |
| `backdrops/tourian/tourian_mechanical_room.png` | `assets/rooms/tourian/metroids2.room`, `assets/rooms/tourian/metroids4.room`, `assets/rooms/tourian/tourian_first.room` |
| `backdrops/tourian/tourian_mechanical_room_letterbox.png` | `assets/rooms/tourian/metroids1.room`, `assets/rooms/tourian/metroids3.room` |
| `backdrops/tourian/tourian_pipe_room.png` | `assets/rooms/tourian/tourian_escape3.room`, `assets/rooms/tourian/tourian_escape4.room` |
| `backdrops/tourian/tourian_pipe_room_letterbox.png` | `assets/rooms/tourian/tourian_escape1.room` |
| `backdrops/tourian/tourian_pipe_room_vertical_separation.png` | `assets/rooms/tourian/rinka_shaft.room`, `assets/rooms/tourian/tourian_escape2.room` |
| `backdrops/tourian/tourian_vertical_structures.png` | `assets/rooms/tourian/big_boy.room`, `assets/rooms/tourian/blue_hopper.room`, `assets/rooms/tourian/dust_torizo.room` and 2 more |
| `backdrops/unheated_norfair/level_hi_jump_energy_tank.png` | `assets/rooms/norfair/hi_jump_energy_tank.room` |
| `backdrops/unheated_norfair/level_lower_norfair_fireflea.png` | `assets/rooms/norfair/lower_norfair_fireflea.room` |
| `backdrops/unheated_norfair/level_post_crocomire_jump.png` | `assets/rooms/norfair/post_crocomire_jump.room` |
| `backdrops/unheated_norfair/norfair_cavern_stalactites.png` | `assets/rooms/norfair/grapple_tutorial1.room`, `assets/rooms/norfair/post_crocomire_missile.room` |
| `backdrops/unheated_norfair/norfair_cavern_vertical.png` | `assets/rooms/norfair/business_center.room`, `assets/rooms/norfair/grapple_beam.room`, `assets/rooms/norfair/grapple_tutorial2.room` and 1 more |
| `backdrops/unheated_norfair/norfair_small_pattern_brown_purple.png` | `assets/rooms/norfair/grapple_tutorial3.room`, `assets/rooms/norfair/ice_beam.room`, `assets/rooms/norfair/ice_beam_gate.room` |
| `backdrops/unheated_norfair/norfair_small_pattern_brown_purple_bright.png` | `assets/rooms/norfair/frog_speedway.room`, `assets/rooms/norfair/hi_jump_boots.room` |
| `backdrops/upper_crateria/crateria_horizontal_pattern_rocks.png` | `assets/rooms/crateria/bowling_alley_path.room`, `assets/rooms/crateria/gauntlet_energy_tank.room`, `assets/rooms/crateria/gauntlet_entrance.room` |
| `backdrops/upper_crateria/crateria_rocks.png` | `assets/rooms/crateria/crab_maze.room`, `assets/rooms/crateria/crateria_kihunter.room`, `assets/rooms/crateria/crateria_power_bombs.room` and 2 more |
| `backdrops/upper_crateria/crateria_vertical_pattern_rocks.png` | `assets/rooms/crateria/forgotten_highway_elbow.room`, `assets/rooms/crateria/forgotten_highway_kagos.room` |
| `backdrops/upper_crateria/level_crateria_tube.png` | `assets/rooms/crateria/crateria_tube.room` |
| `backdrops/upper_crateria/scrolling_sky_landing_site.png` | `assets/rooms/crateria/landing_site.room` |
| `backdrops/upper_crateria/scrolling_sky_ocean.png` | `assets/rooms/crateria/east_ocean.room`, `assets/rooms/crateria/pre_bowling.room`, `assets/rooms/crateria/west_ocean.room` |
| `backdrops/upper_crateria/scrolling_sky_ocean_crateria_lake.json` | `assets/rooms/crateria/east_ocean.room`, `assets/rooms/crateria/west_ocean.room` |
| `backdrops/white_ceres/ceres_capsule_hall.png` | `assets/rooms/ceres/ceres_ridley_hallway.room`, `assets/rooms/ceres/falling_tile.room`, `assets/rooms/ceres/magnet_stairs.room` |
| `backdrops/white_ceres/level_dead_scientist.png` | `assets/rooms/ceres/dead_scientist.room` |
| `backdrops/white_ceres_elevator/ceres_elevator_dark.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/white_ceres_elevator/ceres_elevator_lamp.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/white_ceres_elevator/ceres_elevator_light.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/white_ceres_elevator/ceres_elevator_shaft.png` | `assets/rooms/ceres/ceres_elevator.room` |
| `backdrops/white_ceres_ridley/level_ceres_ridley.png` | `assets/rooms/ceres/ceres_ridley.room` |
| `backdrops/wrecked_ship_map_power_off/station_columns.png` | `assets/rooms/wrecked_ship/wrecked_ship_map.room`, `assets/rooms/wrecked_ship/wrecked_ship_save.room` |
| `backdrops/wrecked_ship_power_off/level_bowling_alley.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `backdrops/wrecked_ship_power_off/level_wrecked_ship_energy_tank.png` | `assets/rooms/wrecked_ship/wrecked_ship_energy_tank.room` |
| `backdrops/wrecked_ship_power_off/wrecked_ship_columns_tubes.png` | `assets/rooms/wrecked_ship/basement.room`, `assets/rooms/wrecked_ship/spiky_death.room` |
| `backdrops/wrecked_ship_power_off/wrecked_ship_entrance_hall.png` | `assets/rooms/wrecked_ship/wrecked_ship_entrance.room` |
| `backdrops/wrecked_ship_power_off/wrecked_ship_experiment_room.png` | `assets/rooms/wrecked_ship/attic.room` |
| `backdrops/wrecked_ship_power_off/wrecked_ship_panels_vents.png` | `assets/rooms/wrecked_ship/gravity_suit.room`, `assets/rooms/wrecked_ship/sponge_bath.room`, `assets/rooms/wrecked_ship/wrecked_ship_west_super.room` |
| `backdrops/wrecked_ship_power_off/wrecked_ship_panels_vents_horizontal.png` | `assets/rooms/wrecked_ship/electric_death.room`, `assets/rooms/wrecked_ship/wrecked_ship_east_super.room`, `assets/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `backdrops/wrecked_ship_power_off/wrecked_ship_panels_vents_vertical.png` | `assets/rooms/wrecked_ship/assembly_line.room` |
| `backdrops/wrecked_ship_power_on/level_bowling_alley.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `backdrops/wrecked_ship_power_on/level_wrecked_ship_energy_tank.png` | `assets/rooms/wrecked_ship/wrecked_ship_energy_tank.room` |
| `backdrops/wrecked_ship_power_on/wrecked_ship_columns_tubes.png` | `assets/rooms/wrecked_ship/basement.room`, `assets/rooms/wrecked_ship/spiky_death.room` |
| `backdrops/wrecked_ship_power_on/wrecked_ship_entrance_hall.png` | `assets/rooms/wrecked_ship/wrecked_ship_entrance.room` |
| `backdrops/wrecked_ship_power_on/wrecked_ship_experiment_room.png` | `assets/rooms/wrecked_ship/attic.room` |
| `backdrops/wrecked_ship_power_on/wrecked_ship_experiment_room_wrecked_ship_screen.json` | `assets/rooms/wrecked_ship/attic.room` |
| `backdrops/wrecked_ship_power_on/wrecked_ship_panels_vents.png` | `assets/rooms/wrecked_ship/gravity_suit.room`, `assets/rooms/wrecked_ship/sponge_bath.room`, `assets/rooms/wrecked_ship/wrecked_ship_east_super.room` and 1 more |
| `backdrops/wrecked_ship_power_on/wrecked_ship_panels_vents_horizontal.png` | `assets/rooms/wrecked_ship/electric_death.room`, `assets/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `backdrops/wrecked_ship_power_on/wrecked_ship_panels_vents_vertical.png` | `assets/rooms/wrecked_ship/assembly_line.room` |
| `backdrops/yellow_refill/station_columns.png` | `assets/rooms/brinstar/green_brinstar_missile_refill.room`, `assets/rooms/brinstar/kraid_refill.room`, `assets/rooms/tourian/tourian_recharge.room` |
| `bosses/bomb_torizo/torizo_facing_left_left_foot_forward_far_arm_down_bomb_torizo_loaded.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/botwoon_below_eighth/botwoon_head_closed_up.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/crocomire/crocomire_body_arm_upright_mouth_open.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/draygon/draygon_body_facing_left_jaw_shut.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/draygon/draygon_eye_facing_left_open.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/golden_torizo/torizo_facing_left_left_foot_forward_far_arm_down_golden_torizo_chest_closed.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/kraid/body/body.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/kraid/body/head_mouth_closed.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/mother_brain/body/mother_brain_body_standing.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/mother_brain/head/mother_brain_head_eye_open.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/mother_brain_baby.json` | `game/bosses/mother_brain/mother_brain.tscn` |
| `bosses/mother_brain_turret/pointing_1/projectile_mother_brain_turret_facing_down_left.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/phantoon/phantoon_body.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/phantoon/phantoon_eyeball_centered.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/phantoon/phantoon_mouth_narrow.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/ridley/ridley_body_left.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/ridley/ridley_tail_base_link.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/ridley/ridley_tail_middle_link.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/ridley/ridley_tail_outer_link.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/ridley/ridley_tail_tip_pointing_toward0.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/ridley/ridley_wing_facing_left_raised.png` | `game/world/samus/scanned_creatures.json` |
| `bosses/spore_spawn/spore_spawn_husk.png` | `game/world/samus/scanned_creatures.json` |
| `cinematics/ceres_destruction.json` | `game/cinematics/CeresDestruction.cs`, `game/data/DataForms.cs` |
| `cinematics/ceres_destruction_staging.json` | `game/cinematics/CeresDestruction.cs`, `game/data/DataForms.cs` |
| `cinematics/ending.json` | `game/cinematics/Ending.cs`, `game/data/DataForms.cs` |
| `cinematics/ending_staging.json` | `game/cinematics/Ending.cs`, `game/data/DataForms.cs` |
| `cinematics/intro.json` | `game/cinematics/Intro.cs`, `game/data/DataForms.cs`, `game/menus/TitleMode.Lit.cs` |
| `cinematics/intro_mother_brain_room_lights.json` | `game/data/DataForms.cs` |
| `cinematics/intro_staging.json` | `game/cinematics/Intro.cs`, `game/data/DataForms.cs` |
| `colours/{graphics}/beacon_flashing.json` | `assets/rooms/brinstar/caterpillar.room`, `assets/rooms/brinstar/red_tower.room`, `assets/rooms/brinstar/warehouse_energy_tank.room` and 3 more |
| `colours/{graphics}/brinstar_blue_background_spores.json` | `assets/rooms/brinstar/etecoon_energy_tank.room`, `assets/rooms/brinstar/etecoon_super.room`, `assets/rooms/brinstar/green_brinstar_main_shaft.room` and 3 more |
| `colours/{graphics}/brinstar_red_background_glow.json` | `assets/rooms/brinstar/caterpillar.room`, `assets/rooms/brinstar/hellway.room`, `assets/rooms/brinstar/red_tower.room` |
| `colours/{graphics}/crateria_escape_yellow_lightning.json` | `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/landing_site.room` |
| `colours/{graphics}/crateria_lightning.json` | `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/landing_site.room` |
| `colours/{graphics}/maridia_background_waterfalls.json` | `assets/rooms/maridia/colosseum.room`, `assets/rooms/maridia/east_cactus_alley.room`, `assets/rooms/maridia/halfie_climb.room` |
| `colours/{graphics}/maridia_sand_falls.json` | `assets/rooms/maridia/aqueduct_save.room`, `assets/rooms/maridia/botwoon.room`, `assets/rooms/maridia/botwoon_quicksand.room` and 3 more |
| `colours/{graphics}/maridia_sand_pits.json` | `assets/rooms/maridia/aqueduct.room`, `assets/rooms/maridia/below_botwoon_energy_tank.room`, `assets/rooms/maridia/botwoon_energy_tank.room` and 11 more |
| `colours/{graphics}/norfair_dark_foreground_heat_glow.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/norfair_foreground_and_heat_phase.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/norfair_green_foreground_heat_glow.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/norfair_purple_foreground_heat_glow.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/old_tourian_background_panels_flash_yellow.json` | `assets/rooms/crateria/climb.room` |
| `colours/{graphics}/old_tourian_background_railings_flash_yellow.json` | `assets/rooms/crateria/climb.room` |
| `colours/{graphics}/old_tourian_red_flashing.json` | `assets/rooms/crateria/climb.room` |
| `colours/{graphics}/parlor_escape_sky_flicker.json` | `assets/rooms/crateria/parlor.room` |
| `colours/{graphics}/spore_spawn_blue_background_spores.json` | `assets/rooms/brinstar/spore_spawn.room` |
| `colours/{graphics}/tourian_background_red_flashing.json` | `assets/rooms/tourian/mother_brain.room`, `assets/rooms/tourian/tourian_escape1.room`, `assets/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/tourian_general_level_red_flashing.json` | `assets/rooms/tourian/mother_brain.room`, `assets/rooms/tourian/tourian_escape1.room`, `assets/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/tourian_glowing_arkanoid_blocks_and_red_orbs.json` | `assets/rooms/tourian/big_boy.room`, `assets/rooms/tourian/blue_hopper.room`, `assets/rooms/tourian/dust_torizo.room` and 9 more |
| `colours/{graphics}/tourian_red_flashing_arkanoid_blocks_and_red_orbs.json` | `assets/rooms/tourian/mother_brain.room`, `assets/rooms/tourian/tourian_escape1.room`, `assets/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/upper_crateria_red_flashing.json` | `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/landing_site.room`, `assets/rooms/crateria/parlor.room` |
| `colours/{graphics}/wrecked_ship_green_lights.json` | `assets/rooms/wrecked_ship/assembly_line.room`, `assets/rooms/wrecked_ship/attic.room`, `assets/rooms/wrecked_ship/basement.room` and 10 more |
| `effects/backdrop_wave_heat.json` | `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/crateria_power_bombs.room`, `assets/rooms/crateria/gauntlet_energy_tank.room` and 3 more |
| `effects/backdrop_wave_water.json` | `game/rooms/laying/RoomLiquid.cs` |
| `effects/big_dust_cloud.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/flyway.room` and 6 more |
| `effects/ceres_debris_dark.json` | `assets/rooms/ceres/falling_tile.room` |
| `effects/ceres_debris_light.json` | `assets/rooms/ceres/falling_tile.room` |
| `effects/ceres_haze.json` | `assets/rooms/ceres/ceres_elevator.room`, `assets/rooms/ceres/ceres_ridley.room`, `assets/rooms/ceres/ceres_ridley_hallway.room` and 3 more |
| `effects/ceres_haze_escape.json` | `assets/rooms/ceres/ceres_elevator.room`, `assets/rooms/ceres/ceres_ridley.room`, `assets/rooms/ceres/ceres_ridley_hallway.room` and 3 more |
| `effects/fog.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/pit.room` and 18 more |
| `effects/in_depth.json` | `game/data/DataForms.cs`, `game/effects/ShotsInDepth.cs` |
| `effects/rain.json` | `assets/rooms/crateria/landing_site.room`, `game/data/DataForms.cs` |
| `effects/short_big_dust_cloud.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/flyway.room` and 6 more |
| `effects/small_explosion.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/flyway.room` and 6 more |
| `effects/smoke.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/flyway.room` and 6 more |
| `effects/smoke_puff.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/flyway.room` and 6 more |
| `effects/spores.json` | `assets/rooms/brinstar/big_pink.room`, `assets/rooms/brinstar/dachora.room`, `assets/rooms/brinstar/spore_spawn_farming.room` and 2 more |
| `enemies/alcoon_crateria_power_bombs/alcoon_walking_left_near_leg_stepping.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/atomic_attic_default/atomic_facing_up_right_turned0.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/baby_metroid_0/baby_metroid_nuclei_dark.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/baby_turtle/turtle_baby_crawling_left_legs_tucked.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/beetom/beetom_crawling_left_legs_tucked.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/boyon/boyon_resting_round.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/bull/bull_tentacles_upright.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/cacatac_crocomire_speedway/cacatac_upright_splayed.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/choot/choot_lying_flat.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/covern/wrecked_ship_ghost_wisps_at_rest.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/dessgeega/dessgeega_legs_bent.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/dragon_crocomire_escape/dragon_body_facing_left.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/dragon_crocomire_escape/dragon_wing_facing_left_raised.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/evir/evir_arms_facing_left_folded.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/evir/evir_body_facing_left_legs_hanging.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/evir_spit.json` | `game/enemies/evir/evir.tscn` |
| `enemies/eye_door_eye/heated_norfair/eye_open.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/fake_kraid/fake_kraid_stepping_facing_left_feet_together.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/fireflea/fireflea_glow_brightest_wings_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/fune/fune_facing_left_mouth_closed.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/gamet/gamet_facing_left_wings_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/geega/geega_level_facing_left_wings_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/geruta/norfair_rio_wings_spread.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/grapple_ripper/grapple_ripper_flying_left_flame_medium.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/holtz/lower_norfair_rio_wings_raised.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/jet_ripper/grapple_ripper_flying_left_flame_medium.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/kago/kago_hive_at_rest.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/kamer/platform_light_dark.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/ki_hunter_green/ki_hunter_hovering_facing_left.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/ki_hunter_green/ki_hunter_wings_facing_left_raised.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/magdollite/magdollite_head_facing_left_high.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/mama_turtle/turtle_mama_out_of_shell_facing_left.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/maridia_fly/fly_wings_raised_out.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/mella/fly_wings_raised_out.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/mellow/fly_wings_raised_out.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/metaree/metaree_facing_viewer.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/metroid/metroid_nuclei_bright.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/metroid/shell/effect_actor_effect_actor_metroid_shell_rounded.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/mochtroid/mochtroid_floating_wide.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/multiviola/multiviola_plain.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/namihe/namihe_facing_left_mouth_closed.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/ninja_pirate_gold/ninja_pirate_looking_at_viewer_facing_left.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/oum/oum_facing_left_turned0.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/owtch/owtch_crawling_feet_at_rest.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/powamp/powamp_balloon_inflated.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/powamp/powamp_body_tail_down.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/puyo_crab_maze/puyo_grounded_tall.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/rinka/rinka_white_hot.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/rio/rio_wings_up_legs_tucked.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/ripper/ripper_flying_left_eye_lit.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/sbug_climb_default/sbug_facing_up_wings_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/sciser_crab_maze/sciser_upside_up_legs_tucked.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/shaktool/shaktool_arm.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/shaktool/shaktool_head_down.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/shaktool/shaktool_saw_hand_primary_piece_turned0.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/sidehopper/sidehopper_legs_bent.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/sidehopper_tourian/large_sidehopper_legs_bent.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/skree/skree_facing_viewer.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/skultera_red_fish/skultera_swimming_left_tail_straight.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/sova/spiny_crawler_upside_up_spines_turned0.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/squeept/norfair_lava_jumper_claws_curled_down.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/tripper/tripper_hovering_facing_left_jet_short.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/viola/viola_plain.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/walking_pirate_grey/walking_pirate_standing_facing_left.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/waver_bubble_mountain/waver_level_facing_left.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/work_robot/work_robot_walking_left_near_foot_easing_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/yapping_maw/yapping_maw_facing_up_jaws_wide.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/yard/yard_crawling_upside_right_facing_up_legs_tucked.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zeb/zeb_facing_left_wings_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zebbo/zebbo_rising_facing_left_wings_up.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zebetite/zebetite_tall_intact.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zeela/spiny_crawler_upside_up_spines_turned0.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zero/zero_upside_up_contracted.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zoa/zoa_darting_facing_left_tail_tucked.png` | `game/world/samus/scanned_creatures.json` |
| `enemies/zoomer/spiny_crawler_upside_up_spines_turned0.png` | `game/world/samus/scanned_creatures.json` |
| `hud/floating/auto_empty.png` | `game/world/hud/styles.json` |
| `hud/floating/auto_filled.png` | `game/world/hud/styles.json` |
| `hud/floating/energy_tank_empty.png` | `game/world/hud/styles.json` |
| `hud/floating/energy_tank_full.png` | `game/world/hud/styles.json` |
| `hud/floating/grapple_icon_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/grapple_icon_selected.png` | `game/world/hud/styles.json` |
| `hud/floating/map_border.png` | `game/world/hud/styles.json` |
| `hud/floating/max_ammo_missile_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/max_ammo_missile_selected.png` | `game/world/hud/styles.json` |
| `hud/floating/max_ammo_power_bomb_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/max_ammo_power_bomb_selected.png` | `game/world/hud/styles.json` |
| `hud/floating/max_ammo_super_missile_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/max_ammo_super_missile_selected.png` | `game/world/hud/styles.json` |
| `hud/floating/scanner_icon_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/scanner_icon_selected.png` | `game/world/hud/styles.json` |
| `hud/floating/x_ray_icon_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/x_ray_icon_selected.png` | `game/world/hud/styles.json` |
| `hud/hud_scanner_icon_deselected.png` | `game/world/hud/hud.json` |
| `hud/hud_scanner_icon_selected.png` | `game/world/hud/hud.json`, `game/world/messages/box.json` |
| `hud/readout.json` | `game/data/DataForms.cs`, `game/hud/ReadoutLook.cs` |
| `hud/readout/auto.json` | `game/world/hud/readout.json` |
| `hud/readout/auto_dark.json` | `game/world/hud/readout.json` |
| `hud/readout/beam_ice.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_ice_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_plasma.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_plasma_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_power.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_power_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_spazer.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_spazer_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_wave.png` | `game/world/hud/readout.json` |
| `hud/readout/beam_wave_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/figures.json` | `game/world/hud/readout.json` |
| `hud/readout/figures_dark.json` | `game/world/hud/readout.json` |
| `hud/readout/grapple_beam.png` | `game/world/hud/readout.json` |
| `hud/readout/grapple_beam_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/missiles.png` | `game/world/hud/readout.json` |
| `hud/readout/missiles_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/power_bombs.png` | `game/world/hud/readout.json` |
| `hud/readout/power_bombs_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/scanner.png` | `game/world/hud/readout.json` |
| `hud/readout/scanner_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/super_missiles.png` | `game/world/hud/readout.json` |
| `hud/readout/super_missiles_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/unlimited.png` | `game/world/hud/readout.json` |
| `hud/readout/xray_scope.png` | `game/world/hud/readout.json` |
| `hud/readout/xray_scope_lit.png` | `game/world/hud/readout.json` |
| `hud/strip_auto_dark.json` | `game/world/hud/styles.json` |
| `hud/strip_auto_empty.json` | `game/hud/StripWords.cs` |
| `hud/strip_auto_full.json` | `game/hud/StripWords.cs` |
| `hud/strip_energy.json` | `game/hud/StripWords.cs` |
| `hud/strip_energy_dark.json` | `game/world/hud/styles.json` |
| `hud/strip_figures.json` | `game/hud/StripWords.cs` |
| `hud/strip_figures_dark.json` | `game/world/hud/styles.json` |
| `hud/strip_most_figures.json` | `game/hud/StripWords.cs` |
| `hud/strip_most_figures_dark.json` | `game/world/hud/styles.json` |
| `hud/strip_most_figures_selected.json` | `game/hud/StripWords.cs` |
| `hud/styles.json` | `game/data/DataForms.cs`, `game/hud/Hud.cs` |
| `hud/visor_marks.json` | `game/world/hud/visor_messages.json` |
| `hud/visor_messages.json` | `game/data/DataForms.cs`, `game/hud/VisorBand.cs` |
| `items/hi_jump_boots_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/morph_ball_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/scanner/scanner_alternate.png` | `game/world/items/scanner_looks.json` |
| `items/scanner/scanner_primary.png` | `game/world/items/scanner_looks.json` |
| `items/scanner_looks.json` | `game/world/items/scanner.json` |
| `items/upper_crateria/bombs_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/charge_beam_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/energy_tank_bright.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/grapple_beam_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/gravity_suit_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/ice_beam_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/missile_tank_bright.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/plasma_beam_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/power_bomb_tank_bright.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/reserve_tank_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/screw_attack_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/space_jump_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/spazer_beam_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/speed_booster_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/spring_ball_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/super_missile_tank_bright.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/varia_suit_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/wave_beam_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/upper_crateria/xray_scope_primary.png` | `game/world/samus/scanned_creatures.json` |
| `items/{message}.json` | `game/messages/ItemMessages.cs` |
| `lettering/cut_4.json` | `game/world/hud/styles.json` |
| `lettering/cut_7.json` | `game/world/hud/visor_messages.json` |
| `liquids/acid.json` | `assets/rooms/crateria/bomb_torizo.room`, `assets/rooms/crateria/climb.room`, `assets/rooms/crateria/gauntlet_energy_tank.room` and 24 more |
| `liquids/acid_lava.json` | `assets/rooms/norfair/crocomire.room`, `assets/rooms/tourian/metroids1.room`, `assets/rooms/tourian/metroids3.room` and 2 more |
| `liquids/acid_water.json` | `assets/rooms/crateria/crateria_power_bombs.room`, `assets/rooms/crateria/crateria_super.room` |
| `liquids/lava.json` | `assets/rooms/crateria/climb.room`, `assets/rooms/norfair/acid_snakes_tunnel.room`, `assets/rooms/norfair/bat_cave.room` and 37 more |
| `liquids/water.json` | `assets/rooms/brinstar/below_spazer.room`, `assets/rooms/brinstar/blue_brinstar_boulders.room`, `assets/rooms/brinstar/skree_boost.room` and 13 more |
| `liquids/water_green.json` | `assets/rooms/maridia/east_pants.room`, `assets/rooms/maridia/east_sand_hall.room`, `assets/rooms/maridia/oasis.room` and 5 more |
| `liquids/water_indigo.json` | `assets/rooms/maridia/aqueduct_save.room`, `assets/rooms/maridia/bug_sand_hole.room`, `assets/rooms/maridia/butterfly.room` and 7 more |
| `liquids/water_purple.json` | `assets/rooms/maridia/aqueduct.room`, `assets/rooms/maridia/below_botwoon_energy_tank.room`, `assets/rooms/maridia/botwoon.room` and 11 more |
| `liquids/water_teal.json` | `assets/rooms/maridia/crab_hole.room`, `assets/rooms/maridia/crab_shaft.room`, `assets/rooms/maridia/crab_tunnel.room` and 9 more |
| `menus/demos/second_set_3.json` | `game/menus/LiveScenes.cs` |
| `menus/file_select.json` | `game/data/DataForms.cs`, `game/menus/FileSelectMode.cs`, `game/menus/ImportSaveMode.cs` and 1 more |
| `menus/game_over.json` | `game/data/DataForms.cs`, `game/menus/GameOverMode.cs` |
| `menus/lettering.json` | `game/data/DataForms.cs`, `game/menus/OptionsMenuLook.cs` |
| `menus/lettering/small_0.json` | `game/world/hud/styles.json` |
| `menus/live/auto_run.json` | `game/menus/LiveScenes.cs` |
| `menus/live/banners.json` | `game/menus/LiveScenes.cs` |
| `menus/live/charge_saw.json` | `game/menus/LiveScenes.cs` |
| `menus/live/flashing.json` | `game/menus/LiveScenes.cs` |
| `menus/live/hud.json` | `game/menus/LiveScenes.cs` |
| `menus/live/infinite_space_jump.json` | `game/menus/LiveScenes.cs` |
| `menus/live/moonwalk.json` | `game/menus/LiveScenes.cs` |
| `menus/live/respin.json` | `game/menus/LiveScenes.cs` |
| `menus/live/soft_flashes.json` | `game/menus/LiveScenes.cs` |
| `menus/live/speedkeep.json` | `game/menus/LiveScenes.cs` |
| `menus/live/turn_aiming_down.json` | `game/menus/LiveScenes.cs` |
| `menus/modern.json` | `game/data/DataForms.cs`, `game/menus/ModernPage.cs` |
| `menus/new_game.json` | `game/data/DataForms.cs`, `game/loading/GameLoad.cs` |
| `menus/options.json` | `game/data/DataForms.cs`, `game/menus/OptionsMenuLook.cs`, `game/menus/OptionsMode.cs` |
| `menus/rebirth.png` | `game/menus/RebirthLettering.cs` |
| `menus/rows.json` | `game/data/DataForms.cs`, `game/menus/OptionsPieces.cs` |
| `menus/save_map.json` | `game/data/DataForms.cs`, `game/menus/SaveMapFile.cs` |
| `menus/title.json` | `game/data/DataForms.cs`, `game/menus/TitleMode.cs` |
| `menus/title/copyright.json` | `game/data/DataForms.cs`, `game/menus/TitleCopyright.cs` |
| `menus/title_close_ups.json` | `game/data/DataForms.cs`, `game/menus/TitleCloseUps.cs` |
| `menus/title_entrance.json` | `game/data/DataForms.cs`, `game/menus/TitleEntrance.cs` |
| `menus/title_rest.json` | `game/data/DataForms.cs`, `game/menus/TitleRestLook.cs` |
| `messages/box.json` | `game/data/DataForms.cs` |
| `messages/conversation.json` | `game/data/DataForms.cs` |
| `messages/lettering/key_a.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_b.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_circle.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_cross.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_down.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_l.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_left.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_r.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_right.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_select.png` | `game/menus/CornerButtons.cs`, `game/world/hud/visor_messages.json` |
| `messages/lettering/key_select_low.png` | `game/menus/CornerButtons.cs` |
| `messages/lettering/key_square.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_triangle.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_up.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_x.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_xbox_a.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_xbox_b.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_xbox_x.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_xbox_y.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_y.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/text_font.json` | `game/world/hud/styles.json` |
| `objects/ceres_arrival_pad.json` | `assets/rooms/ceres/ceres_elevator.room` |
| `objects/ceres_arrival_platform.json` | `assets/rooms/ceres/ceres_elevator.room` |
| `objects/ceres_doors_escaping.json` | `assets/rooms/ceres/ceres_elevator.room`, `assets/rooms/ceres/ceres_ridley.room`, `assets/rooms/ceres/ceres_ridley_hallway.room` and 4 more |
| `objects/ceres_getaway_wings.json` | `assets/rooms/ceres/ceres_ridley.room`, `game/data/DataForms.cs` |
| `objects/dead_soldier/red_brinstar_kraid/dead_soldier.png` | `game/world/samus/scanned_creatures.json` |
| `objects/energy_station_arm.json` | `game/objects/station/energy_station.tscn` |
| `objects/energy_station_rest.json` | `game/objects/station/energy_station.tscn` |
| `objects/gunship/glow.json` | `game/data/DataForms.cs` |
| `objects/map_station_arm.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_done.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_rest.json` | `game/objects/station/map_station.tscn` |
| `objects/missile_station_arm.json` | `game/objects/station/missile_station.tscn` |
| `objects/missile_station_rest.json` | `game/objects/station/missile_station.tscn` |
| `objects/samus_eater.json` | `assets/rooms/brinstar/alpha_power_bomb.room`, `assets/rooms/brinstar/below_spazer.room`, `assets/rooms/brinstar/beta_power_bomb.room` and 52 more |
| `objects/save_station_electricity.json` | `game/objects/station/save_station.tscn` |
| `objects/save_station_rest.json` | `game/objects/station/save_station.tscn` |
| `objects/save_station_working.json` | `game/objects/station/save_station.tscn` |
| `pause/config_letters.json` | `game/pause/PauseScreen.Bar.cs`, `game/pause/PauseScreen.Settings.cs` |
| `pause/map_arrow_7.png` | `game/pause/PauseLog.cs` |
| `pause/map_indicator_large.png` | `game/samus/CreatureScan.cs` |
| `pause/objective_done.png` | `game/pause/PauseObjectives.cs` |
| `pause/options_box.png` | `game/world/hud/visor_messages.json` |
| `pause/options_button_plate.png` | `game/pause/PauseScreen.cs` |
| `pause/pause.json` | `game/data/DataForms.cs`, `game/pause/PauseFile.cs` |
| `pause/screen.json` | `game/data/DataForms.cs`, `game/pause/PauseScreen.cs` |
| `pause/settings_letters.json` | `game/pause/PauseScreen.Bar.cs`, `game/pause/PauseScreen.Settings.cs` |
| `rooms/brinstar_kraid_backdrop_dying.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_backdrop_dying_before_grown.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_backdrop_growing.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_backdrop_sunk.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_0_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_0_also_1.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_1.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_1_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_1_also_1.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_2.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_2_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_2_also_1.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_3.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_3_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_3_also_1.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_4.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_4_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_5.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_5_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_6.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_6_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_7.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_7_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_8.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_ceiling_rock_8_also_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_death_spikes.json` | `assets/rooms/brinstar/kraid.room`, `game/data/DataForms.cs` |
| `rooms/brinstar_kraid_sink_crumble_0.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_sink_crumble_1.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_sink_crumble_2.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_sink_crumble_3.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_sink_crumble_4.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_kraid_sink_crumble_5.json` | `assets/rooms/brinstar/kraid.room` |
| `rooms/brinstar_spore_spawn_ceiling_crumble.json` | `assets/rooms/brinstar/spore_spawn.room`, `game/data/DataForms.cs` |
| `rooms/brinstar_spore_spawn_hardening.json` | `assets/rooms/brinstar/spore_spawn.room`, `game/data/DataForms.cs` |
| `rooms/ceres_getaway.json` | `game/data/DataForms.cs`, `game/rooms/ceres/CeresGetaway.cs` |
| `rooms/door_passage.json` | `game/data/DataForms.cs`, `game/rooms/doors/DoorTransitionMode.cs` |
| `rooms/escape_shaft_wall_blast.json` | `assets/rooms/crateria/climb.room` |
| `rooms/maridia_botwoon_wall_crumble.json` | `assets/rooms/maridia/botwoon.room`, `game/data/DataForms.cs` |
| `rooms/norfair_ridley_arena.json` | `assets/rooms/norfair/ridley.room`, `game/data/DataForms.cs` |
| `rooms/scroll_layouts.json` | `game/compatibility/KeptScrollCells.cs`, `game/data/DataForms.cs` |
| `rooms/tourian_mother_brain_room_flash.json` | `assets/rooms/tourian/mother_brain.room`, `game/data/DataForms.cs` |
| `rooms/tourian_mother_brain_room_lights.json` | `assets/rooms/tourian/mother_brain.room`, `game/data/DataForms.cs` |
| `rooms/tourian_statue_hall.json` | `assets/rooms/crateria/statues.room`, `game/data/DataForms.cs` |
| `rooms/wrecked_ship_phantoon_door_closes.json` | `assets/rooms/wrecked_ship/phantoon.room`, `game/data/DataForms.cs` |
| `rooms/wrecked_ship_phantoon_door_opens.json` | `assets/rooms/wrecked_ship/phantoon.room`, `game/data/DataForms.cs` |
| `rooms/wrecked_ship_phantoon_power.json` | `assets/rooms/wrecked_ship/phantoon.room`, `game/data/DataForms.cs` |
| `samus/colours.json` | `game/data/DataForms.cs`, `game/samus/Samus.Colours.cs`, `game/sprites/SamusSpriteImport.cs` |
| `samus/death.json` | `game/data/DataForms.cs`, `game/samus/DeathMode.cs` |
| `samus/scanned_creatures.json` | `game/data/DataForms.cs`, `game/samus/CreatureScan.cs` |
| `samus/shots/plasma/pictures/plasma_startup_right_full.png` | `game/world/samus/scanned_creatures.json` |
| `sounds/enemy_low_warble.ogg` | `game/world/hud/styles.json` |
| `sounds/samus_hud_weapon_select.ogg` | `game/world/hud/styles.json` |
| `sounds/samus_map_return.ogg` | `game/world/hud/styles.json` |
| `sounds/samus_menu_cursor.ogg` | `game/world/hud/styles.json` |
| `sprites/spritesomething/layout.json` | `game/sprites/SpriteSheetLayout.cs` |
| `text/emergency.json` | `assets/rooms/ceres/ceres_ridley.room`, `game/data/DataForms.cs` |
| `tiles/blue_ceres/1.png` | `game/world/rooms/ceres/magnet_stairs_in_blue_ceres.json`, `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/102.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/174.png` | `game/world/rooms/ceres/magnet_stairs_in_blue_ceres.json` |
| `tiles/blue_ceres/175.png` | `game/world/rooms/ceres/magnet_stairs_in_blue_ceres.json` |
| `tiles/blue_ceres/2.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/24.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/25.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/262.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/263.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/264.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/265.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/33.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/352.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/353.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/354.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/384.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/385.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/386.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/387.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/417.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/418.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/419.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/420.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/43.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/450.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/452.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/484.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/516.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/56.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/57.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/70.png` | `game/world/rooms/ceres/scanner_room_in_blue_ceres.json` |
| `tiles/blue_ceres/73.png` | `game/world/rooms/ceres/magnet_stairs_in_blue_ceres.json` |
| `tiles/clear.png` | `assets/rooms/brinstar/alpha_power_bomb.room`, `assets/rooms/brinstar/beta_power_bomb.room`, `assets/rooms/brinstar/big_pink.room` and 102 more |
| `tiles/clear_glass.png` | `assets/rooms/maridia/glass_tunnel.room`, `assets/rooms/wrecked_ship/attic.room`, `assets/rooms/wrecked_ship/wrecked_ship_east_super.room` and 1 more |
| `tiles/red_brinstar_kraid/436.png` | `assets/rooms/brinstar/warehouse_entrance.room` |
| `tiles/shared/bowling_alley_chozo_bottom_left.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_bottom_middle.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_bottom_right.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_middle.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_middle_left.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_middle_right.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_top_middle.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_top_right.png` | `assets/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/white_ceres/1.png` | `game/world/rooms/ceres/magnet_stairs_in_white_ceres.json`, `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/102.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/174.png` | `game/world/rooms/ceres/magnet_stairs_in_white_ceres.json` |
| `tiles/white_ceres/175.png` | `game/world/rooms/ceres/magnet_stairs_in_white_ceres.json` |
| `tiles/white_ceres/2.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/24.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/25.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/262.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/263.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/264.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/265.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/33.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/352.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/353.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/354.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/384.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/385.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/386.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/387.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/417.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/418.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/419.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/420.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/43.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/450.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/452.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/484.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/516.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/56.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/57.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/70.png` | `game/world/rooms/ceres/scanner_room_in_white_ceres.json` |
| `tiles/white_ceres/73.png` | `game/world/rooms/ceres/magnet_stairs_in_white_ceres.json` |
| `tiles/{graphics}/1023.png` | `assets/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/{graphics}/colourings.json` | `engine/content/ContentLibrary.cs` |
| `tiles/{graphics}/door_lit.json` | `game/rooms/doors/LitThroughDoor.cs` |
