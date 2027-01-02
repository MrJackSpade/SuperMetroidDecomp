namespace Game.Achievements;

/// <summary>
/// The names of the events the game fires to RecompLauncher (#5971), which the game's list on the launcher's side turns into
/// achievements, one each. A name once on the list never changes: the list and the players' unlocks go by it.
/// </summary>
public static class AchievementEvents
{
    /// <summary>1, Sixty Seconds to Spare: Ceres Station escaped.</summary>
    public const string CeresEscaped = "ceres_escaped";

    /// <summary>2, Curled Up: the Morph Ball recovered.</summary>
    public const string MorphBallFound = "morph_ball_found";

    /// <summary>3, Borrowed Bombs: the Bomb Torizo defeated.</summary>
    public const string BombTorizoDefeated = "bomb_torizo_defeated";

    /// <summary>4, Spore Season.</summary>
    public const string SporeSpawnDefeated = "spore_spawn_defeated";

    /// <summary>5, Big Game.</summary>
    public const string KraidDefeated = "kraid_defeated";

    /// <summary>6, Power Restored.</summary>
    public const string PhantoonDefeated = "phantoon_defeated";

    /// <summary>7, Tidal Lock.</summary>
    public const string DraygonDefeated = "draygon_defeated";

    /// <summary>8, Old Grudge: Ridley defeated in his lair.</summary>
    public const string RidleyDefeated = "ridley_defeated";

    /// <summary>9, Four Stone Guardians.</summary>
    public const string TourianOpened = "tourian_opened";

    /// <summary>10, Extermination.</summary>
    public const string TourianMetroidsCleared = "tourian_metroids_cleared";

    /// <summary>11, Glass Jaw.</summary>
    public const string MotherBrainDefeated = "mother_brain_defeated";

    /// <summary>12, Outrun the Blast: the escape from Zebes.</summary>
    public const string ZebesEscaped = "zebes_escaped";

    /// <summary>13, Springy.</summary>
    public const string HiJumpBootsFound = "hi_jump_boots_found";

    /// <summary>14, Top Speed.</summary>
    public const string SpeedBoosterFound = "speed_booster_found";

    /// <summary>15, On the Line.</summary>
    public const string GrappleBeamFound = "grapple_beam_found";

    /// <summary>16, Cold Front.</summary>
    public const string IceBeamFound = "ice_beam_found";

    /// <summary>17, Wave Maker.</summary>
    public const string WaveBeamFound = "wave_beam_found";

    /// <summary>18, Through the Walls.</summary>
    public const string XrayScopeFound = "xray_scope_found";

    /// <summary>19, Diving Suit.</summary>
    public const string GravitySuitFound = "gravity_suit_found";

    /// <summary>20, Full Spectrum.</summary>
    public const string AllBeams = "all_beams";

    /// <summary>21, All-Terrain.</summary>
    public const string AllMovement = "all_movement";

    /// <summary>22, Fully Equipped.</summary>
    public const string AllUpgrades = "all_upgrades";

    /// <summary>23, Bridge Out.</summary>
    public const string CrocomireDefeated = "crocomire_defeated";

    /// <summary>24, Clogged Pipes.</summary>
    public const string BotwoonDefeated = "botwoon_defeated";

    /// <summary>25, Fool's Gold.</summary>
    public const string GoldenTorizoDefeated = "golden_torizo_defeated";

    /// <summary>26, Digging Partner.</summary>
    public const string ShaktoolFollowed = "shaktool_followed";

    /// <summary>27, No One Left Behind.</summary>
    public const string AnimalsFreed = "animals_freed";

    /// <summary>28, Statue's Palm.</summary>
    public const string AcidDrained = "acid_drained";

    /// <summary>29, Crateria Combed.</summary>
    public const string CrateriaItems = "crateria_items";

    /// <summary>30, Brinstar Combed.</summary>
    public const string BrinstarItems = "brinstar_items";

    /// <summary>31, Norfair Combed.</summary>
    public const string NorfairItems = "norfair_items";

    /// <summary>32, Wreck Combed.</summary>
    public const string WreckedShipItems = "wrecked_ship_items";

    /// <summary>33, Maridia Combed.</summary>
    public const string MaridiaItems = "maridia_items";

    /// <summary>34, A Quarter Found.</summary>
    public const string Items25 = "items_25";

    /// <summary>35, Halfway Stocked.</summary>
    public const string Items50 = "items_50";

    /// <summary>36, Three Quarters Found.</summary>
    public const string Items75 = "items_75";

    /// <summary>37, Every Last One.</summary>
    public const string Items100 = "items_100";

    /// <summary>38, Full Magazine.</summary>
    public const string MissilesFull = "missiles_full";

    /// <summary>39, Heavy Ordnance.</summary>
    public const string SuperMissilesFull = "super_missiles_full";

    /// <summary>40, Demolition Kit.</summary>
    public const string PowerBombsFull = "power_bombs_full";

    /// <summary>41, Fourteen Lives.</summary>
    public const string EnergyTanksAll = "energy_tanks_all";

    /// <summary>42, Backup Power.</summary>
    public const string ReserveTanksAll = "reserve_tanks_all";

    /// <summary>43, Cartographer.</summary>
    public const string EveryRoom = "every_room";

    /// <summary>44, Early Demolition.</summary>
    public const string PowerBombsBeforeKraidsLair = "power_bombs_before_kraids_lair";

    /// <summary>45, Ahead of Schedule.</summary>
    public const string SuperMissilesBeforeSporeSpawn = "super_missiles_before_spore_spawn";

    /// <summary>46, Spore Spawn Who?</summary>
    public const string MotherBrainWithoutSporeSpawn = "mother_brain_without_spore_spawn";

    /// <summary>47, Heatstroke.</summary>
    public const string SpeedBoosterBeforeVaria = "speed_booster_before_varia";

    /// <summary>48, Haunting First.</summary>
    public const string PhantoonBeforeKraid = "phantoon_before_kraid";

    /// <summary>49, Wrong Way Round.</summary>
    public const string RidleyBeforeDraygon = "ridley_before_draygon";

    /// <summary>50, Screw the Rules.</summary>
    public const string ScrewAttackBeforeSpaceJump = "screw_attack_before_space_jump";

    /// <summary>51, Dry Diver.</summary>
    public const string BotwoonWithoutGravity = "botwoon_without_gravity";

    /// <summary>52, Bone Dry.</summary>
    public const string DraygonWithoutGravity = "draygon_without_gravity";

    /// <summary>53, Lava Swimmer.</summary>
    public const string LowerNorfairWithoutGravity = "lower_norfair_without_gravity";

    /// <summary>54, Warm Blooded.</summary>
    public const string MetroidsWithoutIce = "metroids_without_ice";

    /// <summary>55, Reverse Order.</summary>
    public const string ReverseBossOrder = "reverse_boss_order";

    /// <summary>56, Travel Light.</summary>
    public const string FinishedLowItems = "finished_low_items";

    /// <summary>57, Lesson from the Etecoons.</summary>
    public const string WallJumps10 = "wall_jumps_10";

    /// <summary>58, Lesson from the Dachora.</summary>
    public const string Shinespark = "shinespark";

    /// <summary>59, Bomb Ladder.</summary>
    public const string BombClimb = "bomb_climb";

    /// <summary>60, Fast Ball.</summary>
    public const string Mockball = "mockball";

    /// <summary>61, Crystal Clear.</summary>
    public const string CrystalFlash = "crystal_flash";

    /// <summary>62, Dry Heat.</summary>
    public const string RidleyWithoutGravity = "ridley_without_gravity";

    /// <summary>63, Short Fuse.</summary>
    public const string ShortCharge = "short_charge";

    /// <summary>64, Spark Strike.</summary>
    public const string BossShinesparked = "boss_shinesparked";

    /// <summary>65, Plowing Through.</summary>
    public const string SpeedDash5Kills = "speed_dash_5_kills";

    /// <summary>66, Hands-On.</summary>
    public const string CrocomireWithoutMissiles = "crocomire_without_missiles";

    /// <summary>67, Plasma Burn.</summary>
    public const string CrocomirePlasma = "crocomire_plasma";

    /// <summary>68, Second Wind.</summary>
    public const string ReserveSaved = "reserve_saved";

    /// <summary>69, Swing Time.</summary>
    public const string GrappleChain = "grapple_chain";

    /// <summary>70, High Voltage.</summary>
    public const string DraygonElectrocuted = "draygon_electrocuted";

    /// <summary>71, Keep Calm.</summary>
    public const string PhantoonCalm = "phantoon_calm";

    /// <summary>72, Nothing to Catch.</summary>
    public const string GoldenTorizoWithoutSupers = "golden_torizo_without_supers";

    /// <summary>73, Bombs Away: the Bomb Torizo defeated with missiles alone, the owner's answer, since bombs cannot harm it.</summary>
    public const string BombTorizoMissilesOnly = "bomb_torizo_missiles_only";

    /// <summary>74, Quick Kill.</summary>
    public const string KraidQuick = "kraid_quick";

    /// <summary>75, Short Grudge.</summary>
    public const string RidleyQuick = "ridley_quick";

    /// <summary>76, Shake It Off.</summary>
    public const string MetroidPowerBombed = "metroid_power_bombed";

    /// <summary>77, Untouched by Spores.</summary>
    public const string SporeSpawnUntouched = "spore_spawn_untouched";

    /// <summary>78, Cool Under Fire.</summary>
    public const string CrocomireUntouched = "crocomire_untouched";

    /// <summary>79, Slippery.</summary>
    public const string BotwoonUntouched = "botwoon_untouched";

    /// <summary>80, Glass Cannon.</summary>
    public const string MotherBrainFewTanks = "mother_brain_few_tanks";

    /// <summary>81, Under Ten.</summary>
    public const string FinishedUnder10Hours = "finished_under_10h";

    /// <summary>82, Under Three.</summary>
    public const string FinishedUnder3Hours = "finished_under_3h";

    /// <summary>83, Under Ninety.</summary>
    public const string FinishedUnder90Minutes = "finished_under_90m";

    /// <summary>84, Fast and Thorough.</summary>
    public const string Finished100Under4Hours = "finished_100_under_4h";

    /// <summary>85, Ceres Sprint.</summary>
    public const string CeresSprint = "ceres_sprint";

    /// <summary>86, A Minute to Spare.</summary>
    public const string ZebesMinuteLeft = "zebes_minute_left";

    /// <summary>87, Ghost Hunt.</summary>
    public const string PhantoonUnder5Minutes = "phantoon_under_5m";

    /// <summary>88, Sinking Feeling.</summary>
    public const string Quicksand = "quicksand";

    /// <summary>89, Glass Breaker.</summary>
    public const string GlassTubeBroken = "glass_tube_broken";

    /// <summary>90, Field Notes.</summary>
    public const string EverySpecies = "every_species";

    /// <summary>91, Echo Chamber.</summary>
    public const string GoldenPiratesEchoes = "golden_pirates_echoes";

    /// <summary>92, Exorcism.</summary>
    public const string PhantoonUnder2Minutes = "phantoon_under_2m";

    /// <summary>93, Heavy Hitter.</summary>
    public const string KraidSupersOnly = "kraid_supers_only";

    /// <summary>94, Self-Made.</summary>
    public const string MotherBrainWithoutCharge = "mother_brain_without_charge";

    /// <summary>95, Living Weapon.</summary>
    public const string ScrewAttack5Kills = "screw_attack_5_kills";

    /// <summary>96, Drain the Tank.</summary>
    public const string DraygonQuick = "draygon_quick";

    /// <summary>97, Stand Your Ground.</summary>
    public const string StandUpGlitch = "stand_up_glitch";

    /// <summary>98, Well Stocked.</summary>
    public const string FiveTanksBeforeKraid = "five_tanks_before_kraid";

    /// <summary>99, Self-Reliant.</summary>
    public const string FinishedWithoutReserves = "finished_without_reserves";

    /// <summary>100, Flying Ace.</summary>
    public const string LongShinespark = "long_shinespark";
}
