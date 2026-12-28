using Engine.Content;
using Engine.Json;
using Godot;

namespace MapEditor;

/// <summary>The screen of the items and enemies the mod makes: them at its left, an item's picture or an enemy's code in its middle, and at its right all else each is told.</summary>
internal sealed partial class ThingsScreen : HBoxContainer
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The window, whose dialogs are opened.</summary>
    private readonly EditorWindow _window;

    /// <summary>The parts made again as what they show changes.</summary>
    private readonly VBoxContainer _things = new(), _middle = new(), _settings = new();

    /// <summary>The code of the enemy open.</summary>
    private readonly CodeEdit _code = new()
    {
        GuttersDrawLineNumbers = true, IndentUseSpaces = false, IndentSize = 4, IndentAutomatic = true, AutoBraceCompletionEnabled = true, DrawTabs = false,
    };

    /// <summary>What is wrong with the thing open.</summary>
    private readonly Label _wrong = Look.Label("", Look.Wrong);

    /// <summary>The file of the code shown; empty while none is.</summary>
    private string _codeOf = "";

    /// <summary>What the parts were made of, so that a field being typed in is not made again under the words.</summary>
    private object? _of;

    /// <summary>The thing open, by its file.</summary>
    private string _open = "";

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public ThingsScreen() => (_editor, _window) = (null!, null!);

    /// <summary>The screen of an editor's window.</summary>
    public ThingsScreen(Editor editor, EditorWindow window)
    {
        (_editor, _window) = (editor, window);
        AddThemeConstantOverride("separation", 0);
        _settings.AddThemeConstantOverride("separation", 12);
        _wrong.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _code.AddThemeFontOverride("font", new SystemFont { FontNames = ["Consolas", "monospace"] });
        _code.SyntaxHighlighter = Highlighter();
        _code.FocusExited += TakeCode;
        var bar = new PanelContainer();
        bar.AddThemeStyleboxOverride("panel", Look.Box(Look.Window, null, 12, 8, 0));
        this.Tall().Holding(Look.SidePanel(236, Look.Scrolled(_things)), new VBoxContainer().Wide().Holding(_middle.Wide().Tall(), bar.Holding(_wrong)), Look.SidePanel(320, Look.Scrolled(_settings)));
    }

    /// <summary>The colours of the words of code.</summary>
    private static CodeHighlighter Highlighter()
    {
        var colours = new CodeHighlighter { NumberColor = new Color("ffd75e"), SymbolColor = Look.Quiet, FunctionColor = Look.Link, MemberVariableColor = Look.Text };
        foreach (string word in new[] { "and", "break", "continue", "do", "else", "elseif", "end", "false", "for", "function", "if", "in", "local", "nil", "not", "or", "repeat", "return", "self", "then", "true", "until", "while" })
            colours.AddKeywordColor(word, new Color("b79cff"));
        colours.AddColorRegion("--", "", new Color("7f8b96"), lineOnly: true);
        colours.AddColorRegion("\"", "\"", new Color("7fd1b0"));
        return colours;
    }

    /// <summary>Opens a thing.</summary>
    public void Open(string path)
    {
        _open = path;
        Refresh();
    }

    /// <summary>Whether the thing open is an item.</summary>
    private bool IsItem => _open.StartsWith(MadeThings.Items + "/", StringComparison.Ordinal);

    /// <summary>Draws the screen again of what is so now.</summary>
    public void Refresh()
    {
        ModProject project = _editor.Project;
        IReadOnlyList<string> items = MadeThings.In(project, project.State, MadeThings.Items), enemies = MadeThings.In(project, project.State, MadeThings.Enemies);
        if (!items.Contains(_open) && !enemies.Contains(_open))
            _open = items.Concat(enemies).FirstOrDefault() ?? "";
        var of = (_open, project.State.Texts, project.State.Tiles, project.Content);
        if (of.Equals(_of))
            return;
        _of = of;
        project.LayMade();
        _things.Clear();
        _things.Holding(Look.Button(Words.Of("new_item"), () => _window.Open(new NewThingDialog(_editor, _window, MadeThings.Items))), Look.Button(Words.Of("new_enemy"), () => _window.Open(new NewThingDialog(_editor, _window, MadeThings.Enemies))));
        foreach ((string name, IReadOnlyList<string> all) in new[] { ("page:Items", items), ("page:Enemies", enemies) })
        {
            if (all.Count > 0)
                _things.AddChild(Look.Label(Words.Of(name), Look.Quiet, 13));
            foreach (string path in all)
            {
                Button line = Look.Choice(Words.Named(path), path == _open, () => Open(path));
                line.Alignment = HorizontalAlignment.Left;
                _things.AddChild(line);
            }
        }

        _settings.Clear();
        if (_code.GetParent() is { } parent)
            parent.RemoveChild(_code);
        _middle.Clear();
        _codeOf = "";
        _wrong.Text = _open.Length == 0 ? "" : WrongNow() ?? "";
        if (_open.Length == 0)
        {
            _settings.AddChild(Look.Label(Words.Of("no_things_yet"), Look.Quiet));
            return;
        }

        Label called = Look.Label(Words.Named(_open), null, 16);
        called.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _settings.Holding(called, Look.Named(Words.Of("made_from"), Look.Label(Words.Named(MadeThings.FromOf(project, _open)))));
        if (IsItem)
            ShowItem();
        else
            ShowEnemy();
        string open = _open;
        _settings.Holding(Look.Main(Words.Of("place_in_room"), () =>
        {
            (_editor.Placing, _editor.Tool, _editor.Region, _editor.Thing) = (new Placing(open), Tool.Select, null, "");
            _window.ShowRoom();
        }), Look.Button(Words.Of(IsItem ? "delete_item" : "delete_enemy"), () =>
        {
            if (MadeThings.RoomWith(project, open) is { } room)
                _window.Tell(Words.Of("thing_in_use", Words.Named(open), Words.Named(room)));
            else
                project.Edit(state => MadeThings.Deleted(project, state, open));
        }));
    }

    /// <summary>What the game would find wrong with the thing open; null for nothing.</summary>
    private string? WrongNow()
    {
        try
        {
            return MadeThings.WrongWith(_editor.Project, _editor.Project.Content, _open);
        }
        catch (ContentException wrong)
        {
            return wrong.Message;
        }
    }

    /// <summary>Changes a value of the thing open.</summary>
    private void Give(string[] names, JsonValue value)
    {
        string open = _open;
        _editor.Project.Edit(state => MadeThings.WithValue(_editor.Project, state, open, names, value));
    }

    /// <summary>Changes what the enemy open behaves by, and those of it in rooms with it.</summary>
    private void Behave(Func<ModState, ModState> change)
    {
        (ModProject project, string open) = (_editor.Project, _open);
        project.Edit(change);
        project.LayMade();
        string[] settings = [.. _editor.Things.Of(open).Select(setting => setting.Name)];
        project.Edit(state => MadeThings.Fitted(project, state, open, settings), joins: true);
    }

    /// <summary>A number of the thing open.</summary>
    private Control Number(string name, double now, Action<double> changed) => Look.Named(name, Look.Entry(new JsonNumber(now).ToString(), words =>
    {
        if (double.TryParse(words, System.Globalization.CultureInfo.InvariantCulture, out double number) && double.IsFinite(number))
            changed(number);
        else
            Again();
    }));

    /// <summary>Makes the screen again, as what was typed was not taken.</summary>
    private void Again()
    {
        _of = null;
        Callable.From(Refresh).CallDeferred();
    }

    /// <summary>Shows an item: its picture large, its message, what it is seen by, and what it lets Samus do.</summary>
    private void ShowItem()
    {
        ModProject project = _editor.Project;
        string open = _open, graphics = _editor.Layout.Graphics;
        var seen = new TextureRect
        {
            Texture = _editor.Things.PictureOf(new JsonObject().Add("definition", new JsonText(open)), graphics)?.Picture, CustomMinimumSize = new Vector2(256, 256), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        }.Pixelled();
        _middle.AddChild(new CenterContainer().Wide().Tall().Holding(seen));

        var message = new TextEdit { Text = MadeThings.WordsOf(project, open, "description"), CustomMinimumSize = new Vector2(0, 96), WrapMode = TextEdit.LineWrappingMode.Boundary };
        message.FocusExited += () =>
        {
            if (message.Text != MadeThings.WordsOf(project, open, "description"))
                project.Edit(state => MadeThings.WithWordsOf(project, state, open, "description", message.Text));
        };
        _settings.Holding(Look.Named(Words.Of("message_title"), Look.Entry(MadeThings.WordsOf(project, open, "title"), words =>
        {
            if (words.Trim().Length > 0)
                project.Edit(state => MadeThings.WithWordsOf(project, state, open, "title", words));
            else
                Again();
        })), Look.Named(Words.Of("message"), message));

        CustomTile[] tiles = [.. project.State.Tiles.Values.OrderBy(tile => tile.Name, StringComparer.CurrentCulture)];
        OptionButton picture = Look.List(tiles.Select(tile => tile.Name).Prepend(Words.Named(MadeThings.FromOf(project, open))), Array.FindIndex(tiles, tile => tile.Path == MadeThings.PictureOf(project, project.State, open)) + 1,
            at => project.Edit(state => MadeThings.WithPicture(project, state, open, at == 0 ? null : tiles[at - 1])));
        _settings.AddChild(Look.Named(Words.Of("picture"), new HBoxContainer().Holding(picture, Look.Button(Words.Of("draw"), () => DrawPicture(open)))));

        JsonObject whole = MadeThings.Whole(project, project.State, open);
        if (whole.Text("expands") is { Length: > 0 } amount)
            _settings.AddChild(Number(Words.Of("raises", Words.Setting(amount)), (whole["expands_by"] as JsonNumber)?.Value ?? 0, number => Give(["expands_by"], new JsonNumber(number))));
        IReadOnlySet<string> has = MadeThings.AbilitiesOf(project, open);
        VBoxContainer abilities = new VBoxContainer().Wide();
        abilities.AddThemeConstantOverride("separation", 2);
        foreach (string ability in MadeThings.Abilities(project))
            abilities.AddChild(Look.Tick(Words.Setting(ability), has.Contains(ability), on => project.Edit(state => MadeThings.WithAbility(project, state, open, ability, on))));
        _settings.AddChild(Look.Named(Words.Of("lets_samus"), abilities));
    }

    /// <summary>Opens the picture of an item to be drawn: the mod's tile it is seen by, or a new one like what it is seen by now.</summary>
    private void DrawPicture(string item)
    {
        ModProject project = _editor.Project;
        string path = MadeThings.PictureOf(project, project.State, item);
        if (path.Length == 0)
        {
            string name = Words.Named(item);
            path = TilesScreen.PathFor(project, name, []);
            var tile = new CustomTile(path, name, [CustomTile.Clear], CustomTile.Solid, 8, InFront: false);
            if (_editor.Things.PictureOf(new JsonObject().Add("definition", new JsonText(item)), _editor.Layout.Graphics) is { } seen && ContentLibrary.PixelsOf(seen.Picture) is var pixels && pixels.GetSize() == new Vector2I(Tile.Size, Tile.Size))
                tile = tile with { Frames = [CustomTile.ColoursOf(pixels)] };
            project.Edit(state => MadeThings.WithPicture(project, state with { Tiles = state.Tiles.Add(path, tile) }, item, tile));
        }

        _window.ShowTiles(makesNew: false, path);
    }

    /// <summary>Shows an enemy: its code, and the numbers it goes by.</summary>
    private void ShowEnemy()
    {
        ModProject project = _editor.Project;
        string open = _open;
        _codeOf = MadeThings.CodeOf(project, open);
        if (_codeOf.Length > 0)
        {
            string text = project.State.TextOf(project, _codeOf) ?? "";
            if (_code.Text != text)
                _code.Text = text;
            _middle.AddChild(_code.Wide().Tall());
        }
        else
        {
            Rect2I seen = _editor.Things.PictureOf(new JsonObject().Add("definition", new JsonText(open)), _editor.Layout.Graphics) is { } picture && ContentLibrary.PixelsOf(picture.Picture).GetUsedRect() is { Size: { X: > 0, Y: > 0 } } used
                ? used : new Rect2I(0, 0, Tile.Size, Tile.Size);
            var starts = new VBoxContainer { CustomMinimumSize = new Vector2(320, 0) };
            _middle.AddChild(new CenterContainer().Wide().Tall().Holding(starts.Holding(Look.Label(Words.Of("behaves_like", Words.Named(MadeThings.FromOf(project, open))), Look.Quiet),
                Look.Button(Words.Of("change_behaviour"), () => Behave(state => MadeThings.WithOwnCode(project, state, open))))));
            if (MadeThings.MayBeAllCode(project, project.State, open))
                starts.AddChild(Look.Button(Words.Of("walks_and_leaps"), () => Behave(state => MadeThings.WithWalkersCode(project, state, open, seen))));
        }

        JsonObject whole = MadeThings.Whole(project, project.State, open);
        double Of(params string[] names) => (whole.At(names) as JsonNumber)?.Value ?? 0;
        _settings.Holding(Number(Words.Of("health"), Of("health"), number => Give(["health"], new JsonNumber(number))), Number(Words.Of("contact_damage"), Of("contact_damage"), number => Give(["contact_damage"], new JsonNumber(number))));

        VBoxContainer drops = Part("drops");
        drops.AddChild(Number(Words.Of("nothing"), Of("drops", "nothing"), chance => Drop(["nothing"], chance)));
        foreach ((string kind, string[] usual) in new[] { ("minor", new[] { "small_energy", "big_energy", "missile" }), ("major", ["super_missile", "power_bomb"]) })
        {
            foreach (string pickup in usual.Select(name => $"pickups/{name}.json").Union((whole.At("drops", kind) as JsonObject)?.Members.Select(each => each.Key) ?? []))
                drops.AddChild(Number(Words.Named(pickup), Of("drops", kind, pickup), chance => Drop([kind, pickup], chance)));
        }

        VBoxContainer hits = Part("damage_taken");
        JsonObject reactions = whole["reactions"] as JsonObject ?? new JsonObject();
        foreach ((string name, JsonValue value) in reactions.Members)
            hits.AddChild(Reaction(name, ((JsonObject)value)["damage"] ?? new JsonText("full"), damage => Give(["reactions", name, "damage"], damage)));
        // A hit no reaction answers does all its damage, until it is told otherwise.
        foreach (string kind in new[] { "beam", "missile", "super_missile", "bomb", "power_bomb", "grapple", "charged_spin", "speed_boost", "shinespark", "screw_attack" })
        {
            if (!reactions.Members.Any(each => each.Key == kind || (each.Value as JsonObject)?["kinds"] is JsonArray { Items: [JsonText { Value: var only }] } && only == kind))
                hits.AddChild(Reaction(kind, new JsonText("full"), damage => Give(["reactions", kind], new JsonObject().Add("kinds", new JsonArray([new JsonText(kind)])).Add("damage", damage))));
        }

        (string[] Names, double Value)[] numbers = [.. whole.Members.Where(each => each.Value is JsonNumber && each.Key is not ("health" or "contact_damage")).Select(each => (new[] { each.Key }, ((JsonNumber)each.Value).Value)),
            .. (whole["numbers"] as JsonObject)?.Members.Where(each => each.Value is JsonNumber).Select(each => (new[] { "numbers", each.Key }, ((JsonNumber)each.Value).Value)) ?? []];
        if (numbers.Length > 0)
        {
            VBoxContainer rest = Part("behaviour");
            foreach ((string[] names, double value) in numbers)
                rest.AddChild(Number(Words.Setting(names[^1]), value, number => Give(names, new JsonNumber(number))));
        }

        if (_codeOf.Length > 0)
            _settings.AddChild(Look.Button(Words.Of("remove_code"), () => Behave(state => MadeThings.WithoutCode(project, state, open))));

        void Drop(string[] names, double chance)
        {
            if (chance >= 0 && chance == Math.Floor(chance))
                project.Edit(state => MadeThings.WithDrop(project, state, open, names, (int)chance));
            else
                Again();
        }

        VBoxContainer Part(string name)
        {
            VBoxContainer part = new VBoxContainer().Wide();
            _settings.Holding(new HSeparator(), Look.Label(Words.Of(name), null, 15), part);
            return part;
        }
    }

    /// <summary>How much of a hit's damage is taken: none, half, all or twice it, or as many times it as the game has it here.</summary>
    private static Control Reaction(string name, JsonValue now, Action<JsonValue> changed)
    {
        List<JsonValue> shares = [.. new[] { "none", "half", "full", "double" }.Select(word => new JsonText(word))];
        if (!shares.Any(share => share.Same(now)))
            shares.Add(now);
        return Look.Named(Words.Setting(name), Look.List(shares.Select(share => share is JsonText word ? Words.Of("damage:" + word.Value) : $"× {share}"), shares.FindIndex(share => share.Same(now)), at => changed(shares[at])));
    }

    /// <summary>Takes the code as it is typed now.</summary>
    private void TakeCode()
    {
        if (_codeOf.Length == 0 || _editor.Project.State.TextOf(_editor.Project, _codeOf) is not { } was || was == _code.Text)
            return;
        (string file, string text) = (_codeOf, _code.Text);
        _editor.Project.Edit(state => state.WithText(file, text));
    }
}
