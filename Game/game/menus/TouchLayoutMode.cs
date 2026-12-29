using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen the player moves and resizes the controls laid over play on (#5084), come to from the options' Touch page,
/// as the engine has it (<see cref="TouchLayoutScreen"/>): in the menus' small lettering, with the options' sound of a choice.
/// Its own two buttons are the modern menus' where the options are; the controls are as they stand over play.
/// </summary>
/// <param name="over">The options menu it was opened from, kept beneath it and handed back to.</param>
public partial class TouchLayoutMode(GameMode over) : TouchLayoutScreen(over), Settings.IShownUnfiltered
{
    /// <summary>Whether the options it was opened from are the modern ones.</summary>
    private bool Modern => Keeps is OptionsMenuMode && MainMenu.Drawn(Session);

    /// <inheritdoc/>
    protected override TouchLook Look => MenuTouchLook.Instance;

    /// <inheritdoc/>
    protected override Color Marks => Modern ? ModernTheme.Now.Accent : base.Marks;

    /// <inheritdoc/>
    protected override TouchButton MakeButton(string words) => Modern ? new ModernTouchButton(ModernWords.Cased(words)) : base.MakeButton(words);

    /// <summary>As tall as the HUD's own strip, so that the controls stand from the title's settings where play has them.</summary>
    protected override int StripWithNoPlay => Session.Content.LoadTexture(Session.Content.Data<Rebirth.Values.Game.HudValues>("hud/hud.json").Template).GetHeight();

    /// <inheritdoc/>
    protected override string ChoiceSound => Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).SelectSound;
}
