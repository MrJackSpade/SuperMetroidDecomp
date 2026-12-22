using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// What the Long Beam and its room show, which are the game's own and not the cartridge's: drawn from the cartridge's
/// pictures, as nothing of them is shipped with the game. The beam's two looks are the Charge Beam's, their badge in
/// another colour with an L on it; the pause screen's box of beams is made a row longer; and the lamps, the hot pipes and
/// the orbs of the room glow, with the metal about them catching their light.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The layout of the Long Beam's room, the game's own file of it, which the extractor carries.</summary>
    private const string LongBeamLayout = "rooms/crateria/unknown_beam_in_tourian.json", LongBeamLayoutResource = "Rooms.unknown_beam_in_tourian.json";

    private const string ChargeBeamLook = "items/tourian/charge_beam_", PauseBase = "pause/pause_equipment_base.png";

    /// <summary>Whether the picture at <paramref name="path"/> is one the Long Beam's are drawn from, beside the rooms' blocks.</summary>
    private static bool IsLongBeamSource(string path) => path == PauseBase || path.StartsWith(ChargeBeamLook, StringComparison.Ordinal);

    /// <summary>Writes the Long Beam's pictures and its room's glow, once what they are drawn from has been written.</summary>
    private void WriteLongBeam()
    {
        WriteLongBeamLook("primary", new RgbaPixel(0, 90, 82), new RgbaPixel(0, 165, 148));
        WriteLongBeamLook("alternate", new RgbaPixel(0, 165, 148), new RgbaPixel(66, 231, 206));
        WriteLongerBeamsBox();
        WriteLongBeamRoomGlow();
    }

    /// <summary>One look of the beam: the Charge Beam's, its badge's rim and face in these colours and an L on it, black with a gleam on its left.</summary>
    private void WriteLongBeamLook(string look, RgbaPixel rim, RgbaPixel face)
    {
        RgbaPixel[] pixels = _tree.ReadPicture($"{ChargeBeamLook}{look}.png", out Extent16<ImagePixels> size);
        for (int y = 0; y < 7; y++)
        {
            for (int x = 8; x < 16; x++)
            {
                bool end = y is 0 or 6;
                if ((end && x is < 10 or > 13 && end) || (y is 1 or 5 && x < 9) || pixels[y * size.X + x].A == 0)
                    continue;
                pixels[y * size.X + x] = end || x is 8 or 15 || (x == 9 && y is 1 or 5 && x == 9) ? rim : face;
            }
        }

        for (int y = 1; y <= 5; y++)
        {
            pixels[y * size.X + 10] = y < 3 ? new RgbaPixel(255, 255, 255) : face;
            pixels[y * size.X + 11] = new RgbaPixel(0, 0, 0);
        }

        (pixels[5 * size.X + 12], pixels[5 * size.X + 13]) = (new RgbaPixel(0, 0, 0), new RgbaPixel(0, 0, 0));
        _tree.WritePicture($"items/long_beam_{look}.png", size.X, size.Y, pixels, PictureSource.Made("the Charge Beam's look with the Long Beam's badge"));
    }

    /// <summary>
    /// The end of the pause screen's box of beams a row lower, laid over where it ends: its sides go on for a row, and then
    /// its end. What shows the page behind it in the box shows the page's grid here, as this lies over the box's old end.
    /// </summary>
    private void WriteLongerBeamsBox()
    {
        const int left = 24, width = 56, side = 160, end = 168, endRows = 7, row = 8, inside = 8, insideWide = 40;
        RgbaPixel[] page = _tree.ReadPicture(PauseBase, out Extent16<ImagePixels> size);
        RgbaPixel[] grid = _tree.ReadPicture("pause/pause_backdrop_crateria.png", out Extent16<ImagePixels> gridSize);
        var box = new RgbaPixel[width * (row + endRows)];
        for (int y = 0; y < row + endRows; y++)
        {
            for (int x = 0; x < width; x++)
            {
                RgbaPixel pixel = page[((y < row ? side + y : end + y - row) * size.X) + left + x];
                if (pixel.A == 0 && x is >= 2 and < width - 2)
                    pixel = new RgbaPixel(0, 0, 0);
                if (y < row && x is >= inside and < inside + insideWide && grid[((end + y) * gridSize.X) + left + x] is { A: not 0 } dot)
                    pixel = dot;
                box[y * width + x] = pixel;
            }
        }

        _tree.WritePicture("pause/beams_longer_box.png", width, row + endRows, box, PictureSource.Made("the end of the pause screen's box of beams, a row longer"));
    }

    /// <summary>The names of the blocks whose lights glow in the room: its red lamps, its blue lamps, the ends of its pipes and its hot pipes.</summary>
    private static readonly string[] LampBlocks = ["742", "743", "849", "855"];

    /// <summary>
    /// The glow of the room's lamps: their own reds and blues, and the metal about them as bright as it is there, less the
    /// further off. All of it is drawn in front of what stands in the room, as Tourian's blocks are.
    /// </summary>
    private void WriteLongBeamRoomGlow()
    {
        const int block = 16;
        using JsonDocument layout = JsonDocument.Parse(Carried(LongBeamLayoutResource));
        var tiles = layout.RootElement.GetProperty("tiles").EnumerateObject().ToDictionary(tile => tile.Name[0],
            tile => (Picture: tile.Value.TryGetProperty("picture", out JsonElement picture) ? picture.GetString()! : "", Solid: tile.Value.GetProperty("kind").GetString() == "solid"));
        string[] rows = [.. layout.RootElement.GetProperty("rows").EnumerateArray().Select(row => row.GetString()!)];
        int width = rows[0].Length * block, height = rows.Length * block;
        var pictures = new Dictionary<string, RgbaPixel[]>(StringComparer.Ordinal);
        RgbaPixel[] Drawn(string picture) => pictures.TryGetValue(picture, out RgbaPixel[]? known) ? known : pictures[picture] = _tree.ReadPicture(picture, out _);

        var lit = new RgbaPixel[width * height];
        float[] reds = new float[lit.Length], blues = new float[lit.Length];
        EachBlock((picture, _, left, top) =>
        {
            if (!LampBlocks.Contains(Path.GetFileNameWithoutExtension(picture).Split('_')[0]))
                return;
            RgbaPixel[] drawn = Drawn(picture);
            for (int i = 0; i < drawn.Length; i++)
            {
                (RgbaPixel pixel, int at) = (drawn[i], (top + i / block) * width + left + i % block);
                if (pixel.A == 0)
                    continue;
                if (pixel.B > 90 && pixel.B > pixel.R * 1.6 && pixel.B > pixel.G * 1.6)
                    (lit[at], blues[at]) = (new RgbaPixel(40, 90, 255), 1);
                else if (pixel.R > 90 && pixel.R > pixel.G * 1.6 && pixel.R > pixel.B * 1.6)
                    (lit[at], reds[at]) = (pixel.G > 60 ? new RgbaPixel(255, 150, 90) : new RgbaPixel(255, 48, 24), 1);
            }
        });
        (reds, blues) = (Softened(reds, width, height), Softened(blues, width, height));

        EachBlock((picture, solid, left, top) =>
        {
            if (!solid || picture.Length == 0)
                return;
            RgbaPixel[] metal = Drawn(picture);
            for (int i = 0; i < metal.Length; i++)
            {
                int at = (top + i / block) * width + left + i % block;
                if (metal[i].A == 0 || lit[at].A != 0)
                    continue;
                float shine = Math.Max(metal[i].R, Math.Max(metal[i].G, metal[i].B)) / 255f;
                float red = Math.Min(1, reds[at] * 255 / 60) * shine, blue = Math.Min(1, blues[at] * 255 / 60) * shine;
                if (red + blue <= 0.02f)
                    continue;
                static byte Light(float light) => (byte)Math.Min(255, light);
                lit[at] = new RgbaPixel(Light(230 * red + 24 * blue), Light(44 * red + 60 * blue), Light(26 * red + 210 * blue));
            }
        });

        string glow = LongBeamLayout[..^".json".Length] + ".wall_jump_lamps.";
        _tree.WriteMap(glow + "glow_front.png", width, height, lit, PictureSource.Made("the glow of the lamps of the Long Beam's room, from its blocks"));
        _tree.WriteMap(glow + "glow.png", width, height, new RgbaPixel[lit.Length], PictureSource.Made("what glows behind what stands in the Long Beam's room: nothing"));

        void EachBlock(Action<string, bool, int, int> does)
        {
            for (int row = 0; row < rows.Length; row++)
            {
                for (int column = 0; column < rows[row].Length; column++)
                {
                    (string picture, bool solid) = tiles[rows[row][column]];
                    does(picture, solid, column * block, row * block);
                }
            }
        }
    }

    /// <summary>The light of <paramref name="light"/> spread softly about it, some nine pixels each way.</summary>
    private static float[] Softened(float[] light, int width, int height)
    {
        const float spread = 9;
        const int reach = 27;
        float[] weights = [.. Enumerable.Range(-reach, 2 * reach + 1).Select(off => MathF.Exp(-off * off / (2 * spread * spread)))];
        float whole = weights.Sum();
        return Along(Along(light, 1, width), width, height);

        float[] Along(float[] from, int step, int length)
        {
            var to = new float[from.Length];
            for (int at = 0; at < from.Length; at++)
            {
                if (from[at] == 0)
                    continue;
                int place = at / step % length;
                for (int off = -reach; off <= reach; off++)
                {
                    if (place + off >= 0 && place + off < length)
                        to[at + off * step] += from[at] * weights[off + reach] / whole;
                }
            }

            return to;
        }
    }
}
