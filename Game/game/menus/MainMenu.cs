using System.Globalization;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The menus the title opens, which each lists along its top so that any goes straight to the others, and
/// what is said of a saved game in them. Its words are written here: the game's text has none of them as they read here.
/// </summary>
internal static class MainMenu
{
    /// <summary>Whether the menus are drawn in a modern look now: never where play is held to the cartridge's.</summary>
    public static bool Drawn(GameSession session) => !CartridgePlay.Holds(session);

    /// <summary>
    /// <paramref name="sheet"/> with the title's menus along its top, on <paramref name="here"/>, and at their far end the way
    /// out of the game, and a newer release where <paramref name="session"/> knows of one.
    /// </summary>
    public static ModernSheet Linked(this ModernSheet sheet, GameSession session, ReleaseCheck release, MainMenuItem here) =>
        sheet with
        {
            Links = [.. Enum.GetValues<MainMenuItem>().Select(item => Named(session, item))], LinkAt = (int)here,
            Side = release.NewerRelease is null ? [Quit(session)] : [Quit(session), new(session.Text.Get("menus_update_available"), session.Text.Get("menus_update"), Lit: true)],
        };

    /// <summary>The way out of a paused game, at the far end of its settings' top.</summary>
    public static ModernSide QuitToTitle(GameSession session) => new(session.Text.Get("menus_quit_to_title"), session.Text.Get("menus_quit"), Leaves: true);

    private static ModernSide Quit(GameSession session) => new(session.Text.Get("menus_quit"), session.Text.Get("menus_quit"), Leaves: true);

    /// <summary>What <paramref name="item"/> is called along the top.</summary>
    public static string Named(GameSession session, MainMenuItem item) => ModernWords.Cased(session.Text.Get(item switch
    {
        MainMenuItem.SavedGames => "menus_saves",
        MainMenuItem.Settings => "menu_options",
        _ => "mods_heading",
    }));

    /// <summary>The choice of saved game: the menus' own (<see cref="SavedGamesMode"/>), or the cartridge's where play is held to it.</summary>
    public static GameMode SavesOf(GameSession session) => Drawn(session) ? new SavedGamesMode() : new FileSelectMode();

    /// <summary>The menu <paramref name="item"/> is.</summary>
    public static GameMode Opened(MainMenuItem item) => item switch
    {
        MainMenuItem.SavedGames => new SavedGamesMode(),
        MainMenuItem.Settings => OptionsMenuMode.AtHome(),
        _ => new ModsMode(),
    };
}
