using Engine.Core;
using Engine.Looks;

namespace Game
{
    /// <summary>A diagnostic run plays the title's demos, nothing pressed: Samus never dies in them, and they are never paused.</summary>
    public partial class Hud
    {
        /// <summary>No: there is no death.</summary>
        /// <param name="session">The run's session.</param>
        internal static partial bool IsHerDeath(GameSession session) => false;

        /// <summary>None: there is no death for her suit to break up in.</summary>
        /// <param name="session">The run's session.</param>
        private static partial int? SuitBreaksFor(GameSession session) => null;

        /// <summary>None: there is no pause.</summary>
        /// <param name="session">The run's session.</param>
        private static partial HudPause? PauseSeen(GameSession session) => null;
    }

    /// <summary>A diagnostic run plays the title's demos: Samus never dies in them.</summary>
    public partial class DeathBlackOut
    {
        /// <summary>Throws: there is no death to go on from.</summary>
        /// <exception cref="InvalidOperationException">Always.</exception>
        private partial GameMode AfterBlackOut() =>
            throw new InvalidOperationException("Samus never dies in the title's demos, which a diagnostic run plays.");
    }
}

namespace Game.Loading
{
    /// <summary>A diagnostic run plays the title's demos: no game is begun or saved in it.</summary>
    public partial class GameLoad
    {
        /// <summary>Throws: a new game's map is come to only by saving one.</summary>
        /// <param name="load">The load.</param>
        /// <param name="session">The run's session.</param>
        /// <exception cref="InvalidOperationException">Always.</exception>
        private static partial GameMode SavedGameMap(GameLoad load, GameSession session) =>
            throw new InvalidOperationException("A diagnostic run never saves a new game: it plays the title's demos.");
    }
}

namespace Game.Cinematics
{
    /// <summary>A diagnostic run plays the title's demos: the game is never ended in them.</summary>
    public partial class Ending
    {
        /// <summary>Throws: there is no ending to go on from.</summary>
        /// <exception cref="InvalidOperationException">Always.</exception>
        private partial GameMode AfterEnding() =>
            throw new InvalidOperationException("The game is never ended in the title's demos, which a diagnostic run plays.");
    }
}
