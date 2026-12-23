using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Gunship;
using Dots = System.Collections.Generic.Dictionary<(int X, int Y), (SuperMetroid.Core.Assets.RgbaPixel Colour, int Region)>;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The gunship's hatch, which the old game draws as a picture for each place its parts come to (#5500). Shut and as it rises
/// before it parts it is one drawing at four heights: one picture here, which the timelines' steps raise. Parting, it is
/// two halves that move out over a middle that rises between them: the left half, which is the right one mirrored, and the
/// middle are sprites, and each step shows them together where it has them. The half is drawn three ways as it moves out,
/// and each of those is a sprite.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The hatch's frames as it parts: the frame whose drawing of the half each shows, how many pixels further out than
    /// there, and how many rows lower than when it stands open its middle lies; null where the middle does not show yet.
    /// </summary>
    private static readonly (EnemyFrameId Frame, EnemyFrameId Half, int Out, int? MiddleLowered)[] HatchParting =
    [
        (EnemyFrameId.GunshipEntrancePadSplitting, EnemyFrameId.GunshipEntrancePadSplitting, 0, null),
        (EnemyFrameId.GunshipEntrancePadParting, EnemyFrameId.GunshipEntrancePadSplitting, 2, 2),
        (EnemyFrameId.GunshipEntrancePadSeparating, EnemyFrameId.GunshipEntrancePadSeparating, 0, 1),
        (EnemyFrameId.GunshipEntrancePadSpreading, EnemyFrameId.GunshipEntrancePadSeparating, 2, 0),
        (EnemyFrameId.GunshipEntrancePadWidening, EnemyFrameId.GunshipEntrancePadSeparating, 4, 0),
        (EnemyFrameId.GunshipEntrancePadNearlyOpen, EnemyFrameId.GunshipEntrancePadNearlyOpen, 0, 0),
        (EnemyFrameId.GunshipEntrancePadOpen, EnemyFrameId.GunshipEntrancePadNearlyOpen, 2, 0),
    ];

    /// <summary>How many columns wide a half of the hatch is, and how many rows deep each of them.</summary>
    private const int HatchHalfColumns = 16, HatchHalfRows = 8;

    /// <summary>One of the hatch's sprites.</summary>
    /// <param name="Path">Its path in the tree.</param>
    /// <param name="Shows">What it draws, each pixel by its column and row from the ship's place in the frame it is cut from.</param>
    /// <param name="Left">Where its picture's left edge lies from that place.</param>
    /// <param name="Top">Where its picture's top edge lies from it.</param>
    /// <param name="Width">Its picture's width.</param>
    /// <param name="Height">Its picture's height.</param>
    private sealed partial record HatchSprite(string Path, Dots Shows, int Left, int Top, int Width, int Height);

    /// <summary>Writes the hatch's pictures, and gives what writes each of its timelines.</summary>
    /// <param name="folder">The gunship's folder.</param>
    /// <param name="pictures">How the ship's pictures are placed.</param>
    /// <param name="shipSheets">The sheets its frames are on.</param>
    /// <returns>Writes the timeline of the segment given under the name given, and gives its file.</returns>
    /// <exception cref="InvalidDataException">A frame of the hatch is not its sprites, pixel for pixel and region for region.</exception>
    private Func<string, GunshipSegment, string> WriteGunshipHatch(string folder, EngineSheetPictures pictures, string[] shipSheets)
    {
        const string family = AssetFamilyNames.EnemySheetDirectoryName;
        Dots DotsOf(EnemyFrameId frame)
        {
            string name = EnemySheetDefinitions.FrameName(frame);
            return FrameDots(family, shipSheets.First(sheet => _sheets.HasFrame(family, sheet, name)), name);
        }

        const EnemyFrameId shut = EnemyFrameId.GunshipEntrancePadShut;
        string shutName = EnemySheetDefinitions.FrameName(shut), shutPicture = PictureOf(pictures, shut);
        _sheets.WriteTogether(_tree, family, shutPicture, pictures, (shipSheets.First(sheet => _sheets.HasFrame(family, sheet, shutName)), shutName, 0));

        // How many rows higher each frame shows it that is the shut one raised, by the frame's picture.
        Dots shutDots = DotsOf(shut);
        var raised = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (EnemyFrameId frame in new[] { shut, EnemyFrameId.GunshipEntrancePadLifting, EnemyFrameId.GunshipEntrancePadRising, EnemyFrameId.GunshipEntrancePadRaised })
        {
            Dots dots = DotsOf(frame);
            int rows = shutDots.Keys.Min(dot => dot.Y) - dots.Keys.Min(dot => dot.Y);
            RequireShows(frame, dots, shutDots.ToDictionary(dot => (dot.Key.X, dot.Key.Y - rows), dot => dot.Value));
            raised[PictureOf(pictures, frame)] = rows;
        }

        Dictionary<string, List<TimelinePieceData>> parting = WriteHatchParting(folder, pictures, DotsOf);
        return (name, segment) =>
        {
            string file = $"{folder}/{name}.json";
            TimelineData timeline = EngineTimelines.Of(
                GunshipAnimations.Segments, GunshipAnimations.StartingWith(segment), frame => PictureOf(pictures, frame), static (NoAnimationCue _) => null);
            foreach (TimelineStepData step in timeline.Steps)
            {
                string shown = step.Picture ?? "";
                if (parting.TryGetValue(shown, out List<TimelinePieceData>? pieces))
                    (step.Picture, step.Pieces) = (null, pieces);
                else if (raised.TryGetValue(shown, out int rows))
                    (step.Picture, step.Offset) = (shutPicture, rows == 0 ? null : At(0, -rows));
                else
                    throw new InvalidDataException($"The gunship's hatch shows {shown}, which is neither the shut one raised nor its halves apart.");
            }

            _tree.WriteData(file, timeline.Serialize());
            return file;
        };
    }

    /// <summary>
    /// Writes the sprites of the hatch as it parts, and gives the pieces each of its frames is shown in, by the frame's
    /// picture: of the middle only what shows between the halves, and the halves. What lies under a half is left out, not
    /// covered: the middle's lights glow, and would through the half.
    /// </summary>
    /// <param name="folder">The gunship's folder.</param>
    /// <param name="pictures">How the ship's pictures are placed, from whose corner the pieces are.</param>
    /// <param name="dotsOf">What a frame draws.</param>
    private Dictionary<string, List<TimelinePieceData>> WriteHatchParting(string folder, EngineSheetPictures pictures, Func<EnemyFrameId, Dots> dotsOf)
    {
        // The left half in each of its drawings: the frame's leftmost columns, each as deep as the half is; what lies under
        // that there is the middle.
        var halves = new Dictionary<EnemyFrameId, HatchSprite>();
        foreach (EnemyFrameId from in HatchParting.Select(parting => parting.Half).Distinct())
        {
            Dots dots = dotsOf(from);
            int left = dots.Keys.Min(dot => dot.X);
            var half = dots.Where(dot => dot.Key.X < left + HatchHalfColumns).GroupBy(dot => dot.Key.X)
                .SelectMany(column => column.Where(dot => dot.Key.Y < column.Min(each => each.Key.Y) + HatchHalfRows)).ToDictionary();
            halves[from] = WriteHatchSprite(PictureOf(pictures, from).Replace("entrance_pad_", "entrance_pad_half_", StringComparison.Ordinal), half,
                $"the left half of the frame {EnemySheetDefinitions.FrameName(from)}");
        }

        // The middle, put together from what shows of it between the halves in each frame, for none shows all of it.
        var middleDots = new Dots();
        foreach ((EnemyFrameId frame, EnemyFrameId half, int further, int? lowered) in HatchParting)
        {
            if (lowered is not { } down)
                continue;
            HashSet<(int X, int Y)> covered = [.. halves[half].Shows.Keys.SelectMany(dot => new[] { (dot.X - further, dot.Y), (-1 - dot.X + further, dot.Y) })];
            foreach (((int x, int y), (RgbaPixel Colour, int Region) dot) in dotsOf(frame))
            {
                if (!covered.Contains((x, y)) && !middleDots.TryAdd((x, y - down), dot) && middleDots[(x, y - down)] != dot)
                    throw new InvalidDataException($"The middle of the gunship's hatch in {EnemySheetDefinitions.FrameName(frame)} is not the one its other frames show.");
            }
        }

        HatchSprite middle = WriteHatchSprite($"{folder}/gunship_entrance_pad_middle.png", middleDots,
            "what shows between the halves of the gunship's hatch in the frames of it parting, put together");

        var shown = new Dictionary<string, List<TimelinePieceData>>(StringComparer.Ordinal);
        foreach ((EnemyFrameId frame, EnemyFrameId its, int further, int? lowered) in HatchParting)
        {
            HatchSprite half = halves[its];
            var pieces = new List<TimelinePieceData>();
            if (lowered is { } down)
                pieces.AddRange(MiddleBetween(middle, down, half, further, pictures));
            int left = half.Left - further, top = half.Top - pictures.OffsetY;
            pieces.Add(new TimelinePieceData { Picture = half.Path, X = left - pictures.OffsetX, Y = top });
            pieces.Add(new TimelinePieceData { Picture = half.Path, X = -left - half.Width - pictures.OffsetX, Y = top, Turn = (int)PictureTurn.FlipX });

            var laid = new Dots();
            foreach (TimelinePieceData piece in pieces)
            {
                foreach (((int X, int Y) place, (RgbaPixel Colour, int Region) dot) in LaidBy(piece, piece.Picture == middle.Path ? middle : half, pictures))
                    laid[place] = dot;
            }

            RequireShows(frame, dotsOf(frame), laid);
            shown[PictureOf(pictures, frame)] = pieces;
        }

        return shown;
    }

    /// <summary>What of the hatch's middle shows between its halves: a piece of it for each run of rows the halves leave the same room in.</summary>
    /// <param name="middle">The middle.</param>
    /// <param name="lowered">How many rows it is lowered.</param>
    /// <param name="half">The left half, whose mirrored other lies as far to the right.</param>
    /// <param name="further">How many pixels further out the halves lie than in the frame the half is cut from.</param>
    /// <param name="pictures">How the ship's pictures are placed.</param>
    private static IEnumerable<TimelinePieceData> MiddleBetween(HatchSprite middle, int lowered, HatchSprite half, int further, EngineSheetPictures pictures)
    {
        // The columns between the halves in one of the middle's rows, the last not among them; all of its own where neither reaches.
        (int From, int To) Between(int row)
        {
            int[] columns = [.. half.Shows.Keys.Where(dot => dot.Y == middle.Top + row + lowered).Select(dot => dot.X - further)];
            int from = middle.Left, to = middle.Left + middle.Width;
            return columns.Length == 0 ? (from, to) : (Math.Max(from, columns.Max() + 1), Math.Min(to, -1 - columns.Max()));
        }

        for (int first = 0, next; first < middle.Height; first = next)
        {
            (int From, int To) between = Between(first);
            next = first + 1;
            while (next < middle.Height && Between(next) == between)
                next++;
            (int top, int bottom) = (middle.Top + first, middle.Top + next);
            if (!middle.Shows.Keys.Any(dot => dot.X >= between.From && dot.X < between.To && dot.Y >= top && dot.Y < bottom))
                continue;
            yield return new TimelinePieceData
            {
                Picture = middle.Path,
                X = between.From - pictures.OffsetX,
                Y = top + lowered - pictures.OffsetY,
                From = [between.From - middle.Left, first, between.To - between.From, next - first],
            };
        }
    }

    /// <summary>What a piece of a step draws, each pixel by its column and row from the ship's place, laid as the game lays it.</summary>
    /// <param name="piece">The piece, unturned or flipped left for right.</param>
    /// <param name="sprite">The sprite it shows.</param>
    /// <param name="pictures">How the ship's pictures are placed.</param>
    private static Dots LaidBy(TimelinePieceData piece, HatchSprite sprite, EngineSheetPictures pictures)
    {
        (int left, int top, int width, int height) = piece.From is [int fromLeft, int fromTop, int wide, int high]
            ? (fromLeft, fromTop, wide, high)
            : (0, 0, sprite.Width, sprite.Height);
        var laid = new Dots();
        foreach (((int x, int y), (RgbaPixel Colour, int Region) dot) in sprite.Shows)
        {
            (int across, int down) = (x - sprite.Left - left, y - sprite.Top - top);
            if (across < 0 || across >= width || down < 0 || down >= height)
                continue;
            if (piece.Turn == (int)PictureTurn.FlipX)
                across = width - 1 - across;
            laid[(pictures.OffsetX + piece.X + across, pictures.OffsetY + piece.Y + down)] = dot;
        }

        return laid;
    }

    /// <summary>
    /// Writes one of the hatch's sprites, with <see cref="SpriteMargin"/> clear pixels about it, and its map of regions even
    /// where it lies all in the first: pieces shown together have a map each or none has.
    /// </summary>
    /// <param name="path">The picture's path.</param>
    /// <param name="shows">What it draws.</param>
    /// <param name="madeOf">What it is cut from, for the sidecar of tags.</param>
    private HatchSprite WriteHatchSprite(string path, Dots shows, string madeOf)
    {
        int left = shows.Keys.Min(dot => dot.X) - SpriteMargin, top = shows.Keys.Min(dot => dot.Y) - SpriteMargin;
        int width = shows.Keys.Max(dot => dot.X) + 1 + SpriteMargin - left, height = shows.Keys.Max(dot => dot.Y) + 1 + SpriteMargin - top;
        var pixels = new RgbaPixel[width * height];
        var regions = new int[pixels.Length];
        foreach (((int x, int y), (RgbaPixel Colour, int Region) dot) in shows)
        {
            int at = (y - top) * width + x - left;
            (pixels[at], regions[at]) = dot;
        }

        PictureSource source = PictureSource.Made(madeOf);
        _tree.WritePicture(path, width, height, pixels, source);
        _tree.WriteRegionMap(path, width, height, regions, source, ofOneRegionToo: true);
        return new HatchSprite(path, shows, left, top, width, height);
    }

    /// <summary>Holds what is laid for a frame of the hatch to what the frame draws, pixel for pixel and region for region.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="draws">What it draws.</param>
    /// <param name="laid">What is laid for it.</param>
    /// <exception cref="InvalidDataException">The two differ.</exception>
    private static void RequireShows(EnemyFrameId frame, Dots draws, Dots laid)
    {
        if (laid.Count != draws.Count || draws.Any(dot => !laid.TryGetValue(dot.Key, out (RgbaPixel Colour, int Region) its) || its != dot.Value))
            throw new InvalidDataException($"The gunship's hatch in {EnemySheetDefinitions.FrameName(frame)} is not what its sprites draw.");
    }
}
