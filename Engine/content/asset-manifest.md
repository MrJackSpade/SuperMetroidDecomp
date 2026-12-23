# What the project asks of the assets

Written by `dotnet run --project Tests/Tools/GodotRooms -- asset-manifest`; do not edit it by hand. It lists every asset file the
project's scenes, rooms, definitions and scripts name. What lies inside each kind of file is in
[asset-formats.md](asset-formats.md).

## Data files given to things

Each is read by the type shown, which takes the listed values from it by name: every value its values
class in Shared/Core/Values reads, as its JSON reader names them.

| File | Read by | Values by name |
| --- | --- | --- |
| `bosses/bomb_torizo.json` | `Torizo` |  |
| `bosses/bomb_torizo_hand.json` | `BombTorizoHand` |  |
| `bosses/botwoon.json` | `Botwoon` |  |
| `bosses/botwoon_segment.json` | `BotwoonSegment` |  |
| `bosses/ceres_ridley.json` | `Ridley` |  |
| `bosses/crocomire.json` | `Crocomire` |  |
| `bosses/draygon.json` | `Draygon` |  |
| `bosses/draygon_cannon.json` | `DraygonCannon` |  |
| `bosses/draygon_cannon_shot.json` | `DraygonCannonShot` |  |
| `bosses/draygon_goop.json` | `DraygonGoop` |  |
| `bosses/golden_torizo.json` | `Torizo` |  |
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
| `bosses/ridley.json` | `Ridley` |  |
| `bosses/ridley_fireball.json` | `RidleyFireball` |  |
| `bosses/ridley_flame.json` | `RidleyFireball` |  |
| `bosses/ridley_flare.json` | `RidleyFireball` |  |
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
| `enemies/atomic.json` | `Atomic` | answers, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/baby_metroid.json` | `BabyMetroid` |  |
| `enemies/baby_turtle.json` | `BabyTurtle` |  |
| `enemies/bang.json` | `Bang` |  |
| `enemies/beetom.json` | `Beetom` |  |
| `enemies/boulder.json` | `Boulder` |  |
| `enemies/boyon.json` | `Boyon` | answers, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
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
| `enemies/multiviola.json` | `Multiviola` | answers, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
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
| `enemies/rinka_spawner.json` | `RinkaSpawner` | colliders, picture_offset, scene, timelines |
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
| `enemies/skultera.json` | `Skultera` | answers, colliders, contact_damage, death, drops, dud, frozen_colours, health, hurt_colours, hurt_flash_updates, hurt_sound, in_front_of_tiles, picture_offset, reactions, scene, shots, standing, status_sounds, stunned_while_hurt, timelines |
| `enemies/sova.json` | `Crawler` |  |
| `enemies/spark.json` | `Spark` |  |
| `enemies/squeept.json` | `Squeept` |  |
| `enemies/squeept_flame.json` | `SqueeptFlame` | colliders, picture_offset, scene, timelines |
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
| `items/bombs.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/charge_beam.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/energy_tank.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/grapple_beam.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/gravity_suit.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/hi_jump_boots.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/ice_beam.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/missile_tank.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/morph_ball.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/plasma_beam.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/power_bomb_tank.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/reserve_tank.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/screw_attack.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/space_jump.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/spazer_beam.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/speed_booster.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/spring_ball.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/super_missile_tank.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/varia_suit.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/wave_beam.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `items/xray_scope.json` | `PlacedItem` | colliders, picture_offset, scene, timelines |
| `objects/atomic_dome.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/atomic_housing_joint.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/atomic_housing_length.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/atomic_housing_ring.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/atomic_housing_tangled_wires.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/atomic_housing_wires.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/attic_chain.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/attic_insulator.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/broken_tank_remains.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/broken_tank_top.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/ceres_door_frame.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/ceres_door_frame_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/ceres_door_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_door_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_elevator_door.json` | `CeresElevatorDoor` |  |
| `objects/ceres_ridley_room_door.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/ceres_sign.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/ceres_sign_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/ceres_steam_down.json` | `SteamVent` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/ceres_steam_left.json` | `SteamVent` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/ceres_steam_right.json` | `SteamVent` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/ceres_steam_up.json` | `SteamVent` | colliders, hit_damage, hits_without_damage, picture_offset, scene, timelines |
| `objects/crate.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/crateria_tunnel_length.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/dachora.json` | `Dachora` |  |
| `objects/dead_soldier.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/demon_head_post.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/demon_head_post_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/door_cap_blue_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_blue_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_eye_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_eye_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_green_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_grey_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_red_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_down.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_left.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_right.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/door_cap_yellow_up.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/doorway_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/doorway_left.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/doorway_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/doorway_up.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/dragon_head.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/elevator.json` | `Elevator` | colliders, picture_offset, scene, timelines |
| `objects/elevator_frame.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/empty_atomic_dome.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/empty_atomic_dome_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/energy_station.json` | `ArmedStation` | colliders, picture_offset, refills, scene, timelines, works_when_full |
| `objects/escape_dachora.json` | `EscapeDachora` | colliders, picture_offset, scene, timelines |
| `objects/escape_etecoon.json` | `EscapeEtecoon` | colliders, picture_offset, scene, timelines |
| `objects/escape_gate.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/etecoon.json` | `Etecoon` |  |
| `objects/floor_vent.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/gate.json` | `Gate` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/gate_switch.json` | `GateSwitch` |  |
| `objects/giant_mushroom_cap.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/giant_mushroom_foot.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/giant_mushroom_slope_foot.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/giant_mushroom_stalk.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/giant_mushroom_tall_stalk_left.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/giant_mushroom_tall_stalk_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/glass_tube.json` | `GlassTube` |  |
| `objects/green_brinstar_lamp.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/growing_shutter_housing.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/gunship.json` | `Gunship` |  |
| `objects/hanging_pod.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/hanging_pod_fitting.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/hanging_pod_link.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/headless_idol.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/headless_idol_cut_on_left.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/headless_idol_cut_on_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/item_shell.json` | `Barrier` | any_hit, close_sound, colliders, damaged_by, health, hurt_sound, open_sound, opens_around_player, picture_offset, plain_opened_by, reactions, refused_sound, scene, sealed_sound, shown_on_first_turn, timelines |
| `objects/laboratory_machine_bottom.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/laboratory_machine_top.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/map_station.json` | `ArmedStation` | colliders, picture_offset, refills, scene, timelines, works_when_full |
| `objects/maridia_pipe_flare.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/maridia_pipe_flare_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/missile_station.json` | `ArmedStation` | colliders, picture_offset, refills, scene, timelines, works_when_full |
| `objects/morph_ball_eye.json` | `MorphBallEye` |  |
| `objects/mother_brain_escape_door.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/mother_brain_tank.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/mother_brain_tank_rim.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/mother_brain_tube_left.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/mother_brain_tube_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/norfair_ceiling_ornament.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/norfair_claw.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/norfair_claw_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/norfair_pipe_opening.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/objective_barrier.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/phantoon_fight_door.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_cap.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_cap_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_cap_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_cap_upside_down_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_collar.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_flange.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_flange_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_joint.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_joint_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_joint_upside_down_cut_on_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_length.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_length_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_mouth.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_mouth_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_opening.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_opening_facing_left.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/pipe_opening_facing_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/ragged_headless_idol.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/samus_eater_plant.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/samus_eater_plant_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/save_station.json` | `SaveStation` |  |
| `objects/seated_chozo.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/seated_chozo_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/seated_idol.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/spore_spawn_flower.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/standing_chozo.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/statues_hallway_lamp.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/statues_hallway_lamp_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/torn_tube_mouth.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/torn_tube_mouth_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tourian_bulb.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tourian_post.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tourian_post_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tourian_post_upside_down.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tube_mouth.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tube_mouth_mirrored.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tunnel_doorway_left.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/tunnel_doorway_right.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/unpowered_map_station.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/unpowered_save_station.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `objects/warehouse_monster.json` | `Fixture` | colliders, picture_offset, scene, timelines |
| `samus/power_bomb.json` | `PowerBomb` |  |
| `samus/samus.json` | `Samus` |  |

## Room layouts

Each is a terrain layout. Those with patches listed must hold patches of those names.

| File | Patches |
| --- | --- |
| `cinematics/intro_discovery_room.json` |  |
| `cinematics/intro_mother_brain_room.json` |  |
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
| `rooms/norfair/acid_statue_in_heated_norfair.json` |  |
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
| `rooms/tourian/big_boy_in_tourian.json` |  |
| `rooms/tourian/blue_hopper_in_tourian.json` |  |
| `rooms/tourian/dust_torizo_in_tourian.json` |  |
| `rooms/tourian/metroids1_in_tourian.json` |  |
| `rooms/tourian/metroids2_in_tourian.json` |  |
| `rooms/tourian/metroids3_in_tourian.json` |  |
| `rooms/tourian/metroids4_in_tourian.json` |  |
| `rooms/tourian/mother_brain_in_mother_brain.json` | ceiling_clear, escape_door, glass_cleared, glass_rim_gone, sealed_wall_1, sealed_wall_2, tube_gone_1, tube_gone_2, tube_gone_3, tube_gone_4, tube_gone_5, tube_gone_6, tube_gone_7, tube_gone_8, tube_gone_9 |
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
| `rooms/wrecked_ship/bowling_alley_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/bowling_alley_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/electric_death_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/electric_death_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/gravity_suit_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/gravity_suit_in_wrecked_ship_power_on.json` |  |
| `rooms/wrecked_ship/map_station_room_door_on_right_in_map_statues.json` |  |
| `rooms/wrecked_ship/map_station_room_door_on_right_in_wrecked_ship_map_power_off.json` |  |
| `rooms/wrecked_ship/phantoon_in_wrecked_ship_power_off.json` |  |
| `rooms/wrecked_ship/phantoon_in_wrecked_ship_power_on.json` |  |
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
| `backdrops/scrolling_sky_bands.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/east_ocean.room`, `game/world/rooms/crateria/landing_site.room` and 2 more |
| `backdrops/{graphics}/brinstar_blue_grid_blocks.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/spazer.room` |
| `backdrops/{graphics}/brinstar_dark_pattern.png` | `game/world/rooms/brinstar/big_pink.room` |
| `backdrops/{graphics}/brinstar_horizontal_glow_patches.png` | `game/world/rooms/brinstar/etecoon_energy_tank.room`, `game/world/rooms/brinstar/etecoon_super.room`, `game/world/rooms/brinstar/green_brinstar_beetoms.room` and 2 more |
| `backdrops/{graphics}/brinstar_large_horizontal_pattern.png` | `game/world/rooms/brinstar/brinstar_reserve_tank.room` |
| `backdrops/{graphics}/brinstar_mechanical_room.png` | `game/world/rooms/brinstar/warehouse_entrance.room` |
| `backdrops/{graphics}/brinstar_mechanical_room_spike_floor.png` | `game/world/rooms/brinstar/xray_scope.room` |
| `backdrops/{graphics}/brinstar_medium_horizontal_pattern.png` | `game/world/rooms/brinstar/brinstar_pre_map.room` |
| `backdrops/{graphics}/brinstar_narrow_vertical_tower_brick.png` | `game/world/rooms/brinstar/beta_power_bomb.room`, `game/world/rooms/brinstar/skree_boost.room` |
| `backdrops/{graphics}/brinstar_narrow_vertical_tower_brick_vines.png` | `game/world/rooms/brinstar/mini_kraid.room` |
| `backdrops/{graphics}/brinstar_small_pattern.png` | `game/world/rooms/brinstar/construction_zone.room`, `game/world/rooms/brinstar/first_missile.room`, `game/world/rooms/brinstar/spore_spawn_super.room` |
| `backdrops/{graphics}/brinstar_spheres_pattern.png` | `game/world/rooms/brinstar/green_hill_zone.room` |
| `backdrops/{graphics}/brinstar_thin_horizontal_pattern.png` | `game/world/rooms/brinstar/early_supers.room`, `game/world/rooms/brinstar/pink_brinstar_hoppers.room`, `game/world/rooms/brinstar/pink_brinstar_power_bombs.room` and 1 more |
| `backdrops/{graphics}/brinstar_varied_small_pattern.png` | `game/world/rooms/brinstar/billy_mays.room`, `game/world/rooms/brinstar/blue_brinstar_boulders.room`, `game/world/rooms/brinstar/blue_brinstar_energy_tank.room` and 1 more |
| `backdrops/{graphics}/brinstar_vertical_brick.png` | `game/world/rooms/brinstar/below_spazer.room` |
| `backdrops/{graphics}/brinstar_vertical_glow_patches.png` | `game/world/rooms/brinstar/green_brinstar_main_shaft.room` |
| `backdrops/{graphics}/brinstar_vertical_tower.png` | `game/world/rooms/brinstar/hellway.room` |
| `backdrops/{graphics}/brinstar_wide_vertical_tower_brick.png` | `game/world/rooms/brinstar/red_tower.room` |
| `backdrops/{graphics}/ceres_baby_horizontal.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_baby_round.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_baby_vertical.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_capsule_hall.png` | `game/world/rooms/ceres/ceres_ridley_hallway.room`, `game/world/rooms/ceres/falling_tile.room`, `game/world/rooms/ceres/magnet_stairs.room` |
| `backdrops/{graphics}/ceres_elevator_dark.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_elevator_lamp.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_elevator_light.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_elevator_shaft.png` | `game/world/rooms/ceres/ceres_elevator.room` |
| `backdrops/{graphics}/ceres_ridley_floor.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_wings_lowered.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/ceres_wings_raised.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/crateria_brick_room.png` | `game/world/rooms/crateria/final_missile_bombway.room`, `game/world/rooms/crateria/green_pirates_shaft.room` |
| `backdrops/{graphics}/crateria_brick_room_wall_art.png` | `game/world/rooms/crateria/pre_map_flyway.room` |
| `backdrops/{graphics}/crateria_brick_room_wall_art_dark.png` | `game/world/rooms/crateria/flyway.room` |
| `backdrops/{graphics}/crateria_elevator.png` | `game/world/rooms/crateria/elevator_to_blue_brinstar.room`, `game/world/rooms/crateria/forgotten_highway_elevator.room`, `game/world/rooms/crateria/green_brinstar_elevator.room` and 1 more |
| `backdrops/{graphics}/crateria_horizontal_pattern_rocks.png` | `game/world/rooms/crateria/bowling_alley_path.room`, `game/world/rooms/crateria/gauntlet_energy_tank.room`, `game/world/rooms/crateria/gauntlet_entrance.room` |
| `backdrops/{graphics}/crateria_mechanical.png` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/crateria_super.room` and 2 more |
| `backdrops/{graphics}/crateria_purple_rocks.png` | `game/world/rooms/crateria/lower_mushrooms.room`, `game/world/rooms/crateria/terminator.room` |
| `backdrops/{graphics}/crateria_rocks.png` | `game/world/rooms/crateria/crab_maze.room`, `game/world/rooms/crateria/crateria_kihunter.room`, `game/world/rooms/crateria/crateria_power_bombs.room` and 2 more |
| `backdrops/{graphics}/crateria_vertical_pattern_rocks.png` | `game/world/rooms/crateria/forgotten_highway_elbow.room`, `game/world/rooms/crateria/forgotten_highway_kagos.room` |
| `backdrops/{graphics}/level_aqueduct.png` | `game/world/rooms/maridia/aqueduct.room`, `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_bat_cave.png` | `game/world/rooms/norfair/bat_cave.room` |
| `backdrops/{graphics}/level_below_botwoon_energy_tank.png` | `game/world/rooms/maridia/below_botwoon_energy_tank.room` |
| `backdrops/{graphics}/level_botwoon.png` | `game/world/rooms/maridia/botwoon.room` |
| `backdrops/{graphics}/level_botwoon_energy_tank.png` | `game/world/rooms/maridia/botwoon_energy_tank.room` |
| `backdrops/{graphics}/level_botwoon_hallway.png` | `game/world/rooms/maridia/botwoon_hallway.room`, `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_botwoon_quicksand.png` | `game/world/rooms/maridia/botwoon_quicksand.room` |
| `backdrops/{graphics}/level_bowling_alley.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `backdrops/{graphics}/level_bug_sand_hole.png` | `game/world/rooms/maridia/bug_sand_hole.room` |
| `backdrops/{graphics}/level_butterfly.png` | `game/world/rooms/maridia/butterfly.room` |
| `backdrops/{graphics}/level_caterpillar.png` | `game/world/rooms/brinstar/caterpillar.room` |
| `backdrops/{graphics}/level_ceres_ridley.png` | `game/world/rooms/ceres/ceres_ridley.room` |
| `backdrops/{graphics}/level_colosseum.png` | `game/world/rooms/maridia/colosseum.room` |
| `backdrops/{graphics}/level_crab_hole.png` | `game/world/rooms/maridia/crab_hole.room` |
| `backdrops/{graphics}/level_crab_shaft.png` | `game/world/rooms/maridia/crab_shaft.room` |
| `backdrops/{graphics}/level_crateria_tube.png` | `game/world/rooms/crateria/crateria_tube.room` |
| `backdrops/{graphics}/level_crocomire_escape.png` | `game/world/rooms/norfair/crocomire_escape.room` |
| `backdrops/{graphics}/level_dachora.png` | `game/world/rooms/brinstar/dachora.room` |
| `backdrops/{graphics}/level_dead_scientist.png` | `game/world/rooms/ceres/dead_scientist.room` |
| `backdrops/{graphics}/level_double_chamber.png` | `game/world/rooms/norfair/double_chamber.room` |
| `backdrops/{graphics}/level_east_cactus_alley.png` | `game/world/rooms/maridia/east_cactus_alley.room` |
| `backdrops/{graphics}/level_east_pants.png` | `game/world/rooms/maridia/east_pants.room` |
| `backdrops/{graphics}/level_east_sand_hole.png` | `game/world/rooms/maridia/east_sand_hole.room`, `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_east_tunnel.png` | `game/world/rooms/maridia/east_tunnel.room` |
| `backdrops/{graphics}/level_fish_tank.png` | `game/world/rooms/maridia/fish_tank.room` |
| `backdrops/{graphics}/level_glass_tunnel.png` | `game/world/rooms/maridia/glass_tunnel.room` |
| `backdrops/{graphics}/level_golden_torizo.png` | `game/world/rooms/norfair/golden_torizo.room` |
| `backdrops/{graphics}/level_green_brinstar_firefleas.png` | `game/world/rooms/brinstar/green_brinstar_firefleas.room` |
| `backdrops/{graphics}/level_halfie_climb.png` | `game/world/rooms/maridia/halfie_climb.room` |
| `backdrops/{graphics}/level_hi_jump_energy_tank.png` | `game/world/rooms/norfair/hi_jump_energy_tank.room` |
| `backdrops/{graphics}/level_hopper_energy_tank.png` | `game/world/rooms/brinstar/hopper_energy_tank.room` |
| `backdrops/{graphics}/level_kassiuz.png` | `game/world/rooms/maridia/kassiuz.room` |
| `backdrops/{graphics}/level_kraid_eye_door.png` | `game/world/rooms/brinstar/kraid_eye_door.room` |
| `backdrops/{graphics}/level_kronic_boost.png` | `game/world/rooms/norfair/kronic_boost.room` |
| `backdrops/{graphics}/level_lower_norfair_fireflea.png` | `game/world/rooms/norfair/lower_norfair_fireflea.room` |
| `backdrops/{graphics}/level_main_street.png` | `game/world/rooms/maridia/main_street.room` |
| `backdrops/{graphics}/level_mama_turtle.png` | `game/world/rooms/maridia/mama_turtle.room` |
| `backdrops/{graphics}/level_maridia_elevator.png` | `game/world/rooms/maridia/maridia_elevator.room` |
| `backdrops/{graphics}/level_mt_everest.png` | `game/world/rooms/maridia/mt_everest.room` |
| `backdrops/{graphics}/level_northwest_maridia_bug.png` | `game/world/rooms/maridia/northwest_maridia_bug.room` |
| `backdrops/{graphics}/level_oasis.png` | `game/world/rooms/maridia/oasis.room` |
| `backdrops/{graphics}/level_pants.png` | `game/world/rooms/maridia/pants.room` |
| `backdrops/{graphics}/level_plasma.png` | `game/world/rooms/maridia/plasma.room` |
| `backdrops/{graphics}/level_plasma_beach_quicksand.png` | `game/world/rooms/maridia/plasma_beach_quicksand.room` |
| `backdrops/{graphics}/level_plasma_spark.png` | `game/world/rooms/maridia/plasma_spark.room`, `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_plasma_tutorial.png` | `game/world/rooms/maridia/plasma_tutorial.room` |
| `backdrops/{graphics}/level_post_crocomire_farming.png` | `game/world/rooms/norfair/post_crocomire_farming.room` |
| `backdrops/{graphics}/level_post_crocomire_jump.png` | `game/world/rooms/norfair/post_crocomire_jump.room` |
| `backdrops/{graphics}/level_pseudo_plasma_spark.png` | `game/world/rooms/maridia/pseudo_plasma_spark.room`, `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_red_brinstar_firefleas.png` | `game/world/rooms/brinstar/red_brinstar_firefleas.room` |
| `backdrops/{graphics}/level_red_fish.png` | `game/world/rooms/maridia/red_fish.room` |
| `backdrops/{graphics}/level_shaktool.png` | `game/world/rooms/maridia/shaktool.room` |
| `backdrops/{graphics}/level_single_chamber.png` | `game/world/rooms/norfair/single_chamber.room` |
| `backdrops/{graphics}/level_space_jump.png` | `game/world/rooms/maridia/space_jump.room` |
| `backdrops/{graphics}/level_spore_spawn.png` | `game/world/rooms/brinstar/spore_spawn.room` |
| `backdrops/{graphics}/level_spore_spawn_farming.png` | `game/world/rooms/brinstar/spore_spawn_farming.room` |
| `backdrops/{graphics}/level_springball.png` | `game/world/rooms/maridia/springball.room` |
| `backdrops/{graphics}/level_the_precious.png` | `game/world/rooms/maridia/the_precious.room` |
| `backdrops/{graphics}/level_thread_the_needle.png` | `game/world/rooms/maridia/thread_the_needle.room` |
| `backdrops/{graphics}/level_toilet.png` | `game/world/rooms/maridia/toilet.room` |
| `backdrops/{graphics}/level_upper_norfair_farming.png` | `game/world/rooms/norfair/upper_norfair_farming.room` |
| `backdrops/{graphics}/level_varia_suit.png` | `game/world/rooms/brinstar/varia_suit.room` |
| `backdrops/{graphics}/level_volcano.png` | `game/world/rooms/norfair/volcano.room` |
| `backdrops/{graphics}/level_warehouse_energy_tank.png` | `game/world/rooms/brinstar/warehouse_energy_tank.room` |
| `backdrops/{graphics}/level_warehouse_kihunter.png` | `game/world/rooms/brinstar/warehouse_kihunter.room` |
| `backdrops/{graphics}/level_warehouse_zeela.png` | `game/world/rooms/brinstar/warehouse_zeela.room` |
| `backdrops/{graphics}/level_watering_hole.png` | `game/world/rooms/maridia/watering_hole.room` |
| `backdrops/{graphics}/level_west_cactus_alley.png` | `game/world/rooms/maridia/west_cactus_alley.room` |
| `backdrops/{graphics}/level_west_sand_hall_tunnel.png` | `game/world/rooms/maridia/west_sand_hall_tunnel.room` |
| `backdrops/{graphics}/level_west_sand_hole.png` | `game/world/rooms/maridia/toilet.room`, `game/world/rooms/maridia/west_sand_hole.room` |
| `backdrops/{graphics}/level_west_tunnel.png` | `game/world/rooms/maridia/west_tunnel.room` |
| `backdrops/{graphics}/level_wrecked_ship_energy_tank.png` | `game/world/rooms/wrecked_ship/wrecked_ship_energy_tank.room` |
| `backdrops/{graphics}/maridia_brown_wall.png` | `game/world/rooms/maridia/crab_tunnel.room` |
| `backdrops/{graphics}/maridia_falling_sand.png` | `game/world/rooms/maridia/east_aqueduct_quicksand.room`, `game/world/rooms/maridia/toilet.room`, `game/world/rooms/maridia/west_aqueduct_quicksand.room` |
| `backdrops/{graphics}/maridia_green_wall.png` | `game/world/rooms/maridia/east_sand_hall.room`, `game/world/rooms/maridia/west_sand_hall.room` |
| `backdrops/{graphics}/norfair_bubbles.png` | `game/world/rooms/norfair/bubble_mountain.room`, `game/world/rooms/norfair/green_bubbles_missiles.room` |
| `backdrops/{graphics}/norfair_cavern_horizontal_ruins.png` | `game/world/rooms/norfair/worst_room_in_the_game.room` |
| `backdrops/{graphics}/norfair_cavern_room_pillars.png` | `game/world/rooms/norfair/acid_statue.room`, `game/world/rooms/norfair/lower_norfair_escape_power_bombs.room`, `game/world/rooms/norfair/ridley.room` and 3 more |
| `backdrops/{graphics}/norfair_cavern_stalactites.png` | `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/grapple_tutorial1.room`, `game/world/rooms/norfair/lower_norfair_elevator.room` and 7 more |
| `backdrops/{graphics}/norfair_cavern_vertical.png` | `game/world/rooms/norfair/business_center.room`, `game/world/rooms/norfair/crumble_shaft.room`, `game/world/rooms/norfair/grapple_beam.room` and 3 more |
| `backdrops/{graphics}/norfair_cavern_vertical_ruins.png` | `game/world/rooms/norfair/fast_ripper.room`, `game/world/rooms/norfair/main_hall.room`, `game/world/rooms/norfair/pillar.room` |
| `backdrops/{graphics}/norfair_green_rocks_red_below.png` | `game/world/rooms/norfair/cathedral.room`, `game/world/rooms/norfair/cathedral_entrance.room` |
| `backdrops/{graphics}/norfair_purple_patches.png` | `game/world/rooms/norfair/lower_norfair_spring_ball_maze.room`, `game/world/rooms/norfair/mickey_mouse.room`, `game/world/rooms/norfair/norfair_reserve_tank.room` and 3 more |
| `backdrops/{graphics}/norfair_room_statues.png` | `game/world/rooms/norfair/lower_norfair_farming.room`, `game/world/rooms/norfair/metal_pirates.room`, `game/world/rooms/norfair/plowerhouse.room` |
| `backdrops/{graphics}/norfair_small_pattern_brown_purple.png` | `game/world/rooms/norfair/amphitheatre.room`, `game/world/rooms/norfair/crocomire_speedway.room`, `game/world/rooms/norfair/grapple_tutorial3.room` and 6 more |
| `backdrops/{graphics}/norfair_small_pattern_brown_purple_bright.png` | `game/world/rooms/norfair/frog_speedway.room`, `game/world/rooms/norfair/hi_jump_boots.room`, `game/world/rooms/norfair/ice_beam_acid.room` and 2 more |
| `backdrops/{graphics}/norfair_vertical_pattern_brick.png` | `game/world/rooms/norfair/fast_pillars_setup.room` |
| `backdrops/{graphics}/scrolling_sky_landing_site.png` | `game/world/rooms/crateria/landing_site.room` |
| `backdrops/{graphics}/scrolling_sky_ocean.png` | `game/world/rooms/crateria/east_ocean.room`, `game/world/rooms/crateria/pre_bowling.room`, `game/world/rooms/crateria/west_ocean.room` |
| `backdrops/{graphics}/scrolling_sky_ocean_crateria_lake.json` | `game/world/rooms/crateria/east_ocean.room`, `game/world/rooms/crateria/west_ocean.room` |
| `backdrops/{graphics}/station_columns.png` | `game/world/rooms/brinstar/big_pink_save_room.room`, `game/world/rooms/brinstar/dachora_energy_refill.room`, `game/world/rooms/brinstar/etecoon_save.room` and 30 more |
| `backdrops/{graphics}/statues_hallway_grey_tower_brick.png` | `game/world/rooms/crateria/statues_hallway.room` |
| `backdrops/{graphics}/tourian_mechanical_room.png` | `game/world/rooms/tourian/metroids2.room`, `game/world/rooms/tourian/metroids4.room`, `game/world/rooms/tourian/tourian_first.room` |
| `backdrops/{graphics}/tourian_mechanical_room_letterbox.png` | `game/world/rooms/tourian/metroids1.room`, `game/world/rooms/tourian/metroids3.room` |
| `backdrops/{graphics}/tourian_pipe_room.png` | `game/world/rooms/tourian/tourian_escape3.room`, `game/world/rooms/tourian/tourian_escape4.room` |
| `backdrops/{graphics}/tourian_pipe_room_dark.png` | `game/world/rooms/tourian/mother_brain.room` |
| `backdrops/{graphics}/tourian_pipe_room_letterbox.png` | `game/world/rooms/tourian/tourian_escape1.room` |
| `backdrops/{graphics}/tourian_pipe_room_vertical_separation.png` | `game/world/rooms/tourian/rinka_shaft.room`, `game/world/rooms/tourian/tourian_escape2.room` |
| `backdrops/{graphics}/tourian_vertical_structures.png` | `game/world/rooms/tourian/big_boy.room`, `game/world/rooms/tourian/blue_hopper.room`, `game/world/rooms/tourian/dust_torizo.room` and 2 more |
| `backdrops/{graphics}/wrecked_ship_columns_tubes.png` | `game/world/rooms/wrecked_ship/basement.room`, `game/world/rooms/wrecked_ship/spiky_death.room` |
| `backdrops/{graphics}/wrecked_ship_entrance_hall.png` | `game/world/rooms/wrecked_ship/wrecked_ship_entrance.room` |
| `backdrops/{graphics}/wrecked_ship_experiment_room.png` | `game/world/rooms/wrecked_ship/attic.room` |
| `backdrops/{graphics}/wrecked_ship_experiment_room_wrecked_ship_screen.json` | `game/world/rooms/wrecked_ship/attic.room` |
| `backdrops/{graphics}/wrecked_ship_panels_vents.png` | `game/world/rooms/wrecked_ship/gravity_suit.room`, `game/world/rooms/wrecked_ship/sponge_bath.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` and 1 more |
| `backdrops/{graphics}/wrecked_ship_panels_vents_horizontal.png` | `game/world/rooms/wrecked_ship/electric_death.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room`, `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `backdrops/{graphics}/wrecked_ship_panels_vents_vertical.png` | `game/world/rooms/wrecked_ship/assembly_line.room` |
| `bosses/mother_brain_baby.json` | `game/bosses/mother_brain/mother_brain.tscn` |
| `cinematics/ceres_destruction.json` | `game/cinematics/CeresDestruction.cs`, `game/data/DataForms.cs` |
| `cinematics/ending.json` | `game/cinematics/Ending.cs`, `game/data/DataForms.cs` |
| `cinematics/intro.json` | `game/cinematics/Intro.cs`, `game/data/DataForms.cs`, `game/menus/TitleMode.cs` |
| `cinematics/intro_discovery_room.png` | `game/world/cinematics/intro_discovery_room.room` |
| `cinematics/intro_mother_brain_room.png` | `game/world/cinematics/intro_mother_brain_room.room` |
| `cinematics/intro_mother_brain_room_lights.json` | `game/data/DataForms.cs`, `game/world/cinematics/intro_mother_brain_room.room` |
| `colours/{graphics}/beacon_flashing.json` | `game/world/rooms/brinstar/caterpillar.room`, `game/world/rooms/brinstar/red_tower.room`, `game/world/rooms/brinstar/warehouse_energy_tank.room` and 3 more |
| `colours/{graphics}/brinstar_blue_background_spores.json` | `game/world/rooms/brinstar/etecoon_energy_tank.room`, `game/world/rooms/brinstar/etecoon_super.room`, `game/world/rooms/brinstar/green_brinstar_main_shaft.room` and 3 more |
| `colours/{graphics}/brinstar_red_background_glow.json` | `game/world/rooms/brinstar/caterpillar.room`, `game/world/rooms/brinstar/hellway.room`, `game/world/rooms/brinstar/red_tower.room` |
| `colours/{graphics}/crateria_escape_yellow_lightning.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/landing_site.room` |
| `colours/{graphics}/crateria_lightning.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/landing_site.room` |
| `colours/{graphics}/maridia_background_waterfalls.json` | `game/world/rooms/maridia/colosseum.room`, `game/world/rooms/maridia/east_cactus_alley.room`, `game/world/rooms/maridia/halfie_climb.room` |
| `colours/{graphics}/maridia_sand_falls.json` | `game/world/rooms/maridia/aqueduct_save.room`, `game/world/rooms/maridia/botwoon.room`, `game/world/rooms/maridia/botwoon_quicksand.room` and 3 more |
| `colours/{graphics}/maridia_sand_pits.json` | `game/world/rooms/maridia/aqueduct.room`, `game/world/rooms/maridia/below_botwoon_energy_tank.room`, `game/world/rooms/maridia/botwoon_energy_tank.room` and 11 more |
| `colours/{graphics}/norfair_dark_foreground_heat_glow.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/norfair_foreground_and_heat_phase.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/norfair_green_foreground_heat_glow.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/norfair_purple_foreground_heat_glow.json` | `game/rooms/laying/RoomHeat.cs` |
| `colours/{graphics}/old_tourian_background_panels_flash_yellow.json` | `game/world/rooms/crateria/climb.room` |
| `colours/{graphics}/old_tourian_background_railings_flash_yellow.json` | `game/world/rooms/crateria/climb.room` |
| `colours/{graphics}/old_tourian_red_flashing.json` | `game/world/rooms/crateria/climb.room` |
| `colours/{graphics}/parlor_escape_sky_flicker.json` | `game/world/rooms/crateria/parlor.room` |
| `colours/{graphics}/spore_spawn_blue_background_spores.json` | `game/world/rooms/brinstar/spore_spawn.room` |
| `colours/{graphics}/tourian_background_red_flashing.json` | `game/world/rooms/tourian/mother_brain.room`, `game/world/rooms/tourian/tourian_escape1.room`, `game/world/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/tourian_general_level_red_flashing.json` | `game/world/rooms/tourian/mother_brain.room`, `game/world/rooms/tourian/tourian_escape1.room`, `game/world/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/tourian_glowing_arkanoid_blocks_and_red_orbs.json` | `game/world/rooms/tourian/big_boy.room`, `game/world/rooms/tourian/blue_hopper.room`, `game/world/rooms/tourian/dust_torizo.room` and 9 more |
| `colours/{graphics}/tourian_red_flashing_arkanoid_blocks_and_red_orbs.json` | `game/world/rooms/tourian/mother_brain.room`, `game/world/rooms/tourian/tourian_escape1.room`, `game/world/rooms/tourian/tourian_escape2.room` and 2 more |
| `colours/{graphics}/upper_crateria_red_flashing.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/landing_site.room`, `game/world/rooms/crateria/parlor.room` |
| `colours/{graphics}/wrecked_ship_green_lights.json` | `game/world/rooms/wrecked_ship/assembly_line.room`, `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/basement.room` and 10 more |
| `effects/backdrop_wave_heat.json` | `game/rooms/laying/RoomHeat.cs`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/crateria_power_bombs.room` and 3 more |
| `effects/backdrop_wave_water.json` | `game/rooms/laying/RoomLiquid.cs` |
| `effects/big_dust_cloud.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/ceres_debris_dark.json` | `game/world/rooms/ceres/falling_tile.room` |
| `effects/ceres_debris_light.json` | `game/world/rooms/ceres/falling_tile.room` |
| `effects/ceres_haze.json` | `game/world/rooms/ceres/ceres_elevator.room`, `game/world/rooms/ceres/ceres_ridley.room`, `game/world/rooms/ceres/ceres_ridley_hallway.room` and 3 more |
| `effects/ceres_haze_escape.json` | `game/world/rooms/ceres/ceres_elevator.room`, `game/world/rooms/ceres/ceres_ridley.room`, `game/world/rooms/ceres/ceres_ridley_hallway.room` and 3 more |
| `effects/enemy_death_normal.json` | `game/menus/GraphicsPreview.cs` |
| `effects/fog.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room` and 18 more |
| `effects/rain.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/landing_site.room` |
| `effects/short_big_dust_cloud.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/small_explosion.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/smoke.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/smoke_puff.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/flyway.room` and 6 more |
| `effects/spores.json` | `game/data/DataForms.cs`, `game/world/rooms/brinstar/big_pink.room`, `game/world/rooms/brinstar/dachora.room` and 2 more |
| `enemies/evir_spit.json` | `game/enemies/evir/evir.tscn` |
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
| `hud/floating/x_ray_icon_deselected.png` | `game/world/hud/styles.json` |
| `hud/floating/x_ray_icon_selected.png` | `game/world/hud/styles.json` |
| `hud/readout.json` | `game/data/DataForms.cs`, `game/hud/WeaponReadout.cs` |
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
| `hud/readout/figure_0.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_1.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_2.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_3.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_4.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_5.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_6.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_7.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_8.png` | `game/world/hud/readout.json` |
| `hud/readout/figure_9.png` | `game/world/hud/readout.json` |
| `hud/readout/figures.json` | `game/world/hud/readout.json` |
| `hud/readout/figures_dark.json` | `game/world/hud/readout.json` |
| `hud/readout/grapple_beam.png` | `game/world/hud/readout.json` |
| `hud/readout/grapple_beam_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/missiles.png` | `game/world/hud/readout.json` |
| `hud/readout/missiles_lit.png` | `game/world/hud/readout.json` |
| `hud/readout/power_bombs.png` | `game/world/hud/readout.json` |
| `hud/readout/power_bombs_lit.png` | `game/world/hud/readout.json` |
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
| `items/{message}.json` | `game/menus/ItemMessages.cs` |
| `lettering/cut_4.json` | `game/world/hud/styles.json` |
| `lettering/cut_7.json` | `game/world/hud/visor_messages.json` |
| `liquids/acid.json` | `game/world/rooms/crateria/bomb_torizo.room`, `game/world/rooms/crateria/climb.room`, `game/world/rooms/crateria/gauntlet_energy_tank.room` and 24 more |
| `liquids/acid_lava.json` | `game/world/rooms/norfair/crocomire.room`, `game/world/rooms/tourian/metroids1.room`, `game/world/rooms/tourian/metroids3.room` and 2 more |
| `liquids/acid_water.json` | `game/world/rooms/crateria/crateria_power_bombs.room`, `game/world/rooms/crateria/crateria_super.room` |
| `liquids/lava.json` | `game/world/rooms/crateria/climb.room`, `game/world/rooms/norfair/acid_snakes_tunnel.room`, `game/world/rooms/norfair/bat_cave.room` and 37 more |
| `liquids/water.json` | `game/world/rooms/brinstar/below_spazer.room`, `game/world/rooms/brinstar/blue_brinstar_boulders.room`, `game/world/rooms/brinstar/skree_boost.room` and 13 more |
| `liquids/water_green.json` | `game/world/rooms/maridia/east_pants.room`, `game/world/rooms/maridia/east_sand_hall.room`, `game/world/rooms/maridia/oasis.room` and 5 more |
| `liquids/water_indigo.json` | `game/world/rooms/maridia/aqueduct_save.room`, `game/world/rooms/maridia/bug_sand_hole.room`, `game/world/rooms/maridia/butterfly.room` and 7 more |
| `liquids/water_purple.json` | `game/world/rooms/maridia/aqueduct.room`, `game/world/rooms/maridia/below_botwoon_energy_tank.room`, `game/world/rooms/maridia/botwoon.room` and 11 more |
| `liquids/water_teal.json` | `game/world/rooms/maridia/crab_hole.room`, `game/world/rooms/maridia/crab_shaft.room`, `game/world/rooms/maridia/crab_tunnel.room` and 9 more |
| `menus/file_select.json` | `game/data/DataForms.cs`, `game/menus/FileSelectMode.cs`, `game/menus/ImportSaveMode.cs` |
| `menus/game_over.json` | `game/data/DataForms.cs`, `game/menus/GameOverMode.cs` |
| `menus/lettering/small_0.json` | `game/world/hud/styles.json` |
| `menus/new_game.json` | `game/data/DataForms.cs`, `game/menus/GameLoad.cs` |
| `menus/options.json` | `game/data/DataForms.cs`, `game/menus/OptionsMenuLook.cs`, `game/menus/OptionsMode.cs` |
| `menus/save_map.json` | `game/data/DataForms.cs`, `game/menus/SaveMapFile.cs` |
| `menus/title.json` | `engine/core/DemoSchedule.cs`, `game/data/DataForms.cs` |
| `menus/title/copyright.json` | `game/data/DataForms.cs`, `game/menus/TitleCopyright.cs` |
| `messages/box.json` | `game/data/DataForms.cs` |
| `messages/lettering/key_a.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_b.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_circle.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_cross.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_down.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_l.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_left.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_r.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_right.png` | `game/world/hud/visor_messages.json` |
| `messages/lettering/key_select.png` | `game/menus/TitleRestLook.cs`, `game/world/hud/visor_messages.json` |
| `messages/lettering/key_select_low.png` | `game/menus/TitleRestLook.cs` |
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
| `objects/ceres_arrival_pad.json` | `game/world/rooms/ceres/ceres_elevator.room` |
| `objects/ceres_arrival_platform.json` | `game/world/rooms/ceres/ceres_elevator.room` |
| `objects/ceres_doors_escaping.json` | `game/data/DataForms.cs`, `game/world/rooms/ceres/ceres_elevator.room`, `game/world/rooms/ceres/ceres_ridley.room` and 4 more |
| `objects/ceres_getaway_wings.json` | `game/data/DataForms.cs`, `game/world/rooms/ceres/ceres_ridley.room` |
| `objects/energy_station_arm.json` | `game/objects/station/energy_station.tscn` |
| `objects/energy_station_rest.json` | `game/objects/station/energy_station.tscn` |
| `objects/gunship/glow.json` | `game/data/DataForms.cs` |
| `objects/map_station_arm.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_done.json` | `game/objects/station/map_station.tscn` |
| `objects/map_station_rest.json` | `game/objects/station/map_station.tscn` |
| `objects/missile_station_arm.json` | `game/objects/station/missile_station.tscn` |
| `objects/missile_station_rest.json` | `game/objects/station/missile_station.tscn` |
| `objects/samus_eater.json` | `game/data/DataForms.cs`, `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/below_spazer.room` and 52 more |
| `objects/save_station_electricity.json` | `game/objects/station/save_station.tscn` |
| `objects/save_station_rest.json` | `game/objects/station/save_station.tscn` |
| `objects/save_station_working.json` | `game/objects/station/save_station.tscn` |
| `pause/config_letters.json` | `game/pause/PauseScreen.cs` |
| `pause/objective_done.png` | `game/pause/PauseScreen.cs` |
| `pause/options_box.png` | `game/world/hud/visor_messages.json` |
| `pause/pause.json` | `game/data/DataForms.cs`, `game/pause/PauseFile.cs` |
| `rooms/door_passage.json` | `game/data/DataForms.cs`, `game/rooms/doors/DoorTransitionMode.cs` |
| `rooms/escape_shaft_wall_blast.json` | `game/world/rooms/crateria/climb.room` |
| `rooms/scroll_layouts.json` | `game/compatibility/KeptScrollCells.cs`, `game/data/DataForms.cs` |
| `rooms/tourian_statue_hall.json` | `game/data/DataForms.cs`, `game/world/rooms/crateria/statues.room` |
| `samus/colours.json` | `game/data/DataForms.cs`, `game/samus/Samus.Colours.cs`, `game/sprites/SamusSpriteImport.cs` |
| `samus/death.json` | `game/data/DataForms.cs`, `game/samus/DeathMode.cs` |
| `samus/shots/missile_burst.json` | `game/menus/GraphicsPreview.cs` |
| `sounds/enemy_low_warble.ogg` | `game/world/hud/styles.json` |
| `sounds/samus_hud_weapon_select.ogg` | `game/world/hud/styles.json` |
| `sounds/samus_map_return.ogg` | `game/world/hud/styles.json` |
| `sounds/samus_menu_cursor.ogg` | `game/world/hud/styles.json` |
| `text/emergency.json` | `game/data/DataForms.cs`, `game/world/rooms/ceres/ceres_ridley.room` |
| `tiles/clear.png` | `game/world/rooms/brinstar/alpha_power_bomb.room`, `game/world/rooms/brinstar/beta_power_bomb.room`, `game/world/rooms/brinstar/big_pink.room` and 102 more |
| `tiles/clear_glass.png` | `game/world/rooms/maridia/glass_tunnel.room`, `game/world/rooms/wrecked_ship/attic.room`, `game/world/rooms/wrecked_ship/wrecked_ship_east_super.room` and 1 more |
| `tiles/red_brinstar_kraid/436.png` | `game/world/rooms/brinstar/warehouse_entrance.room` |
| `tiles/shared/bowling_alley_chozo_bottom_left.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_bottom_middle.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_bottom_right.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_middle.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_middle_left.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_middle_right.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_top_middle.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/shared/bowling_alley_chozo_top_right.png` | `game/world/rooms/wrecked_ship/bowling_alley.room` |
| `tiles/{graphics}/1023.png` | `game/world/rooms/wrecked_ship/wrecked_ship_main_shaft.room` |
| `tiles/{graphics}/colourings.json` | `engine/content/ContentLibrary.cs` |
| `tiles/{graphics}/door_lit.json` | `game/rooms/doors/DoorTransitionMode.cs` |
