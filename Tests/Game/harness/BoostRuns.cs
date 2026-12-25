using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests;

/// <summary>
/// Runs to full boost for the checks of what she shows and does there: along open ground, into a wall, and out of a
/// screw attack's spin. Each is played by the game alone or with a mod laid over it.
/// </summary>
internal static class BoostRuns
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 200;

    /// <summary>
    /// Runs her right from <paramref name="startX"/> in a room walled at its right end, with the speed booster,
    /// <paramref name="equipment"/> and <paramref name="held"/> held, spins at full boost from 64 pixels short of the
    /// wall and turns her from it as she meets it, until her spin shows itself ready for it: the play, and the
    /// colourings she showed on the way.
    /// </summary>
    /// <param name="mod">The mod she plays with; null for the game alone.</param>
    /// <param name="name">The room's name, which its layout's file has.</param>
    /// <param name="startX">Where she begins to run, across the room in pixels; the wall is at 1904.</param>
    /// <param name="equipment">What she has beside the speed booster; null for nothing.</param>
    /// <param name="more">A second such piece of equipment; null for none.</param>
    /// <param name="held">An action held all the while; null for none.</param>
    internal static (GlitchPlay Play, List<string> Seen) SpinToAWall(ProjectMod? mod, string name, int startX, string? equipment = null, string? more = null, GameAction? held = null)
    {
        GlitchRoom room = GlitchRoom.Open(name, 120, 16, (column, row) => row == 12 || (column == 119 && row < 12));
        GlitchPlay play = new(room, PixelPosition.FromWhole(startX, 171), Facing.Right, projectMods: mod is null ? null : [mod], tasSync: false);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        foreach (string item in new[] { equipment, more }.OfType<string>())
            samus.Inventory.Grant(item);
        var dash = new GameAction(samus.Values.DashAction);
        var seen = new List<string>();
        int phase = 0;
        for (int update = 0; update < 4 * Most; update++)
        {
            GameAction[] actions = phase switch
            {
                0 => [GameAction.Right, dash],
                1 => [GameAction.Right, dash, GameAction.Jump],
                _ => [GameAction.Left],
            };
            play.Step(held is { } action ? [.. actions, action] : actions);
            seen.Add(samus.Colours.Suit);
            if (phase == 0 && samus.IsBoosting && samus.Position.X.Whole >= 1840)
                phase = 1;
            else if (phase == 1 && samus.State is SpinJumpingState && samus.Position.X.Whole > 1884)
                phase = 2;
            else if (phase == 2 && samus.State is SpinJumpingState { CountedPicture: null })
                return (play, seen);
        }

        play.Dispose();
        throw new CheckFailedException($"Her spin did not show itself ready for the wall (mod {mod?.Id ?? "none"}): {samus.State.GetType().Name} at {samus.Position.X.Whole}.");
    }

    /// <summary>
    /// Runs her right to full boost in a long open room with the speed booster and <paramref name="equipment"/>,
    /// holding <paramref name="held"/> as well.
    /// </summary>
    /// <param name="mod">The mod she plays with; null for the game alone.</param>
    /// <param name="name">The room's name, which its layout's file has.</param>
    /// <param name="equipment">What she has beside the speed booster; null for nothing.</param>
    /// <param name="held">An action held beside the way and the dash; null for none.</param>
    /// <returns>The play, she boosting, which the caller disposes of.</returns>
    internal static GlitchPlay RunToFullBoost(ProjectMod? mod, string name, string? equipment = null, GameAction? held = null)
    {
        GlitchRoom room = GlitchRoom.Open(name, 400, 16, (_, row) => row == 12);
        GlitchPlay play = new(room, PixelPosition.FromWhole(48, 171), Facing.Right, projectMods: mod is null ? null : [mod], tasSync: false);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        if (equipment is not null)
            samus.Inventory.Grant(equipment);
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; !samus.IsBoosting; update++)
        {
            if (update > 4 * Most)
            {
                play.Dispose();
                throw new CheckFailedException($"She did not boost within {4 * Most} updates (mod {mod?.Id ?? "none"}).");
            }

            play.Step(held is { } action ? [GameAction.Right, dash, action] : [GameAction.Right, dash]);
        }

        return play;
    }

    /// <summary>The first colouring of the boost's glow after spins of five to twelve updates, without its suit's name.</summary>
    /// <param name="mod">The mod she plays with; null for the game alone.</param>
    /// <returns>One colouring to each length of spin, with spaces between.</returns>
    internal static string FirstSpeedColourings(ProjectMod? mod) => string.Join(" ", Enumerable.Range(5, 8).Select(held =>
        ColouringsOutOfAScrewAttack(mod, held).First(colouring => colouring.StartsWith("speed_booster_", StringComparison.Ordinal))
            .Replace("speed_booster_", "", StringComparison.Ordinal).Replace("power_", "", StringComparison.Ordinal)));

    /// <summary>
    /// Runs her to full boost with the screw attack switched on, spins her off the ground for <paramref name="held"/>
    /// updates and has her shoot to leave it in the air, still boosting: the colouring she shows on each update after.
    /// </summary>
    /// <param name="mod">The mod she plays with; null for the game alone.</param>
    /// <param name="held">How many updates the spin is held before the shot.</param>
    internal static List<string> ColouringsOutOfAScrewAttack(ProjectMod? mod, int held)
    {
        using GlitchPlay play = RunToFullBoost(mod, $"speed_glow_{mod?.Id}_{held}", Equipment.ScrewAttack);
        Samus samus = play.Samus;
        var dash = new GameAction(samus.Values.DashAction);
        for (int update = 0; update < held; update++)
            play.Step(GameAction.Right, dash, GameAction.Jump);
        if (samus.State is not SpinJumpingState)
            throw new CheckFailedException($"Jumping at full boost she is in {samus.State.GetType().Name}, not a spin (mod {mod?.Id ?? "none"}).");
        var colourings = new List<string>();
        for (int update = 0; update < Most && samus.IsBoosting; update++)
        {
            play.Step(update == 0 ? [GameAction.Right, dash, GameAction.Jump, GameAction.Attack] : [GameAction.Right, dash, GameAction.Jump]);
            colourings.Add(samus.Colours.Suit);
        }

        return colourings;
    }

    /// <summary>
    /// The updates each colouring past the end of the boost's glow is shown for in a row, leaving spins of a dozen
    /// lengths, one count for each such colouring met.
    /// </summary>
    /// <param name="mod">The mod she plays with; null for the game alone.</param>
    internal static List<int> PastEndUpdates(ProjectMod? mod)
    {
        var shown = new List<int>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int held = 1; held <= 12; held++)
        {
            string? last = null;
            int run = 0;
            foreach (string colouring in ColouringsOutOfAScrewAttack(mod, held))
            {
                if (colouring == last)
                {
                    run++;
                    continue;
                }

                if (last is not null && last.StartsWith("speed_booster_past_end_", StringComparison.Ordinal) && seen.Add(last))
                    shown.Add(run);
                (last, run) = (colouring, 1);
            }
        }

        return shown;
    }
}
