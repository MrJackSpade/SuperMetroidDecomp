// Bakes the plume of smoke a big dust cloud is drawn as in Pixel Particles (looks/pixel_bits): the smoke frames of
// benwolfram's pull request #5267 (FireballSprites, its kind Smoke), which #5304 draws a big dust cloud with, worked out
// exactly as that code works them out, number for number, and written as one picture: its three shapes one under another,
// each shape's twelve frames side by side, forty pixels square. The same every time it is run. The game never works them
// out: the mod carries the picture this writes, and its shader recolours the smoke's four shades to the dust's.
//
//   dotnet run Mods/particles/Tools/bake-smoke.cs -- Mods/particles/Release/looks/pixel_bits/smoke.png
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;

return BakeSmoke.Start(args);

/// <summary>Draws the plume's three shapes and writes them as one picture.</summary>
internal static class BakeSmoke
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Bakes it; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The picture to write, alone.</param>
    /// <returns>The program's exit code: 0 when it is written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 1)
                throw new ArgumentException("Give the picture to write, as Mods/particles/Release/looks/pixel_bits/smoke.png.");
            Sheet[] shapes = [.. Enumerable.Range(1, 3).Select(variant => Smoke.Bake(variant * 7 + Smoke.Seed))];
            int size = Smoke.Size, frames = shapes[0].Frames.Length;
            byte[] pixels = new byte[size * frames * size * shapes.Length * 4];
            int stride = size * frames * 4;
            for (int shape = 0; shape < shapes.Length; shape++)
            {
                for (int frame = 0; frame < frames; frame++)
                {
                    byte[] drawn = shapes[shape].Frames[frame].Pixels;
                    for (int y = 0; y < size; y++)
                        Array.Copy(drawn, y * size * 4, pixels, (shape * size + y) * stride + frame * size * 4, size * 4);
                }
            }

            File.WriteAllBytes(args[0], Png.Of(size * frames, size * shapes.Length, pixels));
            Console.WriteLine($"{args[0]}: {shapes.Length} shapes of {frames} frames, {size} pixels square, held {string.Join(" ", shapes[0].Frames.Select(frame => frame.Hold))} updates, risen {shapes[0].Rise} pixels by the last.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }
}

/// <summary>One drawn frame: its pixels, red, green, blue and how much is drawn, a byte each; and how many updates it is held.</summary>
/// <param name="Pixels">Its pixels row by row from the top, four bytes each; one not drawn is nought in all four.</param>
/// <param name="Hold">For how many updates it is shown before the next.</param>
internal sealed record Frame(byte[] Pixels, int Hold);

/// <summary>One shape's frames, square, risen so many pixels by its last.</summary>
/// <param name="Rise">How many pixels higher the plume is drawn within its frame by the last than in the first.</param>
/// <param name="Frames">The frames, in the order they are shown.</param>
internal sealed record Sheet(float Rise, Frame[] Frames);

/// <summary>A colour as bytes, as Godot's <c>Color.Color8</c> gives one.</summary>
/// <param name="R">Its red, from 0 to 255.</param>
/// <param name="G">Its green, from 0 to 255.</param>
/// <param name="B">Its blue, from 0 to 255.</param>
internal readonly record struct Colour8(byte R, byte G, byte B);

/// <summary>
/// The pull request's FireballSprites, its kind Smoke alone: its shape, its seed and its drawing, as that code has them. Where
/// that code works in Godot's colours, this works in the bytes they come to.
/// </summary>
internal static class Smoke
{
    /// <summary>How the plume is drawn there: forty pixels square, reaching twelve, rising sixteen, fire for its first eighth or so, its noise's scale and pull, and how long each frame is held.</summary>
    public const int Size = 40;

    /// <summary>
    /// How many pixels from its middle the plume reaches when full grown, and rises by its last frame; the share of its frames
    /// over which its fire burns down to none; how far through its noise one pixel is; and how far that pulls its edge in and out.
    /// </summary>
    private const float Reach = 12, Rise = 16, StaysFire = 0.12f, Scale = 0.2f, Rough = 0.7f;

    /// <summary>How many updates each frame is shown, and by how many there are, the plume's frames.</summary>
    private static readonly int[] Holds = [2, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 3];

    /// <summary>The seed the plume's three shapes are drawn from, each shape's seed being seven times its number and this.</summary>
    public const int Seed = 5;

    /// <summary>The fire's shades, white-hot to the deep red it dies at.</summary>
    private static readonly Colour8[] Fire =
    [
        new(248, 248, 224), new(248, 224, 112), new(248, 176, 48), new(224, 112, 24), new(168, 56, 16), new(104, 24, 8),
    ];

    /// <summary>The smoke's shades, from its lit side to its dark one: the four the mod's shader recolours to the dust's.</summary>
    private static readonly Colour8[] Shades = [new(168, 152, 136), new(120, 104, 96), new(80, 68, 72), new(56, 48, 56)];

    /// <summary>How fewest pixels a patch of fire is kept at; a smaller one in the smoke is smoke.</summary>
    private const int LeastFire = 6;

    /// <summary>Godot's <c>Mathf.Tau</c>.</summary>
    private const float Tau = 6.2831855f;

    /// <summary>Draws one shape of the plume, its lobes and noise chosen by <paramref name="seed"/>.</summary>
    /// <param name="seed">What tells one shape from another: it places the four lobes and picks the place in the noise.</param>
    public static Sheet Bake(int seed)
    {
        const int s = Size;
        float z0 = seed * 13.7f;
        Func<float> next = Mulberry(seed * 31 + 1);
        float Between(float a, float b) => a + (b - a) * next();
        var lobes = new (float Angle, float Out, float Size)[4];
        for (int i = 0; i < lobes.Length; i++)
        {
            float angle = i / 4f * Tau + Between(-0.6f, 0.6f), away = Between(0.4f, 0.6f);
            lobes[i] = (angle, away, Between(0.5f, 0.68f));
        }

        int count = Holds.Length;
        var frames = new Frame[count];
        var depth = new float[s * s];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            // The smoke swells as it goes, and does not flash.
            float r = Reach * (0.55f + 0.6f * t);
            float cx = s / 2f, cy = s / 2f + Rise / 2 - Rise * t * t;
            float erode = Math.Max(0, t - StaysFire * 0.85f) * 1.15f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = (x - cx) / r, dy = (y - cy) / r * (y > cy ? 1.2f : 0.95f);
                    float from = MathF.Sqrt(dx * dx + dy * dy), body = 1 - from;
                    foreach ((float angle, float away, float size) in lobes)
                    {
                        float lx = dx - MathF.Cos(angle) * away, ly = dy - MathF.Sin(angle) * away * 0.85f;
                        body = Math.Max(body, 1 - MathF.Sqrt(lx * lx + ly * ly) / size);
                    }

                    float n = Noise.Fbm(x * Scale, (y + t * Rise * 2) * Scale, z0 + t * 2.2f) - 0.5f;
                    float v = body + n * Rough * (0.5f + t) - erode;
                    // Late on it tears apart.
                    if (t > 0.45f)
                        v -= (Noise.Of(x * 0.5f, y * 0.5f + t * 6, z0 + t * 4) - 0.5f) * (t - 0.45f) * 1.6f;
                    depth[y * s + x] = v;
                }
            }

            float fireLeft = Math.Clamp(1 - t / StaysFire, 0, 1);
            float At(int x, int y) => x < 0 || y < 0 || x >= s || y >= s ? -0.3f : depth[y * s + x];
            // Each pixel's shade: 0 is empty, 1 up the fire's shades, then the smoke's, two steps of see-through apiece.
            var shade = new int[s * s];
            var heats = new float[s * s];
            float hottest = 0;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float v = depth[y * s + x];
                    if (v <= 0)
                        continue;
                    // Lit from the upper left: an edge facing it is lighter, one facing away darker.
                    float lit = (At(x - 1, y - 1) <= 0 ? 0.25f : 0) - (At(x + 2, y + 2) <= 0 ? 0.2f : 0) + (v - At(x + 2, y + 2)) * 0.8f;
                    const float flash = 0;
                    float heat = v * 2.4f * (0.3f + 0.9f * fireLeft) + fireLeft * fireLeft * 0.45f - (1 - fireLeft) * 0.5f + lit * 0.6f + flash * 0.3f;
                    if (heat > 0.1f)
                    {
                        heats[y * s + x] = heat;
                        hottest = Math.Max(hottest, heat);
                        shade[y * s + x] = 1;
                    }
                    else
                    {
                        float light = Math.Clamp(0.5f + lit * 1.4f + v * 0.6f - t * 0.25f, 0, 0.999f);
                        shade[y * s + x] = SmokeShade(Math.Clamp((int)MathF.Floor((1 - light) * Shades.Length), 0, Shades.Length - 1), v > 0.16f);
                    }
                }
            }

            // Its fire is shaded against the heat its hottest tenth reaches, the hottest shade it may reach falling a step at a
            // time as its fire burns down.
            float[] hot = [.. heats.Where(heat => heat > 0)];
            if (hot.Length > 0)
            {
                Array.Sort(hot);
                hottest = hot[(int)(hot.Length * 0.9f)];
            }

            int brightest = Math.Clamp((int)MathF.Floor((1 - fireLeft) * 3), 0, 2);
            for (int at = 0; at < shade.Length; at++)
            {
                if (shade[at] == 1)
                    shade[at] = 1 + brightest + Math.Clamp((int)MathF.Floor((1 - Math.Min(1, heats[at] / hottest)) / 0.24f), 0, Fire.Length - 1 - brightest);
            }

            Tidy(shade, s);
            SmokeOverSpecks(shade, s);
            Rim(shade, s);

            float fades = 1 - Math.Max(0, t - 0.7f) * 1.5f;
            byte[] pixels = new byte[s * s * 4];
            for (int at = 0; at < shade.Length; at++)
            {
                int k = shade[at];
                if (k == 0)
                    continue;
                Colour8 colour;
                byte alpha;
                if (k <= Fire.Length)
                {
                    colour = Fire[k - 1];
                    alpha = 255;
                }
                else
                {
                    int smoke = k - Fire.Length - 1;
                    colour = Shades[smoke / 2];
                    // As Godot's Color8 alpha is written: how much is drawn, as a share, made a byte again.
                    float share = MathF.Round((smoke % 2 == 0 ? 220 : 130) * fades) / 255f;
                    alpha = (byte)(int)Math.Round(share * 255.0f);
                }

                pixels[at * 4] = colour.R;
                pixels[at * 4 + 1] = colour.G;
                pixels[at * 4 + 2] = colour.B;
                pixels[at * 4 + 3] = alpha;
            }

            frames[i] = new Frame(pixels, Holds[i]);
        }

        return new Sheet(Rise, frames);
    }

    /// <summary>The number a pixel of smoke has among a frame's shades: after nothing's and the fire's, two for each shade of smoke.</summary>
    /// <param name="shade">Which of the smoke's shades it is, from 0 for the lightest.</param>
    /// <param name="thick">Whether it is drawn nearly solid, and not half seen through.</param>
    private static int SmokeShade(int shade, bool thick) => 1 + Fire.Length + shade * 2 + (thick ? 0 : 1);

    /// <summary>Whether a pixel of a frame is fire, and neither smoke nor empty.</summary>
    /// <param name="shade">Its number among the frame's shades.</param>
    private static bool Burns(int shade) => shade > 0 && shade <= Fire.Length;

    /// <summary>Turns each patch of fire smaller than <see cref="LeastFire"/> pixels to smoke: a fleck alone reads as noise.</summary>
    /// <param name="shade">The number of each of the frame's pixels' shades, row by row; changed in place, to the smoke's darkest.</param>
    /// <param name="s">How many pixels the frame is across, and down.</param>
    private static void SmokeOverSpecks(int[] shade, int s)
    {
        var seen = new bool[shade.Length];
        var patch = new List<int>();
        var waiting = new Stack<int>();
        for (int start = 0; start < shade.Length; start++)
        {
            if (seen[start] || !Burns(shade[start]))
                continue;
            patch.Clear();
            waiting.Push(start);
            seen[start] = true;
            while (waiting.Count > 0)
            {
                int at = waiting.Pop();
                patch.Add(at);
                int x = at % s, y = at / s;
                foreach ((int nx, int ny) in new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
                {
                    int beside = ny * s + nx;
                    if (nx >= 0 && ny >= 0 && nx < s && ny < s && !seen[beside] && Burns(shade[beside]))
                    {
                        seen[beside] = true;
                        waiting.Push(beside);
                    }
                }
            }

            if (patch.Count < LeastFire)
                foreach (int at in patch)
                    shade[at] = SmokeShade(Shades.Length - 1, thick: true);
        }
    }

    /// <summary>
    /// Gives each pixel with fewer than two of its eight neighbours in its shade the shade most of them hold, or none if most
    /// are empty: the stray pixels a pixel artist would clean up. Twice, as the first pass leaves a few new strays.
    /// </summary>
    /// <param name="shade">The number of each of the frame's pixels' shades, row by row; changed in place.</param>
    /// <param name="s">How many pixels the frame is across, and down; what is outside it counts as empty.</param>
    private static void Tidy(int[] shade, int s)
    {
        var counts = new int[1 + Fire.Length + Shades.Length * 2];
        for (int pass = 0; pass < 2; pass++)
        {
            int[] was = (int[])shade.Clone();
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    int own = was[y * s + x];
                    Array.Clear(counts);
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            if ((dx | dy) != 0)
                                counts[x + dx < 0 || y + dy < 0 || x + dx >= s || y + dy >= s ? 0 : was[(y + dy) * s + x + dx]]++;
                    if (counts[own] >= 2)
                        continue;
                    int most = 0;
                    for (int k = 1; k < counts.Length; k++)
                        if (counts[k] > counts[most])
                            most = k;
                    shade[y * s + x] = most;
                }
            }
        }
    }

    /// <summary>Darkens the fire's outermost pixels, those beside a pixel not burning, to its deep red: a one-pixel rim.</summary>
    /// <param name="shade">The number of each of the frame's pixels' shades, row by row; changed in place.</param>
    /// <param name="s">How many pixels the frame is across, and down; what is outside it does not burn.</param>
    private static void Rim(int[] shade, int s)
    {
        int[] was = (int[])shade.Clone();
        bool Out(int x, int y) => x < 0 || y < 0 || x >= s || y >= s || !Burns(was[y * s + x]);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
                if (Burns(was[y * s + x]) && (Out(x - 1, y) || Out(x + 1, y) || Out(x, y - 1) || Out(x, y + 1)))
                    shade[y * s + x] = Fire.Length;
    }

    /// <summary>A small seeded chance, from 0 up to 1 (Mulberry32), the same for a seed on every machine.</summary>
    /// <param name="seed">Where its run of numbers starts.</param>
    /// <returns>What gives the run's next number each time it is called.</returns>
    private static Func<float> Mulberry(int seed)
    {
        uint a = unchecked((uint)seed);
        return () =>
        {
            unchecked
            {
                a += 0x6D2B79F5u;
                uint t = (a ^ (a >> 15)) * (a | 1);
                t ^= t + (t ^ (t >> 7)) * (t | 61);
                return (float)((t ^ (t >> 14)) / 4294967296.0);
            }
        };
    }
}

/// <summary>The pull request's ExplosionNoise: smooth value noise on a whole-number hash in three dimensions, from 0 to 1.</summary>
internal static class Noise
{
    /// <summary>Three octaves of the noise at (<paramref name="x"/>, <paramref name="y"/>, <paramref name="z"/>), from 0 to 1.</summary>
    /// <param name="x">How far across, in cells of the coarsest octave's hash.</param>
    /// <param name="y">How far down, in the same.</param>
    /// <param name="z">How far through it, in the same, by which it changes over time and between seeds.</param>
    public static float Fbm(float x, float y, float z) =>
        Of(x, y, z) * 0.57f + Of(x * 2.1f, y * 2.1f, z * 1.7f + 9) * 0.29f + Of(x * 4.3f, y * 4.3f, z * 2.3f + 19) * 0.14f;

    /// <summary>The noise at (<paramref name="x"/>, <paramref name="y"/>, <paramref name="z"/>), from 0 to 1.</summary>
    /// <param name="x">How far across, in cells of the hash: whole numbers are its own values, and those between are blended.</param>
    /// <param name="y">How far down, in the same.</param>
    /// <param name="z">How far through it, in the same.</param>
    public static float Of(float x, float y, float z)
    {
        float fx = MathF.Floor(x), fy = MathF.Floor(y), fz = MathF.Floor(z);
        int ix = (int)fx, iy = (int)fy, iz = (int)fz;
        float tx = Smooth(x - fx), ty = Smooth(y - fy), tz = Smooth(z - fz);
        float Plane(int k) =>
            Lerp(Lerp(Hash(ix, iy, iz + k), Hash(ix + 1, iy, iz + k), tx), Lerp(Hash(ix, iy + 1, iz + k), Hash(ix + 1, iy + 1, iz + k), tx), ty);
        return Lerp(Plane(0), Plane(1), tz);
    }

    /// <summary>A share eased at both its ends, so that the noise bends and does not crease at each cell's edge.</summary>
    /// <param name="t">How far across a cell, from 0 to 1.</param>
    private static float Smooth(float t) => t * t * (3 - 2 * t);

    /// <summary>The value so far from one to another.</summary>
    /// <param name="a">The value at 0.</param>
    /// <param name="b">The value at 1.</param>
    /// <param name="t">How far from the first to the second, from 0 to 1.</param>
    private static float Lerp(float a, float b, float t) => a + (b - a) * t;

    /// <summary>The value the noise has at a corner of its cells, from 0 to 1, always the same for the same corner.</summary>
    /// <param name="x">The corner's cell across.</param>
    /// <param name="y">The corner's cell down.</param>
    /// <param name="z">The corner's cell through.</param>
    private static float Hash(int x, int y, int z)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 1440662683u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h ^ (h >> 16)) / 4294967296f;
        }
    }
}

/// <summary>A PNG of red, green, blue and how much is drawn, a byte each, every row unfiltered: the same bytes for the same pixels.</summary>
internal static class Png
{
    /// <summary>The whole file of a picture.</summary>
    /// <param name="width">How many pixels it is across.</param>
    /// <param name="height">How many pixels it is down.</param>
    /// <param name="pixels">Its pixels row by row from the top, four bytes each.</param>
    /// <exception cref="ArgumentException">There are not four bytes for each pixel.</exception>
    public static byte[] Of(int width, int height, byte[] pixels)
    {
        if (pixels.Length != width * height * 4)
            throw new ArgumentException($"A picture {width} by {height} has {width * height * 4} bytes, not {pixels.Length}.");
        using var file = new MemoryStream();
        file.Write([0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A]);
        var header = new byte[13];
        WriteBigEndian(header, 0, (uint)width);
        WriteBigEndian(header, 4, (uint)height);
        header[8] = 8;
        header[9] = 6;
        Chunk(file, "IHDR", header);
        using var packed = new MemoryStream();
        using (var zlib = new ZLibStream(packed, CompressionLevel.SmallestSize, leaveOpen: true))
        {
            for (int y = 0; y < height; y++)
            {
                zlib.WriteByte(0);
                zlib.Write(pixels, y * width * 4, width * 4);
            }
        }

        Chunk(file, "IDAT", packed.ToArray());
        Chunk(file, "IEND", []);
        return file.ToArray();
    }

    /// <summary>Writes one chunk as a PNG has them: its length, its kind, its data and the check of those last two.</summary>
    /// <param name="file">The picture's file, written to at its end.</param>
    /// <param name="kind">The chunk's four letters, as "IDAT".</param>
    /// <param name="data">What it holds; empty for the one that ends the file.</param>
    private static void Chunk(Stream file, string kind, byte[] data)
    {
        var length = new byte[4];
        WriteBigEndian(length, 0, (uint)data.Length);
        file.Write(length);
        byte[] named = [.. Encoding.ASCII.GetBytes(kind), .. data];
        file.Write(named);
        var crc = new byte[4];
        WriteBigEndian(crc, 0, Crc(named));
        file.Write(crc);
    }

    /// <summary>Writes a number as four bytes, its highest first, as a PNG has its numbers.</summary>
    /// <param name="into">The bytes written among.</param>
    /// <param name="at">Where the first of the four goes.</param>
    /// <param name="value">The number written.</param>
    private static void WriteBigEndian(byte[] into, int at, uint value)
    {
        into[at] = (byte)(value >> 24);
        into[at + 1] = (byte)(value >> 16);
        into[at + 2] = (byte)(value >> 8);
        into[at + 3] = (byte)value;
    }

    /// <summary>The check a PNG ends each chunk with, its CRC-32.</summary>
    /// <param name="bytes">The chunk's kind and data, without its length.</param>
    private static uint Crc(byte[] bytes)
    {
        uint crc = 0xFFFFFFFFu;
        foreach (byte b in bytes)
        {
            crc ^= b;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? 0xEDB88320u ^ (crc >> 1) : crc >> 1;
        }

        return crc ^ 0xFFFFFFFFu;
    }
}
