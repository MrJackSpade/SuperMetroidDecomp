using System.Globalization;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.NoobTube;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The glass tube of Maridia. The cartridge draws the tube with its room's blocks: here its glass is one picture, which it
/// shows while it is whole, and the mouths of the pipe at its ends are still things of their own, whole until it breaks and torn
/// from then on (#5578). What is solid of them is the room's, so breaking it is a patch of the room's layouts. Its crack and the
/// shards the crack flies apart in are effects, and the shards it bursts into and the bubbles let out are its own, shown by their
/// timelines.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The room layouts once they are built, null until then; read through <see cref="Layouts"/>.</summary>
    private EngineLayouts? _layouts;

    /// <summary>The room layouts, to be given patches; there once they have been built.</summary>
    /// <exception cref="InvalidOperationException">A part written alongside the rooms asks for them, or they are asked for before they are built.</exception>
    private EngineLayouts Layouts => _alongsideTheRooms.Value
        ? throw new InvalidOperationException("A part written alongside the rooms asks for their layouts: it belongs with the rooms (RoomParts).")
        : _layouts ?? throw new InvalidOperationException("The layouts are given a patch before they are built.");

    /// <summary>Every placement of one kind of the old game's room objects, with the room and the state of it the placement is in.</summary>
    /// <typeparam name="TSetup">The setup that tells the kind of object apart.</typeparam>
    private static IEnumerable<(RoomDefinition Room, RoomStateSettings State, RoomObjectPlacement Placement)> Placed<TSetup>()
        where TSetup : RoomObjectPlacementSetup
    {
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            foreach (RoomObjectPlacement placement in state.ObjectPopulation.Placements.ToArray())
            {
                if (placement.Setup is TSetup)
                    yield return (room, state, placement);
            }
        }
    }

    /// <summary>The name of the patch that is the glass tube broken open.</summary>
    private const string TubeOpenPatch = "tube_open";

    /// <summary>Writes the glass tube: its picture whole, the mouths of the pipe at its ends, the patch that opens it, its effects and its data.</summary>
    /// <exception cref="InvalidDataException">No state of its room draws it whole.</exception>
    private void WriteGlassTube()
    {
        const string directory = AssetFamilyNames.RoomObjectNoobTubeVisualDirectoryName, name = EngineLayouts.GlassTubeName;
        string folder = FixtureFolder(name);
        static string Frame(NoobTubeDraw draw) => EngineSheets.FileName(draw.ToString()).Replace('_', '-');
        static (string, RoomBlockShape) Drawn(NoobTubeDraw draw) => (Frame(draw), NoobTubeObjectDraws.Family.Shape(draw));

        // Broken, the tube's upper rows and then its lower rows are cleared, and last the block the old game placed
        // it on shows as its rim. Every state of the room that has the tube has the patch: one the tube is already
        // broken in is given it too, and there it changes nothing. The others draw it whole. What the patch draws are the
        // torn mouths of the pipe, things placed in the room and shown while it is applied.
        bool whole = false;
        foreach ((RoomDefinition room, RoomStateSettings state, RoomObjectPlacement placement) in Placed<NoobTubeSetup>())
        {
            foreach ((ThingInBlocks part, EngineLayouts.LaidBlocks drawn) in Layouts.DrawnGlassTube(room, state, placement))
            {
                WriteFixturePicture(part.Pictured, state, drawn, PictureSource.Made("a part of Maridia's glass tube laid from the blocks its room's level draws it with"));
                whole |= part.Name == name;
            }

            // Of two blocks a frame after another draws at one place the later is seen.
            var open = new Dictionary<(int Across, int Down), EngineLayouts.PatchCell>();
            foreach (EngineLayouts.PatchCell cell in Layouts.PatchCells(
                directory, Drawn(NoobTubeDraw.UpperRowsOpen), Drawn(NoobTubeDraw.LowerRowsOpen), Drawn(NoobTubeDraw.Opened)))
            {
                open[(cell.Across, cell.Down)] = cell;
            }

            foreach (ThingInBlocks mouth in EngineLayouts.TornTubeMouths(room, placement))
                LeaveToATornMouth(mouth, state, open, mouth.Column - placement.Block.X);
            Layouts.Patch(room, state, TubeOpenPatch, placement.Block, open.Values);

            // Every state has the pipe's mouths, whole until the tube breaks, then torn: in one where it is broken already, the
            // patch is applied as the room is entered.
            foreach ((ThingInBlocks mouth, bool torn) in EngineLayouts.WholeTubeMouths(room, placement).Select(mouth => (mouth, false))
                .Concat(EngineLayouts.TornTubeMouths(room, placement).Select(mouth => (mouth, true))))
            {
                Layouts.PlaceFixture(room, state, new FixturePlaceData
                {
                    Kind = "thing", Name = mouth.Name, Pictured = mouth.Pictured, Column = mouth.Column, Row = mouth.Row, Columns = mouth.Cells.Max(cells => cells.Length),
                    Rows = mouth.Cells.Count, Turn = mouth.MirrorOf is null ? 0 : (int)mouth.Turn, Links = 1,
                    ShownWhileChanged = torn ? TubeOpenPatch : "", HiddenWhileChanged = torn ? [] : [TubeOpenPatch],
                });
            }
        }

        if (!whole)
            throw new InvalidDataException("No state of its room draws the glass tube whole, so it has no picture.");

        foreach (string mouth in new[] { EngineLayouts.TubeMouthName, EngineLayouts.TornTubeMouthName })
        {
            WriteFixtureFile(mouth, mouth, [0]);
            WriteFixtureFile($"{mouth}_mirrored", mouth, [0]);
        }

        static NoobTubeProjectileFrame[] FramesOf(Animation<NoobTubeProjectileSegment> animation) =>
            [.. EngineTimelines.Played(NoobTubeProjectileAnimations.Segments, animation).Lead.Select(beat => beat.ShownFrame).OfType<NoobTubeProjectileFrame>().Distinct()];
        (string crack, List<string> flying, List<string> flyingMirrored) = WriteCrack(folder);

        // The shards and the bubbles are the tube's own, which it moves and shows by their timelines' cues: a shard
        // shown at its mirror image too, when a piece sets off, when it begins to sway, and when it is gone. Each frame
        // is a step, with the cues raised before it; cues raised after the last frame come on a step of their own. A
        // shard the old game hides on alternate updates is shown on every one, the owner's ruling (#3743, #2639).
        static string? PieceCue(NoobTubeProjectileCue cue) => cue.Kind switch
        {
            NoobTubeProjectileCueKind.FlickerReflected => "reflected",
            NoobTubeProjectileCueKind.FlickerHidden => null,
            NoobTubeProjectileCueKind.StartBubbleRise => "rise",
            NoobTubeProjectileCueKind.AssignShardFallingAngle or NoobTubeProjectileCueKind.AssignBubbleFallingAngle => "sway",
            NoobTubeProjectileCueKind.StartShardFall or NoobTubeProjectileCueKind.StartBubbleFall => "fall",
            NoobTubeProjectileCueKind.Delete => "end",
            _ => throw new InvalidDataException($"A piece of the glass tube raises {cue.Kind}, which this does not know."),
        };
        TimelineData Piece(Animation<NoobTubeProjectileSegment> animation, Func<EnemyProjectileFrameId, string> pictureOf, Point offset)
        {
            (List<IAnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>> beats, List<IAnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>>? cycle) =
                EngineTimelines.Played(NoobTubeProjectileAnimations.Segments, animation);
            if (cycle is not null)
                throw new InvalidDataException("A piece of the glass tube goes round and round, where the tube's pieces are each gone in the end.");
            var steps = new List<TimelineStepData>();
            var cues = new List<string>();
            void Add(string picture, int updates)
            {
                var step = new TimelineStepData { Picture = picture, Updates = updates };
                if (cues.Count > 0)
                {
                    step.Cues = cues;
                    cues = [];
                }

                steps.Add(step);
            }

            foreach (IAnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue> beat in beats)
            {
                switch (beat)
                {
                    case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Frame frame:
                        Add(pictureOf(frame.Shown.Shown), frame.Duration);
                        break;
                    case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Event raised:
                        if (PieceCue(raised.Raised) is { } cue)
                            cues.Add(cue);
                        break;
                    default:
                        throw new InvalidDataException($"A piece of the glass tube has a beat this does not know: {beat}.");
                }
            }

            if (cues.Count > 0)
                Add("", 1);
            return new TimelineData { Steps = steps, Offset = offset };
        }

        // Each shard flies out from the crack and then sinks. The old game draws one, by turns, at its own column and
        // as its mirror image across the tube; the Godot game draws both at once (#3743), from the one sprite (#5513). Two
        // shards that are one drawing flipped show one sprite too, one of them turned.
        var shards = new List<string>();
        var sprites = new List<PictureOfAShownDrawing>();
        for (int index = 0; index < NoobTubeDebrisDefinitions.Shards.Length; index++)
        {
            NoobTubeShard shard = NoobTubeDebrisDefinitions.Shards[index].Start is NoobTubePieceStart.ShardFlight flight
                ? flight.Shard
                : throw new InvalidDataException("A shard of the glass tube does not start as a shard in flight.");
            string file = $"{folder}/shard_{index + 1}.json";
            Animation<NoobTubeProjectileSegment> animation = NoobTubeProjectileAnimations.ShardAnimations[shard];
            NoobTubeProjectileFrame[] shown = FramesOf(animation);
            if (shown.Length != 1)
                throw new InvalidDataException($"The glass tube's shard {shard} shows {shown.Length} pictures, where a shard is one sprite.");
            (string sprite, Point at, PictureTurn turn) = ShardSprite(folder, shown[0], sprites);
            TimelineData timeline = Piece(animation, _ => sprite, at);
            if (turn != PictureTurn.None)
                timeline.Turn = (int)turn;
            _tree.WriteData(file, timeline.Serialize());
            shards.Add(file);
        }

        // The bubbles let out rise the whole of their short lives, and sway as they go.
        string bubble = $"{folder}/bubble.json";
        Animation<NoobTubeProjectileSegment> rising = NoobTubeProjectileAnimations.StartingAt[NoobTubeProjectileSegment.ReleasedAirBubble];
        (Dictionary<EnemyProjectileFrameId, string> bubbles, Point bubblesAt) = WriteTubePictures(folder, FramesOf(rising).Select(frame => frame.Shown));
        _tree.WriteData(bubble, Piece(rising, frame => bubbles[frame], bubblesAt).Serialize());

        const int block = EngineRoomObjects.Block;
        string intact = $"{folder}/{EngineRoomObjects.GraphicsPlaceholder}/{name}.png";

        // Twice the column of the room a shard is mirrored across, counted along the edges between the room's pixels: the
        // middle of the pixels of column 128, which the cartridge draws every mirror image across but one, or the edge at
        // their left, which it draws the last shard's across.
        const int acrossColumn = 257, acrossEdge = 256;
        static GlassTubeShardData Flight(int x, int y, double across, double down, int? mirrorSpan) => new()
        {
            From = At(x, y),
            Speed = new FinePoint { X = Pixels.FromNumber(across), Y = Pixels.FromNumber(down) },
            MirrorSpan = mirrorSpan,
        };
        new EngineObjectFile<GlassTubeValues>(_tree, "objects/glass_tube.json")
            // Its glass begins a block to the right of where it is placed, stays whole while the crack spreads over it, and is
            // gone as it bursts: what is left are the torn mouths of the pipe, things of their own.
            .With(v => v.PictureOffset = At(block, 0))
            .With(v => v.IntactPicture = intact)
            .With(v => v.CrackingPicture = intact)
            .With(v => v.ShatteredPicture = "")
            .With(v => v.CrackEffect = crack)
            .With(v => v.FlyingShards = flying)
            .With(v => v.MirroredFlyingShards = flyingMirrored)
            .With(v => v.BubbleTimeline = bubble)
            .With(v => v.OpenPatch = TubeOpenPatch)
            .With(v => v.BreakSound = EngineNames.SoundOrStop(NoobTubeObjectDefinitions.BreakSound))
            .With(v => v.DudSound = EngineNames.SoundOrStop(NoobTubeObjectDefinitions.IneffectiveShotSound))
            .With(v => v.Shards = shards)
            .With(v => v.CrackAt = At(96, 48))
            // Where each shard starts from the crack, how it flies, and what it is mirrored across; none for the one shown
            // at its own column alone.
            .With(v => v.ShardFlights =
            [
                Flight(-56, 8, -1.5, 1.25, acrossColumn), Flight(-64, -12, -1.5, -1, acrossColumn),
                Flight(-20, -26, -0.625, -1.625, acrossColumn), Flight(-40, -24, -1.125, -1.125, acrossColumn),
                Flight(-64, -32, -1.125, -1.125, acrossColumn), Flight(-48, 28, -1.25, 1.75, acrossColumn),
                Flight(-24, 16, -0.375, 2.25, acrossColumn), Flight(-40, -8, -1.375, -0.375, acrossColumn),
                Flight(0, -24, 0, -1.125, null), Flight(-8, 16, -0.25, 1.5, acrossEdge),
            ])
            .With(v => v.Bubbles = [At(40, 80), At(80, 72), At(104, 84), At(120, 32), At(152, 64), At(184, 84)])
            .With(v => v.BubbleSpeed = new FinePoint { X = Pixels.Zero, Y = Pixels.FromWhole(-5) })
            .With(v => v.ShardSinkSpeed = Pixels.FromNumber(0.75))
            .With(v => v.ShardSwaySteps = 1)
            .With(v => v.BubbleSwaySteps = 2)
            .With(v => v.ShatteredUpdates = 96)
            .With(v => v.ShardGoneBelowView = 288)
            // The one block a power bomb's blast must reach.
            .Collider("Hurtbox", 0, 0, block, block)
            .Write();
    }

    /// <summary>
    /// Writes the picture of a torn mouth of the pipe as the change that opens the glass tube draws it, which the level of a state
    /// that has the tube broken already must draw the same, and leaves what the change's blocks show there to it.
    /// </summary>
    /// <param name="mouth">The torn mouth, whose cells the change draws.</param>
    /// <param name="state">The state whose layout is changed.</param>
    /// <param name="open">The change's blocks, by their place from the block the tube's object is placed at; those of the mouth are left to it.</param>
    /// <param name="across">How many blocks right of that block the mouth's first column lies.</param>
    /// <exception cref="InvalidDataException">One of the mouth's blocks draws nothing, or it is drawn otherwise than another change or a level draws it.</exception>
    private void LeaveToATornMouth(ThingInBlocks mouth, RoomStateSettings state, Dictionary<(int Across, int Down), EngineLayouts.PatchCell> open, int across)
    {
        var drawn = new List<EngineLayouts.PatchCell>();
        for (int down = 0; down < mouth.Cells.Count; down++)
        {
            for (int column = 0; column < mouth.Cells[down].Length; column++)
            {
                if (mouth.Cells[down][column] != '#')
                    continue;
                EngineLayouts.PatchCell cell = open[(across + column, down)];
                drawn.Add(cell with { Across = column });
                open[(across + column, down)] = cell with { Block = null, Mirroring = BlockMirroring.None, ShownByAThing = true };
            }
        }

        EngineLayouts.LaidBlocks laid = Layouts.Drawn(mouth.Name, state, drawn);
        WriteFixturePicture(mouth.Pictured, state, mouth.MirrorOf is null ? laid : laid.Turned(PictureTurns.Undoing(mouth.Turn)),
            PictureSource.Made("a part of Maridia's glass tube laid from the blocks its breaking draws it with"));
    }

    /// <summary>What the three shards that fly out to each side are called, from the top one down.</summary>
    private static readonly string[] FlyingShardNames = ["upper", "middle", "lower"];

    /// <summary>
    /// Writes the crack's effect, which spreads and is gone, and the effects of the six shards the pane then flies apart
    /// in, which flicker as they burst out and then fall. Every one of them starts with the crack and shows nothing while it
    /// spreads. The old game draws the six as one picture for each place they come to; here each is a sprite that is moved,
    /// and the three to the right show the sprites of those to the left, mirrored (#5501).
    /// </summary>
    /// <param name="folder">The folder the pictures and timelines are written under.</param>
    /// <returns>The timelines' files: the crack's; the shards' to the left; and the shards' to the right, which are placed to be shown mirrored.</returns>
    /// <exception cref="InvalidDataException">The crack has a beat this does not know, or its pictures are not the same six shards throughout.</exception>
    private (string Crack, List<string> Shards, List<string> Mirrored) WriteCrack(string folder)
    {
        (List<IAnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>> beats, List<IAnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>>? cycle) =
            EngineTimelines.Played(NoobTubeProjectileAnimations.Segments, NoobTubeProjectileAnimations.StartingAt[NoobTubeProjectileSegment.Crack]);
        if (cycle is not null)
            throw new InvalidDataException("The glass tube's crack goes round and round, which an effect that ends cannot.");

        // What is shown at each step, none where the shards are hidden, for how long, and the cue the step gives.
        var spreading = new List<(EnemyProjectileFrameId Shown, int Updates)>();
        var flying = new List<(EnemyProjectileFrameId? Shown, int Updates, string? Cue)>();
        bool burst = false, flickers = false;
        string? cue = null;
        foreach (IAnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue> beat in beats)
        {
            switch (beat)
            {
                case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Frame frame when flickers:
                    // Shown and hidden by turns, an update each.
                    for (int update = 0; update < frame.Duration; update++)
                        flying.Add(((flying.Count & 1) == 0 ? frame.Shown.Shown : (EnemyProjectileFrameId?)null, 1, null));
                    break;
                case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Frame frame when burst:
                    flying.Add((frame.Shown.Shown, frame.Duration, cue));
                    cue = null;
                    break;
                case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Frame frame:
                    spreading.Add((frame.Shown.Shown, frame.Duration));
                    break;
                case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Event { Raised.Kind: NoobTubeProjectileCueKind.StartCrackFlicker }:
                    (burst, flickers) = (true, true);
                    break;
                case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Event { Raised.Kind: NoobTubeProjectileCueKind.StartCrackFall }:
                    flickers = false;
                    cue = TubeDrift(SignedEightEight.Zero, NoobTubeDebrisDefinitions.CrackFallVelocity);
                    break;
                case AnimationBeat<NoobTubeProjectileFrame, NoobTubeProjectileCue>.Event { Raised.Kind: NoobTubeProjectileCueKind.Delete }:
                    break;
                default:
                    throw new InvalidDataException($"The glass tube's crack has a beat this does not know: {beat}.");
            }
        }

        (Dictionary<EnemyProjectileFrameId, string> pictures, Point at) = WriteTubePictures(folder, spreading.Select(step => step.Shown));
        string crack = $"{folder}/crack.json";
        _tree.WriteData(crack, new TimelineData
        {
            Steps = [.. spreading.Select(step => new TimelineStepData { Picture = pictures[step.Shown], Updates = step.Updates })],
            Offset = at,
        }.Serialize());

        Dictionary<EnemyProjectileFrameId, Drawing[]> shown = flying.Select(step => step.Shown).OfType<EnemyProjectileFrameId>().Distinct()
            .ToDictionary(frame => frame, FlyingShardsOf);
        EnemyProjectileFrameId first = flying.Select(step => step.Shown).OfType<EnemyProjectileFrameId>().First();
        int side = FlyingShardNames.Length;
        var files = new List<string>();
        for (int shard = 0; shard < 2 * side; shard++)
        {
            string name = FlyingShardNames[shard % side];
            Drawing drawn = shown[first][shard % side];
            string sprite = $"{folder}/flying_shard_{name}.png";
            if (shard < side)
                WriteSprite(sprite, drawn, SpawnedSource(EnemySheetDefinitions.ProjectileFrameName(first)));

            // While the crack spreads the shard shows nothing, for as many steps as the crack has.
            var steps = spreading.Select(step => new TimelineStepData { Picture = "", Updates = step.Updates }).ToList();
            foreach ((EnemyProjectileFrameId? frame, int updates, string? given) in flying)
            {
                var step = new TimelineStepData { Picture = "", Updates = updates };
                if (given is not null)
                    step.Cues = [given];
                if (frame is { } showing)
                {
                    Drawing moved = shown[showing][shard];
                    if (!moved.IsDrawnAs(drawn))
                        throw new InvalidDataException($"The {name} shard of the glass tube is drawn otherwise in {showing} than in {first}.");
                    (step.Picture, step.Offset) = (sprite, At(moved.X - SpriteMargin, moved.Y - SpriteMargin));
                }

                steps.Add(step);
            }

            string file = $"{folder}/flying_shard_{name}_{(shard < side ? "left" : "right")}.json";
            _tree.WriteData(file, new TimelineData { Steps = steps }.Serialize());
            files.Add(file);
        }

        return (crack, files[..side], files[side..]);
    }

    /// <summary>
    /// The six shards one of the old game's pictures of them draws, none touching another: the three to the left of the
    /// crack's place from the top one down, and then the three to its right, each mirrored about that place, as the sprite
    /// that shows it is before the game mirrors it.
    /// </summary>
    /// <param name="frame">One of the pictures of the shards in flight.</param>
    /// <exception cref="InvalidDataException">The picture does not draw three shards to either side.</exception>
    private Drawing[] FlyingShardsOf(EnemyProjectileFrameId frame)
    {
        List<Drawing> pieces = SpawnedDrawing(EnemySheetDefinitions.ProjectileFrameName(frame)).Pieces();
        Drawing[] left = [.. pieces.Where(piece => piece.X + piece.Width <= 0).OrderBy(piece => piece.Y)];
        Drawing[] right = [.. pieces.Where(piece => piece.X >= 0).OrderBy(piece => piece.Y).Select(piece => piece.Mirrored())];
        int side = FlyingShardNames.Length;
        return (left.Length, right.Length, pieces.Count) == (side, side, 2 * side)
            ? [.. left, .. right]
            : throw new InvalidDataException($"The glass tube's picture {frame} draws {pieces.Count} pieces, {left.Length} to the left and {right.Length} to the right, not {side} shards to each side.");
    }

    /// <summary>The cue that has an effect drift at a velocity.</summary>
    /// <param name="across">How fast it goes to the right, in pixels an update.</param>
    /// <param name="down">How fast it goes down.</param>
    private static string TubeDrift(SignedEightEight across, SignedEightEight down) =>
        $"drift:{across.Pixels.ToString(CultureInfo.InvariantCulture)}:{down.Pixels.ToString(CultureInfo.InvariantCulture)}";

    /// <summary>
    /// The sprite of a single shard: one written for a shard before it that is the same drawing, however it is turned, or else
    /// one of its own, written now. Its mirror image, which the game makes by mirroring the sprite, is not written.
    /// </summary>
    /// <param name="folder">The folder the sprite is written under.</param>
    /// <param name="frame">What the shard shows, with its mirror image across the tube if it has one.</param>
    /// <param name="written">The sprites of the shards before it, to which its own is added if it needs one.</param>
    /// <returns>The sprite's path, where its top-left corner lies from the shard's place before it is turned, and how it is turned about that place.</returns>
    /// <exception cref="InvalidDataException">The old game's mirror image is not the shard mirrored pixel for pixel.</exception>
    private (string Sprite, Point At, PictureTurn Turn) ShardSprite(string folder, NoobTubeProjectileFrame frame, List<PictureOfAShownDrawing> written)
    {
        string name = EnemySheetDefinitions.ProjectileFrameName(frame.Shown);
        if (frame.Mirrored is { } mirrored && !SpawnedDrawing(EnemySheetDefinitions.ProjectileFrameName(mirrored)).IsDrawnAs(SpawnedDrawing(name).Mirrored()))
            throw new InvalidDataException($"The glass tube's shard {name} is not mirrored pixel for pixel by {mirrored}.");
        Drawing drawn = SpawnedDrawing(name);
        foreach (PictureOfAShownDrawing sprite in written)
        {
            foreach (PictureTurn turn in PictureTurns.All)
            {
                // Turned back about the shard's place, what it draws lies where the sprite must before the timeline turns it.
                Drawing before = drawn.TurnedAboutPlace(PictureTurns.Undoing(turn));
                if (before.IsDrawnAs(sprite.Shows))
                    return (sprite.Path, At(before.X - SpriteMargin, before.Y - SpriteMargin), turn);
            }
        }

        PictureOfAShownDrawing own = WriteSprite($"{folder}/{EngineSheets.FileName(name)}.png", drawn, SpawnedSource(name));
        written.Add(own);
        return (own.Path, At(own.OffsetX, own.OffsetY), PictureTurn.None);
    }

    /// <summary>Writes the pictures one thing of the tube's shows, all on one canvas (<see cref="CanvasOf"/>).</summary>
    /// <param name="folder">The folder the pictures are written under.</param>
    /// <param name="frames">What it shows; one named twice is written once.</param>
    /// <returns>The pictures' paths, and where the canvas's top-left corner lies from the thing's place.</returns>
    private (Dictionary<EnemyProjectileFrameId, string> Pictures, Point At) WriteTubePictures(string folder, IEnumerable<EnemyProjectileFrameId> frames)
    {
        Dictionary<EnemyProjectileFrameId, Drawing> drawn = frames.Distinct()
            .ToDictionary(frame => frame, frame => SpawnedDrawing(EnemySheetDefinitions.ProjectileFrameName(frame)));
        (int Left, int Top, int Width, int Height) canvas = CanvasOf(drawn.Values);
        var pictures = new Dictionary<EnemyProjectileFrameId, string>();
        foreach ((EnemyProjectileFrameId frame, Drawing drawing) in drawn)
        {
            string name = EnemySheetDefinitions.ProjectileFrameName(frame), path = $"{folder}/{EngineSheets.FileName(name)}.png";
            WriteDrawing(path, drawing, canvas, SpawnedSource(name));
            pictures[frame] = path;
        }

        return (pictures, At(canvas.Left, canvas.Top));
    }
}
