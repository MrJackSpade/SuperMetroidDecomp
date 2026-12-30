using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Animals;
using SuperMetroid.Core.Enemies.Atomic;
using SuperMetroid.Core.Enemies.Boulder;
using SuperMetroid.Core.Enemies.Boyon;
using SuperMetroid.Core.Enemies.Bull;
using SuperMetroid.Core.Enemies.Cacatac;
using SuperMetroid.Core.Enemies.Choot;
using SuperMetroid.Core.Enemies.Chozo;
using SuperMetroid.Core.Enemies.Corpses;
using SuperMetroid.Core.Enemies.Crawlers;
using SuperMetroid.Core.Enemies.Dragon;
using SuperMetroid.Core.Enemies.Elevator;
using SuperMetroid.Core.Enemies.Evir;
using SuperMetroid.Core.Enemies.FaceBlocks;
using SuperMetroid.Core.Enemies.Fireflea;
using SuperMetroid.Core.Enemies.FuneNamihe;
using SuperMetroid.Core.Enemies.Hibashi;
using SuperMetroid.Core.Enemies.Hoppers;
using SuperMetroid.Core.Enemies.Kago;
using SuperMetroid.Core.Enemies.KiHunters;
using SuperMetroid.Core.Enemies.Kzan;
using SuperMetroid.Core.Enemies.Magdollite;
using SuperMetroid.Core.Enemies.MamaTurtles;
using SuperMetroid.Core.Enemies.Metroids;
using SuperMetroid.Core.Enemies.MorphBallEye;
using SuperMetroid.Core.Enemies.Nuclear;
using SuperMetroid.Core.Enemies.Owtch;
using SuperMetroid.Core.Enemies.PipeBugs;
using SuperMetroid.Core.Enemies.Platforms;
using SuperMetroid.Core.Enemies.Powamp;
using SuperMetroid.Core.Enemies.Puyo;
using SuperMetroid.Core.Enemies.Ripper;
using SuperMetroid.Core.Enemies.Sbug;
using SuperMetroid.Core.Enemies.Shaktool;
using SuperMetroid.Core.Enemies.Shutters;
using SuperMetroid.Core.Enemies.Skultera;
using SuperMetroid.Core.Enemies.SpacePirates;
using SuperMetroid.Core.Enemies.Sparks;
using SuperMetroid.Core.Enemies.Waver;
using SuperMetroid.Core.Enemies.WorkRobots;
using SuperMetroid.Core.Enemies.YappingMaws;
using SuperMetroid.Core.Enemies.Yard;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How each kind of enemy the old code places becomes something placed in a room (#5821).
/// </summary>
/// <remarks>
/// The old code places every part of an enemy as an enemy of its own: a Dragon and its wings, a Ki-Hunter and its wings,
/// each link of Shaktool. In the new project each of those is one thing, so a rule here answers for a whole enemy from the one
/// placement that leads it and says nothing for its other parts.
/// <para>
/// A rule is given a placement, where it comes in its room's list, and the whole list. It gives back what to place, or null
/// for a part that something else answers for. A setting is written only where it is not what the thing's own class or scene
/// already gives it, as a room's file says only what the room sets.
/// </para>
/// </remarks>
internal sealed partial class RoomFileWriter
{
    /// <summary>The definition of the elevator; the room's writer tells each one the blocks it rests on.</summary>
    internal const string ElevatorDefinition = "objects/elevator.json";

    /// <summary>
    /// Each boss the old code places: its definition, the name its defeat is recorded under, and what its placement sets.
    /// The terrain patches named in <see cref="BeatenPatches"/> are the room's layout's to hold.
    /// </summary>
    internal static readonly IReadOnlyDictionary<EnemyDefinitionId, (string Definition, string Beaten, (string Key, object Value)[] Settings)> Bosses =
        new Dictionary<EnemyDefinitionId, (string, string, (string, object)[])>
        {
            [EnemyDefinitionId.Kraid] = ("bosses/kraid.json", "kraid",
                [("fight_music", "kraid_and_phantoon_battle"), ("victory_music", "elevator"), ("group", "kraid"), .. KraidsRoom()]),
            [EnemyDefinitionId.Crocomire] = ("bosses/crocomire.json", "crocomire",
                [("fight_music", "kraid_and_phantoon_battle"), ("tension_music", "boss_room_tension")]),
            [EnemyDefinitionId.PhantoonBody] = ("bosses/phantoon.json", "phantoon",
                [("fight_music", "kraid_and_phantoon_battle"), ("victory_music", "elevator")]),
            [EnemyDefinitionId.DraygonBody] = ("bosses/draygon.json", "draygon",
                [("victory_music", "elevator"), ("group", "draygon")]),
            [EnemyDefinitionId.Ridley] = ("bosses/ridley.json", "ridley",
                [("fight_music", "ridley_and_draygon_battle"), ("victory_music", "elevator")]),
            [EnemyDefinitionId.SporeSpawn] = ("bosses/spore_spawn.json", "spore_spawn", []),
            // Its room says what the things told when its wall falls are told.
            [EnemyDefinitionId.Botwoon] = ("bosses/botwoon.json", "botwoon", [("victory_music", "elevator"), ("wall_falls_message", "open")]),
            [EnemyDefinitionId.BombTorizo] = ("bosses/bomb_torizo.json", "bomb_torizo",
                [("awakening_music", "torizo_awakening"), ("fight_music", "ridley_and_draygon_battle"), ("victory_music", "elevator")]),
            // The golden Torizo is the Torizo's scene read from a data file of its own. Its room says, in its pixels, the corner
            // Samus is right of and below as it wakes, and how far down the room it comes to rest.
            [EnemyDefinitionId.GoldenTorizo] = ("bosses/golden_torizo.json", "golden_torizo",
                [("awakening_music", "torizo_awakening"), ("fight_music", "ridley_and_draygon_battle"), ("victory_music", "elevator"),
                    ("wake_corner", RoomJson.Numbers(368, 320)), ("floor_y", 375)]),
            // Her room says how many updates a push of hers leaves Samus unhittable and knocks her back for, and, in its pixels,
            // where her body stands before it rises, how far down the room it has risen to, and where the way out is.
            [EnemyDefinitionId.MotherBrainBody] = ("bosses/mother_brain.json", "mother_brain",
                [("fight_music", "mother_brain_battle"), ("group", "mother_brain"),
                    ("push_unhittable_updates", 96), ("push_knockback_updates", 5), ("standing_place", RoomJson.Numbers(59, 279)), ("risen_y", 188),
                    ("escape_door_place", RoomJson.Numbers(16, 128))]),
        };

    /// <summary>
    /// What Kraid's room says of Kraid's places in it, in the room's pixels: what the things told when it has grown are told, where
    /// it waits under the floor, how far down the room it has risen to at first, stands at its full height and has sunk away, and
    /// how far across the room its lunge carries it and its second walk starts from. What is left of it in a room where it has
    /// been beaten is told the same.
    /// </summary>
    internal static (string Key, object Value)[] KraidsRoom() =>
    [
        ("grown_message", "open"), ("rise_start", RoomJson.Numbers(176, 592)), ("risen_y", 457), ("grown_y", 296), ("sunk_y", 608),
        ("lunge_reach_x", 92), ("second_phase_start_x", 288),
    ];

    /// <summary>
    /// The terrain patches a boss's room keeps once the boss is beaten: what its death did to the room. Kraid's
    /// ceiling_fill_clear takes away the pieces the asset extractor fills into its ceiling's gap with the rest (#4390).
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, string[]> BeatenPatches = new Dictionary<string, string[]>
    {
        ["crocomire"] = ["bridge_collapsed", "spike_wall_open"],
        ["spore_spawn"] = ["ceiling_open"],
        ["botwoon"] = ["wall_down"],
        ["kraid"] = ["ceiling_clear", "ceiling_fill_clear", "spikes_clear"],
        ["mother_brain"] = ["glass_cleared", "ceiling_clear", "sealed_wall_1", "sealed_wall_2",
            .. Enumerable.Range(1, 9).Select(tube => $"tube_gone_{tube}"), "escape_door"],
    };

    /// <summary>
    /// The four that follow a Gamet's leader, in the order a room lists them: how far each spreads below where the five stop
    /// rising, and how long after that it flies.
    /// </summary>
    internal static readonly (int Spread, int After)[] GametFollowers = [(-16, 96), (-32, 88), (16, 112), (32, 120)];

    /// <summary>
    /// What a list of the old code's placements places, each with where its placement comes in the list. A kind no rule places is
    /// counted in <see cref="RoomContext.Unplaced"/>.
    /// </summary>
    /// <param name="population">The list.</param>
    /// <param name="context">What the room says, and where the kinds no rule places are counted.</param>
    /// <returns>What is placed, in the list's order, each with its placement's place in the list.</returns>
    /// <exception cref="InvalidDataException">A placement is placed nowhere and its rule gives it no place.</exception>
    internal static List<(int Index, Placed Placed)> PlaceEnemies(RoomEnemyPopulationDefinition population, RoomContext context)
    {
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(context);
        RoomEnemyPlacement[] listed = population.Placements.ToArray();
        var placed = new List<(int, Placed)>();
        for (int index = 0; index < listed.Length; index++)
        {
            RoomEnemyPlacement p = listed[index];
            if (!EnemyRules.Rules.TryGetValue(p.DefinitionId, out EnemyRules.Rule? rule))
            {
                string kind = p.DefinitionId.ToString();
                context.Unplaced[kind] = context.Unplaced.GetValueOrDefault(kind) + 1;
                continue;
            }

            Placed? result = rule(p, index, listed);
            if (result is null)
                continue;
            if (result.At is null)
                result.At = EnemyRules.PlacedAt(p) ?? throw new InvalidDataException($"The {p.DefinitionId} is placed nowhere, and its rule gives it no place.");
            if (result.Enemy)
            {
                if (p.Processing.HasFlag(EnemyProcessing.OffScreen))
                    EnemyRules.Set(result, "always_active", true, EnemyRules.SceneAlwaysActive.Contains(result.Definition!));
                if (p.Presence.HasFlag(EnemyPresence.RespawnsIfKilled))
                    EnemyRules.Set(result, "respawns_when_killed", true, EnemyRules.SceneRespawns.Contains(result.Definition!));
            }

            placed.Add((index, result));
        }

        return placed;
    }

    /// <summary>The rules that place the old code's enemies, and what they share.</summary>
    private static class EnemyRules
    {
        /// <summary>A rule: what a placement places, given where it comes in its list and the whole list; null for a part another answers for.</summary>
        internal delegate Placed? Rule(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed);

        /// <summary>The definitions whose scene has every one of them always active, so that a placement's saying so says nothing.</summary>
        internal static readonly HashSet<string> SceneAlwaysActive = ["enemies/gamet.json"];

        /// <summary>The definitions whose scene has every one of them come back once killed, so that a placement's saying so says nothing.</summary>
        internal static readonly HashSet<string> SceneRespawns =
            ["enemies/gamet.json", "enemies/geega.json", "enemies/zeb.json", "enemies/zebbo.json", "bosses/kraid_nail.json", "bosses/kraid_second_nail.json"];

        /// <summary>How fast a pirate's laser flies, in pixels an update.</summary>
        private static readonly IReadOnlyDictionary<PirateLaserSpeed, int> LaserSpeeds = new Dictionary<PirateLaserSpeed, int>
        {
            [PirateLaserSpeed.Slow] = 2,
            [PirateLaserSpeed.Fast] = 4,
        };

        /// <summary>
        /// Where each trapped Etecoon starts, the way it faces and how fast it runs, by what it does: the old code keeps these
        /// with the Etecoon, not with the room.
        /// </summary>
        private static readonly IReadOnlyDictionary<EscapeEtecoonRole, ((int X, int Y) At, string Way, double Speed)> EscapeEtecoons =
            new Dictionary<EscapeEtecoonRole, ((int, int), string, double)>
            {
                [EscapeEtecoonRole.LeftWalker] = ((128, 200), "left", 2.0),
                [EscapeEtecoonRole.RightWalker] = ((160, 200), "right", 2.5),
                [EscapeEtecoonRole.WaitForEscapeEvent] = ((232, 200), "right", 2.0),
            };

        /// <summary>
        /// Where a boss stands that the old code moves as it sets it up, whatever its room's list says: the Golden Torizo starts
        /// high above the floor it drops to.
        /// </summary>
        private static readonly IReadOnlyDictionary<EnemyDefinitionId, (int X, int Y)> BossStarts = new Dictionary<EnemyDefinitionId, (int, int)>
        {
            [EnemyDefinitionId.GoldenTorizo] = (424, 144),
        };

        /// <summary>How far above where the old code places it the gunship's top half rests, in pixels.</summary>
        private const int GunshipTopRaise = 25;

        /// <summary>The places Rinkas form at in Mother Brain's room, in the order they are looked through.</summary>
        private static readonly (RinkaSpawnPoint Point, int X, int Y)[] RinkaPlaces =
        [
            (RinkaSpawnPoint.FarRightUpper, 999, 38), (RinkaSpawnPoint.FarRightLower, 999, 166),
            (RinkaSpawnPoint.RightUpper, 823, 54), (RinkaSpawnPoint.RightLower, 823, 166),
            (RinkaSpawnPoint.CentreUpper, 631, 28), (RinkaSpawnPoint.CentreLower, 631, 182),
            (RinkaSpawnPoint.LeftUpper, 439, 54), (RinkaSpawnPoint.LeftLower, 439, 166),
            (RinkaSpawnPoint.FarLeftUpper, 247, 28), (RinkaSpawnPoint.FarLeftLower, 247, 182),
            (RinkaSpawnPoint.Leftmost, 128, 168),
        ];

        /// <summary>The fractions of a step an angular speed is counted in (<see cref="AngularSpeed.FractionsOfStep"/>).</summary>
        private const double AngularFractionsPerStep = 256;

        /// <summary>Where one of Kraid's nails that starts from the far left of his room waits, in the room's pixels.</summary>
        private static readonly (int X, int Y) KraidNailFarLeftStart = (50, 240);

        /// <summary>How far across its room the giant Metroid's arena starts, in pixels.</summary>
        internal const int BabyMetroidArenaLeft = 512;

        /// <summary>
        /// The Sidehopper the giant Metroid feeds on, in its room's pixels: it starts to hop once the view's left edge is left of
        /// the first; left of the second it hops through open air above a level floor, and right of it over the room's terrain; and
        /// where it stands alive as its room is set up. Then how far its body reaches up and down from its middle while it lives,
        /// and where its dust rises from, from its middle, in pixels.
        /// </summary>
        private const int DeadSidehopperWakesWhenViewLeftOf = 513;
        private const int DeadSidehopperTerrainFrom = 544;
        private static readonly (int X, int Y) DeadSidehopperStartPlace = (488, 184);
        private const int DeadSidehopperLivingHalfHeight = 21;
        private static readonly (int X, int Y) DeadSidehopperDustFrom = (-14, 16);

        /// <summary>Each kind of enemy the old code places, and the rule that places it.</summary>
        internal static readonly IReadOnlyDictionary<EnemyDefinitionId, Rule> Rules = Made();

        /// <summary>The rules, by kind.</summary>
        private static Dictionary<EnemyDefinitionId, Rule> Made()
        {
            var rules = new Dictionary<EnemyDefinitionId, Rule>();
            void Register(Rule rule, params EnemyDefinitionId[] kinds)
            {
                foreach (EnemyDefinitionId kind in kinds)
                    rules[kind] = rule;
            }

            foreach ((EnemyDefinitionId kind, string definition) in new (EnemyDefinitionId, string)[]
            {
                (EnemyDefinitionId.Alcoon, "enemies/alcoon.json"), (EnemyDefinitionId.Beetom, "enemies/beetom.json"),
                (EnemyDefinitionId.Mochtroid, "enemies/mochtroid.json"), (EnemyDefinitionId.Rio, "enemies/rio.json"),
                (EnemyDefinitionId.Zoa, "enemies/zoa.json"), (EnemyDefinitionId.Polyp, "enemies/polyp.json"),
                (EnemyDefinitionId.Oum, "enemies/oum.json"), (EnemyDefinitionId.MamaTurtle, "enemies/mama_turtle.json"),
                (EnemyDefinitionId.Coven, "enemies/covern.json"),
                // Several kinds share these scenes, each with a data file of its own.
                (EnemyDefinitionId.Skree, "enemies/skree.json"), (EnemyDefinitionId.Metaree, "enemies/metaree.json"),
                (EnemyDefinitionId.Mellow, "enemies/mellow.json"), (EnemyDefinitionId.Mella, "enemies/mella.json"),
                (EnemyDefinitionId.MaridiaFly, "enemies/maridia_fly.json"),
                (EnemyDefinitionId.FakeKraid, "enemies/fake_kraid.json"),
            })
            {
                rules[kind] = Plain(definition);
            }

            // Parts another placement answers for.
            Register(Part,
                EnemyDefinitionId.KihunterGreenWings, EnemyDefinitionId.KihunterRedWings, EnemyDefinitionId.KihunterYellowWings,
                EnemyDefinitionId.KzanBottom, EnemyDefinitionId.EvirProjectile, EnemyDefinitionId.CrocomireTongue, EnemyDefinitionId.KraidArm,
                EnemyDefinitionId.KraidFoot, EnemyDefinitionId.PhantoonEye, EnemyDefinitionId.PhantoonMouth, EnemyDefinitionId.PhantoonTentacles,
                EnemyDefinitionId.DraygonArms, EnemyDefinitionId.DraygonEye, EnemyDefinitionId.DraygonTail, EnemyDefinitionId.MotherBrainHead,
                EnemyDefinitionId.ShipBottomEntrance);

            Register(Crawler,
                EnemyDefinitionId.Zoomer, EnemyDefinitionId.ArmoredZoomer, EnemyDefinitionId.OrangeZoomer, EnemyDefinitionId.Zeela,
                EnemyDefinitionId.Sova, EnemyDefinitionId.Sciser, EnemyDefinitionId.Zero, EnemyDefinitionId.Viola);
            Register(Yard, EnemyDefinitionId.Yard);
            Register(Atomic, EnemyDefinitionId.Atomic);
            Register(BabyTurtle, EnemyDefinitionId.BabyTurtle);
            Register(Boulder, EnemyDefinitionId.Boulder);
            Register(Boyon, EnemyDefinitionId.Boyon);
            Register(Bull, EnemyDefinitionId.Bull);
            Register(Cacatac, EnemyDefinitionId.Cacatac);
            Register(Choot, EnemyDefinitionId.Choot);
            Register(Corpse, EnemyDefinitionId.CorpseZoomer, EnemyDefinitionId.CorpseRipper, EnemyDefinitionId.CorpseSkree);
            Register(Hopper,
                EnemyDefinitionId.Dessgeega, EnemyDefinitionId.DessgeegaLarge, EnemyDefinitionId.Sidehopper, EnemyDefinitionId.SidehopperLarge,
                EnemyDefinitionId.SidehopperTourian);
            Register(Dragon, EnemyDefinitionId.Dragon);
            Register(Evir, EnemyDefinitionId.Evir);
            Register(FaceBlock, EnemyDefinitionId.FaceBlock);
            Register(Fireflea, EnemyDefinitionId.Fireflea);
            Register(Fune, EnemyDefinitionId.Fune);
            Register(Namihe, EnemyDefinitionId.Namihe);
            Register(Gamet, EnemyDefinitionId.Gamet);
            Register(Geega, EnemyDefinitionId.Geega);
            Register(PipeBug, EnemyDefinitionId.Zeb, EnemyDefinitionId.Zebbo);
            Register(Swooper, EnemyDefinitionId.Geruta, EnemyDefinitionId.Holtz);
            Register(Squeept, EnemyDefinitionId.Squeept);
            Register(Ripper, EnemyDefinitionId.Ripper, EnemyDefinitionId.JetRipper);
            Register(GrappleRipper, EnemyDefinitionId.GrappleRipper);
            Register(Hibashi, EnemyDefinitionId.Hibashi);
            Register(Kago, EnemyDefinitionId.Kago);
            Register(Shutter, EnemyDefinitionId.Kamer, EnemyDefinitionId.ShutterShootable, EnemyDefinitionId.ShutterDestroyable);
            Register(GrowingShutter, EnemyDefinitionId.ShutterGrowing);
            Register(KiHunter, EnemyDefinitionId.KihunterGreen, EnemyDefinitionId.KihunterRed, EnemyDefinitionId.KihunterYellow);
            Register(Kzan, EnemyDefinitionId.KzanTop);
            Register(Magdollite, EnemyDefinitionId.Magdollite);
            Register(Metroid, EnemyDefinitionId.Metroid);
            Register(Multiviola, EnemyDefinitionId.Multiviola);
            Register(NuclearWaffle, EnemyDefinitionId.NuclearWaffle);
            Register(Owtch, EnemyDefinitionId.Owtch);
            Register(WalkingPirate,
                EnemyDefinitionId.PirateGoldWalking, EnemyDefinitionId.PirateGreenWalking, EnemyDefinitionId.PirateGreyWalking,
                EnemyDefinitionId.PirateMagentaWalking, EnemyDefinitionId.PirateRedWalking, EnemyDefinitionId.PirateSilverWalking);
            Register(WallPirate,
                EnemyDefinitionId.PirateGoldWall, EnemyDefinitionId.PirateGreyWall, EnemyDefinitionId.PirateMagentaWall,
                EnemyDefinitionId.PirateSilverWall);
            Register(NinjaPirate, EnemyDefinitionId.PirateGoldNinja, EnemyDefinitionId.PirateSilverNinja);
            Register(Powamp, EnemyDefinitionId.Powamp);
            Register(Puyo, EnemyDefinitionId.Puyo);
            Register(Sbug, EnemyDefinitionId.Sbug);
            Register(Shaktool, EnemyDefinitionId.Shaktool);
            Register(Skultera, EnemyDefinitionId.Skultera);
            Register(Spark, EnemyDefinitionId.Spark);
            Register(Tripper, EnemyDefinitionId.Tripper, EnemyDefinitionId.SuspensorPlatform);
            Register(Waver, EnemyDefinitionId.Waver);
            Register(WorkRobot, EnemyDefinitionId.WorkRobot, EnemyDefinitionId.UnpoweredWorkRobot);
            Register(YappingMaw, EnemyDefinitionId.YappingMaw);
            Register(Steam, EnemyDefinitionId.SteamVent);
            Register(Elevator, EnemyDefinitionId.Elevator);
            Register(CeresDoor, EnemyDefinitionId.CeresDoor);
            Register(Etecoon, EnemyDefinitionId.Etecoon);
            Register(EscapeEtecoon, EnemyDefinitionId.EtecoonEscape);
            Register(Dachora, EnemyDefinitionId.Dachora);
            Register(EscapeDachora, EnemyDefinitionId.DachoraEscape);

            rules[EnemyDefinitionId.KraidLintTop] = KraidLint("Top");
            rules[EnemyDefinitionId.KraidLintMiddle] = KraidLint("Middle");
            rules[EnemyDefinitionId.KraidLintBottom] = KraidLint("Bottom");
            rules[EnemyDefinitionId.KraidFirstNail] = KraidNail(1, "bosses/kraid_nail.json");
            rules[EnemyDefinitionId.KraidSecondNail] = KraidNail(2, "bosses/kraid_second_nail.json");

            foreach (EnemyDefinitionId kind in Bosses.Keys)
                rules[kind] = Boss(kind);

            // The crack is the glass tube's own; the pictures of the Tourian statue belong to its room's sequence.
            Register(Part, EnemyDefinitionId.NoobTubeCrack, EnemyDefinitionId.TourianStatue);

            Register(CeresElevatorRoomWall, EnemyDefinitionId.CeresElevatorRoomWall);
            Register(CeresElevatorDoor, EnemyDefinitionId.CeresElevatorDoor);
            Register(CeresRidleyRoomDoor, EnemyDefinitionId.CeresRidleyRoomDoor);
            Register(CeresRidley, EnemyDefinitionId.RidleyCeres);
            Register(Gunship, EnemyDefinitionId.ShipTop);
            Register(MorphBallEye, EnemyDefinitionId.MorphBallEye);
            Register(Rinka, EnemyDefinitionId.Rinka);
            Register(Zebetite, EnemyDefinitionId.Zebetite);
            Register(BabyMetroid, EnemyDefinitionId.BabyMetroid);
            Register(DeadSidehopper, EnemyDefinitionId.CorpseSidehopper);
            Register(DeadTorizo, EnemyDefinitionId.CorpseTorizo);
            Register(ChozoStatue, EnemyDefinitionId.Chozo);
            return rules;
        }

        /// <summary>Where a placement places its enemy, in pixels of its room; null for one its species' setup places.</summary>
        /// <param name="p">The placement.</param>
        /// <remarks>A place off the room, as Draygon's, is held wrapped and is read back signed.</remarks>
        internal static (int X, int Y)? PlacedAt(RoomEnemyPlacement p) =>
            p.Placing is EnemyPlacedAt at ? ((int)unchecked((short)at.Position.X), (int)unchecked((short)at.Position.Y)) : null;

        /// <summary>Sets a setting of a thing, unless it is what the thing's class or scene gives it already, which the room's file leaves out.</summary>
        /// <param name="placed">The thing.</param>
        /// <param name="key">The setting.</param>
        /// <param name="value">Its value.</param>
        /// <param name="byDefault">What the thing's class or scene gives it.</param>
        internal static void Set(Placed placed, string key, object value, object byDefault)
        {
            if (!RoomJson.Alike(value, byDefault))
                placed.Settings[key] = value;
        }

        /// <summary>An enemy made from a definition.</summary>
        private static Placed Enemy(string definition, string name) => Placed.Of(definition, name);

        /// <summary>Something made from a definition that is no enemy.</summary>
        private static Placed Thing(string definition, string name)
        {
            Placed placed = Placed.Of(definition, name);
            placed.Enemy = false;
            return placed;
        }

        /// <summary>The settings a placement tells its species, as the kind the rule reads.</summary>
        /// <exception cref="InvalidDataException">They are of another kind.</exception>
        private static T Settings<T>(RoomEnemyPlacement p) where T : EnemySpawnSettings =>
            p.SpawnSettings as T ?? throw new InvalidDataException($"The {p.DefinitionId}'s settings are a {p.SpawnSettings.GetType().Name}, not a {typeof(T).Name}.");

        /// <summary>
        /// One of the old code's fixed-point numbers, as a plain number written as a real number, as the setting it gives is one.
        /// </summary>
        private static double Number(SignedEightEight value) => (double)value.Pixels;

        /// <inheritdoc cref="Number(SignedEightEight)"/>
        private static double Number(SignedSixteenSixteen value) => (double)value.Pixels;

        /// <summary>An angle in whole steps of a turn: <c>RotationAngle.FromSteps(80)</c> is 80.</summary>
        private static int Whole(RotationAngle angle) => angle.RawValue / RotationAngle.FractionsPerStep;

        /// <summary>An angle of the trigonometry tables, in its own steps: <c>new TrigonometryAngle(14)</c> is 14.</summary>
        private static int Whole(TrigonometryAngle angle) => angle.RawValue;

        /// <summary>A way faced, as the room's file names it.</summary>
        private static string FacingName(HorizontalDirection way) => way == HorizontalDirection.Right ? "right" : "left";

        /// <summary>A rule for an enemy its placement tells nothing: its definition.</summary>
        private static Rule Plain(string definition) => (p, _, _) => Enemy(definition, p.DefinitionId.ToString());

        /// <summary>A part of an enemy that another placement answers for.</summary>
        private static Placed? Part(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed) => null;

        /// <summary>The placement of a kind that goes with the one at <paramref name="index"/>: the nearest in the list at the same place.</summary>
        /// <param name="listed">The list.</param>
        /// <param name="index">Where the one it goes with comes in the list.</param>
        /// <param name="kind">The kind, for the error.</param>
        /// <param name="isKind">Whether a placement is of the kind.</param>
        /// <exception cref="InvalidDataException">None is.</exception>
        private static RoomEnemyPlacement Beside(IReadOnlyList<RoomEnemyPlacement> listed, int index, string kind, Func<RoomEnemyPlacement, bool> isKind)
        {
            (int X, int Y)? at = PlacedAt(listed[index]);
            for (int distance = 1; distance < listed.Count; distance++)
            {
                foreach (int other in new[] { index + distance, index - distance })
                {
                    if (other >= 0 && other < listed.Count && PlacedAt(listed[other]) == at && isKind(listed[other]))
                        return listed[other];
                }
            }

            throw new InvalidDataException($"Nothing of kind {kind} is placed with the {listed[index].DefinitionId} at {at}.");
        }

        /// <summary>One of the spikes of Kraid's belly: its height on Kraid, how far left it comes out, and when it first does.</summary>
        /// <param name="part">Top, Middle or Bottom.</param>
        private static Rule KraidLint(string part) => (p, _, _) =>
        {
            (int height, int emergeOffset, int initialDelay) = KraidLintPart(part);
            Placed placed = Enemy("bosses/kraid_lint.json", p.DefinitionId.ToString());
            Set(placed, "height", height, 0);
            Set(placed, "emerge_offset", emergeOffset, 0);
            Set(placed, "initial_delay", initialDelay, 64);
            // A touch of Kraid's arm sets off the lowest.
            Set(placed, "fires_when_arm_touched", part == "Bottom", false);
            // Kraid finds his spikes, and they him, by their group.
            Set(placed, "group", "kraid", "");
            placed.UntilBeaten = "kraid";
            return placed;
        };

        /// <summary>A spike of Kraid's belly, by part: its height on Kraid, how far left it comes out, and when it first does.</summary>
        /// <param name="part">Top, Middle or Bottom.</param>
        /// <remarks>Typed as the old KraidLintDefinitions had them, which the definitions the extractor reads no longer hold (#4764).</remarks>
        private static (int Height, int EmergeOffset, int InitialDelay) KraidLintPart(string part) => part switch
        {
            "Top" => (-20, 0, 288),
            "Middle" => (46, -16, 160),
            "Bottom" => (112, -16, 64),
            _ => throw new InvalidDataException($"Kraid has no {part} spike."),
        };

        /// <summary>One of Kraid's two nails: each waits one launch delay longer than the one before it.</summary>
        /// <param name="order">1 for the first, 2 for the second.</param>
        /// <param name="definition">Its definition.</param>
        private static Rule KraidNail(int order, string definition) => (p, _, _) =>
        {
            Placed placed = Enemy(definition, p.DefinitionId.ToString());
            placed.UntilBeaten = "kraid";
            Set(placed, "first_launch_delay", KraidArenaDefinitions.NailLaunchDelayUpdates * order, 64);
            placed.Settings["far_left_start"] = RoomJson.Numbers(KraidNailFarLeftStart.X, KraidNailFarLeftStart.Y);
            Set(placed, "group", "kraid", "");
            return placed;
        };

        /// <summary>The surface a crawler can be on, as the room's file names it.</summary>
        private static string Surface(CrawlerSurfaceOrientation side) => side switch
        {
            CrawlerSurfaceOrientation.OnFloor => "below",
            CrawlerSurfaceOrientation.OnCeiling => "above",
            CrawlerSurfaceOrientation.OnLeftWall => "left",
            CrawlerSurfaceOrientation.OnRightWall => "right",
            _ => throw new InvalidDataException($"A crawler's surface {side} is none of the four."),
        };

        /// <summary>
        /// How a crawler starts: the surface it is on, and the way it presses across and down, which the old code takes from "the
        /// side of its block it holds" whatever surface it is on.
        /// </summary>
        private static void CrawlStart(Placed placed, CrawlerSurfaceOrientation surface, CrawlerSurfaceOrientation blockSide)
        {
            Set(placed, "starts_on", Surface(surface), "below");
            Set(placed, "presses_left", blockSide == CrawlerSurfaceOrientation.OnLeftWall, false);
            Set(placed, "presses_up", blockSide == CrawlerSurfaceOrientation.OnCeiling, false);
        }

        private static Placed Crawler(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy($"enemies/{RoomJson.Snake(p.DefinitionId.ToString())}.json", p.DefinitionId.ToString());
            // A Viola starts on the surface of the side it holds.
            (CrawlerSurfaceOrientation surface, CrawlerSurfaceOrientation held, SignedEightEight? speed) = p.SpawnSettings switch
            {
                CrawlerStartSettings start => (start.StartingSurface, start.HeldBlockSide, start.StartingCrawlSpeed),
                OrangeZoomerSpawnSettings orange => (orange.Orientation, orange.BlockSide, (SignedEightEight?)orange.CrawlSpeed),
                _ => throw new InvalidDataException($"The {p.DefinitionId}'s settings are a {p.SpawnSettings.GetType().Name}, which tells no crawler how to start."),
            };
            CrawlStart(placed, surface, held);
            Set(placed, "crawl_speed", speed is { } crawl ? Number(crawl) : 0, 0.5);
            return placed;
        }

        private static Placed Yard(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            YardSpawnSettings s = Settings<YardSpawnSettings>(p);
            (string side, bool clockwise) = s.Direction switch
            {
                YardDirection.OnLeftWallMovingUp => ("left", false),
                YardDirection.OnLeftWallMovingDown => ("left", true),
                YardDirection.OnRightWallMovingUp => ("right", true),
                YardDirection.OnRightWallMovingDown => ("right", false),
                YardDirection.OnCeilingMovingLeft => ("above", true),
                YardDirection.OnCeilingMovingRight => ("above", false),
                YardDirection.OnFloorMovingLeft => ("below", false),
                YardDirection.OnFloorMovingRight => ("below", true),
                _ => throw new InvalidDataException($"A Yard's way {s.Direction} is none of the eight."),
            };
            Placed placed = Enemy("enemies/yard.json", "Yard");
            Set(placed, "starts_on", side, "below");
            Set(placed, "clockwise", clockwise, true);
            Set(placed, "crawl_speed", Number(s.CrawlSpeed), 0.5);
            return placed;
        }

        private static Placed Atomic(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            AtomicSpawnSettings s = Settings<AtomicSpawnSettings>(p);
            Placed placed = Enemy("enemies/atomic.json", "Atomic");
            Set(placed, "spin", RoomJson.Snake(s.Spin.ToString()), "up_right_turning");
            Set(placed, "speed", Number(s.Speed), 0.5);
            return placed;
        }

        private static Placed BabyTurtle(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            int mother = FirstIndex(listed, other => other.DefinitionId == EnemyDefinitionId.MamaTurtle, "mother turtle");
            Placed placed = Enemy("enemies/baby_turtle.json", "BabyTurtle");
            Set(placed, "starts_facing", FacingName(Settings<BabyTurtleSpawnSettings>(p).Heading), "left");
            placed.Refers["group"] = mother;
            return placed;
        }

        private static Placed Boulder(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            BoulderSpawnSettings s = Settings<BoulderSpawnSettings>(p);
            Placed placed = Enemy("enemies/boulder.json", "Boulder");
            Set(placed, "trigger_height", s.TriggerHeight, 256);
            Set(placed, "trigger_reach", s.TriggerReach, 64);
            Set(placed, "drop_height", s.Start is BoulderStart.FallsFrom falls ? falls.InitialLift : 0, 0);
            Set(placed, "rolls", FacingName(s.Roll), "left");
            Set(placed, "breaks_on_landing", s.FirstImpact == BoulderImpact.Breaks, false);
            return placed;
        }

        private static Placed Boyon(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            BoyonSpawnSettings s = Settings<BoyonSpawnSettings>(p);
            Placed placed = Enemy("enemies/boyon.json", "Boyon");
            Set(placed, "speed_multiplier", s.SpeedMultiplier, 1);
            Set(placed, "jump_height", s.JumpHeight, 32);
            Set(placed, "reach", s.TriggerDistance, 80);
            return placed;
        }

        private static Placed Bull(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            BullSpawnSettings s = Settings<BullSpawnSettings>(p);
            Placed placed = Enemy("enemies/bull.json", "Bull");
            Set(placed, "acceleration_interval", s.Intervals.Acceleration, 1);
            Set(placed, "deceleration_interval", s.Intervals.Deceleration, 1);
            Set(placed, "maximum_speed", Number(s.MaximumSpeed), 2.0);
            return placed;
        }

        private static Placed Cacatac(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            CacatacSpawnSettings s = Settings<CacatacSpawnSettings>(p);
            Placed placed = Enemy("enemies/cacatac.json", "Cacatac");
            Set(placed, "starts_facing", FacingName(s.Direction), "left");
            Set(placed, "starts_stopped", s.Start == CacatacAction.Stopped, false);
            Set(placed, "on_ceiling", s.Mounting == CacatacMounting.Ceiling, false);
            Set(placed, "travel_distance", s.TravelDistance, 32);
            Set(placed, "speed", Number(s.Speed), 0.5);
            return placed;
        }

        private static Placed Choot(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            ChootSpawnSettings s = Settings<ChootSpawnSettings>(p);
            Placed placed = Enemy("enemies/choot.json", "Choot");
            Set(placed, "falling_path", RoomJson.Snake(s.FallingPath.ToString()), "");
            Set(placed, "pattern_loops", s.PatternLoops, 1);
            Set(placed, "jump_delay", s.JumpDelay, 16);
            return placed;
        }

        /// <summary>The ways a husk can lie, by the old code's names for them.</summary>
        private static readonly (DeadTourianCorpseDefinition Corpse, string Name)[] Corpses =
        [
            (DeadTourianCorpseDefinitions.ZoomerOnItsBack, nameof(DeadTourianCorpseDefinitions.ZoomerOnItsBack)),
            (DeadTourianCorpseDefinitions.ZoomerUpright, nameof(DeadTourianCorpseDefinitions.ZoomerUpright)),
            (DeadTourianCorpseDefinitions.RipperLevel, nameof(DeadTourianCorpseDefinitions.RipperLevel)),
            (DeadTourianCorpseDefinitions.RipperTilted, nameof(DeadTourianCorpseDefinitions.RipperTilted)),
            (DeadTourianCorpseDefinitions.Skree, nameof(DeadTourianCorpseDefinitions.Skree)),
        ];

        /// <summary>Where the dust of a small creature's husk rises from, from its middle, in pixels.</summary>
        private static readonly (int X, int Y) CorpseDustFrom = (-14, 16);

        private static Placed Corpse(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            DeadTourianCorpseDefinition corpse = Settings<CorpseSpawnSettings>(p).Corpse;
            string name = Corpses.Where(lying => Equals(lying.Corpse, corpse)).Select(lying => lying.Name).FirstOrDefault()
                ?? throw new InvalidDataException($"The {p.DefinitionId} lies in a way that has no name.");
            // Each way a husk can lie has a data file of its own.
            Placed placed = Enemy($"enemies/corpse_{RoomJson.Snake(name)}.json", p.DefinitionId.ToString());
            placed.Settings["dust_from"] = RoomJson.Numbers(CorpseDustFrom.X, CorpseDustFrom.Y);
            return placed;
        }

        private static Placed Hopper(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy($"enemies/{RoomJson.Snake(p.DefinitionId.ToString())}.json", p.DefinitionId.ToString());
            Set(placed, "on_ceiling", Settings<HopperSpawnSettings>(p).Surface == HopperSurface.Ceiling, false);
            return placed;
        }

        private static Placed? Dragon(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            if (Settings<DragonSpawnSettings>(p).Part != DragonPart.Body)
                return null;
            // The cartridge carries a hit on its wing, the part listed right after its body, onto whatever is listed after that:
            // the Dragon is told which of the room's enemies that is, where the list goes on.
            int afterWing = index + 2;
            Placed placed = Enemy("enemies/dragon.json", "Dragon");
            if (afterWing < listed.Count)
                placed.Refers["listed_after_wing"] = afterWing;
            return placed;
        }

        private static Placed? Evir(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            EvirSpawnSettings s = Settings<EvirSpawnSettings>(p);
            if (s.Part != EvirBodyPart.Body)
                return null;
            // Its first bob lasts a number the cartridge reads from another of the room's enemies: half the turning time of the
            // second listed, for one bobbing at half a pixel, and one update or none from the third listed, for one at three
            // quarters. An enemy listed after it has not been set up yet, and gives nothing.
            double speed = Number(s.Speed);
            int lender = speed switch
            {
                0.5 => 1,
                0.75 => 2,
                _ => throw new InvalidDataException($"An Evir bobs at {speed}, which lends its first bob from no enemy of the list."),
            };
            int first;
            if (lender > index)
                first = 0;
            else if (speed == 0.5)
                first = Settings<EvirSpawnSettings>(listed[lender]).DirectionChangePeriod / 2;
            else
            {
                if (listed[lender].DefinitionId != EnemyDefinitionId.EvirProjectile)
                    throw new InvalidDataException("An Evir reads its first bob from something that is not a spine ball.");
                first = 1;
            }

            Placed placed = Enemy("enemies/evir.json", "Evir");
            Set(placed, "bob_speed", speed, 0.5);
            Set(placed, "bob_updates", s.DirectionChangePeriod, 64);
            Set(placed, "first_bob_updates", first, -1);
            return placed;
        }

        private static Placed FaceBlock(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            FaceBlockSpawnSettings s = Settings<FaceBlockSpawnSettings>(p);
            Placed placed = Enemy("enemies/face_block.json", "FaceBlock");
            Set(placed, "trigger_distance", s.TriggerDistance, 64);
            Set(placed, "starts_facing", FacingName(s.Facing), "left");
            return placed;
        }

        private static Placed Fireflea(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            FirefleaSpawnSettings s = Settings<FirefleaSpawnSettings>(p);
            Placed placed = Enemy("enemies/fireflea.json", "Fireflea");
            Set(placed, "radius", s.Radius, 16);
            // The room's darkness, which the generator places under this name: what the Fireflea's light lifts.
            Set(placed, "darkens", "Darkness", "");
            switch (s.Flight)
            {
                case FirefleaFlight.Circling circling:
                    Set(placed, "circles", true, false);
                    Set(placed, "turn_per_update", circling.TurnPerUpdate.FractionsOfStep / AngularFractionsPerStep, 1.0);
                    break;
                case FirefleaFlight.Bobbing bobbing:
                    Set(placed, "circles", false, false);
                    Set(placed, "speed", Number(bobbing.Speed), 0.5);
                    Set(placed, "starts_upward", bobbing.StartDirection == VerticalDirection.Up, false);
                    break;
                default:
                    throw new InvalidDataException($"A Fireflea's flight {s.Flight} is neither circling nor bobbing.");
            }

            return placed;
        }

        private static Placed Fune(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            FuneSpawnSettings s = Settings<FuneSpawnSettings>(p);
            Placed placed = Enemy("enemies/fune.json", "Fune");
            Set(placed, "starts_facing", FacingName(s.Facing), "left");
            Set(placed, "cooldown_updates", s.CooldownTime, 0);
            Set(placed, "launch_speed", Number(s.LaunchSpeed), 2.0);
            return placed;
        }

        private static Placed Namihe(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            NamiheSpawnSettings s = Settings<NamiheSpawnSettings>(p);
            Placed placed = Enemy("enemies/namihe.json", "Namihe");
            Set(placed, "starts_facing", FacingName(s.Facing), "left");
            Set(placed, "cooldown_updates", 0, 0);
            Set(placed, "level_distance", s.YProximity, 0);
            Set(placed, "launch_speed", Number(s.LaunchSpeed), 2.0);
            return placed;
        }

        private static Placed? Gamet(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // A swarm is placed once, by its leader, which makes the other four.
            if (p.SpawnSettings is not NorfairPipeBugLeaderSpawnSettings s)
                return null;
            Placed placed = Enemy("enemies/gamet.json", "Gamet");
            Set(placed, "trigger_width", s.TriggerWidth, 64);
            Set(placed, "speed", Number(s.Speed), 2.0);
            return placed;
        }

        private static Placed Geega(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            YellowPipeBugSpawnSettings s = Settings<YellowPipeBugSpawnSettings>(p);
            Placed placed = Enemy("enemies/geega.json", "Geega");
            Set(placed, "starts_facing", FacingName(s.Facing), "left");
            Set(placed, "speed", Number(s.Speed), 2.0);
            return placed;
        }

        private static Placed PipeBug(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed) =>
            Enemy($"enemies/{RoomJson.Snake(p.DefinitionId.ToString())}.json", p.DefinitionId.ToString());

        private static Placed Swooper(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            string kind = p.DefinitionId.ToString();
            if (Settings<EnemyFollowerSpawnSettings>(p).Role != EnemyFollowerRole.Leader)
            {
                // Its flames, listed right after it: an enemy of their own, which takes its turn after it, by where the flames
                // themselves stand. Their data is their swooper's.
                Placed flames = Enemy($"enemies/{RoomJson.Snake(kind)}_flames.json", kind + "Flames");
                flames.Refers["group"] = index - 1;
                return flames;
            }

            return Enemy($"enemies/{RoomJson.Snake(kind)}.json", kind);
        }

        private static Placed Squeept(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            if (Settings<EnemyFollowerSpawnSettings>(p).Role != EnemyFollowerRole.Leader)
            {
                // Its flame, listed right after it: a thing of the room in its own right, which takes its turn among the enemies
                // after it.
                Placed flame = Thing("enemies/squeept_flame.json", "SqueeptFlame");
                // The flame's scene takes its turns only in view already.
                OnlyInView(flame, p, sceneSays: true);
                flame.Refers["group"] = index - 1;
                return flame;
            }

            return Enemy("enemies/squeept.json", "Squeept");
        }

        private static Placed Ripper(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            RipperSpawnSettings s = Settings<RipperSpawnSettings>(p);
            Placed placed = Enemy($"enemies/{RoomJson.Snake(p.DefinitionId.ToString())}.json", p.DefinitionId.ToString());
            Set(placed, "speed", Number(s.Speed), 0.5);
            Set(placed, "starts_facing", FacingName(s.Direction), "left");
            return placed;
        }

        private static Placed GrappleRipper(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            GrappleRipperSpawnSettings s = Settings<GrappleRipperSpawnSettings>(p);
            Placed placed = Enemy("enemies/grapple_ripper.json", "GrappleRipper");
            Set(placed, "speed", Number(s.Speed), 0.5);
            Set(placed, "starts_facing", FacingName(s.Direction), "left");
            Set(placed, "patrol_left", s.MinimumX, 0);
            Set(placed, "patrol_right", s.MaximumX, 0);
            return placed;
        }

        private static Placed? Hibashi(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            if (p.SpawnSettings is not HibashiFlameSpawnSettings s)
                return null;
            Placed placed = Enemy("enemies/hibashi.json", "Hibashi");
            Set(placed, "rest_updates", s.InactiveTime, 64);
            return placed;
        }

        private static Placed Kago(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy("enemies/kago.json", "Kago");
            Set(placed, "hit_count", Settings<KagoSpawnSettings>(p).HitCount, 4);
            return placed;
        }

        /// <summary>What sets a shutter off, as the room's file names it.</summary>
        private static string ShutterTriggerName(ShutterTriggerMode mode) => mode switch
        {
            ShutterTriggerMode.Timer => "timer",
            ShutterTriggerMode.HorizontalProximity => "samus_near",
            ShutterTriggerMode.Immediate => "at_once",
            ShutterTriggerMode.OneShotReaction => "struck_once",
            ShutterTriggerMode.RepeatableReaction => "struck_each_time",
            _ => throw new InvalidDataException($"A shutter's trigger {mode} has no name."),
        };

        /// <summary>How long a shutter rests at one end, in updates; -1 for for good.</summary>
        private static int ShutterRestUpdates(ShutterRest rest) => rest.Updates ?? -1;

        private static Placed Shutter(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            ShutterSpawnSettings s = Settings<ShutterSpawnSettings>(p);
            int amount = s.Trigger switch
            {
                ShutterTrigger.Timer timer => timer.Wait,
                ShutterTrigger.HorizontalProximity near => near.Distance,
                _ => 0,
            };
            Placed placed = Enemy($"enemies/{RoomJson.Snake(p.DefinitionId.ToString())}.json", p.DefinitionId.ToString());
            Set(placed, "trigger", ShutterTriggerName(s.Trigger.Mode), "timer");
            Set(placed, "trigger_amount", amount, 0);
            Set(placed, "moves_up_first", s.PrimaryDirection == VerticalDirection.Up, false);
            Set(placed, "speed", Number(s.Speed), 1.0);
            Set(placed, "travel", s.TravelDistance, 32);
            Set(placed, "rest_after_up", ShutterRestUpdates(s.RestAfterMovingUp), -1);
            Set(placed, "rest_after_down", ShutterRestUpdates(s.RestAfterMovingDown), -1);
            return placed;
        }

        private static Placed GrowingShutter(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            GrowingShutterSpawnSettings s = Settings<GrowingShutterSpawnSettings>(p);
            // A shutter that waits for Samus to come near waits no time of its own.
            (int waitUpdates, int waitsWithin) = s.Wait switch
            {
                GrowingShutterWait.SamusNear near => (0, near.Distance),
                _ => throw new NotImplementedException($"Core lacks a growing shutter's wait {s.Wait}: legacy-definitions.json enemy_populations GrowingShutterSpawnSettings Wait"),
            };
            Placed placed = Enemy("enemies/shutter_growing.json", "GrowingShutter");
            Set(placed, "wait_updates", waitUpdates, 0);
            Set(placed, "waits_for_samus_within", waitsWithin, 0);
            Set(placed, "grows_up", s.Growth == VerticalDirection.Up, false);
            Set(placed, "growth_speed", Number(s.GrowthSpeed), 1.0);
            return placed;
        }

        private static Placed KiHunter(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            string kind = p.DefinitionId.ToString();
            string wingsKind = kind + "Wings";
            RoomEnemyPlacement wings = Beside(listed, index, wingsKind, other => other.DefinitionId.ToString() == wingsKind);
            Placed placed = Enemy($"enemies/ki_hunter_{kind["Kihunter".Length..].ToLowerInvariant()}.json", kind);
            Set(placed, "wingless", Settings<KiHunterSpawnSettings>(p).Wings == KiHunterWings.Wingless, false);
            Set(placed, "wings_lost_at_health", Settings<KiHunterWingsSpawnSettings>(wings).DetachHealth, 0);
            return placed;
        }

        private static Placed Kzan(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            KzanSpawnSettings s = Settings<KzanSpawnSettings>(p);
            Placed placed = Enemy("enemies/kzan.json", "Kzan");
            Set(placed, "fall_speed", Number(s.FallSpeed), 1.0);
            Set(placed, "fall_wait", s.FallWait, 64);
            Set(placed, "fall_distance", s.FallDistance, 64);
            return placed;
        }

        private static Placed? Magdollite(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            if (p.SpawnSettings is not MagdolliteHeadSpawnSettings s)
                return null;
            // Its pillar is listed straight after its head, and its overlay after that. The cartridge carries a hit on a part onto
            // the two enemies listed after it: the creature is told which of the room's enemies are listed first and second after
            // its overlay, where the list goes on.
            Placed placed = Enemy("enemies/magdollite.json", "Magdollite");
            Set(placed, "speed", Number(s.Speed), 1.0);
            Set(placed, "range", s.Range, 96);
            Set(placed, "listed_at", index + 1, 0);
            foreach ((string name, int place) in new[] { ("listed_after", index + 3), ("listed_second_after", index + 4) })
            {
                if (place < listed.Count)
                    placed.Refers[name] = place;
            }

            return placed;
        }

        private static Placed Metroid(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy("enemies/metroid.json", "Metroid");
            Set(placed, "ice_damage_to_freeze", Settings<MetroidSpawnSettings>(p).IceDamageToFreeze, 0);
            return placed;
        }

        private static Placed Multiviola(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            MultiviolaSpawnSettings s = Settings<MultiviolaSpawnSettings>(p);
            Placed placed = Enemy("enemies/multiviola.json", "Multiviola");
            Set(placed, "heading", Whole(s.Heading), 0);
            Set(placed, "speed", s.Speed, 1);
            return placed;
        }

        private static Placed NuclearWaffle(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            NuclearWaffleSpawnSettings s = Settings<NuclearWaffleSpawnSettings>(p);
            Placed placed = Enemy("enemies/nuclear_waffle.json", "NuclearWaffle");
            // The turn an update in 256ths of a step.
            Set(placed, "turn_speed", s.AngularSpeed.FractionsOfStep, 256);
            Set(placed, "orbit_radius", s.OrbitRadius, 64);
            Set(placed, "backward", s.Direction != NuclearWaffleSweepDirection.Forward, false);
            Set(placed, "wait_updates", s.WaitTime, 64);
            return placed;
        }

        private static Placed Owtch(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            OwtchSpawnSettings s = Settings<OwtchSpawnSettings>(p);
            string doing = s.InitialBehavior switch
            {
                OwtchBehaviorState.MovingLeft => "moving_left",
                OwtchBehaviorState.MovingRight => "moving_right",
                OwtchBehaviorState.Underground => "underground",
                OwtchBehaviorState.Sinking => "sinking",
                OwtchBehaviorState.Rising => "rising",
                OwtchBehaviorState.TurningAtLeftBound => "turning_at_left_end",
                _ => throw new InvalidDataException($"An Owtch's first doing {s.InitialBehavior} has no name."),
            };
            Placed placed = Enemy("enemies/owtch.json", "Owtch");
            Set(placed, "starts_by", doing, "moving_left");
            Set(placed, "underground_wait", s.UndergroundWait, 64);
            Set(placed, "speed", Number(s.Speed), 0.5);
            Set(placed, "travel_distance", s.TravelDistance, 32);
            return placed;
        }

        /// <summary>A pirate's definition, by its kind and the way it moves: <c>PirateGoldWalking</c> is walking_pirate_gold.</summary>
        private static string PirateData(string kind, EnemyDefinitionId enemy, string way)
        {
            string name = enemy.ToString();
            string colour = name["Pirate".Length..^way.Length].ToLowerInvariant();
            return $"enemies/{kind}_pirate_{colour}.json";
        }

        private static Placed WalkingPirate(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            WalkingSpacePirateSpawnSettings s = Settings<WalkingSpacePirateSpawnSettings>(p);
            Placed placed = Enemy(PirateData("walking", p.DefinitionId, "Walking"), p.DefinitionId.ToString());
            Set(placed, "starts_facing", FacingName(s.Facing), "left");
            Set(placed, "laser_speed", LaserSpeeds[s.LaserSpeed], 4);
            Set(placed, "flinches_from_shots", s.ShotWatch == WalkingSpacePirateShotWatch.FlinchesFromShots, false);
            Set(placed, "patrol_reach", s.PatrolReach, 64);
            return placed;
        }

        private static Placed WallPirate(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            WallSpacePirateSpawnSettings s = Settings<WallSpacePirateSpawnSettings>(p);
            Placed placed = Enemy(PirateData("wall", p.DefinitionId, "Wall"), p.DefinitionId.ToString());
            Set(placed, "wall", FacingName(s.Wall), "left");
            Set(placed, "laser_speed", LaserSpeeds[s.LaserSpeed], 4);
            Set(placed, "slow_jump", s.JumpSpeed == WallSpacePirateJumpSpeed.Slow, false);
            Set(placed, "jump_span", s.JumpSpan, 96);
            return placed;
        }

        private static Placed NinjaPirate(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            NinjaSpacePirateSpawnSettings s = Settings<NinjaSpacePirateSpawnSettings>(p);
            Placed placed = Enemy(PirateData("ninja", p.DefinitionId, "Ninja"), p.DefinitionId.ToString());
            Set(placed, "starts_at_left_post", s.StartPost == NinjaSpacePirateStartPost.Left, false);
            Set(placed, "post_distance", s.PostDistance, 128);
            return placed;
        }

        private static Placed? Powamp(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            if (p.SpawnSettings is not PowampBodySpawnSettings body)
                return null;
            RoomEnemyPlacement balloon = Beside(listed, index, nameof(PowampBalloonSpawnSettings), other => other.SpawnSettings is PowampBalloonSpawnSettings);
            Placed placed = Enemy("enemies/powamp.json", "Powamp");
            Set(placed, "grapple_travel_distance", Settings<PowampBalloonSpawnSettings>(balloon).GrappleTravelDistance, 64);
            Set(placed, "untouchable", body.Contact == PowampContact.Refuses, false);
            return placed;
        }

        private static Placed Puyo(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            PuyoSpawnSettings s = Settings<PuyoSpawnSettings>(p);
            Placed placed = Enemy("enemies/puyo.json", "Puyo");
            Set(placed, "hop_cooldown", s.HopCooldown, 32);
            Set(placed, "big_hop_distance", s.HopDistance, 96);
            return placed;
        }

        private static Placed Sbug(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            SbugSpawnSettings s = Settings<SbugSpawnSettings>(p);
            string runs = s.Behavior switch
            {
                SbugActivationBehavior.MoveForward => "straight",
                SbugActivationBehavior.ZigZag => "zig_zag",
                SbugActivationBehavior.MoveForwardThenWait => "dash",
                _ => throw new InvalidDataException($"An Sbug's run {s.Behavior} has no name."),
            };
            Placed placed = Enemy("enemies/sbug.json", "Sbug");
            Set(placed, "speed", s.Speed, 1);
            Set(placed, "heading", Whole(s.InitialAngle), 0);
            Set(placed, "activation_distance", s.ActivationRadius, 64);
            Set(placed, "runs", runs, "straight");
            return placed;
        }

        private static Placed? Shaktool(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            ShaktoolSpawnSettings s = Settings<ShaktoolSpawnSettings>(p);
            if (!Equals(s.Segment, ShaktoolSegmentDefinitions.Head))
                return null;
            Placed placed = Enemy("enemies/shaktool.json", "Shaktool");
            Set(placed, "starts_clockwise", s.Motion == ShaktoolChainMotion.CurlingClockwise, true);
            return placed;
        }

        private static Placed Skultera(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            SkulteraSpawnSettings s = Settings<SkulteraSpawnSettings>(p);
            Placed placed = Enemy("enemies/skultera.json", "Skultera");
            Set(placed, "speed", Number(s.Speed), 1.0);
            Set(placed, "starts_facing", FacingName(s.StartDirection), "left");
            Set(placed, "radius", s.Radius, 16);
            Set(placed, "angle_step", Whole(s.AngleStep), 2);
            return placed;
        }

        /// <summary>What each of the old code's ways for a Spark to start does, by its name there.</summary>
        private static readonly (SparkMovementDefinition Start, string Does)[] SparkKinds =
        [
            (SparkMovementDefinitions.AlwaysActive, "always_live"),
            (SparkMovementDefinitions.Intermittent, "flickering"),
            (SparkMovementDefinitions.Emitter, "dripping"),
        ];

        private static Placed Spark(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            SparkSpawnSettings s = Settings<SparkSpawnSettings>(p);
            string does = SparkKinds.Where(kind => Equals(kind.Start, s.Start)).Select(kind => kind.Does).FirstOrDefault()
                ?? throw new InvalidDataException("A Spark starts in a way that has no name.");
            Placed placed = Enemy("enemies/spark.json", "Spark");
            Set(placed, "does", does, "always_live");
            Set(placed, "spell_updates", s.BaseActionTime, 64);
            return placed;
        }

        private static Placed Tripper(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            PlatformSpawnSettings s = Settings<PlatformSpawnSettings>(p);
            Placed placed = Enemy($"enemies/{RoomJson.Snake(p.DefinitionId.ToString())}.json", p.DefinitionId.ToString());
            Set(placed, "starts_facing", FacingName(s.Movement), "left");
            Set(placed, "speed", Number(s.Speed), 0.5);
            Set(placed, "fastest_mark", s.VerticalAccelerationUpdates, 16);
            return placed;
        }

        private static Placed Waver(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy("enemies/waver.json", "Waver");
            Set(placed, "starts_facing", FacingName(Settings<WaverSpawnSettings>(p).Facing), "left");
            return placed;
        }

        private static Placed WorkRobot(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            bool powered = p.DefinitionId == EnemyDefinitionId.WorkRobot;
            // The robot without power is an enemy of its own, with a data file of its own, and stands in the pose it is placed
            // in; a powered one has no use for a pose.
            Placed placed = Enemy(powered ? "enemies/work_robot.json" : "enemies/work_robot_unpowered.json", p.DefinitionId.ToString());
            Set(placed, "powered", powered, true);
            if (!powered)
                Set(placed, "pose", RoomJson.Snake(Settings<WorkRobotSpawnSettings>(p).Pose.ToString()), "no_power_neutral");
            return placed;
        }

        private static Placed YappingMaw(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            YappingMawSpawnSettings s = Settings<YappingMawSpawnSettings>(p);
            Placed placed = Enemy("enemies/yapping_maw.json", "YappingMaw");
            Set(placed, "activation_distance", s.ActivationDistance, 64);
            Set(placed, "strikes_down", s.Attack == VerticalDirection.Down, false);
            return placed;
        }

        /// <summary>
        /// What an object placed for an old enemy says of its turns: one the old game does not play out of view takes its turn only
        /// in view.
        /// </summary>
        /// <param name="placed">The object.</param>
        /// <param name="p">The old enemy's placement.</param>
        /// <param name="sceneSays">Whether the object's scene has it take its turns only in view already.</param>
        private static void OnlyInView(Placed placed, RoomEnemyPlacement p, bool sceneSays = false)
        {
            if (!p.Processing.HasFlag(EnemyProcessing.OffScreen))
                Set(placed, "turns_only_in_view", true, sceneSays);
        }

        private static Placed Steam(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // A vent of the turning shaft blows left or right like any other; the room shows it turned.
            string way = Settings<CeresSteamSpawnSettings>(p).Variant.ToString().Replace("RotatingElevator", "", StringComparison.Ordinal).ToLowerInvariant();
            Placed placed = Thing($"objects/ceres_steam_{way}.json", "Steam");
            OnlyInView(placed, p);
            return placed;
        }

        private static Placed Elevator(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // It stands where the old elevator does, and says its way and the height at which a ride arrives.
            ElevatorSpawnSettings s = Settings<ElevatorSpawnSettings>(p);
            Placed placed = Thing(ElevatorDefinition, "Elevator");
            Set(placed, "goes_down", s.Direction == VerticalDirection.Down, false);
            Set(placed, "arrives_at_y", s.ArrivalY, 0);
            placed.At = PlacedAt(p) ?? throw new InvalidDataException("The elevator is placed nowhere.");
            return placed;
        }

        private static Placed CeresDoor(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed) =>
            Thing($"objects/ceres_door_{FacingName(Settings<CeresDoorSpawnSettings>(p).Facing)}.json", "CeresDoor");

        /// <summary>
        /// The Etecoons' room, across it in pixels: where the first lesson is given, where an Etecoon's runs to the right start
        /// their leaps, the middle and the end of its long leap, the furthest across it takes the long leap from, and how far
        /// across Samus must be to hear it. Then how fast things fall there, in pixels an update each update.
        /// </summary>
        private const int EtecoonFirstTeachingX = 537;
        private const int EtecoonRunStartX = 600;
        private const int EtecoonLongLeapMiddleX = 680;
        private const int EtecoonLongLeapEndX = 840;
        private const int EtecoonLongRunFromBefore = 832;
        private const int EtecoonHeardFromSamusX = 256;
        private const double EtecoonGravity = 0.109375;

        private static Placed Etecoon(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Thing("objects/etecoon.json", "Etecoon");
            Set(placed, "route", RoomJson.Snake(Settings<EtecoonSpawnSettings>(p).Route.ToString()), "run_left_to_teaching_start");
            placed.Settings["first_teaching_x"] = EtecoonFirstTeachingX;
            placed.Settings["run_start_x"] = EtecoonRunStartX;
            placed.Settings["long_leap_middle_x"] = EtecoonLongLeapMiddleX;
            placed.Settings["long_leap_end_x"] = EtecoonLongLeapEndX;
            placed.Settings["long_run_from_before"] = EtecoonLongRunFromBefore;
            placed.Settings["heard_from_samus_x"] = EtecoonHeardFromSamusX;
            placed.Settings["gravity"] = EtecoonGravity;
            return placed;
        }

        /// <summary>The acid of the trapped Etecoons' room counts as low while its surface is at least this far down the room, in pixels.</summary>
        private const int EscapeEtecoonLowTideSurface = 206;

        private static Placed EscapeEtecoon(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            EscapeEtecoonRole role = Settings<EscapeEtecoonSpawnSettings>(p).Role;
            var (at, way, speed) = EscapeEtecoons[role];
            Placed placed = Thing("objects/escape_etecoon.json", "EscapeEtecoon");
            Set(placed, "waits", role == EscapeEtecoonRole.WaitForEscapeEvent, false);
            Set(placed, "starts_facing", way, "left");
            Set(placed, "run_speed", speed, 2.0);
            placed.Settings["low_tide_surface"] = EscapeEtecoonLowTideSurface;
            placed.At = at;
            return placed;
        }

        /// <summary>
        /// The Dachora's room: how near Samus must come for it to start, in pixels across and down; how far across the room it
        /// turns back when running left, and the foot of its shaft is, in pixels; and how fast things fall there, in pixels an
        /// update each update.
        /// </summary>
        private static readonly (int X, int Y) DachoraStartsWithin = (96, 64);
        private const int DachoraTurnsBackAt = 96;
        private const int DachoraShootsUpAt = 1152;
        private const double DachoraGravity = 0.109375;

        private static Placed? Dachora(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            DachoraSpawnSettings s = Settings<DachoraSpawnSettings>(p);
            // The old code places the Dachora's echoes of its speed boost as enemies of their own, after it: the Dachora answers
            // for them.
            if (s.Role != DachoraRole.Runner)
                return null;
            Placed placed = Thing("objects/dachora.json", "Dachora");
            Set(placed, "starts_facing", FacingName(s.Facing), "left");
            placed.Settings["starts_within"] = RoomJson.Numbers(DachoraStartsWithin.X, DachoraStartsWithin.Y);
            placed.Settings["turns_back_at"] = DachoraTurnsBackAt;
            placed.Settings["shoots_up_at"] = DachoraShootsUpAt;
            placed.Settings["gravity"] = DachoraGravity;
            return placed;
        }

        /// <summary>The acid of the trapped Dachora's room counts as low while its surface is at least this far down the room, in pixels.</summary>
        private const int EscapeDachoraLowTideSurface = 206;

        private static Placed EscapeDachora(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Thing("objects/escape_dachora.json", "EscapeDachora");
            placed.Settings["low_tide_surface"] = EscapeDachoraLowTideSurface;
            return placed;
        }

        /// <summary>The rule for a boss of <see cref="Bosses"/>.</summary>
        private static Rule Boss(EnemyDefinitionId kind) => (p, _, _) =>
        {
            var (definition, beaten, settings) = Bosses[kind];
            string name = kind.ToString();
            Placed placed = Enemy(definition, name.EndsWith("Body", StringComparison.Ordinal) ? name[..^"Body".Length] : name);
            foreach ((string key, object value) in settings)
                placed.Settings[key] = value;
            placed.Boss = beaten;
            if (BossStarts.TryGetValue(kind, out (int X, int Y) start))
                placed.At = start;
            return placed;
        };

        private static Placed CeresElevatorRoomWall(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // Once Ridley has gone the elevator room's left door is an unseen solid wall: the door shut for good, opening for
            // nobody and shown nowhere. Samus comes in through it, and it stops her once she is clear of it.
            Placed placed = Thing("objects/ceres_door_left.json", "ElevatorRoomWall");
            Set(placed, "opens_when_near", 0, 48);
            Set(placed, "visible", false, true);
            return placed;
        }

        private static Placed CeresElevatorDoor(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // The pictures it lights the elevator's pad by are the floor's, which the version names (Sequences).
            return Thing("objects/ceres_elevator_door.json", "ElevatorDoor");
        }

        private static Placed CeresRidleyRoomDoor(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // It shows itself shutting as Samus comes in, and is held shut until Ridley has gone.
            Placed placed = Thing("objects/ceres_ridley_room_door.json", "RidleyRoomDoor");
            placed.Settings["held_shut_by"] = RoomJson.Fact("ceres_ridley_defeated");
            return placed;
        }

        private static Placed CeresRidley(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy("bosses/ceres_ridley.json", "Ridley");
            // Its room says what the things told once it has flown off are told.
            placed.Settings["gone_message"] = "start";
            Set(placed, "fight_music", "ridley_and_draygon_battle", "");
            return placed;
        }

        private static Placed Gunship(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // The gunship stands where its top half rests. A game saved in it resumes where the cartridge's load station for it puts
            // Samus and the view, the entry point the rooms' files place for that station.
            (int X, int Y) at = PlacedAt(p) ?? throw new InvalidDataException("The gunship is placed nowhere.");
            Placed placed = Thing("objects/gunship.json", "Gunship");
            Set(placed, "save_question", "gunship_save_confirmation", "");
            Set(placed, "saved_message", "save_completed", "");
            Set(placed, "saves_at", "AtGunship", "");
            OnlyInView(placed, p);
            placed.At = (at.X, at.Y - GunshipTopRaise);
            return placed;
        }

        /// <summary>How near Samus must come for a Morph Ball eye to open, and how near she must stay for it to stay open, in pixels across and down.</summary>
        private static readonly (int X, int Y) MorphBallEyeOpensWithin = (128, 128);
        private static readonly (int X, int Y) MorphBallEyeStaysOpenWithin = (176, 128);

        private static Placed? MorphBallEye(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // The old code places the eye and its socket as two things at one place: here they are one.
            if (p.SpawnSettings is not MorphBallEyeMountSpawnSettings mount)
                return null;
            RoomEnemyPlacement eye = Beside(listed, index, nameof(MorphBallEyeBodySpawnSettings), other => other.SpawnSettings is MorphBallEyeBodySpawnSettings);
            Placed placed = Thing("objects/morph_ball_eye.json", "MorphBallEye");
            placed.TakesLook = true;
            Set(placed, "faces", FacingName(Settings<MorphBallEyeBodySpawnSettings>(eye).Facing), "left");
            Set(placed, "mounted_on", RoomJson.Snake(mount.Side.ToString()), "left");
            placed.Settings["opens_within"] = RoomJson.Numbers(MorphBallEyeOpensWithin.X, MorphBallEyeOpensWithin.Y);
            placed.Settings["stays_open_within"] = RoomJson.Numbers(MorphBallEyeStaysOpenWithin.X, MorphBallEyeStaysOpenWithin.Y);
            return placed;
        }

        private static Placed Rinka(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // An ordinary Rinka keeps its place in the room: killed, it comes back there once what it left has gone, as the old
            // code marks every one of them (RinkaBehavior.InitializeRinka), and it forms again there itself after a flight. Mother
            // Brain's come from a source, which makes another when one is gone.
            if (p.SpawnSettings == RinkaSpawnSettings.AtOwnPlacement)
            {
                Placed rinka = Enemy("enemies/rinka.json", "Rinka");
                Set(rinka, "respawns_when_killed", true, false);
                return rinka;
            }

            RinkaSpawnPoint start = Settings<RinkaSpawnSettings.SharingPoints>(p).Start;
            int own = Array.FindIndex(RinkaPlaces, place => place.Point == start);
            if (own < 0)
                throw new InvalidDataException($"A Rinka forms at {start}, which is none of the places Rinkas form at.");
            Placed source = Thing("enemies/rinka_spawner.json", "RinkaSource");
            Set(source, "spawns", "enemies/rinka.json", "");
            Set(source, "interval_updates", 1, 120);
            Set(source, "places", RinkaPlaces.Select(place => (object)RoomJson.Numbers(place.X, place.Y)).ToList(), new List<object>());
            Set(source, "own_place", own, 0);
            return source;
        }

        private static Placed Zebetite(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            // Its data says where each of the barriers stands. It takes its turns only within reach, as the cartridge's.
            Placed placed = Enemy("enemies/zebetite.json", "Zebetite");
            placed.At = (0, 0);
            // Its room says the fact recorded for each one that has fallen, which its number follows.
            placed.Settings["fallen_fact"] = "zebetite_destroyed_";
            return placed;
        }

        private static Placed BabyMetroid(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            int victim = FirstIndex(listed,
                other => other.DefinitionId == EnemyDefinitionId.CorpseSidehopper && other.SpawnSettings is DeadSidehopperSpawnSettings { Layout: DeadSidehopperLayout.BabyMetroidVictim },
                "Sidehopper for the baby Metroid to drain");
            Placed placed = Enemy("enemies/baby_metroid.json", "BabyMetroid");
            Set(placed, "attack_music", "kraid_and_phantoon_battle", "");
            Set(placed, "afterward_music", "silent_song", "");
            placed.Settings["arena_left"] = BabyMetroidArenaLeft;
            placed.Refers["victim"] = victim;
            return placed;
        }

        private static Placed DeadSidehopper(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy("enemies/dead_sidehopper.json", "Sidehopper");
            Set(placed, "already_dead", Settings<DeadSidehopperSpawnSettings>(p).Layout == DeadSidehopperLayout.AlreadyDead, false);
            placed.Settings["wakes_when_view_left_of"] = DeadSidehopperWakesWhenViewLeftOf;
            placed.Settings["terrain_from"] = DeadSidehopperTerrainFrom;
            placed.Settings["start_place"] = RoomJson.Numbers(DeadSidehopperStartPlace.X, DeadSidehopperStartPlace.Y);
            placed.Settings["living_half_height"] = DeadSidehopperLivingHalfHeight;
            placed.Settings["dust_from"] = RoomJson.Numbers(DeadSidehopperDustFrom.X, DeadSidehopperDustFrom.Y);
            return placed;
        }

        /// <summary>Where the dust of the Torizo's husk rises from, in its room's pixels.</summary>
        private static readonly (int X, int Y) DeadTorizoDustPlace = (272, 188);

        private static Placed DeadTorizo(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            Placed placed = Enemy("enemies/dead_torizo.json", p.DefinitionId.ToString());
            placed.Settings["dust_place"] = RoomJson.Numbers(DeadTorizoDustPlace.X, DeadTorizoDustPlace.Y);
            return placed;
        }

        private static Placed ChozoStatue(RoomEnemyPlacement p, int index, IReadOnlyList<RoomEnemyPlacement> listed)
        {
            string site = Settings<ChozoStatueSpawnSettings>(p).Site.ToString();
            Placed placed = Enemy($"enemies/chozo_statue_{RoomJson.Snake(site)}.json", "ChozoStatue");
            placed.Chozo = site;
            return placed;
        }

        /// <summary>Where the first placement of the list that is so comes in it.</summary>
        /// <exception cref="InvalidDataException">None is.</exception>
        private static int FirstIndex(IReadOnlyList<RoomEnemyPlacement> listed, Func<RoomEnemyPlacement, bool> isIt, string what)
        {
            for (int at = 0; at < listed.Count; at++)
            {
                if (isIt(listed[at]))
                    return at;
            }

            throw new InvalidDataException($"The list places no {what}.");
        }
    }
}
