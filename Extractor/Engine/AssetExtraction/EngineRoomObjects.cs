using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures of the things the old game draws into a room with the room's own blocks: door caps, gates, stations.
/// The assets keep each as cells of blocks, so the same thing looks as the room's set of graphics draws those
/// blocks. A picture is therefore written once for every set of graphics, or for those the rooms that place the thing are
/// drawn with (<see cref="PlacedSets"/>), into a folder named for the set, and named by one path that has the Godot game's
/// placeholder for the room's set in it. A door's cap, a gate's housing and a gate's switch, which several sets draw alike, are
/// written once for each colouring instead (<see cref="WriteInColourings"/>).
/// </summary>
internal sealed partial class EngineRoomObjects
{
    /// <summary>The width and height of a block, in pixels.</summary>
    internal const int Block = 16;

    /// <summary>What stands in a picture's path for the set of graphics a room is drawn with, as the Godot game reads it.</summary>
    internal const string GraphicsPlaceholder = "{graphics}";

    /// <summary>The tree the pictures are written into.</summary>
    private readonly EngineAssetTree _tree;
    /// <summary>The composed sheets the blocks' pictures are cut from.</summary>
    private readonly EngineSheets _sheets;
    /// <summary>The blocks each frame of the old game's room objects draws.</summary>
    private readonly RoomObjectFramePictures _frames;
    /// <summary>The sets of graphics the rooms are drawn with, by the old game's names for them.</summary>
    private readonly IReadOnlyList<string> _graphicsSets;

    /// <summary>The room objects' pictures, of the frames <paramref name="frames"/>, for the sets of graphics <paramref name="graphicsSets"/>.</summary>
    /// <param name="tree">The tree the pictures are written into.</param>
    /// <param name="sheets">The composed sheets the blocks' pictures are cut from.</param>
    /// <param name="frames">The blocks each frame of the old game's room objects draws.</param>
    /// <param name="graphicsSets">The sets, by the old game's names for them.</param>
    internal EngineRoomObjects(EngineAssetTree tree, EngineSheets sheets, RoomObjectFramePictures frames, IReadOnlyList<string> graphicsSets)
    {
        _tree = tree;
        _sheets = sheets;
        _frames = frames;
        _graphicsSets = graphicsSets;
    }

    /// <summary>The name of a set of graphics as the Godot game's files write it: a layout's "graphics" and the folder of its pictures.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    internal static string GraphicsName(string graphicsSet) => EngineSheets.FileName(graphicsSet);

    /// <summary>
    /// The pixels of one block of a set of graphics, mirrored as asked: the part of it behind a room's things and the
    /// part in front, as one picture. None for a block the set does not draw.
    /// </summary>
    /// <remarks>Drawn once and shared (<see cref="EngineSheets.BlockPixels"/>): read, never changed.</remarks>
    /// <param name="sheets">The composed sheets, which keep what is drawn.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="block">The block's number in the set.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static RgbaPixel[]? BlockPixels(EngineSheets sheets, string graphicsSet, int block, bool mirroredAcross, bool mirroredDown) =>
        sheets.BlockPixels(new EngineSheets.BlockDrawing(graphicsSet, BlockFrame(block), InFront: false, mirroredAcross, mirroredDown));

    /// <summary>Draws what <see cref="BlockPixels"/> gives, for the picture named <paramref name="frame"/>.</summary>
    /// <param name="sheets">The composed sheets.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The picture's name on the set's sheet; its part in front has "^front" after that.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static RgbaPixel[]? DrawPixels(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown)
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        RgbaPixel[]? behind = sheets.FramePixels(family, graphicsSet, frame, Block, Block);
        RgbaPixel[]? front = sheets.FramePixels(family, graphicsSet, $"{frame}^front", Block, Block);
        if (behind is null && front is null)
            return null;
        var pixels = new RgbaPixel[Block * Block];
        for (int y = 0; y < Block; y++)
        {
            for (int x = 0; x < Block; x++)
            {
                int from = (mirroredDown ? Block - 1 - y : y) * Block + (mirroredAcross ? Block - 1 - x : x);
                pixels[y * Block + x] = front is not null && front[from].A != 0 ? front[from] : behind is not null ? behind[from] : default;
            }
        }

        return pixels;
    }

    /// <summary>
    /// The region of each pixel of a named picture of a set of graphics, a block in size and mirrored as asked, as
    /// <see cref="BlockPixels"/> lays its part in front over its part behind. Null for a set whose sheet tells no
    /// regions apart, and for a picture the set does not draw.
    /// </summary>
    /// <remarks>Found once and shared (<see cref="EngineSheets.BlockRegions"/>): read, never changed.</remarks>
    /// <param name="sheets">The composed sheets, which keep what is found.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The picture's name on the set's sheet.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static int[]? NamedBlockRegions(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown) =>
        sheets.BlockRegions(new EngineSheets.BlockDrawing(graphicsSet, frame, InFront: false, mirroredAcross, mirroredDown));

    /// <summary>Finds what <see cref="NamedBlockRegions"/> gives.</summary>
    /// <param name="sheets">The composed sheets.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The picture's name on the set's sheet; its part in front has "^front" after that.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static int[]? DrawRegions(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown)
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        if (!sheets.HasRegions(family, graphicsSet))
            return null;
        RgbaPixel[]? behind = sheets.FramePixels(family, graphicsSet, frame, Block, Block);
        RgbaPixel[]? front = sheets.FramePixels(family, graphicsSet, $"{frame}^front", Block, Block);
        if (behind is null && front is null)
            return null;
        int[]? behindRegions = sheets.FrameRegions(family, graphicsSet, frame, Block, Block);
        int[]? frontRegions = sheets.FrameRegions(family, graphicsSet, $"{frame}^front", Block, Block);
        var regions = new int[Block * Block];
        for (int y = 0; y < Block; y++)
        {
            for (int x = 0; x < Block; x++)
            {
                int from = (mirroredDown ? Block - 1 - y : y) * Block + (mirroredAcross ? Block - 1 - x : x);
                regions[y * Block + x] = front is not null && front[from].A != 0 ? frontRegions![from] : behind is not null ? behindRegions![from] : 0;
            }
        }

        return regions;
    }

    /// <summary>
    /// The pixels of the part of a named picture of a set of graphics that lies in front of a room's things, a block
    /// in size and mirrored as asked. Null for a picture with no such part, or whose such part shows nothing.
    /// </summary>
    /// <remarks>Drawn once and shared (<see cref="EngineSheets.BlockPixels"/>): read, never changed.</remarks>
    /// <param name="sheets">The composed sheets, which keep what is drawn.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The whole picture's name on the set's sheet.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static RgbaPixel[]? NamedBlockFrontPixels(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown) =>
        sheets.BlockPixels(new EngineSheets.BlockDrawing(graphicsSet, frame, InFront: true, mirroredAcross, mirroredDown));

    /// <summary>Draws what <see cref="NamedBlockFrontPixels"/> gives.</summary>
    /// <param name="sheets">The composed sheets.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The whole picture's name on the set's sheet; the part looked for has "^front" after that.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static RgbaPixel[]? DrawFrontPixels(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown)
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        RgbaPixel[]? front = sheets.FramePixels(family, graphicsSet, $"{frame}^front", Block, Block);
        if (front is null || Array.TrueForAll(front, pixel => pixel.A == 0))
            return null;
        var pixels = new RgbaPixel[Block * Block];
        for (int y = 0; y < Block; y++)
        {
            for (int x = 0; x < Block; x++)
                pixels[y * Block + x] = front[(mirroredDown ? Block - 1 - y : y) * Block + (mirroredAcross ? Block - 1 - x : x)];
        }

        return pixels;
    }

    /// <summary>
    /// The region of each pixel of the part <see cref="NamedBlockFrontPixels"/> gives. Null for a set whose sheet
    /// tells no regions apart, and for a picture with no such part.
    /// </summary>
    /// <remarks>Found once and shared (<see cref="EngineSheets.BlockRegions"/>): read, never changed.</remarks>
    /// <param name="sheets">The composed sheets, which keep what is found.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The whole picture's name on the set's sheet.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static int[]? NamedBlockFrontRegions(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown) =>
        sheets.BlockRegions(new EngineSheets.BlockDrawing(graphicsSet, frame, InFront: true, mirroredAcross, mirroredDown));

    /// <summary>Finds what <see cref="NamedBlockFrontRegions"/> gives.</summary>
    /// <param name="sheets">The composed sheets.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="frame">The whole picture's name on the set's sheet; the part looked for has "^front" after that.</param>
    /// <param name="mirroredAcross">Whether it is flipped left for right.</param>
    /// <param name="mirroredDown">Whether it is flipped top for bottom.</param>
    internal static int[]? DrawFrontRegions(EngineSheets sheets, string graphicsSet, string frame, bool mirroredAcross, bool mirroredDown)
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName;
        if (!sheets.HasRegions(family, graphicsSet) || sheets.FrameRegions(family, graphicsSet, $"{frame}^front", Block, Block) is not { } front)
            return null;
        var regions = new int[Block * Block];
        for (int y = 0; y < Block; y++)
        {
            for (int x = 0; x < Block; x++)
                regions[y * Block + x] = front[(mirroredDown ? Block - 1 - y : y) * Block + (mirroredAcross ? Block - 1 - x : x)];
        }

        return regions;
    }

    /// <summary>The name on a set's sheet of the picture of the block numbered <paramref name="block"/>.</summary>
    /// <param name="block">The block's number in the set, as a level's blocks name it.</param>
    internal static string BlockFrame(int block) => $"block {block}";

    /// <summary>The cells of the frame named <paramref name="frame"/> among those kept under <paramref name="directory"/>.</summary>
    /// <exception cref="InvalidDataException">No such frame is kept there.</exception>
    /// <param name="directory">The folder of the kind of room object the frame is of.</param>
    /// <param name="frame">The frame's name there.</param>
    /// <returns>What each cell shows, by how far across and down it lies from the object's block.</returns>
    private IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance> Cells(string directory, string frame) => _frames.Picture(directory, frame).Cells;

    /// <summary>
    /// The blocks a frame covers, counted from the block its object is placed on: the leftmost and topmost, and how
    /// many across and down. Only the cells <paramref name="wanted"/> picks out are counted, where it is given.
    /// </summary>
    /// <param name="directory">The folder of the kind of room object the frame is of.</param>
    /// <param name="frame">The frame's name there.</param>
    /// <param name="wanted">Which cells count, by how far across and down from the object's block; null for all of them.</param>
    /// <exception cref="InvalidDataException">The frame has none of the cells asked for.</exception>
    internal (int Left, int Top, int Columns, int Rows) Bounds(string directory, string frame, Func<int, int, bool>? wanted = null)
    {
        var at = Cells(directory, frame).Keys.Select(cell => (cell.X, cell.Y))
            .Where(cell => wanted is null || wanted(cell.X, cell.Y)).ToList();
        if (at.Count == 0)
            throw new InvalidDataException($"The room object frame {frame} has none of the cells asked for.");
        int left = at.Min(cell => cell.X), top = at.Min(cell => cell.Y);
        return (left, top, at.Max(cell => cell.X) - left + 1, at.Max(cell => cell.Y) - top + 1);
    }

    /// <summary>
    /// Writes the picture of one frame for every set of graphics, or for those <paramref name="placed"/> gives, under
    /// <paramref name="folder"/>, and returns the one path that names them all. The picture's top-left corner is that of
    /// the frame's leftmost and topmost cell; a cell with no block shows nothing, and so does a block a set of graphics
    /// does not draw.
    /// </summary>
    /// <param name="directory">Where the assets keep the frame.</param>
    /// <param name="frame">The frame.</param>
    /// <param name="folder">The folder of the asset tree its pictures go under.</param>
    /// <param name="wanted">Which of its cells to draw, by how far across and down from the object's block; all of them when not given.</param>
    /// <param name="name">The picture's name, where it is not the frame's.</param>
    /// <param name="over">
    /// Something drawn over its blocks and under the part of them that the cartridge draws in front: its pixels, their
    /// width and height, and where their corner lies in the picture.
    /// </param>
    /// <param name="rows">How many blocks tall to make the picture at least, where that is more than its cells are.</param>
    /// <param name="placed">The sets to write it for, those of the rooms that place what it is of; every set when not given.</param>
    /// <param name="turn">How the whole picture, laid, is turned before it is written.</param>
    internal string Picture(
        string directory, string frame, string folder, Func<int, int, bool>? wanted = null, string? name = null,
        (RgbaPixel[] Pixels, int Width, int Height, int Left, int Top)? over = null, int rows = 0, PlacedSets? placed = null,
        PictureTurn turn = PictureTurn.None)
    {
        IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells = Cells(directory, frame);
        (int firstColumn, int firstRow, int columns, int rowsOfCells) = Bounds(directory, frame, wanted);
        rows = Math.Max(rows, rowsOfCells);
        name = EngineSheets.FileName(name ?? frame);
        foreach (string graphicsSet in _graphicsSets)
        {
            string path = $"{folder}/{GraphicsName(graphicsSet)}/{name}.png";
            if (placed?.Rooms.ContainsKey(graphicsSet) == false || _tree.Holds(path))
                continue;
            var canvas = new RgbaPixel[columns * Block * rows * Block];

            // The part of its blocks that the cartridge draws in front of what stands in the room is written beside
            // the picture, as a tile's is, for the Godot game to draw there.
            var front = new RgbaPixel[canvas.Length];
            DrawBlocks(cells, frame, graphicsSet, wanted, firstColumn, firstRow, columns, canvas, front);

            if (over is { } drawn)
            {
                if (drawn.Left < 0 || drawn.Top < 0 || drawn.Left + drawn.Width > columns * Block || drawn.Top + drawn.Height > rows * Block)
                    throw new InvalidDataException($"What is drawn over the room object frame {frame} does not lie inside it.");
                for (int y = 0; y < drawn.Height; y++)
                {
                    for (int x = 0; x < drawn.Width; x++)
                    {
                        RgbaPixel pixel = drawn.Pixels[y * drawn.Width + x];
                        if (pixel.A == 0)
                            continue;
                        // It lies over the blocks and under their front part, which is written beside the picture
                        // as it is: where the cartridge draws one of its sprites of the ordinary standing.
                        canvas[(drawn.Top + y) * columns * Block + drawn.Left + x] = pixel;
                    }
                }
            }

            (int width, int height) = Turned(ref canvas, columns * Block, rows * Block, turn);
            Turned(ref front, columns * Block, rows * Block, turn);
            WriteDrawn(path, width, height, canvas, front);
        }

        return $"{folder}/{GraphicsPlaceholder}/{name}.png";
    }

    /// <summary>
    /// Writes one picture of several frames of a thing the old game draws in parts, one above another, for the sets
    /// <paramref name="placed"/> gives, under <paramref name="folder"/>, and returns the one path that names them all. The
    /// picture is as wide as the first frame, and shows nothing in a row no frame is in.
    /// </summary>
    /// <param name="directory">Where the assets keep the frames.</param>
    /// <param name="frames">Each frame, and the row of the picture its topmost cell lies in, counted in blocks from the top.</param>
    /// <param name="folder">The folder of the asset tree its pictures go under.</param>
    /// <param name="name">The picture's name.</param>
    /// <param name="rows">How many blocks tall the picture is.</param>
    /// <param name="placed">The sets to write it for, those of the rooms that place what it is of.</param>
    internal string Column(string directory, IReadOnlyList<(string Frame, int Row)> frames, string folder, string name, int rows, PlacedSets placed)
    {
        (_, _, int columns, _) = Bounds(directory, frames[0].Frame);
        name = EngineSheets.FileName(name);
        foreach (string graphicsSet in _graphicsSets)
        {
            string path = $"{folder}/{GraphicsName(graphicsSet)}/{name}.png";
            if (!placed.Rooms.ContainsKey(graphicsSet) || _tree.Holds(path))
                continue;
            var canvas = new RgbaPixel[columns * Block * rows * Block];
            var front = new RgbaPixel[canvas.Length];
            foreach ((string frame, int row) in frames)
            {
                (int firstColumn, int firstRow, int across, int down) = Bounds(directory, frame);
                if (across != columns || row < 0 || row + down > rows)
                    throw new InvalidDataException($"The room object frame {frame} does not lie inside the picture {name}.");
                DrawBlocks(Cells(directory, frame), frame, graphicsSet, null, firstColumn, firstRow - row, columns, canvas, front);
            }

            WriteDrawn(path, columns * Block, rows * Block, canvas, front);
        }

        return $"{folder}/{GraphicsPlaceholder}/{name}.png";
    }

    /// <summary>
    /// Writes one picture of blocks of a room's own level, for a thing the old game leaves to the level to draw, in the
    /// set of graphics the room is drawn with, under <paramref name="folder"/>, and returns the path that names it. A cell
    /// that is not given, or shows nothing, is clear.
    /// </summary>
    /// <param name="graphicsSet">The room's set, by the old game's name for it.</param>
    /// <param name="cells">What each block shows, by how far across and down it lies from the thing's block.</param>
    /// <param name="area">The blocks the picture covers, counted from the thing's block; every cell lies in it.</param>
    /// <param name="folder">The folder of the asset tree the picture goes under.</param>
    /// <param name="name">The picture's name.</param>
    internal string LevelPicture(
        string graphicsSet, IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells, (int Left, int Top, int Columns, int Rows) area, string folder, string name)
    {
        foreach (Offset16<RoomBlocks> cell in cells.Keys)
        {
            if (cell.X < area.Left || cell.Y < area.Top || cell.X >= area.Left + area.Columns || cell.Y >= area.Top + area.Rows)
                throw new InvalidDataException($"The block {cell.X} across and {cell.Y} down does not lie inside the picture {name}.");
        }

        name = EngineSheets.FileName(name);
        var canvas = new RgbaPixel[area.Columns * Block * area.Rows * Block];
        var front = new RgbaPixel[canvas.Length];
        DrawBlocks(cells, name, graphicsSet, null, area.Left, area.Top, area.Columns, canvas, front);
        WriteDrawn($"{folder}/{GraphicsName(graphicsSet)}/{name}.png", area.Columns * Block, area.Rows * Block, canvas, front);
        return $"{folder}/{GraphicsPlaceholder}/{name}.png";
    }

    /// <summary>
    /// Writes, beside the picture of <paramref name="frame"/> that <see cref="Picture"/> wrote whole and unturned, its map of
    /// regions, and its front part's, laid from its blocks' as the picture is: for a thing whose colours the room's effects
    /// change, some of them in one region of its set's blocks alone. A set whose sheet tells no regions apart has none.
    /// </summary>
    /// <param name="directory">Where the assets keep the frame.</param>
    /// <param name="frame">The frame.</param>
    /// <param name="folder">The folder of the asset tree its pictures were written under.</param>
    /// <param name="name">The picture's name.</param>
    /// <param name="placed">The sets the picture was written for.</param>
    internal void WriteRegions(string directory, string frame, string folder, string name, PlacedSets placed)
    {
        (int firstColumn, int firstRow, int columns, int rows) = Bounds(directory, frame);
        int width = columns * Block, height = rows * Block;
        foreach (string graphicsSet in _graphicsSets)
        {
            if (!placed.Rooms.ContainsKey(graphicsSet))
                continue;
            int[] regions = new int[width * height], front = new int[width * height];
            foreach ((Offset16<RoomBlocks> place, RoomBlockAppearance shown) in Cells(directory, frame))
            {
                if (shown.Shows == RoomBlockShown.Nothing)
                    continue;
                string block = BlockFrame(shown.Block);
                bool across = (shown.Mirroring & BlockMirroring.Horizontal) != 0, down = (shown.Mirroring & BlockMirroring.Vertical) != 0;
                Lay(NamedBlockRegions(_sheets, graphicsSet, block, across, down), regions);
                Lay(NamedBlockFrontRegions(_sheets, graphicsSet, block, across, down), front);

                void Lay(int[]? from, int[] onto)
                {
                    for (int y = 0; from is not null && y < Block; y++)
                        from.AsSpan(y * Block, Block).CopyTo(onto.AsSpan(((place.Y - firstRow) * Block + y) * width + (place.X - firstColumn) * Block, Block));
                }
            }

            string path = $"{folder}/{GraphicsName(graphicsSet)}/{EngineSheets.FileName(name)}.png";
            PictureSource source = PictureSource.Made("the regions of a room object, laid from its blocks' own");
            _tree.WriteRegionMap(path, width, height, regions, source);
            _tree.WriteRegionMap(EngineAssetTree.FrontPath(path), width, height, front, source);
        }
    }

    /// <summary>Puts in place of <paramref name="pixels"/> the same picture turned, and gives its width and height so.</summary>
    /// <param name="pixels">The picture's pixels, row by row.</param>
    /// <param name="width">Its width before it is turned, in pixels.</param>
    /// <param name="height">Its height before it is turned, in pixels.</param>
    /// <param name="turn">The turn.</param>
    private static (int Width, int Height) Turned(ref RgbaPixel[] pixels, int width, int height, PictureTurn turn)
    {
        var turned = new RgbaPixel[pixels.Length];
        (int Width, int Height) size = PictureTurns.Turn<RgbaPixel>(pixels, width, height, turn, turned);
        pixels = turned;
        return size;
    }

    /// <summary>Writes a picture laid from blocks, with the part of it in front beside it where it has one.</summary>
    /// <param name="path">The picture's path in the tree.</param>
    /// <param name="width">Its width in pixels.</param>
    /// <param name="height">Its height in pixels.</param>
    /// <param name="canvas">Its pixels, row by row.</param>
    /// <param name="front">The part of them in front of what stands in the room, clear elsewhere; all clear for none.</param>
    private void WriteDrawn(string path, int width, int height, RgbaPixel[] canvas, RgbaPixel[] front)
    {
        _tree.WritePicture(path, width, height, canvas, PictureSource.Made("a room object laid from its blocks and the sprites drawn over them"));
        if (front.Any(pixel => pixel.A != 0))
            _tree.WriteMap(EngineAssetTree.FrontPath(path), width, height, front, PictureSource.Made("the front part of a room object, laid from its blocks' front parts"));
    }

    /// <summary>
    /// Whether a set of graphics draws <paramref name="frame"/> as it draws <paramref name="other"/> turned by
    /// <paramref name="turn"/>, pixel for pixel, the part of it in front too.
    /// </summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep both frames.</param>
    /// <param name="frame">The frame asked about.</param>
    /// <param name="other">The frame it may be, turned.</param>
    /// <param name="turn">The turn.</param>
    /// <param name="wanted">Which cells of each count, by how far across and down from the object's block; all of them when not given.</param>
    internal bool DrawsTurned(string graphicsSet, string directory, string frame, string other, PictureTurn turn, Func<int, int, bool>? wanted = null)
    {
        (RgbaPixel[] whole, RgbaPixel[] front, int width, int height) = Drawn(graphicsSet, directory, frame, wanted);
        (RgbaPixel[] otherWhole, RgbaPixel[] otherFront, int otherWidth, int otherHeight) = Drawn(graphicsSet, directory, other, wanted);
        var turned = new RgbaPixel[otherWhole.Length];
        bool Same(RgbaPixel[] pixels, RgbaPixel[] from) =>
            PictureTurns.Turn<RgbaPixel>(from, otherWidth, otherHeight, turn, turned) == (width, height)
            && pixels.Zip(turned).All(pair => pair.First == pair.Second || (pair.First.A == 0 && pair.Second.A == 0));
        return Same(whole, otherWhole) && Same(front, otherFront);
    }

    /// <summary>Whether a set of graphics draws some pixel columns of <paramref name="frame"/> as it draws those of <paramref name="other"/>, pixel for pixel, the part in front too.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep both frames.</param>
    /// <param name="frame">The frame asked about.</param>
    /// <param name="other">The frame it is compared with, drawn as large.</param>
    /// <param name="wanted">Which cells of each count, by how far across and down from the object's block.</param>
    /// <param name="from">The first of the columns.</param>
    /// <param name="columns">How many of them.</param>
    internal bool DrawsColumnsAlike(string graphicsSet, string directory, string frame, string other, Func<int, int, bool> wanted, int from, int columns)
    {
        (RgbaPixel[] whole, RgbaPixel[] front, int width, int height) = Drawn(graphicsSet, directory, frame, wanted);
        (RgbaPixel[] otherWhole, RgbaPixel[] otherFront, int otherWidth, int otherHeight) = Drawn(graphicsSet, directory, other, wanted);
        bool Same(RgbaPixel[] pixels, RgbaPixel[] others) => pixels.Zip(others).Where((_, at) => at % width >= from && at % width < from + columns)
            .All(pair => pair.First == pair.Second || (pair.First.A == 0 && pair.Second.A == 0));
        return (width, height) == (otherWidth, otherHeight) && Same(whole, otherWhole) && Same(front, otherFront);
    }

    /// <summary>Whether a set of graphics draws <paramref name="frame"/> as nothing at all.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep the frame.</param>
    /// <param name="frame">The frame's name there.</param>
    internal bool DrawsNothing(string graphicsSet, string directory, string frame) =>
        Array.TrueForAll(Drawn(graphicsSet, directory, frame).Whole, pixel => pixel.A == 0);

    /// <summary>What a set of graphics draws of a frame, and the part of that in front, each row by row, with their width and height in pixels.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep the frame.</param>
    /// <param name="frame">The frame's name there.</param>
    /// <param name="wanted">Which of its cells to draw, by how far across and down from the object's block; all of them when not given.</param>
    private (RgbaPixel[] Whole, RgbaPixel[] Front, int Width, int Height) Drawn(string graphicsSet, string directory, string frame, Func<int, int, bool>? wanted = null)
    {
        (int firstColumn, int firstRow, int columns, int rows) = Bounds(directory, frame, wanted);
        var whole = new RgbaPixel[columns * Block * rows * Block];
        var front = new RgbaPixel[whole.Length];
        DrawBlocks(Cells(directory, frame), frame, graphicsSet, wanted, firstColumn, firstRow, columns, whole, front);
        return (whole, front, columns * Block, rows * Block);
    }

    /// <summary>
    /// Draws a frame's blocks, in one set of graphics, onto <paramref name="canvas"/>, <paramref name="columns"/>
    /// blocks wide from the frame's cell at <paramref name="firstColumn"/> and <paramref name="firstRow"/>, and the
    /// part of them drawn in front of what stands in the room onto <paramref name="front"/>.
    /// </summary>
    /// <param name="cells">The frame's cells, by how far across and down each lies from the object's block.</param>
    /// <param name="frame">The frame's name, which is not read.</param>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="wanted">Which cells to draw; null for all of them.</param>
    /// <param name="firstColumn">How far across from the object's block the canvas begins, in blocks.</param>
    /// <param name="firstRow">How far down from it the canvas begins, in blocks.</param>
    /// <param name="columns">The width of both canvases in blocks.</param>
    /// <param name="canvas">The pixels drawn on, row by row, which must be clear where no cell draws.</param>
    /// <param name="front">A canvas of the same size for the parts in front.</param>
    private void DrawBlocks(
        IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells, string frame, string graphicsSet, Func<int, int, bool>? wanted, int firstColumn, int firstRow, int columns,
        RgbaPixel[] canvas, RgbaPixel[] front)
    {
        foreach ((Offset16<RoomBlocks> place, RoomBlockAppearance shown) in cells)
        {
            if (wanted is not null && !wanted(place.X, place.Y))
                continue;
            if (shown.Shows == RoomBlockShown.Nothing)
                continue;
            int block = shown.Block;
            bool across = (shown.Mirroring & BlockMirroring.Horizontal) != 0, down = (shown.Mirroring & BlockMirroring.Vertical) != 0;
            if (BlockPixels(_sheets, graphicsSet, block, across, down) is not { } pixels)
                continue;
            int left = (place.X - firstColumn) * Block, top = (place.Y - firstRow) * Block;
            for (int y = 0; y < Block; y++)
                pixels.AsSpan(y * Block, Block).CopyTo(canvas.AsSpan((top + y) * columns * Block + left, Block));
            if (NamedBlockFrontPixels(_sheets, graphicsSet, BlockFrame(block), across, down) is { } inFront)
            {
                for (int y = 0; y < Block; y++)
                    inFront.AsSpan(y * Block, Block).CopyTo(front.AsSpan((top + y) * columns * Block + left, Block));
            }
        }
    }

    /// <summary>
    /// The emission map (<see cref="EngineAssetTree.EmissionPath"/>) of the picture of <paramref name="frame"/> in each of
    /// <paramref name="sets"/> that has one: the picture's own pixels within its
    /// glowing surface, clear everywhere else (the experiment of #3999). The surface is found by its shape, the same in every
    /// set that draws the frame in the same shape: the pixels that differ from <paramref name="otherFrame"/> of
    /// <paramref name="otherDirectory"/>, the same object in another colour drawn the same size cell for cell (a door
    /// cap and the cap in another colour in the same pose), in every such set that draws both and where any differ. A
    /// set may colour more than the surface differently (the save station's caps differ over their metal band too),
    /// and only what differs in all of them is the surface. Sets that draw the frame in another shape (Ceres's own
    /// smaller floor and ceiling caps) are measured apart: measured with the rest, their shape cut every other set's
    /// surface down to its middle. A set that draws the frame and not the other colour (a floor's blue cap in a set
    /// with no grey floor cap, the grey one drawn as nothing) tells nothing of the surface, measured against nothing,
    /// but takes its map from the sets of its shape all the same; with none of its shape measured, it has no map. A
    /// set where both are drawn and nothing differs (Ceres's side caps) has no map.
    /// Every set is measured, those the picture is not written for among them, for the surface to be found by all there is
    /// to tell it by. Only the cells <paramref name="wanted"/> names are drawn, where it names any, as for its picture.
    /// </summary>
    /// <param name="directory">The folder of the kind of room object the frame is of.</param>
    /// <param name="frame">The frame that glows, by its name there.</param>
    /// <param name="otherDirectory">The folder of the kind of room object it is measured against.</param>
    /// <param name="otherFrame">The same object in another colour, by its name there; one of another size throws.</param>
    /// <param name="sets">The sets whose maps are wanted, by the old game's names for them.</param>
    /// <param name="wanted">Which cells to draw, by how far across and down from the object's block; null for all of them.</param>
    /// <param name="turn">How the picture is turned before it is written, as its map is.</param>
    /// <param name="kept">The first of the pixel columns the picture is cut to and how many, before it is turned; null where it is not cut.</param>
    /// <returns>Each map's pixels, row by row, by its set; a set whose picture has no map is not there.</returns>
    /// <exception cref="InvalidDataException">The two frames are not of one size, or something glows in a column the picture is cut without.</exception>
    internal Dictionary<string, RgbaPixel[]> Emissions(
        string directory, string frame, string otherDirectory, string otherFrame, IReadOnlyCollection<string> sets, Func<int, int, bool>? wanted = null,
        PictureTurn turn = PictureTurn.None, (int From, int Columns)? kept = null)
    {
        IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells = Cells(directory, frame), otherCells = Cells(otherDirectory, otherFrame);
        (int firstColumn, int firstRow, int columns, int rows) = Bounds(directory, frame, wanted);
        (int otherColumn, int otherRow, int otherColumns, int otherRows) = Bounds(otherDirectory, otherFrame, wanted);
        if (otherColumns != columns || otherRows != rows)
            throw new InvalidDataException($"The room object frame {frame} and its look in another colour {otherFrame} are not the same size.");
        int length = columns * Block * rows * Block;

        // Each set's picture, whether it draws the other colour at all, and which of its pixels differ from it.
        var drawn = new List<(string GraphicsSet, RgbaPixel[] Lit, bool OtherDrawn, bool[] Differs)>();
        foreach (string graphicsSet in _graphicsSets)
        {
            var lit = new RgbaPixel[length];
            var other = new RgbaPixel[length];
            DrawBlocks(cells, frame, graphicsSet, wanted, firstColumn, firstRow, columns, lit, new RgbaPixel[length]);
            DrawBlocks(otherCells, otherFrame, graphicsSet, wanted, otherColumn, otherRow, columns, other, new RgbaPixel[length]);
            if (!lit.Any(pixel => pixel.A != 0))
                continue;
            bool[] differs = [.. Enumerable.Range(0, length).Select(i => lit[i].A != 0 && !lit[i].Equals(other[i]))];
            drawn.Add((graphicsSet, lit, other.Any(pixel => pixel.A != 0), differs));
        }

        var emissions = new Dictionary<string, RgbaPixel[]>(StringComparer.Ordinal);

        // Each shape's surface: what differs in every set of that shape that draws both colours where anything does.
        foreach (var shaped in drawn.GroupBy(set => string.Concat(set.Lit.Select(pixel => pixel.A != 0 ? '1' : '0'))))
        {
            var measured = shaped.Where(set => set.OtherDrawn && set.Differs.Any(each => each)).ToList();
            if (measured.Count == 0)
                continue;
            bool[] surface = [.. Enumerable.Range(0, length).Select(i => measured.All(set => set.Differs[i]))];
            foreach ((string graphicsSet, RgbaPixel[] lit, _, _) in shaped.Where(set =>
                         sets.Contains(set.GraphicsSet) && (!set.OtherDrawn || set.Differs.Any(each => each))))
            {
                var emission = new RgbaPixel[length];
                for (int i = 0; i < length; i++)
                {
                    if (surface[i])
                        emission[i] = lit[i];
                }

                int across = columns * Block;
                if (kept is { } cut)
                {
                    if (Enumerable.Range(0, length).Any(i => emission[i].A != 0 && (i % across < cut.From || i % across >= cut.From + cut.Columns)))
                        throw new InvalidDataException($"The room object frame {frame} glows where its picture is cut.");
                    emission = [.. emission.Where((_, i) => i % across >= cut.From && i % across < cut.From + cut.Columns)];
                    across = cut.Columns;
                }

                Turned(ref emission, across, rows * Block, turn);
                emissions.Add(graphicsSet, emission);
            }
        }

        return emissions;
    }
}
