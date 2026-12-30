using Engine.Core;
using Game.Menus;

namespace Game;

/// <summary>In the game, a death is followed by the game over screen.</summary>
public partial class DeathBlackOut
{
    /// <summary>The game over screen.</summary>
    private partial GameMode AfterBlackOut() => GameOverMode.Of(Session, _hudStyles);
}
