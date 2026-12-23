using Engine.Ui;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;

namespace Game;

/// <summary>
/// The glass of Samus's visor, which the messages' band is drawn as (<see cref="VisorBandGlass"/>): how it curves and darkens
/// toward its corners, how a part of it powers on, and that it holds still for a player who asked for that.
/// </summary>
public static class VisorOptics
{
    /// <summary>
    /// What the visor's shaders share: where what is seen at a place of the screen lies on the glass, curved by so much; and
    /// how dark the room is there, none of it in the middle. The glass is seen from inside, so it curves around the eye: what
    /// is on it bows toward the middle of each edge, and its corners stay in the screen's corners.
    /// </summary>
    public const string Shared = """

vec2 bend(vec2 q, float k) { vec2 p = q - 0.5; return 0.5 + p * (1.0 - k * dot(p, p)) / (1.0 - 0.5 * k); }
float corners(vec2 q) { return 0.55 * smoothstep(0.25, 0.65, length((q - 0.5) * vec2(1.0, 0.8))); }

""";

    /// <summary>How long a part takes to power on, in seconds: from then it is open, a flare dying away.</summary>
    public const float OpenSeconds = Dot + Opens;

    /// <summary>How long a dot takes to stretch to a line, and that line to open, in seconds; and how far open it is while it is a line.</summary>
    private const float Dot = 0.07f, Opens = 0.13f, Line = 0.04f;

    /// <summary>
    /// How far open a part is across and down <paramref name="seconds"/> after it began to power on, and how bright: a dot
    /// stretches to a line, and the line opens, with a flare as it settles. Nothing before it begins.
    /// </summary>
    /// <param name="seconds">The time since it began; less than nothing before that.</param>
    /// <returns>How far open it is each way, from 0 to 1, and how bright, 1 being its light once settled.</returns>
    public static (float Across, float Down, float Gain) Opening(float seconds)
    {
        if (seconds < 0)
            return (0, 0, 1);
        float across = EaseOut(seconds / Dot);
        float down = seconds < Dot ? Line : Math.Max(Line, EaseOut((seconds - Dot) / Opens));
        return (across, down, seconds > OpenSeconds ? 1 + 1.1f * MathF.Exp(-(seconds - OpenSeconds) * 9) : 1);
    }

    /// <summary>Whether the band, the weapon readout and the HUD in FLOATING move, as they power on and are typed, and flicker and pulse: not with REDUCED MOTION on.</summary>
    /// <param name="settings">The player's settings, read anew each time so that a change shows at once.</param>
    public static bool Moves(IConfiguration settings) => !settings.Get<Engine.Settings.DisplaySettings>().ReducedMotion;

    /// <summary>How far a change has come at <paramref name="t"/> of it, quick at first and slow at its end.</summary>
    /// <param name="t">How much of its time has passed; before it begins it has not come, and after 1 it is whole.</param>
    internal static float EaseOut(float t) => 1 - MathF.Pow(1 - Math.Clamp(t, 0, 1), 3);
}
