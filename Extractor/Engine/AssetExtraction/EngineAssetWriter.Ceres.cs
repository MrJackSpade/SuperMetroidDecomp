using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What the space station's rooms show of their own: the floors that turn, and the pieces of ceiling that fall.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The path of one of the pictures shown on a turning floor, with the set of graphics it is coloured by.</summary>
    /// <param name="graphics">The folder name of the set of graphics.</param>
    /// <param name="picture">Which of the things on the floor it shows.</param>
    private static string CeresFloorPicture(string graphics, CeresFloorActorPicture picture) =>
        $"backdrops/{graphics}/ceres_{EngineSheets.FileName(picture.ToString())}.png";

    /// <summary>
    /// The path of the lamp at the foot of the elevator's dock, which throbs yellow as the room's glow turns (#4547): cut
    /// out of the shaft's picture as a picture of its own, a part of the floor as the platform is, so that its glow gives
    /// off light in the colours the room's glow shows it in.
    /// </summary>
    /// <param name="graphics">The folder name of the shaft's set of graphics.</param>
    private static string CeresElevatorLampPicture(string graphics) => $"backdrops/{graphics}/ceres_elevator_lamp.png";

    /// <summary>
    /// Where the lamp lies in the shaft's picture, in its pixels: the rows below the platform's slot that the glow's
    /// yellows fill, and nothing else. The room lays the floor's lamp part at the same place.
    /// </summary>
    private const int CeresElevatorLampX = 117, CeresElevatorLampY = 123, CeresElevatorLampWidth = 22, CeresElevatorLampHeight = 5;

    /// <summary>
    /// Writes the floor of each room whose floor turns, and the pictures shown on it (the elevator's pad, the capsule
    /// Ridley carries and his wings), once for each set of graphics they are coloured by, where the room scenes look
    /// for them.
    /// </summary>
    private void WriteCeresFloors()
    {
        var written = new HashSet<string>(StringComparer.Ordinal);
        foreach ((RoomDefinition _, RoomStateSettings state) in EngineLayouts.States())
        {
            string? name = state.TurningFloor switch
            {
                RoomTurningFloor.None => null,
                RoomTurningFloor.ElevatorShaft => "ceres_elevator_shaft",
                RoomTurningFloor.RidleyGetaway => "ceres_ridley_floor",
                _ => throw new InvalidDataException($"The state {state.Name} has a turning floor this does not know: {state.TurningFloor}."),
            };
            string path = $"backdrops/{GraphicsFolder(state)}/{name}.png";
            if (name is null || !written.Add(path))
                continue;
            string sheet = RoomFloorSheet.NameOf(RoomTilesets.Get(state.GraphicsSet));
            (RgbaPixel[] pixels, int width, int height) = _sheets.FrameShown(RoomBlockFamily, sheet, RoomFloorSheet.FloorFrameName);
            if (state.TurningFloor == RoomTurningFloor.ElevatorShaft)
                _tree.WritePicture(CeresElevatorLampPicture(GraphicsFolder(state)), CeresElevatorLampWidth, CeresElevatorLampHeight, CutCeresElevatorLamp(pixels, width, path), PictureSource.Made("the lamp of Ceres's elevator shaft, cut from its floor's picture"));
            _tree.WritePicture(path, width, height, pixels, PictureSource.Cut(RoomBlockFamily, sheet, RoomFloorSheet.FloorFrameName));
            foreach (CeresFloorActorPicture picture in Enum.GetValues<CeresFloorActorPicture>())
            {
                string shown = CeresFloorPicture(GraphicsFolder(state), picture);
                if (!written.Add(shown))
                    continue;
                (RgbaPixel[] own, int ownWidth, int ownHeight) = _sheets.FrameShown(RoomBlockFamily, sheet, RoomFloorSheet.PictureNameOf(picture));
                _tree.WritePicture(shown, ownWidth, ownHeight, own, PictureSource.Cut(RoomBlockFamily, sheet, RoomFloorSheet.PictureNameOf(picture)));
            }
        }
    }

    /// <summary>
    /// Takes the elevator dock's lamp out of the shaft's picture, <paramref name="pixels"/> laid in rows
    /// <paramref name="width"/> wide, leaving it clear where the lamp was, and gives the lamp's pixels.
    /// </summary>
    /// <param name="pixels">The shaft's picture, which is changed.</param>
    /// <param name="width">How many pixels a row of it has.</param>
    /// <param name="path">The shaft's picture's path, named in a failure.</param>
    /// <exception cref="InvalidDataException">The picture shows nothing where the lamp lies.</exception>
    private static RgbaPixel[] CutCeresElevatorLamp(RgbaPixel[] pixels, int width, string path)
    {
        var lamp = new RgbaPixel[CeresElevatorLampWidth * CeresElevatorLampHeight];
        bool shown = false;
        for (int y = 0; y < CeresElevatorLampHeight; y++)
        {
            for (int x = 0; x < CeresElevatorLampWidth; x++)
            {
                int at = (CeresElevatorLampY + y) * width + CeresElevatorLampX + x;
                lamp[y * CeresElevatorLampWidth + x] = pixels[at];
                shown |= pixels[at].A > 0;
                pixels[at] = new RgbaPixel(0, 0, 0, 0);
            }
        }

        if (!shown)
            throw new InvalidDataException($"The elevator shaft's picture {path} shows nothing where its dock's lamp lies.");
        return lamp;
    }

    /// <summary>
    /// Writes what each of Ridley's wing pictures leaves behind as his getaway draws it, in the order the getaway shows
    /// them (raised, then lowered): the lengths of the pictures of Samus's stride at the pace the cartridge never
    /// wrote, which it reads from where the getaway lays the wings out.
    /// </summary>
    private void WriteCeresGetawayWings()
    {
        ScreenContent screens = _cartridge.Maps.Game;
        var strideUpdates = new List<List<int>>();
        foreach (CeresGetawayWingBeat beat in new[] { CeresGetawayWingBeat.Raised, CeresGetawayWingBeat.Lowered })
            strideUpdates.Add([.. screens.CeresRidleyGetawayBoostDelays.LeftBy(beat)]);
        _tree.WriteData("objects/ceres_getaway_wings.json", new WingLeftoversData { StrideUpdates = strideUpdates }.Serialize());
    }

    /// <summary>
    /// Writes the numbers of Ridley's getaway from the station: how long he flies, how the floor he flies off over turns,
    /// shrinks and drifts, its colours at each size, how long the warning's heading shows alone, and the colours the
    /// heading flashes through.
    /// </summary>
    private void WriteCeresGetaway()
    {
        static CeresGetawaySizeData Size(int from, int lostEachUpdate, int updates) => new() { From = from, LostEachUpdate = lostEachUpdate, Updates = updates };
        static CeresGetawayDriftData Drift(int across, int down, int updates) => new() { Across = across, Down = down, Updates = updates };
        _tree.WriteData("rooms/ceres_getaway.json", new CeresGetawayData
        {
            FlightUpdates = 112,
            ShoveUpdate = 104,
            ShoveShakeStrength = 3,
            ShoveShakeUpdates = 64,
            TurnPerUpdate = 48,
            SizeCurve =
            [
                Size(2048, 0, 32), Size(2032, 16, 16), Size(1760, 32, 22), Size(1072, 0, 1), Size(1024, 32, 15),
                Size(560, 0, 1), Size(512, 32, 9), Size(240, 16, 14), Size(32, 0, 2),
            ],
            DriftCurve =
            [
                Drift(-1, -6, 12), Drift(-1, -4, 10), Drift(-1, -2, 7), Drift(-1, -1, 16), Drift(-1, 0, 35),
                Drift(0, 1, 8), Drift(1, 2, 8), Drift(2, 3, 1), Drift(2, 4, 1), Drift(3, 6, 1), Drift(3, 8, 1),
                Drift(4, 10, 1), Drift(4, 12, 1), Drift(5, 14, 1), Drift(5, 16, 1), Drift(8, 20, 1), Drift(12, 24, 1),
                Drift(16, 44, 1), Drift(20, 48, 1), Drift(32, 128, 1), Drift(32, 256, 3),
            ],
            ZoomColours = CeresGetawayZoomColours(),
            HeadingHeld = 128,
            AlarmColours = CeresGetawayAlarmColours(),
        }.Serialize());
    }

    /// <summary>
    /// The colours of the floor Ridley flies off over at each whole size it is shown at, from nearest to farthest: each
    /// the colours the size shows changed on the floor's picture and on the capsule and the wings shown on it. The old
    /// game lays the shade of the floor's size over the floor on every update of the flight.
    /// </summary>
    /// <exception cref="InvalidDataException">No room has the floor.</exception>
    private List<ColourChangeData> CeresGetawayZoomColours()
    {
        var places = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach ((RoomDefinition _, RoomStateSettings state) in EngineLayouts.States())
        {
            if (state.TurningFloor != RoomTurningFloor.RidleyGetaway)
                continue;
            string set = GraphicsFolder(state), floorSheet = RoomFloorSheet.NameOf(RoomTilesets.Get(state.GraphicsSet));
            places[$"backdrops/{set}/ceres_ridley_floor.png"] = floorSheet;
            foreach (CeresFloorActorPicture picture in Enum.GetValues<CeresFloorActorPicture>())
                places[CeresFloorPicture(set, picture)] = floorSheet;
        }

        if (places.Count == 0)
            throw new InvalidDataException("No room has the floor Ridley flies off over.");
        return EngineNames.List(RidleyFadeDefinitions.GetawayFloorZoom.Images.Select(image => ShadeChange(RidleyShades.Fade(image).Key, places)));
    }

    /// <summary>
    /// The colours the heading of the station's warning flashes through, in order: each the colours the step shows
    /// changed on the heading's lettering, whose letters are cut from the heading's picture as it is first written.
    /// </summary>
    private List<ColourChangeData> CeresGetawayAlarmColours()
    {
        string sheet = WrittenSheetWith(CeresEscapeWarningPictures.Emergency.Picture + WrittenInFront);
        var places = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [EmergencyLettering + ".json"] = [sheet] };
        return EngineNames.List(RidleyFadeDefinitions.SelfDestructAlarm.Images.Select(image => ShadeChange(RidleyShades.Fade(image).Key, WrittenFamily, places)));
    }

    /// <summary>
    /// The steps of the elevator room's glow, which its blocked door cycles, in order: each the colours the step shows
    /// changed on the room's own pictures, place by place. The old game lays each step's shade over the room's
    /// pictures: its blocks and its turning floor with what is shown on it, the sheets that have the glow.
    /// </summary>
    /// <exception cref="InvalidDataException">No room places the elevator door over the elevator's turning floor.</exception>
    private List<ColourChangeData> CeresElevatorRoomGlow()
    {
        var places = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach ((RoomDefinition _, RoomStateSettings state) in EngineLayouts.States())
        {
            if (state.TurningFloor != RoomTurningFloor.ElevatorShaft ||
                !state.EnemyPopulation.Placements.ToArray().Any(placed => placed.DefinitionId == EnemyDefinitionId.CeresElevatorDoor))
            {
                continue;
            }

            string set = GraphicsFolder(state), floorSheet = RoomFloorSheet.NameOf(RoomTilesets.Get(state.GraphicsSet));
            places[$"tiles/{set}"] = state.GraphicsSet.ToString();
            places[$"backdrops/{set}/ceres_elevator_shaft.png"] = floorSheet;
            places[CeresElevatorLampPicture(set)] = floorSheet;
            foreach (CeresFloorActorPicture picture in Enum.GetValues<CeresFloorActorPicture>())
                places[CeresFloorPicture(set, picture)] = floorSheet;
        }

        if (places.Count == 0)
            throw new InvalidDataException("No room places the elevator door over the elevator's turning floor.");
        var steps = new List<ColourChangeData>();
        for (int step = 0; step < CeresDoorShades.ElevatorRoomGlowSteps; step++)
            steps.Add(ShadeChange(CeresDoorShades.ElevatorRoomGlow(step).Key, places));
        return steps;
    }

    /// <summary>
    /// Writes the looks of what sets Samus down in the station: the pad under her feet, which flickers as an elevator's
    /// does and shows the elevator's own pictures (#5576), and the platform she is lowered to.
    /// </summary>
    private void WriteCeresArrival()
    {
        EngineSheetPictures pad = ElevatorPad();
        WriteCeresArrivalLook("objects/ceres_arrival_pad.json", CeresElevatorArrivalSegment.Pad, pad, pose => PictureOf(pad, pose switch
        {
            CeresElevatorArrivalPose.PadUnlit => EnemyFrameId.ElevatorPadUnlit,
            CeresElevatorArrivalPose.PadLit => EnemyFrameId.ElevatorPadLit,
            _ => throw new InvalidDataException($"The pad that sets Samus down in Ceres shows {pose}, which is no look of an elevator's pad."),
        }));

        const string platformFile = "objects/ceres_arrival_platform.json";
        string shown = CeresElevatorArrivalPictures.SheetName(CeresElevatorArrivalPose.Platform);
        EngineSheetPictures platform = _sheets.CutSpawnedShades(
            _tree, platformFile[..platformFile.LastIndexOf('.')], EngineSheets.SharedSpawner, [shown], CeresElevatorShades.ConcealerCleared.Key);
        WriteCeresArrivalLook(platformFile, CeresElevatorArrivalSegment.Platform, platform, pose => platform.Of(CeresElevatorArrivalPictures.SheetName(pose)));
    }

    /// <summary>Writes the timeline of one of the things that set Samus down in the station.</summary>
    /// <param name="file">The timeline's path in the tree.</param>
    /// <param name="segment">The part of the old game's arrival it plays.</param>
    /// <param name="pictures">The pictures it shows, for where they lie from its place.</param>
    /// <param name="picture">The picture of each pose, as its path in the tree.</param>
    private void WriteCeresArrivalLook(
        string file, CeresElevatorArrivalSegment segment, EngineSheetPictures pictures, Func<CeresElevatorArrivalPose, string> picture)
    {
        TimelineData timeline = EngineTimelines.Of(
            CeresElevatorArrivalAnimations.Segments, CeresElevatorArrivalAnimations.StartingWith(segment), picture, static (NoAnimationCue _) => null);
        timeline.Offset = At(pictures.OffsetX, pictures.OffsetY);
        _tree.WriteData(file, timeline.Serialize());
    }

    /// <summary>
    /// Writes the two pieces of ceiling that fall in the hall before the station's elevator: each a shot that falls
    /// faster and faster and breaks into dust where it lands.
    /// </summary>
    private void WriteCeresDebris()
    {
        EnemyProjectileDefinition old = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.CeresFallingDebris];
        foreach ((CeresFallingDebrisLook look, string name) in new[] { (CeresFallingDebrisLook.Light, "light"), (CeresFallingDebrisLook.Dark, "dark") })
        {
            string file = $"effects/ceres_debris_{name}.json";
            string frame = EnemySheetDefinitions.ProjectileFrameName(CeresFallingDebrisVisualDefinitions.ShownProjectileFrames[look]);
            EngineSheetPictures pictures = _sheets.CutSpawnedShades(_tree, file[..file.LastIndexOf('.')], EngineSheets.SharedSpawner, [frame], CeresDoorShades.Escaping.Key);
            _tree.WriteData(file, new ShotData
            {
                Damage = old.Damage,
                // The old piece gains speed before it first moves; the Godot one after. So it is launched with the
                // first gain already in its speed.
                Speed = EngineNames.Distance(CeresFallingDebrisDefinitions.StartingFallSpeed + CeresFallingDebrisDefinitions.FallAcceleration),
                Projectile = new ProjectileData
                {
                    Width = old.Radius.X * 2,
                    Height = old.Radius.Y * 2,
                    MeetingTarget = old.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? ProjectileTarget.PassesThroughAndRehits : ProjectileTarget.Ends,
                    MetByShot = ProjectileMetBy.Ignored,
                    ViewMargin = -1,
                    Standing = EngineEnemy.StandingOf(old),

                    // A piece starts with its top in the hall's ceiling. It meets the room's blocks as the cartridge's
                    // enemy shots do: by the side it leads with, where each move ends.
                    TerrainBy = ProjectileTerrainBy.LeadingSide,
                    Motion = ProjectileMoves.Falling,
                    Acceleration = EngineNames.Distance(CeresFallingDebrisDefinitions.FallAcceleration),
                    Picture = pictures.Of(frame),
                    PictureOffset = At(pictures.OffsetX, pictures.OffsetY),
                    EndingEffect = DustFile(DustExplosionAnimation.SmallDustCloud),
                    // The old piece is deleted and its dust is then one more of the things the enemies launch.
                    EndingEffectHoldsPlace = true,
                    // It is the old dust and explosions' kind, gone on its first update outside the view the enemies count.
                    EndingEffectStaysWithin = EnemyView.Extent,
                    EndingSound = EngineNames.Sound(EnemySound.CeresTileFall),
                },
            }.Serialize());
        }
    }
}
