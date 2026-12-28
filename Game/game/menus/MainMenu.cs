using System.Globalization;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Settings;

namespace Game.Menus;

/// <summary>A menu the title opens, in the modern look.</summary>
internal enum MainMenuItem
{
    SavedGames,
    Settings,
    Mods,
}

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
    public static ModernSheet Linked(this ModernSheet sheet, GameSession session, MainMenuItem here) =>
        sheet with
        {
            Links = [.. Enum.GetValues<MainMenuItem>().Select(item => Named(session, item))], LinkAt = (int)here,
            Side = session.Service<ReleaseCheck>().NewerRelease is null ? [Quit(session)] : [Quit(session), new(session.Text.Get("menus_update_available"), session.Text.Get("menus_update"), Lit: true)],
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

/// <summary>A saved game as the menus speak of it: where it was saved and when, how long it has been played, and what its card says.</summary>
internal sealed record SavedGame(ModernSave Card)
{
    /// <summary>The room it would be taken up in, played behind what is said of it; null where it cannot be.</summary>
    public LiveScene? Scene { get; init; }

    /// <summary>It as a question names it.</summary>
    public string Named => $"{Card.Place} ({(Card.Kind.Length > 0 ? $"{Card.Kind}, " : "")}{Card.Played})";

    /// <summary>The game in <paramref name="slot"/>.</summary>
    public static SavedGame In(GameSession session, int slot)
    {
        DateTime at = session.Saves.SavedAt(slot);
        return Of(session, session.Saves.Read(slot), When(session.Text, at));
    }

    /// <summary>What sets <paramref name="save"/> apart from the game as it is: that its world is laid out anew, and that it is on Hard.</summary>
    private static string KindOf(GameText text, SaveData save)
    {
        string? world = save.Layout is null ? null : text.Get("menus_changed_world");
        return string.Join(", ", new[] { world, HardModeRules.IsOn(save) ? ModernWords.Cased(text.Get("difficulty_hard")) : null }.OfType<string>());
    }

    /// <summary><paramref name="save"/>, with what is said beside how long it has been played.</summary>
    public static SavedGame Of(GameSession session, SaveData save, string beside)
    {
        int Has(string amount) => save.Amounts.GetValueOrDefault(amount);
        int Most(string amount) => save.Capacities.GetValueOrDefault(amount);
        WorldIndex world = session.WorldIndex;
        string? area = AreaOf(save, world);
        // The area by the name the map has it under, and one a mod adds by its own.
        string place = area is null ? session.Text.Get("menus_unknown_area") : session.Text.Find($"pause_area_{area}") ?? area.Replace('_', ' ');
        long minutes = save.PlayUpdates / 3600;
        string played = session.Text.Get("menus_played", ("hours", $"{minutes / 60}"), ("minutes", (minutes % 60).ToString("00", CultureInfo.InvariantCulture)));
        return new SavedGame(new ModernSave(
            area, CultureInfo.InvariantCulture.TextInfo.ToTitleCase(place.ToLowerInvariant()), KindOf(session.Text, save), beside, played, $"{Cinematics.Ending.CountItems(Most, save.Owned.Contains)}%",
            Has(Data.Amounts.Energy) % 100, Most(Data.Amounts.Energy) / 100, Has(Data.Amounts.Energy) / 100)) { Scene = CanBeTakenUp(save, world) ? LiveScene.Of(save) : null };
    }

    /// <summary>Whether the world has the place <paramref name="save"/> was saved at, and is still the one it was laid out for, as it may not be with a mod switched since.</summary>
    private static bool CanBeTakenUp(SaveData save, WorldIndex world) => world.HasEntry(save.Room, save.EntryPoint) && save.Layout?.Fits(world) != false;

    /// <summary>
    /// The area <paramref name="save"/> was saved in; null where the world has not its room, as one of a mod no longer
    /// played with: the game is listed all the same, to be copied or cleared.
    /// </summary>
    private static string? AreaOf(SaveData save, WorldIndex world) =>
        save.Layout?.Places.GetValueOrDefault(save.Room) is { } written ? RoomPlace.Read(written).Area
        : world.Rooms.Contains(save.Room) ? world.PlaceOf(save.Room).Area : null;

    /// <summary>The day of <paramref name="at"/>, as "Dec 3", in the order the language says it; its year said where it is not this one.</summary>
    private static string Day(GameText text, DateTime at) => text.Get("menus_day",
        ("month", text.Get("menus_months").Split(' ')[at.Month - 1]), ("day", $"{at.Day}")) + (at.Year == DateTime.Now.Year ? "" : $" {at.Year}");

    /// <summary>When <paramref name="at"/> was, as "Dec 3 12:30pm", or "3 déc. 12:30" in a language that counts the day's hours to 24.</summary>
    private static string When(GameText text, DateTime at) => $"{Day(text, at)} "
        + (text.Get("menus_clock") == "12" ? text.Get(at.Hour < 12 ? "menus_am" : "menus_pm", ("time", at.ToString("h:mm", CultureInfo.InvariantCulture))) : at.ToString("H:mm", CultureInfo.InvariantCulture));
}

/// <summary>
/// The top of the menus the title opens, as it is played: up from the page's first row stands the cursor on the
/// top, along which it goes to any of them, to a newer release and to the way out of the game; and each is pressed. L and R
/// turn what is nearest: a page's tabs where it has them, else from one menu to the next, round past either end, as the triggers
/// do whatever the page has. The way out asks first.
/// The settings of a paused game are <paramref name="here"/> none of these, and have the way out to the title alone.
/// </summary>
internal sealed class MenuTop(GameSession session, ModernScreen screen, MainMenuItem? here, Action moved, Action selected)
{
    private int? _at;
    private MenuQuestion? _quitting;

    private static readonly CornerButtons.Button[] Buttons = [new(Data.Controls.B, "menu_back"), new(Data.Controls.A, "mods_open")];

    /// <summary>What stands at the far end is done rather than opened.</summary>
    private static readonly CornerButtons.Button[] FarButtons = [new(Data.Controls.B, "menu_back"), Select];

    /// <summary>What confirm does on what is neither opened nor changed.</summary>
    public static CornerButtons.Button Select => new(Data.Controls.A, "menus_select");

    /// <summary>What confirm does on a saved game: plays it, or for the one last saved, goes on from there.</summary>
    public static CornerButtons.Button Play(bool latest) => new(Data.Controls.A, latest ? "menus_continue" : "menus_play");

    /// <summary>What confirm does on what the game begins with once more is chosen.</summary>
    public static CornerButtons.Button Next => new(Data.Controls.A, "menus_next");

    /// <summary>What confirm does on a setting that is on or off.</summary>
    public static CornerButtons.Button Change => new(Data.Controls.A, "menu_hint_change");

    /// <summary>What lifts a paused game's settings off the room while it is held.</summary>
    public static CornerButtons.Button SeeRoom => new(Data.Controls.Y, "menus_see_room");

    /// <summary>Puts a setting back as a new player has it.</summary>
    public static CornerButtons.Button Reset => new(Data.Controls.X, "menus_reset");

    /// <summary>Whether it is asking whether to quit, in the page's place.</summary>
    public bool Asking => _quitting is not null;

    /// <summary>Whether the corner's buttons are its own, the cursor being on it or a question asked.</summary>
    public bool HasCorner => Asking || _at is not null;

    /// <summary>Where the menu goes on to, once it is to be left, and whether that is another of those along the top.</summary>
    public (Func<GameMode?> Then, bool ToLinked)? Goes { get; private set; }

    /// <summary>Plays one update; whether it is spent. The cursor goes up to the top from the page's <paramref name="first"/> row alone.</summary>
    public bool Step(GameInput input, bool first)
    {
        ModernPage page = screen.Page;
        if (_quitting is { } question)
        {
            if (question.Step(input) is not { } yes)
                return true;
            _quitting = null;
            if (yes)
                Goes = (() =>
                {
                    if (here is null)
                        return new TitleMode();
                    screen.Layer.GetTree().Quit();
                    return null;
                }, false);
            return true;
        }

        (int all, int links) = page.Top;
        if (all == 0)
            return false;
        if (input.Pointer.Pressed && page.LinkAt(input.Pointer) is { } pressed)
            return Take(pressed, links);
        bool Asks(GameAction menu, GameAction turn) => input.WasPressed(menu) || (!page.TurnsTabs && input.WasPressed(turn));
        int by = links == 0 ? 0 : Asks(Data.Actions.MenuPrevious, Data.Actions.MenuPageLeft) ? links - 1 : Asks(Data.Actions.MenuNext, Data.Actions.MenuPageRight) ? 1 : 0;
        if (by != 0)
            return Take((Here + by) % links, links);

        if (_at is not { } at)
        {
            if (!first || !input.WasAsked(GameAction.MenuUp))
                return false;
            moved();
            Stand(Here);
            return true;
        }

        screen.Corner.Show(at < links ? Buttons : FarButtons);
        if (screen.Corner.Pressed(input, Data.Controls.A))
            return Take(at, links);
        // Going back leaves the menu from here as from its first row, a pointer moved takes the cursor with it, and L and R
        // that turn no menus turn the page's tabs.
        if (input.AsksBack || input.WasPressed(Data.Actions.MenuPageLeft) || input.WasPressed(Data.Actions.MenuPageRight) || input.Pointer.Moved || input.Pointer.Pressed)
        {
            Stand(null);
            return false;
        }

        if (input.WasPressed(GameAction.Confirm))
            return Take(at, links);
        if (input.WasAsked(GameAction.MenuDown))
        {
            moved();
            Stand(null);
            return true;
        }

        // What is at the far end stands from the right.
        int[] across = [.. Enumerable.Range(0, links), .. Enumerable.Range(links, all - links).Reverse()];
        int side = input.WasAsked(GameAction.MenuLeft) ? -1 : input.WasAsked(GameAction.MenuRight) ? 1 : 0;
        int to = across[Math.Clamp(Array.IndexOf(across, at) + side, 0, all - 1)];
        if (to != at)
        {
            moved();
            Stand(to);
        }

        return true;
    }

    /// <summary>Where the cursor comes up to along the top: the menu it is on, or the first thing there.</summary>
    private int Here => (int)(here ?? 0);

    private void Stand(int? at)
    {
        _at = at;
        screen.Page.StandOnTop(at);
    }

    private void Declined() => session.Sounds.Request(Data.Sounds.MenuBack, channel: "menu");

    private bool Take(int at, int links)
    {
        Stand(null);
        if (links > 0 && at == Here)
            return true;
        selected();
        if (at < links)
        {
            screen.Page.Light(at);
            Goes = (() => MainMenu.Opened((MainMenuItem)at), true);
        }
        else if (at == links)
            _quitting = here is null
                ? new MenuQuestion(screen, session.Text, "menus_quit_to_title_ask", moved, selected, Declined, "menus_quit_costs")
                : new MenuQuestion(screen, session.Text, "menus_quit_ask", moved, selected, Declined);
        else
            Godot.OS.ShellOpen(session.Service<ReleaseCheck>().NewerRelease?.Page ?? throw new InvalidOperationException("The update is taken with no newer release."));
        return true;
    }
}

/// <summary>
/// A question asked in the place of a menu's page, answered by what it asks to do or by leaving it be, which is chosen first, so
/// that a stray press does nothing; going back leaves it be.
/// </summary>
internal sealed class MenuQuestion
{
    private static readonly CornerButtons.Button[] Buttons = [new(Data.Controls.B, "mods_cancel"), new(Data.Controls.A, "mods_confirm")];

    private readonly ModernScreen _screen;
    private readonly GameText _text;
    private readonly string _asks;
    private readonly string? _costs;
    private readonly Action _moved, _selected, _declined;
    private bool _yes, _left;

    /// <summary>Asks the words named <paramref name="asks"/>, saying under them those named <paramref name="costs"/>.</summary>
    public MenuQuestion(ModernScreen screen, GameText text, string asks, Action moved, Action selected, Action declined, string? costs = null)
    {
        (_screen, _text, _asks, _moved, _selected, _declined, _costs) = (screen, text, asks, moved, selected, declined, costs);
        Show();
    }

    /// <summary>The answer <paramref name="input"/> goes to, of two side by side: whether the first; null where it goes to neither.</summary>
    public static bool? Turned(GameInput input) => input.WasAsked(GameAction.MenuLeft) ? true : input.WasAsked(GameAction.MenuRight) ? false : null;

    /// <summary>Plays one update; the answer, once there is one: no, the page then back in its place, or yes, once all has gone dark.</summary>
    public bool? Step(GameInput input)
    {
        if (_left)
            return _screen.Ended ? true : null;
        CornerButtons corner = _screen.Corner;
        corner.Show(Buttons);
        (int? pointed, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : _screen.Page.RowAt(input.Pointer));
        bool yes = pointed is { } row ? row == 0 : Turned(input) ?? _yes;
        if (yes != _yes)
        {
            _yes = yes;
            _moved();
            Show();
        }

        bool back = input.AsksBack || corner.Pressed(input, Data.Controls.B);
        if (!back && !taken && !input.WasPressed(GameAction.Confirm) && !corner.Pressed(input, Data.Controls.A))
            return null;
        if (!back && _yes)
        {
            _selected();
            _left = true;
            _screen.End();
            return null;
        }

        _declined();
        _screen.Page.Ask(null);
        return false;
    }

    private void Show() => _screen.Page.Ask(new ModernSheet(_text.Get(_asks), Answers(_text, "menus_quit"), _yes ? 0 : 1) { Asks = true, Notice = _costs is { } costs ? _text.Get(costs) : null });

    /// <summary>The two answers: what is asked about, by the words named <paramref name="does"/>, and leaving it be.</summary>
    public static ModernRow[] Answers(GameText text, string does) => [new(ModernWords.Cased(text.Get(does))), new(ModernWords.Cased(text.Get("mods_cancel")))];
}
