// Bakes how hot the fire of a power bomb's blast drawn by Explosions' option Fire Power Bomb is after each step of its gas
// (heat.luau): benwolfram's pull request #5267 works its fire out on the computer (its PowerBombBlast, a small fluid
// simulation 256 cells by 224, two of the game's pixels a cell), and lights the room by how hot the screen about the bomb is
// after each step (its _heat), which its shader's smoke glows by too. The mod works the fire out as passes on the graphics
// card, and nothing is read back from it, so the look cannot measure its own heat: this works the pull request's own
// simulation out here, number for number, from the power bomb's data, and writes the heat after each step for the look's code.
// The simulation has no chance in it, so it is the same every time it is run. The game never works it out.
//
//   dotnet run Mods/explosions/Tools/bake-power-bomb-heat.cs -- <the game's samus/power_bomb.json> Mods/explosions/Release/looks/power_bomb/heat.luau
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

return BakePowerBombHeat.Start(args);

/// <summary>Runs the gas of a power bomb's blast to its end and writes how hot it is after each step.</summary>
internal static class BakePowerBombHeat
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Bakes it; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The game's file of the power bomb, then the <c>heat.luau</c> to write.</param>
    /// <returns>The program's exit code: 0 when it is written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 2)
                throw new ArgumentException("Give the game's samus/power_bomb.json and the heat.luau to write.");
            using JsonDocument data = JsonDocument.Parse(File.ReadAllText(args[0]));
            int[] reaches = [.. data.RootElement.GetProperty("blast_reaches").EnumerateArray().Select(reach => reach.GetInt32())];
            int ovals = data.RootElement.GetProperty("blast_ovals").GetArrayLength();
            float downShare = (float)data.RootElement.GetProperty("height_parts").GetInt32() / Math.Max(1, data.RootElement.GetProperty("width_parts").GetInt32());
            int lasts = Math.Max(1, ovals);
            var gas = new Gas(36f / Gas.Cell, reaches, downShare);
            var lua = new StringBuilder();
            lua.Append("""
                --!strict
                -- How hot the fire of a power bomb's blast is after each step of its gas, from the first: how much of the screen about the
                -- bomb is hot and warm, as benwolfram's pull request #5267 works it out (PowerBombBlast's _heat), which its light and its
                -- smoke's glow follow. Baked by the mod's tool (Tools/bake-power-bomb-heat.cs) from the pull request's own simulation and
                -- the power bomb's data: not written by hand.
                return {

                """);
            // Every step begun while the blast lasts, the step a step of its own time (2.4 updates).
            for (int step = 0; step <= (int)(lasts / 2.4f) + 1; step++)
            {
                gas.Step(step);
                lua.Append(CultureInfo.InvariantCulture, $"\t{gas.Heat:R},\n");
            }

            lua.Append("}\n");
            File.WriteAllText(args[1], lua.ToString().Replace("\r\n", "\n", StringComparison.Ordinal), new UTF8Encoding(false));
            Console.WriteLine($"{args[1]}: {(int)(lasts / 2.4f) + 2} steps");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }
}

/// <summary>The pull request's gas, as its PowerBombBlast steps it, on the computer, line for line.</summary>
/// <param name="ball">How far from the bomb the fire is at first, in cells.</param>
/// <param name="reaches">How far the blast reaches across at each update of it, in the game's pixels; its last stands from then on.</param>
/// <param name="downShare">How far the blast reaches down, as a share of how far across.</param>
internal sealed class Gas(float ball, IReadOnlyList<int> reaches, float downShare)
{
    /// <summary>How many cells the gas is across and down, the bomb at its middle, and how many of the game's pixels a cell is.</summary>
    public const int GW = 256, GH = 224, Cell = 2;

    /// <summary>
    /// How many updates a step is; how far the first burst of fire reaches and the furthest its front ever does, in cells; and
    /// the share of that furthest from which the fire thins.
    /// </summary>
    private const float Pace = 2.4f, Burst = 36f, Most = 60f, ThinFrom = 0.6f;

    /// <summary>How many steps the first burst drives the gas for, whether or not its front moves.</summary>
    private const int BurstSteps = 4;

    /// <summary>
    /// The gas, a value a cell, row by row: how fast it goes across and down, in cells a step, its density and its heat; then
    /// what a step works in: a field being carried and one of two pressures, the speeds as they were, the other pressure, how
    /// much each cell gives out, and how it turns.
    /// </summary>
    private readonly float[] _u = new float[GW * GH], _v = new float[GW * GH], _d = new float[GW * GH], _t = new float[GW * GH],
        _a = new float[GW * GH], _b = new float[GW * GH], _u0 = new float[GW * GH], _v0 = new float[GW * GH], _p = new float[GW * GH],
        _div = new float[GW * GH], _w = new float[GW * GH];

    /// <summary>The way new fire is stirred at each cell, across and down, from -0.5 to 0.5: noise, worked out once.</summary>
    private readonly float[] _swirlU = new float[GW * GH], _swirlV = new float[GW * GH];

    /// <summary>Whether the stirring has been worked out, as the first step does.</summary>
    private bool _swirled;

    /// <summary>How hot the screen about the bomb is after the last step.</summary>
    public float Heat { get; private set; }

    /// <summary>Moves the gas on a step: new fire is put in where the blast's front goes, all of it cools, rises and is carried, and its heat is measured.</summary>
    /// <param name="fa">Which step it is, from 0, each taken once and in order.</param>
    public void Step(int fa)
    {
        if (!_swirled)
        {
            for (int y = 0; y < GH; y++)
            {
                for (int x = 0; x < GW; x++)
                {
                    int i = y * GW + x;
                    _swirlU[i] = Fbm(x * 0.7f + 500, y * 0.7f) - 0.5f;
                    _swirlV[i] = Fbm(x * 0.7f + 800, y * 0.7f) - 0.5f;
                }
            }

            _swirled = true;
        }

        const float CX = GW / 2f, CY = GH / 2f;
        float burst = ball + (Burst - ball) * (1 - MathF.Exp(-fa / 1.5f));
        float front = Math.Min(Most, Math.Max(burst, ReachIn(fa) / Cell));
        float prev = fa > 0 ? Math.Min(Most, Math.Max(ball + (Burst - ball) * (1 - MathF.Exp(-(fa - 1) / 1.5f)), ReachIn(fa - 1) / Cell)) : 0;
        bool driving = fa < BurstSteps || front > prev;
        if (driving)
        {
            float fade = Math.Max(0.4f, 1 - fa / 40f);
            float push = 0.4f;
            for (int y = 0; y < GH; y++)
            {
                for (int x = 0; x < GW; x++)
                {
                    int i = y * GW + x;
                    float dx = x - CX, dy = y - CY;
                    float rr = MathF.Sqrt(dx * dx + dy * dy * 16f / 9f);
                    float l = MathF.Sqrt(dx * dx + dy * dy) + 1;
                    if (rr >= prev * 0.9f - 2 && rr < front * 1.2f)
                    {
                        float edge = front * (1.02f + 0.15f * Fbm(MathF.Atan2(dy, dx) * 30, fa * 0.5f));
                        float n = Fbm(x * 0.9f + fa * 2, y * 0.9f) * 0.7f + Fbm(x * 2.4f + fa * 3, y * 2.4f) * 0.3f;
                        float outer = Math.Clamp((rr / Most - ThinFrom) / (1 - ThinFrom), 0, 1);
                        if (rr < edge && n >= 0.3f + 0.3f * outer)
                        {
                            float ring = Math.Min(1f, Math.Clamp((n - 0.25f) * 2.2f, 0.15f, 1.2f)) * (1 - 0.6f * outer);
                            _u[i] += _swirlU[i] * 9;
                            _v[i] += _swirlV[i] * 9;
                            _t[i] = Math.Max(_t[i], ring * fade);
                            _d[i] = Math.Max(_d[i], ring * 0.5f);
                        }
                    }

                    if (fa < 3)
                    {
                        float core = MathF.Exp(-(rr / (10 + ball)) * (rr / (10 + ball)));
                        _t[i] = Math.Max(_t[i], core);
                        _d[i] = Math.Max(_d[i], core * 0.4f);
                    }

                    float outward = Math.Clamp(1 - MathF.Abs(rr - front) / 8, 0, 1) * push;
                    _u[i] += dx / l * outward;
                    _v[i] += dy / l * outward;
                }
            }
        }

        Sweep(fa);
        for (int i = 0; i < _t.Length; i++)
        {
            _v[i] -= _t[i] * 0.12f;
            _t[i] *= driving ? 0.93f : 0.925f;
        }

        Confine(1.5f);
        Advect();
        Project();
        if (fa > 24)
        {
            for (int i = 0; i < _d.Length; i++)
                _d[i] *= 0.93f;
        }

        int hot = 0, warm = 0, cells = 0;
        for (int y = GH / 2 - 56; y < GH / 2 + 56; y += 2)
        {
            for (int x = GW / 2 - 64; x < GW / 2 + 64; x += 2)
            {
                float t = _t[y * GW + x];
                hot += t > 0.3f ? 1 : 0;
                warm += t > 0.15f ? 1 : 0;
                cells++;
            }
        }

        Heat = Math.Clamp((float)hot / cells * 1.6f + (float)warm / cells * 0.4f, 0, 1.6f);
    }

    /// <summary>Speeds the gas up about each place it turns, so that its whirls are not smoothed away as it is carried.</summary>
    /// <param name="strength">How hard: what is added to the speed for each unit of how fast it turns there.</param>
    private void Confine(float strength)
    {
        for (int y = 1; y < GH - 1; y++)
        {
            for (int x = 1; x < GW - 1; x++)
            {
                int i = y * GW + x;
                _w[i] = (_v[i + 1] - _v[i - 1] - _u[i + GW] + _u[i - GW]) * 0.5f;
            }
        }

        for (int y = 2; y < GH - 2; y++)
        {
            for (int x = 2; x < GW - 2; x++)
            {
                int i = y * GW + x;
                float nx = (MathF.Abs(_w[i + 1]) - MathF.Abs(_w[i - 1])) * 0.5f;
                float ny = (MathF.Abs(_w[i + GW]) - MathF.Abs(_w[i - GW])) * 0.5f;
                float nl = MathF.Sqrt(nx * nx + ny * ny) + 1e-5f;
                _u[i] += strength * ny / nl * _w[i];
                _v[i] -= strength * nx / nl * _w[i];
            }
        }
    }

    /// <summary>Carries the density, the heat and the speeds a step along the gas's own speeds, and stops it at the grid's edges.</summary>
    private void Advect()
    {
        float[] u = _u0, v = _v0;
        Array.Copy(_u, u, u.Length);
        Array.Copy(_v, v, v.Length);
        foreach (float[] field in new[] { _d, _t, _u, _v })
        {
            for (int y = 0; y < GH; y++)
            {
                for (int x = 0; x < GW; x++)
                {
                    int i = y * GW + x;
                    _a[i] = Sample(field, x - u[i], y - v[i]);
                }
            }

            Array.Copy(_a, field, field.Length);
        }

        for (int x = 0; x < GW; x++)
            _u[x] = _v[x] = _u[(GH - 1) * GW + x] = _v[(GH - 1) * GW + x] = 0;
        for (int y = 0; y < GH; y++)
            _u[y * GW] = _v[y * GW] = _u[y * GW + GW - 1] = _v[y * GW + GW - 1] = 0;
    }

    /// <summary>How far across the blast reaches at a step, in the game's pixels; 0 for a blast with no reaches.</summary>
    /// <param name="step">The step, from 0; one past the blast's last reach has that one.</param>
    private float ReachIn(int step) => reaches.Count == 0 ? 0 : reaches[Math.Clamp((int)(step * Pace), 0, reaches.Count - 1)];

    /// <summary>Leaves a thin warmth and haze where the blast's own oval passes in a step, beyond where its fire goes.</summary>
    /// <param name="fa">Which step it is; one in which the blast grows no wider leaves nothing.</param>
    private void Sweep(int fa)
    {
        float from = fa > 0 ? ReachIn(fa - 1) : 0, to = ReachIn(fa);
        if (to <= from)
            return;
        const float CX = GW / 2f, CY = GH / 2f;
        for (int y = 0; y < GH; y++)
        {
            for (int x = 0; x < GW; x++)
            {
                float dx = MathF.Abs(x - CX) * Cell, dy = MathF.Abs(y - CY) * Cell;
                float needs = Math.Max(dx, dy / downShare);
                if (needs <= from - Cell || needs > to + Cell || MathF.Sqrt(dx * dx + dy * dy * 16f / 9f) < Math.Min(to, Most * ThinFrom * Cell))
                    continue;
                int i = y * GW + x;
                float n = Fbm(x * 1.3f + fa * 2, y * 1.3f);
                _t[i] = Math.Max(_t[i], 0.12f + 0.3f * n * n);
                _d[i] = Math.Max(_d[i], 0.08f);
            }
        }
    }

    /// <summary>Three octaves of the noise, their cells sixteen, eight and four units, from 0 to 1.</summary>
    /// <param name="u">How far across.</param>
    /// <param name="v">How far down.</param>
    private static float Fbm(float u, float v) =>
        Noise(u / 16f, v / 16f) * 0.5f + Noise(u / 8f + 17.3f, v / 8f + 5.1f) * 0.3f + Noise(u / 4f + 31.7f, v / 4f + 11.9f) * 0.2f;

    /// <summary>The pull request's ExplosionNoise on its plane at nought.</summary>
    /// <param name="x">How far across, in cells of the hash: whole numbers are its own values, and those between are blended.</param>
    /// <param name="y">How far down, in the same.</param>
    private static float Noise(float x, float y)
    {
        float fx = MathF.Floor(x), fy = MathF.Floor(y);
        int ix = (int)fx, iy = (int)fy;
        float tx = Smooth(x - fx), ty = Smooth(y - fy);
        return Lerp(Lerp(Hash(ix, iy), Hash(ix + 1, iy), tx), Lerp(Hash(ix, iy + 1), Hash(ix + 1, iy + 1), tx), ty);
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
    private static float Hash(int x, int y)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h ^ (h >> 16)) / 4294967296f;
        }
    }

    /// <summary>What a field of the gas is at a place between cells, blended from the four about it.</summary>
    /// <param name="field">The field, a value a cell, row by row.</param>
    /// <param name="x">How far across, in cells; a place off the grid is taken to its edge.</param>
    /// <param name="y">How far down, in the same.</param>
    private static float Sample(float[] field, float x, float y)
    {
        x = Math.Clamp(x, 0, GW - 1.001f);
        y = Math.Clamp(y, 0, GH - 1.001f);
        int x0 = (int)x, y0 = (int)y;
        float fx = x - x0, fy = y - y0;
        int i = y0 * GW + x0;
        return (field[i] * (1 - fx) + field[i + 1] * fx) * (1 - fy) + (field[i + GW] * (1 - fx) + field[i + GW + 1] * fx) * fy;
    }

    /// <summary>Takes out of the speeds what would have gas pile up or thin out anywhere, by a pressure found in sixteen passes from the last step's.</summary>
    private void Project()
    {
        for (int y = 1; y < GH - 1; y++)
        {
            for (int x = 1; x < GW - 1; x++)
            {
                int i = y * GW + x;
                _div[i] = (_u[i + 1] - _u[i - 1] + _v[i + GW] - _v[i - GW]) * 0.5f;
            }
        }

        float[] p = _p, q = _b;
        Array.Clear(q);
        for (int k = 0; k < 16; k++)
        {
            for (int y = 1; y < GH - 1; y++)
            {
                for (int x = 1; x < GW - 1; x++)
                {
                    int i = y * GW + x;
                    q[i] = (p[i - 1] + p[i + 1] + p[i - GW] + p[i + GW] - _div[i]) * 0.25f;
                }
            }

            (p, q) = (q, p);
        }

        for (int y = 1; y < GH - 1; y++)
        {
            for (int x = 1; x < GW - 1; x++)
            {
                int i = y * GW + x;
                _u[i] -= (p[i + 1] - p[i - 1]) * 0.5f;
                _v[i] -= (p[i + GW] - p[i - GW]) * 0.5f;
            }
        }
    }
}
