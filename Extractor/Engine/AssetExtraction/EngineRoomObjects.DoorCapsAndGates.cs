using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures several sets of graphics draw alike, a door's cap, a gate's housing and a gate's switch, each written once
/// for every colouring of it in place of once for every set (#5514).
/// </summary>
internal sealed partial class EngineRoomObjects
{
    /// <summary>What a set of graphics draws of a picture, with what lies beside it.</summary>
    /// <param name="Whole">Its pixels, row by row.</param>
    /// <param name="Front">The part of them in front of what stands in the room, clear elsewhere; all clear for none.</param>
    /// <param name="Width">Its width in pixels.</param>
    /// <param name="Height">Its height in pixels.</param>
    internal sealed partial record SetDrawing(RgbaPixel[] Whole, RgbaPixel[] Front, int Width, int Height)
    {
        /// <summary>What of it gives off light, clear elsewhere; null where it has no emission map.</summary>
        internal RgbaPixel[]? Emission { get; init; }

        /// <summary>Whether <paramref name="other"/> shows the same, pixel for pixel, the part in front and what gives off light too.</summary>
        /// <param name="other">Another set's drawing.</param>
        internal bool ShowsAs(SetDrawing other) =>
            (Width, Height) == (other.Width, other.Height) && Alike(Whole, other.Whole) && Alike(Front, other.Front)
            && (Emission is null ? other.Emission is null : other.Emission is not null && Alike(Emission, other.Emission));

        /// <summary>Whether two pictures of one size show the same; what a clear pixel holds does not count.</summary>
        /// <param name="one">The one, row by row.</param>
        /// <param name="other">The other.</param>
        private static bool Alike(RgbaPixel[] one, RgbaPixel[] other) =>
            one.Zip(other).All(pair => pair.First == pair.Second || (pair.First.A == 0 && pair.Second.A == 0));
    }

    /// <summary>What a set of graphics draws of a frame, turned.</summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep the frame.</param>
    /// <param name="frame">The frame's name there.</param>
    /// <param name="turn">How the whole of it is turned.</param>
    internal SetDrawing DrawnTurned(string graphicsSet, string directory, string frame, PictureTurn turn)
    {
        (RgbaPixel[] whole, RgbaPixel[] front, int across, int down) = Drawn(graphicsSet, directory, frame);
        (int width, int height) = Turned(ref whole, across, down, turn);
        Turned(ref front, across, down, turn);
        return new SetDrawing(whole, front, width, height);
    }

    /// <summary>
    /// What a set of graphics draws of a picture put together from columns of several frames side by side, for a thing the old
    /// game draws a part of with another's. The part of each drawn in front goes with it.
    /// </summary>
    /// <param name="graphicsSet">The set, by the old game's name for it.</param>
    /// <param name="directory">Where the assets keep the frames.</param>
    /// <param name="pieces">
    /// The pieces, from the left: a frame, which of its cells to draw, by how far across and down from the object's block, and
    /// the first of the pixel columns taken of what they draw and how many. All draw as tall.
    /// </param>
    /// <param name="margin">How many clear pixels are left below them all and to their right.</param>
    /// <exception cref="InvalidDataException">The pieces are not as tall as each other, or one has no such columns.</exception>
    internal SetDrawing DrawnPieced(
        string graphicsSet, string directory, IReadOnlyList<(string Frame, Func<int, int, bool> Wanted, int From, int Columns)> pieces, int margin)
    {
        var drawn = pieces.Select(piece => Drawn(graphicsSet, directory, piece.Frame, piece.Wanted)).ToArray();
        int width = pieces.Sum(piece => piece.Columns) + margin, tall = drawn[0].Height, height = tall + margin, left = 0;
        var canvas = new RgbaPixel[width * height];
        var front = new RgbaPixel[canvas.Length];
        foreach (((string frame, _, int from, int columns), (RgbaPixel[] whole, RgbaPixel[] inFront, int across, int down)) in pieces.Zip(drawn))
        {
            if (down != tall || from < 0 || from + columns > across)
                throw new InvalidDataException($"The room object frame {frame} has no such piece as is taken of it.");
            for (int y = 0; y < tall; y++)
            {
                whole.AsSpan(y * across + from, columns).CopyTo(canvas.AsSpan(y * width + left));
                inFront.AsSpan(y * across + from, columns).CopyTo(front.AsSpan(y * width + left));
            }

            left += columns;
        }

        return new SetDrawing(canvas, front, width, height);
    }

    /// <summary>
    /// Writes a picture once for each colouring the sets of graphics show it in, with its front part and its emission map
    /// beside it, under <paramref name="folder"/> in a folder named for the colouring, and returns the one path that names
    /// them all.
    /// </summary>
    /// <param name="folder">The folder of the asset tree its pictures go under.</param>
    /// <param name="name">The picture's name.</param>
    /// <param name="thing">The thing whose colouring each set says (<see cref="EngineAssetWriter.SayColouring"/>).</param>
    /// <param name="drawings">What each set draws of it and the colouring that is, by the old game's names for the sets.</param>
    /// <exception cref="InvalidDataException">Two sets said to show one colouring draw it differently.</exception>
    internal string WriteInColourings(string folder, string name, string thing, IReadOnlyDictionary<string, (string Colouring, SetDrawing Drawing)> drawings)
    {
        name = EngineSheets.FileName(name);
        var written = new Dictionary<string, (string GraphicsSet, SetDrawing Drawing)>(StringComparer.Ordinal);
        foreach (string graphicsSet in _graphicsSets)
        {
            if (!drawings.TryGetValue(graphicsSet, out (string Colouring, SetDrawing Drawing) shown))
                continue;
            if (written.TryGetValue(shown.Colouring, out (string GraphicsSet, SetDrawing Drawing) before))
            {
                if (!shown.Drawing.ShowsAs(before.Drawing))
                    throw new InvalidDataException($"The sets {before.GraphicsSet} and {graphicsSet} are both said to show {thing} in the colouring {shown.Colouring}, and draw its {name} differently.");
                continue;
            }

            written.Add(shown.Colouring, (graphicsSet, shown.Drawing));
            string path = $"{folder}/{shown.Colouring}/{name}.png";
            WriteDrawn(path, shown.Drawing.Width, shown.Drawing.Height, shown.Drawing.Whole, shown.Drawing.Front);
            if (shown.Drawing.Emission is { } emission)
                _tree.WriteMap(EngineAssetTree.EmissionPath(path), shown.Drawing.Width, shown.Drawing.Height, emission, PictureSource.Made("what of a room object gives off light, from its picture"));
        }

        return $"{folder}/{EngineAssetWriter.ColouringOf(thing)}/{name}.png";
    }
}
