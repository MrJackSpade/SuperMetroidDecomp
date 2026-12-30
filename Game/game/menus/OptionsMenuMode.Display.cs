using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <content>
/// The window's and the renderer's rows, the folder's pages, and starting the game again for what needs it.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>
    /// On a computer, the rows of the window (#4446): its RESOLUTION, held while it fills the screen, and FULL SCREEN.
    /// They are the machine's, as the buttons are, and kept with the options.
    /// </summary>
    private OptionsRow[] WindowRows()
    {
        if (!GameLoop.WindowIsSettable)
            return [];
        return
        [
            // The shape holds in full screen too (#4645); the size there is the screen's own.
            Make.Of("Display:AspectRatio") with { Shows = () => new WindowShape(Configuration).AspectRatio.Replace('X', ':') },
            ResolutionRow(),
            Make.Of("Display:FullScreen"),
        ];
    }

    /// <summary>
    /// Where the renderer is chosen in the game (<see cref="Renderer.AreChosen"/>), its rows: RENDERER, what the game is drawn with from its
    /// next start, and under it IN USE, what it is drawn with now, Godot's own fallbacks taken. The machine's, as the
    /// window's rows are.
    /// </summary>
    private OptionsRow[] RendererRows()
    {
        if (!Renderer.AreChosen)
            return [];

        // A renderer chosen other than the one the game started with is drawn with from its next start: while one is,
        // the page says so, and RESTART tells that the game starts again, and then starts it with it.
        OptionsRow[] restart = RendererAwaitsStart() ? [new(Words(RestartPage), () => "", OnConfirm: () => Book.Show(Book.Named(RestartPage)), Sub: true, About: Make.About(RestartPage))] : [];
        return
        [
            // The rows go by the renderer chosen, RESTART among them, so the page is laid out again as it is stepped.
            .. Make.Renderer(() => Book.Show(Book.Page, Book.Row)),
            .. restart,
        ];
    }

    /// <summary>Whether the renderer chosen is other than the one the game started with, and so is drawn with from its next start.</summary>
    private bool RendererAwaitsStart() => Renderer.AreChosen && Renderer.AwaitsStart(new Engine.Settings.StandardSettings(Configuration).ChosenRenderer);

    /// <summary>Keeps what was set, the options saved, and starts the game again.</summary>
    private void StartAgain()
    {
        Keep();
        Session.Options.Save();
        Renderer.StartAgain();
    }

    /// <summary>
    /// At home on Android, the page of the folder the saves, the mods and the options are kept in (#5091): where it is, and a row to
    /// choose another, which starts the game again, as it asks for one before anything in it is opened
    /// (<see cref="ChosenFolderScreen"/>).
    /// </summary>
    private OptionsPage[] FolderPages()
    {
        if (!AtHomeScreen || PlayerFiles.Choice is not { } choice)
            return [];
        // Its steps are set apart, so that a long one is wrapped between them.
        string notice = choice.Folder is { } folder
            ? Session.Text.Get("menu_folder_notice", ("folder", SharedStorage.NameOf(folder).Replace("/", " / ", StringComparison.Ordinal).ToUpperInvariant()))
            : Words("menu_folder_own");
        return
        [
            Page(FolderPage, [new(Words(FolderRestartPage), () => "", OnConfirm: () => Book.Show(Book.Named(FolderRestartPage)))], notice: notice),
            Page(FolderRestartPage, [new(Words("menu_ok"), () => "", OnConfirm: () =>
            {
                choice.AskAgain();
                StartAgain();
            })], within: FolderPage, notice: Words("menu_restart_notice")) with { OnlyTells = true },
        ];
    }

    /// <summary>The row of the window's size, the one its shape has of its own: held while the window fills the screen.</summary>
    private OptionsRow ResolutionRow() => Make.Of(WindowShape.ResolutionPath) with
    {
        Shows = () => ResolutionWords($"{new WindowShape(Configuration).ResolutionNow}"), Changes = by => new WindowShape(Configuration).StepResolution(by),
        Locked = () => FullScreen, HeldWhy = Make.WordsIfHad("menu_held_full_screen"), Differs = () => new WindowShape(Configuration).ResolutionDiffers, Restores = () => new WindowShape(Configuration).RestoreResolution(),
    };
}
