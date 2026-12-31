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
/// The folder's pages, and starting the game again for what needs it.
/// </content>
public partial class OptionsMenuMode
{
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

}
