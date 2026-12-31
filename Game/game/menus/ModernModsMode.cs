using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;

namespace Game.Menus;

/// <summary>
/// The menu of mods (<see cref="ModsMode"/>) in the modern looks: INSTALLED, BROWSE and REPOSITORIES are tabs of one
/// page, so that there is no page before them; the rest of its pages are the same, on the same rows. A mod shows its
/// picture, or the scene or clip it is shown by, beside its rows.
/// </summary>
public partial class ModernModsMode : ModsMode
{
    private static readonly Page[] Tabbed = [Page.Installed, Page.Browse, Page.Repositories];

    /// <summary>The words for what each of them holds.</summary>
    private static readonly string[] TabAbout = ["menus_mods_installed_about", "menus_mods_browse_about", "menus_mods_repositories_about"];

    private ModernScreen? _modern;

    /// <summary>The top of the page, where the title's menus are listed.</summary>
    private MenuTop? _top;

    /// <summary>Whether the cursor stands on the tabs, as it does as the menu opens, rather than on a row.</summary>
    private bool _onTabs;

    /// <summary>The page the modern look showed last, which a page other than it is shown from its top.</summary>
    private (Page Page, string? Key)? _drawn;

    /// <summary>The updates the cursor rests on a mod offered before its clip is brought, so that going down the list brings none, as the data has it (<see cref="ModernModsData"/>); read as the menu is laid.</summary>
    private int _restsToBring;

    /// <summary>The mod offered the cursor rests on, and for how many updates.</summary>
    private (string? Key, int Updates) _restsOn;

    /// <summary>The preview picture shown; null while none is.</summary>
    private TextureRect? _picture;

    /// <summary>The menu, opening on the page of the mod <paramref name="opens"/> where it is installed, <paramref name="back"/> what going back from it leads to.</summary>
    internal ModernModsMode(string? opens = null, Func<GameMode>? back = null) : base(opens, back) { }

    private ModernScreen Modern => _modern ?? throw NotShown();

    /// <inheritdoc/>
    private protected override bool InCapitals => false;

    /// <inheritdoc/>
    private protected override Color LitColour => ModernTheme.Now.Warning;

    /// <inheritdoc/>
    private protected override Color MutedColour => ModernTheme.Now.Muted;

    /// <inheritdoc/>
    private protected override CornerButtons Corner => Modern.Corner;

    /// <inheritdoc/>
    private protected override string OptionName(string name) => ModernWords.AsOption(Session.Text, name);

    /// <summary>In sentence case, what fills the words keeping its own letters.</summary>
    /// <inheritdoc/>
    private protected override string Cased(string name, ReadOnlySpan<(string Placeholder, string Words)> fills)
    {
        // What fills them stands as a mark while the words are cased, so that a mod's name keeps its own letters.
        var marked = new (string, string)[fills.Length];
        for (int at = 0; at < fills.Length; at++)
            marked[at] = (fills[at].Placeholder, $"{(char)(0xE000 + at)}");
        string words = ModernWords.Cased(Session.Text, Session.Text.Get(name, marked)).Replace("github", "GitHub", StringComparison.Ordinal);
        for (int at = 0; at < fills.Length; at++)
            words = words.Replace($"{(char)(0xE000 + at)}", fills[at].Words, StringComparison.Ordinal);
        return words;
    }

    /// <inheritdoc/>
    private protected override void Lay()
    {
        _modern = new ModernScreen(this, Session, depth: 11);
        _restsToBring = Session.Content.Data<ModernMenuData>(ModernPage.DataFile).Mods.RestsToBring;
        _modern.Layer.AddChild(_measure);
        ModernPage.Dress(_measure);
    }

    /// <summary>On the tabs, INSTALLED the one shown.</summary>
    /// <inheritdoc/>
    private protected override void OpenFirst()
    {
        _onTabs = true;
        Open(Page.Installed, null, 0);
    }

    /// <summary>With no fade of its own: the screen fades itself.</summary>
    /// <inheritdoc/>
    private protected override void ComeUp(ScreenFade fade)
    {
        fade.FadeIn(1);
        fade.Step();
    }

    /// <inheritdoc/>
    private protected override bool CornerIsHeld => _top is { HasCorner: true };

    /// <inheritdoc/>
    private protected override bool OnTabs => _onTabs;

    /// <inheritdoc/>
    private protected override bool OffersReadingAgain => true;

    /// <inheritdoc/>
    private protected override string? ReadingSaid => _reading is not null ? Session.Text.Get("menus_mods_reading") : base.ReadingSaid;

    /// <inheritdoc/>
    private protected override string BackSound => Data.Sounds.MenuBack;

    /// <inheritdoc/>
    private protected override bool StaysWhenStopped => Array.IndexOf(Tabbed, _page) >= 0;

    /// <inheritdoc/>
    private protected override Task FindClips(IReadOnlyList<RepositoryMod> mods) => _clips.Find(mods, OnGitHub);

    /// <inheritdoc/>
    private protected override GameMode? StepLook(GameInput input)
    {
        ModernScreen screen = Modern;
        screen.Step();
        screen.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (!screen.Leaving)
            return null;
        if (!screen.Gone || _afterFade is not { } after)
            return this;
        _afterFade = null;
        return after() ?? this;
    }

    /// <inheritdoc/>
    private protected override bool StepQuestionOver(GameInput input)
    {
        if (_top is not { Asking: true })
            return false;
        StepModern(input);
        return true;
    }

    /// <inheritdoc/>
    private protected override bool StepOwn(GameInput input) => StepModern(input);

    /// <inheritdoc/>
    private protected override void ScrollDetails(int by) => Modern.Page.Nudge(by * 18);

    /// <summary>Up from a tab's first row goes to the tabs.</summary>
    /// <inheritdoc/>
    private protected override bool LeavesRowsUpward(GameInput input)
    {
        if (_row != 0 || !input.WasAsked(GameAction.MenuUp) || Array.IndexOf(Tabbed, _page) < 0)
            return false;
        ToTabs();
        return true;
    }

    /// <summary>The question has its two answers side by side.</summary>
    /// <inheritdoc/>
    private protected override int MoveAsked(GameInput input) =>
        _page == Page.Ask ? MenuQuestion.Turned(input) is { } yes && yes != (_row == 0) ? 1 : 0 : base.MoveAsked(input);

    /// <summary>From a row of a tab it goes to the tabs, as the settings do, and from the tabs out of the menu.</summary>
    /// <inheritdoc/>
    private protected override bool GoesBackOwnWay()
    {
        if (Array.IndexOf(Tabbed, _page) < 0)
            return false;
        if (!_onTabs)
        {
            ToTabs(back: true);
            return true;
        }

        Sound(_ => BackSound);
        // A mod switched on that asks to reach a host or keep a store is asked about first (#5922).
        Func<GameMode> back = Back ?? (static () => new TitleMode(TitleMode.Beginning.AtRest));
        TurnTo(() => ModApprovalMode.Due(Session, back) ?? back(), sceneToo: Back is null);
        return true;
    }

    /// <inheritdoc/>
    private protected override LineEdit AddEntry(string name, string typed)
    {
        LineEdit entry = ModernPage.Entry(name, typed);
        Modern.Layer.AddChild(entry);
        return entry;
    }

    /// <summary>A reading that failed is tried again by A, FIND is chosen as the menus' rows are, and which of a mod's pictures is shown, L and R turning them, stands in the corner, not over the picture.</summary>
    /// <inheritdoc/>
    private protected override void AddToCorner(List<(CornerButtons.Button Button, Act Act)> buttons, Row row)
    {
        if (_page == Page.Browse && row.Act == Act.Nothing && FailedToRead)
            buttons.Add((new CornerButtons.Button(Data.Controls.A, "menus_try_again"), Act.Open));
        else if (_page == Page.Browse && row.Act == Act.Search && _typing is null)
            buttons.Add((MenuTop.Select, Act.Open));
        if (_page is (Page.InstalledMod or Page.Offered) && ModShown() is { Pictures: > 1 } turned)
            buttons.Add((new CornerButtons.Button(Data.Controls.L, "mods_preview_count", Data.Controls.R,
                Said: Said("mods_preview_count", ("at", $"{turned.At + 1}"), ("count", $"{turned.Pictures}"))), Act.Nothing));
    }

    /// <inheritdoc/>
    private protected override void ShowPage()
    {
        _picture?.QueueFree();
        _picture = null;
        Modern.Page.Visible = _page != Page.Preview;
        if (_page == Page.Preview)
            ShowPreview();
        else
            ShowModern();
    }

    /// <inheritdoc/>
    private protected override void Redraw() => ShowModern();

    /// <inheritdoc/>
    private protected override void ShowChoice() => ShowModern();

    /// <inheritdoc/>
    private protected override void ShowSaid()
    {
        if (_page != Page.Preview)
            ShowModern();
    }

    /// <inheritdoc/>
    private protected override int? RowAt(Pointer pointer) => _page is Page.Details or Page.Preview ? null : Modern.Page.RowAt(pointer);

    /// <inheritdoc/>
    private protected override void Flash(int row) => Modern.Page.Flash(row);

    /// <summary>
    /// Goes on to another menu, the page alone going, over the same scene, once the looks of the mods laid now have had their
    /// shaders drawn (#5311).
    /// </summary>
    private void TurnTo(Func<GameMode?> then, bool sceneToo = false, bool toLinked = false)
    {
        Modern.Leave(sceneToo, toLinked);
        _afterFade = () => then() is { } next ? Engine.Looks.LookShadersMode.Before(Session, () => next) : null;
    }

    /// <summary>Takes what the modern look alone has: the menus along the top, the tabs, a switch pressed in a list, and rows dragged; whether the update is spent.</summary>
    private bool StepModern(GameInput input)
    {
        ModernScreen modern = Modern;
        int tab = Array.IndexOf(Tabbed, _page);
        if (tab >= 0 && (_top ??= new MenuTop(Session, _release, modern, MainMenuItem.Mods, () => Sound(menu => menu.MoveSound), () => Sound(menu => menu.SelectSound))).Step(input, first: _onTabs))
        {
            if (_top.Goes is { } goes)
                TurnTo(goes.Then, sceneToo: !goes.ToLinked, toLinked: goes.ToLinked);
            return true;
        }

        if (_page == Page.Preview)
            return false;
        if (input.Pointer.Pressed && modern.Page.TabAt(input.Pointer) is { } pressed)
        {
            if (tab < 0)
                GoBack();
            else if (pressed != tab)
                OpenTab(pressed);
            return true;
        }

        // L and R turn the tabs from anywhere on them, round past either end, the cursor staying among the rows where it is there.
        int by = input.WasPressed(Data.Actions.MenuPageLeft) ? -1 : input.WasPressed(Data.Actions.MenuPageRight) ? 1 : 0;
        if (tab >= 0 && by != 0)
        {
            modern.Page.Turns(by);
            OpenTab((tab + by + Tabbed.Length) % Tabbed.Length);
            return true;
        }

        if (tab >= 0 && _onTabs)
        {
            int turn = input.WasAsked(GameAction.MenuLeft) ? -1 : input.WasAsked(GameAction.MenuRight) ? 1 : 0;
            if (turn != 0)
            {
                OpenTab((tab + turn + Tabbed.Length) % Tabbed.Length);
                return true;
            }
        }

        // From the tabs, down or A goes to the first row, and a pointer to the one it is on.
        if (_onTabs && NothingInstalled)
        {
            // There is nothing to go down to: A goes to where mods are found.
            if (input.WasPressed(GameAction.Confirm) || Corner.Pressed(input, Data.Controls.A))
            {
                OpenTab(Array.IndexOf(Tabbed, Page.Browse));
                return true;
            }
        }
        else if (_onTabs)
        {
            bool down = input.WasAsked(GameAction.MenuDown) || input.WasPressed(GameAction.Confirm) || Corner.Pressed(input, Data.Controls.A), on = RowAt(input.Pointer) is not null && (input.Pointer.Moved || input.Pointer.Pressed);
            _onTabs = !down && !on && tab >= 0;
            if (down)
                Sound(menu => menu.MoveSound);
            if (!_onTabs)
                ShowModern();
            if (down)
                return true;
        }

        // A tap or a click on a listed mod's switch switches it; on the rest of its row, opens it.
        if (_page == Page.Installed && (input.Pointer.Pressed || input.Pointer.Tapped) && input.Pointer.At is { } press && modern.Page.SwitchAt(press) && RowAt(input.Pointer) is { } switched)
        {
            if (input.Touches.Count > 0 && !input.Pointer.Tapped)
                return modern.Page.Drags(input.Touches);
            _row = switched;
            Sound(menu => menu.SelectSound);
            Take(new Row(Act.SwitchListed));
            return true;
        }

        return modern.Page.Drags(input.Touches);
    }

    /// <summary>Puts the cursor on the tabs, from the row it is on; down from them is the first row.</summary>
    private void ToTabs(bool back = false)
    {
        Sound(menu => back ? Data.Sounds.MenuBack : menu.MoveSound);
        (_onTabs, _row) = (true, 0);
        ShowModern();
    }

    private void OpenTab(int tab)
    {
        Sound(menu => menu.MoveSound);
        if (Tabbed[tab] == Page.Browse && _offered is null && _reading is null)
            Read();
        Open(Tabbed[tab], null, 0);
    }

    /// <summary>Shows the page as it now stands.</summary>
    private void ShowModern()
    {
        ModernScreen modern = Modern;
        ShowCorner();
        ModernTheme theme = ModernTheme.Now;
        ModLook? mod = ModShown();
        int tab = Array.IndexOf(Tabbed, _page);
        ModernSheet sheet;
        if (_page == Page.Details)
        {
            sheet = new ModernSheet(HeadingOf(Page.Details), [.. DetailLooks().Select(look => new ModernRow(look.Name, Value: look.Value ?? "", Warns: look.Tone == Tone.Lit))], -1)
            {
                From = HeadingOf(_from), Words = ManifestShown()?.Description, Seen = (int)MainMenuItem.Mods,
            };
        }
        else if (_page == Page.Ask)
        {
            sheet = new ModernSheet(Asked(), MenuQuestion.Answers(Session.Text, _askFrom == Page.Repositories ? "mods_remove" : "mods_uninstall"), _row) { Asks = true, Notice = RowAbout(new Row(Act.Yes)) };
        }
        else
        {
            sheet = new ModernSheet(tab >= 0 ? MainMenu.Named(Session, MainMenuItem.Mods) : HeadingOf(_page),
                [.. _shown.Select((row, at) => ModernRowOf(row, at, at == _row ? mod : null))], _row)
            {
                Tabs = tab >= 0 ? [.. Tabbed.Select(HeadingOf)] : [], Tab = Math.Max(0, tab), OnTabs = _onTabs, TabsTurned = tab >= 0, AboutStays = true, OfTab = tab >= 0 ? new ModernRow(HeadingOf(_page), About: Session.Text.Get(TabAbout[tab])) : null,
                From = _page switch { Page.InstalledMod => HeadingOf(Page.Installed), Page.Offered => HeadingOf(Page.Browse), _ => null },
                Notice = _page is Page.InstalledMod or Page.Offered && mod is not null ? string.Join('\n', Standing(mod)) : null,
                AboutLines = 3, Seen = (int)MainMenuItem.Mods,
            };
        }

        bool fresh = _drawn != (_page, _key);
        _drawn = (_page, _key);
        modern.Page.Show(tab >= 0 ? sheet.Linked(Session, _release, MainMenuItem.Mods) : sheet, fresh);
        if (_typing?.Entry is { } entry)
            modern.Page.Lay(entry, _row);
        if (modern.Layer.IsInsideTree())
        {
            Rect2 display = ScreenLayer.WholeDisplayAround(modern.Page);
            (_measure.Position, _measure.Size) = (new Vector2(display.Position.X + 14, display.End.Y - 24), new Vector2(80, 2));
        }
    }

    /// <summary>What asks for YES or NO, in words.</summary>
    private string Asked() => _askFrom == Page.Repositories ? Session.Text.Get("menus_mods_remove_ask", ("name", KeyShown())) : Session.Text.Get("menus_mods_uninstall_ask", ("name", NameOf(Mods.Find(UninstallingId()).Manifest)));

    /// <summary>A mod's maker, that an update of it is offered, that it changes play, and what is wrong with it.</summary>
    private IEnumerable<string> Standing(ModLook mod)
    {
        string made = string.Join("  ·  ", new[] { Made(mod.Manifest, mod.ChangesPlay), mod.Updates ? UpdateOffered() : null }.OfType<string>());
        return [.. made.Length > 0 ? [made] : Array.Empty<string>(), .. mod.Wrong.Count > 0 ? [string.Join(". ", mod.Wrong)] : Array.Empty<string>()];
    }

    /// <summary>A mod's maker, and that it changes play where it does; none where there is neither to say.</summary>
    private string? Made(Engine.Values.ModManifestData mod, bool changesPlay)
    {
        string? maker = mod.Author is { Length: > 0 } author ? Said("mods_author", ("author", author)) : null;
        return !changesPlay ? maker : maker is null ? Said("mods_changes_play") : $"{maker}  ·  {Said("mods_changes_play")}";
    }

    private ModernRow ModernRowOf(Row row, int at, ModLook? mod)
    {
        RowLook look = LookOf(row, at);
        InstalledMod? listed = row.Act switch { Act.OpenInstalled => Mods.Find(Key(row)), Act.Switch => Mods.Find(KeyShown()), _ => null };
        bool aside = listed is not null && IsSetAside(listed);
        ModernMark mark = row.Act switch
        {
            Act.OpenInstalled or Act.Switch when aside => ModernMark.None,
            Act.OpenInstalled or Act.Switch or Act.SwitchOption or Act.OfferedOption => ModernMark.Switch,
            Act.Tag => ModernMark.Choice,
            Act.OpenOffered or Act.Details or Act.Previews or Act.OpenPage or Act.Needs or Act.AddRepository => ModernMark.Opens,
            _ => ModernMark.None,
        };
        bool on = row.Act switch
        {
            Act.OpenInstalled or Act.Switch => listed!.On,
            Act.SwitchOption => OptionOf(row).On,
            Act.OfferedOption => OfferedOptionOf(row).On,
            _ => false,
        };
        bool newer = look.SecondLit || (row.Act == Act.OpenOffered && look.Tone == Tone.Lit && InstalledAs(OfferedOf(Key(row)).Id) is not null);
        string value = mark == ModernMark.Switch ? look.SecondLit ? look.Second ?? "" : "" : look.Value ?? "";
        RepositoryMod? offered = row.Act == Act.OpenOffered ? OfferedOf(Key(row)) : null;
        if (row.Act is Act.Search or Act.AddRepository && _typing?.Entry is { } entry && _shown[_row] == row)
            value = $"{entry.Text}|";
        else if (row.Act == Act.Search)
            value = _browse.Search.Length > 0 ? _browse.Search : Session.Text.Get("menu_search_any");
        string? about = at == _row && _said is { } said ? said
            : row.Act is Act.Details || (row.Act == Act.Switch && RowAbout(row) == Said("mods_about_switch")) ? ManifestShown()?.Description ?? RowAbout(row)
            : RowAbout(row);
        return new ModernRow(look.Name, mark, value, on, Group: look.Group, Held: look.Held, About: about,
            Warns: !newer && look.Tone == Tone.Lit && row.Act is not (Act.Tag or Act.Search))
        {
            Picture = mod?.Picture,
            // A row that chooses which mods are listed is none's own.
            Scene = row.Act is Act.Tag or Act.Search ? null : mod?.Scene, SceneComes = row.Act is not (Act.Tag or Act.Search) && mod?.SceneComes == true,
            Under = offered is not null ? Made(offered.Manifest, changesPlay: false) : row.Act == Act.OpenInstalled ? Made(listed!.Manifest, listed.ChangesPlay) : null,
            AboutTitle = mod is not null && row.Act is Act.Details or Act.Switch ? NameOf(ManifestShown()!) : null,
        };
    }

    /// <summary>
    /// Shows the preview picture reached over its corner's buttons, in the page's place: a pixel of it to a pixel of the
    /// display, or to the most whole number of them that fits; of one larger than the place, its middle. It is never
    /// scaled down.
    /// </summary>
    private protected override void ShowPreview()
    {
        ShowCorner();
        Image image = _preview.Pictures[_preview.At];
        if (_picture is null)
        {
            _picture = new TextureRect
            {
                Name = "Preview", TextureFilter = CanvasItem.TextureFilterEnum.Linear, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepCentered, ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            Modern.Layer.AddChild(_picture);
        }

        _picture.Scale = Vector2.One;

        Rect2 display = ScreenLayer.WholeDisplayAround(_picture);
        // A picture of the game's own size is enlarged with its pixels sharp.
        _picture.TextureFilter = image.GetWidth() <= 512 ? CanvasItem.TextureFilterEnum.Nearest : CanvasItem.TextureFilterEnum.Linear;
        _picture.Texture = ImageTexture.CreateFromImage(image);
        // Its place, and how many of the display's pixels a pixel of the picture takes there: it stands at its own size
        // times that, about the place's middle, and what of it lies outside the place is not drawn.
        Rect2 place = new(display.Position + new Vector2(14, 12), display.Size - new Vector2(28, 40));
        float perUnit = ModernMap.ToPixels(_picture).X.Length();
        int times = Math.Max(1, (int)Math.Min(place.Size.X * perUnit / image.GetWidth(), place.Size.Y * perUnit / image.GetHeight()));
        float each = times / perUnit;
        (_picture.Position, _picture.Scale, _picture.Size) = (place.Position, new Vector2(each, each), place.Size / each);
    }

    /// <summary>Brings the clip of the mod offered that the cursor has rested on, where it can be played, and draws the page again as one has come.</summary>
    private protected override void StepClips()
    {
        ModernScreen modern = Modern;
        OfferedClips clips = _clips;
        if (clips.Take(Session.Definition) && _page is not (Page.Top or Page.Preview) && _work is null && _typing is null)
            ShowModern();
        RepositoryMod? offered = PageOfMod() switch
        {
            Page.Browse when _shown[_row] is { Act: Act.OpenOffered } row => OfferedOf(Key(row)),
            Page.Offered => OfferedShown(),
            _ => null,
        };
        string? key = offered is null ? null : KeyOf(offered);
        _restsOn = key == _restsOn.Key ? (key, _restsOn.Updates + 1) : (key, 0);
        if (offered is not null && _restsOn.Updates >= _restsToBring && modern.Page.PlaysScenes)
            clips.Bring(offered, OnGitHub);
    }
}
