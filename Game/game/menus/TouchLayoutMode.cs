using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen the player moves and resizes the controls laid over play on (#5084), come to from the options' Touch page,
/// as the engine has it (<see cref="TouchLayoutScreen"/>): in the menus' small lettering, with the options' sound of a choice.
/// The controls are as they stand over play. Opened from the options in the menus' modern look it is
/// <see cref="ModernTouchLayoutMode"/>.
/// </summary>
/// <param name="over">The options menu it was opened from, kept beneath it and handed back to.</param>
public partial class TouchLayoutMode(GameMode over) : TouchLayoutScreen(over), Settings.IShownUnfiltered
{
    /// <summary>The screen opened over <paramref name="over"/> in <paramref name="session"/>: the modern menus' over their options, else this one.</summary>
    /// <param name="over">What it is opened from, kept beneath it and handed back to.</param>
    /// <param name="session">The game.</param>
    public static TouchLayoutMode Over(GameMode over, GameSession session) =>
        over is OptionsMenuMode && MainMenu.Drawn(session) ? new ModernTouchLayoutMode(over) : new TouchLayoutMode(over);

    /// <summary>What <see cref="Look"/> gives, made the first time it is asked for.</summary>
    private MenuTouchLook? _look;

    /// <inheritdoc/>
    protected override TouchLook Look => _look ??= new MenuTouchLook(Session.Content);

    /// <summary>As tall as the HUD's own strip, so that the controls stand from the title's settings where play has them.</summary>
    protected override int StripWithNoPlay => Session.Content.LoadTexture(Session.Content.Data<Rebirth.Values.Game.HudValues>("hud/hud.json").Template).GetHeight();

    /// <inheritdoc/>
    protected override string ChoiceSound => Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).SelectSound;
}
