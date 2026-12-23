using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pieces of Samus's suit that fly off as she dies (#5530). The cartridge draws her body and every piece about it anew
/// in each picture of the breaking up. A piece it draws alike, pixel for pixel, in more than one place is one sprite here,
/// which the steps move; her body, which changes from picture to picture, keeps a picture for each without them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Something a picture draws apart from all else in it: pixels that touch one another, by a side or a corner, and nothing else.</summary>
    /// <param name="Pixels">Its own pixels row by row, clear where something else of the picture lies in its rectangle.</param>
    /// <param name="Width">How many pixels it is across.</param>
    /// <param name="Height">How many rows it has.</param>
    /// <param name="X">The picture's column its left edge lies at.</param>
    /// <param name="Y">The picture's row its top edge lies at.</param>
    private readonly record struct DrawnApart(RgbaPixel[] Pixels, int Width, int Height, int X, int Y);

    /// <summary>What a picture draws apart, each part of it once, in the order their topmost rows come, from the left in one row.</summary>
    /// <param name="pixels">The picture's pixels row by row, which are not changed.</param>
    /// <param name="width">How many pixels a row has.</param>
    /// <param name="height">How many rows there are.</param>
    private static List<DrawnApart> AllDrawnApart(RgbaPixel[] pixels, int width, int height)
    {
        var parts = new List<DrawnApart>();
        var taken = new bool[pixels.Length];
        for (int start = 0; start < pixels.Length; start++)
        {
            if (taken[start] || pixels[start].A == 0)
                continue;
            var touching = new List<int> { start };
            taken[start] = true;
            for (int next = 0; next < touching.Count; next++)
            {
                int x = touching[next] % width, y = touching[next] / width;
                for (int besideY = Math.Max(y - 1, 0); besideY <= Math.Min(y + 1, height - 1); besideY++)
                {
                    for (int besideX = Math.Max(x - 1, 0); besideX <= Math.Min(x + 1, width - 1); besideX++)
                    {
                        int beside = besideY * width + besideX;
                        if (taken[beside] || pixels[beside].A == 0)
                            continue;
                        taken[beside] = true;
                        touching.Add(beside);
                    }
                }
            }

            int left = touching.Min(at => at % width), top = touching.Min(at => at / width);
            int across = touching.Max(at => at % width) + 1 - left, down = touching.Max(at => at / width) + 1 - top;
            var own = new RgbaPixel[across * down];
            foreach (int at in touching)
                own[(at / width - top) * across + at % width - left] = pixels[at];
            parts.Add(new DrawnApart(own, across, down, left, top));
        }

        return parts;
    }

    /// <summary>
    /// Writes the pictures of her suit breaking up, and says what a step of the timeline shows for each frame: its picture,
    /// or, where some of what it draws is drawn elsewhere too, her body and those pieces, each where the frame draws it. A
    /// piece drawn in one place alone stays in her body's picture, so nothing a frame draws is left out, and as no two
    /// parts of a frame touch, none lies over another.
    /// </summary>
    /// <remarks>
    /// Several pieces of one frame may be drawn alike. They are then one sprite shown as many times, so which of them flies on
    /// to which place in the next frame is not said, and no pixel tells. The pieces lie over her body in the order the frames
    /// first draw each sprite, and those of one sprite in the order of their rows.
    /// </remarks>
    /// <param name="sheet">The sheet of her death.</param>
    /// <param name="frames">The breaking up's frames, in the order they are shown, each with the name its picture has where it stays whole, without a folder or an ending.</param>
    /// <returns>Where the canvas every frame lies on lies from her place, and what is shown for each frame, a picture or pieces, by the frame.</returns>
    /// <exception cref="InvalidDataException">A frame shows nothing, or one drawn in pieces has colours told apart by region.</exception>
    private (EngineSheetPictures Canvas, Dictionary<string, (string? Picture, List<TimelinePieceData>? Pieces)> Shown) WriteSuitBreaking(
        string sheet, IReadOnlyList<(string Frame, string Name)> frames)
    {
        string[] every = [.. frames.Select(frame => frame.Frame)];
        EngineSheetPictures canvas = _sheets.CutNamed(_tree, SpriteFamily, SamusDeathPlace, sheet, [], shade: null, EngineSheets.FileName, roomFor: every);

        // Each sprite as it is first drawn, with how many places it is drawn in, and every place of every frame.
        var sprites = new List<(DrawnApart Drawn, int Places)>();
        var drawn = new Dictionary<string, List<(DrawnApart Part, int Sprite, PictureTurn Turn)>>(StringComparer.Ordinal);
        foreach (string frame in every)
        {
            RgbaPixel[] pixels = _sheets.CanvasPixels(SpriteFamily, sheet, frame, canvas)
                ?? throw new InvalidDataException($"The frame {frame} of Samus's death shows nothing.");
            var parts = new List<(DrawnApart Part, int Sprite, PictureTurn Turn)>();
            foreach (DrawnApart part in AllDrawnApart(pixels, canvas.Width, canvas.Height))
            {
                (int Sprite, PictureTurn Turn)? known = null;
                for (int sprite = 0; sprite < sprites.Count && known is null; sprite++)
                {
                    if (TurnBetween(sprites[sprite].Drawn, part) is { } turn)
                        known = (sprite, turn);
                }

                if (known is null)
                    sprites.Add((part, 0));
                (int shown, PictureTurn turned) = known ?? (sprites.Count - 1, PictureTurn.None);
                sprites[shown] = sprites[shown] with { Places = sprites[shown].Places + 1 };
                parts.Add((part, shown, turned));
            }

            drawn.Add(frame, parts);
        }

        // The sprites the steps move, numbered in the order they are first drawn.
        var paths = new Dictionary<int, string>();
        for (int sprite = 0; sprite < sprites.Count; sprite++)
        {
            (DrawnApart piece, int places) = sprites[sprite];
            if (places == 1)
                continue;
            string path = $"{SamusDeathPlace}/piece_{paths.Count}.png";
            _tree.WritePicture(path, piece.Width, piece.Height, piece.Pixels,
                PictureSource.Made($"a piece of Samus's suit that flies off as she dies, cut out of the frames of the sheet {sheet}"));
            paths.Add(sprite, path);
        }

        (string Frame, string Name)[] whole = [.. frames.Where(frame => !drawn[frame.Frame].Exists(part => paths.ContainsKey(part.Sprite)))];
        EngineSheetPictures uncut = _sheets.CutNamed(
            _tree, SpriteFamily, SamusDeathPlace, sheet, whole.Select(frame => frame.Frame), shade: null,
            frame => whole.Single(named => named.Frame == frame).Name, regionMaps: true, roomFor: every);
        var steps = new Dictionary<string, (string? Picture, List<TimelinePieceData>? Pieces)>(StringComparer.Ordinal);
        foreach ((string frame, _) in whole)
            steps.Add(frame, (uncut.Of(frame), null));

        foreach ((string frame, string name) in frames.Except(whole))
        {
            if (_sheets.HasRegions(SpriteFamily, sheet, frame))
                throw new InvalidDataException($"The frame {frame} of Samus's death has colours told apart by region, which the pieces cut out of it would lose.");
            RgbaPixel[] body = _sheets.CanvasPixels(SpriteFamily, sheet, frame, canvas)!;
            var pieces = new List<TimelinePieceData>();
            foreach ((DrawnApart part, int sprite, PictureTurn turn) in drawn[frame].Where(part => paths.ContainsKey(part.Sprite)).OrderBy(part => part.Sprite))
            {
                for (int at = 0; at < part.Pixels.Length; at++)
                {
                    if (part.Pixels[at].A != 0)
                        body[(part.Y + at / part.Width) * canvas.Width + part.X + at % part.Width] = default;
                }

                pieces.Add(new TimelinePieceData { Picture = paths[sprite], X = part.X, Y = part.Y, Turn = turn == PictureTurn.None ? null : (int)turn });
            }

            // Her body keeps the whole canvas, so that what the step shows is as large, and lies and is lit, as the frame.
            string path = $"{SamusDeathPlace}/body_{name}.png";
            _tree.WritePicture(path, canvas.Width, canvas.Height, body,
                PictureSource.Made($"the frame {frame} of the sheet {sheet}, without the pieces of her suit that are sprites of their own"));
            steps.Add(frame, (null, [new TimelinePieceData { Picture = path }, .. pieces]));
        }

        return (canvas, steps);
    }

    /// <summary>The turn that makes <paramref name="sprite"/> what <paramref name="part"/> draws, the first of those that do; null where none does.</summary>
    /// <param name="sprite">The sprite, as it is first drawn.</param>
    /// <param name="part">Another part of a picture; where either lies is not compared.</param>
    private static PictureTurn? TurnBetween(DrawnApart sprite, DrawnApart part)
    {
        if (sprite.Pixels.Length != part.Pixels.Length)
            return null;
        var turned = new RgbaPixel[sprite.Pixels.Length];
        foreach (PictureTurn turn in PictureTurns.All)
        {
            if (PictureTurns.Turn<RgbaPixel>(sprite.Pixels, sprite.Width, sprite.Height, turn, turned) == (part.Width, part.Height)
                && turned.AsSpan().SequenceEqual(part.Pixels))
                return turn;
        }

        return null;
    }
}
