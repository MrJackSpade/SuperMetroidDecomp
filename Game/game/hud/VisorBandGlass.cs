using Engine.Ui;
using Godot;

namespace Game;

/// <summary>How a message's band on Samus's visor (<see cref="VisorBand"/>) stands at a moment of its opening or closing.</summary>
/// <remarks>
/// It powers on as the visor's other parts do (<see cref="VisorOptics.Opening"/>): a dot stretches to a line, the line opens to
/// the band, which glows too bright and flickers twice before it holds, while Samus's eye pulls it into focus and its lines are
/// typed on one after another. It closes as she looks through it: it drifts forward and blurs, flares as it collapses to a line,
/// then to a dot, leaving a fading afterglow. Once open it holds still, as the game is paused under it, only the light about and
/// behind its words alive, and its letters sparking now and then. For a player who asked for less motion it comes in and goes
/// out as a whole, and nothing of it moves. Times are in seconds.
/// </remarks>
public static class VisorBandGlass
{
    /// <summary>
    /// The glass at <paramref name="opened"/> seconds since the band first showed, closing for
    /// <paramref name="closing"/> seconds (none while it has not begun to close), for lines of words
    /// <paramref name="rows"/> (each its rectangle, in pixels; a line under three pixels tall is a rule); where it
    /// <paramref name="moves"/>.
    /// </summary>
    /// <param name="glass">Its times and measures, as the band's data has them.</param>
    /// <param name="opened">The band's age, in seconds, its closing's time counted in.</param>
    /// <param name="closing">How long ago it began to close; null while it stands open.</param>
    /// <param name="rows">The lines typed on, from the top down: a longer one takes longer, and a rule a time of its own.</param>
    /// <param name="moves">Whether it is typed, drifts and flickers, or, for a player who asked for less motion, only fades in and out.</param>
    public static GlassState At(VisorGlassData glass, float opened, float? closing, IReadOnlyList<Rect2> rows, bool moves = true)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var typed = new float[rows.Count];
        if (!moves)
        {
            Array.Fill(typed, 1f);
            float there = closing is { } going ? 1 - Between(going, 0, glass.ComesIn) : Between(opened, 0, glass.ComesIn);
            return new GlassState(
                Open: 1, Across: 1, Gain: 1, Blur: 0, Scale: 1, Picture: 1, Ghost: 0, Dot: 0, Presence: there, Shown: there > 0, Typed: typed,
                Jolt: Vector2.Zero, Breath: 0, Rim: -1, Roll: 0, Letters: SparksAt(glass, 0), There: there);
        }

        // The light about the words and the letters' sparks hold as they were when the closing began, so it does not pop.
        float lived = closing is { } began ? Math.Max(0, opened - began) : opened;
        (float breath, float rim, float roll) = Life(glass, lived);
        Sparks sparks = SparksAt(glass, lived);
        if (closing is { } real)
        {
            float tc = real * glass.ClosingPace, drift = VisorOptics.EaseOut(tc / 0.2f);
            Array.Fill(typed, 1f);
            float gone = 0.22f;
            return new GlassState(
                Open: Math.Max(0.02f, 1 - EaseIn(Between(tc, 0.12f, 0.21f))),
                Across: tc < 0.21f ? 1 : 1 - EaseIn((tc - 0.21f) / 0.07f),
                Gain: 1 + 1.6f * Between(tc, 0.12f, 0.21f),
                Blur: 0.016f * drift * glass.Focus,
                Scale: 1 + 0.1f * drift * glass.Focus,
                Picture: 1,
                Ghost: tc > gone ? 0.3f * MathF.Exp(-(tc - gone) * 12) : 0,
                Dot: Between(tc, 0.22f, 0.27f) * MathF.Exp(-Math.Max(0, tc - 0.28f) * 7),
                Presence: 1 - Between(tc, 0.12f, 0.28f),
                Shown: tc < 0.28f,
                Typed: typed,
                Jolt: Vector2.Zero,
                Breath: breath,
                Rim: rim,
                Roll: roll,
                Letters: sparks);
        }

        float to = Math.Min(opened, glass.SettledSeconds), since = Math.Max(0, to - 0.07f);
        float pull = Math.Min(1.06f, 1 - MathF.Exp(-since * 4.5f) * MathF.Cos(since * 7));
        float settle = Between(to, 0.2f, 1.05f);
        (float across, float open, float gain) = VisorOptics.Opening(to);
        if (to is (> 0.27f and < 0.3f) or (> 0.37f and < 0.39f))
            gain *= 0.3f;
        for (int row = 0; row < rows.Count; row++)
        {
            bool rule = rows[row].Size.Y < 3;
            float start = 0.24f + 0.045f * row, takes = rule ? 0.14f : 0.06f + 0.12f * rows[row].Size.X / glass.LongLine;
            typed[row] = Between(to, start, start + takes);
        }

        return new GlassState(
            Open: open,
            Across: across,
            Gain: gain,
            Blur: 0.02f * (1 - settle * settle * (3 - 2 * settle)) * glass.Focus,
            Scale: 1 + 0.16f * (1 - pull) * glass.Focus,
            Picture: Between(to, 0.2f, 0.28f),
            Ghost: 0,
            Dot: 0,
            Presence: Math.Min(1, to / 0.15f),
            Shown: true,
            Typed: typed,
            Jolt: to is > 0 and < 1.5f
                ? new Vector2(0.004f * MathF.Exp(-to * 6) * MathF.Sin(to * 19), -0.012f * MathF.Exp(-to * 6) * MathF.Sin(to * 24))
                : Vector2.Zero,
            Breath: breath,
            Rim: rim,
            Roll: roll,
            Letters: sparks);
    }

    /// <summary>
    /// The life of the glass at <paramref name="opened"/> seconds: from when it shows, where a faint bright bar rolling
    /// down behind the words stands (nought to one, top to bottom); once open, how far
    /// into its breath the halo, background and edges are (nought to one, beginning at nought), and where along the edges
    /// a running light stands (a fraction of the screen's width, under nought for none). The words' own light never
    /// changes and nothing moves them, so they read as steadily as ever.
    /// </summary>
    /// <param name="glass">Its times, as the band's data has them.</param>
    /// <param name="opened">How long the band has been there, in seconds; held at the moment its closing began.</param>
    internal static (float Breath, float Rim, float Roll) Life(VisorGlassData glass, float opened)
    {
        float roll = opened / glass.RollSeconds % 1;
        if (opened < glass.SettledSeconds)
            return (0, -1, roll);
        float since = opened - glass.SettledSeconds;
        float breath = 0.5f - 0.5f * MathF.Cos(since * MathF.Tau / glass.BreathSeconds);
        float run = (since - 1.5f) % glass.RimEvery;
        float rim = since >= 1.5f && run < glass.RimSeconds ? -0.1f + 1.2f * EaseInOut(run / glass.RimSeconds) : -1;
        return (breath, rim, roll);
    }

    /// <summary>
    /// The letters' sparks at <paramref name="opened"/> seconds, once open (<see cref="Sparks"/>): which turn of dots
    /// sparks and how far through its swell; which turn of letters flares and how bright the flares of this turn and the
    /// last are as they fade. None until the band is open, so the typing is not spoiled.
    /// </summary>
    /// <param name="glass">Its times and measures, as the band's data has them.</param>
    /// <param name="opened">How long the band has been there, in seconds; held at the moment its closing began.</param>
    internal static Sparks SparksAt(VisorGlassData glass, float opened)
    {
        if (opened < glass.SettledSeconds)
            return new Sparks(-1, 0, -1, 0, 0);
        float since = opened - glass.SettledSeconds;
        float turn = since * glass.SparkRate, flare = since * glass.FlareRate, age = flare - MathF.Floor(flare);
        return new Sparks(
            MathF.Floor(turn), glass.SparkGain * MathF.Sin(MathF.PI * (turn - MathF.Floor(turn))),
            MathF.Floor(flare), glass.FlareGain * MathF.Exp(-age * glass.FlareFade), flare >= 1 ? glass.FlareGain * MathF.Exp(-(age + 1) * glass.FlareFade) : 0);
    }

    /// <summary>How far a change has come that is slow at both its ends and quick in the middle.</summary>
    /// <param name="x">How much of its time has passed, from nought to one.</param>
    private static float EaseInOut(float x) => x * x * (3 - 2 * x);

    /// <summary>How far a change has come that is slow at first and quick at its end.</summary>
    /// <param name="x">How much of its time has passed; before it begins it has not come, and after it ends it is whole.</param>
    private static float EaseIn(float x) => MathF.Pow(Math.Clamp(x, 0, 1), 3);

    /// <summary>How much of a span of time has passed, from nought before it to one after it.</summary>
    /// <param name="t">The moment asked about, in seconds.</param>
    /// <param name="from">When the span begins, on the same clock.</param>
    /// <param name="to">When it ends.</param>
    private static float Between(float t, float from, float to) => Math.Clamp((t - from) / (to - from), 0, 1);

    /// <summary>
    /// The most lines of words the shader reveals. Any more are never shown, and nothing says so: the owner explicitly
    /// allows this, 2026-12-17 (#5163). None of the game's own messages is so long.
    /// </summary>
    public const int MostRows = 16;
}
