using System.Globalization;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The top of the menus the title opens, as it is played: up from the page's first row stands the cursor on the
/// top, along which it goes to any of them, to a newer release and to the way out of the game; and each is pressed. L and R
/// turn what is nearest: a page's tabs where it has them, else from one menu to the next, round past either end, as the triggers
/// do whatever the page has. The way out asks first.
/// The settings of a paused game are <paramref name="here"/> none of these, and have the way out to the title alone.
/// </summary>
internal sealed class MenuTop(GameSession session, ReleaseCheck release, ModernScreen screen, MainMenuItem? here, Action moved, Action selected)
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
            Goes = (() => MainMenu.Opened(session, (MainMenuItem)at), true);
        }
        else if (at == links)
            _quitting = here is null
                ? new MenuQuestion(screen, session.Text, "menus_quit_to_title_ask", moved, selected, Declined, "menus_quit_costs")
                : new MenuQuestion(screen, session.Text, "menus_quit_ask", moved, selected, Declined);
        else
            Godot.OS.ShellOpen(release.NewerRelease?.Page ?? throw new InvalidOperationException("The update is taken with no newer release."));
        return true;
    }
}
