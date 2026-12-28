using System.IO.Compression;
using System.Threading;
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
/// The menu of mods in the modern looks: INSTALLED, BROWSE and REPOSITORIES are
/// tabs of one page, so that there is no page before them; the rest of its pages are the same, on the same rows.
/// </summary>
public partial class ModsMode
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

    /// <summary>What a notice or a button that asks to be seen is lit in.</summary>
    private Color LitColour => _modern is null ? (_pieces ?? throw NotShown()).Lit : ModernTheme.Now.Warning;

    /// <summary>The game's words of <paramref name="name"/>: in sentence case in the modern looks, what fills them as it is given.</summary>
    private string Said(string name, params ReadOnlySpan<(string Placeholder, string Words)> fills)
    {
        if (_modern is null)
            return Session.Text.Get(name, fills);

        // What fills them stands as a mark while the words are cased, so that a mod's name keeps its own letters.
        var marked = new (string, string)[fills.Length];
        for (int at = 0; at < fills.Length; at++)
            marked[at] = (fills[at].Placeholder, $"{(char)(0xE000 + at)}");
        string words = ModernWords.Cased(Session.Text.Get(name, marked)).Replace("github", "GitHub", StringComparison.Ordinal);
        for (int at = 0; at < fills.Length; at++)
            words = words.Replace($"{(char)(0xE000 + at)}", fills[at].Words, StringComparison.Ordinal);
        return words;
    }

    /// <summary>
    /// Goes on to another menu, the page alone going, over the same scene, once the looks of the mods laid now have had their
    /// shaders drawn (#5311).
    /// </summary>
    private void TurnTo(Func<GameMode?> then, bool sceneToo = false, bool toLinked = false)
    {
        _modern?.Leave(sceneToo, toLinked);
        _afterFade = () => then() is { } next ? Engine.Looks.LookShadersMode.Before(Session, () => next) : null;
    }

    /// <summary>Turns the picture of the mod shown by <paramref name="by"/>; not where it has no other.</summary>
    private bool TurnsPicture(int by)
    {
        // From a list L and R turn the tabs: a mod's own page turns its pictures by them.
        if (ModShown() is not { Pictures: > 1 } turned)
            return false;
        Sound(menu => menu.MoveSound);
        _pictureAt = (turned.At + by + turned.Pictures) % turned.Pictures;
        ShowFramed();
        return true;
    }

    /// <summary>Takes what the modern look alone has: the menus along the top, the tabs, a switch pressed in a list, and rows dragged; whether the update is spent.</summary>
    private bool StepModern(ModernScreen modern, GameInput input)
    {
        int tab = Array.IndexOf(Tabbed, _page);
        if (tab >= 0 && (_top ??= new MenuTop(Session, modern, MainMenuItem.Mods, () => Sound(menu => menu.MoveSound), () => Sound(menu => menu.SelectSound))).Step(input, first: _onTabs))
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
            if (input.WasPressed(GameAction.Confirm) || _corner!.Pressed(input, Data.Controls.A))
            {
                OpenTab(Array.IndexOf(Tabbed, Page.Browse));
                return true;
            }
        }
        else if (_onTabs)
        {
            bool down = input.WasAsked(GameAction.MenuDown) || input.WasPressed(GameAction.Confirm) || _corner!.Pressed(input, Data.Controls.A), on = RowAt(input.Pointer) is not null && (input.Pointer.Moved || input.Pointer.Pressed);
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

    /// <summary>Whether the page of the mods installed is shown with none on it.</summary>
    private bool NothingInstalled => _page == Page.Installed && !_shown.Any(row => row.Act == Act.OpenInstalled);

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
        if (_modern is not { } modern)
            return;
        ShowCorner();
        ModernTheme theme = ModernTheme.Now;
        ModLook? mod = ModShown();
        int tab = Array.IndexOf(Tabbed, _page);
        ModernSheet sheet;
        if (_page == Page.Details)
        {
            sheet = new ModernSheet(HeadingOf(Page.Details), [.. DetailLooks().Select(look => new ModernRow(look.Name, Value: look.Value ?? "", Warns: look.ValueColour == LitPiece))], -1)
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
        modern.Page.Show(tab >= 0 ? sheet.Linked(Session, MainMenuItem.Mods) : sheet, fresh);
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

    /// <summary>The colour the rows of the game's own look are lit in, by which they say that something is wrong.</summary>
    private Color LitPiece => (_pieces ?? throw NotShown()).Lit;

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
        bool newer = look.SecondLit || (row.Act == Act.OpenOffered && look.ValueColour == LitPiece && InstalledAs(OfferedOf(Key(row)).Id) is not null);
        string value = mark == ModernMark.Switch ? look.SecondLit ? look.Second ?? "" : "" : look.Value ?? "";
        RepositoryMod? offered = row.Act == Act.OpenOffered ? OfferedOf(Key(row)) : null;
        if (row.Act is Act.Search or Act.AddRepository && _typing?.Entry is { } entry && _shown[_row] == row)
            value = $"{entry.Text}|";
        else if (row.Act == Act.Search)
            value = _search.Length > 0 ? _search : Session.Text.Get("menu_search_any");
        string? about = at == _row && _said is { } said ? said
            : row.Act is Act.Details || (row.Act == Act.Switch && RowAbout(row) == Said("mods_about_switch")) ? ManifestShown()?.Description ?? RowAbout(row)
            : RowAbout(row);
        return new ModernRow(look.Name, mark, value, on, Group: look.Group, Held: look.Held, About: about,
            Warns: !newer && look.ValueColour == LitPiece && row.Act is not (Act.Tag or Act.Search))
        {
            Picture = mod?.Picture,
            // A row that chooses which mods are listed is none's own.
            Scene = row.Act is Act.Tag or Act.Search ? null : mod?.Scene, SceneComes = row.Act is not (Act.Tag or Act.Search) && mod?.SceneComes == true,
            Under = offered is not null ? Made(offered.Manifest, changesPlay: false) : row.Act == Act.OpenInstalled ? Made(listed!.Manifest, listed.ChangesPlay) : null,
            AboutTitle = mod is not null && row.Act is Act.Details or Act.Switch ? NameOf(ManifestShown()!) : null,
        };
    }

    /// <summary>Shows <paramref name="image"/> as large as the display lets it be over its corner's buttons, in the page's place.</summary>
    private void ShowPreviewModern(ModernScreen modern, Image image)
    {
        if (_picture is null)
        {
            _picture = new TextureRect
            {
                Name = "Preview", TextureFilter = CanvasItem.TextureFilterEnum.Linear, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            modern.Layer.AddChild(_picture);
        }

        Rect2 display = ScreenLayer.WholeDisplayAround(_picture);
        // A picture of the game's own size is enlarged with its pixels sharp.
        _picture.TextureFilter = image.GetWidth() <= 512 ? CanvasItem.TextureFilterEnum.Nearest : CanvasItem.TextureFilterEnum.Linear;
        _picture.Texture = ImageTexture.CreateFromImage(image);
        (_picture.Position, _picture.Size) = (display.Position + new Vector2(14, 12), display.Size - new Vector2(28, 40));
    }
}

/// <summary>The letters of words not the game's own.</summary>
internal static class ModWords
{
    /// <summary><paramref name="words"/> in capitals where <paramref name="capitals"/>, else as they are written.</summary>
    public static string Capitals(this string words, bool capitals) => capitals ? words.ToUpperInvariant() : words;

    /// <summary><paramref name="words"/> as they stand within a line.</summary>
    public static string ToLowerFirst(this string words) => words.Length == 0 ? words : char.ToLowerInvariant(words[0]) + words[1..];
}
