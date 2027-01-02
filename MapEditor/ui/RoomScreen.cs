using Engine.Shared;
using Game.Rooms;
using Godot;

namespace MapEditor;

/// <summary>The screen a room is made on: the rooms and layers at its left, the room with the tools over it and the palette under it, and at its right what is chosen.</summary>
internal sealed partial class RoomScreen : HBoxContainer
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The window, whose dialogs are opened.</summary>
    private readonly EditorWindow _window;

    /// <summary>The room.</summary>
    private readonly RoomCanvas _canvas;

    /// <summary>The lists that are made again as what they show changes.</summary>
    private readonly VBoxContainer _rooms = new(), _layers = new();

    /// <summary>The tools.</summary>
    private readonly HFlowContainer _tools = new();

    /// <summary>Where the mouse is.</summary>
    private readonly Label _where = Look.Label("", Look.Quiet);

    /// <summary>The palette, and what is chosen.</summary>
    private readonly VBoxContainer _palette = new();

    /// <summary>What is chosen.</summary>
    private readonly Inspector _inspector;

    /// <summary>The words the rooms are looked for by.</summary>
    private string _wanted = "";

    /// <summary>The areas whose rooms are listed.</summary>
    private readonly HashSet<string> _opened = [];

    /// <summary>The page of the palette: the tiles, or a folder of definitions, or the doors, or the objects.</summary>
    private Page _page = Page.Tiles;

    /// <summary>What the parts made now were made of, so that each is made again only where that is otherwise.</summary>
    private string _roomsOf = "", _paletteOf = "", _toolsOf = "";

    /// <summary>The pictures of definitions the open room's graphics have none of, in the first set that has one (<see cref="PictureElsewhere"/>).</summary>
    private readonly Dictionary<string, Texture2D?> _elsewhere = new(StringComparer.Ordinal);

    /// <summary>How many times other files had been laid as those were found (<see cref="Engine.Content.ContentLibrary.Layings"/>).</summary>
    private int _elsewhereOf = -1;

    /// <summary>The room that was open as the rooms were last listed.</summary>
    private string _listed = "";

    /// <summary>A page of the palette.</summary>
    private enum Page
    {
        /// <summary>Tiles.</summary>
        Tiles,

        /// <summary>The patterns saved.</summary>
        Patterns,

        /// <summary>Enemies.</summary>
        Enemies,

        /// <summary>Items.</summary>
        Items,

        /// <summary>Doors, by their caps.</summary>
        Doors,

        /// <summary>Everything else a room may hold.</summary>
        Objects,
    }

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public RoomScreen() => (_editor, _window, _canvas, _inspector) = (null!, null!, null!, null!);

    /// <summary>The screen of an editor's window.</summary>
    public RoomScreen(Editor editor, EditorWindow window)
    {
        (_editor, _window) = (editor, window);
        _canvas = new RoomCanvas(editor);
        _inspector = new Inspector(editor, window);
        AddThemeConstantOverride("separation", 0);
        var search = new LineEdit { PlaceholderText = Words.Of("find_room"), ClearButtonEnabled = true };
        search.TextChanged += words =>
        {
            _wanted = words;
            Refresh();
        };
        _canvas.Moved += () => _where.Text = _canvas.Where;
        var bar = new PanelContainer();
        bar.AddThemeStyleboxOverride("panel", Look.Box(Look.Window, null, 12, 8, 0));
        var middle = new VBoxContainer();
        middle.AddThemeConstantOverride("separation", 0);
        // The palette is made taller by the line over it, which stands so far from the bottom.
        const int least = 96, usual = 208;
        VSplitContainer parts = new VSplitContainer { SplitOffsets = [-usual] }.Tall();
        this.Tall().Holding(
            Look.SidePanel(236, new VBoxContainer().Holding(search, Look.Scrolled(_rooms), new HSeparator(), Look.Label(Words.Of("layers"), Look.Quiet, 13), _layers)),
            middle.Wide().Holding(bar.Holding(new HBoxContainer().Holding(_tools.Wide(), _where)),
                parts.Holding(_canvas, new PanelContainer { CustomMinimumSize = new Vector2(0, least) }.Holding(_palette))),
            Look.SidePanel(292, Look.Scrolled(_inspector)));
        foreach (Layer layer in Enum.GetValues<Layer>())
        {
            _layers.AddChild(Look.Tick(Words.Of("layer:" + layer), _editor.Layers.Contains(layer), on =>
            {
                _ = on ? _editor.Layers.Add(layer) : _editor.Layers.Remove(layer);
                _editor.Show();
            }));
        }
    }

    /// <summary>Draws the screen again of what is so now.</summary>
    public void Refresh()
    {
        _editor.Project.LayMade();
        _canvas.Refresh();
        ShowRooms();
        ShowTools();
        ShowPalette();
        _inspector.Refresh();
    }

    /// <summary>Lists the rooms by their areas; those wanted alone while words are looked for.</summary>
    private void ShowRooms()
    {
        ModProject project = _editor.Project;
        string area = _editor.RoomFile.Text("area");
        string of = $"{_wanted}|{_editor.Room}|{string.Join(',', _opened)}|{string.Join(',', project.Rooms.Where(room => project.IsNew(room) || project.IsChanged(room)))}|{project.Rooms.Count}";
        if (_roomsOf == of)
            return;
        // A room opened from elsewhere has its area opened with it.
        bool isOther = _listed != _editor.Room;
        _listed = _editor.Room;
        if (isOther && _opened.Add(area))
            _opened.RemoveWhere(other => other != area);
        _roomsOf = $"{_wanted}|{_editor.Room}|{string.Join(',', _opened)}|{string.Join(',', project.Rooms.Where(room => project.IsNew(room) || project.IsChanged(room)))}|{project.Rooms.Count}";
        _rooms.Clear();
        _rooms.AddThemeConstantOverride("separation", 1);
        Button? chosen = null;
        _rooms.AddChild(Look.Button(Words.Of("new_room"), () => _window.Open(new NewRoomDialog(_editor, _window))));
        foreach (IGrouping<string, string> rooms in project.Rooms.GroupBy(room => project.Room(room).Text("area")).OrderBy(each => each.Key, StringComparer.Ordinal))
        {
            string[] found = [.. rooms.Where(room => _wanted.Length == 0 || Words.Named(room).Contains(_wanted, StringComparison.OrdinalIgnoreCase))];
            if (found.Length == 0)
                continue;
            bool isOpen = _wanted.Length > 0 || _opened.Contains(rooms.Key);
            Button heading = Look.Choice((isOpen ? "▾  " : "▸  ") + Words.Named(rooms.Key), false, () =>
            {
                if (!_opened.Remove(rooms.Key))
                    _opened.Add(rooms.Key);
                Refresh();
            });
            heading.Alignment = HorizontalAlignment.Left;
            _rooms.AddChild(heading);
            foreach (string room in isOpen ? found : [])
            {
                Button line = Look.Choice("", room == _editor.Room, () => _editor.Open(room));
                if (room == _editor.Room)
                    chosen = line;
                line.CustomMinimumSize = new Vector2(0, 30);
                Label mark = Look.Label(project.IsNew(room) ? Words.Of("new") : project.IsChanged(room) ? Words.Of("changed") : "", Look.Accent, 12);
                Label name = Look.Label(Words.Named(room)).Wide();
                name.ClipText = true;
                name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
                HBoxContainer said = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore }.Holding(name, mark);
                said.SetAnchorsPreset(LayoutPreset.FullRect);
                (said.OffsetLeft, said.OffsetRight) = (20, -8);
                line.AddChild(said);
                _rooms.AddChild(line);
            }
        }

        // The room opened is brought into view once the list has its new length.
        if (isOther && chosen is not null)
        {
            Callable.From(() =>
            {
                // The list may have been made again since, with another line for the room.
                if (IsInstanceValid(chosen) && chosen.GetParent() == _rooms)
                    ((ScrollContainer)_rooms.GetParent()).EnsureControlVisible(chosen);
            }).CallDeferred();
        }
    }

    /// <summary>Shows the tools, the one in hand marked.</summary>
    private void ShowTools()
    {
        if (_toolsOf == $"{_editor.Tool}|{_editor.Animates}|{_editor.Editing}")
            return;
        _toolsOf = $"{_editor.Tool}|{_editor.Animates}|{_editor.Editing}";
        _tools.Clear();
        foreach (Editing layer in Enum.GetValues<Editing>())
        {
            _tools.AddChild(Look.Choice(Words.Of("editing:" + layer), layer == _editor.Editing, () =>
            {
                (_editor.Editing, _editor.Region, _editor.Thing, _editor.Placing, _editor.Clip) = (layer, null, "", null, null);
                if (layer == Editing.Effects)
                    _page = Page.Objects;
                _editor.Show();
            }, strong: true, Words.Of("editing_tip:" + layer)));
        }

        _tools.AddChild(new VSeparator { CustomMinimumSize = new Vector2(12, 0) });
        foreach (Tool tool in Enum.GetValues<Tool>())
            _tools.AddChild(Look.Choice(Words.Of("tool:" + tool), tool == _editor.Tool, () => Take(tool), strong: true, EditorWindow.KeyOf(tool).ToString()));
        _tools.AddChild(new VSeparator { CustomMinimumSize = new Vector2(12, 0) });
        foreach (Spin spin in Enum.GetValues<Spin>())
            _tools.AddChild(Look.Button(Words.Of("spin:" + spin), () => _window.Spin(spin), EditorWindow.KeyOf(spin).ToString()));
        _tools.AddChild(new VSeparator { CustomMinimumSize = new Vector2(12, 0) });
        _tools.AddChild(Look.Choice(Words.Of("animate"), _editor.Animates, () =>
        {
            _editor.Animates = !_editor.Animates;
            _editor.Show();
        }));
    }

    /// <summary>Takes a tool in hand.</summary>
    public void Take(Tool tool)
    {
        (_editor.Tool, _editor.Placing) = (tool, null);
        if (tool != Tool.Select)
            _editor.Region = null;
        _editor.Show();
    }

    /// <summary>Shows the page of the palette chosen.</summary>
    private void ShowPalette()
    {
        string of = $"{_page}|{_editor.Set}|{_editor.Placing}|{_editor.Layout.Graphics}|{_editor.Brush.GetHashCode()}|{_editor.Project.State.Tiles.GetHashCode()}|{_editor.Project.Content.Layings}|{_editor.Patterns.All.Length}";
        if (_paletteOf == of)
            return;
        // Where the list was scrolled to is where it stays as a tile of it is chosen.
        int scrolled = _palette.GetChildCount() > 1 && _palette.FindChildren("*", nameof(ScrollContainer), true, false).FirstOrDefault() is ScrollContainer before ? before.ScrollVertical : 0;
        bool samePage = _paletteOf.StartsWith($"{_page}|{_editor.Set}|", StringComparison.Ordinal);
        _paletteOf = of;
        _palette.Clear();
        HBoxContainer top = new();
        foreach (Page page in Enum.GetValues<Page>())
        {
            top.AddChild(Look.Choice(Words.Of("page:" + page), page == _page, () =>
            {
                (_page, _editor.Placing) = (page, null);
                _editor.Show();
            }));
        }

        _palette.AddChild(top);
        ScrollContainer list = _page switch { Page.Tiles => ShowTiles(top), Page.Patterns => ShowPatterns(top), _ => ShowThings() };
        if (samePage)
            Callable.From(() => list.ScrollVertical = scrolled).CallDeferred();
    }

    /// <summary>Shows the tiles of the set chosen, and the brush beside them.</summary>
    private ScrollContainer ShowTiles(HBoxContainer top)
    {
        const string blocks = ":blocks", mine = ":mine";
        string[] sets = [_editor.Layout.Graphics, blocks, mine, .. _editor.Sets.Graphics.Where(set => set != _editor.Layout.Graphics)];
        if (!sets.Contains(_editor.Set))
            _editor.Set = sets[0];
        OptionButton chosen = Look.List(sets.Select(set => set switch { blocks => Words.Of("set_blocks"), mine => Words.Of("set_mine"), _ => Words.Named(set) }), Array.IndexOf(sets, _editor.Set), at =>
        {
            _editor.Set = sets[at];
            _editor.Show();
        });
        chosen.CustomMinimumSize = new Vector2(200, 0);
        chosen.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
        top.Holding(new Control().Wide(), Look.Button(Words.Of("new_tile"), () => _window.ShowTiles(makesNew: true)), chosen);

        IEnumerable<(string Name, Stamp Stamp)> tiles = _editor.Set switch
        {
            blocks => _editor.Sets.Blocks().Select(each => (Words.Named(each.Block), each.Stamp)),
            mine => _editor.Project.State.Tiles.Values.OrderBy(tile => tile.Name, StringComparer.CurrentCulture).Select(tile => (tile.Name, Stamp.Of(tile.Painted))),
            _ => _editor.Sets.PicturesOf(_editor.Set).Select(tile => (Words.Named(TileSets.BehaviourOf(tile)), Stamp.Of(tile))),
        };
        var list = new HFlowContainer();
        foreach ((string name, Stamp stamp) in tiles)
        {
            bool isBrush = stamp.Tiles.Values.Select(tile => tile.Picture).SequenceEqual(_editor.Brush.Tiles.Values.Select(tile => tile.Picture));
            Image picture = _editor.Pictures.Of(stamp, _editor.Set.StartsWith(':') ? _editor.Layout.Graphics : _editor.Set);
            list.AddChild(Swatch(name, picture, isBrush, () =>
            {
                (_editor.Brush, _editor.Clip) = (stamp, null);
                (_editor.Placing, _editor.Region, _editor.Thing) = (null, null, "");
                if (_editor.Tool is not (Tool.Rectangle or Tool.Fill))
                    _editor.Tool = Tool.Pencil;
                _editor.Show();
            }));
        }

        if (list.GetChildCount() == 0)
            list.AddChild(Look.Label(Words.Of("no_tiles_yet"), Look.Quiet));
        ScrollContainer scrolled = Look.Scrolled(list);
        ScrollContainer brush = Look.Scrolled(BrushShown());
        (brush.CustomMinimumSize, brush.SizeFlagsHorizontal) = (new Vector2(292, 0), SizeFlags.ShrinkEnd);
        _palette.AddChild(new HBoxContainer().Tall().Holding(scrolled, brush));
        return scrolled;
    }

    /// <summary>Shows the patterns saved.</summary>
    private ScrollContainer ShowPatterns(HBoxContainer top)
    {
        var list = new HFlowContainer();
        foreach (Pattern pattern in _editor.Patterns.All)
        {
            bool isBrush = ReferenceEquals(pattern.Stamp, _editor.Brush);
            Image picture = _editor.Pictures.Of(pattern.Stamp, _editor.Layout.Graphics, pattern.Drawn);
            Button swatch = Swatch(pattern.Name, picture, isBrush, () =>
            {
                (_editor.Brush, _editor.Placing, _editor.Region, _editor.Thing, _editor.Clip) = (pattern.Stamp, null, null, "", null);
                if (_editor.Tool is not (Tool.Rectangle or Tool.Fill))
                    _editor.Tool = Tool.Pencil;
                _editor.Project.Edit(state => Patterns.WithDrawn(state, pattern));
                _editor.Show();
            });
            swatch.CustomMinimumSize = new Vector2(96, 96);
            list.AddChild(swatch);
            if (isBrush)
            {
                top.Holding(new Control().Wide(), Look.Label(pattern.Name), Look.Button(Words.Of("delete_pattern"), () => _window.Ask(Words.Of("delete_pattern_sure", pattern.Name), Words.Of("delete_pattern"), () =>
                {
                    _editor.Patterns.Delete(pattern);
                    _editor.Show();
                })));
            }
        }

        if (list.GetChildCount() == 0)
            list.AddChild(Look.Label(Words.Of("no_patterns_yet"), Look.Quiet));
        ScrollContainer scrolled = Look.Scrolled(list);
        _palette.AddChild(scrolled);
        return scrolled;
    }

    /// <summary>A tile of the palette: its picture twice as large, or as near to it as fits.</summary>
    private static Button Swatch(string name, Image picture, bool chosen, Action pressed)
    {
        Button swatch = Look.Button("", pressed, name);
        var texture = new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(picture), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = MouseFilterEnum.Ignore,
        }.Pixelled();
        texture.SetAnchorsPreset(LayoutPreset.FullRect);
        (texture.OffsetLeft, texture.OffsetTop, texture.OffsetRight, texture.OffsetBottom) = (4, 4, -4, -4);
        foreach (string state in new[] { "normal", "hover", "pressed" })
            swatch.AddThemeStyleboxOverride(state, Look.Box(new Color("131a24"), chosen ? Look.Accent : state == "hover" ? Look.Line : Colors.Transparent));
        swatch.CustomMinimumSize = new Vector2(40, 40);
        swatch.AddChild(texture);
        return swatch;
    }

    /// <summary>The brush, and how it behaves.</summary>
    private Control BrushShown()
    {
        Stamp brush = _editor.Brush;
        var picture = new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(_editor.Pictures.Of(brush, _editor.Layout.Graphics)), CustomMinimumSize = new Vector2(80, 80),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, SizeFlagsVertical = SizeFlags.ShrinkBegin,
        }.Pixelled();
        string name = brush.Single is { } one ? _editor.Project.State.Tiles.Values.FirstOrDefault(own => own.Pictures.Contains(one.Picture))?.Name ?? Words.Of("brush")
            : Words.Of("tiles_by", brush.Columns, brush.Rows);
        var said = new VBoxContainer().Wide().Holding(Look.Label(name));
        if (brush.Single is { } tile)
        {
            said.AddChild(Look.Named(Words.Of("behaves_as"), BehaviourList(_editor, TileSets.BehaviourOf(tile), behaviour =>
            {
                _editor.Brush = Stamp.Of(_editor.Sets.Behaving(tile, behaviour, _editor.Layout.Graphics));
                _editor.Show();
            })));
            if (tile.Picture.Length > 0)
                said.AddChild(_window.EditTileButton(tile));
        }

        return new HBoxContainer { CustomMinimumSize = new Vector2(280, 0) }.Holding(picture, said);
    }

    /// <summary>The list of the ways a tile may behave.</summary>
    /// <param name="editor">What the window shares.</param>
    /// <param name="now">How it behaves now; one not in the list, as tiles that behave in several ways do, is shown over it.</param>
    /// <param name="changed">Told how it is to behave.</param>
    public static OptionButton BehaviourList(Editor editor, string now, Action<string> changed)
    {
        List<string> behaviours = [.. editor.Sets.Behaviours];
        if (!behaviours.Contains(now))
            behaviours.Insert(0, now);
        return Look.List(behaviours.Select(Words.Named), behaviours.IndexOf(now), at => changed(behaviours[at]));
    }

    /// <summary>Shows what the page chosen has to put in the room.</summary>
    private ScrollContainer ShowThings()
    {
        var list = new HFlowContainer();
        if (_page == Page.Doors)
        {
            foreach (DoorCap.Colours? cap in new DoorCap.Colours?[] { DoorCap.Colours.Blue, DoorCap.Colours.Red, DoorCap.Colours.Green, DoorCap.Colours.Yellow, DoorCap.Colours.Grey, null })
            {
                var placing = new Placing("", IsDoor: true, cap);
                list.AddChild(Line(cap is { } colour ? Words.Of("cap:" + colour) : Words.Of("no_cap"), null, RoomCanvas.ColourOf(cap), placing));
            }
        }
        else
        {
            // What this room's graphics have a picture of comes first: the rest are of other areas, each shown as the first of the
            // sets of graphics that has one shows it.
            string graphics = _editor.Layout.Graphics;
            foreach ((string what, Texture2D? picture, bool own) in WhatOf(_page).Select(what => (what, PictureIn(what, graphics)))
                .Select(each => (each.what, each.Item2 ?? PictureElsewhere(each.what), each.Item2 is not null || !each.what.EndsWith(".json", StringComparison.Ordinal)))
                .OrderBy(each => !each.Item3))
            {
                list.AddChild(Line(Words.Named(what), picture, Look.Quiet, new Placing(what)));
            }
        }

        ScrollContainer scrolled = Look.Scrolled(list);
        _palette.AddChild(scrolled);
        return scrolled;

        Button Line(string name, Texture2D? picture, Color colour, Placing placing)
        {
            bool chosen = _editor.Placing == placing;
            Button line = Look.Button("", () =>
            {
                _editor.Placing = chosen ? null : placing;
                (_editor.Region, _editor.Thing) = (null, "");
                _editor.Show();
            }, name);
            foreach (string state in new[] { "normal", "hover", "pressed" })
                line.AddThemeStyleboxOverride(state, Look.Box(state == "hover" ? Look.Chosen : Look.Field, chosen ? Look.Accent : Look.Chosen));
            line.CustomMinimumSize = new Vector2(196, 40);
            Control shown = picture is null
                ? new ColorRect { Color = colour, CustomMinimumSize = new Vector2(8, 20), SizeFlagsVertical = SizeFlags.ShrinkCenter }
                : new TextureRect { Texture = picture, CustomMinimumSize = new Vector2(32, 32), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered }.Pixelled();
            Label words = Look.Label(name).Wide();
            words.ClipText = true;
            words.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            foreach (Control each in new[] { shown, words })
                each.MouseFilter = MouseFilterEnum.Ignore;
            HBoxContainer said = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore }.Holding(shown, words);
            said.SetAnchorsPreset(LayoutPreset.FullRect);
            (said.OffsetLeft, said.OffsetRight) = (6, -6);
            line.AddChild(said);
            return line;
        }
    }

    /// <summary>The picture a thing of the palette is seen by in a set of graphics; null where the set has none of it.</summary>
    private Texture2D? PictureIn(string what, string graphics) => _editor.Things.PictureOf(_editor.Project.Usual.New(what, _editor.Room, graphics), graphics)?.Picture;

    /// <summary>The picture a definition is seen by in the first of the sets of graphics that has one of it; null where none has, worked out once for each.</summary>
    private Texture2D? PictureElsewhere(string what)
    {
        if (_elsewhereOf != _editor.Project.Content.Layings)
        {
            _elsewhere.Clear();
            _elsewhereOf = _editor.Project.Content.Layings;
        }

        if (!what.EndsWith(".json", StringComparison.Ordinal))
            return null;
        if (!_elsewhere.TryGetValue(what, out Texture2D? picture))
            _elsewhere[what] = picture = _editor.Sets.Graphics.Select(set => PictureIn(what, set)).FirstOrDefault(found => found is not null);
        return picture;
    }

    /// <summary>What a page has: every definition of its folder, and for the objects also the kinds of thing any room may have.</summary>
    private IEnumerable<string> WhatOf(Page page)
    {
        Engine.Content.ContentLibrary content = _editor.Project.Content;
        string folder = page switch { Page.Enemies => "enemies", Page.Items => "items", _ => "objects" };
        IEnumerable<string> defined = content.DataNamesIn(folder).Select(name => $"{folder}/{name}.json").Where(IsDefined);
        // A door's own parts are put in with it, from the page of doors.
        return page != Page.Objects ? defined
            : new[] { "camera_zone", "trigger", "room_liquid", "room_heat", "backdrop", "hidden_area", "colour_effect", "real_fog", "particle_rain", "falling_spores", "heat_shimmer" }
                .Concat(defined.Where(what => !what.StartsWith("objects/door", StringComparison.Ordinal)));

        // What has values and names no scene is a part of something else, not a thing to place.
        bool IsDefined(string path) => content.Read(path, static text => (Engine.Json.JsonObject)Engine.Json.JsonValue.Parse(text)).Text("scene").Length > 0;
    }
}
