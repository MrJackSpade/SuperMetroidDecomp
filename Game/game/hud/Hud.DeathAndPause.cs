using Engine.Core;
using Engine.Looks;

namespace Game;

/// <summary>In the game, the HUD is told of her death (<see cref="DeathMode"/>) and of a pause (<see cref="PauseScreen"/>) by the screens that play them.</summary>
public partial class Hud
{
    /// <summary>Whether her death is what <paramref name="session"/> plays now.</summary>
    /// <param name="session">The game, whose mode is asked of.</param>
    internal static partial bool IsHerDeath(GameSession session) => session.Mode is DeathMode;

    /// <summary>The updates her suit has been breaking up for in her death; none until it begins, or while she lives.</summary>
    /// <param name="session">The game, whose mode is asked of.</param>
    private static partial int? SuitBreaksFor(GameSession session) => (session.Mode as DeathMode)?.SuitBreaksFor;

    /// <summary>The pause laid over play now, what may lie over it aside, as a look sees it; none while there is none.</summary>
    /// <param name="session">The game, whose mode and each mode that one keeps beneath it are gone through until one is a pause.</param>
    private static partial HudPause? PauseSeen(GameSession session)
    {
        for (GameMode? mode = session.Mode; mode is not null; mode = mode.Keeps)
        {
            if (mode is PauseScreen pause)
                return pause.AsSeen;
        }

        return null;
    }
}
