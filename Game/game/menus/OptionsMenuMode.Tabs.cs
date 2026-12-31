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
/// The row of tabs: which page is a tab, what the row shows, and the presses on it.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>
    /// <paramref name="kind"/> as a tab of the CONFIGURATION page, headed with its name: its own rows, then each page among
    /// <paramref name="under"/> it opens that is grouped in its tab, as a group of rows under that page's heading, in
    /// place of the row that opens it; then the mods' options shown there; with what those pages say.
    /// </summary>
    /// <param name="kind">The page of a kind of setting, as it stands at home.</param>
    /// <param name="under">Every page another opens, among which its own are found.</param>
    private OptionsPage Tab(OptionsPage kind, OptionsPage[] under)
    {
        Dictionary<string, OptionsPage> named = under.ToDictionary(page => page.Name);
        OptionsPage[] grouped = [.. kind.Rows.Select(row => row.Opens is { } opens && named.TryGetValue(opens, out OptionsPage? opened) && opened.Grouped ? opened : null).OfType<OptionsPage>()];
        HashSet<string> groupedNames = [.. grouped.Select(page => page.Name)];
        OptionsRow[] own = [.. kind.Rows.Where(row => row.Opens is not { } opens || !groupedNames.Contains(opens))];
        string said = string.Join(" ", grouped.Select(page => page.Notice).OfType<string>());
        return kind with
        {
            Heading = Words(ConfigurationPage), Within = null, Notice = said.Length > 0 ? said : kind.Notice,
            Rows = [.. own, .. grouped.SelectMany(page => page.Rows.Select(row => row with { Group = page.Heading })), .. ModRows(kind)],
        };
    }

    /// <summary>Whether <paramref name="page"/> is one of the CONFIGURATION page's tabs.</summary>
    /// <param name="page">A place among the pages, the tabs being the first of them there.</param>
    private protected bool IsTab(int page) => Tabbed && page < _tabCount;

    /// <summary>Whether <paramref name="page"/> is a first page, which no other opened: the first, or a tab.</summary>
    /// <param name="page">A place among the pages.</param>
    private protected bool IsFirst(int page) => page == 0 || IsTab(page);

    /// <summary>The tab <paramref name="page"/> is, or is opened from.</summary>
    /// <param name="page">A place among the pages; one no tab leads to is an error.</param>
    private int TabOf(int page)
    {
        while (!IsTab(page))
            page = Book.Named(Book.Pages[page].Within ?? throw new InvalidOperationException($"The page \"{Book.Pages[page].Name}\" is opened from no tab."));
        return page;
    }

    /// <summary>The row of tabs as it now stands: QUIT TO TITLE at its end in game; at home none, B BACK leaving.</summary>
    private OptionsTabs TabsShown() =>
        new(_tabNames, TabsAlone ? null : Words("menu_quit_to_title"), TabOf(Book.Page), _quitChosen, IsTab(Book.Page) && _onTabs, IsTab(Book.Page));

    /// <summary>Shows the row of tabs again, the page laid out again with it.</summary>
    private void ShowTabs() => (_tabsLook ?? throw NotShown()).ShowTabs(TabsShown());

    /// <summary>Turns to the tab <paramref name="tab"/>, the cursor on the row of tabs, or on the tab's first row where not <paramref name="onTabs"/>.</summary>
    /// <param name="tab">Which tab, the first being 0; not QUIT TO TITLE.</param>
    /// <param name="onTabs">Whether the cursor goes to the row of tabs.</param>
    private protected void TurnToTab(int tab, bool onTabs = true)
    {
        (_quitChosen, _onTabs) = (false, onTabs);
        Book.Show(tab);
    }

    /// <summary>
    /// The CONFIGURATION page's row of tabs: a press on a tab turns to it, and on QUIT TO TITLE, in game, leaves.
    /// On the row, left and right turn from tab to tab, the page showing each, and on to QUIT TO TITLE in game; down or
    /// confirm go down to the settings, or on QUIT TO TITLE leave; and cancel leaves at home, but in game does nothing, as it
    /// leaves no menu while the game is paused (#4752). On a setting, cancel and up from the first go back up to the row.
    /// What it does not take (null) the page takes as any other.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    private GameMode? StepTabs(GameInput input)
    {
        ITabbedOptionsLook look = _tabsLook ?? throw NotShown();
        if (input.Pointer.Pressed && look.TabAt(input.Pointer) is { } pressed)
        {
            if (pressed == _tabCount)
                return Quit();
            Sound(menu => menu.MoveSound);
            TurnToTab(pressed);
            return this;
        }

        if (!_onTabs)
        {
            if (!input.AsksBack && !(input.WasAsked(GameAction.MenuUp) && Book.Row == 0))
                return null;
            Sound(_ => ToTabsSound(input.AsksBack));
            _onTabs = true;
            ShowTabs();
            return this;
        }

        // At home, cancel on the row leaves, as on any first page there.
        if (TabsAlone && input.AsksBack)
            return null;

        int stop = _quitChosen ? _tabCount : Book.Page;
        int by = input.WasAsked(GameAction.MenuRight) ? 1 : input.WasAsked(GameAction.MenuLeft) ? -1 : 0;
        if (by != 0)
        {
            // At home the row ends at its last tab: there is no QUIT TO TITLE after it.
            int to = Math.Clamp(stop + by, 0, TabsAlone ? _tabCount - 1 : _tabCount);
            if (to == stop)
                return this;
            Sound(menu => menu.MoveSound);
            if (to < _tabCount)
                TurnToTab(to);
            else
            {
                _quitChosen = true;
                ShowTabs();
            }

            return this;
        }

        bool confirm = input.WasPressed(GameAction.Confirm);
        if (_quitChosen)
            return confirm ? Quit() : this;
        if (confirm || input.WasAsked(GameAction.MenuDown))
        {
            Sound(menu => menu.MoveSound);
            // The look is shown the first row too, not only told the cursor left the tabs: it keeps the row it last
            // showed, which a page left from further down would still band.
            _onTabs = false;
            Book.Show(Book.Page);
            return this;
        }

        // A pointer moving onto a setting goes down to it, as the page takes it.
        if (look.RowAt(input.Pointer) is not null && (input.Pointer.Moved || input.Pointer.Pressed))
        {
            _onTabs = false;
            ShowTabs();
            return null;
        }

        return this;
    }
}
