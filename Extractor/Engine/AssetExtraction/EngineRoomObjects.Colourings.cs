using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The pictures of the things whose sets of graphics are grouped by the colouring they show (#5515), each written once for its colouring.</summary>
internal sealed partial class EngineRoomObjects
{
    /// <summary>What one set of graphics draws of a thing.</summary>
    /// <param name="Whole">Its pixels, row by row.</param>
    /// <param name="Front">The part of them in front of what stands in the room, clear elsewhere; all clear for none.</param>
    /// <param name="Width">Its width in pixels.</param>
    /// <param name="Height">Its height in pixels.</param>
    /// <param name="Source">Where it comes from, for the pictures' tags.</param>
    internal readonly partial record struct SetsDrawing(RgbaPixel[] Whole, RgbaPixel[] Front, int Width, int Height, PictureSource Source);

    /// <summary>Where what is laid from a room's blocks comes from, for the pictures' tags.</summary>
    private static readonly PictureSource LaidFromBlocks = PictureSource.Made("a room object laid from its blocks");

    /// <summary>Each picture written once for several sets, by its path, with the first of them, what that one draws, and every set held to it so far.</summary>
    private readonly Dictionary<string, (string First, SetsDrawing Drawing, HashSet<string> Held)> _heldToColouring = new(StringComparer.Ordinal);

    /// <summary>
    /// Writes a picture once for each colouring of a thing that the sets <paramref name="placed"/> gives show it in, under
    /// <paramref name="folder"/>, and returns the one path that names them all. A thing every set draws alike has one picture,
    /// in the folder itself.
    /// </summary>
    /// <param name="folder">The folder of the asset tree its pictures go under.</param>
    /// <param name="name">The picture's name.</param>
    /// <param name="placed">The sets of the rooms that place the thing.</param>
    /// <param name="colourings">The thing's colourings, or null for a thing every set draws alike.</param>
    /// <param name="drawnBy">What a set draws of it, asked by the old game's name for the set.</param>
    /// <exception cref="InvalidDataException">Two sets said to show one colouring draw the picture differently.</exception>
    internal string InColourings(string folder, string name, PlacedSets placed, ThingColourings? colourings, Func<string, SetsDrawing> drawnBy)
    {
        name = EngineSheets.FileName(name);
        foreach (string graphicsSet in _graphicsSets)
        {
            if (!placed.Rooms.ContainsKey(graphicsSet))
                continue;
            string path = colourings is null ? $"{folder}/{name}.png" : $"{folder}/{colourings.In(GraphicsName(graphicsSet))}/{name}.png";
            if (!_heldToColouring.TryGetValue(path, out (string First, SetsDrawing Drawing, HashSet<string> Held) written))
            {
                SetsDrawing drawing = drawnBy(graphicsSet);
                _heldToColouring[path] = (graphicsSet, drawing, new(StringComparer.Ordinal) { graphicsSet });
                _tree.WritePicture(path, drawing.Width, drawing.Height, drawing.Whole, drawing.Source);
                if (drawing.Front.Any(pixel => pixel.A != 0))
                    _tree.WriteMap(EngineAssetTree.FrontPath(path), drawing.Width, drawing.Height, drawing.Front, PictureSource.Made("the front part of a room object, laid from its blocks' front parts"));
            }
            else if (written.Held.Add(graphicsSet))
            {
                SetsDrawing drawing = drawnBy(graphicsSet);
                if ((drawing.Width, drawing.Height) != (written.Drawing.Width, written.Drawing.Height)
                    || !SamePixels(drawing.Whole, written.Drawing.Whole) || !SamePixels(drawing.Front, written.Drawing.Front))
                    throw new InvalidDataException($"The graphics {graphicsSet} do not draw {name} as {written.First} do, and both are given the picture {path}.");
            }
        }

        return colourings is null ? $"{folder}/{name}.png" : $"{folder}/{EngineAssetWriter.ColouringOf(colourings.Thing)}/{name}.png";

        static bool SamePixels(RgbaPixel[] pixels, RgbaPixel[] others) =>
            pixels.Zip(others).All(pair => pair.First == pair.Second || (pair.First.A == 0 && pair.Second.A == 0));
    }

    /// <summary>What a set of graphics draws of a frame of the old game's room objects.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep the frame.</param>
    /// <param name="frame">The frame's name there.</param>
    /// <param name="wanted">Which of its cells to draw, by how far across and down from the object's block; all of them when not given.</param>
    internal SetsDrawing FrameDrawing(string graphicsSet, string directory, string frame, Func<int, int, bool>? wanted = null)
    {
        (RgbaPixel[] whole, RgbaPixel[] front, int width, int height) = Drawn(graphicsSet, directory, frame, wanted);
        return new SetsDrawing(whole, front, width, height, LaidFromBlocks);
    }

    /// <summary>What a set of graphics draws of blocks laid out for a thing. A cell that is not given, or shows nothing, is clear.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="cells">What each block shows, by how far across and down it lies from the thing's block.</param>
    /// <param name="area">The blocks the picture covers, counted from the thing's block; every cell lies in it.</param>
    /// <exception cref="InvalidDataException">A cell lies outside the area.</exception>
    internal SetsDrawing BlocksDrawing(
        string graphicsSet, IReadOnlyDictionary<Offset16<RoomBlocks>, RoomBlockAppearance> cells, (int Left, int Top, int Columns, int Rows) area)
    {
        foreach (Offset16<RoomBlocks> cell in cells.Keys)
        {
            if (cell.X < area.Left || cell.Y < area.Top || cell.X >= area.Left + area.Columns || cell.Y >= area.Top + area.Rows)
                throw new InvalidDataException($"The block {cell.X} across and {cell.Y} down does not lie inside the thing's picture.");
        }

        var whole = new RgbaPixel[area.Columns * Block * area.Rows * Block];
        var front = new RgbaPixel[whole.Length];
        DrawBlocks(cells, "", graphicsSet, null, area.Left, area.Top, area.Columns, whole, front);
        return new SetsDrawing(whole, front, area.Columns * Block, area.Rows * Block, LaidFromBlocks);
    }

    /// <summary>
    /// What a set of graphics draws of one of its named pictures, a block in size, all of it as one picture with no part
    /// apart in front. Not every set has every such picture: Ceres's sets have no item's own (#4923).
    /// </summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="picture">The picture's name on the sets' sheets.</param>
    /// <param name="placed">The sets of the rooms that place what it is of, for the error.</param>
    /// <exception cref="InvalidDataException">A room that places what it is of is drawn with a set that has no such picture.</exception>
    internal SetsDrawing NamedDrawing(string graphicsSet, string picture, PlacedSets placed) =>
        new(DrawPixels(_sheets, graphicsSet, picture, mirroredAcross: false, mirroredDown: false)
                ?? throw new InvalidDataException($"The room {placed.Rooms[graphicsSet].Name} has {placed.Thing} and is drawn with {graphicsSet}, which has no picture {picture}."),
            new RgbaPixel[Block * Block], Block, Block, PictureSource.Cut(AssetFamilyNames.RoomBlockSheetDirectoryName, graphicsSet, picture));
}
