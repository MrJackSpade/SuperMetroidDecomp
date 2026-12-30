using Engine.Content;
using Godot;

namespace Game;

/// <summary>
/// The picture of the light the gunship's band of lights throws down, made from where the band lies in its hull's glow
/// map: the gunship shows it and says how strongly; how it is worked out, pixel by pixel, is here.
/// </summary>
internal static class GunshipBandLight
{
    /// <summary>The colour the band of lights is pictured in.</summary>
    public static readonly Color BandPictured = Colors.Black;

    /// <summary>How many rows at the foot of its hull's picture the band's light is made about: its middle is theirs.</summary>
    public const int BandRows = 48;

    /// <summary>
    /// How far below the band its light reaches and past the hull's sides, in pixels; how much wider it spreads for each
    /// pixel it falls; and over how many pixels it fades to a third.
    /// </summary>
    private const int BandFall = 120, BandSide = 72;

    /// <summary>How much wider the band's light spreads for each pixel it falls, and over how many pixels it fades to a third.</summary>
    private const float BandSpread = 0.6f, BandFade = 42;

    /// <summary>
    /// For each picture's glow map, the picture of the light its band throws down; and that picture for each band, by
    /// where its pixels lie. The light is made once a band, and the maps whose band lies the same share it, as all the
    /// gunship's do: made again for each map, it held the frame 20 ms each time the band first showed in a
    /// map, and each new picture had Godot build its atlas of lights' pictures again (#4326).
    /// </summary>
    private static readonly PerPicture<ImageTexture> BandFans = new();

    /// <summary>
    /// The pictures of the light thrown down made so far, by the size of the part of the map the light is made about and
    /// where the band's pixels lie in it.
    /// </summary>
    private static readonly Dictionary<string, ImageTexture> FansByBand = new(StringComparer.Ordinal);

    /// <summary>
    /// The light the band throws down, as a picture centred on the middle of the last <see cref="BandRows"/> rows of its
    /// hull's picture: from each pixel of the band (its pictured colour in the glow's map) light falls straight down,
    /// spreading wider as it goes and fading with distance, against its brightest place and lifted (its square root), so it reads well below the band. Made
    /// once a band (<see cref="BandFans"/>).
    /// </summary>
    /// <param name="map">The glow's map of the picture its hull shows, in which the band is black.</param>
    /// <returns>The picture of the light, made once for each picture of the hull.</returns>
    /// <exception cref="InvalidOperationException">The map shows no band.</exception>
    /// <param name="fanOf">Makes the light of a band lying so, in a map so wide.</param>
    public static ImageTexture BandFan(Texture2D map, Func<List<(int X, int Y)>, int, ImageTexture> fanOf)
    {
        if (BandFans.TryGetValue(map, out ImageTexture? made))
            return made;
        Image image = ContentLibrary.PixelsOf(map);
        image.Convert(Image.Format.Rgba8);
        int mapWidth = image.GetWidth(), mapHeight = image.GetHeight();
        byte[] mapPixels = image.GetData();
        var band = new List<(int X, int Y)>();
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                int at = 4 * (y * mapWidth + x);
                if (mapPixels[at + 3] > 0 && mapPixels[at] == BandPictured.R8 && mapPixels[at + 1] == BandPictured.G8 && mapPixels[at + 2] == BandPictured.B8)
                    band.Add((x, y - (mapHeight - BandRows)));
            }
        }

        if (band.Count == 0)
            throw new InvalidOperationException("The gunship's glow map shows no band of lights to throw light down from.");
        string lies = $"{mapWidth}x{BandRows}:{string.Join(';', band)}";
        if (!FansByBand.TryGetValue(lies, out ImageTexture? fan))
            FansByBand[lies] = fan = fanOf(band, mapWidth);
        return BandFans[map] = fan;
    }

    /// <summary>The light a band of pixels lying in the last <see cref="BandRows"/> rows of a map so wide throws down (<see cref="BandFan"/>).</summary>
    /// <param name="band">Where each of the band's pixels lies in those rows, one at least.</param>
    /// <param name="mapWidth">How many pixels wide the map is.</param>
    /// <returns>The picture of the light.</returns>
    public static ImageTexture FanOf(List<(int X, int Y)> band, int mapWidth)
    {
        // Centred on the middle of those rows: as far above it as below, so the light's middle is theirs.
        int width = mapWidth + 2 * BandSide, half = BandRows / 2 + BandFall, height = 2 * half;
        int left = BandSide, top = half - BandRows / 2;
        // How much each pixel of the band throws on each pixel it falls by and lies across from it, the same for every
        // pixel of the band: worked out once, not again for each (that held the frame 21 ms as the gunship was first
        // seen leaving, #4326).
        var reaches = new int[BandFall];
        var weights = new float[BandFall][];
        for (int fall = 0; fall < BandFall; fall++)
        {
            float spread = 1.5f + fall * BandSpread;
            float fading = MathF.Exp(-fall / BandFade) / spread;
            int reach = reaches[fall] = (int)MathF.Ceiling(spread * 3);
            weights[fall] = new float[2 * reach + 1];
            for (int dx = -reach; dx <= reach; dx++)
            {
                float across = dx / spread;
                weights[fall][dx + reach] = fading * MathF.Exp(-across * across);
            }
        }

        var strength = new float[width * height];
        foreach ((int bx, int by) in band)
        {
            for (int fall = 0; fall < BandFall; fall++)
            {
                int y = top + by + fall;
                int reach = reaches[fall];
                float[] thrown = weights[fall];
                for (int dx = -reach; dx <= reach; dx++)
                {
                    int x = left + bx + dx;
                    if (x < 0 || x >= width)
                        continue;
                    strength[y * width + x] += thrown[dx + reach];
                }
            }
        }

        float brightest = strength.Max();
        var pixels = new byte[strength.Length * 4];
        for (int i = 0; i < strength.Length; i++)
        {
            // Its spread lifted, so the light reads well below the band and not only at it; grey, as clear as bright.
            float s = MathF.Sqrt(strength[i] / brightest);
            byte level = (byte)Math.Clamp(s * 255.0, 0, 255);
            pixels[4 * i] = pixels[4 * i + 1] = pixels[4 * i + 2] = pixels[4 * i + 3] = level;
        }

        return ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.Rgba8, pixels));
    }
}
