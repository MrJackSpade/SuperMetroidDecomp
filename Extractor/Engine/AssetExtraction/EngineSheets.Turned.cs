using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Telling which frames of the sheets are one drawing turned over, which the Godot game keeps once and turns itself.</summary>
internal sealed partial class EngineSheets
{
    /// <summary>
    /// How far <paramref name="other"/> lies from <paramref name="frame"/> turned over about its thing's place, where the
    /// two are one drawing: the same pixels in the same colours, neither more nor fewer. Null where they are not.
    /// </summary>
    /// <param name="family">The family both sheets are of, by the name of its folder.</param>
    /// <param name="frame">The frame turned over, with its sheet.</param>
    /// <param name="other">The frame it is held against, with its sheet.</param>
    /// <param name="across">Whether it is turned over left for right.</param>
    /// <param name="down">Whether it is turned over top for bottom.</param>
    /// <exception cref="InvalidDataException">A sheet has no such frame, or a frame shows nothing.</exception>
    internal (int X, int Y)? TurnedOver(string family, (string Sheet, string Frame) frame, (string Sheet, string Frame) other, bool across, bool down)
    {
        Dictionary<(int X, int Y), RgbaPixel> turned = PixelsAboutPlace(family, frame, across, down), its = PixelsAboutPlace(family, other, false, false);
        int x = its.Keys.Min(pixel => pixel.X) - turned.Keys.Min(pixel => pixel.X), y = its.Keys.Min(pixel => pixel.Y) - turned.Keys.Min(pixel => pixel.Y);
        return turned.Count == its.Count && turned.All(pixel => its.TryGetValue((pixel.Key.X + x, pixel.Key.Y + y), out RgbaPixel colour) && colour == pixel.Value)
            ? (x, y)
            : null;
    }

    /// <summary>
    /// Writes one frame's picture turned over about its thing's place, on the canvas <paramref name="cut"/> gives turned over
    /// with it: as it is, for a turn neither way.
    /// </summary>
    /// <param name="tree">The tree the picture is written into.</param>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="path">The picture's path in the tree.</param>
    /// <param name="cut">The layout whose canvas it is on before it is turned over.</param>
    /// <param name="frame">The frame, with its sheet.</param>
    /// <param name="across">Whether it is turned over left for right.</param>
    /// <param name="down">Whether it is turned over top for bottom.</param>
    /// <returns>Where the picture's left and top edges then lie from the thing's place.</returns>
    /// <exception cref="InvalidDataException">The sheet has no such frame, or the frame shows nothing or lies off the canvas.</exception>
    internal (int Left, int Top) WriteTurnedOver(
        EngineAssetTree tree, string family, string path, EngineSheetPictures cut, (string Sheet, string Frame) frame, bool across, bool down)
    {
        if (!across && !down)
        {
            WriteTogether(tree, family, path, cut, (frame.Sheet, frame.Frame, 0));
            return (cut.OffsetX, cut.OffsetY);
        }

        ConvertedSheetFrameDocument placed = Document(family, frame.Sheet).Frames[frame.Frame];
        if (CanvasRegions(placed.Picture, cut.Width, cut.Height, -placed.Origin.X - cut.OffsetX, -placed.Origin.Y - cut.OffsetY) is not null)
            throw new InvalidDataException($"The frame {frame.Frame} of the sheet {frame.Sheet} is drawn in several regions, which a picture turned over is not written with.");
        RgbaPixel[] pixels = CanvasPixels(family, frame.Sheet, frame.Frame, cut)
            ?? throw new InvalidDataException($"The sheet {frame.Sheet} has no picture for the frame {frame.Frame}.");
        var turned = new RgbaPixel[pixels.Length];
        for (int row = 0; row < cut.Height; row++)
        {
            for (int column = 0; column < cut.Width; column++)
                turned[(down ? cut.Height - 1 - row : row) * cut.Width + (across ? cut.Width - 1 - column : column)] = pixels[row * cut.Width + column];
        }

        tree.WritePicture(path, cut.Width, cut.Height, turned, PictureSource.Made($"the frame {frame.Frame} of the sheet {frame.Sheet}, turned over as the thing that shows it is"));
        return (across ? -cut.OffsetX - cut.Width : cut.OffsetX, down ? -cut.OffsetY - cut.Height : cut.OffsetY);
    }

    /// <summary>The pixels a frame shows, each by its column and row from its thing's place, turned over about that place as asked.</summary>
    /// <param name="family">The family of sheets, by the name of its folder.</param>
    /// <param name="frame">The frame, with its sheet.</param>
    /// <param name="across">Whether they are turned over left for right.</param>
    /// <param name="down">Whether they are turned over top for bottom.</param>
    /// <exception cref="InvalidDataException">The sheet has no such frame, or the frame shows nothing.</exception>
    private Dictionary<(int X, int Y), RgbaPixel> PixelsAboutPlace(string family, (string Sheet, string Frame) frame, bool across, bool down)
    {
        (RgbaPixel[] pixels, int width, int height) = PictureOf(family, frame.Sheet, frame.Frame);
        (int originX, int originY, _, _) = FramePlace(family, frame.Sheet, frame.Frame);
        var shown = new Dictionary<(int X, int Y), RgbaPixel>();
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                RgbaPixel pixel = pixels[row * width + column];
                if (pixel.A == 0)
                    continue;
                // The place lies between the pixels, at the corner of the one right of and below it.
                (int x, int y) = (column - originX, row - originY);
                shown[(across ? -1 - x : x, down ? -1 - y : y)] = pixel;
            }
        }

        return shown.Count > 0 ? shown : throw new InvalidDataException($"The frame {frame.Frame} of the sheet {frame.Sheet} shows nothing.");
    }
}
