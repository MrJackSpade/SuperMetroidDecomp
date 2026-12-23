using Engine.Looks;
using Engine.Mods;
using Engine.Shared;

namespace Game;

/// <summary>
/// A power bomb as a look sees it (#5311), as the look that draws its blast in the game's place does
/// (<c>draw_power_bomb_blast</c>): where it lies, its fuse, its blast's step and the oval, colour and reach of each step of the
/// blast it plays, and nothing to change.
/// </summary>
/// <param name="bomb">The bomb it is a view of, read as each thing is asked.</param>
[ModKind("seen_power_bomb", ForLooks = true)]
public sealed partial class SeenPowerBomb(PowerBomb bomb) : IViewOf
{
    /// <inheritdoc/>
    public Godot.GodotObject Seen => bomb;

    /// <summary>Where the bomb lies in the room, and where its blast spreads out from.</summary>
    [ForMods]
    private PixelPosition Position => bomb.Position;

    /// <summary>How many updates are left of its fuse; nought once it is out.</summary>
    [ForMods]
    private int FuseLeft => bomb.FuseLeft;

    /// <summary>How many updates its fuse is in all, from the update it was laid.</summary>
    [ForMods]
    private int FuseUpdates => bomb.FuseUpdates;

    /// <summary>
    /// Whether its blast, or the blast of the crystal flash it started, is under way: from the update its fuse runs out until
    /// the last step of the blast is done. Not while it waits through a crystal flash's rise.
    /// </summary>
    [ForMods]
    private bool Exploding => bomb.IsExploding;

    /// <summary>The step of the blast it plays that is shown now, counted from nought; nil while none is: before its fuse is out, through a crystal flash's rise and once its blast is over.</summary>
    [ForMods]
    private int? Step => bomb.BlastShown >= 0 ? bomb.BlastShown : null;

    /// <summary>Whether the blast it plays is that of the crystal flash it started, not its own.</summary>
    [ForMods]
    private bool CrystalFlash => bomb.PlaysFlashBlast;

    /// <summary>How many steps the blast it plays shows an oval and a colour for.</summary>
    [ForMods]
    private int Steps => Math.Min(bomb.ShownOvals.Count, bomb.ShownGlows.Count);

    /// <summary>How far across the oval the game shows at a step of the blast it plays reaches from its middle, in pixels; nought for none.</summary>
    /// <param name="step">The step, counted from nought.</param>
    /// <returns>How far across it reaches.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The blast has no such step.</exception>
    [ForMods]
    private int OvalAt(int step) => bomb.ShownOvals[Within(step, bomb.ShownOvals.Count)];

    /// <summary>The colour the game's oval adds to everything inside it at a step of the blast it plays.</summary>
    /// <param name="step">The step, counted from nought.</param>
    /// <returns>The colour.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The blast has no such step.</exception>
    [ForMods]
    private LookColour GlowAt(int step)
    {
        int glow = bomb.ShownGlows[Within(step, bomb.ShownGlows.Count)];
        return new LookColour(((glow >> 16) & 255) / 255.0, ((glow >> 8) & 255) / 255.0, (glow & 255) / 255.0);
    }

    /// <summary>How many steps the blast it plays reaches for, one an update.</summary>
    [ForMods]
    private int ReachSteps => bomb.ShownReaches.Count;

    /// <summary>How far across the blast it plays reaches at a step, in pixels, which its hit lands within; nought for a step on which it reaches only the terrain where it lies.</summary>
    /// <param name="step">The step, counted from nought.</param>
    /// <returns>How far across it reaches.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The blast has no such step.</exception>
    [ForMods]
    private int ReachAt(int step) => bomb.ShownReaches[Within(step, bomb.ShownReaches.Count)];

    /// <summary>How far down the blast, or an oval of it, reaches for how far it reaches across, in pixels.</summary>
    /// <param name="across">How far across it reaches.</param>
    /// <returns>How far down it reaches.</returns>
    [ForMods]
    private double DownOf(double across) => bomb.DownOf((float)across);

    /// <summary><paramref name="step"/>, where it is a step of the <paramref name="steps"/> the blast has.</summary>
    /// <param name="step">The step a look asked for, counted from nought; one the blast has not throws.</param>
    /// <param name="steps">How many there are.</param>
    private static int Within(int step, int steps) =>
        step >= 0 && step < steps ? step : throw new ArgumentOutOfRangeException(nameof(step), step, $"The blast has steps 0 to {steps - 1}.");
}
