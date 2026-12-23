using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.SaveStation;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The stations: how each looks at rest, at work and once it has nothing more to do, the arm that reaches out to
/// Samus's cannon, and the electricity of a save. A station is one picture in each look, its body with its display, but for
/// its arms, one drawing shown on either side (#5510). Its pictures are of the room's own blocks, and are one for every set
/// of graphics, as each set a room is drawn with while it has that station draws it alike (#5515). The Wrecked Ship's
/// stations without power are no stations but still things, with pictures of their own (<see cref="WriteFixtures"/>).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes every station's timelines.</summary>
    private void WriteStations()
    {
        const string directory = AssetFamilyNames.RoomObjectStationVisualDirectoryName, folder = "objects/station";
        const int block = EngineRoomObjects.Block;
        static string Frame(StationDraw draw) => EngineSheets.FileName(draw.ToString()).Replace('_', '-');

        // A station's look, placed from the station's own top-left corner. The Godot game's station stands where
        // Samus uses it from: one she runs against at the block of its left arm, in the arms' row; one she stands in
        // half a block right of the pad's left edge, three blocks above the pad. A look's blocks are counted from
        // the block the old game places the station on, which is the pad's left block or lies -leftArm blocks right
        // of the left arm. Its pictures are those of the sets of graphics the rooms are drawn with while they have the station.
        static TimelineData Display(StationAnimation animation, int stationX, int stationY, (int Left, int Top, int Columns, int Rows) covers, Func<StationDraw, string> picture)
        {
            TimelineData timeline = EngineTimelines.Of(StationAnimationDefinitions.Segments, StationAnimationDefinitions.Animations[animation], picture, static (NoAnimationCue _) => null);
            timeline.Offset = At(stationX + covers.Left * block, stationY + covers.Top * block);
            return timeline;
        }

        // The save station: Samus stands in it.
        const int savePadX = -block / 2, savePadY = 3 * block;
        PlacedSets savePlaces = SetsWhilePlacing("a save station", setup => setup is SaveStationSetup);
        (int Left, int Top, int Columns, int Rows) pod = RoomObjects.Bounds(directory, Frame(StationDraw.SaveIdle));

        // Dark between its flashes, the pod is as it is at rest: the one picture.
        foreach (string graphicsSet in savePlaces.Rooms.Keys)
        {
            if (!RoomObjects.DrawsTurned(graphicsSet, directory, Frame(StationDraw.SaveDark), Frame(StationDraw.SaveIdle), PictureTurn.None))
                throw new InvalidDataException($"A save station's pod, dark as it saves, is not as it is at rest in the graphics {graphicsSet}.");
        }

        string Pod(StationDraw draw)
        {
            string frame = Frame(draw == StationDraw.SaveDark ? StationDraw.SaveIdle : draw);
            return RoomObjects.Bounds(directory, frame) == pod
                ? ColouredPicture(folder, frame, savePlaces, null, set => RoomObjects.FrameDrawing(set, directory, frame))
                : throw new InvalidDataException($"The save station's frame {frame} does not cover the blocks its pod does at rest.");
        }

        _tree.WriteData("objects/save_station_rest.json", Display(StationAnimation.SaveIdle, savePadX, savePadY, pod, Pod).Serialize());
        _tree.WriteData("objects/save_station_working.json", Display(StationAnimation.SaveFlash, savePadX, savePadY, pod, Pod).Serialize());

        // Its values: it fills nothing before it asks to save, as the cartridge's asks at once ($84:AFEE).
        _tree.WriteData("objects/save_station.json", new SaveStationValues().Serialize());

        // Its electricity: a band that sweeps down the pod over and over while the save is made. The old game places
        // it from the pad's block and moves it a step each update.
        {
            (List<IAnimationBeat<Offset16<RoomPixels>, EnemyProjectileCommonCue>> lead, List<IAnimationBeat<Offset16<RoomPixels>, EnemyProjectileCommonCue>>? cycle) =
                EngineTimelines.Played(SaveStationElectricityAnimations.Segments, SaveStationElectricityAnimations.Discharge);
            if (cycle is not null)
                throw new InvalidDataException("The save station's electricity plays over and over, which an effect that ends cannot.");
            string band = EnemySheetDefinitions.ProjectileFrameName(EnemyProjectileFrameId.SaveStationElectricityBand);
            EngineSheetPictures pictures = _sheets.CutSpawned(_tree, "objects/station/electricity", EngineSheets.SharedSpawner, [band]);
            Offset16<RoomBlocks> from = SaveStationElectricityDefinitions.BlocksFromTrigger;
            var steps = new List<TimelineStepData>();
            foreach (IAnimationBeat<Offset16<RoomPixels>, EnemyProjectileCommonCue> beat in lead)
            {
                switch (beat)
                {
                    case AnimationBeat<Offset16<RoomPixels>, EnemyProjectileCommonCue>.Frame frame:
                        steps.Add(new TimelineStepData
                        {
                            Picture = pictures.Of(band),
                            Updates = frame.Duration,
                            Offset = At(frame.Shown.X, frame.Shown.Y),
                        });
                        break;
                    case AnimationBeat<Offset16<RoomPixels>, EnemyProjectileCommonCue>.Event { Raised: EnemyProjectileCommonCue.Signal { Kind: EnemyProjectileCommonCueKind.Delete } }:
                        // The effect is gone when its timeline ends.
                        break;
                    default:
                        throw new InvalidDataException($"The save station's electricity has a beat this does not know: {beat.GetType().Name}.");
                }
            }

            _tree.WriteData("objects/save_station_electricity.json", new TimelineData
            {
                Steps = steps,
                Offset = At(savePadX + from.X * block + pictures.OffsetX, savePadY + from.Y * block + pictures.OffsetY),
            }.Serialize());
        }

        // The stations Samus runs against, each with an arm on either side.
        IReadOnlyDictionary<StationKind, IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance>> bodies = Layouts.StationBodies();
        foreach ((StationKind kind, StationAccessRule rule) in StationAccessRuleDefinitions.Rules)
        {
            string name = EngineSheets.FileName(kind.ToString()) + "_station";
            int stationX = -rule.LeftOffset * block;
            PlacedSets places = SetsWhilePlacing($"a station of the kind {kind}", setup => setup is AccessStationSetup station && station.Station.Kind == kind);

            // A look of the whole station but its arms: what its level draws of it, with the old game's frame of its display.
            // The body reaches as far as the display does every way, so every look covers the same blocks.
            (int Left, int Top, int Columns, int Rows) covers = Covered(StationAnimationDefinitions.Segments.FramesShownBy(rule.Animation)[0]);
            Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance> Blocks(StationDraw draw)
            {
                var blocks = new Dictionary<Offset16<RoomBlocks>, RoomBlockAppearance>(bodies[kind]);
                foreach ((Offset16<RoomBlocks> place, RoomBlockAppearance shown) in _cartridge.RoomObjectFrames.Picture(directory, Frame(draw)).Cells)
                    blocks.Add(place, shown);
                return blocks;
            }

            (int Left, int Top, int Columns, int Rows) Covered(StationDraw draw)
            {
                Offset16<RoomBlocks>[] at = [.. Blocks(draw).Keys];
                int left = at.Min(cell => cell.X), top = at.Min(cell => cell.Y);
                return (left, top, at.Max(cell => cell.X) - left + 1, at.Max(cell => cell.Y) - top + 1);
            }

            string Look(StationDraw draw) =>
                ColouredPicture(folder, Frame(draw), places, null, set => RoomObjects.BlocksDrawing(set, Blocks(draw), covers));

            // Its display runs on unbroken while its arm is at work, so it has no look of its own for that.
            _tree.WriteData($"objects/{name}_rest.json", Display(rule.Animation, stationX, 0, covers, Look).Serialize());
            if (rule.AcquiredAnimation is { } acquired)
                _tree.WriteData($"objects/{name}_done.json", Display(acquired, stationX, 0, covers, Look).Serialize());

            // A refill station's data: what it fills, and that it turns away one who is full already, as the
            // cartridge's access checks do ($84:B29D, $84:B2D0, $84:B300) before its activation fills only what it
            // names ($84:8CAF, $84:8CD0).
            if (rule.Reward is StationReward.Refills { Refill: var refill })
            {
                new EngineObjectFile<StationValues>(_tree, $"objects/{name}.json")
                    .With(v => v.Refills = [AmountFilled(refill)])
                    .With(v => v.WorksWhenFull = false)
                    .Write();
            }

            // Its arms are one drawing, the left one's; the game shows it mirrored on the right. An arm's frame may also draw
            // the other side's arm at rest: only the arm's own block is the arm. The energy and the missile stations have
            // the same arms.
            static bool OwnBlock(int across, int down) => (across, down) == (0, 0);
            StationAccessObjectDefinition arm = StationAccessObjectDefinitions.Arms[new StationAccess(kind, HorizontalDirection.Left)];
            StationAccessObjectDefinition right = StationAccessObjectDefinitions.Arms[new StationAccess(kind, HorizontalDirection.Right)];
            foreach (string graphicsSet in places.Rooms.Keys)
            {
                if (!RoomObjects.DrawsTurned(graphicsSet, directory, Frame(right.Retracted), Frame(arm.Retracted), PictureTurn.FlipX, OwnBlock)
                    || !RoomObjects.DrawsTurned(graphicsSet, directory, Frame(right.Extended), Frame(arm.Extended), PictureTurn.FlipX, OwnBlock))
                    throw new InvalidDataException($"The right arm of a station of the kind {kind} is not its left one mirrored in the graphics {graphicsSet}.");
            }

            string arms = kind == StationKind.Map ? "map-arm" : "resource-arm";
            string Pose(StationAccessPose pose)
            {
                (string of, StationDraw draw) = pose == StationAccessPose.Extended ? ("extended", arm.Extended) : ("retracted", arm.Retracted);
                return ColouredPicture(folder, $"{arms}-{of}", places, null, set => RoomObjects.FrameDrawing(set, directory, Frame(draw), OwnBlock));
            }

            _tree.WriteData($"objects/{name}_arm.json", EngineTimelines.Of(
                StationAccessTimingDefinitions.Segments, StationAccessTimingDefinitions.Use, Pose,
                static (StationAccessCue cue) => cue == StationAccessCue.Disengages ? EngineNames.SoundCue(EnemySound.StationDisengaged) : null).Serialize());
        }
    }

    /// <summary>The name of the inventory amount a refill station fills.</summary>
    /// <param name="refill">Energy or missiles; any other throws.</param>
    private static string AmountFilled(StationRefill refill) => refill switch
    {
        StationRefill.Energy => "energy",
        StationRefill.Missiles => "missiles",
        _ => throw new InvalidDataException($"A station refills {refill}, which has no amount of the Godot game's."),
    };
}
