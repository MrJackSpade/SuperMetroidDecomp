using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The settings (<see cref="OptionsMenuMode"/>) as a page of the modern looks every main menu shares
/// (<see cref="ModernSettingsLook"/>), at the title or on a sheet dropped over the paused game: the same settings arranged
/// its own way. The display's is a tab of its own, so that GRAPHICS has less to scroll; what makes the game wait has a tab;
/// the sound's and the words' share one; the presets and a page that finds a setting, or lists those changed, are its
/// alone; and the mods' options a mod asks to be shown there stand on its tabs. It is what it was when the settings were
/// opened: TAS SYNC, which has the menus as the cartridge's, can be switched on them.
/// </summary>
public partial class ModernSettingsMode : OptionsMenuMode
{
    /// <summary>What draws the pages; null until the menu is shown.</summary>
    private ModernSettingsLook? _modern;

    /// <summary>The top of the page, where the title's menus are listed.</summary>
    private MenuTop? _top;

    /// <summary>The HUD hidden while the sheet is down, which it would be drawn over, as it is over the game's whole picture; shown while it is lifted from the room, and again as it goes.</summary>
    private Engine.Ui.GameHud? _hiddenHud;

    /// <summary>What the Find page looks for in the settings' names; empty where it lists those changed.</summary>
    private string _find = "";

    /// <summary>The tab the Find page was opened from, which it goes back to.</summary>
    private string? _findFrom;

    /// <summary>What a button given on the Mapping page took from other actions, and the page and the row it was given on, which it is said on until the cursor goes.</summary>
    private (string Words, int Page, int Row)? _moved;

    /// <summary>Whether the sheet was lifted by a click or a tap on its button, and stays so until the next.</summary>
    private bool _liftedByTap;

    /// <summary>The settings laid over <paramref name="over"/>, the pause screen of the game being played, or at home with none; <paramref name="room"/> names the room played.</summary>
    internal ModernSettingsMode(GameMode? over, string room) : base(over, room) { }

    /// <summary>The settings come to from the title, in this look whatever the menus are drawn in.</summary>
    internal static ModernSettingsMode AtHome() => new(null, "");

    private ModernSettingsLook Modern => _modern ?? throw NotShown();

    /// <summary>Whether they are on a sheet dropped over the pause screen.</summary>
    private bool OnSheet => Ring is not null;

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (_hiddenHud is { } hud && IsInstanceValid(hud))
            hud.Visible = true;
        _hiddenHud = null;
        base._ExitTree();
    }

    /// <summary>In the modern look the display's is a tab of its own, so that GRAPHICS has less to scroll.</summary>
    /// <inheritdoc/>
    private protected override string[] GroupedNow => [LightingPage, HudPage, GamepadPage];

    /// <summary>The sheet has QUIT TO TITLE at the top's far end, so the row of tabs has none, there or at home.</summary>
    /// <inheritdoc/>
    private protected override bool TabsAlone => true;

    /// <summary>The HUD is hidden while the sheet is down, which it would be drawn over, as it is over the game's whole picture.</summary>
    /// <inheritdoc/>
    private protected override IOptionsLook LayLook(int depth)
    {
        if (OnSheet && Keeps is PauseScreen { Playing.Hud: { Visible: true } hud })
        {
            hud.Visible = false;
            _hiddenHud = hud;
        }

        return _modern = new ModernSettingsLook(this, Session, _hudStyles, _release, depth, paused: OnSheet) { FilterOf = PresetAt };
    }

    /// <inheritdoc/>
    private protected override int? StepAt(Godot.Vector2I at) => Modern.StepAt(at);

    /// <summary>The look comes of itself.</summary>
    /// <inheritdoc/>
    private protected override void ComeUp()
    {
    }

    /// <summary>
    /// The page that finds a setting, and the one that puts back all: under what is looked for,
    /// the settings of <paramref name="pages"/> with it in their names, or with nothing looked for those that are other than
    /// a new player has them; each is set there as on its own page, in a group named as its tab.
    /// </summary>
    private protected override IEnumerable<OptionsPage> PagesBesideTabs(OptionsPage[] pages)
    {
        (OptionsPage Page, string Tab)[] looked = [.. pages.Take(_tabCount).Zip(_tabNames), .. pages.Where(page => page.Name == TouchPage).Select(page => (page, page.Heading))];
        OptionsRow[] all = [.. looked.SelectMany(each => each.Page.Rows.Where(row => row.Binds is null && !row.Leaves && !row.Reports).Select(row => row with { Group = each.Tab, Sub = false }))];
        OptionsRow[] changed = [.. all.Where(CanRestore)];
        bool finds = _find.Length > 0;
        OptionsRow[] found = finds ? [.. all.Where(row => row.Name.Contains(_find, StringComparison.CurrentCultureIgnoreCase))]
            : changed.Length > 0 ? [.. changed, Make.Opener(ResetAllPage)] : [];
        string within = _findFrom ?? pages[0].Name;
        yield return Page(FindPage,
            [new(Words("menu_search"), () => _searchTyping?.Entry is { } entry ? $"{entry.Text}|" : finds ? _find : Words("menu_search_any"), OnConfirm: () => AskSearch(_find, Find)), .. found],
            within: within, backTo: 0, notice: found.Length > 0 ? finds ? null : Words("menu_find_changed") : Words(finds ? "menu_find_nothing" : "menu_find_unchanged"));
        if (changed.Length > 0)
        {
            yield return Page(ResetAllPage,
            [
                new(Words("menu_reset_all"), () => "", OnConfirm: () =>
                {
                    foreach (OptionsRow row in changed)
                        row.Restores!();
                    ShownSettings.Apply(Session);
                    Book.Show(Book.Named(FindPage));
                }),
            ], within: FindPage, notice: Session.Text.Get("menu_reset_all_notice", ("settings", string.Join(", ", changed.Select(row => ModernWords.Cased(Session.Text, row.Name))))));
        }
    }

    /// <summary>Shows the settings whose names hold <paramref name="typed"/>.</summary>
    private void Find(string typed)
    {
        _find = typed.Trim();
        Book.Show(Book.Named(FindPage));
    }

    /// <summary>
    /// The rows of the tab <paramref name="tab"/> that are mods' options, those of a mod together under its name, of the
    /// mods played with now. An option that changes play is no setting of the game's, and stays on its mod's page.
    /// </summary>
    private protected override IEnumerable<OptionsRow> ModRows(string tab) =>
        from mod in Session.Mods.All
        where Session.Mods.IsPlayedWith(mod)
        from option in mod.Options
        where !option.ChangesPlay && option.SettingsTab is { } asked && ModTabs.GetValueOrDefault(asked) == tab
        select ModRow(mod, option);

    private OptionsRow ModRow(InstalledMod mod, InstalledOption option)
    {
        InstalledMods mods = Session.Mods;
        bool first = mod.Manifest.Options!.First(each => each.Id == option.Id).On;
        bool IsOn() => mods.Find(mod.Id).Options.First(each => each.Id == option.Id).On;
        string from = $"{ModernWords.Cased(Session.Text, Words("menu_about_from_mod"))} {mod.Manifest.Name}.";
        return new OptionsRow(ModernWords.AsOption(Session.Text, option.Name), () => Make.OnOff(IsOn()), _ => mods.SwitchOption(mod.Id, option.Id, !IsOn()), IsOn: IsOn,
            Group: mod.Manifest.Name, About: option.Description is { } does ? $"{does} {from}" : from)
        {
            Differs = () => IsOn() != first,
            Restores = () => mods.SwitchOption(mod.Id, option.Id, first),
        };
    }

    /// <summary>The presets first; no row for the banners or the display, which stand elsewhere; and SOFT FLASHES by FLASHING, as both are for whom flashes bother, and none of the lighting's holds it.</summary>
    /// <inheritdoc/>
    private protected override OptionsRow[] GraphicsRows() =>
    [
        Make.Opener(PresetsPage),
        LightingOpener(),
        HudOpener(),
        Make.Of("Graphics:ReducedMotion"),
        Make.Of("Graphics:Flashing"),
        Make.Of("Lighting:SoftFlashes"),
    ];

    /// <inheritdoc/>
    private protected override OptionsRow[] LightingRows() => LightsRows();

    /// <summary>The banners stand here too.</summary>
    /// <inheritdoc/>
    private protected override OptionsRow[] HudRows() => [.. HudRowsNamed("menu_weapon_display", "menu_weapon_switcher", "menu_held_weapon_display", sub: true), Banners()];

    /// <inheritdoc/>
    private protected override string HudStyleWords => "menu_hud_style";

    /// <inheritdoc/>
    private protected override string? DisplayWithin => null;

    /// <inheritdoc/>
    private protected override OptionsRow[] GameplayRows() => [TasSyncRow(), .. CartridgeRows(), .. Make.InGroup("menu_group_movement", MovementRows())];

    /// <summary>What makes the game wait is on a tab of its own.</summary>
    /// <inheritdoc/>
    private protected override OptionsRow[] PaceRows() => [.. Make.InGroup("menu_group_rooms", Waits()), .. Make.InGroup("menu_group_saving", Saving())];

    /// <inheritdoc/>
    private protected override (string Row, string About) SetupWords => ("menus_controller_setup", "menus_controller_setup_about");

    /// <summary>Together, as neither fills a page.</summary>
    /// <inheritdoc/>
    private protected override OptionsPage[] SoundAndText(OptionsRow[] sound, OptionsRow[] text) =>
        [Page(SoundTextPage, [.. Make.InGroup(AudioPage, sound), .. Make.InGroup(TextPage, text)])];

    /// <summary>
    /// The presets (<see cref="SettingPreset"/>): a page listing them, the one the settings now
    /// stand as marked, and a page for each saying what it sets before it is put on.
    /// </summary>
    private protected override OptionsPage[] PresetPages()
    {
        bool shaped = GameLoop.WindowIsSettable;
        return
        [
            Page(PresetsPage, [.. SettingPreset.All.Select(preset => Make.Opener(preset.Name) with { Shows = () => preset.IsOn(Session.Configuration, shaped) ? Words("menu_preset_on") : "" })], within: GraphicsPage),
            .. SettingPreset.All.Select(preset => Page(preset.Name,
            [
                new(Words("menu_preset_use"), () => "", OnConfirm: () =>
                {
                    preset.PutOn(Session.Configuration, shaped);
                    ShownSettings.Apply(Session);
                    Book.Back();
                }),
            ], within: PresetsPage, notice: Words($"{preset.Name}_notice"))),
        ];
    }

    /// <summary>In degrees.</summary>
    /// <inheritdoc/>
    private protected override OptionsRow DiagonalRow()
    {
        OptionsRow row = base.DiagonalRow();
        return row with { Shows = () => Session.Text.Get("menus_degrees", ("degrees", row.Shows())) };
    }

    /// <inheritdoc/>
    private protected override string ResolutionWords(string lines) => Session.Text.Get("menus_lines", ("lines", lines));

    /// <summary>Those of a kind together under its name.</summary>
    /// <inheritdoc/>
    private protected override IEnumerable<OptionsRow> InMappingGroups(IEnumerable<OptionsRow> rows) => ModernMapping.Grouped(Session, rows);

    /// <summary>The page it was opened from stands over its rows, and is pressed to go back.</summary>
    /// <inheritdoc/>
    private protected override bool LeavesByItsTop(int page) => Book.Pages[page].Rows.Length > 0;

    /// <summary>
    /// With SELECT to find a setting on a tab, the room's button on a row whose setting shows there, the button that puts a
    /// setting back as a new player has it, and while a button is being bound START CANCEL alone.
    /// </summary>
    /// <inheritdoc/>
    private protected override CornerButtons.Button[] CornerShown()
    {
        if (_binding.Waits)
            return [StopsBinding];
        var back = new CornerButtons.Button(Data.Controls.B, "menu_back");
        var find = new CornerButtons.Button(Data.Controls.Select, FindPage);
        if (IsTab(Book.Page) && _onTabs)
            return [back, find, new CornerButtons.Button(Data.Controls.A, "mods_open")];

        OptionsRow[] shown = Book.Rows;
        OptionsRow? row = Book.Row < shown.Length ? shown[Book.Row] : null;
        CornerButtons.Button? takes = row is null || row.Reports || row.Leaves || row.Locked?.Invoke() == true ? null
            : row.Opens is not null ? new(Data.Controls.A, "mods_open")
            : row.Binds is not null || row.OnConfirm is not null ? MenuTop.Select
            : row.IsOn is not null ? MenuTop.Change
            : row.Changes is not null ? new(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name)
            : null;
        return [back, .. IsTab(Book.Page) && !(row is not null && CanSeeRoom(row)) ? [find] : Array.Empty<CornerButtons.Button>(), .. row is not null && CanSeeRoom(row) ? [MenuTop.SeeRoom] : Array.Empty<CornerButtons.Button>(),
            .. row is not null && CanRestore(row) ? [MenuTop.Reset] : Array.Empty<CornerButtons.Button>(), .. takes is { } button ? [button] : Array.Empty<CornerButtons.Button>()];
    }

    /// <summary>
    /// What the corner says of the button being given, that the new one is waited for, or of the one last given, while the
    /// cursor stands where it was.
    /// </summary>
    private protected override CornerButtons.Notice? CornerNotice()
    {
        if (_binding.Waits)
            return new(Words("menus_mapping_press"), ModernTheme.Now.Ink);
        if (_moved is { } moved && (moved.Page, moved.Row) != (Book.Page, Book.Row))
            _moved = null;
        return _moved is { } said ? new(said.Words, ModernTheme.Now.Ink) : null;
    }

    /// <summary><see cref="ButtonMapping.Bind"/>, taking note of the other actions whose buttons it changed.</summary>
    private protected override bool BindTelling(ButtonMapping mapping, string input, string pressed)
    {
        (string Words, string Input, string Button)[] before = [.. mapping.Rows.Where(row => row.Input != input).Select(row => (row.Words, row.Input, mapping.ButtonOf(row.Input)))];
        if (!mapping.Bind(input, pressed))
            return false;
        if (ModernMapping.Moved(Session, before.Select(row => (row.Words, row.Button, mapping.ButtonOf(row.Input)))) is { } moved)
            _moved = (moved, Book.Page, Book.Row);
        return true;
    }

    /// <inheritdoc/>
    private protected override void BeginsBinding() => _moved = null;

    /// <summary>Whether the paused game's sheet can be lifted to see the room from <paramref name="row"/>: one whose setting shows there.</summary>
    private bool CanSeeRoom(OptionsRow row) => OnSheet && row.ShowsInRoom && row.Locked?.Invoke() != true;

    /// <summary>Whether the room is to be seen now: while its button is held, or from a tap on it to the next tap anywhere.</summary>
    private bool SeesRoom(GameInput input, ModernScreen screen)
    {
        OptionsRow[] shown = Book.Rows;
        bool can = !screen.Leaving && !(IsTab(Book.Page) && _onTabs) && Book.Row < shown.Length && CanSeeRoom(shown[Book.Row]);
        if (input.Pointer.Pressed)
            _liftedByTap = !_liftedByTap && screen.Corner.Pressed(input, MenuTop.SeeRoom.Control);
        _liftedByTap &= can;
        return can && (_liftedByTap || screen.Corner.Held(input, MenuTop.SeeRoom.Control));
    }

    /// <summary>Whether the look offers to put <paramref name="row"/>'s setting back: one that can be set, and is other than a new player has it.</summary>
    private bool CanRestore(OptionsRow row) => row.Restores is not null && row.Differs?.Invoke() == true && row.Locked?.Invoke() != true;

    /// <inheritdoc/>
    private protected override bool CornerIsHeld => _top is { HasCorner: true };

    /// <summary>The look's hover, the sheet lifted to see the room, its going away, and the menus listed along its top.</summary>
    /// <inheritdoc/>
    private protected override GameMode? StepLook(GameInput input)
    {
        ModernSettingsLook drawn = Modern;
        ModernScreen screen = drawn.Screen;
        drawn.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        screen.Lifted = SeesRoom(input, screen);
        // The room is shown with its HUD, which many a setting changes, once the sheet it would be drawn over is up.
        if (_hiddenHud is { } hud)
            hud.Visible = screen.RoomIsClear;
        (Keeps as PauseScreen)?.ShowRoom(screen.ShowsRoom);
        if (screen.Leaving)
        {
            if (!screen.Gone || _afterFade is not { } after)
                return this;
            _afterFade = null;
            return after() ?? this;
        }

        if (_afterFade is null && IsTab(Book.Page) && !_binding.Waits && _setup is null
            && (_top ??= new MenuTop(Session, _release, screen, OnSheet ? null : MainMenuItem.Settings, () => Sound(menu => menu.MoveSound), () => Sound(menu => menu.SelectSound))).Step(input, first: _onTabs))
        {
            if (_top.Goes is not { } goes)
                return this;
            if (AtHomeScreen)
                Session.Options.Save();
            return LeaveDrawn(goes.Then, toLinked: goes.ToLinked);
        }

        return null;
    }

    /// <inheritdoc/>
    private protected override bool StopsBindingBy(GameInput input) => Modern.Corner.Pressed(input, StopsBinding.Control);

    /// <summary>A setting put back, the page that finds settings opened, a slider set by the pointer, and the rows dragged.</summary>
    /// <inheritdoc/>
    private protected override bool StepOwn(GameInput input)
    {
        // A setting put back as a new player has it.
        OptionsRow[] shown = Book.Rows;
        if (Book.Row < shown.Length && CanRestore(shown[Book.Row]) && Modern.Corner.Pressed(input, MenuTop.Reset.Control))
        {
            shown[Book.Row].Restores!();
            ShownSettings.Apply(Session);
            Sound(menu => menu.SelectSound);
            // The page is made again: put back, a setting is no longer among those changed, which end in the row that puts
            // back all, and the renderer no longer asks for a restart.
            Book.Make();
            OptionsRow[] kept = Book.Pages[Book.Page].Rows;
            Book.Show(Book.Page, Math.Min(Book.Row, kept.Length - (kept.Length > 1 && kept[^1].Opens == ResetAllPage ? 2 : 1)));
            return true;
        }

        if (IsTab(Book.Page) && Modern.Corner.Pressed(input, Data.Controls.Select))
        {
            Sound(menu => menu.SelectSound);
            (_find, _findFrom) = ("", Book.Pages[Book.Page].Name);
            Book.Show(Book.Named(FindPage));
            // It is made again, as opened from this tab.
            return true;
        }

        // A finger held on a slider's track, or a click on it, sets it to where it stands; a finger
        // dragged up or down the rows scrolls them, the update being the drag's alone: before the
        // tabs, so that a finger swiped up from the first row scrolls rather than going up to them.
        {
            ModernSettingsLook modern = Modern;
            Godot.Vector2I? holding = input.Touches.Count > 0 ? input.Touches[0].At : input.Pointer.Pressed ? input.Pointer.At : null;
            if (holding is { } pixel && modern.LevelAt(pixel) is { } slid && shown[slid.Row].Changes is { } slide)
            {
                if (slid.Row != Book.Row)
                    Book.MoveTo(slid.Row);
                SlideTo(shown[slid.Row], slide, slid.Level);
                return true;
            }

            if (modern.Drags(input.Touches))
                return true;
        }

        return false;
    }

    /// <inheritdoc/>
    private protected override string ToTabsSound(bool back) => back ? Data.Sounds.MenuBack : base.ToTabsSound(back);

    /// <inheritdoc/>
    private protected override GameMode? LeftOwnWay(GameInput input)
    {
        // The sheet goes back up over the page it was dropped on, from Start for play.
        if (OnSheet && Keeps is IPageRing beneath)
        {
            if (input.WasPressed(GameAction.Pause))
            {
                Sound(_ => Data.Sounds.SheetLift);
                return LeaveDrawn(() => beneath.ClosedOver(), toLinked: false);
            }
        }

        // L and R go from tab to tab, round past either end, the cursor staying among the rows where it is there.
        int by = input.WasPressed(Data.Actions.MenuPageLeft) ? -1 : input.WasPressed(Data.Actions.MenuPageRight) ? 1 : 0;
        if (by != 0 && IsTab(Book.Page))
        {
            Sound(menu => menu.MoveSound);
            Modern.Turns(by);
            TurnToTab((Book.Page + by + _tabCount) % _tabCount, _onTabs);
            return this;
        }

        return null;
    }

    /// <summary>A sheet dropped over the pause screen is no page of it.</summary>
    /// <inheritdoc/>
    private protected override bool IsPageOfScreen => false;

    /// <inheritdoc/>
    private protected override string BackSound => OnSheet && IsFirst(Book.Page) ? Data.Sounds.SheetLift : Data.Sounds.MenuBack;

    /// <summary>On its own row.</summary>
    /// <inheritdoc/>
    private protected override Godot.LineEdit SearchEntry(ScreenLayer layer, string before) => ModernPage.Entry("Entry", before);

    /// <summary>Over its row, so that a tap on the row brings back a touch screen's keyboard.</summary>
    /// <inheritdoc/>
    private protected override void LaySearch()
    {
        if (_searchTyping?.Entry is { } entry)
            Modern.Screen.Page.Lay(entry, Book.Row);
    }

    /// <summary>With the room shown alone, the filter the cursor is on, over all of it.</summary>
    /// <inheritdoc/>
    private protected override string? FilterTriedNow => _modern is { Screen.RoomIsClear: true } ? PresetAt(Book.Row) : null;

    /// <summary>Keeps what was set and has the modern look go away, its scene and the list along its top staying where it goes to another of those listed, then hands over to what <paramref name="then"/> gives.</summary>
    private GameMode LeaveDrawn(Func<GameMode?> then, bool toLinked)
    {
        Keep();
        // With TAS SYNC switched on meanwhile, the menu it goes to has not the scene.
        toLinked &= MainMenu.Drawn(Session);
        Modern.Screen.Leave(sceneToo: !toLinked, toLinked);
        _afterFade = then;
        return this;
    }

    /// <summary>From a paused game's settings it is back to the page they were dropped over; from the title's, to the title at its rest.</summary>
    /// <inheritdoc/>
    private protected override GameMode Leave()
    {
        if (OnSheet && Keeps is IPageRing beneath)
            return LeaveDrawn(() => beneath.Uncovered(), toLinked: false);
        Session.Options.Save();
        return LeaveDrawn(static () => new TitleMode(TitleMode.Beginning.AtRest), toLinked: false);
    }
}
