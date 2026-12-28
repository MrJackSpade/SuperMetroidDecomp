// Bakes how the water rushing into Maridia's burst glass tube moves, for Pixel Effects' option Tube Inrush Physics to carry
// Samus by (tube_water.luau): benwolfram's pull request #5266 works that water and its air out as a small fluid simulation
// (its TubeFlow), a pixel a cell, from a chance seeded at 4417, and the mod's look of the liquids draws the same as passes on
// the graphics card, whose answers no rule of play may hang on. So this works it out here, step for step as the pull request
// does, and writes what each stretch of water ten pixels a side does on every fourth update. It comes out the same every time
// it is run. The game never works it out.
//
//   dotnet run Mods/pixel_effects/Tools/bake-glass-tube-flow.cs -- Mods/pixel_effects/Release/options/tube_inrush/code/tube_water.luau
using System.Runtime.InteropServices;
using System.Text;

return BakeGlassTubeFlow.Start(args);

/// <summary>Plays the tube's burst and writes how its water moves.</summary>
internal static class BakeGlassTubeFlow
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>How much of the room is worked out, in its pixels: the tube's inside and 52 rows over it.</summary>
    private const int Width = 148, Height = 131, Above = 52;

    /// <summary>For how many updates, how many of them apart it is written, and how many pixels a side each stretch of it written is.</summary>
    private const int Updates = 96, Every = 4, Cell = 10;

    /// <summary>Bakes it; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The <c>tube_water.luau</c> to write, alone.</param>
    /// <returns>The program's exit code: 0 when it is written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 1)
                throw new ArgumentException("Give the tube_water.luau to write.");
            var lua = new StringBuilder("""
                --!strict
                -- How the water rushing into Maridia's burst glass tube moves, as Pixel Effects draws it: a line for every fourth update
                -- from the burst, each the room from 52, 293 in cells of 10 pixels, 15 across and 14 down, a row after another. A cell is
                -- three numbers of two hexadecimal digits: how much of it is air, of 255; and its flow across and down, in twelfths of a
                -- pixel an update over 128. Baked by the mod's tool (Tools/bake-glass-tube-flow.cs): not written by hand.
                return {

                """);
            var flow = new TubeFlow(Width, Height, Above);
            flow.Break(new Random(4417));
            Write(lua, flow);
            for (int update = 1; update <= Updates; update++)
            {
                flow.Buoyancy = Math.Min(1.6f, 0.5f + 0.035f * Math.Max(0, update - 35));
                flow.Since = update;
                flow.Step(0.5f);
                flow.Step(0.5f);
                Drain(flow, update);
                if (update % Every == 0)
                    Write(lua, flow);
            }

            lua.Append("}\n");
            File.WriteAllText(args[0], lua.ToString().Replace("\r\n", "\n", StringComparison.Ordinal), new UTF8Encoding(false));
            Console.WriteLine($"{args[0]}: {Updates / Every + 1} updates of the water");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Takes out the last of the air as the burst comes to its end, as the pull request breaks it up into bubbles.</summary>
    /// <param name="flow">The water and air.</param>
    /// <param name="update">How many updates on from the burst it is.</param>
    private static void Drain(TubeFlow flow, int update)
    {
        if (update <= 70)
            return;
        float on = Math.Clamp((update - 70) / 22f, 0, 1), share = update >= 92 ? 1 : 0.03f + 0.25f * on * on;
        for (int cell = 0; cell < flow.Air.Length; cell++)
            if (flow.Air[cell] >= 0.02f)
                flow.Air[cell] -= flow.Air[cell] * share;
    }

    /// <summary>Writes the water as it is, a line of the file.</summary>
    /// <param name="lua">The file so far.</param>
    /// <param name="flow">The water and air.</param>
    private static void Write(StringBuilder lua, TubeFlow flow)
    {
        lua.Append("\t\"");
        for (int top = 0; top < Height; top += Cell)
        {
            for (int left = 0; left < Width; left += Cell)
            {
                float air = 0, across = 0, down = 0;
                int cells = 0;
                for (int j = top; j < Math.Min(Height, top + Cell); j++)
                {
                    for (int i = left; i < Math.Min(Width, left + Cell); i++, cells++)
                    {
                        (float x, float y) = flow.FlowAt(i + 0.5f, j + 0.5f);
                        (air, across, down) = (air + flow.Air[i + j * Width], across + x, down + y);
                    }
                }

                lua.Append($"{Byte(255 * air / cells):x2}{Byte(128 + 12 * across / cells):x2}{Byte(128 + 12 * down / cells):x2}");
            }
        }

        lua.Append("\",\n");
    }

    /// <summary>A number as a byte holds it, the nearest whole one.</summary>
    /// <param name="number">The number.</param>
    private static int Byte(float number) => (int)Math.Clamp(MathF.Round(number), 0, 255);
}

/// <summary>
/// The water and the air in the broken glass tube, a small fluid simulation a pixel a cell (stable fluids on a staggered grid).
/// The air is light and the water heavy; the tube is open at its top where the glass was, with deep water above, and walled at
/// its ends, and the sea under it wells up through its floor.
/// </summary>
/// <param name="w">How many cells it is across.</param>
/// <param name="h">How many it is down.</param>
/// <param name="open">How many rows over the tube are open water, open at their sides too, for the air to rise through.</param>
internal sealed class TubeFlow(int w, int h, int open)
{
    /// <summary>How many cells it is across and down, and how many rows of them are over the tube.</summary>
    private readonly int W = w, H = h, Open = open;

    /// <summary>How much of each cell is air, 1 all air; above the tube is all water.</summary>
    public float[] Air = [.. Enumerable.Range(0, w * h).Select(cell => cell >= open * w ? 1f : 0f)];

    /// <summary>
    /// How fast the sea under the tube wells up through its floor at the most, in pixels an update, and for how many updates; and
    /// how many rows of it are up already as the tube bursts. The look's pass flow has the same.
    /// </summary>
    private const float Wells = 1.1f, WellsFor = 30, Welled = 7;

    /// <summary>How many updates after the burst it is.</summary>
    public float Since;

    /// <summary>How hard air rises, and how much of the water's curling is kept up.</summary>
    public float Buoyancy = 0.5f, Swirl = 0.3f;

    /// <summary>The speed across and down between the cells, and what the next is worked out in.</summary>
    private float[] _u = new float[(w + 1) * h], _v = new float[w * (h + 1)], _u2 = new float[(w + 1) * h], _v2 = new float[w * (h + 1)];

    /// <summary>What the next of the air is worked out in.</summary>
    private float[] _air2 = new float[w * h], _air3 = new float[w * h];

    /// <summary>The pressure, the water's curling, the push that keeps it up, and what flows out of each cell.</summary>
    private readonly float[] _p = new float[w * h], _curl = new float[w * h], _fx = new float[w * h], _fy = new float[w * h], _div = new float[w * h];

    /// <summary>
    /// The glass gives way: the whole of the air starts up at once, most in the middle, the water above it starting
    /// down unevenly so it falls in fingers, not as one sheet.
    /// </summary>
    public void Break(Random random)
    {
        float phase1 = (float)random.NextDouble() * 6.3f, phase2 = (float)random.NextDouble() * 6.3f;
        for (int i = 0; i < W; i++)
        {
            float middle = MathF.Sin(MathF.PI * (i + 0.5f) / W);
            float push = MathF.Sin(i * 0.41f + phase1) * 0.5f + MathF.Sin(i * 0.17f + phase2) * 0.4f + ((float)random.NextDouble() - 0.5f) * 0.6f;
            for (int j = Open; j < H; j++)
                _v[i + j * W] -= 1.6f * middle;
            for (int j = Open - 4; j < Open + 8; j++)
                _v[i + j * W] += 2.2f * push * (1 - Math.Abs(j - Open) / 8f);
            if (push > 0.3f)
                Air[i + Open * W] = 0.3f;
        }

        // Water rushing in down the ends and along the floor, unevenly: no straight edge of air is left standing.
        for (int j = Open; j < H; j++)
        {
            for (int i = 0; i < W; i++)
            {
                int fromEnd = Math.Min(i, W - 1 - i), fromFloor = H - 1 - j;
                if (fromEnd < 4 && random.NextDouble() < 0.7 - fromEnd * 0.15)
                    Air[i + j * W] = (float)random.NextDouble() * 0.4f;
                if (fromFloor < 3 && random.NextDouble() < 0.6 - fromFloor * 0.18)
                    Air[i + j * W] = (float)random.NextDouble() * 0.4f;
                if (fromFloor < Welled * Welling(i, 0))
                    Air[i + j * W] = 0;
                if (fromEnd < 6)
                    _v[i + j * W] += 1.4f * (1 - fromEnd / 6f);
            }
        }
    }

    /// <summary>How hard the sea under the tube wells up at a column of its floor, about one at the most, in heaps that wander along it, sinking back between them (less than nought).</summary>
    /// <param name="i">The column.</param>
    /// <param name="since">How many updates after the burst it is.</param>
    private static float Welling(int i, float since) => Math.Max(-0.45f, 0.05f + 0.5f * MathF.Sin((i + 0.5f) * 0.13f + 0.6f + since * 0.05f) + 0.4f * MathF.Sin((i + 0.5f) * 0.31f + 4 - since * 0.08f));

    /// <summary>The water's speed at a point, in cells an update, the point in cells from the top left.</summary>
    public (float X, float Y) FlowAt(float x, float y) => (SampleU(_u, x, y), SampleV(_v, x, y));

    /// <summary>One step of <paramref name="dt"/> updates.</summary>
    public void Step(float dt)
    {
        AdvectVelocity(dt);
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
                _v[i + j * W] -= dt * Buoyancy * 0.5f * (Get(Air, i, j - 1) + Air[i + j * W]);
        Swirls(dt);
        Project();
        AdvectScalars(dt);
        // Near the top of what is worked out, the air breaks up into bubbles, so it is never seen cut off there.
        for (int j = 0; j < 10; j++)
        {
            float share = 0.3f * dt * (10 - j) / 10f;
            for (int i = 0; i < W; i++)
                Air[i + j * W] -= Air[i + j * W] * share;
        }
        // A thin film of air under water rises at once; the grid is too coarse to see it go, so it goes here.
        for (int i = 0; i < W; i++)
        {
            int j = 0;
            while (j < H)
            {
                if (Air[i + j * W] < 0.5f)
                {
                    j++;
                    continue;
                }

                int from = j;
                while (j < H && Air[i + j * W] >= 0.5f)
                    j++;
                if (from > 0 && j - from <= 3)
                    for (int k = from; k < j; k++)
                        Air[i + k * W] *= 1 - 0.35f * dt;
            }
        }

        // Air held still against the walls by the coarse grid slips off them once the water beside it has come.
        for (int j = 0; j < H; j++)
        {
            for (int i = 0; i < W; i++)
            {
                int inward = j < Open ? -1 : i == 0 ? 1 : i == W - 1 ? W - 2 : -1;
                if (inward >= 0 && Air[inward + j * W] < 0.5f)
                    Air[i + j * W] *= 1 - 0.4f * dt;
                if (j == H - 1 && Air[i + (j - 1) * W] < 0.5f)
                    Air[i + j * W] *= 1 - 0.4f * dt;
            }
        }
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;

    // Cell values; above the top, beside the open rows and under the floor, is water.
    private float Get(float[] f, int i, int j) => j < 0 || j >= H || ((i < 0 || i >= W) && j < Open) ? 0 : f[Math.Clamp(i, 0, W - 1) + j * W];

    private float Scalar(float[] f, float x, float y)
    {
        x -= 0.5f;
        y -= 0.5f;
        int i = (int)MathF.Floor(x), j = (int)MathF.Floor(y);
        float s = x - i, t = y - j;
        return Lerp(Lerp(Get(f, i, j), Get(f, i + 1, j), s), Lerp(Get(f, i, j + 1), Get(f, i + 1, j + 1), s), t);
    }

    private float U(float[] u, int i, int j) => u[Math.Clamp(i, 0, W) + Math.Clamp(j, 0, H - 1) * (W + 1)];

    private float V(float[] v, int i, int j) => v[Math.Clamp(i, 0, W - 1) + Math.Clamp(j, 0, H) * W];

    private float SampleU(float[] u, float x, float y)
    {
        y -= 0.5f;
        int i = (int)MathF.Floor(x), j = (int)MathF.Floor(y);
        float s = x - i, t = y - j;
        return Lerp(Lerp(U(u, i, j), U(u, i + 1, j), s), Lerp(U(u, i, j + 1), U(u, i + 1, j + 1), s), t);
    }

    private float SampleV(float[] v, float x, float y)
    {
        x -= 0.5f;
        int i = (int)MathF.Floor(x), j = (int)MathF.Floor(y);
        float s = x - i, t = y - j;
        return Lerp(Lerp(V(v, i, j), V(v, i + 1, j), s), Lerp(V(v, i, j + 1), V(v, i + 1, j + 1), s), t);
    }

    private void AdvectVelocity(float dt)
    {
        for (int j = 0; j < H; j++)
        {
            for (int i = 0; i <= W; i++)
            {
                if ((i == 0 || i == W) && j >= Open)
                {
                    _u2[i + j * (W + 1)] = 0;
                    continue;
                }

                float x = i, y = j + 0.5f;
                float vx = _u[i + j * (W + 1)], vy = SampleV(_v, x, y);
                _u2[i + j * (W + 1)] = SampleU(_u, x - dt * vx, y - dt * vy);
            }
        }

        for (int j = 0; j <= H; j++)
        {
            for (int i = 0; i < W; i++)
            {
                if (j == H)
                {
                    _v2[i + j * W] = -Wells * Welling(i, Since) * Math.Clamp(1 - Since / WellsFor, 0, 1);
                    continue;
                }

                float x = i + 0.5f, y = j;
                float vx = SampleU(_u, x, y), vy = _v[i + j * W];
                _v2[i + j * W] = SampleV(_v, x - dt * vx, y - dt * vy);
            }
        }

        (_u, _u2) = (_u2, _u);
        (_v, _v2) = (_v2, _v);
    }

    /// <summary>Vorticity kept up: what the coarse grid smears away of the water's curling, given back.</summary>
    private void Swirls(float dt)
    {
        for (int j = 0; j < H; j++)
        {
            for (int i = 0; i < W; i++)
            {
                float vr = CellV(Math.Min(W - 1, i + 1), j), vl = CellV(Math.Max(0, i - 1), j);
                float ud = CellU(i, Math.Min(H - 1, j + 1)), uu = CellU(i, Math.Max(0, j - 1));
                _curl[i + j * W] = (vr - vl) * 0.5f - (ud - uu) * 0.5f;
            }
        }

        Array.Clear(_fx);
        Array.Clear(_fy);
        for (int j = 1; j < H - 1; j++)
        {
            for (int i = 1; i < W - 1; i++)
            {
                float nx = (MathF.Abs(_curl[i + 1 + j * W]) - MathF.Abs(_curl[i - 1 + j * W])) * 0.5f;
                float ny = (MathF.Abs(_curl[i + (j + 1) * W]) - MathF.Abs(_curl[i + (j - 1) * W])) * 0.5f;
                float length = MathF.Sqrt(nx * nx + ny * ny) + 1e-5f;
                float w = _curl[i + j * W];
                _fx[i + j * W] = Swirl * ny / length * w;
                _fy[i + j * W] = -Swirl * nx / length * w;
            }
        }

        for (int j = 0; j < H; j++)
            for (int i = 1; i < W; i++)
                _u[i + j * (W + 1)] += dt * 0.5f * (_fx[i - 1 + j * W] + _fx[i + j * W]);
        for (int j = 1; j < H; j++)
            for (int i = 0; i < W; i++)
                _v[i + j * W] += dt * 0.5f * (_fy[i + (j - 1) * W] + _fy[i + j * W]);
    }

    private float CellU(int i, int j) => 0.5f * (_u[i + j * (W + 1)] + _u[i + 1 + j * (W + 1)]);

    private float CellV(int i, int j) => 0.5f * (_v[i + j * W] + _v[i + (j + 1) * W]);

    /// <summary>
    /// The pressure, settled a cell after another, row by row, in sixty passes, each going past a cell's own answer so that it
    /// settles in fewer. How the water curls hangs on that order.
    /// </summary>
    private void Press()
    {
        const float over = 1.8f;
        for (int pass = 0; pass < 60; pass++)
        {
            for (int j = 0; j < H; j++)
            {
                for (int i = 0; i < W; i++)
                {
                    // The open top's and sides' water is at no pressure; the walls and the floor give none.
                    int c = i + j * W;
                    int sides = 1 + (i > 0 || j < Open ? 1 : 0) + (i < W - 1 || j < Open ? 1 : 0) + (j < H - 1 ? 1 : 0);
                    float around = (j > 0 ? _p[c - W] : 0) + (i > 0 ? _p[c - 1] : 0) + (i < W - 1 ? _p[c + 1] : 0) + (j < H - 1 ? _p[c + W] : 0);
                    _p[c] = (1 - over) * _p[c] + over * (around - _div[c]) / sides;
                }
            }
        }
    }

    /// <summary>Water and air neither pile up nor thin out: the pressure that keeps the flow so, and the flow it leaves.</summary>
    private void Project()
    {
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
                _div[i + j * W] = _u[i + 1 + j * (W + 1)] - _u[i + j * (W + 1)] + _v[i + (j + 1) * W] - _v[i + j * W];
        Press();
        for (int j = 0; j < H; j++)
            for (int i = 1; i < W; i++)
                _u[i + j * (W + 1)] -= _p[i + j * W] - _p[i - 1 + j * W];
        for (int j = 0; j < Open; j++)
        {
            _u[j * (W + 1)] -= _p[j * W];
            _u[W + j * (W + 1)] += _p[W - 1 + j * W];
        }
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
                _v[i + j * W] -= _p[i + j * W] - (j > 0 ? _p[i + (j - 1) * W] : 0);
    }

    private void AdvectScalars(float dt)
    {
        // There and back again (MacCormack), so the edge between water and air stays sharp.
        for (int j = 0; j < H; j++)
        {
            for (int i = 0; i < W; i++)
            {
                float x = i + 0.5f, y = j + 0.5f;
                (float X, float Y) v = FlowAt(x, y);
                _air2[i + j * W] = Scalar(Air, x - dt * v.X, y - dt * v.Y);
            }
        }

        for (int j = 0; j < H; j++)
        {
            for (int i = 0; i < W; i++)
            {
                float x = i + 0.5f, y = j + 0.5f;
                (float X, float Y) v = FlowAt(x, y);
                int c = i + j * W;
                float back = Scalar(_air2, x + dt * v.X, y + dt * v.Y);
                float a = _air2[c] + 0.5f * (Air[c] - back);
                float bx = x - dt * v.X - 0.5f, by = y - dt * v.Y - 0.5f;
                int fi = (int)MathF.Floor(bx), fj = (int)MathF.Floor(by);
                float lo = Math.Min(Math.Min(Get(Air, fi, fj), Get(Air, fi + 1, fj)), Math.Min(Get(Air, fi, fj + 1), Get(Air, fi + 1, fj + 1)));
                float hi = Math.Max(Math.Max(Get(Air, fi, fj), Get(Air, fi + 1, fj)), Math.Max(Get(Air, fi, fj + 1), Get(Air, fi + 1, fj + 1)));
                a = Math.Clamp(a, lo, hi);
                // Water and air do not mix for long: pulled back toward one or the other.
                a = Math.Clamp(a + 0.25f * dt * a * (1 - a) * (a - 0.5f) * 4, 0, 1);
                _air3[c] = a;
            }
        }

        (Air, _air3) = (_air3, Air);
    }
}
