using Engine.Core;
using Engine.Input;

namespace Game.Menus;

/// <summary>
/// The last black-out of a death the screen is already black for, as Ceres blowing up with Samus aboard and time
/// running out on Zebes end: one update on which the update's random number is drawn and nothing else is done, and
/// what follows a death begins on the next.
/// </summary>
public partial class DeathBlackOut : GameMode, Engine.Core.ITakes<Game.Settings.HudStyles>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private Game.Settings.HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Game.Settings.HudStyles>.Take(Game.Settings.HudStyles service) => _hudStyles = service;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Session.OpenUpdate();
        return AfterBlackOut();
    }

    /// <summary>What follows a death, which each build gives.</summary>
    private partial GameMode AfterBlackOut();
}
