using System.Globalization;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

internal sealed partial class RoomFileWriter
{
    /// <summary>
    /// What the old code's per-room routines become: room sequences, the things they move, and backdrops; for one version of a
    /// room, its sequences and backdrops (<see cref="Things"/>) and what each is given of the room (<see cref="Links"/>).
    /// </summary>
    /// <remarks>
    /// Each state of a room in the old code may name a routine run every update ("main") and one run as the room is set up
    /// ("setup"), and a background with how it scrolls. Here each becomes what the new project has for it: a room sequence
    /// with the things it is given, an overlay, a watch that records a fact, or a backdrop.
    /// </remarks>
    internal sealed class Sequences
    {
        /// <summary>A thing that shows a picture (ActorVisual).</summary>
        private const string VisualKind = "actor_visual";

        /// <summary>A picture behind the room (Backdrop).</summary>
        private const string BackdropKind = "backdrop";

        /// <summary>A picture behind the room drawn in bands that drift (BandedBackdrop).</summary>
        private const string BandedBackdropKind = "banded_backdrop";

        /// <summary>The statue hall's sequence, which is gone from its room once the hall has settled: what the hall's grey door waits for.</summary>
        internal const string StatueHall = "StatueHall";

        /// <summary>
        /// The setups of a room state whose background is the scrolling sky with its bands drifting: the sky's own, and the
        /// Landing Site's escape, which lays the same bands before its quake (pinned to the view, it showed the sky's darkest
        /// rows, #4285).
        /// </summary>
        internal static IReadOnlySet<string> SkyBandsSetups { get; } = new HashSet<string>(StringComparer.Ordinal) { "SpawnScrollingSkyBands", "LandSkyWithLandingSiteQuake" };

        /// <summary>
        /// The open sky over the escape, flashing red and lit by lightning, is the light of the scene: it shines through the
        /// world's dark (the owner's, 2026-12-01: dimmed, it was all but gone).
        /// </summary>
        internal static IReadOnlySet<string> ShiningSkySetups { get; } = new HashSet<string>(StringComparer.Ordinal) { "LandSkyWithLandingSiteQuake" };

        /// <summary>The scrolling sky's bands' file.</summary>
        internal const string SkyBandsFile = "backdrops/scrolling_sky_bands.json";

        /// <summary>The fact that says a game is a randomizer's, whose items are all there from the start (the objects' own of that name).</summary>
        internal const string RandomizerGameFact = "all_items_spawn";

        /// <summary>How brightly the statue's guardians glow: the strength a glow keeps, as a single-precision number.</summary>
        internal const double StatueGlow = (double)1.2f;

        /// <summary>A floor that turns under the view, as Ceres's do (TurningFloor).</summary>
        private const string TurningFloorKind = "turning_floor";

        /// <summary>A switch that fires as Samus comes into it (Trigger).</summary>
        private const string TriggerKind = "trigger";

        /// <summary>The light a picture gives off of its own (SurfaceEmission).</summary>
        private const string EmissionKind = "surface_emission";

        /// <summary>
        /// The Dachora's room's shaft: the view's top must lie above the first and its left edge left of the second, in the
        /// room's pixels, for the view to be drawn toward the shaft, and how far right it is moved on each update it is, in pixels.
        /// </summary>
        private const int ShaftViewAbove = 1280;
        private const int ShaftViewLeftOf = 896;
        private const int ShaftStepPixels = 3;

        /// <summary>
        /// Maridia's tube's rides: the fastest a ride goes either way, as a number of pixels; the line across the room Samus
        /// is held on, in pixels; and the sound asked for a while into a ride, with the update of the ride it is asked for on.
        /// </summary>
        private const double TubeRideTopSpeed = 14.125;
        private const int TubeRideHoldsAtX = 128;
        private const string TubeRideLateSound = "enemy_stop_elevatube";
        private const int TubeRideLateSoundOnUpdate = 16;

        /// <summary>The point Ceres's elevator shaft tilts about, in the room's pixels.</summary>
        private static readonly (int X, int Y) CeresShaftCentre = (128, 1008);

        /// <summary>The size of a screen of a room, in pixels.</summary>
        internal const int Screen = 256;

        /// <summary>The routines that are the escape as a room shows it, with how each room's differs.</summary>
        internal static IReadOnlyDictionary<string, (string Key, object Value)[]> Escapes { get; } = new Dictionary<string, (string, object)[]>(StringComparer.Ordinal)
        {
            ["ShakeScreenWithRandomExplosions"] = [("outdoors", true), ("turns_harder", false)],
            ["RandomEscapeExplosions"] = [("turns_harder", false)],
            ["ScrollingSkyLandWithEscapeExplosions"] = [("outdoors", true), ("turns_harder", false)],
            ["ShakeScreenLightHorizontalAndMediumDiagonal"] = [],
            ["ShakeScreenMediumHorizontalAndStrongDiagonal"] = [],
        };

        /// <summary>
        /// How hard each room of the escape shakes, by the old setup routine of its escape version. The old game starts a shake
        /// in some rooms and lets it carry on into the next: the old Tourian shaft keeps the last Tourian room's, and the rooms
        /// past the one the animals leave by keep that room's.
        /// </summary>
        internal static IReadOnlyDictionary<string, int> EscapeShakes { get; } = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["SetZebesTimebombEventAndLightHorizontalShaking"] = 1,
            ["SetLightHorizontalRoomShaking"] = 1,
            ["SetMediumHorizontalRoomShaking"] = 2,
            ["MediumHorizontalShakingWithRisingAcid"] = 2,
            ["AutoDestroyWallDuringEscape"] = 2,
            ["OpenRescuedAnimalsPassageAndQuake"] = 3,
            ["TurnWallIntoShotBlocksDuringEscape"] = 3,
            ["None"] = 3,
            ["LandSkyWithLandingSiteQuake"] = 3,
        };

        // What of a room a shake throws about, as the engine names them (ShakeReach).

        /// <summary>A shake that throws the room's tiles alone.</summary>
        internal const string ShakeTiles = "tiles";

        /// <summary>A shake that throws the room's tiles and its backdrops.</summary>
        internal const string ShakeTilesAndBackdrops = "tiles_and_backdrops";

        /// <summary>A shake that throws everything of the room; the escape's and the station's own unless they say otherwise.</summary>
        internal const string ShakeEverything = "everything";

        /// <summary>A shake that throws the room's backdrops and what stands in it, its tiles still.</summary>
        internal const string ShakeBackdropsAndThings = "backdrops_and_things";

        /// <summary>
        /// What each room of the escape shakes, by the old setup routine of its escape version: the Landing Site's quake shakes
        /// its blocks alone; every other escape room's shakes the blocks, what lies behind them and what stands in it.
        /// </summary>
        internal static IReadOnlySet<string> EscapeTilesAlone { get; } = new HashSet<string>(StringComparer.Ordinal) { "LandSkyWithLandingSiteQuake" };

        /// <summary>
        /// The setups that end, as the room is set up, whatever harder spell of shaking the room before left: the old game's two
        /// that clear the diagonal quake.
        /// </summary>
        internal static IReadOnlySet<string> EscapeStartsAfresh { get; } =
            new HashSet<string>(StringComparer.Ordinal) { "SetLightHorizontalRoomShaking", "MediumHorizontalShakingWithRisingAcid" };

        /// <summary>
        /// What the escape's blasts are shown and heard by: the old game's small blast, puff of smoke, smoke and two clouds of
        /// dust, and the sounds of a small blast and of a big one.
        /// </summary>
        internal static IReadOnlyList<(string Key, string Value)> EscapeBlasts { get; } =
        [
            ("small_explosion_effect", "effects/small_explosion.json"), ("dust_puff_effect", "effects/smoke_puff.json"),
            ("smoke_effect", "effects/smoke.json"), ("short_dust_cloud_effect", "effects/short_big_dust_cloud.json"),
            ("big_dust_cloud_effect", "effects/big_dust_cloud.json"),
            ("small_explosion_sound", "enemy_small_explosion"), ("smoke_sound", "enemy_big_explosion"),
        ];

        /// <summary>The terrain patches a room's escape version has in place, by the old setup routine that made the change.</summary>
        internal static IReadOnlyDictionary<string, string> EscapePatches { get; } =
            new Dictionary<string, string>(StringComparer.Ordinal) { ["TurnWallIntoShotBlocksDuringEscape"] = "wall_shot_blocks" };

        // The wall of the old Tourian shaft that gives way in the escape: the old setup routine that places it, the patch that
        // opens it, the point Samus passes to set it off (OldTourianEscapeShaftWallObjectDefinitions.WakePoint), the middle of
        // the wall its blast is left at (OldTourianEscapeShaftWallExplosionAnimationDefinitions: XPosition, YPosition), and the
        // blast, a shot whose own timeline throws it by chance and sounds it.

        /// <summary>The old setup routine that places the old Tourian shaft's wall that gives way in the escape.</summary>
        internal const string EscapeWallSetup = "AutoDestroyWallDuringEscape";

        // Shaktool's room: the old setup routine that places its controller, and how far across Samus's place must have passed
        // for the path to count as cleared (ShaktoolRoomDefinitions.ClearedPathXBoundary).

        /// <summary>The old setup routine that places Shaktool's room's controller.</summary>
        internal const string ShaktoolSetup = "SpawnShaktoolController";

        /// <summary>How far across Samus's place must have passed for Shaktool's path to count as cleared.</summary>
        internal const int ShaktoolPathEnd = 840;

        /// <summary>The patch that opens the escape shaft's wall.</summary>
        internal const string EscapeWallPatch = "escape_wall_destroyed";

        /// <summary>The middle of the escape shaft's wall, where its blast is left.</summary>
        internal static (int X, int Y) EscapeWallBlastAt { get; } = (272, 2184);

        /// <summary>The escape shaft's wall's blast.</summary>
        internal const string EscapeWallBlastShot = "rooms/escape_shaft_wall_blast.json";

        /// <summary>The point Samus passes to set the escape shaft's wall off.</summary>
        internal static (int X, int Y) EscapeWallPoint { get; } = (240, 2080);

        /// <summary>
        /// A trigger that fires once Samus's own place is strictly right of and strictly below a point, wherever in the room
        /// that is: how the cartridge's escape sets off what it watches a point for.
        /// </summary>
        /// <param name="name">The trigger's name.</param>
        /// <param name="point">The point.</param>
        /// <param name="room">The room.</param>
        /// <param name="what">What it tells whatever it is given as it fires.</param>
        internal static Placed PastPoint(string name, (int X, int Y) point, RoomDefinition room, string what)
        {
            int left = point.X + 1, top = point.Y + 1;
            Placed trigger = Standing(TriggerKind, name, (left, top));
            (int width, int height) = (room.Size.X * Screen - left, room.Size.Y * Screen - top);
            return trigger
                .With("size", (width, height) != (16, 16) ? RoomJson.Numbers(width, height) : null)
                .With("meets_middle", true)
                .With("what", what);
        }

        /// <summary>
        /// Maridia's tube: the ride that starts as Samus comes in by each of its room's exits, with how far it moves her on its
        /// first update and how much that gains each update, in pixels; negative is upward.
        /// </summary>
        internal static IReadOnlyList<(string Name, string Entry, double Speed, double Gain)> TubeRides { get; } =
        [
            ("RideUp", "ToOasis", -1.0, -0.125),
            ("RideDown", "ToPlasmaSpark", 1.0, 0.125),
        ];

        /// <summary>The old code's backgrounds that are no picture: none, the layer a boss's body is drawn on, and that layer cleared.</summary>
        internal static IReadOnlySet<string> NotPictures { get; } = new HashSet<string>(StringComparer.Ordinal) { "null", "BossBody", "Cleared", "KraidAlive" };

        /// <summary>
        /// The guardians of the Tourian statue, each with a visual and a grey one over it, in the order they are drawn: Kraid and
        /// Draygon are part of the backdrop's picture and lie under the rest, and Ridley's statue is drawn over Phantoon's, as
        /// the cartridge draws them.
        /// </summary>
        internal static IReadOnlyList<string> Guardians { get; } = ["Kraid", "Draygon", "Phantoon", "Ridley"];

        /// <summary>A room sequence: a thing of a kind that stands nowhere and is no enemy.</summary>
        /// <param name="kind">Its kind.</param>
        /// <param name="name">Its name.</param>
        /// <param name="settings">Its settings in order; a null value is left out.</param>
        /// <param name="onlyWhen">A condition, beyond being in its version, that it is present under.</param>
        internal static Placed Sequence(string kind, string name, IEnumerable<(string Key, object? Value)> settings, RoomFields? onlyWhen = null)
        {
            Placed placed = Placed.Kinded(kind, name);
            placed.Enemy = false;
            placed.OnlyWhen = onlyWhen;
            foreach ((string key, object? value) in settings)
                placed.With(key, value);
            return placed;
        }

        /// <summary>How much of the room's scrolling a background follows along one axis: all of it, a part, or none.</summary>
        /// <param name="scroll">How the background scrolls along the axis.</param>
        /// <exception cref="InvalidDataException">The rate is not written as the parallax rates write themselves.</exception>
        internal static double Share(BackgroundAxisScroll scroll)
        {
            if (scroll is BackgroundAxisScroll.Parallax parallax)
            {
                // A rate gives its share only as its text, a fraction.
                string[] parts = parallax.Rate.ToString().Split('/');
                if (parts.Length != 2)
                    throw new InvalidDataException($"The parallax rate {parallax.Rate} is not written as a fraction.");
                return int.Parse(parts[0], CultureInfo.InvariantCulture) / (double)int.Parse(parts[1], CultureInfo.InvariantCulture);
            }

            return scroll is BackgroundAxisScroll.Hold ? 0 : 1;
        }

        /// <summary>A share of the room's scrolling across and down, as a backdrop's setting: none where it is the backdrop's own, all of both.</summary>
        /// <param name="across">The share across.</param>
        /// <param name="down">The share down.</param>
        private static List<object>? ScrollShare(double across, double down) => (across, down) == (1, 1) ? null : [across, down];

        // Where on a turning floor the old game lays the pictures it shows there: the elevator's pad, the capsule Ridley
        // carries, and his wings.

        /// <summary>Where on the elevator's turning floor its pad lies.</summary>
        internal static (int X, int Y) FloorPlatformAt { get; } = (112, 96);

        /// <summary>
        /// The lamp at the foot of the elevator's dock, which the asset extractor cuts out of the shaft's picture as a picture of
        /// its own, at the same place (#4547).
        /// </summary>
        internal static (int X, int Y) FloorLampAt { get; } = (117, 123);

        /// <summary>Where on Ridley's turning floor the capsule he carries lies.</summary>
        internal static (int X, int Y) FloorCapsuleAt { get; } = (32, 80);

        /// <summary>Where on Ridley's turning floor his wings lie.</summary>
        internal static (int X, int Y) FloorWingsAt { get; } = (0, 0);

        /// <summary>One of the pictures shown on a turning floor, which is kept once for each set of graphics it is coloured by.</summary>
        /// <param name="name">The picture's name.</param>
        private string FloorPicture(string name) => $"backdrops/{_graphics}/ceres_{name}.png";

        /// <summary>A list of text as a room's file writes one.</summary>
        /// <param name="values">The text.</param>
        internal static List<object> Strings(IEnumerable<string> values) => RoomJson.Texts(values);

        /// <summary>A part of a thing: its kind, where it lies on its thing where that is not the thing's own place, and its settings.</summary>
        /// <param name="kind">Its kind.</param>
        /// <param name="at">Where it lies on its thing.</param>
        /// <param name="settings">Its settings in order.</param>
        private static RoomFields Part(string kind, (int X, int Y) at, params (string Key, object? Value)[] settings)
        {
            // A part at its thing's own place says nothing of where it is.
            var part = new RoomFields { ["kind"] = kind };
            if (at != (0, 0))
                part["at"] = RoomJson.Numbers(at.X, at.Y);
            foreach ((string key, object? value) in settings)
            {
                if (value is not null)
                    part[key] = value;
            }

            return part;
        }

        /// <summary>A thing of a kind that is no enemy, standing at a place.</summary>
        /// <param name="kind">Its kind.</param>
        /// <param name="name">Its name.</param>
        /// <param name="at">Its place.</param>
        private static Placed Standing(string kind, string name, (int X, int Y) at)
        {
            Placed placed = Placed.Kinded(kind, name);
            placed.At = at;
            placed.Enemy = false;
            return placed;
        }

        /// <summary>Whether a version is chosen on a boss's death: its condition is one of the deaths of the area's bosses.</summary>
        /// <param name="chosenOn">The condition the version is chosen on; null for the one with none.</param>
        private static bool ChosenOnABossesDeath(RoomStateCondition? chosenOn) =>
            chosenOn is not null && (chosenOn == RoomStateCondition.BossDead(DefeatedBosses.AreaBoss)
                || chosenOn == RoomStateCondition.BossDead(DefeatedBosses.AreaMiniBoss)
                || chosenOn == RoomStateCondition.BossDead(DefeatedBosses.AreaTorizo));

        private readonly IReadOnlyDictionary<string, string> _sharedBackdrops;

        private readonly Func<string, bool> _pictureExists;

        /// <summary>
        /// The folder of the version's set of graphics, whose pictures behind the room it names by their own paths: a backdrop is
        /// an image of its own, and nothing of it goes by the room's graphics as the room is played (#5839).
        /// </summary>
        private readonly string _graphics;

        /// <summary>The sequences and backdrops of one version of a room.</summary>
        /// <param name="room">The room.</param>
        /// <param name="state">The version.</param>
        /// <param name="chosenOn">The condition the version is chosen on; null for the one with none.</param>
        /// <param name="named">What the version has placed so far, by name, the first of each name.</param>
        /// <param name="landing">The room's file and entry point Ceres's elevator leads to.</param>
        /// <param name="things">Everything the version has placed so far.</param>
        /// <param name="sharedBackdrops">
        /// The names of the pictures behind the rooms that several backgrounds or levels share, as the asset extractor writes
        /// them, by the name each would have of its own.
        /// </param>
        /// <param name="pictureExists">Whether the assets hold a picture by a path.</param>
        /// <exception cref="InvalidDataException">A setup ends the escape's harder shaking in a room with no escape.</exception>
        internal Sequences(RoomDefinition room, RoomStateSettings state, RoomStateCondition? chosenOn,
            IReadOnlyDictionary<string, Placed> named, (string Room, string Entry) landing, IReadOnlyList<Placed> things,
            IReadOnlyDictionary<string, string> sharedBackdrops, Func<string, bool> pictureExists)
        {
            _sharedBackdrops = sharedBackdrops;
            _pictureExists = pictureExists;
            _graphics = EngineRoomObjects.GraphicsName(state.GraphicsSet.ToString());
            List<object> whole = RoomJson.Numbers(room.Size.X * Screen, room.Size.Y * Screen);
            string background = state.Background?.Name ?? "null";
            string main = state.MainBehavior.Name, setup = state.SetupBehavior.Name;
            bool turningFloor = state.TurningFloor != RoomTurningFloor.None;

            // The background, where the room has a picture of its own for one; a room's layout draws the others.
            if (!NotPictures.Contains(background) && !turningFloor && SkyBandsSetups.Contains(setup))
            {
                // The scrolling sky: its rows are the room's rows, so it moves down the screen with the room, and it does not
                // follow the view across; each band of it drifts by itself. The scroll the state gives its background is not
                // what its lines are shown by.
                string picture = BackdropPicture(RoomJson.Snake(background))
                    ?? throw new InvalidDataException($"{room.Name}: the assets hold no picture of the sky {background}.");
                Things.Add(Standing(BandedBackdropKind, "Backdrop", (0, 0))
                    .With("picture", picture)
                    .With("scroll_share", ScrollShare(0, 1))
                    .With("bands_file", SkyBandsFile)
                    .With("shines", ShiningSkySetups.Contains(setup) ? true : null));
            }
            else if (!NotPictures.Contains(background) && !turningFloor)
            {
                BackgroundScrollModes modes = state.BackgroundScrollModes;
                Placed backdrop = Standing(BackdropKind, "Backdrop", (0, 0))
                    // A background is coloured by the room's set of graphics, so its picture is kept once for each set, and the
                    // version names the one of its own set.
                    .With("picture", BackdropPicture(RoomJson.Snake(background)))
                    .With("scroll_share", ScrollShare(Share(modes.Horizontal), Share(modes.Vertical)))
                    // The escape's open sky elsewhere shines as the Landing Site's does (ShiningSkySetups).
                    .With("shines", RoomJson.Snake(background).StartsWith("scrolling_sky", StringComparison.Ordinal) ? true : null);
                backdrop.Own = RoomJson.Snake(background);
                Things.Add(backdrop);
            }
            else if (background == "null")
            {
                // What the level draws behind itself, which is kept as one picture for each set of graphics it is drawn in.
                BackgroundScrollModes modes = state.BackgroundScrollModes;
                string own = "level_" + RoomJson.Snake(state.Level.Name);
                Placed backdrop = Standing(BackdropKind, "Backdrop", (0, 0))
                    .With("picture", BackdropPicture(own) ?? throw new InvalidDataException($"{room.Name}: the assets hold no picture of the level {state.Level.Name}."))
                    .With("scroll_share", ScrollShare(Share(modes.Horizontal), Share(modes.Vertical)));
                backdrop.Own = own;
                Things.Add(backdrop);
            }

            if (room.Area == AreaId.Brinstar)
            {
                // The plants that seize Samus are blocks of the layout: one watcher finds and plays whichever the room has.
                Things.Add(Sequence("samus_eaters", "Plants", [("starts_when", RoomJson.Always()), ("data_file", "objects/samus_eater.json")]));
            }

            if (ChosenOnABossesDeath(chosenOn) && things.Any(thing => thing.Boss == "kraid"))
            {
                // A room where Kraid has been beaten shows, as it is set up, the colours his death's last fade ends on: the old
                // Kraid's body shows them as his defeated room loads.
                Things.Add(Sequence("kraid_room_colours", "KraidColours", [("starts_when", RoomJson.Always()), ("data_file", "bosses/kraid.json")]));
            }

            if (Escapes.TryGetValue(main, out (string Key, object Value)[]? escape))
            {
                // The escape starts as its room is set up. A room that is the escape's in every version, Tourian's, may be come
                // to before Mother Brain is beaten in a randomizer's game, and there it starts only once the escape has begun.
                int strength = EscapeShakes[setup];
                string reach = EscapeTilesAlone.Contains(setup) ? ShakeTiles : ShakeEverything;
                Placed escaping = Sequence("escape_room", "Escape", [
                    .. escape.Select(setting => (setting.Key, (object?)setting.Value)),
                    ("shake_strength", strength != 1 ? strength : (object?)null),
                    ("reach", reach != ShakeEverything ? reach : (object?)null),
                    ("starts_shake_afresh", EscapeStartsAfresh.Contains(setup) ? true : (object?)null),
                    .. EscapeBlasts.Select(blast => (blast.Key, (object?)blast.Value)),
                    ("starts_when", chosenOn is null
                        ? RoomJson.Any([RoomJson.None([RoomJson.Fact(RandomizerGameFact)]), RoomJson.Fact("escape_started")])
                        : RoomJson.Always()),
                ]);
                Things.Add(escaping);
            }
            else if (EscapeStartsAfresh.Contains(setup))
            {
                throw new InvalidDataException($"{room.Name}: the setup {setup} ends the escape's harder shaking, and the room has no escape to end it in");
            }

            if (setup == ShaktoolSetup)
            {
                // The watch on Shaktool's room, which records the path cleared once Samus is past its far end.
                Things.Add(Sequence("shaktool_path", "ShaktoolPath",
                    [("starts_when", RoomJson.Always()), ("cleared_past", ShaktoolPathEnd), ("remembered_as", "shaktool_cleared_path")]));
            }

            if (setup == EscapeWallSetup)
            {
                // The wall stands until Samus passes its point, and then gives way with a blast.
                Placed wall = Sequence("escape_shaft_wall", "EscapeWall", [
                    ("patch", EscapeWallPatch), ("blast_at", RoomJson.Numbers(EscapeWallBlastAt.X, EscapeWallBlastAt.Y)),
                    ("blast_shot", EscapeWallBlastShot),
                ]);
                Placed passed = PastPoint("PastEscapeWall", EscapeWallPoint, room, "open");
                Things.AddRange([wall, passed]);
                Link(passed, "target", wall);
            }

            if (setup == "OpenRescuedAnimalsPassageAndQuake")
            {
                // The way the animals left by stands open once they have been set free. The cartridge's passage shakes nothing
                // as it opens: the room's shaking is the escape's own.
                Placed relay = Sequence("relay", "AnimalsPassage", [
                    // A relay's one rule: the word it hears and the terrain patch it applies, and nothing more.
                    ("rules", new List<object> { new RoomFields { ["hears"] = "open", ["applies_patch"] = "animals_passage_open" } }),
                ]);
                Placed opens = Standing(TriggerKind, "AnimalsGone", (0, 0))
                    .With("size", whole)
                    .With("what", "open")
                    .With("only_when", RoomJson.Fact("animals_escaped"));
                Things.AddRange([relay, opens]);
                Link(opens, "target", relay);
            }

            if (setup == "SetCollectedMap")
            {
                Things.Add(Sequence("room_watch", "MapKnown", [
                    ("starts_when", RoomJson.Always()), ("until", RoomJson.Always()),
                    ("records", RoomJson.Texts([$"map revealed: {RoomJson.Snake(room.Area.ToString())}"])),
                ]));
            }

            if (room.Area == AreaId.Ceres)
                PlaceCeres(state, ChosenOnABossesDeath(chosenOn), named, landing, things);
            if (main == "ScrollingSkyLand" && named.TryGetValue("Gunship", out Placed? gunship))
            {
                Placed landingSequence = Sequence("gunship_landing", "Landing", [("starts_at_entry", "AtZebesArrival")]);
                Placed departure = Sequence("zebes_departure", "Departure", []);
                Things.AddRange([landingSequence, departure]);
                Link(landingSequence, "gunship", gunship);
                Link(gunship, "told_when_away", [departure]);
            }

            if (main == "ScrollingSkyLandWithEscapeExplosions" && named.TryGetValue("Gunship", out Placed? away))
            {
                Placed departure = Sequence("zebes_departure", "Departure", []);
                Things.Add(departure);
                Link(away, "told_when_away", [departure]);
            }

            if (main == "CrocomireRoomShaking" && named.TryGetValue("Crocomire", out Placed? crocomire))
            {
                Placed shaking = Sequence("crocomire_room_shaking", "WallRattles", [("starts_when", RoomJson.Always())], crocomire.OnlyWhen?.Copy());
                Things.Add(shaking);
                Link(shaking, "crocomire", crocomire);
            }

            if (setup == "RunStatueUnlockingAnimations")
                PlaceStatueHall(named);
            if (main == "DachoraShaftCamera")
            {
                // While the screen over the top of the shaft is open to the view, the view is drawn toward the shaft.
                Placed shaft = Sequence("dachora_shaft_camera", "ShaftCamera", [
                    ("view_above", ShaftViewAbove), ("view_left_of", ShaftViewLeftOf), ("step_pixels", ShaftStepPixels), ("starts_when", RoomJson.Always()),
                ]);
                Things.Add(shaft);
                Link(shaft, "shaft_top", named["Screen4x1"]);
            }

            if (main == "MaridiaElevatube")
            {
                // The tube takes whoever comes in at one end out at the other: a ride for each end, started by coming in there.
                foreach ((string name, string entry, double speed, double gain) in TubeRides)
                {
                    Things.Add(Sequence("tube_ride", name, [
                        ("starts_at_entry", entry), ("start_speed", speed != 0 ? speed : (object?)null), ("gain", gain != 0 ? gain : (object?)null),
                        ("top_speed", TubeRideTopSpeed), ("holds_at_x", TubeRideHoldsAtX),
                        ("late_sound", TubeRideLateSound), ("late_sound_on_update", TubeRideLateSoundOnUpdate),
                    ]));
                }
            }
        }

        /// <summary>The sequences and backdrops the version places, in order.</summary>
        internal List<Placed> Things { get; } = [];

        /// <summary>
        /// What each of those, or a thing placed before them, is given of the room: the thing, the setting, and another thing
        /// (<see cref="PlacedRef"/>) or a list of them (<see cref="PlacedRefs"/>).
        /// </summary>
        internal List<(Placed Teller, string Setting, object Target)> Links { get; } = [];

        /// <summary>Gives a thing another thing of the room as a setting.</summary>
        /// <param name="teller">The thing given it.</param>
        /// <param name="setting">The setting.</param>
        /// <param name="target">The other thing.</param>
        private void Link(Placed teller, string setting, Placed target) => Links.Add((teller, setting, new PlacedRef(target)));

        /// <summary>Gives a thing other things of the room as a setting.</summary>
        /// <param name="teller">The thing given them.</param>
        /// <param name="setting">The setting.</param>
        /// <param name="targets">The other things.</param>
        private void Link(Placed teller, string setting, IReadOnlyList<Placed> targets) => Links.Add((teller, setting, new PlacedRefs(targets)));

        /// <summary>
        /// The picture behind a room that a background or a level is, by the name it would have of its own, as the version's set
        /// of graphics colours it; null where the extractor writes none, as the statues' hall's, whose guardians are cut out of it
        /// whole.
        /// </summary>
        /// <param name="own">The name it would have of its own.</param>
        private string? BackdropPicture(string own)
        {
            string name = _sharedBackdrops.TryGetValue(own, out string? shared) ? shared : own;
            string picture = $"backdrops/{_graphics}/{name}.png";
            return _pictureExists(picture) ? picture : null;
        }

        /// <summary>What a version of one of Ceres's rooms places.</summary>
        /// <param name="state">The version.</param>
        /// <param name="ridleyGone">Whether the version is the one after Ridley has gone.</param>
        /// <param name="named">What the version has placed so far, by name.</param>
        /// <param name="landing">The room's file and entry point Ceres's elevator leads to.</param>
        /// <param name="things">Everything the version has placed so far.</param>
        private void PlaceCeres(RoomStateSettings state, bool ridleyGone, IReadOnlyDictionary<string, Placed> named,
            (string Room, string Entry) landing, IReadOnlyList<Placed> things)
        {
            string main = state.MainBehavior.Name;

            // The old station's quake is kept going by the room's doors, or its elevator room's wall, and shakes the whole room
            // but Samus; the door of Ridley's room keeps one that leaves the room's blocks still.
            bool ridleyDoor = things.Any(thing => thing.Name == "RidleyRoomDoor");
            string reach = ridleyDoor ? ShakeBackdropsAndThings : ShakeEverything;
            Placed shaking = Sequence("ceres_shaking", "Shaking", [("starts_when", RoomJson.Always()), ("reach", reach != ShakeEverything ? reach : (object?)null)]);
            Things.Add(shaking);
            List<Placed> doors = [.. things.Where(thing => thing.Name is "CeresDoor" or "RidleyRoomDoor" or "ElevatorDoor")];
            if (doors.Count > 0)
            {
                // A door takes its other colours as its room is set up once Ridley has left his: the old door chose between its
                // two looks as it was made, by whether he had yet escaped.
                Placed colours = Sequence("ceres_door_colours", "DoorColours",
                    [("starts_when", RoomJson.Fact("ceres_ridley_escaped")), ("colours_file", "objects/ceres_doors_escaping.json")]);
                Things.Add(colours);
                Link(colours, "doors", doors);
            }

            if (state.SetupBehavior.Name.Contains("Haze", StringComparison.Ordinal))
            {
                // The haze is one colour while Ridley is on the station and another once he is gone.
                string look = ridleyGone ? "effects/ceres_haze_escape.json" : "effects/ceres_haze.json";
                Things.Add(Standing(RoomFileWriter.OverlayKind, "Haze", (0, 0)).With("effect_name", "ceres_haze").With("look_file", look));
            }

            if (main == "SpawnCeresPreElevatorHallFallingDebris")
            {
                Things.Add(Sequence("ceres_debris", "Debris", [
                    ("starts_when", RoomJson.Fact("ceres_self_destruct_started")),
                    ("light_piece", "effects/ceres_debris_light.json"), ("dark_piece", "effects/ceres_debris_dark.json"),
                ]));
            }

            // The room's version after his getaway runs the same routine on the cartridge and has no floor to turn: the floor
            // and the getaway are placed only where the room has one.
            if (main == "CeresRidleyGetaway" && state.TurningFloor != RoomTurningFloor.None)
            {
                // The floor he flies off over is put away until he does: the room rests on its own picture. Nothing shows beyond
                // its edges: the cartridge's floor for his flight does not come round again, as the shaft's does.
                Placed floor = Standing(TurningFloorKind, "Floor", (0, 0))
                    .With("picture", $"backdrops/{_graphics}/ceres_ridley_floor.png")
                    .With("repeats", false)
                    .With("cut_at_room", true)
                    .With("visible", false);
                floor.Children.Add(("Capsule", Part(VisualKind, FloorCapsuleAt)));
                floor.Children.Add(("Wings", Part(VisualKind, FloorWingsAt)));
                Placed getaway = Sequence("ceres_getaway", "Getaway", [
                    // The capsule tumbles and his wings beat through the old game's own pictures, in its order.
                    ("capsule_pictures", Strings(new[] { "baby_vertical", "baby_round", "baby_horizontal", "baby_round" }.Select(FloorPicture))),
                    ("wing_pictures", Strings(new[] { "wings_raised", "wings_lowered" }.Select(FloorPicture))),
                    // What each of those pictures leaves where Samus's stride reads the pace the cartridge never wrote.
                    ("wing_leftovers_file", "objects/ceres_getaway_wings.json"),
                    ("heading_words", "text/emergency.json"), ("message", "ceres_self_destruct_warning"),
                    // The folder of the files that say how each warning is laid out, and the music of the escape.
                    ("layout_folder", "text/typed"), ("escape_music", "escape"),
                    ("subtitle", "ceres_self_destruct_subtitle"),
                    // The old getaway asks for his departure's sound on its first update, at the ordinary priority.
                    ("getaway_sound", "enemy_ceres_ridley_getaway"),
                ]);
                Things.AddRange([floor, getaway]);
                Link(getaway, "floor", floor);
                Link(getaway, "told_when_countdown_begins", [shaking]);
                if (named.TryGetValue("Ridley", out Placed? ridley))
                    Link(ridley, "told_when_gone", [getaway]);
            }

            if (main == "CeresElevatorShaft")
            {
                // The cartridge shows a room's picture from the row below the view's, and draws what stands in it where its place
                // says: the shaft, which is all the room's picture, lies a row above the room's own rows, so the black that hides
                // the landing pad until the platform lands covers its top row.
                // The platform she lands on gives off light of its own as it flickers, as the arrival's pad does (#4377); and the
                // lamp at the foot of its dock, in the colours the room's glow throbs it in (#4547).
                Placed floor = Standing(TurningFloorKind, "Floor", (0, 0))
                    .With("picture", $"backdrops/{_graphics}/ceres_elevator_shaft.png")
                    .With("lies_at", RoomJson.Numbers(0, -1));
                floor.Children.Add(("Platform", Part(VisualKind, FloorPlatformAt)));
                floor.Children.Add(("PlatformGlow", Part(EmissionKind, (0, 0), ("visual", "Platform"))));
                floor.Children.Add(("Lamp", Part(VisualKind, FloorLampAt, ("picture", FloorPicture("elevator_lamp")))));
                floor.Children.Add(("LampGlow", Part(EmissionKind, (0, 0), ("visual", "Lamp"), ("follows_colours", true))));
                Things.Add(floor);
                if (named.TryGetValue("ElevatorDoor", out Placed? elevatorDoor))
                {
                    Link(elevatorDoor, "floor", floor);
                    // It lights the elevator's pad on the floor, by turns light and dark, in the version's own pictures.
                    elevatorDoor.With("platform_pictures", Strings(new[] { "elevator_light", "elevator_dark" }.Select(FloorPicture)));
                }
                if (ridleyGone)
                {
                    Placed shaft = Sequence("ceres_shaft", "Shaft",
                        [("centre", RoomJson.Numbers(CeresShaftCentre.X, CeresShaftCentre.Y)), ("starts_when", RoomJson.Always()), ("landing_room", landing.Room), ("landing_entry", landing.Entry)]);
                    Things.Add(shaft);
                    Link(shaft, "floor", floor);
                    // The steam tilts with Samus; the room's doors do not.
                    List<Placed> steam = [.. things.Where(thing => thing.Name == "Steam")];
                    if (steam.Count > 0)
                        Link(shaft, "steam", steam);
                }
                else
                {
                    Placed arrival = Sequence("ceres_arrival", "Arrival", [
                        ("starts_at_entry", "AtCeresElevator"),
                        ("pad_timeline", "objects/ceres_arrival_pad.json"),
                        ("platform_timeline", "objects/ceres_arrival_platform.json"),
                        // The floor's own platform, which the arrival's black covers until she lands (#4548).
                        ("covers", "Floor/Platform"),
                    ]);
                    // Its pictures stand in the room, not under the sequence (no drawn thing), so they are drawn where the room is
                    // on the display.
                    Placed pad = Standing(VisualKind, "ArrivalPad", (0, 0));
                    pad.EveryVersion = true;
                    Placed platform = Standing(VisualKind, "ArrivalPlatform", (0, 0));
                    platform.EveryVersion = true;
                    // The pad gives off light of its own, as the station's lit machinery (#3999); the platform, black, none.
                    Placed glow = Standing(EmissionKind, "ArrivalPadGlow", (0, 0));
                    glow.EveryVersion = true;
                    Things.AddRange([arrival, pad, platform, glow]);
                    Link(arrival, "pad", pad);
                    Link(arrival, "platform", platform);
                    Link(glow, "visual", pad);
                }
            }
        }

        /// <summary>What the statues' hall places: the statue, and the hall's sequence that moves and shows it.</summary>
        /// <param name="named">What the version has placed so far, by name.</param>
        private void PlaceStatueHall(IReadOnlyDictionary<string, Placed> named)
        {
            // The statue is a plain thing the hall's sequence moves and shows: its base, a visual for each guardian, and a grey
            // one over each. It stands at the corner of the room's backdrop, which is the picture the statue is part of and
            // sinks with it; the hall's data says where each picture lies from there. The base is drawn over the guardians, as
            // the cartridge draws it.
            // Each guardian's eyes glow as they are lit (#3999): a glow over each that shines by its pictures' maps.
            Placed statue = Standing("group", "Statue", (0, 0));
            foreach (string guardian in Guardians)
            {
                foreach (string grey in new[] { "", "Grey" })
                    statue.Children.Add((guardian + grey, Part(VisualKind, (0, 0))));
            }

            statue.Children.Add(("Base", Part(VisualKind, (0, 0))));
            foreach (string guardian in Guardians)
            {
                statue.Children.Add((guardian + "Glow", Part(EmissionKind, (0, 0),
                    ("visual", guardian), ("glows_by_map", true), ("strength", StatueGlow))));
            }

            Placed hall = Sequence("tourian_statue_hall", StatueHall,
                [("data_file", "rooms/tourian_statue_hall.json"), ("starts_when", RoomJson.Always()), ("clear_patch", "floor_clear")]);
            Things.AddRange([statue, hall]);
            Link(hall, "statue", statue);
            Placed backdrop = Things.First(placed => placed.Name == "Backdrop");
            // The backdrop the statue is part of goes up and down with the room, as the cartridge shows it in this room whatever
            // its state's scroll says (the camera's top row and the statue's descent), so the sunk statue stays where the room
            // has it once the view goes down to the room's lower screen (#4424).
            double across = backdrop.Settings["scroll_share"] is List<object> share ? Convert.ToDouble(share[0], CultureInfo.InvariantCulture) : 1;
            if (ScrollShare(across, 1) is { } shared)
                backdrop.Settings["scroll_share"] = shared;
            else
                backdrop.Settings.Remove("scroll_share");
            Link(hall, "backdrop", backdrop);
            if (named.ContainsKey("Screen0x1"))
            {
                Link(hall, "upper_view", named["Screen0x0"]);
                Link(hall, "lower_view", named["Screen0x1"]);
            }
        }
    }
}
