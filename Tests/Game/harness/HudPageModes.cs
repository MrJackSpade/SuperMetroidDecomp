using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Menus;
using Game.Settings;

namespace Game.Tests;

/// <summary>The game over page, come to with a style of the HUD.</summary>
public partial class GameOverWithHud : GameMode
{
    /// <summary>The HUD's style.</summary>
    public required string Style { get; init; }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        new PlayerChoices(Session.Configuration).HudStyle = Style;
        return GameOverMode.Of(Session, Session.Service<Game.Settings.HudStyles>());
    }
}

/// <summary>Saves a game in the gunship, sets the HUD's style and shows the map of where it was saved.</summary>
/// <param name="style">The style, a mod's or one of the game's own.</param>
public partial class SavedThenMap(string style) : GameMode
{
    /// <summary>With the style of a mod's HUD made here.</summary>
    public SavedThenMap() : this(MadeHud.Style) { }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        new PlayerChoices(Session.Configuration).HudStyle = style;
        Session.Saves.Write(Session.Slot, SaveData.Capture(Session, Data.Gunship.Room, Data.Gunship.EntryPoint));
        return SaveMapMode.Of(Session, Session.Service<Game.Settings.HudStyles>()) ?? throw new InvalidOperationException("The game just saved has no map.");
    }
}
