namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Values of the old game the rooms' files are written from that the definitions the extractor reads no longer hold (cut with
/// the Classic game, #4764), typed here as the old definitions had them.
/// </summary>
internal sealed partial class RoomFileWriter
{
    /// <summary>For each enemy population that has one, how many kills clear its room (the old PlacedRoomEnemyPopulationDefinition's deathQuota).</summary>
    private static readonly Dictionary<string, int> DeathQuotas = new(StringComparer.Ordinal)
    {
        ["EastOcean"] = 10,
        ["CrateriaPowerBombs"] = 3,
        ["Terminator"] = 9,
        ["ParlorWhenZebesAwake"] = 16,
        ["PitWithMorphBallAndMissiles"] = 5,
        ["GauntletEntrance"] = 3,
        ["GreenPiratesShaft"] = 7,
        ["ClimbWhenZebesTimebombSet"] = 2,
        ["WestOcean"] = 7,
        ["PreBowling"] = 1,
        ["ClimbWhenZebesAwake"] = 11,
        ["BowlingAlleyPath"] = 6,
        ["GauntletEnergyTank"] = 1,
        ["CrabMaze"] = 8,
        ["ForgottenHighwayKagos"] = 2,
        ["PreMapFlyway"] = 1,
        ["LowerMushrooms"] = 4,
        ["BombTorizoWhenZebesTimebombSet"] = 4,
        ["CrateriaKihunter"] = 4,
        ["BrinstarPreMap"] = 4,
        ["SporeSpawnKihunters"] = 3,
        ["SporeSpawnFarming"] = 5,
        ["BetaPowerBomb"] = 3,
        ["WaterwayEnergyTank"] = 7,
        ["ConstructionZoneWhenZebesAwake"] = 2,
        ["BlueBrinstarEnergyTankWhenZebesAwake"] = 5,
        ["NoobBridge"] = 8,
        ["MorphBallWhenZebesAwake"] = 3,
        ["WarehouseZeela"] = 3,
        ["RedTower"] = 11,
        ["BigPink"] = 10,
        ["BelowSpazer"] = 1,
        ["PinkBrinstarPowerBombs"] = 2,
        ["GreenBrinstarFirefleas"] = 5,
        ["GreenBrinstarBeetoms"] = 4,
        ["EtecoonEnergyTank"] = 8,
        ["PinkBrinstarHoppers"] = 3,
        ["WarehouseEnergyTank"] = 4,
        ["WarehouseKihunter"] = 4,
        ["GreenBrinstarMainShaft"] = 7,
        ["SporeSpawnSuper"] = 1,
        ["EarlySupers"] = 10,
        ["RedBrinstarFirefleas"] = 8,
        ["GreenHillZone"] = 10,
        ["Dachora"] = 8,
        ["Hellway"] = 8,
        ["KraidEyeDoor"] = 1,
        ["Caterpillar"] = 5,
        ["MiniKraid"] = 4,
        ["SkreeBoost"] = 2,
        ["GrappleTutorial3"] = 6,
        ["PostCrocomireShaft"] = 4,
        ["MetalPirates"] = 2,
        ["AcidStatue"] = 4,
        ["PurpleFarming"] = 1,
        ["IceBeamGate"] = 4,
        ["RedKihunterShaft"] = 3,
        ["FastRipper"] = 6,
        ["FastPillarsSetup"] = 5,
        ["MickeyMouse"] = 5,
        ["FrogSpeedway"] = 6,
        ["RisingTide"] = 11,
        ["PostCrocomireFarming"] = 2,
        ["WorstRoomInTheGame"] = 11,
        ["DoubleChamber"] = 4,
        ["RedPirateShaft"] = 7,
        ["CrocomireSpeedway"] = 7,
        ["Plowerhouse"] = 9,
        ["LowerNorfairFireflea"] = 10,
        ["MagdolliteTunnel"] = 3,
        ["LavaDive"] = 6,
        ["CrocomireEscape"] = 6,
        ["LowerNorfairSpringBallMaze"] = 5,
        ["GreenBubblesMissiles"] = 1,
        ["Amphitheatre"] = 9,
        ["CathedralEntrance"] = 6,
        ["MainHall"] = 5,
        ["PostCrocomireJump"] = 4,
        ["CrumbleShaft"] = 6,
        ["Wasteland"] = 4,
        ["AcidSnakesTunnel"] = 3,
        ["HiJumpEnergyTank"] = 1,
        ["BubbleMountain"] = 8,
        ["IceBeamAcid"] = 3,
        ["IceBeamTutorial"] = 1,
        ["PostCrocomireMissile"] = 3,
        ["Cathedral"] = 7,
        ["NorfairReserveTank"] = 6,
        ["GrappleTutorial2"] = 3,
        ["IceBeamSnake"] = 7,
        ["SpikyPlatformsTunnel"] = 2,
        ["LowerNorfairFarming"] = 11,
        ["SingleChamber"] = 4,
        ["SpeedBoosterHall"] = 5,
        ["BatCave"] = 4,
        ["KronicBoost"] = 4,
        ["BusinessCenter"] = 6,
        ["ThreeMusketeers"] = 3,
        ["Volcano"] = 10,
        ["UpperNorfairFarming"] = 2,
        ["SpongeBathWhenAreaBossDead"] = 1,
        ["WreckedShipEnergyTankWhenAreaBossDead"] = 2,
        ["WreckedShipMainShaftDefault"] = 3,
        ["AtticWhenAreaBossDead"] = 8,
        ["BasementWhenAreaBossDead"] = 5,
        ["BowlingAlleyWhenAreaBossDead"] = 2,
        ["WreckedShipMapDefault"] = 1,
        ["BasementDefault"] = 2,
        ["AssemblyLineWhenAreaBossDead"] = 3,
        ["AtticDefault"] = 10,
        ["WreckedShipEastSuperDefault"] = 7,
        ["WreckedShipSaveDefault"] = 1,
        ["WreckedShipEastSuperWhenAreaBossDead"] = 4,
        ["WreckedShipMainShaftWhenAreaBossDead"] = 4,
        ["MtEverest"] = 9,
        ["HalfieClimb"] = 6,
        ["WateringHole"] = 3,
        ["CrabShaft"] = 4,
        ["MaridiaElevator"] = 7,
        ["Colosseum"] = 8,
        ["BotwoonEnergyTank"] = 10,
        ["PlasmaBeachQuicksand"] = 3,
        ["BotwoonQuicksand"] = 9,
        ["Shaktool"] = 3,
        ["Aqueduct"] = 5,
        ["RedFish"] = 4,
        ["Plasma"] = 6,
        ["Pants"] = 7,
        ["EastTunnel"] = 3,
        ["MamaTurtle"] = 1,
        ["CrabTunnel"] = 6,
        ["NorthwestMaridiaBug"] = 7,
        ["PseudoPlasmaSpark"] = 9,
        ["WestSandHallTunnel"] = 1,
        ["PlasmaTutorial"] = 6,
        ["ThreadTheNeedle"] = 15,
        ["PlasmaSpark"] = 11,
        ["Toilet"] = 3,
        ["WestSandHall"] = 3,
        ["EastSandHall"] = 3,
        ["WestAqueductQuicksand"] = 7,
        ["EastAqueductQuicksand"] = 6,
        ["Butterfly"] = 3,
        ["BotwoonHallway"] = 7,
        ["EastPants"] = 5,
        ["BelowBotwoonEnergyTank"] = 6,
        ["Kassiuz"] = 7,
        ["CrabHole"] = 4,
        ["Botwoon"] = 1,
        ["MainStreet"] = 12,
        ["BugSandHole"] = 1,
        ["WestCactusAlley"] = 4,
        ["EastCactusAlley"] = 6,
        ["FishTank"] = 8,
        ["TourianEscape4"] = 13,
        ["Metroids1Default"] = 4,
        ["BlueHopper"] = 2,
        ["Metroids2Default"] = 2,
        ["Metroids4Default"] = 3,
        ["TourianEscape2"] = 2,
        ["TourianEscape3"] = 7,
        ["Metroids3Default"] = 3,
    };

    /// <summary>The lowest the view's top goes in Spore Spawn's room until it dies (SporeSpawnArenaDefinitions.LowestCameraY).</summary>
    private const int SporeSpawnLowestCameraY = 464;

    /// <summary>Where Crocomire's skeleton lies in a room where it has been beaten (CrocomireArenaDefinitions.CorpsePosition).</summary>
    private static readonly (int X, int Y) CrocomireCorpse = (576, 144);

    /// <summary>The screens Kraid's room has as it is set up, and once Kraid has grown, with each one's state (KraidCameraDefinitions).</summary>
    private static class KraidScrolls
    {
        internal static readonly (( int X, int Y) Screen, string State)[] Initial =
            [((0, 0), "Closed"), ((1, 0), "Closed"), ((0, 1), "OpenAlignedToTop"), ((1, 1), "Closed")];

        internal static readonly Dictionary<(int X, int Y), string> Grown = new()
        {
            [(0, 0)] = "Open", [(1, 0)] = "Open", [(0, 1)] = "OpenAlignedToTop", [(1, 1)] = "OpenAlignedToTop",
        };
    }

    /// <summary>The screens Botwoon's wall opens to the view as it begins to fall.</summary>
    private static readonly (int X, int Y)[] BotwoonOpenedScreens = [(0, 0), (1, 0)];

    /// <summary>The screens the Wrecked Ship's Chozo statue opens and shuts as it takes Samus and frees her (ChozoStatueRoomDefinitions).</summary>
    private static class ChozoStatueScreens
    {
        internal static readonly (int X, int Y)[] WakingOpen = [(1, 1), (2, 1)];
        internal static readonly (int X, int Y)[] WakingTopAligned = [(1, 2), (2, 2)];
        internal static readonly (int X, int Y)[] ReleaseClosed = [(0, 1), (1, 1), (2, 1), (3, 1), (4, 1)];
        internal static readonly (int X, int Y)[] ReleaseClosedLast = [(2, 2)];
        internal static readonly (int X, int Y)[] ReleaseTopAligned = [(1, 2)];
    }

    /// <summary>The screens the baby Metroid shuts to the view as it wakes (BabyMetroidFightDefinitions.ClosingScreens).</summary>
    private static readonly (int X, int Y)[] BabyMetroidClosingScreens = [(1, 0), (3, 0)];

    /// <summary>The ring of the directions Mother Brain's turrets point in, as their files number them.</summary>
    private static readonly string[] TurretWays = ["Left", "DownLeft", "Down", "DownRight", "Right", "UpRight", "Up", "UpLeft"];

    /// <summary>The turrets of Mother Brain's room: each one's place, the way it starts pointing, and the ends of its sweep.</summary>
    private static readonly (int X, int Y, string Starts, string First, string Last)[] MotherBrainTurrets =
    [
        (920, 48, "DownRight", "DownLeft", "DownRight"),
        (840, 64, "Right", "Down", "Right"),
        (808, 64, "Down", "Left", "Down"),
        (728, 48, "DownRight", "DownLeft", "DownRight"),
        (648, 64, "Right", "DownLeft", "Right"),
        (616, 64, "Down", "Left", "DownRight"),
        (536, 48, "DownRight", "DownLeft", "DownRight"),
        (456, 64, "Right", "Down", "Right"),
        (424, 64, "Down", "Left", "Down"),
        (344, 48, "DownRight", "DownLeft", "DownRight"),
        (264, 64, "Right", "DownLeft", "Right"),
        (232, 64, "DownLeft", "Left", "DownRight"),
    ];

    /// <summary>The screen the view is shut into as Mother Brain holds Samus (MotherBrainFightDefinitions.ArenaClosedScreen).</summary>
    private static readonly (int X, int Y) MotherBrainArenaClosedScreen = (1, 0);

    /// <summary>The colour effects Mother Brain's death starts for the escape.</summary>
    private static readonly string[] MotherBrainEscapeFlashes =
        ["TourianShutterRedFlashing", "TourianBackgroundRedFlashing", "TourianGeneralLevelRedFlashing", "TourianRedFlashingArkanoidBlocksAndRedOrbs"];

    /// <summary>How tall Mother Brain's way out is, in blocks.</summary>
    private const int MotherBrainEscapeDoorBlocks = 4;
}
