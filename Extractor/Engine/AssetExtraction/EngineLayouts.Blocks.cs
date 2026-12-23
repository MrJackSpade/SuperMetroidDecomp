using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.World.RoomStates;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Fx;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SoundRequestPriority = SuperMetroid.Core.Compatibility.SoundRequestPriority;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How the blocks that react break, come back and show what they are, from the old game's own changes to them: the
/// pictures of a block breaking up and of it growing back, how long each shows, how long the block stays gone, the
/// sound of it, and the picture a bomb leaves on one it does not break.
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The animations of blocks that the room whose layout is being built sets going.</summary>
    private IReadOnlyList<BlockAnimation> _moving = [];

    /// <summary>The animations of blocks that the effects of one state of a room set going.</summary>
    /// <param name="state">The state; one with no effect sets none going.</param>
    private static List<BlockAnimation> MovedIn(RoomStateSettings state) =>
        [.. (state.Fx?.Effects ?? []).SelectMany(effect => effect.BlockAnimations).Distinct()];

    /// <summary>What an animation of blocks is called in the names of the pictures that change with it.</summary>
    /// <param name="animation">An animation the old game steps a set of graphics' blocks through.</param>
    private static string InputOf(BlockAnimation animation) => $"animation {BlockAnimationFrames.Frame(animation, "idle 0").Animation.Name}";

    /// <summary>The pixels of a named picture of a set of graphics, a block in size: its part behind with its part in front over it.</summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="frame">The picture's name on the set's sheet.</param>
    /// <returns>The pixels row by row, or null where the sheet has neither part.</returns>
    private RgbaPixel[]? NamedBlockPixels(string tileset, string frame)
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        RgbaPixel[]? behind = _sheets.FramePixels(family, tileset, frame, Block, Block);
        RgbaPixel[]? front = _sheets.FramePixels(family, tileset, $"{frame}^front", Block, Block);
        if (behind is null && front is null)
            return null;
        var pixels = new RgbaPixel[Block * Block];
        for (int at = 0; at < pixels.Length; at++)
            pixels[at] = front is not null && front[at].A != 0 ? front[at] : behind is not null ? behind[at] : default;

        return pixels;
    }

    /// <summary>
    /// The pictures of a block that the old game animates, as the room whose layout is being built shows it: one for
    /// each frame of the animations the room sets going, and the one it rests on where the room sets none of them
    /// going. A picture the animation comes back to is named as it was the first time, and a block that rests on the picture
    /// its animation begins with shows that one (#5545). None for a block the set of graphics has no such pictures of. A
    /// conveyor belt has one set of pictures whichever way it runs (#5598): the cartridge's leftward animation shows the
    /// rightward one's from the last to the first.
    /// They are written as the block is drawn; the tile that shows them says how it turns them all (#5554).
    /// </summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="block">The block's number in the set.</param>
    /// <returns>The pictures' paths in the asset tree, and how many updates each shows.</returns>
    /// <exception cref="InvalidDataException">The animations that move it do not keep time with one another, a picture is missing, or a belt running left does not show the pictures of one running right.</exception>
    private (List<string> Pictures, int Updates)? MovingPictures(string tileset, int block)
    {
        if (MovingFrames(tileset, block) is not { } moving)
            return null;
        var pictures = new List<string>();
        for (int step = 0; step < moving.Steps.Count; step++)
        {
            (string frame, string shown) = moving.Steps[step];

            // A picture shown before in the round is that one again.
            int before = moving.Steps.FindIndex(earlier => ShowTheSame(tileset, earlier.Frame, frame));
            if (before < step)
            {
                pictures.Add(pictures[before]);
                continue;
            }

            TilePicture drawn = DrawnAs(tileset, $"{block}_{moving.Moved}_{EngineSheets.FileName(shown == "-" ? "rest" : shown)}");
            if (drawn.Turn != PictureTurn.None)
                throw new InvalidDataException($"The block {block} of the graphics {tileset} moves, and is given a picture turned, which is not written for one that moves.");
            string path = drawn.Name;
            if (!_tree.Holds(path))
            {
                RgbaPixel[] pixels = NamedBlockPixels(tileset, frame)
                    ?? throw new InvalidDataException($"The graphics {tileset} have no picture named {frame}.");
                _tree.WritePicture(path, Block, Block, pixels, PictureSource.Cut(AssetFamilyNames.RoomBlockSheetDirectoryName, tileset, frame));
                if (EngineRoomObjects.NamedBlockRegions(_sheets, tileset, frame, false, false) is { } regions)
                    _tree.WriteRegionMap(path, Block, Block, regions, PictureSource.Cut(AssetFamilyNames.RoomBlockSheetDirectoryName, tileset, frame));
                WriteFront(drawn, tileset, frame);
            }

            HoldToShared(drawn, tileset, frame);
            pictures.Add(path);
        }

        return (pictures, moving.Updates);
    }

    /// <summary>
    /// The frames of a block that the old game animates, as <see cref="MovingPictures"/> has their pictures: each by its name on
    /// the set's sheet, with the name of the animation's frame it is, how many updates each shows, and what the pictures are named for
    /// as they move. None for a block the set of graphics has no such frames of.
    /// </summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="block">The block's number in the set.</param>
    /// <exception cref="InvalidDataException">The animations that move it do not keep time with one another, or a belt running left does not show the pictures of one running right.</exception>
    private (List<(string Frame, string Shown)> Steps, int Updates, string Moved)? MovingFrames(string tileset, int block)
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        string subject = $"block {block}";
        string? named = _sheets.FramesOf(family, tileset).FirstOrDefault(frame => frame.StartsWith(subject + "|", StringComparison.Ordinal));
        if (named is null)
            return null;
        if (named.EndsWith("^front", StringComparison.Ordinal))
            named = named[..^"^front".Length];
        string[] inputs = [.. named.Split('|').Skip(1).Select(part => part[..part.IndexOf('=', StringComparison.Ordinal)])];

        // A block whose picture changes with something other than the animations a room's effect sets going is shown by
        // whatever changes it, and the layout draws nothing for it.
        string[] animations = [.. Enum.GetValues<BlockAnimation>().Select(InputOf)];
        if (inputs.Any(input => !animations.Contains(input, StringComparer.Ordinal)))
            return null;
        List<BlockAnimation> going = [.. _moving.Where(animation => inputs.Contains(InputOf(animation), StringComparer.Ordinal))];

        // The picture of the block on the set's sheet with the animations given at the frame given, and the others that move it at rest.
        string FrameWith(IReadOnlyCollection<BlockAnimation> animated, string at) =>
            subject + string.Concat(inputs.Select(input => $"|{input}={(animated.Any(animation => InputOf(animation) == input) ? at : "-")}"));

        // The frames an animation steps through, and how long each shows.
        static List<(string Shown, int Updates)> StepsOf(BlockAnimation animation) =>
            [.. EngineTimelines.Of<ArtworkFrame, NoAnimationCue>(
                [], BlockAnimationLoopDefinitions.IdleLoops[animation].Select(IAnimationBeat<ArtworkFrame, NoAnimationCue> (beat) => beat),
                frame => frame.Name, _ => null).Steps.Select(step => (step.Picture ?? "", step.Updates))];

        // The frames every animation that moves it steps through, which must keep time for the block to have one picture at a time.
        var steps = new List<(string Shown, int Updates)>();
        foreach (BlockAnimation animation in going)
        {
            List<(string Shown, int Updates)> own = StepsOf(animation);
            if (steps.Count == 0)
                steps = own;
            else if (!steps.SequenceEqual(own))
                throw new InvalidDataException($"The block {block} of the graphics {tileset} is moved by animations that do not keep time.");
        }

        if (going.Count == 0)
        {
            // At rest it shows what the animation that moves it begins with, where that is the same picture. A belt, which
            // two move, one each way, has the rightward one's pictures.
            BlockAnimation[] movers = [.. Enum.GetValues<BlockAnimation>().Where(animation => inputs.Contains(InputOf(animation), StringComparer.Ordinal))];
            if (movers.All(animation => animation is BlockAnimation.WreckedShipTreadmillRightwards or BlockAnimation.WreckedShipTreadmillLeftwards))
                movers = [BlockAnimation.WreckedShipTreadmillRightwards];
            string at = "-";
            if (movers is [var mover] && StepsOf(mover)[0].Shown is var first && ShowTheSame(tileset, FrameWith([], at), FrameWith([mover], first)))
            {
                going = [mover];
                at = first;
            }

            steps.Add((at, 1));
        }

        if (steps.Select(step => step.Updates).Distinct().Count() != 1)
            throw new InvalidDataException($"The block {block} of the graphics {tileset} shows its pictures for different lengths of time, which a tile cannot.");
        bool belt = going is [BlockAnimation.WreckedShipTreadmillRightwards or BlockAnimation.WreckedShipTreadmillLeftwards];
        bool backwards = going is [BlockAnimation.WreckedShipTreadmillLeftwards];
        string moved = going.Count == 0 ? "still" : belt ? "wrecked_ship_treadmill" : string.Join('_', going.Select(animation => EngineSheets.FileName(animation.ToString())));
        var frames = new List<(string Frame, string Shown)>();
        for (int step = 0; step < steps.Count; step++)
        {
            string shown = steps[backwards ? steps.Count - 1 - step : step].Shown;
            string frame = FrameWith(backwards ? [BlockAnimation.WreckedShipTreadmillRightwards] : going, shown);
            if (backwards && !ShowTheSame(tileset, FrameWith(going, steps[step].Shown), frame))
                throw new InvalidDataException($"The block {block} of the graphics {tileset}, a belt running left, does not show at {steps[step].Shown} what one running right shows at {shown}.");
            frames.Add((frame, shown));
        }

        return (frames, steps[0].Updates, moved);
    }

    /// <summary>Whether two pictures of a set of graphics' blocks are the same, their parts in front and their regions too.</summary>
    /// <param name="tileset">The set, by the old game's name for it.</param>
    /// <param name="one">The one picture's name on the set's sheet.</param>
    /// <param name="other">The other's.</param>
    private bool ShowTheSame(string tileset, string one, string other)
    {
        static bool Same<T>(T[]? first, T[]? second) where T : IEquatable<T> =>
            first is null || second is null ? first is null && second is null : first.AsSpan().SequenceEqual(second);
        return Same(NamedBlockPixels(tileset, one), NamedBlockPixels(tileset, other))
            && Same(EngineRoomObjects.NamedBlockRegions(_sheets, tileset, one, false, false), EngineRoomObjects.NamedBlockRegions(_sheets, tileset, other, false, false))
            && Same(EngineRoomObjects.NamedBlockFrontPixels(_sheets, tileset, one, false, false), EngineRoomObjects.NamedBlockFrontPixels(_sheets, tileset, other, false, false))
            && Same(EngineRoomObjects.NamedBlockFrontRegions(_sheets, tileset, one, false, false), EngineRoomObjects.NamedBlockFrontRegions(_sheets, tileset, other, false, false));
    }

    /// <summary>The path of the picture of what a level draws behind itself, with the set of graphics it is drawn in left for the room to put in.</summary>
    /// <param name="state">The state, whose level names the picture, or shares one named for what it shows (<see cref="EngineBackdropNames"/>).</param>
    /// <param name="graphics">The folder of the set of graphics, or what the room puts one in the place of.</param>
    internal static string LevelBackgroundPath(RoomStateSettings state, string graphics) =>
        $"backdrops/{graphics}/{EngineBackdropNames.Of($"level_{EngineSheets.FileName(state.Level.Name)}")}.png";

    /// <summary>
    /// Writes what a level draws behind itself as one picture, for a state whose room has no picture of its own behind
    /// it: every block of the level's background, where it lies. A level that draws nothing there gets a picture of
    /// one clear block, which shows as nothing. The part of those blocks that lies in front of what stands in the
    /// room is written beside the picture as a tile's is, where any block has one: the cartridge draws that part of
    /// its background over the things in the room and over the part of the room's own blocks that lies behind them.
    /// </summary>
    /// <param name="showing">A state of each level whose picture it is, all in one set of graphics; one at the least.</param>
    /// <exception cref="InvalidDataException">The levels given one picture do not draw the same behind themselves.</exception>
    private void WriteLevelBackground(IReadOnlyList<RoomStateSettings> showing)
    {
        RoomStateSettings state = showing[0];
        string tileset = state.GraphicsSet.ToString();
        string path = LevelBackgroundPath(state, EngineSheets.FileName(tileset));
        BlocksLaidOut shown = LevelBackground(_levels.Get(state.Level), tileset);
        foreach (RoomStateSettings other in showing.Skip(1))
        {
            if (!shown.ShowsAs(LevelBackground(_levels.Get(other.Level), tileset)))
                throw new InvalidDataException($"The levels {state.Level.Name} and {other.Level.Name} do not draw the same behind themselves, and both are given the picture {path}.");
        }

        if (shown.Any)
        {
            WriteLaid(path, shown, $"the level background of {tileset}");
        }
        else
        {
            _tree.WritePicture(path, Block, Block, new RgbaPixel[Block * Block], PictureSource.Made("an empty level background"));
            if (shown.Regions is not null)
                _tree.WriteRegionMap(path, Block, Block, new int[Block * Block], PictureSource.Made("an empty level background"));
        }
    }

    /// <summary>
    /// Writes blocks laid out as one picture, with its map of regions where the set's sheet tells regions apart, and, beside
    /// it as a tile's is, the part of it in front of what stands in the room, where any block has one, with that part's.
    /// </summary>
    /// <param name="path">The picture's path in the asset tree.</param>
    /// <param name="shown">The blocks, laid out.</param>
    /// <param name="what">What the picture is, for the sidecar of tags.</param>
    private void WriteLaid(string path, BlocksLaidOut shown, string what)
    {
        var source = PictureSource.Made($"{what}, laid from its blocks");
        _tree.WritePicture(path, shown.Width, shown.Height, shown.Behind, source);
        if (shown.Regions is not null)
            _tree.WriteRegionMap(path, shown.Width, shown.Height, shown.Regions, source);
        if (!shown.AnyInFront)
            return;
        string frontPath = EngineAssetTree.FrontPath(path);
        var frontSource = PictureSource.Made($"the front part of {what}, laid from its blocks");
        _tree.WriteMap(frontPath, shown.Width, shown.Height, shown.Front, frontSource);
        if (shown.FrontRegions is not null)
            _tree.WriteRegionMap(frontPath, shown.Width, shown.Height, shown.FrontRegions, frontSource);
    }

    /// <summary>
    /// What the level of a state draws behind itself (<see cref="WriteLevelBackground"/>), with its maps of regions,
    /// the part of it in front of the room's things and that part's; null for a state whose room has a picture of its
    /// own behind it.
    /// </summary>
    /// <param name="state">The state, whose level is drawn in its own set of graphics.</param>
    internal BlocksLaidOut? LevelBackgroundOf(RoomStateSettings state) =>
        state.Background is not null ? null : LevelBackground(_levels.Get(state.Level), state.GraphicsSet.ToString());

    /// <summary>
    /// Blocks laid out as one picture, as a level's background is and a block of several tiles: the pixels of every block
    /// where it lies, their regions where the set's sheet tells regions apart, the part in front of the room's things and
    /// its regions, and whether any block, and any part in front, draws anything.
    /// </summary>
    /// <param name="Width">The picture's width in pixels.</param>
    /// <param name="Height">The picture's height in pixels.</param>
    /// <param name="Behind">Every block whole, row by row, clear where none draws.</param>
    /// <param name="Regions">The region of each of those pixels, or null where the sheet tells none apart.</param>
    /// <param name="Front">The parts of the blocks that lie before what stands in the room, laid out the same way.</param>
    /// <param name="FrontRegions">The region of each pixel of those parts, or null where the sheet tells none apart.</param>
    /// <param name="Any">Whether any block has a picture.</param>
    /// <param name="AnyInFront">Whether any block has a part in front.</param>
    internal sealed partial record BlocksLaidOut(
        int Width, int Height, RgbaPixel[] Behind, int[]? Regions, RgbaPixel[] Front, int[]? FrontRegions, bool Any, bool AnyInFront)
    {
        /// <summary>Whether other blocks laid out show the same: the same picture, and the same of every map beside it.</summary>
        /// <param name="other">The other blocks laid out.</param>
        internal bool ShowsAs(BlocksLaidOut other) =>
            (Width, Height, Any, AnyInFront) == (other.Width, other.Height, other.Any, other.AnyInFront)
            && Behind.AsSpan().SequenceEqual(other.Behind) && EngineBackdropNames.SameRegions(Regions, other.Regions)
            && Front.AsSpan().SequenceEqual(other.Front) && EngineBackdropNames.SameRegions(FrontRegions, other.FrontRegions);
    }

    /// <summary>What <paramref name="level"/> draws behind itself in the graphics <paramref name="tileset"/>.</summary>
    /// <param name="level">The level, of which only the background's blocks are read.</param>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    private BlocksLaidOut LevelBackground(RoomLevel level, string tileset) =>
        Lay(tileset, level.Size.X, level.Size.Y, cell => level.Background[cell] is { Shows: RoomBlockShown.Block } shown ? (shown.Block, shown.Mirroring) : null);

    /// <summary>Lays blocks of the graphics <paramref name="tileset"/> out as one picture.</summary>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="across">How many blocks wide the picture is.</param>
    /// <param name="down">How many blocks high it is.</param>
    /// <param name="blockAt">The number of the block at each cell, counted row by row, and which ways it is turned over; null for a cell that shows none.</param>
    /// <exception cref="InvalidDataException">The set's sheet tells regions apart and has none for a block it draws.</exception>
    private BlocksLaidOut Lay(string tileset, int across, int down, Func<int, (int Block, BlockMirroring Mirroring)?> blockAt)
    {
        int width = across * Block, height = down * Block;
        var canvas = new RgbaPixel[width * height];

        // Where the set's sheet tells regions apart, the picture has its map of them, put together as it is.
        int[]? canvasRegions = _sheets.HasRegions(AssetFamilyNames.RoomBlockSheetDirectoryName, tileset) ? new int[width * height] : null;
        var front = new RgbaPixel[width * height];
        int[]? frontRegions = canvasRegions is null ? null : new int[width * height];
        bool any = false, anyInFront = false;
        for (int cell = 0; cell < across * down; cell++)
        {
            if (blockAt(cell) is not { } shown)
                continue;
            RgbaPixel[]? pixels = EngineRoomObjects.BlockPixels(_sheets, tileset, shown.Block,
                shown.Mirroring.HasFlag(BlockMirroring.Horizontal), shown.Mirroring.HasFlag(BlockMirroring.Vertical));
            if (pixels is null)
                continue;
            any = true;
            int left = cell % across * Block, top = cell / across * Block;
            for (int y = 0; y < Block; y++)
                pixels.AsSpan(y * Block, Block).CopyTo(canvas.AsSpan((top + y) * width + left, Block));
            if (EngineRoomObjects.NamedBlockFrontPixels(_sheets, tileset, EngineRoomObjects.BlockFrame(shown.Block),
                    shown.Mirroring.HasFlag(BlockMirroring.Horizontal), shown.Mirroring.HasFlag(BlockMirroring.Vertical)) is { } part)
            {
                anyInFront = true;
                for (int y = 0; y < Block; y++)
                    part.AsSpan(y * Block, Block).CopyTo(front.AsSpan((top + y) * width + left, Block));
                if (frontRegions is not null)
                {
                    int[] partRegions = EngineRoomObjects.NamedBlockFrontRegions(_sheets, tileset, EngineRoomObjects.BlockFrame(shown.Block),
                            shown.Mirroring.HasFlag(BlockMirroring.Horizontal), shown.Mirroring.HasFlag(BlockMirroring.Vertical))
                        ?? throw new InvalidDataException($"The block {shown.Block} of the graphics {tileset} has a part in front and no regions for it.");
                    for (int y = 0; y < Block; y++)
                        partRegions.AsSpan(y * Block, Block).CopyTo(frontRegions.AsSpan((top + y) * width + left, Block));
                }
            }

            if (canvasRegions is null)
                continue;
            int[] regions = EngineRoomObjects.NamedBlockRegions(_sheets, tileset, EngineRoomObjects.BlockFrame(shown.Block),
                    shown.Mirroring.HasFlag(BlockMirroring.Horizontal), shown.Mirroring.HasFlag(BlockMirroring.Vertical))
                ?? throw new InvalidDataException($"The block {shown.Block} of the graphics {tileset} has a picture and no regions.");
            for (int y = 0; y < Block; y++)
                regions.AsSpan(y * Block, Block).CopyTo(canvasRegions.AsSpan((top + y) * width + left, Block));
        }

        return new BlocksLaidOut(width, height, canvas, canvasRegions, front, frontRegions, any, anyInFront);
    }

    /// <summary>
    /// The pictures of the block an item hides in as one part of the old game's reveal shows them, as a timeline of a
    /// block type; the blocks whose pictures they are are added to <paramref name="shown"/>.
    /// </summary>
    /// <param name="part">The part: the block crumbling off the item, or coming back over it.</param>
    /// <param name="shown">The list of blocks, by their number in every set of graphics.</param>
    /// <exception cref="InvalidDataException">The part shows something that is not a frame of the items' own, or one that draws nothing.</exception>
    private TimelineData HiddenItemBlockLooks(CollectibleSequence part, List<int> shown)
    {
        string Look(CollectibleImage image)
        {
            CollectibleDraw draw = image.What is CollectibleImage.DrawnImage { Draw: RoomObjectFrameDraw<CollectibleDraw> framed }
                ? framed.Frame
                : throw new InvalidDataException("The block an item hides in shows something that is not a frame of the items' own.");
            int block = FrameBlock(AssetFamilyNames.RoomObjectCollectibleVisualDirectoryName, EngineSheets.FileName(draw.ToString()).Replace('_', '-'), 0, 0)?.Block
                ?? throw new InvalidDataException($"The frame {draw} of the block an item hides in draws nothing.");
            shown.Add(block);
            return RulesPicture(block);
        }

        TimelineData played = EngineTimelines.Of(CollectibleSequenceAnimations.Segments, part, false, Look, static (CollectiblePhase _) => null);
        return new TimelineData { Steps = played.Steps };
    }

    /// <summary>
    /// Gives the layout of one state of a room the patch that is its treadmill running one way, as the old game's
    /// entrance treadmill makes it once the area has power: the row of blocks it runs along, which show nothing and
    /// carry what is on foot that way, and every block of the room the belt's animation moves, shown moving that
    /// way. The state's own effect does not set that animation going; the door come in by does.
    /// </summary>
    /// <param name="room">The room with the treadmill.</param>
    /// <param name="state">The state whose layout is patched.</param>
    /// <param name="name">The name the game applies the patch by.</param>
    /// <param name="direction">The way the belt runs.</param>
    /// <exception cref="InvalidDataException">The layout has not been built.</exception>
    internal void PatchTreadmill(RoomDefinition room, RoomStateSettings state, string name, WreckedShipTreadmillDirection direction)
    {
        string path = PathOf(room, state);
        Layout layout = _layouts.TryGetValue(path, out Layout? built)
            ? built
            : throw new InvalidDataException($"The layout {path} has not been built, and is given the treadmill {name}.");
        BlockAnimation belt = BlockAnimationLoopDefinitions.TreadmillAnimations[direction];
        var origin = new Position16<RoomBlocks>(
            SuperMetroid.Core.Enemies.WreckedShip.WreckedShipTreadmillBlockDefinitions.BlockX,
            SuperMetroid.Core.Enemies.WreckedShip.WreckedShipTreadmillBlockDefinitions.BlockY);
        var cells = new List<PatchCell>();

        // The blocks the belt's animation moves, each as the level has it.
        _moving = [belt];
        for (int y = 0; y < layout.Level.Size.Y; y++)
        {
            for (int x = 0; x < layout.Level.Size.X; x++)
            {
                RoomTerrainBlock block = layout.Level.Foreground[y * layout.Level.Size.X + x];
                if (block.Appearance.Shows == RoomBlockShown.Block
                    && MovingPictures(layout.Tileset, block.Appearance.Block) is { } moving && moving.Pictures.Count > 1)
                {
                    cells.Add(new PatchCell(x - origin.X, y - origin.Y, block.Collision, block.Appearance.Block, block.Appearance.Mirroring));
                }
            }
        }

        // The row it runs along, over whatever else is there.
        RoomBlockBehavior carries = direction == WreckedShipTreadmillDirection.Rightwards
            ? SuperMetroid.Core.Enemies.WreckedShip.WreckedShipTreadmillBlockDefinitions.RightwardsBehavior
            : SuperMetroid.Core.Enemies.WreckedShip.WreckedShipTreadmillBlockDefinitions.LeftwardsBehavior;
        for (int across = 0; across < SuperMetroid.Core.Enemies.WreckedShip.WreckedShipTreadmillBlockDefinitions.BlockCount; across++)
        {
            cells.Add(new PatchCell(
                across, 0, SuperMetroid.Core.Enemies.WreckedShip.WreckedShipTreadmillBlockDefinitions.RunningCollision, null, BlockMirroring.None, carries));
        }

        Patch(room, state, name, origin, cells, alsoMoving: belt);
    }

    /// <summary>
    /// The rules of the surface of quicksand, from the old game's own: one whose feet are in it stands there and is
    /// drawn down, faster while rising or falling; it lets her rise only so fast and takes her momentum; and the
    /// Gravity Suit eases it.
    /// </summary>
    private static BlockTypeData QuicksandSurface()
    {
        QuicksandSurfacePhysics plain = QuicksandDefinitions.WithoutGravitySuit, eased = QuicksandDefinitions.WithGravitySuit;
        return new()
        {
            Solid = false,
            Contact = BlockContact.PullsDown,
            ContactSpeed = EngineNames.Distance(plain.StationaryDisplacement),
            MovingContactSpeed = EngineNames.Distance(plain.MovingDisplacement),
            RiseLimit = EngineNames.Distance(plain.UpwardSpeedLimit),
            HoldsUp = true,
            FeetOnly = true,
            StopsMomentum = true,
            // A Samus whose body is the Speed Booster's weapon is stopped by it outright, and so runs over it: the power's
            // name is the one her own data gives it ("body_powers").
            StopsBodyPowers = ["speed_boost"],
            // Standing on it she sinks only this far an update, the downward probe of a standing Samus being held to it.
            StandingLimit = EngineNames.Distance(QuicksandDefinitions.StationarySurfaceProbeLimit),
            Eased = new()
            {
                By = ["free_in_liquid"],
                ContactSpeed = EngineNames.Distance(eased.StationaryDisplacement),
                MovingContactSpeed = EngineNames.Distance(eased.MovingDisplacement),
                RiseLimit = EngineNames.Distance(eased.UpwardSpeedLimit),
            },
        };
    }

    /// <summary>
    /// The rules of a conveyor's block, from the old game's own: which way and how fast it carries, and whether only
    /// what is on foot. One that carries only where there is power is a conveyor in the rooms whose effect sets its
    /// belt going, and plain air in the others: null.
    /// </summary>
    /// <param name="air">The special air that is the conveyor's block.</param>
    private BlockTypeData? Conveyor(SpecialAirReaction air)
    {
        ConveyorBlock conveyor = ConveyorBlockDefinitions.Conveyors[air];
        bool rightward = conveyor.Direction == HorizontalDirection.Right;
        var rules = new BlockTypeData
        {
            Solid = false,
            Contact = BlockContact.Carries,
            ContactSpeed = EngineNames.Distance(rightward ? ConveyorBlockDefinitions.RightwardCarry : ConveyorBlockDefinitions.LeftwardCarry),
        };
        switch (conveyor.Condition)
        {
            case ConveyorCarryCondition.Always:
                return rules;
            case ConveyorCarryCondition.OnFootWithPower:
                BlockAnimation belt = BlockAnimationLoopDefinitions.TreadmillAnimations[
                    rightward ? WreckedShipTreadmillDirection.Rightwards : WreckedShipTreadmillDirection.Leftwards];
                if (!_moving.Contains(belt))
                    return null;
                rules.CarriesOnlyLevel = true;
                return rules;
            default:
                throw new InvalidDataException($"A conveyor carries on a condition this does not know: {conveyor.Condition}.");
        }
    }

    /// <summary>The hit kinds that show a hidden block for what it is without breaking it: a bomb's blast.</summary>
    private static List<string> Revealers() => ["bomb"];

    /// <summary>
    /// Adds to a block's rules what one of the old game's changes to a block makes of it: the pictures of its breaking
    /// up, those of its growing back, how long from its breaking to its return, and the sound. Gives the blocks whose
    /// pictures those are, which every set of graphics that shows the block must have.
    /// </summary>
    /// <param name="rules">The rules, which are changed in place.</param>
    /// <param name="frames">The change's frames in order: what each shows, for how many updates, and the sound asked for before it.</param>
    /// <exception cref="InvalidDataException">The change shows something other than a block breaking up and coming back.</exception>
    private static List<int> AddBreakup(BlockTypeData rules, IEnumerable<(BreakupFrame Shown, int Updates, SoundEffectId? Sound, SoundRequestPriority Priority)> frames)
    {
        var breaking = new List<TimelineStepData>();
        var regrowing = new List<TimelineStepData>();
        var blocks = new List<int>();
        int updatesInAll = 0;
        bool gone = false, back = false;
        string? sound = null;
        foreach ((BreakupFrame shown, int updates, SoundEffectId? heard, SoundRequestPriority priority) in frames)
        {
            // The sound is named with the priority the change asks for it with.
            if (heard is { } effect && EngineNames.Sound(effect) is not null)
                sound ??= EngineNames.Sound(effect, priority);
            if (shown.Whole)
            {
                back = true;
                continue;
            }

            if (back)
                throw new InvalidDataException("A block breaks up again after it has come back, which a block type cannot say.");
            updatesInAll += updates;
            if (shown.Block is not { } block)
            {
                gone = true;
                continue;
            }

            blocks.Add(block);
            (gone ? regrowing : breaking).Add(new() { Picture = RulesPicture(block), Updates = updates });
        }

        if (!gone)
            throw new InvalidDataException("A block breaks up and is never gone.");
        if (breaking.Count > 0)
            rules.Breaking = new() { Steps = breaking };
        if (back)
        {
            if (regrowing.Count > 0)
                rules.Regrowing = new() { Steps = regrowing };
            rules.RegrowsAfter = updatesInAll;
        }
        else if (regrowing.Count > 0)
        {
            throw new InvalidDataException("A block grows back and is never whole again.");
        }

        if (sound is not null)
            rules.BreakSound = sound;
        return blocks;
    }

    /// <summary>
    /// The sound of a way of breaking a block that differs from another way only in its sound, named with the priority
    /// it is asked for with: a block type says the one breaking and a sound for each kind of hit.
    /// </summary>
    /// <param name="plain">The way whose pictures the block type has.</param>
    /// <param name="heard">The way whose sound is wanted.</param>
    /// <exception cref="InvalidDataException">The two ways differ in more than their sound, or this one has none.</exception>
    private string BreakSoundOf(BlockReactionChange plain, BlockReactionChange heard)
    {
        var plainFrames = Frames(plain).ToList();
        var heardFrames = Frames(heard).ToList();
        if (plain.FirstFrameDelay != heard.FirstFrameDelay
            || !plainFrames.Select(frame => (frame.Shown, frame.Updates)).SequenceEqual(heardFrames.Select(frame => (frame.Shown, frame.Updates))))
        {
            throw new InvalidDataException("Two ways of breaking one block differ in more than their sound, which a block type cannot say.");
        }

        foreach ((BreakupFrame _, int _, SoundEffectId? sound, SoundRequestPriority priority) in heardFrames)
        {
            if (sound is { } effect && EngineNames.Sound(effect) is not null)
                return EngineNames.Sound(effect, priority);
        }

        throw new InvalidDataException("A way of breaking a block that is told from another by its sound has none.");
    }

    /// <summary>
    /// What one frame of a block's breaking up shows: the block whole again, or the block whose picture stands for it
    /// in pieces, or nothing while it is gone.
    /// </summary>
    /// <param name="Whole">Whether the block stands as it did, or has come back.</param>
    /// <param name="Block">The block in pieces, by its number in every set of graphics; null where it is whole or gone.</param>
    private readonly partial record struct BreakupFrame(bool Whole, int? Block);

    /// <summary>What one picture of the old game's changes to a breaking block shows.</summary>
    /// <param name="image">The picture; any that is no stage of a breaking counts as the block whole.</param>
    private BreakupFrame Shown(BlockReactionImage image)
    {
        // Anything but a stage of the breaking is the block as it was, or as its kind shows it once it has come back.
        if (image is not BlockReactionImage.Drawn { Draw: RoomObjectFrameDraw<ShotBlockObjectDraws.BreakupDraw> draw })
            return new BreakupFrame(true, null);
        if (draw.Frame.Stage == BlockBreakupStage.Gone)
            return new BreakupFrame(false, null);
        return new BreakupFrame(false, BreakupBlock(draw));
    }

    /// <summary>
    /// The picture one of the old game's frames of a block breaking up shows, as a block type names it; none for the
    /// frame where the block is gone, which shows nothing.
    /// </summary>
    /// <param name="draw">What the old game draws in the block's place.</param>
    /// <exception cref="InvalidDataException">The frame is not a stage of a block breaking up, or draws nothing.</exception>
    internal string? BreakupPicture(RoomObjectDraw draw)
    {
        if (draw is not RoomObjectFrameDraw<ShotBlockObjectDraws.BreakupDraw> breakup)
            throw new InvalidDataException($"The frame {draw} is not a stage of a block breaking up.");
        return breakup.Frame.Stage == BlockBreakupStage.Gone ? null : RulesPicture(BreakupBlock(breakup));
    }

    /// <summary>The block one stage of a block breaking up, short of its being gone, draws.</summary>
    /// <param name="draw">The stage's frame, whose first block is taken.</param>
    /// <exception cref="InvalidDataException">The stage draws nothing.</exception>
    private int BreakupBlock(RoomObjectFrameDraw<ShotBlockObjectDraws.BreakupDraw> draw) =>
        FrameBlock(AssetFamilyNames.RoomObjectShotBlockVisualDirectoryName, RoomObjectShotBlockFrames.VisualId(draw), 0, 0)?.Block
            ?? throw new InvalidDataException($"The breaking block's frame {draw.Frame.Stage} draws nothing.");

    /// <summary>The blocks the X-ray scope shows a reacting block as, by the kind of block and what it does: one for each of its tiles, row by row.</summary>
    private Dictionary<(string Collision, string Reaction), int[]>? _sight;

    /// <summary>
    /// Adds to a block's rules that the X-ray scope shows it for what it is, with the pictures the assets keep
    /// for the scope, and what it looks like when it comes back from breaking: a block of one tile is as the level
    /// has it again, unless it <paramref name="showsItselfAgain"/>, and a larger one shows what it is. One the scope
    /// shows alike at each of its tiles has that tile's picture; one that is a single stone over several tiles has one
    /// picture, named <paramref name="whole"/>, of which each tile shows its part (#5541). Gives the blocks whose own
    /// pictures the rules then name; none for a stone, whose picture is laid from its blocks (<see cref="WriteWhole"/>),
    /// or for a kind of block the scope shows nothing for.
    /// </summary>
    /// <param name="rules">The rules, which are changed in place.</param>
    /// <param name="collision">The kind of block it is in the level.</param>
    /// <param name="reaction">The name of what that kind of block does, as the scope's reveals are listed by.</param>
    /// <param name="width">How many tiles across it is.</param>
    /// <param name="height">How many tiles down it is.</param>
    /// <param name="showsItselfAgain">Whether a block of one tile comes back looking like what it is, and not like the level's tile.</param>
    /// <param name="whole">The name of its one picture in the sets of graphics, where it is a stone of several tiles; null for a kind of block that is none.</param>
    /// <exception cref="InvalidDataException">The scope's pictures are not one for each tile, or differ from what a bomb shows, or from tile to tile of a block that is no stone.</exception>
    private List<int> AddSight(BlockTypeData rules, RoomCollisionType collision, string reaction, int width, int height, bool showsItselfAgain = false, string? whole = null)
    {
        if (!Sight().TryGetValue((collision.ToString(), reaction), out int[]? parts))
            return [];
        if (parts.Length != width * height)
            throw new InvalidDataException($"The X-ray scope shows the {collision} block {reaction} with {parts.Length} pictures, and it has {width * height} tiles.");
        rules.RevealedBySight = true;
        BlockPicturesData pictures = rules.Pictures ?? new BlockPicturesData();
        if (pictures.Intact is { } bombed && parts.Any(part => RulesPicture(part) != bombed))
            throw new InvalidDataException($"The X-ray scope and a bomb show the {collision} block {reaction} differently.");
        bool alike = parts.Distinct().Count() == 1;
        if (alike)
        {
            pictures.Intact = RulesPicture(parts[0]);
        }
        else
        {
            if (whole is null)
                throw new InvalidDataException($"The {collision} block {reaction} looks different from tile to tile, and its one picture has no name.");
            pictures.IntactWhole = new()
            {
                Picture = RulesPicture(whole),
                Across = width,
                Down = height,
                TileSize = Block,
            };
        }

        rules.Pictures ??= pictures;
        if (parts.Length == 1 && !showsItselfAgain)
            rules.HidesAgain = true;
        return alike ? [.. parts] : [];
    }

    /// <summary>
    /// What the X-ray scope shows each kind of block as, read once from the reveals. A kind the old game lists with no
    /// reaction is kept under an empty one.
    /// </summary>
    private Dictionary<(string Collision, string Reaction), int[]> Sight()
    {
        if (_sight is not null)
            return _sight;
        _sight = [];
        foreach ((SuperMetroid.Core.Samus.Abilities.Artwork.XrayRevealVisualKey key, XrayRevealVisualBlocks blocks) in _xray.blocks)
        {
            // The parts of a block, in the order of its tiles.
            int[] shown = [.. blocks.InReadingOrder.Select(block => block.Block)];
            _sight[(RoomCollisionTypeKeys.Written.Of(key.Type), key.Reaction?.Key ?? "")] = shown;
        }

        return _sight;
    }

    /// <summary>
    /// The picture a tile that is no reacting block shows to the X-ray scope in place of its own: nothing for a wall
    /// that is air, the old game's own picture for the few solid kinds it marks. Null for a tile the scope shows as
    /// it always is.
    /// </summary>
    /// <param name="terrain">The level's block at the tile.</param>
    /// <param name="behavior">What the level says that block does, which the scope's reveals are listed by.</param>
    /// <param name="tileset">The set of graphics the layout is drawn in.</param>
    /// <param name="own">The name of the picture the tile always shows, as it is turned (<see cref="TilePicture.Shown"/>), or null where it shows none.</param>
    /// <returns>The path of the picture, empty for nothing.</returns>
    private string? SeenAs(RoomTerrainBlock terrain, RoomBlockBehavior behavior, string tileset, string? own)
    {
        string reaction = terrain.Collision switch
        {
            RoomCollisionType.ShootableBlock or RoomCollisionType.ShootableAir => $"{behavior.Shootable}",
            RoomCollisionType.BombableBlock or RoomCollisionType.BombableAir => $"{behavior.Bombable}",
            RoomCollisionType.SpecialBlock => $"{behavior.Special}",
            RoomCollisionType.SpecialAir => $"{behavior.SpecialAir}",
            RoomCollisionType.SpikeBlock or RoomCollisionType.SpikeAir => $"{behavior.Spike}",
            RoomCollisionType.GrappleBlock => $"{behavior.Grapple}",
            _ => "",
        };
        if (!Sight().TryGetValue((terrain.Collision.ToString(), reaction), out int[]? parts) || parts.Length != 1)
            return null;
        string seen = Picture(tileset, parts[0], BlockMirroring.None)?.Shown ?? "";
        return seen == (own ?? "") ? null : seen;
    }

    /// <summary>The frames of a change to a block that undoes itself.</summary>
    /// <param name="change">The change, after which the block is as it was.</param>
    private IEnumerable<(BreakupFrame Shown, int Updates, SoundEffectId? Sound, SoundRequestPriority Priority)> Frames(BlockReactionChange change) =>
        change.Frames.Select(frame => (Shown(frame.Image), frame.Updates, frame.SoundBefore, frame.SoundPriority));

    /// <summary>The frames of a change to the terrain that is a single block breaking up.</summary>
    /// <param name="change">The change, as the old game's scripts set it going rather than a hit on the block.</param>
    private IEnumerable<(BreakupFrame Shown, int Updates, SoundEffectId? Sound, SoundRequestPriority Priority)> Frames(TerrainChange change) =>
        change.Frames.Select(frame => (Shown(new BlockReactionImage.Drawn(frame.Draw)), frame.Updates, frame.SoundBefore, frame.SoundPriority));

    /// <summary>The frames of a change to a block that lasts.</summary>
    /// <param name="change">The change, after which the block stays gone.</param>
    private IEnumerable<(BreakupFrame Shown, int Updates, SoundEffectId? Sound, SoundRequestPriority Priority)> Frames(LastingBlockReactionChange change) =>
        change.Frames.Select(frame => (Shown(frame.Image), frame.Updates, frame.SoundBefore, frame.SoundPriority));

    /// <summary>
    /// The frames of a block the grapple beam breaks, from when it starts to break: before that the old game shows it
    /// whole for as long as it holds, which is not part of its breaking.
    /// </summary>
    /// <param name="change">What the beam's hold on the block sets going.</param>
    /// <exception cref="InvalidDataException">The change shows something that is not a picture of a grapple block.</exception>
    private IEnumerable<(BreakupFrame Shown, int Updates, SoundEffectId? Sound, SoundRequestPriority Priority)> GrappleFrames(BlockReactionChange change) =>
        GrappleFrames(change, held => { });

    /// <summary>How many updates the old game shows a block the grapple beam breaks whole, once the beam has it, before it breaks.</summary>
    /// <param name="change">What the beam's hold on the block sets going.</param>
    /// <exception cref="InvalidDataException">The change does not begin with the block shown whole.</exception>
    private int GrappleHeldUpdates(BlockReactionChange change)
    {
        int held = 0;
        foreach ((BreakupFrame _, int _, SoundEffectId? _, SoundRequestPriority _) in GrappleFrames(change, updates => held += updates))
        {
        }

        return held > 0 ? held : throw new InvalidDataException("A grapple block that breaks is never shown whole before it does.");
    }

    /// <summary>
    /// The frames of a block the grapple beam breaks, from when it starts to break, telling of the frames before that
    /// show it whole. They are told of only as the frames are enumerated.
    /// </summary>
    /// <param name="change">What the beam's hold on the block sets going.</param>
    /// <param name="heldFor">Called with the updates of each frame left out for showing the block whole.</param>
    /// <exception cref="InvalidDataException">The block is shown whole again in the middle of its breaking.</exception>
    private IEnumerable<(BreakupFrame Shown, int Updates, SoundEffectId? Sound, SoundRequestPriority Priority)> GrappleFrames(BlockReactionChange change, Action<int> heldFor)
    {
        const string directory = AssetFamilyNames.RoomObjectGrappleBlockVisualDirectoryName;
        bool breaking = false;
        foreach (BlockReactionFrame frame in change.Frames)
        {
            if (frame.Image is not BlockReactionImage.Drawn { Draw: RoomObjectFrameDraw<GrappleBlockDraw> draw })
            {
                yield return (new BreakupFrame(true, null), frame.Updates, frame.SoundBefore, frame.SoundPriority);
                continue;
            }

            if (draw.Frame == GrappleBlockDraw.Intact)
            {
                if (breaking)
                    throw new InvalidDataException("A grapple block is shown whole in the middle of its breaking.");
                heldFor(frame.Updates);
                continue;
            }

            breaking = true;
            int? block = FrameBlock(directory, RoomObjectGrappleBlockFrames.VisualId(draw.Frame), 0, 0)?.Block;
            yield return (new BreakupFrame(false, block), frame.Updates, frame.SoundBefore, frame.SoundPriority);
        }
    }

    /// <summary>
    /// Adds to a block's rules that a bomb shows it for what it is, with the picture the old game's change draws over
    /// it. Gives the block whose picture that is.
    /// </summary>
    /// <param name="rules">The rules, which are changed in place: any pictures they had are replaced.</param>
    /// <param name="reveal">What a bomb's blast on the block sets going.</param>
    /// <param name="width">How many tiles across the block is.</param>
    /// <param name="height">How many tiles down it is.</param>
    /// <exception cref="InvalidDataException">The change draws other than one picture, or different pictures over the block's parts.</exception>
    private int AddReveal(BlockTypeData rules, LastingBlockReactionChange reveal, int width, int height)
    {
        if (reveal.Frames.Count != 1)
            throw new InvalidDataException($"A bomb's showing of a block draws {reveal.Frames.Count} pictures, where one was expected.");
        RoomObjectDraw draw = reveal.Frames[0].Draw;
        (string directory, string frame) = draw switch
        {
            _ when draw == SpeedBoosterBlockObjectDrawDefinitions.BombRevealDraw =>
                (AssetFamilyNames.RoomObjectSpeedBoosterVisualDirectoryName, RoomObjectSpeedBoosterFrames.VisualId(draw)),
            RoomObjectFrameDraw<ContactCrumbleRestoreDraw> or RoomObjectFrameDraw<BombBlockRestoreDraw> =>
                (AssetFamilyNames.RoomObjectLinkedRestoreVisualDirectoryName, RoomObjectLinkedRestoreFrames.VisualId(draw)),
            _ => (AssetFamilyNames.RoomObjectRevealAndWallVisualDirectoryName, RoomObjectRevealAndWallFrames.VisualId(draw)),
        };
        int? shown = null;
        for (int down = 0; down < height; down++)
        {
            for (int across = 0; across < width; across++)
            {
                int block = FrameBlock(directory, frame, across, down)?.Block
                    ?? throw new InvalidDataException($"The frame {frame} that shows a block for what it is draws nothing at one of its parts.");
                if ((shown ??= block) != block)
                    throw new InvalidDataException($"The frame {frame} shows a block for what it is with different pictures at its parts, which a block type cannot say.");
            }
        }

        rules.HiddenUntil = Revealers();
        rules.Pictures = new() { Intact = RulesPicture(shown!.Value) };
        return shown.Value;
    }
}
