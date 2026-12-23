using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What cutting Samus's sheets needs beyond what an enemy's does: frames picked by name and written under names given for them.</summary>
internal sealed partial class EngineSheets
{
    /// <summary>The names of the frames one sheet holds.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    internal IReadOnlyCollection<string> FramesOf(string family, string sheet) => Document(family, sheet).Frames.Keys;

    /// <summary>Whether a sheet lists <paramref name="frame"/> as one that shows nothing.</summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it; one it does not have throws.</param>
    /// <param name="frame">The name looked for in the sheet's list of blanks, apart from its frames.</param>
    internal bool ShowsNothing(string family, string sheet, string frame) =>
        Document(family, sheet).Blank?.Contains(frame) == true;

    /// <summary>The point of a frame that is the place of the thing it shows, from the frame's top-left corner, and the frame's size.</summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame.</exception>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <param name="frame">The frame's name on it.</param>
    internal (int OriginX, int OriginY, int Width, int Height) FramePlace(string family, string sheet, string frame) =>
        Document(family, sheet).Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed)
            ? (placed.Origin.X, placed.Origin.Y, placed.Size.X, placed.Size.Y)
            : throw new InvalidDataException($"The sheet {sheet} has no frame {frame}.");

    /// <summary>
    /// Cuts named frames of one sheet onto one canvas of their own, as one of the sheet's shades shows them or, with no
    /// shade named, as they are; each is written under the file name <paramref name="fileName"/> gives for it. With
    /// <paramref name="regionMaps"/>, a picture some of whose pixels the sheet tells apart by region has its map of
    /// regions written beside it, for a thing whose colours are changed where it is drawn.
    /// </summary>
    /// <param name="tree">The tree the pictures are written into.</param>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="folder">The folder the pictures are written under.</param>
    /// <param name="sheet">The sheet's name in its family.</param>
    /// <param name="frames">The frames' names; the canvas is as big as these need, and those of <paramref name="roomFor"/>.</param>
    /// <param name="shade">The shade's name, or null for the sheet's own colours.</param>
    /// <param name="fileName">Gives, for a frame's name, the file's, without its folder or its ending.</param>
    /// <param name="regionMaps">Whether maps of regions are written.</param>
    /// <param name="roomFor">The names of frames of the sheet that are not cut but that the canvas has room for; null for none.</param>
    /// <param name="moved">Gives, for a frame's name, how far right and below of where the frame has it its picture is laid; null for not at all.</param>
    /// <exception cref="InvalidDataException">The sheet has no such frame or shade.</exception>
    internal EngineSheetPictures CutNamed(
        EngineAssetTree tree, string family, string folder, string sheet, IEnumerable<string> frames, string? shade, Func<string, string> fileName,
        bool regionMaps = false, IEnumerable<string>? roomFor = null, Func<string, (int X, int Y)>? moved = null)
    {
        _ = Document(family, sheet);
        return CutFrames(tree, family, folder, [.. frames.Select(frame => (frame, sheet))], shade is null ? null : [shade], fileName, regionMaps,
            roomFor: roomFor is null ? null : [.. roomFor.Select(frame => (frame, sheet))], moved: moved);
    }

    /// <summary>
    /// The pixels of one frame of a sheet as they lie on the canvas its frames were cut onto (<paramref name="cut"/>),
    /// row by row, as the frame's picture was written; null for a frame that shows nothing.
    /// </summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <param name="frame">The frame's name on it.</param>
    /// <param name="cut">The pictures cut, of which the canvas's size and offset are read.</param>
    /// <exception cref="InvalidDataException">The sheet has no such frame, or the frame lies off the canvas.</exception>
    internal RgbaPixel[]? CanvasPixels(string family, string sheet, string frame, EngineSheetPictures cut)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed))
            throw new InvalidDataException($"The sheet {sheet} has no frame {frame}.");
        if (!placed.Picture.ShowsAnything)
            return null;
        int across = -placed.Origin.X - cut.OffsetX, down = -placed.Origin.Y - cut.OffsetY;
        if (across < 0 || down < 0 || across + placed.Size.X > cut.Width || down + placed.Size.Y > cut.Height)
            throw new InvalidDataException($"The frame {frame} of the sheet {sheet} lies off the canvas its sheet was cut onto.");
        var canvas = new RgbaPixel[cut.Width * cut.Height];
        LayOn<RgbaPixel>(placed.Picture.Pixels(), placed.Size, canvas, cut.Width, across, down);
        return canvas;
    }

    /// <summary>
    /// Writes one picture of frames laid together on the canvas <paramref name="cut"/> gives, each lowered by the rows
    /// given for it and the canvas made taller by as many as the lowest needs, with its map of regions where any of
    /// what it shows lies in more than the first: a thing the old game drew in pieces, as the one picture it is.
    /// </summary>
    /// <param name="tree">The tree the picture is written into.</param>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="path">The picture's path in the tree.</param>
    /// <param name="cut">The layout whose offset and width it has, and whose height with nothing lowered.</param>
    /// <param name="frames">The frames, each with its sheet and how many rows it is lowered; a later one lies over an earlier.</param>
    /// <exception cref="InvalidDataException">A sheet has no such frame, or a frame shows nothing or lies off the canvas.</exception>
    internal void WriteTogether(
        EngineAssetTree tree, string family, string path, EngineSheetPictures cut, params (string Sheet, string Frame, int Lowered)[] frames)
    {
        int width = cut.Width, height = cut.Height + frames.Max(frame => frame.Lowered);
        var canvas = new RgbaPixel[width * height];
        var regions = new int[width * height];
        foreach ((string sheet, string frame, int lowered) in frames)
        {
            RgbaPixel[] pixels = CanvasPixels(family, sheet, frame, cut)
                ?? throw new InvalidDataException($"The sheet {sheet} has no picture for the frame {frame}.");
            ConvertedSheetFrameDocument placed = Document(family, sheet).Frames[frame];
            int[]? drawnIn = CanvasRegions(placed.Picture, width, cut.Height, -placed.Origin.X - cut.OffsetX, -placed.Origin.Y - cut.OffsetY);
            for (int pixel = 0; pixel < pixels.Length; pixel++)
            {
                if (pixels[pixel].A == 0)
                    continue;
                canvas[lowered * width + pixel] = pixels[pixel];
                regions[lowered * width + pixel] = drawnIn?[pixel] ?? 0;
            }
        }

        PictureSource source = frames.Length == 1
            ? PictureSource.Cut(family, frames[0].Sheet, frames[0].Frame)
            : PictureSource.Made($"the frames {string.Join(" and ", frames.Select(frame => $"{frame.Frame} of the sheet {frame.Sheet}"))}, laid together");
        tree.WritePicture(path, width, height, canvas, source);
        tree.WriteRegionMap(path, width, height, regions, source);
    }

    /// <summary>Whether a sheet has a shade of the name given.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <param name="shade">The name of a single shade.</param>
    internal bool HasShade(string family, string sheet, string shade) =>
        Document(family, sheet).Shades is { } shades && shades.ContainsKey(shade);

    /// <summary>
    /// Whether a colour, in a region of one sheet and in a region of another, is shown alike by every shade: the two sheets have
    /// the same shades, and each shows the colour as the same colour in both regions, or says nothing of it in either.
    /// </summary>
    /// <exception cref="InvalidDataException">The family lacks one of the sheets.</exception>
    /// <param name="family">The family of both sheets, by the name of its folder.</param>
    /// <param name="colour">The colour as the pictures have it, red, green and blue in one number.</param>
    /// <param name="one">The one sheet's name, and the region the colour is in there.</param>
    /// <param name="other">The other sheet's name, and the region the colour is in there.</param>
    internal bool IsShadedAlike(string family, int colour, (string Sheet, int Region) one, (string Sheet, int Region) other)
    {
        ConvertedSheetDocument document = Document(family, one.Sheet), its = Document(family, other.Sheet);
        HashSet<string> shades = [.. document.Shades?.Keys ?? Enumerable.Empty<string>()];
        RgbaPixel? Shown(ConvertedSheetDocument from, (string Sheet, int Region) at, string shade) =>
            ShadeOf(at.Sheet, from, shade).TryGetValue((colour, at.Region), out RgbaPixel shown) ? shown : null;
        return shades.SetEquals(its.Shades?.Keys ?? Enumerable.Empty<string>())
            && shades.All(shade => Shown(document, one, shade) == Shown(its, other, shade));
    }

    /// <summary>Whether some pixel a frame shows is in a region but the first, so that its picture has a map of regions beside it.</summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame.</exception>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <param name="frame">The frame's name on it.</param>
    internal bool HasRegions(string family, string sheet, string frame) =>
        Document(family, sheet).Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed)
            ? placed.Picture.Regions() is { } regions && regions.AsSpan().ContainsAnyExcept(0)
            : throw new InvalidDataException($"The sheet {sheet} has no frame {frame}.");

    /// <summary>One sheet's document.</summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="sheet">The sheet's name in it.</param>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    private ConvertedSheetDocument Document(string family, string sheet) =>
        _composed.TryGetValue((family, sheet), out ConvertedSheetDocument? found)
            ? found
            : throw new InvalidDataException($"The installation has no sheet {sheet} in {family}.");
}
