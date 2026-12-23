using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pieces the Godot game's options page over the pause screen is drawn with (#4692), cut from the pause screen's
/// own pictures: the page's frame and one of the equipment page's boxes as pictures of nine cells with plain edges, the
/// ends of the frame's name, the field of a box's heading, the bullets of the equipment page's labels lit and dim with
/// the colours of their fields and letters, the brackets about the reserves' mode, a slider's knob made of the two
/// brackets side by side, and the selector: the equipment page's outline without the lamp it lights in its left cell,
/// which the options page's rows have bullets and marks of their own in place of (#4745).
/// </summary>
public sealed partial class EngineAssetWriter
{
    // The pause screen's frame in an area's backdrop, as the cartridge lays it out in characters: its corner cells,
    // a cell of its top edge clear of the area's name, and the cells holding the ends of the name's gap, the bar's end
    // and three marks each, with a column between the bar and the marks that shows nothing.
    /// <summary>Where the frame's corner cells and the plain cell of its top edge begin in a backdrop, in pixels.</summary>
    private const int FrameLeft = 0, FrameTop = 5 * Cell, FrameRight = 31 * Cell, FrameBottom = 24 * Cell, FramePlainTop = Cell;

    /// <summary>Where the two end cells of the name's gap begin in the frame's top edge, and a column of it that shows nothing, in pixels.</summary>
    private const int TitleLeftEnd = 9 * Cell, TitleRightEnd = 22 * Cell, TitleBlankColumn = TitleLeftEnd + 2;

    // The equipment page's SUIT box in its base picture, in characters: its corner cells and a cell of its top edge
    // clear of its heading; and a column of its heading's field, clear of the heading's letters.
    /// <summary>Where the SUIT box's corner cells and the plain cell of its top edge begin in the base picture, in pixels.</summary>
    private const int BoxLeft = 20 * Cell, BoxTop = 8 * Cell, BoxRight = 30 * Cell, BoxBottom = 11 * Cell, BoxPlainTop = BoxLeft + Cell;

    /// <summary>The column of the SUIT box's heading that shows its field alone, in pixels.</summary>
    private const int BoxHeadingColumn = 24 * Cell + 1;

    /// <summary>
    /// Writes the options page's pieces and gives the data that names them: from the area's <paramref name="backdrop"/>,
    /// the equipment page's <paramref name="equipmentBase"/>, a label <paramref name="lit"/> and <paramref name="dim"/>,
    /// the reserves' <paramref name="mode"/> line, and the equipment page's <paramref name="selector"/>, its outline alone;
    /// with the colour of the reserves' mode's letters, which the page's words and a slider's line are drawn in,
    /// and the lit label's field's, which the lines that join a row to those under it are.
    /// </summary>
    /// <param name="backdrop">The frame of an area's backdrop on the pause screen's sheet, whichever area's.</param>
    /// <param name="equipmentBase">The frame of the equipment page's base picture, whose SUIT box is cut.</param>
    /// <param name="lit">The frame of a label of equipment switched on.</param>
    /// <param name="dim">The frame of a label of equipment switched off.</param>
    /// <param name="mode">The frame of the reserves' mode line, with its brackets.</param>
    /// <param name="selector">The path in the tree of the selector's picture, already written.</param>
    /// <exception cref="InvalidDataException">A picture is not laid out as the cartridge's is.</exception>
    private OptionsPageData OptionsPagePieces(string backdrop, string equipmentBase, string lit, string dim, string mode, string selector)
    {
        const string folder = "pause";
        // Cut from the pictures as the cartridge draws them, words and all: the screen's own are written without their words (#4829).
        CutPicture Drawn(string frame)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PausePictures, frame);
            return CutPicture.Of(pixels, width, height);
        }

        CutPicture frame = Drawn(backdrop), box = Drawn(equipmentBase);
        CutPicture litLabel = Drawn(lit), dimLabel = Drawn(dim), modeLine = Drawn(mode);

        // The frame's middle is the grid beside its corner, which repeats every cell.
        var frameParts = new CutPicture(3 * Cell, 3 * Cell);
        frameParts.NineCells(frame, FrameLeft, FrameTop, FrameRight, FrameBottom, FramePlainTop, frame.Cut(FrameLeft + Cell, FrameTop + Cell, Cell, Cell));

        // The name's gap: its two ends, and between them a cell of the column that shows nothing.
        var title = new CutPicture(3 * Cell, Cell);
        title.Paste(frame.Cut(TitleLeftEnd, FrameTop, Cell, Cell), 0, 0);
        title.Paste(frame.Cut(TitleBlankColumn, FrameTop, 1, Cell).Widened(Cell), Cell, 0);
        title.Paste(frame.Cut(TitleRightEnd, FrameTop, Cell, Cell), 2 * Cell, 0);

        // A box's middle is the black of the inside of its rim, the last column of its left edge's cell; the cartridge
        // leaves it clear past the rim.
        RgbaPixel inside = box.At(BoxLeft + Cell - 1, BoxTop + Cell);
        if (inside.A != byte.MaxValue)
            throw new InvalidDataException($"The rim of the SUIT box in {equipmentBase} is not opaque inside its left edge.");
        var boxParts = new CutPicture(3 * Cell, 3 * Cell);
        boxParts.NineCells(box, BoxLeft, BoxTop, BoxRight, BoxBottom, BoxPlainTop, CutPicture.Filled(Cell, Cell, inside));
        CutPicture heading = box.Cut(BoxHeadingColumn, BoxTop, 1, Cell);
        if (Enumerable.Range(0, Cell).Any(y => heading.At(0, y) != inside))
            throw new InvalidDataException($"The column of the SUIT box's heading in {equipmentBase} is not the box's black throughout.");

        (string litBullet, RgbaPixel litLetters, RgbaPixel litField) = LabelParts(litLabel, lit, $"{folder}/options_bullet_lit.png");
        (string dimBullet, RgbaPixel dimLetters, RgbaPixel dimField) = LabelParts(dimLabel, dim, $"{folder}/options_bullet_dim.png");

        (CutPicture open, CutPicture close, RgbaPixel letters) = Brackets(modeLine, mode);

        // A slider's knob: the open bracket and the close bracket side by side.
        var knob = new CutPicture(open.Width + close.Width, Cell);
        knob.Paste(open, 0, 0);
        knob.Paste(close, open.Width, 0);
        return new OptionsPageData
        {
            Frame = WriteCut(frameParts, $"{folder}/options_frame.png"),
            Title = WriteCut(title, $"{folder}/options_title.png"),
            Letters = Hex(letters),
            Box = WriteCut(boxParts, $"{folder}/options_box.png"),
            Heading = WriteCut(heading.Widened(Cell), $"{folder}/options_heading.png"),
            Label = new OptionsLabelsData
            {
                Lit = new OptionsLabelData { Bullet = litBullet, Letters = Hex(litLetters), Field = Hex(litField) },
                Dim = new OptionsLabelData { Bullet = dimBullet, Letters = Hex(dimLetters), Field = Hex(dimField) },
            },
            Bracket = Bracket(open, close, $"{folder}/options_bracket.png"),
            Knob = WriteCut(knob, $"{folder}/options_knob.png"),
            Selector = WriteCut(Outline(CutPicture.Read(_tree, selector), selector), $"{folder}/options_selector.png"),
        };
    }

    /// <summary>
    /// Writes at <paramref name="path"/> the bullet of the label <paramref name="label"/> (read from <paramref name="file"/>),
    /// its first cell with the field cleared, and gives the colour of its letters and of its field, which is one colour.
    /// </summary>
    /// <param name="label">The label's whole picture.</param>
    /// <param name="file">What the label was read from, named in a failure.</param>
    /// <param name="path">Where in the tree the bullet goes.</param>
    private (string Bullet, RgbaPixel Letters, RgbaPixel Field) LabelParts(CutPicture label, string file, string path)
    {
        // The bullet's cell ends in a column of the field alone.
        RgbaPixel field = label.At(Cell - 1, 0);
        if (Enumerable.Range(0, Cell).Any(y => label.At(Cell - 1, y) != field))
            throw new InvalidDataException($"The label {file} has more than its field in the last column of its bullet's cell.");
        RgbaPixel[] letters = [.. label.Colours(Cell, 0, label.Width - Cell, label.Height).Where(colour => colour != field)];
        if (letters.Length != 1)
            throw new InvalidDataException($"The label {file} has {letters.Length} colours of letters on its field, where one was looked for.");
        return (WriteCut(label.Cut(0, 0, Cell, Cell).Cleared(field), path), letters[0], field);
    }

    /// <summary>
    /// The outline of the equipment page's <paramref name="selector"/> (read from <paramref name="file"/>), the colour of its
    /// corner, with everything else in it cleared: the lamp in its left cell.
    /// </summary>
    /// <param name="selector">The selector's whole picture, which is not changed.</param>
    /// <param name="file">What it was read from, named in a failure.</param>
    private static CutPicture Outline(CutPicture selector, string file)
    {
        RgbaPixel outline = selector.At(0, 0);
        if (outline.A != byte.MaxValue)
            throw new InvalidDataException($"The selector {file} has no opaque outline at its corner.");
        return selector.Kept(outline);
    }

    /// <summary>
    /// The two brackets about the setting in the reserves' mode line <paramref name="line"/> (read from
    /// <paramref name="file"/>), MODE [ AUTO ]: the runs of columns holding a colour that is neither its field's nor its
    /// letters', the colour most of what is not field is; and that colour.
    /// </summary>
    /// <param name="line">The mode line's whole picture.</param>
    /// <param name="file">What it was read from, named in a failure.</param>
    private static (CutPicture Open, CutPicture Close, RgbaPixel Letters) Brackets(CutPicture line, string file)
    {
        RgbaPixel field = line.At(0, 0);
        RgbaPixel letters = line.Colours(0, 0, line.Width, line.Height, distinct: false).Where(colour => colour != field)
            .GroupBy(colour => colour).OrderByDescending(group => group.Count()).First().Key;
        bool[] bracket = [.. Enumerable.Range(0, line.Width).Select(x => Enumerable.Range(0, line.Height).Any(y => line.At(x, y) != field && line.At(x, y) != letters))];
        var runs = new List<(int Start, int Width)>();
        for (int x = 0; x < line.Width; x++)
        {
            if (!bracket[x])
                continue;
            if (runs.Count > 0 && runs[^1].Start + runs[^1].Width == x)
                runs[^1] = (runs[^1].Start, runs[^1].Width + 1);
            else
                runs.Add((x, 1));
        }

        if (runs.Count != 2)
            throw new InvalidDataException($"The reserves' mode line {file} has {runs.Count} runs of bracket columns, where two were looked for.");
        return (line.Cut(runs[0].Start, 0, runs[0].Width, line.Height), line.Cut(runs[1].Start, 0, runs[1].Width, line.Height), letters);
    }

    /// <summary>Writes the opening bracket at <paramref name="path"/>, which the closing one is, mirrored (#5558), and gives its path back.</summary>
    /// <param name="open">The opening bracket as cut.</param>
    /// <param name="close">The closing one, which is held to it.</param>
    /// <param name="path">Where in the tree it goes.</param>
    /// <exception cref="InvalidDataException">The closing bracket is not the opening one mirrored.</exception>
    private string Bracket(CutPicture open, CutPicture close, string path)
    {
        PictureSource source = PictureSource.Made("the bracket about a setting, cut from the pause screen's line of how the reserves refill");
        SharedPicture(path, open.Pixels, open.Width, open.Height, source);
        var mirrored = new RgbaPixel[close.Pixels.Length];
        (int width, int height) = PictureTurns.Turn<RgbaPixel>(close.Pixels, close.Width, close.Height, PictureTurn.FlipX, mirrored);
        return SharedPicture(path, mirrored, width, height, source);
    }

    /// <summary>Writes a part cut for the options page, and gives its path back for the page's data to name.</summary>
    /// <param name="picture">The part as cut, or as put together from several.</param>
    /// <param name="path">Where in the tree it goes.</param>
    private string WriteCut(CutPicture picture, string path)
    {
        _tree.WritePicture(path, picture.Width, picture.Height, picture.Pixels, PictureSource.Made("a part cut from a picture of the pause screen's options page"));
        return path;
    }

    /// <summary>A colour as the page's data writes it: a hash and six lower-case hexadecimal digits.</summary>
    /// <param name="colour">The colour, whose opacity is not written.</param>
    private static string Hex(RgbaPixel colour) => $"#{colour.R:x2}{colour.G:x2}{colour.B:x2}";

    /// <summary>A picture held as its pixels, row by row, to cut cells from and paste them into.</summary>
    /// <param name="width">How many pixels a row has.</param>
    /// <param name="height">How many rows there are; every pixel starts clear.</param>
    private sealed partial class CutPicture(int width, int height)
    {
        /// <summary>How many pixels a row has.</summary>
        public int Width { get; } = width;

        /// <summary>How many rows there are.</summary>
        public int Height { get; } = height;

        /// <summary>The picture itself, row by row, changed as parts are pasted in.</summary>
        public RgbaPixel[] Pixels { get; } = new RgbaPixel[width * height];

        /// <summary>A picture holding a copy of the pixels given.</summary>
        /// <param name="pixels">The pixels, row by row.</param>
        /// <param name="width">How many pixels a row has.</param>
        /// <param name="height">How many rows there are.</param>
        public static CutPicture Of(RgbaPixel[] pixels, int width, int height)
        {
            var picture = new CutPicture(width, height);
            pixels.CopyTo(picture.Pixels, 0);
            return picture;
        }

        /// <summary>A copy of a picture the tree has been given and keeps for reading back.</summary>
        /// <param name="tree">The tree it was given to.</param>
        /// <param name="path">The name it was given by.</param>
        public static CutPicture Read(EngineAssetTree tree, string path)
        {
            RgbaPixel[] pixels = tree.ReadPicture(path, out Extent16<ImagePixels> size);
            var picture = new CutPicture(size.X, size.Y);
            pixels.CopyTo(picture.Pixels, 0);
            return picture;
        }

        /// <summary>A picture of one colour all over.</summary>
        /// <param name="width">How many pixels a row has.</param>
        /// <param name="height">How many rows there are.</param>
        /// <param name="colour">The colour of every pixel.</param>
        public static CutPicture Filled(int width, int height, RgbaPixel colour)
        {
            var picture = new CutPicture(width, height);
            Array.Fill(picture.Pixels, colour);
            return picture;
        }

        /// <summary>The pixel at one place of the picture.</summary>
        /// <param name="x">Its column, from 0 at the left.</param>
        /// <param name="y">Its row, from 0 at the top.</param>
        /// <exception cref="InvalidDataException">The place lies outside the picture.</exception>
        public RgbaPixel At(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height
            ? Pixels[y * Width + x]
            : throw new InvalidDataException($"The pixel ({x}, {y}) lies outside a picture of {Width} by {Height}.");

        /// <summary>A copy of a rectangle of this picture, which is left whole.</summary>
        /// <param name="x">The rectangle's left column.</param>
        /// <param name="y">The rectangle's top row.</param>
        /// <param name="width">How many columns it covers.</param>
        /// <param name="height">How many rows it covers.</param>
        /// <exception cref="InvalidDataException">The rectangle reaches past the picture.</exception>
        public CutPicture Cut(int x, int y, int width, int height)
        {
            var cut = new CutPicture(width, height);
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                    cut.Pixels[row * width + column] = At(x + column, y + row);
            }

            return cut;
        }

        /// <summary>Puts another picture into this one in place of what lies there, its clear pixels too.</summary>
        /// <param name="part">The picture put in, which must fit: a column past the right edge is not refused.</param>
        /// <param name="x">The column its left edge goes at.</param>
        /// <param name="y">The row its top edge goes at.</param>
        public void Paste(CutPicture part, int x, int y)
        {
            for (int row = 0; row < part.Height; row++)
            {
                for (int column = 0; column < part.Width; column++)
                    Pixels[(y + row) * Width + x + column] = part.At(column, row);
            }
        }

        /// <summary>This picture, one column wide, repeated to <paramref name="width"/> columns.</summary>
        /// <param name="width">How many columns wide the new picture is.</param>
        public CutPicture Widened(int width)
        {
            if (Width != 1)
                throw new InvalidOperationException("Only a single column is widened.");
            var wide = new CutPicture(width, Height);
            for (int x = 0; x < width; x++)
                wide.Paste(this, x, 0);
            return wide;
        }

        /// <summary>This picture with every pixel of <paramref name="colour"/> made clear.</summary>
        /// <param name="colour">The colour taken out of the copy.</param>
        public CutPicture Cleared(RgbaPixel colour)
        {
            var cleared = new CutPicture(Width, Height);
            for (int index = 0; index < Pixels.Length; index++)
                cleared.Pixels[index] = Pixels[index] == colour ? default : Pixels[index];
            return cleared;
        }

        /// <summary>This picture with every pixel not of <paramref name="colour"/> made clear.</summary>
        /// <param name="colour">The one colour left in the copy.</param>
        public CutPicture Kept(RgbaPixel colour)
        {
            var kept = new CutPicture(Width, Height);
            for (int index = 0; index < Pixels.Length; index++)
                kept.Pixels[index] = Pixels[index] == colour ? colour : default;
            return kept;
        }

        /// <summary>The colours of a rectangle of the picture, clear among them.</summary>
        /// <param name="x">The rectangle's left column.</param>
        /// <param name="y">The rectangle's top row.</param>
        /// <param name="width">How many columns it covers.</param>
        /// <param name="height">How many rows it covers.</param>
        /// <param name="distinct">Whether each colour is given once, rather than one for every pixel, row by row.</param>
        public IEnumerable<RgbaPixel> Colours(int x, int y, int width, int height, bool distinct = true)
        {
            IEnumerable<RgbaPixel> all = Enumerable.Range(y, height).SelectMany(row => Enumerable.Range(x, width).Select(column => At(column, row)));
            return distinct ? all.Distinct() : all;
        }

        /// <summary>
        /// Fills this picture, three cells each way, with a frame of <paramref name="source"/>: the corner cells at
        /// (<paramref name="left"/>, <paramref name="top"/>) and (<paramref name="right"/>, <paramref name="bottom"/>),
        /// the top edge's cell at <paramref name="plainTop"/> across, the cells beside the corners for the other edges,
        /// and <paramref name="middle"/> between.
        /// </summary>
        /// <param name="source">The picture the frame's cells are cut from.</param>
        /// <param name="left">The left column of the frame's left cells.</param>
        /// <param name="top">The top row of its top cells.</param>
        /// <param name="right">The left column of its right cells.</param>
        /// <param name="bottom">The top row of its bottom cells.</param>
        /// <param name="plainTop">The left column of a cell of its top edge with nothing written on it.</param>
        /// <param name="middle">What goes inside the frame, one cell in size.</param>
        public void NineCells(CutPicture source, int left, int top, int right, int bottom, int plainTop, CutPicture middle)
        {
            Paste(source.Cut(left, top, Cell, Cell), 0, 0);
            Paste(source.Cut(plainTop, top, Cell, Cell), Cell, 0);
            Paste(source.Cut(right, top, Cell, Cell), 2 * Cell, 0);
            Paste(source.Cut(left, top + Cell, Cell, Cell), 0, Cell);
            Paste(middle, Cell, Cell);
            Paste(source.Cut(right, top + Cell, Cell, Cell), 2 * Cell, Cell);
            Paste(source.Cut(left, bottom, Cell, Cell), 0, 2 * Cell);
            Paste(source.Cut(left + Cell, bottom, Cell, Cell), Cell, 2 * Cell);
            Paste(source.Cut(right, bottom, Cell, Cell), 2 * Cell, 2 * Cell);
        }
    }
}
