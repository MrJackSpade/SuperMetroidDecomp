using Engine.Core;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// The title at rest as the cartridge's menus are styled (<see cref="TitleRestLook"/>): PRESS START blinking, and MODS,
/// SETTINGS, QUIT and UPDATE as buttons in the display's corners.
/// </summary>
public partial class PlainTitleRestLook : TitleRestLook
{
    /// <summary>The look, hidden until it is shown.</summary>
    /// <param name="session">The game, whose letterings and pause screen's pieces it is drawn with.</param>
    /// <param name="data">The options' data, already read.</param>
    internal PlainTitleRestLook(GameSession session, OptionsMenuData data) : base(session, data) { }

    /// <inheritdoc/>
    public override bool OffersCorner => true;

    /// <summary>The prompt blinks, on the beat of the theme where it plays.</summary>
    /// <inheritdoc/>
    private protected override void FadeAtRest()
    {
        _prompt.Modulate = new Color(1, 1, 1, Bars is { } bars && _age - _rest.PromptWait >= _rest.PromptFadeIn ? PromptOnTheBeat(bars) : PromptAlpha(_rest, _age));
        _corner.Modulate = new Color(1, 1, 1, CornerAlpha(_rest, _age));
    }

    /// <inheritdoc/>
    private protected override void LayLook(TitleMark mark, string? update)
    {
        string start = _session.Text.Get(mark == TitleMark.None ? "title_menu_tap" : "title_menu_start");
        (Node2D prompt, int width) = Tight(_session.Content, "Words", start, OptionsMenuLook.Lettering.Large, 0, _rest.PromptY);
        prompt.Position = prompt.Position with { X = (OptionsMenuLook.ScreenWidth - width) / 2 };
        _prompt.AddChild(prompt);

        int right = Mathf.FloorToInt(_display.End.X) - CornerInset;
        int bottom = CornerWordsY(_display);
        Rect2 quit = LayButton(TitleSpot.Quit, Controls.Select, _session.Text.Get("title_menu_quit"), mark, right, bottom);
        Rect2 settings = LayButton(TitleSpot.Settings, Controls.X, _session.Text.Get("title_menu_options"), mark, (int)quit.Position.X - CornerGap, bottom);
        LayButton(TitleSpot.Mods, Controls.L, _session.Text.Get("title_menu_mods"), mark, (int)settings.Position.X - CornerGap, bottom);
        if (update is not null)
            LayButton(TitleSpot.Update, Controls.Y, _session.Text.Get("title_menu_update", ("version", update)), mark, right, Mathf.CeilToInt(_display.Position.Y) + CornerInset, _lit);
    }
}
