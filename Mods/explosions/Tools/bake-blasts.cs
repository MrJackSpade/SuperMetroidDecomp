// Bakes the pictures the blasts of Explosions (looks/blasts) are drawn from: the drawn frames of benwolfram's pull request
// #5267, worked out exactly as that code works them out, number for number, and written as pictures the mod carries. The same
// every time it is run. The game never works them out.
//
// - fireball.png, big.png, small.png, smoke.png: the frames of the pull request's FireballSprites, one picture a kind (a
//   missile's fireball, a super missile's bigger one, a small one, and a plume of smoke): its three shapes one under another,
//   each as it is and then mirrored left to right, each shape's frames side by side, as many pixels square as the kind is.
// - energy.png: the frames of the pull request's EnergyBurst, a burst of a beam's energy, thirty-two pixels square, one for
//   each update of its life from nought to twelve side by side, as it is drawn and then, under them, as it is drawn while
//   SOFT FLASHES are on. Each pixel holds which of the burst's five steps of colour it is drawn in, as its red: nought for
//   white, then 50, 100, 150 and 200 for the steps down to its darkest, which the look's shader makes the burst's own.
// - sheets.luau: how each kind's frames are held, how many of each frame's pixels burn, and how far each kind rises, for the
//   look's code.
//
//   dotnet run Mods/explosions/Tools/bake-blasts.cs -- Mods/explosions/Release/looks/blasts
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;

return BakeBlasts.Start(args);

/// <summary>Writes every picture of the blasts, and how their frames are held, into the look's folder.</summary>
internal static class BakeBlasts
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Bakes it all; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The look's folder alone, which must be there already.</param>
    /// <returns>The program's exit code: 0 when all is written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 1)
                throw new ArgumentException("Give the look's folder to write into, as Mods/explosions/Release/looks/blasts.");
            string folder = args[0];
            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException($"{folder} is no folder.");
            var lua = new StringBuilder();
            lua.Append("""
                --!strict
                -- How the frames of the blasts' pictures are held, baked by the mod's tool (Tools/bake-blasts.cs) from the pull request's
                -- FireballSprites: for each kind, how many pixels square its frames are, how far it rises by its last, how many updates each
                -- frame is held, and how many of each frame's pixels burn, for each of its three shapes. Written by the tool: not by hand.
                return {

                """);
            foreach ((string name, Fireballs.Kind kind) in new[] { ("fireball", Fireballs.Kind.Fireball), ("big", Fireballs.Kind.Big), ("small", Fireballs.Kind.Small), ("smoke", Fireballs.Kind.Smoke) })
            {
                Sheet[] shapes = Fireballs.Of(kind);
                int size = shapes[0].Size, frames = shapes[0].Frames.Length;
                // Each shape as it is, then mirrored, one under another.
                byte[] pixels = new byte[size * frames * size * shapes.Length * 2 * 4];
                int stride = size * frames * 4;
                for (int shape = 0; shape < shapes.Length; shape++)
                {
                    for (int frame = 0; frame < frames; frame++)
                    {
                        byte[] drawn = shapes[shape].Frames[frame].Pixels;
                        for (int y = 0; y < size; y++)
                        {
                            for (int x = 0; x < size; x++)
                            {
                                int from = (y * size + x) * 4;
                                Array.Copy(drawn, from, pixels, (shape * 2 * size + y) * stride + (frame * size + x) * 4, 4);
                                Array.Copy(drawn, from, pixels, ((shape * 2 + 1) * size + y) * stride + (frame * size + size - 1 - x) * 4, 4);
                            }
                        }
                    }
                }

                string file = Path.Combine(folder, name + ".png");
                File.WriteAllBytes(file, Png.Of(size * frames, size * shapes.Length * 2, pixels));
                Console.WriteLine($"{file}: {shapes.Length} shapes of {frames} frames, each mirrored under it, {size} pixels square.");
                lua.Append(CultureInfo.InvariantCulture, $"\t{name} = {{ size = {size}, rise = {shapes[0].Rise.ToString(CultureInfo.InvariantCulture)}, holds = {{ {string.Join(", ", shapes[0].Frames.Select(frame => frame.Hold))} }},\n");
                lua.Append("\t\tfire = { ");
                lua.Append(string.Join(", ", shapes.Select(shape => "{ " + string.Join(", ", shape.Frames.Select(frame => frame.Fire)) + " }")));
                lua.Append(" } },\n");
            }

            lua.Append("}\n");
            File.WriteAllText(Path.Combine(folder, "sheets.luau"), lua.ToString().ReplaceLineEndings("\n"), new UTF8Encoding(false));

            string energy = Path.Combine(folder, "energy.png");
            File.WriteAllBytes(energy, Png.Of(Energy.Size * (Energy.Lasts + 1), Energy.Size * 2, Energy.Bake()));
            Console.WriteLine($"{energy}: {Energy.Lasts + 1} frames, {Energy.Size} pixels square, and those of SOFT FLASHES under them.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }
}

/// <summary>One drawn frame: its pixels, red, green, blue and how much is drawn, a byte each; how many updates it is held; and how many of its pixels burn.</summary>
/// <param name="Pixels">Its pixels row by row from the top, four bytes each; one not drawn is nought in all four.</param>
/// <param name="Hold">For how many updates it is shown before the next.</param>
/// <param name="Fire">How many of its pixels are in one of the fire's shades and not the smoke's.</param>
internal sealed record Frame(byte[] Pixels, int Hold, int Fire);

/// <summary>One shape's frames, square, <paramref name="Size"/> pixels across, risen <paramref name="Rise"/> pixels by its last.</summary>
/// <param name="Size">How many pixels each frame is across, and down.</param>
/// <param name="Rise">How many pixels higher the blast is drawn within its frame by the last than in the first.</param>
/// <param name="Frames">The frames, in the order they are shown.</param>
internal sealed record Sheet(int Size, float Rise, Frame[] Frames);

/// <summary>A colour as bytes, as Godot's <c>Color.Color8</c> gives one.</summary>
/// <param name="R">Its red, from 0 to 255.</param>
/// <param name="G">Its green, from 0 to 255.</param>
/// <param name="B">Its blue, from 0 to 255.</param>
internal readonly record struct Colour8(byte R, byte G, byte B);

/// <summary>
/// The pull request's FireballSprites: its kinds, their shapes and seeds, and their drawing, as that code has them. Where that
/// code works in Godot's colours, this works in the bytes they come to.
/// </summary>
internal static class Fireballs
{
    /// <summary>What a sheet draws.</summary>
    public enum Kind
    {
        /// <summary>A missile's fireball, 56 pixels square, written as <c>fireball.png</c>.</summary>
        Fireball,

        /// <summary>A super missile's bigger one, 76 pixels square, written as <c>big.png</c>.</summary>
        Big,

        /// <summary>A small one, 36 pixels square, written as <c>small.png</c>.</summary>
        Small,

        /// <summary>A plume of smoke that swells as it rises and does not flash, 40 pixels square, written as <c>smoke.png</c>.</summary>
        Smoke
    }

    /// <summary>The fire's shades, white-hot to the deep red it dies at.</summary>
    private static readonly Colour8[] Fire =
    [
        new(248, 248, 224), new(248, 224, 112), new(248, 176, 48), new(224, 112, 24), new(168, 56, 16), new(104, 24, 8),
    ];

    /// <summary>The smoke's shades, a warm brown-grey from its lit side to its dark one.</summary>
    private static readonly Colour8[] Smoke = [new(168, 152, 136), new(120, 104, 96), new(80, 68, 72), new(56, 48, 56)];

    /// <summary>How fewest pixels a patch of fire is kept at; a smaller one in the smoke is smoke.</summary>
    private const int LeastFire = 6;

    /// <summary>Godot's <c>Mathf.Tau</c>.</summary>
    private const float Tau = 6.2831855f;

    /// <summary>How a kind is drawn: its size, reach, rise, how long it stays fire, its noise's scale and pull, and its holds.</summary>
    /// <param name="Size">How many pixels its frames are across, and down.</param>
    /// <param name="Reach">How many pixels from its middle it reaches when full grown, before its noise.</param>
    /// <param name="Rise">How many pixels it rises from its first frame to its last.</param>
    /// <param name="StaysFire">The share of its frames, from 0 to 1, over which its fire burns down to none.</param>
    /// <param name="Scale">How far through its noise one pixel is: greater is finer.</param>
    /// <param name="Rough">How far its noise pulls its edge in and out.</param>
    /// <param name="Holds">How many updates each of its frames is shown, and by how many there are, its frames.</param>
    /// <param name="Flashes">Whether its first two frames are drawn as a flash with points.</param>
    /// <param name="Swells">Whether it grows evenly from over half its reach to past it; otherwise it bursts out from less than a third and slows.</param>
    private sealed record Shape(int Size, float Reach, float Rise, float StaysFire, float Scale, float Rough, int[] Holds, bool Flashes, bool Swells);

    /// <summary>How each kind is drawn, and the number its three shapes' seeds are made with.</summary>
    private static readonly Dictionary<Kind, (Shape Shape, int Seed)> Shapes = new()
    {
        [Kind.Fireball] = (new Shape(56, 19, 8, 0.6f, 0.15f, 0.62f, [1, 2, 2, 2, 3, 3, 3, 3, 3, 3, 3], Flashes: true, Swells: false), 8),
        [Kind.Big] = (new Shape(76, 28, 12, 0.62f, 0.1f, 0.62f, [1, 2, 2, 3, 3, 3, 3, 3, 3, 3, 3, 4], Flashes: true, Swells: false), 3),
        [Kind.Small] = (new Shape(36, 11, 5, 0.55f, 0.2f, 0.62f, [1, 2, 2, 2, 3, 3, 3, 3, 3], Flashes: true, Swells: false), 11),
        [Kind.Smoke] = (new Shape(40, 12, 16, 0.12f, 0.2f, 0.7f, [2, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 3], Flashes: false, Swells: true), 5),
    };

    /// <summary>The three shapes of <paramref name="kind"/>, each shape's seed seven times its number and the kind's.</summary>
    /// <param name="kind">What the sheets draw, which gives their size, holds and seeds.</param>
    public static Sheet[] Of(Kind kind)
    {
        (Shape shape, int seed) = Shapes[kind];
        return [.. Enumerable.Range(1, 3).Select(variant => Bake(shape, variant * 7 + seed))];
    }

    /// <summary>Draws one shape of <paramref name="shape"/>, its lobes and noise chosen by <paramref name="seed"/>.</summary>
    /// <param name="shape">How the kind is drawn, the same for all three of its shapes.</param>
    /// <param name="seed">What tells one shape from another: it places the four lobes, turns the flash's points and picks the place in the noise.</param>
    private static Sheet Bake(Shape shape, int seed)
    {
        int s = shape.Size;
        float z0 = seed * 13.7f;
        Func<float> next = Mulberry(seed * 31 + 1);
        float Between(float a, float b) => a + (b - a) * next();
        var lobes = new (float Angle, float Out, float Size)[4];
        for (int i = 0; i < lobes.Length; i++)
        {
            float angle = i / 4f * Tau + Between(-0.6f, 0.6f), away = Between(0.4f, 0.6f);
            lobes[i] = (angle, away, Between(0.5f, 0.68f));
        }

        int count = shape.Holds.Length;
        var frames = new Frame[count];
        var depth = new float[s * s];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            float r = shape.Reach * (shape.Swells ? 0.55f + 0.6f * t : 0.3f + 0.7f * (1 - (1 - t) * (1 - t) * (1 - t)));
            float cx = s / 2f, cy = s / 2f + shape.Rise / 2 - shape.Rise * t * t;
            float erode = Math.Max(0, t - shape.StaysFire * 0.85f) * 1.15f;
            float flash = shape.Flashes && i < 2 ? (i == 0 ? 1 : 0.5f) : 0;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = (x - cx) / r, dy = (y - cy) / r * (y > cy ? 1.2f : 0.95f);
                    float from = MathF.Sqrt(dx * dx + dy * dy), body = 1 - from;
                    if (flash > 0)
                        body = 1 - from / (0.6f + 0.6f * flash * MathF.Pow(MathF.Abs(MathF.Cos(MathF.Atan2(dy, dx) * 3.5f + seed)), 4));
                    else
                    {
                        foreach ((float angle, float away, float size) in lobes)
                        {
                            float lx = dx - MathF.Cos(angle) * away, ly = dy - MathF.Sin(angle) * away * 0.85f;
                            body = Math.Max(body, 1 - MathF.Sqrt(lx * lx + ly * ly) / size);
                        }
                    }

                    float n = Noise.Fbm(x * shape.Scale, (y + t * shape.Rise * 2) * shape.Scale, z0 + t * 2.2f) - 0.5f;
                    float v = body + n * shape.Rough * (0.5f + t) - erode;
                    // Late on it tears apart.
                    if (t > 0.45f)
                        v -= (Noise.Of(x * 0.5f, y * 0.5f + t * 6, z0 + t * 4) - 0.5f) * (t - 0.45f) * 1.6f;
                    depth[y * s + x] = v;
                }
            }

            float fireLeft = Math.Clamp(1 - t / shape.StaysFire, 0, 1);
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
                        shade[y * s + x] = SmokeShade(Math.Clamp((int)MathF.Floor((1 - light) * Smoke.Length), 0, Smoke.Length - 1), v > 0.16f);
                    }
                }
            }

            // Its fire is shaded against the heat its hottest tenth reaches, the hottest shade it may reach falling a step at a
            // time as its fire burns down, white only early on.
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
            int burning = 0;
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
                    burning++;
                }
                else
                {
                    int smoke = k - Fire.Length - 1;
                    colour = Smoke[smoke / 2];
                    // As Godot's Color8 alpha is written: how much is drawn, as a share, made a byte again.
                    float share = MathF.Round((smoke % 2 == 0 ? 220 : 130) * fades) / 255f;
                    alpha = (byte)(int)Math.Round(share * 255.0f);
                }

                pixels[at * 4] = colour.R;
                pixels[at * 4 + 1] = colour.G;
                pixels[at * 4 + 2] = colour.B;
                pixels[at * 4 + 3] = alpha;
            }

            frames[i] = new Frame(pixels, shape.Holds[i], burning);
        }

        return new Sheet(s, shape.Rise, frames);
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
                    shade[at] = SmokeShade(Smoke.Length - 1, thick: true);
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
        var counts = new int[1 + Fire.Length + Smoke.Length * 2];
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

/// <summary>
/// The pull request's EnergyBurst, drawn for each update of its life as that code draws it on its canvas, each pixel holding
/// which of the burst's steps of colour it is drawn in: 0 white, 1 halfway from white to the burst's colour, 2 its colour, 3
/// and 4 its colour darkened. Where a later pixel is put over an earlier, it is drawn in the later's step, as there.
/// </summary>
internal static class Energy
{
    /// <summary>Its canvas's size, how many updates it lasts, how far its ring widens, and how far its glint reaches.</summary>
    public const int Size = 32, Lasts = 12;

    /// <summary>How many pixels from its middle its ring is at its last update, and the arms of its first update's glint reach.</summary>
    private const int RingReach = 9, GlintReach = 5;

    /// <summary>How many steps of colour it has.</summary>
    private const int Steps = 5;

    /// <summary>Its frames, from update nought to its last, side by side; those drawn with flashing reduced under them.</summary>
    public static byte[] Bake()
    {
        int width = Size * (Lasts + 1);
        byte[] pixels = new byte[width * Size * 2 * 4];
        for (int steady = 0; steady < 2; steady++)
        {
            for (int age = 0; age <= Lasts; age++)
            {
                int left = age * Size, top = steady * Size;
                void Put(int x, int y, int step)
                {
                    if (x < 0 || y < 0 || x >= Size || y >= Size)
                        return;
                    int at = ((top + y) * width + left + x) * 4;
                    pixels[at] = (byte)(step * 50);
                    pixels[at + 3] = 255;
                }

                Draw(age, steady == 1, Put);
            }
        }

        return pixels;
    }

    /// <summary>Draws it <paramref name="age"/> updates in by <paramref name="put"/>, as the pull request's <c>Show</c> does.</summary>
    /// <param name="age">How many updates old it is, from 0, its glint, to <see cref="Lasts"/>.</param>
    /// <param name="steady">Whether flashing is reduced: its glint and its core are then a step darker, and never white.</param>
    /// <param name="put">Draws a pixel, by its column and row in the frame, in a step of colour from 0 to 4.</param>
    private static void Draw(int age, bool steady, Action<int, int, int> put)
    {
        float t = age / (float)Lasts;
        const int cx = Size / 2, cy = Size / 2;
        if (age == 0)
        {
            // The glint: a cross that thins to its tips, white, or its colour with flashing reduced.
            int glint = steady ? 1 : 0;
            put(cx, cy, glint);
            for (int i = 1; i <= GlintReach; i++)
            {
                int tip = i < GlintReach - 1 ? glint : 2;
                put(cx + i, cy, tip);
                put(cx - i, cy, tip);
                put(cx, cy + i, tip);
                put(cx, cy - i, tip);
            }

            put(cx + 1, cy + 1, 1);
            put(cx - 1, cy + 1, 1);
            put(cx + 1, cy - 1, 1);
            put(cx - 1, cy - 1, 1);
            return;
        }

        // The ring widens fast then slows, a pixel wide and broken as it thins; the core shrinks away within it.
        float ring = 2 + (RingReach - 2) * (1 - (1 - t) * (1 - t));
        int shade = Math.Min(Steps - 1, 1 + (int)(t * (Steps - 1)));
        float core = 3 * (1 - t * 1.6f);
        for (int y = -RingReach - 1; y <= RingReach + 1; y++)
        {
            for (int x = -RingReach - 1; x <= RingReach + 1; x++)
            {
                float d = MathF.Sqrt(x * x + y * y);
                if (core > 0 && d <= core)
                    put(cx + x, cy + y, Math.Min(Steps - 1, (int)(d / core * 2) + (steady ? 1 : 0)));
                else if (MathF.Abs(d - ring) < 0.6f && (t < 0.5f || ((x * 7 + y * 13) & 3) != 0))
                    put(cx + x, cy + y, shade);
            }
        }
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
