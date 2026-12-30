using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.World.RoomStates;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// What belongs to the rooms themselves: the changes to a room's blocks that no boss makes, and the picture behind
/// each room that has one of its own.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The family of sheets the rooms' blocks and backgrounds are on.</summary>
    private const string RoomBlockFamily = AssetFamilyNames.RoomBlockSheetDirectoryName;

    /// <summary>Every state of every room that has a state <paramref name="chosen"/> picks.</summary>
    /// <param name="chosen">Told each state; true for one that marks its room.</param>
    /// <param name="what">What the rooms were looked for by, named in a failure.</param>
    /// <exception cref="InvalidDataException">No room has such a state.</exception>
    private static List<(RoomDefinition Room, RoomStateSettings State)> StatesOfRoomsWith(Func<RoomStateSettings, bool> chosen, string what)
    {
        var rooms = new HashSet<RoomDefinition>();
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            if (chosen(state))
                rooms.Add(room);
        }

        if (rooms.Count == 0)
            throw new InvalidDataException($"No room {what}.");
        return [.. EngineLayouts.States().Where(placed => rooms.Contains(placed.Room))];
    }

    /// <summary>
    /// Writes the patches of the rooms' own changes: the way the rescued animals leave by, in the room they leave
    /// through; the wall that is gone from the old Tourian shaft during the escape; and what the blocks of the door of
    /// Phantoon's room are for as long as the fight lasts.
    /// </summary>
    private void WriteRoomPatches()
    {
        const string walls = AssetFamilyNames.RoomObjectRevealAndWallVisualDirectoryName;

        // A patch a room's scene names must be in the layout of every state of the room.
        foreach ((RoomDefinition room, RoomStateSettings state) in StatesOfRoomsWith(
            state => state.SetupBehavior == RoomSetupBehavior.OpenRescuedAnimalsPassageAndQuake, "opens a way for the rescued animals"))
        {
            // The old passage clears a pair of blocks with each frame of its change, the change's origin moving on
            // between them: the patch holds every pair, each where its frame draws it.
            var cells = new List<EngineLayouts.PatchCell>();
            var at = new Offset16<RoomBlocks>(0, 0);
            foreach (TerrainChangeFrame frame in ScriptedTerrainChangeDefinitions.CrateriaEscapePassage.Frames)
            {
                at += frame.MoveBefore;
                cells.AddRange(Layouts.PatchCells(walls, (RoomObjectRevealAndWallFrames.VisualId(CrateriaMainstreetEscapePassageObjectDefinitions.ClearPairDraw),
                    CrateriaMainstreetEscapePassageObjectDefinitions.OpenPassage)).Select(cell => cell with { Across = cell.Across + at.X, Down = cell.Down + at.Y }));
            }

            Layouts.Patch(room, state, "animals_passage_open",
                new Position16<RoomBlocks>(CrateriaMainstreetEscapePassageObjectDefinitions.BlockX, CrateriaMainstreetEscapePassageObjectDefinitions.BlockY),
                cells);
        }

        foreach ((RoomDefinition room, RoomStateSettings state) in StatesOfRoomsWith(
            state => state.SetupBehavior == RoomSetupBehavior.AutoDestroyWallDuringEscape, "loses a wall during the escape"))
        {
            Layouts.Patch(room, state, "escape_wall_destroyed",
                new Position16<RoomBlocks>(OldTourianEscapeShaftWallObjectDefinitions.BlockX, OldTourianEscapeShaftWallObjectDefinitions.BlockY),
                Layouts.PatchCells(walls, (RoomObjectRevealAndWallFrames.VisualId(OldTourianEscapeShaftWallObjectDefinitions.OpenWallDraw),
                    OldTourianEscapeShaftWallObjectDefinitions.OpenedWall)));
        }

        // The doorway the first escape room's gate shuts, as its level has it: a randomizer's world leads through it (#5058).
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.TourianEscape1))
        {
            RoomObjectPlacement gate = state.ObjectPopulation.Placements.ToArray().Single(placement => placement.Setup is MotherBrainEscapeRoomGateSetup);
            RoomBlockShapeCell[] shape = [.. MotherBrainEscapeGateDraws.Family.Shape(MotherBrainEscapeGateDraw.Closed).Cells];
            Layouts.Patch(room, state, "escape_gate_gone", gate.Block, shape.Select(part => Layouts.AsLevel(state, gate.Block, part.Cell.X, part.Cell.Y)));
            // What the gate's object draws shut, which the room's colour effects are shown on (WriteFixtureColours).
            _drawnByChanges.TryAdd((room, GraphicsFolder(state), EscapeGateFolder["objects/".Length..]), Layouts.Drawn(EscapeGateFolder, state,
                [.. Layouts.PatchCells(AssetFamilyNames.RoomObjectEscapeGateVisualDirectoryName,
                    (MotherBrainEscapeGateDrawKeys.Written.Of(MotherBrainEscapeGateDraw.Closed), MotherBrainEscapeGateDraws.Family.Shape(MotherBrainEscapeGateDraw.Closed)))]));
            // The gate is a thing placed where its object is, there until the patch takes it away.
            Layouts.PlaceFixture(room, state, new FixturePlaceData
            {
                Kind = "thing", Name = EscapeGateFolder["objects/".Length..], Pictured = EscapeGateFolder["objects/".Length..], Column = gate.Block.X, Row = gate.Block.Y,
                Columns = 1, Rows = 1, Links = 1, HiddenWhileChanged = ["escape_gate_gone"],
            });
        }

        // The entrance's treadmill: the door come in by starts its belt one way, and with the ship's power it carries.
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.WreckedShipEntrance))
        {
            Layouts.PatchTreadmill(room, state, "treadmill_rightwards", WreckedShipTreadmillDirection.Rightwards);
            Layouts.PatchTreadmill(room, state, "treadmill_leftwards", WreckedShipTreadmillDirection.Leftwards);
        }

        // The old fight door is the door's column of door blocks and, beside it, the shootable block over three cells
        // that continue it, where the room's grey cap stands. Shots that meet that block find the cap, sealed until
        // Phantoon is dead, and are duds. A door's cap here is the room's barrier, and the layout leaves its blocks
        // open for it, so the patch does too: the fight door only changes what the door looks like, and the cap,
        // put out of sight, is still what stops Samus and takes her shots. What the door looks like then is a thing
        // placed in the room, shown while the patch is applied (WritePhantoonFightDoor, #5550).
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States().Where(placed => placed.Room == RoomDefinitions.Phantoon))
        {
            // Until the door is drawn its top block is held solid, showing what it showed: the doorway, a thing placed in
            // the room, which is there until the fight door is drawn in its place (#5504).
            Layouts.Patch(room, state, FightDoorHeldPatch, PhantoonDoorChangeDefinitions.Block,
                [new EngineLayouts.PatchCell(0, 0, RoomCollisionType.SolidBlock, null, BlockMirroring.None, ShownByAThing: true)]);
            // The doorway the fight door is drawn over is hidden while it is.
            Layouts.HideFixturesUnder(room, state, FightDoorPatch, [.. EngineLayouts.Doorways.Select(doorway => doorway.Name)]);
            Layouts.Patch(room, state, FightDoorPatch, PhantoonDoorChangeDefinitions.Block,
                Layouts.PatchCells(AssetFamilyNames.RoomObjectPhantoonDoorVisualDirectoryName,
                    (PhantoonDoorDrawKeys.Written.Of(PhantoonDoorDraw.FightDoor), PhantoonDoorObjectDrawDefinitions.Shapes[PhantoonDoorDraw.FightDoor]))
                    .Select(cell => cell with
                    {
                        Block = null,
                        Mirroring = BlockMirroring.None,
                        ShownByAThing = true,
                        Collision = cell.Collision switch
                        {
                            RoomCollisionType.DoorBlock => RoomCollisionType.DoorBlock,
                            RoomCollisionType.ShootableBlock or RoomCollisionType.VerticalExtension => RoomCollisionType.Air,
                            var other => throw new InvalidDataException($"Phantoon's fight door draws a block that is {other}, which this does not know."),
                        },
                    }));
        }
    }

    /// <summary>The patches of Phantoon's room that are applied while his door is drawn for the fight, and while its top block is held solid until the door changes.</summary>
    internal const string FightDoorPatch = "fight_door", FightDoorHeldPatch = "fight_door_held";

    /// <summary>The name of the folder a set of graphics' pictures are kept in, which a room's content puts for the set's place in a path.</summary>
    /// <param name="state">A room's state, of which only the set of graphics is read.</param>
    private static string GraphicsFolder(RoomStateSettings state) => EngineRoomObjects.GraphicsName(state.GraphicsSet.ToString());

    /// <summary>The path of the picture behind a room, as the room scenes name it, with the folder of the set of graphics it is coloured by.</summary>
    /// <param name="state">The room's state, whose set of graphics names the folder.</param>
    /// <param name="background">The picture, whose name is the file's, or which shares one named for what it shows (<see cref="EngineBackdropNames"/>).</param>
    private static string BackdropPath(RoomStateSettings state, LibraryBackground background) =>
        $"backdrops/{GraphicsFolder(state)}/{EngineBackdropNames.Of(EngineSheets.FileName(background.Name))}.png";

    /// <summary>
    /// The extracted sheet that holds the picture behind one state of a room; null for a state with none of its own:
    /// one whose level draws it, one a boss draws on, or one whose floor turns.
    /// </summary>
    /// <param name="state">The state, whose background, set of graphics and running behaviour choose the sheet.</param>
    private static string? BackdropSheet(RoomStateSettings state)
    {
        if (state.Background is not { } background || state.TurningFloor != RoomTurningFloor.None || background == LibraryBackgroundDefinitions.KraidAlive)
            return null;
        TilesetDefinition tileset = RoomTilesets.Get(state.GraphicsSet);
        return background.View switch
        {
            LibraryBackgroundView.Picture => RoomBackgroundImage.NameOf(background, LibraryBackgroundPicture.Ordinary, tileset),
            LibraryBackgroundView.SkyRows => RoomBehaviorPictureDefinitions.MainSkies.TryGetValue(state.MainBehavior, out ScrollingSky sky)
                ? RoomBackgroundImage.SkyNameOf(sky, tileset)
                : throw new InvalidDataException($"The state {state.Name} shows the sky's rows but scrolls no sky."),
            LibraryBackgroundView.BossBody or LibraryBackgroundView.Nothing => null,
            _ => throw new InvalidDataException($"The background {background.Name} is of a kind this does not know: {background.View}."),
        };
    }

    /// <summary>
    /// Writes, for each set of graphics, the colours of its tiles a door's fade leaves lit: the cartridge fades every
    /// colour to black through a door but a handful, and a room's tiles drawn in those stay lit through the door's
    /// scroll, the doors' frames among them. A door between two rooms that both show their tiles through it keeps a
    /// few more. A colour lit in one region of the tiles' pictures and faded in another is written with the region.
    /// </summary>
    private void WriteDoorLitColours()
    {
        static string Written(int colour, int region)
        {
            string hex = colour.ToString("x6", System.Globalization.CultureInfo.InvariantCulture);
            return region == ShadeSwap.Everywhere ? hex : $"{hex}/{region}";
        }

        foreach (RoomGraphicsSet set in EngineLayouts.States().Select(placed => placed.State.GraphicsSet).Distinct())
        {
            string sheet = set.ToString();
            List<string> Lit(SuperMetroid.Core.Assets.PictureShade dark) =>
                [.. _sheets.ShadeKeeps(RoomBlockFamily, sheet, dark.Key).Select(kept => Written(kept.Colour, kept.Region))];
            _tree.WriteData($"tiles/{EngineRoomObjects.GraphicsName(sheet)}/door_lit.json", new DoorLitData
            {
                Lit = Lit(SuperMetroid.Core.World.DoorFadeShades.BackgroundDark),
                LitBetweenCommonRooms = Lit(SuperMetroid.Core.World.DoorFadeShades.BackgroundDarkBetweenCommonRooms),
            }.Serialize());
        }
    }

    /// <summary>
    /// Writes the pace of the passage through every door: the scroll moves the view four pixels an update
    /// (<c>$80:AE9D</c> and its fellows), and the fades out and in change the colours in twelve parts
    /// (<c>$82:D962</c>).
    /// </summary>
    private void WriteDoorPassage() => _tree.WriteData("rooms/door_passage.json", new DoorPassageData
    {
        ScrollStep = 4,
        FadeParts = 12,
        CartridgeViewStep = 4,
        ElevatorDownWaitUpdates = 48,
        SetupWaitUpdates = 2,
        ScrollDown = 224,
        UpwardViewSnap = 32,
    }.Serialize());

    /// <summary>The file of the bands a scrolling sky drifts in, which every room with such a sky shares.</summary>
    internal const string SkyBandsFile = "backdrops/scrolling_sky_bands.json";

    /// <summary>Writes the bands of the scrolling sky: from the top of the room down, the row each begins at and how far it drifts an update.</summary>
    private void WriteSkyBands()
    {
        var bands = new List<BackdropBandData>();
        foreach (SuperMetroid.Core.Fx.SkyBand band in SuperMetroid.Core.Fx.ScrollingSkyBandDefinitions.Bands)
            bands.Add(new BackdropBandData { From = band.TopRow, Drift = EngineNames.Distance(band.Drift.Speed) });
        _tree.WriteData(SkyBandsFile, new BackdropBandsData { Bands = bands, To = SuperMetroid.Core.Fx.ScrollingSkyBandDefinitions.EndRow }.Serialize());
    }

    /// <summary>
    /// Writes the picture behind every room that has one of its own, once for each set of graphics it is coloured by:
    /// drawn once however many rooms' states show it, and moved where a state's effect moves it. One that a level draws
    /// behind itself too was written with the rooms' tiles. What the hall of the statue at the way into Tourian has there is
    /// two of its guardians and nothing more, which are the hall's own pictures (<see cref="WriteStatueHall"/>).
    /// </summary>
    /// <exception cref="InvalidDataException">Two backgrounds given one picture do not show the same (<see cref="EngineBackdropNames"/>).</exception>
    private void WriteBackdrops()
    {
        WriteSkyBands();
        var drawn = new Dictionary<string, (RgbaPixel[] Pixels, int Width, int Height, int[]? Regions)>(StringComparer.Ordinal);
        var cut = new HashSet<(string Path, string Sheet)>();
        var moving = new Dictionary<string, (HashSet<string> Sheets, List<(string Path, RgbaPixel[] Pixels)> Pictures)>(StringComparer.Ordinal);
        foreach ((RoomDefinition _, RoomStateSettings state) in EngineLayouts.States())
        {
            if (BackdropSheet(state) is not { } sheet || HoldsTourianStatue(state))
                continue;
            string path = BackdropPath(state, state.Background!);
            if (cut.Add((path, sheet)))
            {
                (RgbaPixel[] pixels, int width, int height) = _sheets.FrameShown(RoomBlockFamily, sheet, RoomBackgroundImage.FrameName);
                int[]? regions = _sheets.HasRegions(RoomBlockFamily, sheet) ? _sheets.FrameRegions(RoomBlockFamily, sheet, RoomBackgroundImage.FrameName) : null;
                if (!drawn.TryGetValue(path, out var before) && _tree.Holds(path))
                    before = drawn[path] = DrawnByLevel(path);
                if (before.Pixels is null)
                {
                    drawn[path] = (pixels, width, height, regions);
                    _tree.WritePicture(path, width, height, pixels, PictureSource.Cut(RoomBlockFamily, sheet, RoomBackgroundImage.FrameName));
                    if (regions is not null)
                        _tree.WriteRegionMap(path, width, height, regions, PictureSource.Cut(RoomBlockFamily, sheet, RoomBackgroundImage.FrameName));
                }
                else if ((width, height) != (before.Width, before.Height) || !pixels.AsSpan().SequenceEqual(before.Pixels) || !EngineBackdropNames.SameRegions(regions, before.Regions))
                {
                    throw new InvalidDataException($"The background on the sheet {sheet} does not show what the picture it is given, {path}, does.");
                }
            }

            var still = drawn[path];
            WriteMovingBackdrop(state, sheet, still.Pixels, still.Width, still.Height, moving);
        }
    }

    /// <summary>What a level draws behind itself, for the picture at <paramref name="path"/> that a background of the old game's shows too.</summary>
    /// <param name="path">The picture's path, already written for the level.</param>
    /// <exception cref="InvalidDataException">No level draws the picture, or the level's has a part in front of the room's things, which a background has not.</exception>
    private (RgbaPixel[] Pixels, int Width, int Height, int[]? Regions) DrawnByLevel(string path)
    {
        foreach ((RoomDefinition _, RoomStateSettings state) in EngineLayouts.States())
        {
            if (state.Background is null && EngineLayouts.LevelBackgroundPath(state, GraphicsFolder(state)) == path
                && Layouts.LevelBackgroundOf(state) is { Any: true, AnyInFront: false } level)
                return (level.Behind, level.Width, level.Height, level.Regions);
        }

        throw new InvalidDataException($"The picture {path} was given before the backdrops, and no level draws it whole behind its room.");
    }

    /// <summary>
    /// Writes the pictures a room's backdrop steps through, where the room's effect sets going an animation of
    /// blocks that changes blocks of the picture behind it, as the cartridge's does the screen of the Wrecked Ship's
    /// experiment room and the lake of Crateria's ocean: the whole picture once for each picture the animation shows,
    /// one it comes back to not again, and a data file beside the backdrop, named for the animation, that lists them in
    /// the order shown with how long each is shown.
    /// </summary>
    /// <param name="state">The room's state, whose effects set the animations going.</param>
    /// <param name="sheet">The sheet the picture behind the room is on.</param>
    /// <param name="still">The picture as it rests, row by row, which is not changed.</param>
    /// <param name="width">How many pixels a row of it has.</param>
    /// <param name="height">How many rows it has.</param>
    /// <param name="written">
    /// What has been written so far, by how its files' names begin: the sheets it was made from, and its pictures in the
    /// order shown. What another sheet's animation shows by the same name is held to it.
    /// </param>
    /// <exception cref="InvalidDataException">
    /// A block of the picture changes with more than the one animation, its pictures show for different lengths, or two
    /// backgrounds given one name do not move alike.
    /// </exception>
    private void WriteMovingBackdrop(RoomStateSettings state, string sheet, RgbaPixel[] still, int width, int height,
        Dictionary<string, (HashSet<string> Sheets, List<(string Path, RgbaPixel[] Pixels)> Pictures)> written)
    {
        List<SuperMetroid.Core.Fx.BlockAnimation> going = [.. (state.Fx?.Effects ?? []).SelectMany(effect => effect.BlockAnimations).Distinct()];
        if (going.Count == 0)
            return;
        if (!_families.RoomBlocks.Backgrounds.TryGetValue(sheet, out IReadOnlyList<RoomBackgroundCell>? cells))
            return;
        string blockSheet = RoomBlockSheet.NameOf(RoomTilesets.Get(state.GraphicsSet));
        const int cellSize = RoomGridConversions.BlockPixels;
        int columns = width / cellSize;
        string backdrop = BackdropPath(state, state.Background!);
        foreach (SuperMetroid.Core.Fx.BlockAnimation animation in going)
        {
            string input = $"animation {SuperMetroid.Core.Fx.BlockAnimationFrames.Frame(animation, "idle 0").Animation.Name}";
            var moved = new List<(int X, int Y, string Picture)>();
            foreach (RoomBackgroundCell cell in cells)
            {
                string[] inputs = [.. cell.Inputs.Select(named => named.Token)];
                if (!inputs.Contains(input, StringComparer.Ordinal))
                    continue;
                if (inputs.Length != 1)
                    throw new InvalidDataException($"A block of the background {sheet} changes with {string.Join(", ", inputs)}, and a backdrop is moved by one animation.");
                int at = cell.Cell;
                moved.Add((at % columns * cellSize, at / columns * cellSize, cell.Picture));
            }

            if (moved.Count == 0)
                continue;
            List<TimelineStepData> played = EngineTimelines.Of<ArtworkFrame, SuperMetroid.Core.Animation.NoAnimationCue>(
                [], SuperMetroid.Core.Fx.BlockAnimationLoopDefinitions.IdleLoops[animation]
                    .Select(SuperMetroid.Core.Animation.IAnimationBeat<ArtworkFrame, SuperMetroid.Core.Animation.NoAnimationCue> (beat) => beat),
                frame => frame.Name, _ => null).Steps;
            List<(string Shown, int Updates)> steps = [.. played.Select(step => (step.Picture!, step.Updates))];
            if (steps.Select(step => step.Updates).Distinct().Count() != 1)
                throw new InvalidDataException($"The animation {animation} shows its pictures for different lengths of time, which a backdrop cannot.");
            string stem = $"{backdrop[..^".png".Length]}_{EngineSheets.FileName(animation.ToString())}";
            bool first = !written.TryGetValue(stem, out var before);
            if (!first && !before.Sheets.Add(sheet))
                continue;
            var pictures = new List<(string Path, RgbaPixel[] Pixels)>();
            foreach ((string shown, int _) in steps)
            {
                var whole = new Canvas(0, 0, width, height);
                whole.Lay(still, width, height, 0, 0);
                foreach ((int x, int y, string picture) in moved)
                {
                    (RgbaPixel[] block, int blockWidth, int blockHeight) = _sheets.FrameShown(RoomBlockFamily, blockSheet, $"{picture}|{input}={shown}");
                    whole.Lay(block, blockWidth, blockHeight, x, y);
                }

                int again = pictures.FindIndex(earlier => earlier.Pixels.AsSpan().SequenceEqual(whole.Pixels));
                pictures.Add((again >= 0 ? pictures[again].Path : $"{stem}_{EngineSheets.FileName(shown)}.png", whole.Pixels));
            }

            if (!first)
            {
                if (pictures.Count != before.Pictures.Count || pictures.Zip(before.Pictures).Any(pair =>
                    pair.First.Path != pair.Second.Path || !pair.First.Pixels.AsSpan().SequenceEqual(pair.Second.Pixels)))
                    throw new InvalidDataException($"The background on the sheet {sheet} does not move as the pictures it is given, {stem}, do.");
                continue;
            }

            written[stem] = ([sheet], pictures);
            foreach ((string path, RgbaPixel[] pixels) in pictures.DistinctBy(picture => picture.Path))
                _tree.WritePicture(path, width, height, pixels, PictureSource.Made("a room's background with its moving blocks laid on it where they stand"));
            _tree.WriteData(stem + ".json", new MovingBackdropData { Pictures = [.. pictures.Select(picture => picture.Path)], Updates = steps[0].Updates }.Serialize());
        }
    }
}
