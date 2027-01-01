using Engine.Configuration;
using Engine.Settings;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// Where the renderer is chosen in the game (<see cref="Engine.Core.Renderer.AreChosen"/>), its rows: RENDERER, what the game is
/// drawn with from its next start, and under it IN USE, what it is drawn with now, Godot's own fallbacks taken. A renderer
/// chosen other than the one the game started with is drawn with from its next start: while one is, the page says so, and
/// RESTART tells on a page of its own that the game starts again, so that it is not taken for a fault (#4898), and then starts it
/// with it. The machine's, as the window's rows are.
/// </summary>
[SettingRows("Display:Renderer")]
public sealed partial class GameRendererRows : SettingsRows
{
    /// <summary>RENDERER as chosen, by its choice's name.</summary>
    [Configuration("Display:Renderer")]
    private partial string Chosen { get; }

    /// <summary>Whether the renderer chosen is other than the one the game started with, and so is drawn with from its next start.</summary>
    private bool AwaitsStart() => Engine.Core.Renderer.AreChosen && Engine.Core.Renderer.AwaitsStart(StandardSettings.RendererNamed(Chosen));

    /// <summary>The rows go by the renderer chosen, RESTART among them, so the page is laid out again as it is stepped.</summary>
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => !Engine.Core.Renderer.AreChosen ? [] :
    [
        .. Make.Renderer(Setting, Menu.LayOut),
        .. (OptionsRow[])(AwaitsStart()
            ? [new(Words(OptionsMenuMode.RestartPage), () => "", OnConfirm: () => Menu.Show(OptionsMenuMode.RestartPage), Sub: true, About: Make.About(OptionsMenuMode.RestartPage))]
            : []),
    ];

    /// <inheritdoc/>
    protected override string? NoticeNow() => AwaitsStart() ? Words("menu_renderer_next_start") : null;

    /// <summary>RESTART's page, which tells that the game is about to start again, and has it start once confirmed.</summary>
    /// <inheritdoc/>
    protected override OptionsPage[] MadePages() =>
        [new(OptionsMenuMode.RestartPage, Words(OptionsMenuMode.RestartPage), [new(Words("menu_ok"), () => "", OnConfirm: StartAgain)], Notice: Words("menu_restart_notice"), OnlyTells: true)];

    /// <summary>Keeps what was set, the options saved, and starts the game again.</summary>
    private void StartAgain()
    {
        Menu.Keep();
        Session.Options.Save();
        Engine.Core.Renderer.StartAgain();
    }
}
