using Engine.Core;
using Engine.Input;

namespace Game.Tests;

/// <summary>Hands over at once to the mode chosen by the session it is in, for a screen that is one of two by the player's settings.</summary>
/// <param name="choose">Chooses the mode.</param>
public partial class ModeChosen(Func<GameSession, GameMode> choose) : GameMode
{
    /// <summary>Hands over to the choice of saved game.</summary>
    public ModeChosen() : this(Menus.MainMenu.SavesOf) { }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input) => choose(Session);
}
