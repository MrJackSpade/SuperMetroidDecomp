using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Settings;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Game.Tests.Glitches;
using Game.Demos;

namespace Game.Tests;

/// <summary>Checks of the menus in the modern look: what their pages do that the cartridge's have not.</summary>
public sealed class ModernMenuChecks
{
    private const BindingFlags Inside = BindingFlags.NonPublic | BindingFlags.Instance;

    /// <summary>
    /// A game saved in a room the world has not, as one of a mod no longer played with, is spoken of all the same, so that
    /// the saves' page can list it to be cleared; one saved in a room there is says its area.
    /// </summary>
    [Check]
    public void ASaveInARoomTheWorldHasNotIsListed()
    {
        using var play = new ModPlaying(static () => new TitleMode(), static _ => { });
        play.Run(1);
        SavedGame Of(string room) => SavedGame.Of(play.Session, SaveData.Capture(play.Session, room, "AtGunship"), "");
        Expect.Equal("Crateria", Of("rooms/crateria/landing_site.room").Card.Place);
        Expect.Equal(play.Session.Text.Get("menus_unknown_area"), Of("rooms/gone/gone.room").Card.Place);
    }

    /// <summary>
    /// On the settings' Find page the only setting changed, put back, leaves the list with the cursor on what is left, and
    /// one of two leaves it on the other rather than on the row that puts back all.
    /// </summary>
    [Check]
    public void PuttingBackTheLastSettingChangedLeavesTheCursorOnARow()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        bool standard = new PlayerChoices(play.Session.Configuration).Stereo;
        int music = new PlayerChoices(play.Session.Configuration).MusicVolume;
        new PlayerChoices(play.Session.Configuration).Stereo = !standard;
        OpenFind(play);
        play.Press(GameAction.MenuDown);
        Button(play, Controls.X);
        Expect.Equal(standard, new PlayerChoices(play.Session.Configuration).Stereo);
        Expect.Equal(0, RowOf(play));
        play.Press(GameAction.MenuRight);

        _ = new PlayerChoices(play.Session.Configuration) { Stereo = !standard, MusicVolume = 0 };
        OpenFind(play);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuDown);
        Button(play, Controls.X);
        Expect.Equal(1, RowOf(play));
        Button(play, Controls.X);
        Expect.Equal((standard, music), (new PlayerChoices(play.Session.Configuration).Stereo, new PlayerChoices(play.Session.Configuration).MusicVolume));
        Expect.Equal(0, RowOf(play));
    }

    /// <summary>
    /// The settings' Find page lists the settings whose names hold what is typed, in any case, as it is typed, and each is set
    /// there; it says so where none does, and cancelling the typing puts back what was looked for before it.
    /// </summary>
    [Check]
    public void FindListsTheSettingsNamedAsTyped()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        string Shown() => string.Join(", ", BookOf(play).Rows.Skip(1).Select(static row => row.Name));
        string stereo = play.Session.Text.Get("menu_stereo");
        OpenFind(play);
        Godot.LineEdit entry = Search(play);
        entry.Text = stereo[..^1].ToLowerInvariant();
        entry.EmitSignal(Godot.LineEdit.SignalName.TextChanged, entry.Text);
        Expect.Equal(stereo, Shown(), "narrowed as it is typed");
        entry.EmitSignal(Godot.LineEdit.SignalName.TextSubmitted, $" {entry.Text} ");
        play.Run(2);
        Expect.Equal(stereo, Shown(), "kept as it is entered");

        bool standard = new PlayerChoices(play.Session.Configuration).Stereo;
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuRight);
        Expect.Equal(!standard, new PlayerChoices(play.Session.Configuration).Stereo, "stereo, set where it is found");
        Expect.Equal(stereo, Shown(), "still listed once it is set");

        play.Press(GameAction.MenuUp);
        entry = Search(play);
        entry.Text = "no setting has this name";
        entry.EmitSignal(Godot.LineEdit.SignalName.TextChanged, entry.Text);
        Expect.Equal("", Shown());
        Expect.Equal(play.Session.Text.Get("menu_find_nothing"), BookOf(play).Pages[BookOf(play).Page].Notice);
        play.Press(GameAction.Cancel);
        Expect.Equal(stereo, Shown(), "what was looked for before is again");
    }

    /// <summary>The row that puts back all, at the end of the settings changed, asks first, naming each, and then leaves none of them changed.</summary>
    [Check]
    public void PuttingBackAllLeavesNoSettingChanged()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        var player = new PlayerChoices(play.Session.Configuration);
        (bool Stereo, int Music, bool Lights) standard = (player.Stereo, player.MusicVolume, player.Lights);
        (player.Stereo, player.MusicVolume, player.Lights) = (!standard.Stereo, 0, !standard.Lights);
        OpenFind(play);
        OptionsBook book = BookOf(play);
        Expect.Equal(5, book.Rows.Length, "the search, the three changed and the row that puts back all");
        string[] changed = [.. book.Rows[1..4].Select(row => ModernWords.Cased(play.Session.Text, row.Name))];
        for (int row = 1; row < book.Rows.Length; row++)
            play.Press(GameAction.MenuDown);
        play.Press(GameAction.Confirm);
        string? asks = book.Pages[book.Page].Notice;
        foreach (string name in changed)
            Expect.True(asks?.Contains(name, StringComparison.Ordinal) == true, $"{name} is named in \"{asks}\"");
        Expect.False(player.Stereo == standard.Stereo, "nothing is put back before it is confirmed");
        play.Press(GameAction.Confirm);
        Expect.Equal(standard, (player.Stereo, player.MusicVolume, player.Lights));
        Expect.Equal(1, book.Rows.Length, "nothing is listed as changed");
    }

    /// <summary>Every row of the settings that opens a page opens one there is, in the modern look and in the old.</summary>
    [Check]
    public void EveryPageARowOpensIsThere()
    {
        foreach (bool tasSync in new[] { false, true })
        {
            using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
            new PlayerChoices(play.Session.Configuration).TasSync = tasSync;
            play.Run(60);
            if (tasSync)
            {
                // The first mode was made before it was held: the title leads to it anew, in the old look.
                play.Press(GameAction.Cancel);
                play.Run(120);
                Button(play, Controls.X);
                play.Run(120);
            }

            Expect.True(play.Session.Mode is OptionsMenuMode, $"SETTINGS leads to {play.Session.Mode.GetType().Name}");
            IReadOnlyList<OptionsPage> pages = BookOf(play).Pages;
            Expect.Equal("", string.Join(", ", pages.SelectMany(static page => page.Rows).Select(static row => row.Opens).OfType<string>().Where(opened => pages.All(page => page.Name != opened))), $"opened and not there, TAS SYNC {tasSync}");
        }
    }

    /// <summary>With the window of the cartridge's shape its own resolution is the one listed as changed, and put back as a new player has it.</summary>
    [Check]
    public void TheResolutionOfTheCartridgesShapeIsPutBack()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        var window = new WindowShape(play.Session.Configuration);
        int wide = window.ResolutionNow;
        window.AspectRatio = WindowShape.CartridgeShape;
        int first = window.ResolutionNow;
        Expect.False(window.ResolutionDiffers, "a shape's own resolution is a new player's until it is stepped");
        OpenFind(play);
        window.StepResolution(1);
        Expect.True(window.ResolutionDiffers, "stepped, it is changed");
        BookOf(play).Show(BookOf(play).Page);
        BookOf(play).Rows.Single(row => row.Name == play.Session.Text.Get("menu_resolution")).Restores!();
        Expect.Equal(first, window.ResolutionNow);
        window.AspectRatio = WindowShape.Wide;
        Expect.Equal(wide, window.ResolutionNow, "the wide window keeps its own");
    }

    /// <summary>All put back, each shape of window has its own resolution as a new player has it, whichever shape was set and whichever is put back first.</summary>
    [Check]
    public void TheResolutionsOfBothShapesArePutBackTogether()
    {
        foreach (bool shapeFirst in (bool[])[true, false])
        {
            var window = new WindowShape(new ConfigurationRoot([], SettingNames.Now)) { AspectRatio = WindowShape.Wide };
            int wide = window.ResolutionNow;
            window.StepResolution(1);
            window.AspectRatio = WindowShape.CartridgeShape;
            int cartridges = window.ResolutionNow;
            window.StepResolution(1);
            if (shapeFirst)
                window.AspectRatio = WindowShape.Wide;
            window.RestoreResolution();
            window.AspectRatio = WindowShape.Wide;
            Expect.Equal(wide, window.ResolutionNow, "the wide window's");
            window.AspectRatio = WindowShape.CartridgeShape;
            Expect.Equal(cartridges, window.ResolutionNow, "the cartridge's shape's");
        }
    }

    /// <summary>In every language no two settings told of differently are shown under one name: a help is found by the name shown.</summary>
    [Check]
    public void NoTwoSettingsExplainedShareAName()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var shared = new List<string>();
        foreach (string language in content.DataNamesIn("languages"))
        {
            GameText text = GameText.Read(content, $"languages/{language}.json");
            shared.AddRange(text.Names.Where(name => (name.StartsWith("menu_", StringComparison.Ordinal) || name.StartsWith("mapping_", StringComparison.Ordinal)) && text.Has($"help_{name}"))
                .GroupBy(text.Get).Where(named => named.Select(name => text.Get($"help_{name}")).Distinct().Count() > 1).Select(named => $"{language}: {named.Key} is {string.Join(" and ", named)}"));
        }

        Expect.Equal("", string.Join("; ", shared));
    }

    /// <summary>The settings over a paused game hide its HUD, and show it with the room while the sheet is held up from it.</summary>
    [Check]
    public void TheHudIsSeenWithTheRoomUnderTheSheet()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("sheet_hud", 16, 16, static (_, row) => row == 12), Engine.Shared.PixelPosition.FromWhole(128, 171), Facing.Right);
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        void Until<T>(params GameAction[] held) where T : GameMode
        {
            for (int update = 0; update < 400 && play.Session.Mode is not T; update++)
                play.Step(held);
            Expect.True(play.Session.Mode is T, $"{typeof(T).Name} is come to");
        }

        play.Step(GameAction.Pause);
        for (int update = 0; update < 400 && play.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
            play.Step();
        play.Step(Game.Data.Actions.MenuPageLeft);
        Until<OptionsMenuMode>();
        play.Steps(60);
        GameMode mode = play.Session.Mode;
        var hud = (Engine.Ui.GameHud?)typeof(ModernSettingsMode).GetField("_hiddenHud", Inside)!.GetValue(mode) ?? throw new InvalidOperationException("No HUD is hidden.");
        var book = (OptionsBook)typeof(OptionsMenuMode).GetField("_book", Inside)!.GetValue(mode)!;
        // From the tabs, where the cursor begins, to the rows.
        play.Step(GameAction.MenuDown);
        play.Step();
        int graphics = book.Named("menu_graphics");
        book.Show(graphics, Array.FindIndex([.. book.Pages[graphics].Rows], static row => row.ShowsInRoom));
        play.Steps(5);
        Expect.False(hud.Visible, "with the sheet down");
        for (int update = 0; update < 60; update++)
            play.Step(Game.Data.Actions.MenuFourth);
        Expect.True(hud.Visible, "with the sheet held up");
        play.Steps(60);
        Expect.False(hud.Visible, "with it let down again");
        // Back to the tabs, and out.
        play.Step(GameAction.Cancel);
        play.Step();
        play.Step(GameAction.Cancel);
        Until<PauseScreen>();
        Expect.True(hud.Visible, "with the settings closed");
    }

    /// <summary>A preset is put on from its own page, which goes back to the list with that one marked as on and no other.</summary>
    [Check]
    public void APresetPutOnIsMarkedInTheList()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        OptionsBook book = BookOf(play);
        book.Show(book.Named("menu_presets"));
        string on = play.Session.Text.Get("menu_preset_on");
        for (int preset = 0; preset < SettingPreset.All.Count; preset++)
        {
            book.Show(book.Named("menu_presets"), preset);
            play.Press(GameAction.Confirm);
            Expect.False(book.Rows.Any(row => row.Shows() == on), "a preset's own page is come to first");
            play.Press(GameAction.Confirm);
            Expect.Equal(SettingPreset.All[preset].Name, string.Join(", ", SettingPreset.All.Where((_, row) => book.Rows[row].Shows() == on).Select(static put => put.Name)), "marked as on");
        }
    }

    /// <summary>On a narrow display the saved games have its whole width, with neither the map nor the room of the one chosen; on a wide one they stand beside them.</summary>
    [Check]
    public void OnANarrowDisplayTheSavedGamesStandAlone()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        LiveScene scene = new("menus/demos/second_set_3.json");
        ModernRow Saved(string kind) => new("") { Behind = scene, Save = new ModernSave(Areas.WreckedShip, "Wrecked Ship", kind, "Dec 23 12:30pm", "3h 34m", "33%", 99, 6, 4) };
        foreach (float width in new[] { 256f, 320f, 398f })
        {
            var page = new ModernPage(play.Session, ModernTheme.Of(play.Session.Content)) { Within = new Godot.Rect2(0, 0, width, 224) };
            play.Session.Mode.AddChild(page);
            object Of(string field) => typeof(ModernPage).GetField(field, Inside)!.GetValue(page)!;
            page.Show(new ModernSheet("", [Saved(""), Saved("Another way to play"), Saved("")], 1) { Cards = true });
            var map = (Godot.Rect2)Of("_mapPlace");
            Godot.Rect2 last = ((List<Godot.Rect2>)Of("_rowPlaces"))[^1];
            bool wide = width >= 360;
            Expect.Equal(wide, page.Behind is not null, $"{width} wide: the room");
            Expect.Equal(wide, map.HasArea(), $"{width} wide: the map");
            Expect.True(wide ? map.Position.X >= last.End.X && map.End.X <= width : last.End.X > width - 30, $"{width} wide: the list ends at {last.End.X}, the map is {map}");
            page.QueueFree();
        }
    }

    /// <summary>A row of the Mapping page waiting for its button says so, with what cancels it, which leaves the button it had.</summary>
    [Check]
    public void AButtonBeingGivenSaysHowItIsCancelled()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        OptionsBook book = BookOf(play);
        book.Show(book.Named("menu_mapping"), 4);
        string before = book.Chosen.Shows();
        CornerButtons.Button[] Corner() => (CornerButtons.Button[])typeof(ModernSettingsMode).GetMethod("CornerShown", Inside)!.Invoke(play.Session.Mode, null)!;
        string? Said() => ((CornerButtons.Notice?)typeof(ModernSettingsMode).GetMethod("CornerNotice", Inside)!.Invoke(play.Session.Mode, null))?.Words;
        play.Press(GameAction.Confirm);
        Expect.Equal("mods_cancel", string.Join(", ", Corner().Select(static button => button.Words)), "while it waits");
        Expect.Equal(play.Session.Text.Get("menus_mapping_press"), Said(), "while it waits");
        play.Press(GameAction.Pause);
        Expect.Equal(before, book.Chosen.Shows(), "cancelled, it keeps its button");
        Expect.Equal(null, Said(), "cancelled, nothing more is said");
    }

    /// <summary>Each row of the settings' tabs that sets something is explained beside it, and what it is set to is one of the choices explained.</summary>
    [Check]
    public void EachSettingIsExplainedWithWhatItIsSetTo()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        int tabs = PageOf(play.Session.Mode)!.Shown!.Tabs!.Count;
        var wrong = new List<string>();
        foreach (OptionsRow row in BookOf(play).Pages.Take(tabs - 1).SelectMany(static page => page.Rows).Where(static row => row.Differs is not null))
        {
            if (ModernHelp.For(play.Session, play.Session.Service<Game.Settings.HudStyles>(), row.Name) is not { } help)
                wrong.Add($"{row.Name} is not explained");
            else if (row.Level is null && help.Choices.Length > 0 && !help.Choices.Any(choice => choice.Choice.Equals(row.Shows(), StringComparison.OrdinalIgnoreCase)))
                wrong.Add($"{row.Name} is {row.Shows()}, not one of {string.Join(", ", help.Choices.Select(static choice => choice.Choice))}");
        }

        Expect.Equal("", string.Join("; ", wrong));
    }

    /// <summary>
    /// In every language, on a wide display and on one as the cartridge's, the menus' names along the top clear what is at
    /// their far end, the settings' tabs stay on the display with the one chosen and the one after it among them, and the
    /// saved games' buttons lie apart on the display.
    /// </summary>
    [Check]
    public void TheMenusWordsStayOnTheDisplayInEveryLanguage()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        string[] kinds = [.. BookOf(play).Pages.Take((int)typeof(OptionsMenuMode).GetField("_tabCount", Inside)!.GetValue(play.Session.Mode)!).Select(static page => page.Name)];
        ContentLibrary content = ContentLibrary.ForProject();
        List<string> wrong = [];
        foreach (Godot.Rect2 display in new Godot.Rect2[] { new(0, 0, 256, 224), new(0, 0, 398, 224) })
        {
            foreach (string language in content.DataNamesIn("languages"))
            {
                GameText text = GameText.Read(content, $"languages/{language}.json");
                string where = $"{language} {display.Size.X}";
                string Said(string name) => ModernWords.Cased(text, text.Get(name));
                var page = new ModernPage(play.Session, ModernTheme.Of(play.Session.Content)) { Within = display };
                play.Session.Mode.AddChild(page);
                List<Godot.Rect2> Places(string of) => (List<Godot.Rect2>)typeof(ModernPage).GetField(of, Inside)!.GetValue(page)!;
                for (int tab = 0; tab < kinds.Length; tab++)
                {
                    page.Show(new ModernSheet("", [], 0)
                    {
                        Links = [Said("menus_saves"), Said("menu_options"), Said("mods_heading")], LinkAt = 1, Side = [new ModernSide(Said("menus_quit"), Said("menus_quit"), Leaves: true), new ModernSide(Said("menus_update_available"), Said("menus_update"), Lit: true)],
                        Tabs = [.. kinds.Select(Said)], Tab = tab, TabsTurned = true,
                    });
                    List<Godot.Rect2> links = Places("_linkPlaces"), tabs = Places("_tabPlaces");
                    if (links[2].End.X > links[4].Position.X)
                        wrong.Add($"{where}: the menus reach what is at their far end");
                    if (!tabs[tab].HasArea() || (tab + 1 < tabs.Count && !tabs[tab + 1].HasArea()))
                        wrong.Add($"{where}: tab {tab} or the one after it is not shown");
                    if (tabs.Max(static place => place.End.X) + 13 > display.End.X)
                        wrong.Add($"{where}: with tab {tab} chosen the tabs leave the display");
                }

                page.QueueFree();
                List<(string Control, Godot.Rect2 Area)> areas = [];
                CornerButtons.Button Marked(string control, string name) => new(control, name, Said: text.Get(name));
                using var corner = new ModernCorner(play.Session, ModernTheme.Of(play.Session.Content), display, TitleMark.Glyph,
                    [Marked(Controls.B, "menu_back"), Marked(Controls.Select, "file_import"), Marked(Controls.Y, "file_clear"), Marked(Controls.X, "file_copy"), Marked(Controls.A, "menus_continue")], null, areas, []);
                if (areas.Any(button => !display.Encloses(button.Area)) || areas.Any(button => areas.Any(other => other.Control != button.Control && other.Area.Intersects(button.Area))))
                    wrong.Add($"{where}: the saved games' buttons leave the display or meet");
            }
        }

        Expect.Equal("", string.Join("; ", wrong.Distinct()));
    }

    /// <summary>
    /// A button is marked with what the controller held prints on the one that presses it: the third of the menus is X on a
    /// Nintendo controller, Y on an Xbox one and the triangle on a PlayStation one, and the marks change as another is said to
    /// be held; X with none held.
    /// </summary>
    [Check]
    public void TheButtonsAreMarkedAsTheControllerHeldPrintsThem()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Engine.Core.GameSession session = play.Session;
        string Marks() => string.Concat(new[] { Controls.A, Controls.B, Controls.X, Controls.Y, Controls.L }.Select(control => ModernCorner.Letter(session, control)));
        Expect.Equal("ABXYL", Marks(), "with no controller");
        var pad = new ControllerUsed(ControllerInput.IdOf(0), FaceLabels.Xbox);
        play.Devices = new DevicesUsed(pad, pad);
        play.Step();
        int before = CornerButtons.PrintedNow(session);
        foreach ((FaceLabels labels, string marks) in new[]
            { (FaceLabels.Nintendo, "ABXYL"), (FaceLabels.Xbox, "ABYXL"), (FaceLabels.XboxColoured, "ABYXL"), (FaceLabels.PlayStation, "×○△□L") })
        {
            session.Options.Label(ControllerInput.IdOf(0), labels);
            Expect.Equal(marks, Marks(), labels.ToString());
            Expect.True(CornerButtons.PrintedNow(session) != before, $"{labels} is laid anew");
            before = CornerButtons.PrintedNow(session);
        }
    }

    /// <summary>In every language each explanation has as many choices as in English, and puts stars round the names of its own choices alone.</summary>
    [Check]
    public void EachLanguageExplainsTheSameChoices()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        GameText english = GameText.Read(content, "languages/english.json");
        string[] helps = [.. english.Names.Where(static name => name.StartsWith("help_", StringComparison.Ordinal))];
        Expect.True(helps.Length > 0, "there is something explained");
        var wrong = new List<string>();
        foreach (string language in content.DataNamesIn("languages"))
        {
            GameText text = GameText.Read(content, $"languages/{language}.json");
            foreach (string name in helps)
            {
                string words = text.Get(name);
                ModernHelp help = ModernHelp.Of(words);
                if (help.Choices.Length != ModernHelp.Of(english.Get(name)).Choices.Length)
                    wrong.Add($"{language} {name} has {help.Choices.Length} choices");
                string[] parts = words.Split('*');
                for (int starred = 1; starred < parts.Length; starred += 2)
                {
                    if (!help.Choices.Any(choice => choice.Choice.Equals(parts[starred], StringComparison.OrdinalIgnoreCase)))
                        wrong.Add($"{language} {name} stars {parts[starred]}");
                }
            }
        }

        Expect.Equal("", string.Join("; ", wrong));
    }

    /// <summary>An explanation is read as what it does, its choices and the rest, which has its own lines; one whose choice says nothing is refused.</summary>
    [Check]
    public void AnExplanationIsReadByItsLines()
    {
        ModernHelp help = ModernHelp.Of("What it does.\n- One: the first: of two.\n- Two: the second.\nMore.\nAnd more.");
        Expect.Equal("What it does.", help.What);
        Expect.Equal("One=the first: of two.|Two=the second.", string.Join("|", help.Choices.Select(static choice => $"{choice.Choice}={choice.Says}")));
        Expect.Equal("More.\nAnd more.", help.Note);
        Expect.True(ModernHelp.Of("What it does.") is { Choices.Length: 0, Note: null }, "a line alone has no choices and no more to say");
        Expect.Throws<FormatException>(() => ModernHelp.Of("What it does.\n- One"));
    }

    /// <summary>
    /// Where play is held to the cartridge's the title's settings are in the old look, as its other menus are; switched on
    /// them, TAS SYNC leaves the page in the look it was opened in until it is left.
    /// </summary>
    [Check]
    public void TheTitlesSettingsAreInTheOldLookUnderTasSync()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        Expect.True(PageOf(play.Session.Mode) is not null, "the settings are in the modern look without TAS SYNC");
        new PlayerChoices(play.Session.Configuration).TasSync = true;
        play.Press(GameAction.MenuDown);
        play.Run(10);
        Expect.True(PageOf(play.Session.Mode) is not null, "the page stays in the look it was opened in");
        play.Press(GameAction.Cancel);
        play.Press(GameAction.Cancel);
        play.Run(90);
        Expect.True(play.Session.Mode is TitleMode, $"cancel leads to {play.Session.Mode.GetType().Name}");

        using var held = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        new PlayerChoices(held.Session.Configuration).TasSync = true;
        held.Run(60);
        // What was the first mode was made before it was held: the title leads to them anew.
        held.Press(GameAction.Cancel);
        held.Run(120);
        Button(held, Controls.X);
        held.Run(120);
        Expect.True(held.Session.Mode is OptionsMenuMode, $"SETTINGS leads to {held.Session.Mode.GetType().Name}");
        Expect.True(PageOf(held.Session.Mode) is null, "the settings are not in the modern look under TAS SYNC");
        held.Press(GameAction.MenuRight);
        held.Press(GameAction.MenuDown);
        held.Run(10);
        held.Press(GameAction.Cancel);
        held.Press(GameAction.Cancel);
        held.Run(120);
        Expect.True(held.Session.Mode is TitleMode, $"cancel leads from the old look to {held.Session.Mode.GetType().Name}");
    }

    /// <summary>The saves' page asks the disk which there are as it opens and as one is copied or cleared on it, and on no update between.</summary>
    [Check]
    public void TheSavesAreAskedOfTheDiskOnlyAsTheyChange()
    {
        using var play = new ModPlaying(static () => new TitleMode(TitleMode.Beginning.AtRest), static _ => { });
        play.Run(60);
        void Save(int slot) => play.Session.Saves.Write(slot, SaveData.Capture(play.Session, "rooms/crateria/landing_site.room", "AtGunship"));
        int Cards() => PageOf(play.Session.Mode)!.Shown!.Rows.Count(static row => row.Save is not null);
        Save(1);
        play.Press(GameAction.Confirm);
        play.Run(120);
        Expect.Equal(1, Cards());

        // Behind the page's back, which goes by what it was told as it opened.
        Save(3);
        play.Press(GameAction.MenuDown);
        play.Press(GameAction.MenuUp);
        Expect.Equal(1, Cards());
        play.Session.Saves.Clear(3);

        Button(play, Controls.X);
        play.Run(60);
        Expect.True(play.Session.Saves.Has(2), "the copy is kept");
        Expect.Equal(2, Cards());

        Button(play, Controls.Y);
        play.Run(30);
        play.Press(GameAction.MenuLeft);
        play.Press(GameAction.Confirm);
        play.Run(60);
        Expect.Equal(1, Cards());
        Expect.Equal(1, Enumerable.Range(1, 3).Count(play.Session.Saves.Has));
    }

    /// <summary>A saved game cleared is brought back whole by X, saved when it was, for some seconds; after them X copies as before, and over another game put in its place nothing is written.</summary>
    [Check]
    public void ASavedGameClearedIsBroughtBack()
    {
        using var play = new ModPlaying(static () => new TitleMode(TitleMode.Beginning.AtRest), static _ => { });
        play.Run(60);
        SaveFile saves = play.Session.Saves;
        SaveData kept = ASave(5);
        var at = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Local);
        saves.Write(1, kept, at);
        saves.Write(2, ASave(7));
        play.Press(GameAction.Confirm);
        play.Run(120);
        ModernSheet Sheet() => PageOf(play.Session.Mode)!.Shown!;
        void Clear()
        {
            while (Sheet().Row > 0)
                play.Press(GameAction.MenuUp);
            Button(play, Controls.Y);
            play.Run(30);
            play.Press(GameAction.MenuLeft);
            play.Press(GameAction.Confirm);
            play.Run(60);
            Expect.False(saves.Has(1), "it is cleared");
        }

        Clear();
        Expect.True(Sheet().Told is { Length: > 0 }, "it is told of");
        Button(play, Controls.X);
        play.Run(30);
        Expect.Equal(kept.Serialize(), saves.Read(1).Serialize());
        Expect.Equal(at, saves.SavedAt(1));
        Expect.Equal(2, Sheet().Rows.Count(static row => row.Save is not null));
        Expect.Equal(null, Sheet().Told);

        Clear();
        play.Run(600);
        Expect.Equal(null, Sheet().Told, "told of after its time");
        Button(play, Controls.X);
        play.Run(60);
        Expect.Equal(saves.Read(2).Serialize(), saves.Read(1).Serialize(), "X copies the other");

        Clear();
        SaveData another = ASave(9);
        saves.Write(1, another);
        typeof(SavedGamesMode).GetMethod("AskSaves", Inside)!.Invoke(play.Session.Mode, []);
        play.Run(2);
        Button(play, Controls.X);
        play.Run(60);
        Expect.Equal(another.Serialize(), saves.Read(1).Serialize(), "the game put in its place");
    }

    /// <summary>The mods a game would begin with are named as it is begun, one left off not, and a few of many counted.</summary>
    [Check]
    public void TheModsOnAreNamedAsAGameIsBegun()
    {
        string? Told(int on)
        {
            using var play = new ModPlaying(static () => new NewGameMode(), mods =>
            {
                for (int mod = 0; mod < 5; mod++)
                {
                    string id = $"m{mod}";
                    mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), $"{{ \"id\": \"{id}\", \"name\": \"Mod{id}\" }}"));
                    mods.Switch(id, mod < on);
                }
            });
            play.Run(60);
            return PageOf(play.Session.Mode)!.Shown!.Told;
        }

        Expect.Equal(null, Told(0), "with none on");
        Expect.True(Told(3) is { } three && three.Contains("Modm0, Modm1, Modm2", StringComparison.Ordinal) && !three.Contains("Modm3", StringComparison.Ordinal), $"three are named, not \"{Told(3)}\"");
        Expect.True(Told(5) is { } five && five.Contains("Modm1", StringComparison.Ordinal) && !five.Contains("Modm2", StringComparison.Ordinal) && five.Contains('3'), $"three of five are counted, not \"{Told(5)}\"");
    }

    /// <summary>With mods on, X on NEW GAME leads to the list of them, and back from it is NEW GAME with the row as it was; with none on X does nothing.</summary>
    [Check]
    public void TheModsOnAreSeenFromNewGame()
    {
        foreach (bool on in (bool[])[true, false])
        {
            using var play = new ModPlaying(static () => new NewGameMode(), mods =>
            {
                mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\" }"));
                mods.Switch("m", on);
            });
            play.Run(60);
            play.Press(GameAction.MenuDown);
            play.Press(Actions.MenuThird);
            play.Run(60);
            Expect.Equal(on ? nameof(ModernModsMode) : nameof(NewGameMode), play.Session.Mode.GetType().Name, "where X leads");
            if (!on)
                continue;
            play.Press(GameAction.Cancel);
            play.Run(60);
            Expect.Equal(nameof(NewGameMode), play.Session.Mode.GetType().Name, "where back leads");
            Expect.Equal(1, PageOf(play.Session.Mode)!.Shown!.Row, "the row it comes back to");
        }
    }

    private static SaveData ASave(int hours) => new()
    {
        Room = "rooms/brinstar/big_pink_save_room.room", EntryPoint = "AtBigPinkSave", PlayUpdates = 216000L * hours, Owned = ["morph_ball", "charge_beam"], SwitchedOn = ["morph_ball", "charge_beam"],
        Amounts = new() { ["energy"] = 73 }, Capacities = new() { ["energy"] = 299 },
    };

    /// <summary>
    /// The room a saved game is in is played behind the saves' page with what she carries in it, and nothing of it is
    /// written; none is with less motion asked for, nor for a game whose room the world has not.
    /// </summary>
    [Check]
    public void ASavedGamesRoomIsPlayedBehindThePage()
    {
        using var play = new ModPlaying(static () => new TitleMode(TitleMode.Beginning.AtRest), static _ => { });
        play.Run(1);
        play.Session.Saves.Write(1, ASave(5));
        string before = play.Session.Saves.Read(1).Serialize();
        SaveData gone = ASave(5);
        gone.Room = "rooms/gone/gone.room";
        Expect.Equal(null, SavedGame.Of(play.Session, gone, "").Scene, "a scene in a room there is not");
        (gone.Room, gone.EntryPoint) = (ASave(5).Room, "Gone");
        Expect.Equal(null, SavedGame.Of(play.Session, gone, "").Scene, "a scene at a place its room has not");
        SaveData unfit = ASave(5);
        unfit.Layout = new SavedLayout();
        Expect.Equal(null, SavedGame.Of(play.Session, unfit, "").Scene, "a scene in a world its game no longer fits");
        LiveScene scene = SavedGame.In(play.Session, 1).Scene ?? throw new CheckFailedException("The saved game has no scene.");
        var room = new ModernLiveRoom(play.Session, behind: true) { Scene = scene, Size = new Godot.Vector2(398, 224) };
        TestRunner.Stage.AddChild(room);
        try
        {
            Expect.Equal(1, Showings(room, 1), "showings of the save");
            GameSession played = room.Played!;
            Expect.True(played.RoomInPlay!.Scene.Contains("big_pink_save_room", StringComparison.Ordinal), $"her room is played, not {played.RoomInPlay.Scene}");
            SaveData held = SaveData.Capture(played, "", "");
            Expect.Equal("charge_beam, morph_ball", string.Join(", ", held.Owned.Where(static owned => owned is "morph_ball" or "charge_beam").Order(StringComparer.Ordinal)));
            Expect.Equal(73, held.Amounts["energy"]);
            Expect.Equal(299, held.Capacities["energy"]);
            Expect.Equal(before, play.Session.Saves.Read(1).Serialize());

            // Off the saved games and back, as to a new game's row or a question, the game made for it is still there.
            void Step(int updates)
            {
                for (int update = 0; update < updates; update++)
                    room.Step();
            }

            room.Scene = null;
            Step(60);
            Expect.Equal(0f, room.Shown, "shown with no saved game chosen");
            room.Scene = scene;
            Step(60);
            Expect.True(ReferenceEquals(played, room.Played), "the game made for it is kept a while");

            // Another saved game has what it holds itself, and nothing of the one before.
            SaveData less = ASave(1);
            (less.Owned, less.SwitchedOn, less.Capacities) = (["morph_ball"], ["morph_ball"], new() { ["energy"] = 99 });
            room.Scene = LiveScene.Of(less);
            Step(120);
            SaveData next = SaveData.Capture(room.Played!, "", "");
            Expect.Equal("morph_ball", string.Join(", ", next.Owned.Where(static owned => owned is "morph_ball" or "charge_beam")));
            Expect.Equal(99, next.Capacities["energy"]);

            new PlayerChoices(play.Session.Configuration).ReducedMotion = true;
            Step(60);
            Expect.Equal(null, room.Played, "with less motion");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>With the cursor on the MODS page's tabs, a tap on the corner's OPEN goes down to the first mod, and one on its BACK leaves.</summary>
    [Check]
    public void TheCornerIsTakenWithTheCursorOnTheModsTabs()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), mods => mods.Install(folder =>
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"m\", \"name\": \"M\" }")));
        bool OnTabs() => (bool)typeof(ModernModsMode).GetField("_onTabs", Inside)!.GetValue(play.Session.Mode)!;
        play.Run(60);
        Expect.True(OnTabs(), "the page opens on its tabs");
        TapCorner(play, Controls.A);
        Expect.False(OnTabs(), "OPEN goes down to the first mod");
        play.Press(GameAction.MenuUp);
        Expect.True(OnTabs(), "up from the first mod is the tabs");
        TapCorner(play, Controls.B);
        play.Run(60);
        Expect.True(play.Session.Mode is TitleMode, $"BACK leads to {play.Session.Mode.GetType().Name}");
    }

    /// <summary>The controller's triggers go round the title's menus, past either end, from pages with tabs too (#5788).</summary>
    [Check]
    public void TheTriggersGoRoundTheTitlesMenus()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), static _ => { });
        play.Run(60);
        void Goes<T>(string trigger) where T : GameMode
        {
            IReadOnlySet<string> given = play.Session.Schemes.InputsGivenBy(new HashSet<string> { trigger });
            play.Press(Actions.All.Single(action => action.Name.StartsWith("menu_", StringComparison.Ordinal) && given.Contains(action.Name)));
            play.Run(60);
            Expect.True(play.Session.Mode is T, $"{trigger} leads to {typeof(T).Name}, and not {play.Session.Mode.GetType().Name}");
        }

        Goes<SavedGamesMode>("axis:5+");
        Goes<OptionsMenuMode>("axis:5+");
        Goes<ModsMode>("axis:5+");
        Goes<OptionsMenuMode>("axis:4+");
        Goes<SavedGamesMode>("axis:4+");
        Goes<ModsMode>("axis:4+");
    }

    /// <summary>Work begun on one of the MODS page's tabs, stopped, leaves the page as it was.</summary>
    [Check]
    public void StoppingWorkBegunOnATabStaysOnIt()
    {
        using var play = new ModPlaying(static () => new ModernModsMode(), static _ => { });
        play.Run(60);
        CancellationToken stopped = default;
        Func<CancellationToken, Task<Action>> work = stop =>
        {
            stopped = stop;
            return Task.Delay(Timeout.Infinite, stop).ContinueWith<Action>(static _ => static () => { }, CancellationToken.None);
        };
        typeof(ModsMode).GetMethod("BeginStoppable", Inside)!.Invoke(play.Session.Mode, [work]);
        play.Press(GameAction.Cancel);
        Expect.True(stopped.IsCancellationRequested, "going back stops the work");
        play.Run(60);
        Expect.True(play.Session.Mode is ModsMode, $"{play.Session.Mode.GetType().Name} follows");
    }

    /// <summary>
    /// Each of the HUD's rows is explained beside the list: a help is found by the name its row is shown under, so a row
    /// given another name without its help moved to it would be left with a line alone.
    /// </summary>
    [Check]
    public void EachRowOfTheHudIsExplained()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        IReadOnlyList<OptionsPage> pages = BookOf(play).Pages;
        string hud = play.Session.Text.Get("menu_hud");
        OptionsRow[] rows = [.. pages[0].Rows.Where(row => row.Group == hud)];
        Expect.Equal(4, rows.Length);
        foreach (OptionsRow row in rows)
            Expect.True(ModernHelp.For(play.Session, play.Session.Service<Game.Settings.HudStyles>(), row.Name) is { Choices.Length: > 0 }, $"{row.Name} is explained");
    }

    /// <summary>With REDUCED MOTION on, the room of the lights' settings is shown standing still, lit as they are set, and no other setting's is shown.</summary>
    [Check]
    public void TheLightsAreShownOnARoomStandingStillWithLessMotion()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        PlayerChoices settings = new(play.Session.Configuration) { ReducedMotion = true };
        var room = new ModernLiveRoom(play.Session) { Scene = LiveScenes.For("menu_darkness"), Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            string[] shown = [.. new[] { "menu_enable_lights", "menu_darkness", "menu_visor_light", "menu_3d_effects", "menu_hud_style", "menu_flashing" }.Where(row => room.Plays(LiveScenes.For(row)))];
            Expect.Equal("menu_enable_lights menu_darkness menu_visor_light menu_3d_effects", string.Join(' ', shown));

            Expect.Equal(1, Showings(room, 1), "showings of it");
            GameSession played = room.Played!;
            long at = played.PlayedUpdates;
            for (int update = 0; update < 200; update++)
                room.Step();
            Expect.Equal(at, played.PlayedUpdates, "updates it is at");
            settings.Darkness = 100;
            room.Step();
            Expect.Equal(2f, played.Light.Darkness);
            settings.ReducedMotion = false;
            for (int update = 0; update < 20; update++)
                room.Step();
            Expect.True(played.PlayedUpdates > at, "it plays again with motion");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>In a pause the lights are shown on a room played beside the one in play, which is left as it was: its random numbers, its lights, and where Samus is.</summary>
    [Check]
    public void ARoomIsPlayedOverAPausedGameAndLeavesItAsItWas()
    {
        GlitchRoom paused = GlitchRoom.Open("live_room_pause", 16, 16, static (_, row) => row == 12);
        using var play = new GlitchPlay(paused, Engine.Shared.PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        for (int update = 0; update < 400 && play.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
            play.Step();
        GameSession session = play.Session;
        (object, object, object, int, bool) Now() => (session.Random.Last, session.Player.GlobalPosition, session.RoomInPlay!, session.RoomInPlay!.GetChildCount(), session.Light.Shows(Look.Lighting));
        (object, object, object, int, bool) before = Now();
        var room = new ModernLiveRoom(session) { Scene = LiveScenes.For("menu_darkness"), Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            Expect.Equal(2, Showings(room, 2), "showings over the pause");
            Expect.True(!ReferenceEquals(room.Played!.RoomInPlay, session.RoomInPlay), "the room played is its own");
            Expect.Equal(before, Now());
        }
        finally
        {
            room.Free();
        }

        Expect.Equal(before, Now(), "with it let go");
    }

    /// <summary>
    /// A setting of the lights is shown on a room played for real, once the cursor has rested: over and over, taking the
    /// settings up as they change, with the game the menus are of left as it was. It is let go some time after the cursor
    /// leaves.
    /// </summary>
    [Check]
    public void ARoomIsPlayedForASettingOfTheLights()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        var room = new ModernLiveRoom(play.Session) { Scene = LiveScenes.For("menu_enable_lights"), Size = new Godot.Vector2(117, 39), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            void Run(int updates)
            {
                for (int update = 0; update < updates; update++)
                    room.Step();
            }

            PlayerChoices display = new(play.Session.Configuration);

            Run(5);
            Expect.Equal(null, room.Played, "before the cursor has rested");
            Run(60);
            GameSession played = room.Played ?? throw new InvalidOperationException("No room is played.");
            Expect.True(played.RoomInPlay is not null, "a room is in play in it");
            Expect.Equal(null, play.Session.RoomInPlay, "none is in the game the menus are of");

            (display.Lights, display.Darkness) = (true, 100);
            Run(1);
            Expect.Equal(2f, played.Light.Darkness);
            display.Lights = false;
            Run(1);
            Expect.True(!played.Light.Shows(Look.Lighting), "the lights are off in it");

            Run(900);
            Expect.True(ReferenceEquals(played, room.Played) && played.Mode is AttractDemoMode && played.RoomInPlay is not null, "it is played over and over");

            room.Size = Godot.Vector2.Zero;
            Run(60);
            Expect.True(ReferenceEquals(played, room.Played), "it stays a while with the cursor elsewhere");
            Run(600);
            Expect.Equal(null, room.Played, "and is let go after");

            room.Size = new Godot.Vector2(117, 39);
            Run(60);
            Expect.True(room.Played is not null, "it begins again");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>Every scene a setting of play is shown by has Samus go another way with it on: what it does is there to be seen.</summary>
    [Check]
    public void TheSceneOfASettingOfPlayShowsWhatItDoes()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        (string Row, Action<bool> Set)[] settings =
        [
            ("menu_auto_run", on => _ = new PlayerChoices(play.Session.Configuration) { AutoRun = on }),
            ("menu_moonwalk", on => _ = new PlayerChoices(play.Session.Configuration) { Moonwalk = on }),
            ("menu_respin", on => _ = new PlayerChoices(play.Session.Configuration) { Respin = on }),
            ("menu_speedkeep", on => _ = new PlayerChoices(play.Session.Configuration) { Speedkeep = on }),
            ("menu_infinite_space_jump", on => _ = new PlayerChoices(play.Session.Configuration) { InfiniteSpaceJump = on }),
            ("menu_turn_aiming_down", on => _ = new PlayerChoices(play.Session.Configuration) { TurnAimingDown = on }),
            ("menu_charge_saw", on => _ = new PlayerChoices(play.Session.Configuration) { ChargeSaw = on }),
        ];

        foreach ((string row, Action<bool> set) in settings)
        {
            List<string> Went(bool on)
            {
                set(on);
                LiveScene scene = LiveScenes.For(row)!;
                var room = new ModernLiveRoom(play.Session) { Scene = scene, Size = new Godot.Vector2(117, 62), Visible = true };
                TestRunner.Stage.AddChild(room);
                try
                {
                    var went = new List<string>();
                    for (int update = 0; update < 900 && went.Count < scene.DataIn(play.Session.Content).LastsUpdates - 20; update++)
                    {
                        room.Step();
                        if (room.Played is { Mode: AttractDemoMode { Shows: true } } played)
                            went.Add($"{played.Player.Position} {played.Player.State?.GetType().Name} {played.Player.Facing}");
                    }

                    Expect.True(went.Count >= scene.DataIn(play.Session.Content).LastsUpdates - 20, $"{row} is played to its end");
                    return went;
                }
                finally
                {
                    room.Free();
                    set(false);
                }
            }

            List<string> off = Went(on: false), with = Went(on: true);
            int apart = off.Zip(with).TakeWhile(pair => pair.First == pair.Second).Count();
            Expect.True(apart > 20 && apart < off.Count - 40, $"{row} is seen to do something, from update {apart} of {off.Count}");
        }
    }

    /// <summary>Every scene can be played, one after another in the one game, and each comes round again.</summary>
    [Check]
    public void EverySceneIsPlayedOverAndOver()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        _ = new PlayerChoices(play.Session.Configuration) { SoftFlashes = true, Flashing = false };
        var room = new ModernLiveRoom(play.Session) { Size = new Godot.Vector2(117, 66), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            // The scene before is still shown until the cursor has rested, which is a showing of its own.
            foreach (string row in LiveScenes.Rows.DistinctBy(LiveScenes.For))
            {
                Expect.True(play.Session.Text.Has(row), $"{row} is a row's words");
                room.Scene = LiveScenes.For(row);
                int begun = 0;
                bool shown = false, message = false;
                for (int update = 0; update < 1800 && begun < 3; update++)
                {
                    room.Step();
                    message |= room.Played?.Mode is MessageBoxMode;
                    bool shows = room.Played is { Mode: MessageBoxMode or AttractDemoMode { Shows: true } };
                    begun += shows && !shown ? 1 : 0;
                    shown = shows;
                }

                Expect.True(begun == 3, $"{row} is played, and again");
                Expect.Equal(row == "menu_modern_banners", message, row);
            }
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>A scene that would flash keeps still until the setting has been changed, and plays either way from then on.</summary>
    [Check]
    public void ASceneThatFlashesWaitsToBeAskedFor()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        void Soft(bool on) => _ = new PlayerChoices(play.Session.Configuration) { SoftFlashes = on };
        Soft(false);
        var room = new ModernLiveRoom(play.Session) { Scene = LiveScenes.For("menu_soft_flashes"), Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            int Shots(int updates)
            {
                int most = 0;
                for (int update = 0; update < updates; update++)
                {
                    room.Step();
                    most = Math.Max(most, room.Played?.RoomInPlay?.GetChildren().OfType<Engine.Actors.Projectile>().Count() ?? 0);
                }

                return most;
            }

            Expect.Equal(0, Shots(300), "shots while it keeps still");
            Soft(true);
            Expect.True(Shots(200) > 0, "it plays with the flashes soft");
            Soft(false);
            Expect.True(Shots(400) > 0, "and with them as they are, once that is chosen");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>
    /// Each mod of the project's that gives a scene has it played, over and over, with the mod switched off: the mod is on
    /// where it is played and nowhere else, and what the player has installed, laid and set is as it was.
    /// </summary>
    [Check]
    public void AModIsShownPlayedBeforeItIsSwitchedOn()
    {
        string[] ids = [.. Directory.EnumerateDirectories(RepositoryFolder.Of(ModRepository.Folder))
            .Where(static mod => File.Exists(Path.Combine(mod, "Release", ModPreviews.File))).Select(static mod => Path.GetFileName(mod))];
        Expect.True(ids.Length > 0, "a mod of the project's gives a scene");
        using var play = new ModPlaying(ModernSettingsMode.AtHome, [.. ids.Select(static id => new ProjectMod(id))]);
        GameSession session = play.Session;
        foreach (string id in ids)
            session.Mods.Switch(id, false);
        play.Run(60);
        string[] Written() => [.. Directory.EnumerateFiles(Path.GetDirectoryName(session.Mods.Find(ids[0]).Folder)!).Select(File.ReadAllText)];
        (string[] written, int changes, int layings, string style) = (Written(), session.Mods.Changes, session.Content.Layings, new PlayerChoices(session.Configuration).HudStyle);
        var scenes = new ModPreviews();
        var room = new ModernLiveRoom(session) { Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            foreach (string id in ids)
            {
                LiveScene scene = scenes.Of(session.Mods.Find(id))!;
                Expect.True(ReferenceEquals(scene, scenes.Of(session.Mods.Find(id))), $"{id}'s scene is read once");
                room.Scene = scene;
                Expect.Equal(2, Showings(room, 2), $"showings of {id}");
                GameSession played = room.Played!;
                Expect.Equal(id, string.Join(' ', played.Mods.All.Where(static mod => mod.On).Select(static mod => mod.Id)));
                Expect.True(played.Content.Layings > 0, $"{id} is laid where it is played");
                Expect.True(room.Plays(scene), $"{id} has not failed");
            }

            Expect.True(session.Mods.All.All(static mod => !mod.On), "every mod is still off");
            Expect.Equal(layings, session.Content.Layings, "layings over the player's own game");
            Expect.Equal(changes, session.Mods.Changes, "changes of the player's mods");
            Expect.Equal(style, new PlayerChoices(session.Configuration).HudStyle);
            Expect.Equal(string.Join('\n', written), string.Join('\n', Written()));
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>
    /// An option switched has the mod's scene begun again with it so, and a mod whose scene cannot be read, or that cannot be
    /// played with, is told of in the scene's place, while the settings' own go on being played.
    /// </summary>
    [Check]
    public void AModThatCannotBeShownPlayedLosesOnlyItsOwnScene()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static mods => InstallShown(mods, "whole", "unreadable", "broken"));
        InstalledMods mods = play.Session.Mods;
        foreach (string id in (string[])["whole", "unreadable", "broken"])
            mods.Switch(id, false);
        play.Run(60);
        File.WriteAllText(Path.Combine(mods.Find("unreadable").Folder, ModPreviews.File), "{ \"scene\": 1 }");
        File.WriteAllText(Path.Combine(mods.Find("broken").Folder, "looks", "probe", "look.json"), "{");
        var scenes = new ModPreviews();
        ModFailure unreadable = scenes.Of(mods.Find("unreadable"))!.Failure ?? throw new CheckFailedException("A scene that cannot be read says nothing is wrong.");
        Expect.Equal($"unreadable {ModPreviews.File} 1", $"{unreadable.Mod} {unreadable.File} {unreadable.Line}");
        LiveScene plain = scenes.Of(mods.Find("whole"))!;
        mods.SwitchOption("whole", "more", true);
        LiveScene fiery = scenes.Of(mods.Find("whole"))!;
        Expect.True(!ReferenceEquals(plain, fiery), "an option switched has the scene begun again");

        var room = new ModernLiveRoom(play.Session) { Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            room.Scene = fiery;
            Expect.Equal(1, Showings(room, 1), "showings with the option");
            Expect.True(room.Played!.Mods.Find("whole").Options.Single().On, "the option is on where it is played");
            LiveScene wrong = scenes.Of(mods.Find("broken"))!;
            room.Scene = wrong;
            Showings(room, 1, within: 60);
            Expect.Equal("broken", room.FailureOf(wrong)?.Mod, "the mod that cannot be played with");
            Expect.True(room.Played is null, "nothing of it is played");
            room.Scene = scenes.Of(mods.Find("unreadable"));
            room.Step();
            Expect.True(room.GetNode<Godot.Label>("Told") is { Visible: true, Text: var said } && said.Contains(ModPreviews.File, StringComparison.Ordinal), "what cannot be read is told");
            LiveScene setting = LiveScenes.For("menu_auto_run")!;
            Expect.True(room.Plays(setting), "a setting is");
            room.Scene = setting;
            Expect.Equal(1, Showings(room, 1), "showings of the setting");
            Expect.False(room.GetNode<Godot.Label>("Told").Visible, "nothing is told of a setting");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>The project's mod <paramref name="id"/> as its repository offers it, at <paramref name="commit"/>.</summary>
    private static RepositoryMod Offered(string id, string commit = "a")
    {
        var listed = new Engine.Values.ModRepositoryData();
        listed.Deserialize(File.ReadAllText(RepositoryFolder.Of(ModRepository.Folder, ModRepository.Manifest)));
        return new RepositoryMod("tree", commit, ModRepository.Described(id, listed.Mods[id], "somebody/mods"));
    }

    /// <summary>Every mod of the project's is shown by its clip, before it is installed, and nothing is installed by it.</summary>
    [Check]
    public void EveryModOfTheProjectsIsShownByItsClip()
    {
        var listed = new Engine.Values.ModRepositoryData();
        listed.Deserialize(File.ReadAllText(RepositoryFolder.Of(ModRepository.Folder, ModRepository.Manifest)));
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(30);
        GameSession session = play.Session;
        OfferedClips clips = session.Service<OfferedClips>();
        var room = new ModernLiveRoom(session) { Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            foreach (string id in listed.Mods.Keys)
            {
                RepositoryMod offered = Offered(id);
                Expect.Equal(null, clips.Of(offered), $"{id} before its clip is brought");
                LiveScene scene = clips.Keep(offered, ModClip.FilesIn(File.ReadAllBytes(RepositoryFolder.Of(ModRepository.Folder, ModRepository.Clips, id + ModClip.Ending))), session.Definition);
                Expect.True(ReferenceEquals(scene, clips.Of(offered)), $"{id}'s scene is kept");
                room.Scene = scene;
                Expect.Equal(1, Showings(room, 1), $"showings of {id}: {room.FailureOf(scene)}");
                Expect.Equal(id, string.Join(' ', room.Played!.Mods.All.Where(static mod => mod.On).Select(static mod => mod.Id)));
            }

            Expect.Equal(0, session.Mods.All.Count, "mods installed");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>Each file in a mod's clip is the mod's own as it is now: one that is not says that <c>Tests/clips.ps1</c> is to be run for it.</summary>
    [Check]
    public void AClipIsOfItsModAsItIsNow()
    {
        // A text file's lines end as the checkout has them.
        static string Plain(byte[] bytes) => Convert.ToHexString([.. bytes.Where(static each => each != '\r')]);
        foreach (string clip in Directory.EnumerateFiles(RepositoryFolder.Of(ModRepository.Folder, ModRepository.Clips), "*" + ModClip.Ending))
        {
            string id = Path.GetFileNameWithoutExtension(clip);
            foreach ((string path, byte[] bytes) in ModClip.FilesIn(File.ReadAllBytes(clip)))
            {
                string own = RepositoryFolder.Of(ModRepository.Folder, id, ModRepository.Released, path);
                Expect.True(File.Exists(own) && Plain(File.ReadAllBytes(own)) == Plain(bytes), $"{path} in the clip of {id} is the mod's: pwsh -File Tests/clips.ps1 {id}");
            }
        }
    }

    /// <summary>A clip with something wrong in it is told of in the scene's place, as its mod's; one with a file outside it is refused.</summary>
    [Check]
    public void WhatIsWrongWithAClipIsToldOf()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        OfferedClips clips = play.Session.Service<OfferedClips>();
        LiveScene Kept(string commit, params (string Path, byte[] Bytes)[] files) => clips.Keep(new RepositoryMod("tree", commit, new Engine.Values.ModManifestData { Id = "shown", Name = "Shown", Source = "somebody/mods" }), files, play.Session.Definition);
        Expect.Equal(("shown", ModPreviews.File, 1), Kept("b", (ModPreviews.File, "{ \"scene\": 1 }"u8.ToArray())).Failure is { } unread ? (unread.Mod, unread.File, unread.Line) : default, "a scene that cannot be read");
        Expect.Equal(ModPreviews.File, Kept("c", ("languages/english.json", "{}"u8.ToArray())).Failure?.File, "a clip with no scene");
        Expect.Throws<InvalidDataException>(() => Kept("d", ("../out.txt", [1])));
    }

    /// <summary>The room for a scene of a mod offered is kept while its clip is still to come, where it then is played, and is given back where there is none.</summary>
    [Check]
    public void TheRoomForASceneToComeIsKept()
    {
        using var play = new ModPlaying(static () => new NewGameMode(), static _ => { });
        play.Run(60);
        var page = new ModernPage(play.Session, ModernTheme.Of(play.Session.Content)) { Within = new Godot.Rect2(0, 0, 398, 224) };
        play.Session.Mode.AddChild(page);
        ModernLiveRoom room = (ModernLiveRoom)page.FindChild("LiveRoom", recursive: true, owned: false);
        (bool, Godot.Rect2) Laid(LiveScene? scene, bool comes)
        {
            string about = string.Join(' ', Enumerable.Repeat("It is said of it at some length.", 12));
            page.Show(new ModernSheet("Mods", [new ModernRow("One", About: about) { Scene = scene, SceneComes = comes }], 0) { AboutStays = true });
            typeof(ModernPage).GetMethod("DrawAbout", Inside)!.Invoke(page, null);
            return (room.Visible, new Godot.Rect2(room.Position, room.Size));
        }

        LiveScene offered = LiveScenes.For("menu_auto_run")! with { Among = play.Session.Mods };
        (bool kept, Godot.Rect2 place) = Laid(null, comes: true);
        Expect.True(kept, "its room is kept");
        Expect.Equal((true, place), Laid(offered, comes: false), "it is played there");
        Expect.False(Laid(null, comes: false).Item1, "with none to come no room is kept");
        new PlayerChoices(play.Session.Configuration).ReducedMotion = true;
        Expect.False(Laid(null, comes: true).Item1, "none is with less motion, as none is played");
    }

    /// <summary>
    /// The scene of a mod that gives a control scheme is played with it, by its inputs, though the player goes by another; and
    /// a scene lays the items its file says, in its own game alone.
    /// </summary>
    [Check]
    public void AModsSceneIsPlayedWithItsSchemeAndItems()
    {
        const string Place = "first_missile_chozo_missile_tank", Laid = "items/screw_attack.json";
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static mods => mods.Install(static folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), """{ "id": "steers", "name": "steers" }""");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "controls/steers.json"),
                """{ "name": "STEERS", "for": "physical", "code": "controls/steers.luau", "inputs": { "onward": { "name": "mapping_left" } } }""");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "controls/steers.luau"), "return { step = function(_self, inputs) return { left = inputs.onward } end }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, ModPreviews.File), $$"""
                { "scene": { "room": "rooms/brinstar/first_missile.room", "entry_point": "", "items": { "{{Place}}": "{{Laid}}" },
                  "start": { "x": 190, "y": 139, "facing": "left", "as": "standing" }, "view": { "x": 0, "y": 0 },
                  "inputs": [ { "updates": 40, "held": [ "onward" ] } ], "lasts_updates": 40 } }
                """);
        }));
        GameSession session = play.Session;
        session.Mods.Switch("steers", false);
        play.Run(60);
        string style = new PlayerChoices(session.Configuration).ControlStyle;
        var room = new ModernLiveRoom(session) { Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            room.Scene = new ModPreviews().Of(session.Mods.Find("steers"));
            Expect.Equal(1, Showings(room, 1), "showings");
            GameSession played = room.Played!;
            int from = played.Player.Position.X.Whole;
            for (int update = 0; update < 30; update++)
                room.Step();
            Expect.True(played.Player.Position.X.Whole < from - 10, $"its scheme's input has her go left, from {from} to {played.Player.Position.X.Whole}");
            Expect.Equal(Laid, played.Layout.Items[Place], "the item where it is played");
            Expect.Equal("items/missile_tank.json", session.WorldIndex.Authored.Items[Place], "the item in the player's own world");
            Expect.Equal(style, new PlayerChoices(session.Configuration).ControlStyle, "the player's own scheme");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>
    /// A scene let go of while it is made ready leaves nothing behind, its player least of all, who is in no room yet and
    /// would outlive the game (#4821): neither as another scene is shown, nor as the page goes.
    /// </summary>
    [Check]
    public void ASceneLetGoOfLeavesNoPlayerBehind()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        int homeless = 0;
        foreach (int updates in (int[])[10, 12, 60, 200])
        {
            foreach (bool freed in (bool[])[false, true])
            {
                var room = new ModernLiveRoom(play.Session) { Scene = LiveScenes.For("menu_auto_run"), Size = new Godot.Vector2(117, 62), Visible = true };
                TestRunner.Stage.AddChild(room);
                Engine.Actors.Player? player = null;
                try
                {
                    for (int update = 0; update < updates; update++)
                        room.Step();
                    player = room.Played!.Player;
                    homeless += player.GetParent() is null ? 1 : 0;
                    if (!freed)
                    {
                        // It stands still as it is, and is let go of once the cursor has not come back for a while.
                        room.Scene = null;
                        for (int update = 0; update <= 600; update++)
                            room.Step();
                        Expect.True(room.Played is null, "the scene is let go of");
                        Expect.True(!Godot.GodotObject.IsInstanceValid(player) || player.GetParent() is not null, $"after {updates} updates");
                    }
                }
                finally
                {
                    room.Free();
                }

                Expect.True(!Godot.GodotObject.IsInstanceValid(player), $"the player is gone with the page after {updates} updates");
            }
        }

        Expect.True(homeless > 0, "a player was in no room as a scene was let go of");
    }

    /// <summary>
    /// A mod whose code fails as its scene is played has it played no more, whether it fails in an update or as a frame is
    /// drawn: the mod, the file and the line are told in its place, and the page that tells of a failure in play is not shown.
    /// </summary>
    [Check]
    public void AModWhoseCodeFailsAsItIsShownIsToldOfInItsPlace()
    {
        foreach (string code in (string[])["return { step = function(self) error(\"probe\") end }", "return { draw = function(self) error(\"probe\") end }"])
        {
            using var play = new ModPlaying(ModernSettingsMode.AtHome, mods => ModPlaying.InstallLook(mods, code));
            play.Run(60);
            string id = play.Session.Mods.All.Single().Id;
            play.Session.Mods.Switch(id, false);
            play.Run(2);
            LiveScene setting = LiveScenes.For("menu_auto_run")!;
            var scene = new LiveScene("probe", setting.DataIn(play.Session.Content)) { Mod = id };
            var room = new ModernLiveRoom(play.Session) { Scene = scene, Size = new Godot.Vector2(117, 62), Visible = true };
            TestRunner.Stage.AddChild(room);
            try
            {
                for (int update = 0; update < 400 && room.FailureOf(scene) is null; update++)
                {
                    room.Step();
                    Expect.True(room.Played?.Mode is not IModFailureScreen, "the page of a failure is not shown in it");
                    play.Session.DrawLooks();
                }

                ModFailure failure = room.FailureOf(scene) ?? throw new CheckFailedException($"It is played on: {code}");
                Expect.Equal($"{id} looks/probe/look.luau 1", $"{failure.Mod} {failure.File} {failure.Line}");
                Expect.True(play.Session.Mode is OptionsMenuMode, "the menu goes on");
                string said = room.GetNode<Godot.Label>("Told") is { Visible: true, Text: var words } ? words : "";
                foreach (string part in (string[])[play.Session.Mods.Find(id).Manifest.Name, "looks/probe/look.luau", "1", "probe"])
                    Expect.True(said.Contains(part, StringComparison.Ordinal), $"\"{part}\" is in what is told: {said}");
                Expect.True(room.Played is null, "its game is let go of");
                room.Scene = setting;
                Expect.Equal(1, Showings(room, 1), "showings of a setting after it");
            }
            finally
            {
                room.Free();
            }
        }
    }

    /// <summary>A failure of the game's own in a scene is no mod's, and goes on to end the program as any does.</summary>
    [Check]
    public void AFailureOfTheGamesOwnInASceneIsNotHidden()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        AttractDemoData nowhere = new() { Room = "rooms/gone/gone.room", Start = new() { Facing = "right", As = "standing" }, LastsUpdates = 40 };
        var room = new ModernLiveRoom(play.Session) { Scene = new LiveScene("nowhere", nowhere), Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            Expect.Throws<ContentException>(() => Showings(room, 1, within: 60));
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>
    /// A setting's scene has the player's mods laid over assets of its own, so that what their code keeps is not the game's;
    /// with none on it reads the game's own, and nothing is read twice.
    /// </summary>
    [Check]
    public void ASettingsSceneSharesNoCodeOfTheModsWithTheGame()
    {
        foreach (bool on in (bool[])[true, false])
        {
            using var play = new ModPlaying(ModernSettingsMode.AtHome, static mods => InstallShown(mods, "whole"));
            play.Session.Mods.Switch("whole", on);
            play.Session.LayMods();
            play.Run(60);
            var room = new ModernLiveRoom(play.Session) { Scene = LiveScenes.For("menu_auto_run"), Size = new Godot.Vector2(117, 62), Visible = true };
            TestRunner.Stage.AddChild(room);
            try
            {
                Expect.Equal(1, Showings(room, 1));
                Expect.Equal(on, !ReferenceEquals(play.Session.Content, room.Played!.Content), $"a library of its own with the mod {(on ? "on" : "off")}");
                Expect.Equal(string.Join(" ", play.Session.Mods.Layers(playHeld: false)), string.Join(" ", room.Played.Mods.Layers(playHeld: false)), "the mods laid");
                var scenes = play.Session.Service<SceneLibrary>();
                ContentLibrary kept = scenes.For(play.Session);
                Expect.True(ReferenceEquals(kept, room.Played.Content), "the next scene has the same library");
                play.Session.LayModsAgain();
                Expect.Equal(on, !ReferenceEquals(kept, scenes.For(play.Session)), $"read anew once the mods' files are, with the mod {(on ? "on" : "off")}");
            }
            finally
            {
                room.Free();
            }
        }
    }

    /// <summary>A setting's scene is played with the player's mods, so one switched has it begun again; a mod's own goes on.</summary>
    [Check]
    public void AModSwitchedHasASettingsSceneBegunAgain()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static mods => InstallShown(mods, "whole", "other"));
        InstalledMods mods = play.Session.Mods;
        play.Run(60);
        var room = new ModernLiveRoom(play.Session) { Scene = LiveScenes.For("menu_auto_run"), Size = new Godot.Vector2(117, 62), Visible = true };
        TestRunner.Stage.AddChild(room);
        try
        {
            Expect.Equal(1, Showings(room, 1));
            GameSession before = room.Played!;
            mods.SwitchOption("whole", "more", true);
            play.Session.LayMods();
            Expect.Equal(1, Showings(room, 1), "showings with the option");
            Expect.True(!ReferenceEquals(before, room.Played), "the setting's scene is begun again");

            room.Scene = new ModPreviews().Of(mods.Find("other"));
            Expect.Equal(1, Showings(room, 1));
            GameSession own = room.Played!;
            mods.Switch("whole", false);
            play.Session.LayMods();
            for (int update = 0; update < 30; update++)
                room.Step();
            Expect.True(ReferenceEquals(own, room.Played), "the mod's own scene goes on");
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>A mod's scene stands in the place of its first picture: L and R turn from it to the others and back.</summary>
    [Check]
    public void TheButtonsOfPicturesTurnFromAModsScene()
    {
        using var play = new ModPlaying(static () => new ModernModsMode("whole"), static mods => InstallShown(mods, "whole"));
        InstalledMod mod = play.Session.Mods.Find("whole");
        play.Run(60);
        for (int at = mod.Manifest.Previews?.Count ?? 0; at < 2; at++)
        {
            string name = $"probe_{at}.png";
            Godot.Image.CreateEmpty(16, 16, false, Godot.Image.Format.Rgb8).SavePng(Path.Combine(mod.Folder, name));
            (mod.Manifest.Previews ??= []).Add(name);
        }

        MethodInfo shown = typeof(ModsMode).GetMethod("ModShown", Inside)!;
        LiveScene? Scene() => (LiveScene?)shown.ReturnType.GetProperty("Scene")!.GetValue(shown.Invoke(play.Session.Mode, null));
        Expect.True(Scene() is not null, "the scene is shown first");
        play.Press(Actions.MenuPageRight);
        Expect.True(Scene() is null, "R turns to a picture");
        play.Press(Actions.MenuPageLeft);
        Expect.True(Scene() is not null, "L turns back to the scene");
    }

    /// <summary>
    /// The world is read once for the game played and one beside it whose mods touch no room or thing in one, and again where
    /// they do, that a room is made from what a mod changes being such a touch.
    /// </summary>
    [Check]
    public void TheWorldIsReadAgainOnlyForAModThatChangesARoom()
    {
        string folder = Path.Combine(Path.GetTempPath(), "world-" + Guid.NewGuid().ToString("N"));
        ContentLibrary whole = ContentLibrary.ForProject();
        WorldIndex known = WorldIndex.Of(ProjectDefinition.Loaded, whole);
        WorldIndex With(string file, string text)
        {
            string layer = Path.Combine(folder, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(layer, file))!);
            File.WriteAllText(Path.Combine(layer, file), text);
            ContentLibrary beside = whole.WithNothingLaid();
            beside.LayOver([layer]);
            return WorldIndex.Of(ProjectDefinition.Loaded, beside);
        }

        try
        {
            Expect.True(ReferenceEquals(known, With("looks/probe/look.json", "{}")), "a look leaves the world as it is");
            WorldIndex changed = With("rooms/crateria/landing_site.room", "{ \"map_cell\": [1, 1] }");
            Expect.True(!ReferenceEquals(known, changed), "a room changed has the world read");
            Expect.True(known.PlaceOf("rooms/crateria/landing_site.room") != changed.PlaceOf("rooms/crateria/landing_site.room"), "and it is as the mod has it");
            Expect.True(ReferenceEquals(known, With("looks/probe/look.json", "{}")), "and the game's own is kept");
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>How many times <paramref name="room"/> begins to show its scene, counted to <paramref name="most"/>. One begun before counts for none: it is let run out.</summary>
    private static int Showings(ModernLiveRoom room, int most, int within = 1800)
    {
        int begun = 0;
        bool shown = false;
        LiveScene? scene = room.Scene;
        for (int update = 0; update < within && begun < most; update++)
        {
            room.Step();
            bool shows = room.Played is { Definition: Demos.DemoGame game, Mode: AttractDemoMode { Shows: true } } && ReferenceEquals(game.Scene, scene);
            begun += shows && !shown ? 1 : 0;
            shown = shows;
        }

        return begun;
    }

    /// <summary>Installs a mod of each of <paramref name="ids"/>, with a look of rooms that draws nothing, an option of look, and a scene to show it played.</summary>
    private static void InstallShown(InstalledMods mods, params string[] ids)
    {
        foreach (string id in ids)
        {
            mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
                    $$"""{ "id": "{{id}}", "name": "{{id}}", "options": [ { "id": "more", "name": "More", "on": false } ] }""");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "looks/probe/look.json"), """{ "of": "rooms", "pens": {}, "code": "looks/probe/look.luau" }""");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "looks/probe/look.luau"), "return {}");
                File.WriteAllText(InstalledMods.PlaceIn(folder, "options/more/looks/probe/look.luau"), "return {} -- more");
                File.WriteAllText(InstalledMods.PlaceIn(folder, ModPreviews.File), """
                    { "scene": { "room": "rooms/brinstar/green_hill_zone.room", "entry_point": "",
                      "start": { "x": 1378, "y": 939, "facing": "right", "as": "standing" }, "view": { "x": 1250, "y": 789 },
                      "inputs": [ { "updates": 40, "held": [] } ], "lasts_updates": 40 } }
                    """);
            });
        }
    }

    /// <summary>Going back is heard as itself, neither as the cursor moving nor as something chosen: from the settings' rows to their tabs, and from those to the title.</summary>
    [Check]
    public void GoingBackHasASoundOfItsOwn()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        string Heard(GameAction press)
        {
            play.Session.Sounds.TakeAccepted();
            play.Press(press);
            return string.Join(" ", play.Session.Sounds.TakeAccepted().Select(sound => sound.Sound));
        }

        Expect.Equal(Sounds.MenuMove, Heard(GameAction.MenuDown));
        Expect.Equal(Sounds.MenuBack, Heard(GameAction.Cancel));
        Expect.Equal(Sounds.MenuBack, Heard(GameAction.Cancel));
    }

    /// <summary>
    /// A game over asks to go on or to quit in the modern look, right moving to quitting, which leads to the title in as many
    /// updates as the cartridge's own page takes; under TAS SYNC that page is shown.
    /// </summary>
    [Check]
    public void AGameOverAsksInTheModernLookAndKeepsItsTime()
    {
        int Quits(bool tasSync)
        {
            using var play = new GlitchPlay("rooms/crateria/landing_site.room", Engine.Shared.PixelPosition.FromWhole(1152, 900), Engine.Shared.Facing.Right,
                projectMods: [], tasSync: tasSync, first: tasSync ? static () => new GameOverMode() : static () => new ModernGameOverMode());
            for (int update = 0; update < 400; update++)
                play.Step();
            ModernPage? page = PageOf(play.Session.Mode);
            Expect.Equal(!tasSync, page is not null, $"the modern page, TAS SYNC {tasSync}");
            if (page is not null)
            {
                GameText text = play.Session.Text;
                Expect.Equal(text.Get("menus_game_over"), page.Shown!.Heading);
                Expect.Equal($"{text.Get("menus_continue")}, {text.Get("menus_quit_to_title")}", Rows(page));
                Expect.Equal(0, page.Shown.Row);
                Expect.Equal(ModernWords.Cased(text, text.Get("game_over_find_the_metroid_larva")), page.Shown.Notice);
            }

            play.Step(GameAction.MenuDown);
            play.Step();
            if (page is not null)
                Expect.Equal(1, page.Shown!.Row);
            play.Step(GameAction.Confirm);
            for (int update = 1; update < 900; update++)
            {
                if (play.Session.Mode is not GameOverMode)
                {
                    Expect.True(play.Session.Mode is TitleMode, $"quitting leads to {play.Session.Mode.GetType().Name}");
                    return update;
                }

                play.Step();
            }

            throw new CheckFailedException("The page is never left.");
        }

        Expect.Equal(Quits(tasSync: true), Quits(tasSync: false));
    }

    /// <summary>The screen a mod's failure stops play on says in the modern look which mod it is, where in it and what is wrong, over its rows, and quits to the title.</summary>
    [Check]
    public void AModsFailureIsToldInTheModernLook()
    {
        using var play = new ModPlaying(static () => new FailureThen(new ModFailure("weather", "Weather", "looks/weather.luau", 42, "attempt to index nil")), static _ => { });
        play.FailureOf(() => play.Run(1));
        play.Run(60);
        ModernPage page = PageOf(play.Session.Mode) ?? throw new CheckFailedException("There is no modern page.");
        GameText text = play.Session.Text;
        Expect.Equal(text.Get("menus_mod_failed"), page.Shown!.Heading);
        Expect.Equal($"{text.Get("menus_quit_to_title")}, {text.Get("menus_mod_page")}", Rows(page));
        string said = page.Shown.Words ?? "";
        foreach (string part in (string[])["Weather", "weather.luau", "42", "attempt to index nil"])
            Expect.True(said.Contains(part, StringComparison.Ordinal), $"\"{part}\" is in what is said: {said}");
        play.Press(GameAction.Confirm);
        play.Run(60);
        Expect.True(play.Session.Mode is TitleMode, $"the first row leads to {play.Session.Mode.GetType().Name}");
    }

    /// <summary>A question is answered by what it asks to do or by leaving it be, in the words of what it does.</summary>
    [Check]
    public void AQuestionIsAnsweredByWhatItDoes()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        GameText text = play.Session.Text;
        Expect.Equal($"{ModernWords.Cased(text, text.Get("menus_quit"))}, {ModernWords.Cased(text, text.Get("mods_cancel"))}", string.Join(", ", MenuQuestion.Answers(text, "menus_quit").Select(static row => row.Name)));
    }

    /// <summary>With the cursor on the settings' tabs, each tab is told of beside the rows.</summary>
    [Check]
    public void EachTabOfTheSettingsIsToldOf()
    {
        using var play = new ModPlaying(ModernSettingsMode.AtHome, static _ => { });
        play.Run(60);
        ModernPage page = PageOf(play.Session.Mode)!;
        Expect.True(page.Shown!.OnTabs, "the settings open on their tabs");
        var told = new HashSet<string>();
        int tabs = page.Shown.Tabs!.Count;
        for (int tab = 0; tab < tabs; tab++)
        {
            Expect.True(page.Shown!.OfTab is { Help.What.Length: > 0 }, $"tab {tab} is told of");
            told.Add(page.Shown.OfTab!.Help!.What);
            play.Press(GameAction.MenuRight);
        }

        Expect.Equal(tabs, told.Count, "what is said of the tabs");
    }

    /// <summary>A mod's option is written as the game's own are, its names and short forms keeping their capitals.</summary>
    [Check]
    public void AModsOptionIsWrittenAsASetting()
    {
        var text = Engine.Shared.GameText.Of("the check's words", new Dictionary<string, string> { ["menus_case_kept"] = "HUD", ["menus_case_names"] = "Wrecked Ship" });
        Expect.Equal("Heavy physics", ModernWords.AsOption(text, "Heavy Physics"));
        Expect.Equal("Fire power bomb", ModernWords.AsOption(text, "Fire Power Bomb"));
        Expect.Equal("Show HUD in Wrecked Ship", ModernWords.AsOption(text, "Show HUD In Wrecked Ship"));
    }

    /// <summary>A description with too many lines ends at a whole sentence, and one with room is shown in full.</summary>
    [Check]
    public void ADescriptionEndsAtAWholeSentence()
    {
        const string First = "One short sentence.", Rest = " A second one that is a good deal longer than the first and takes lines of its own.";
        Godot.Font font = ModernTheme.Of(ContentLibrary.ForProject()).Regular;
        Expect.Equal(First, ModernFit.WholeSentences(font, First + Rest, 8, 120, 2));
        Expect.Equal(First + Rest, ModernFit.WholeSentences(font, First + Rest, 8, 120, 20));
    }

    /// <summary>The page shown in the modern look somewhere under <paramref name="under"/>; null where there is none.</summary>
    private static ModernPage? PageOf(Godot.Node under) => under as ModernPage ?? under.GetChildren().Select(PageOf).FirstOrDefault(static page => page is not null);

    private static string Rows(ModernPage page) => string.Join(", ", page.Shown!.Rows.Select(static row => row.Name));

    private static int RowOf(ModPlaying play) => BookOf(play).Row;

    /// <summary>The settings' pages, and where the cursor is on them.</summary>
    private static OptionsBook BookOf(ModPlaying play) => (OptionsBook)typeof(OptionsMenuMode).GetField("_book", Inside)!.GetValue(play.Session.Mode)!;

    /// <summary>Confirms on the Find page's first row, and gives what is then typed into.</summary>
    private static Godot.LineEdit Search(ModPlaying play)
    {
        play.Press(GameAction.Confirm);
        return play.Session.Mode.FindChild("Entry", true, false) as Godot.LineEdit ?? throw new CheckFailedException("Nothing is typed into.");
    }

    private static void OpenFind(ModPlaying play)
    {
        while (BookOf(play).Page != 0)
            play.Press(GameAction.Cancel);
        Button(play, Controls.Select);
    }

    /// <summary>Presses the button bound to <paramref name="control"/>, which gives <paramref name="actions"/>.</summary>
    private static void Button(ModPlaying play, string control, params GameAction[] actions)
    {
        IReadOnlyList<string> pressed = [play.Session.Options.Bindings[control][0]];
        GameAction[] given = [.. actions.Union(play.Session.Schemes.InputsGivenBy(pressed.ToHashSet()).Select(static input => new GameAction(input)))];
        play.Session.Step(new GameInput(given, given, pressed));
        play.Run(1);
    }

    /// <summary>Taps the corner's button marked <paramref name="control"/>.</summary>
    private static void TapCorner(ModPlaying play, string control)
    {
        CornerButtons corner = play.Session.Mode.FindChildren("*", "", true, false).OfType<CornerButtons>().Single(each => !each.IsQueuedForDeletion());
        Godot.Vector2 at = corner.GetGlobalTransformWithCanvas()
            * ((List<(string Control, Godot.Rect2 Area)>)typeof(CornerButtons).GetField("_areas", Inside)!.GetValue(corner)!).Single(area => area.Control == control).Area.GetCenter();
        play.Session.Step(new GameInput([], [], pointer: new Engine.Input.Pointer(new Godot.Vector2I((int)at.X, (int)at.Y), Moved: true, Pressed: true, Back: false, Wheel: 0, Tapped: true)));
        play.Run(1);
    }
}

/// <summary>Stops play at <paramref name="failure"/> on its first update, as a mod's failure does.</summary>
/// <param name="failure">What went wrong, in which mod.</param>
internal sealed partial class FailureThen(ModFailure failure) : GameMode
{
    /// <inheritdoc/>
    public override GameMode Step(GameInput input) => ModFailureMode.Of(Session, failure);
}
