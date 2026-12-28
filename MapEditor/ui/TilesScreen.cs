using System.Collections.Immutable;
using Engine.Shared;
using Engine.Values;
using Godot;

namespace MapEditor;

/// <summary>What the left button does to a tile's pixels.</summary>
internal enum PixelTool
{
    /// <summary>Paints the colour chosen.</summary>
    Pencil,

    /// <summary>Paints every pixel alike that touches the one pressed.</summary>
    Fill,

    /// <summary>Clears pixels.</summary>
    Eraser,

    /// <summary>Takes the colour pressed.</summary>
    PickColour,
}

/// <summary>The screen the mod's own tiles are drawn on.</summary>
internal sealed partial class TilesScreen : HBoxContainer
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The window, whose dialogs are opened.</summary>
    private readonly EditorWindow _window;

    /// <summary>The parts made again as what they show changes.</summary>
    private readonly VBoxContainer _tiles = new(), _settings = new();

    /// <summary>The tools, and the colours.</summary>
    private readonly HFlowContainer _tools = new(), _colours = new();

    /// <summary>The pixels.</summary>
    private readonly PixelCanvas _canvas;

    /// <summary>The tile open, by its path, and which of its pictures.</summary>
    private string _open = "";

    /// <summary>Which of the tile's pictures is drawn on.</summary>
    private int _frame;

    /// <summary>The colours added by hand.</summary>
    private readonly List<Color> _added = [];

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public TilesScreen() => (_editor, _window, _canvas) = (null!, null!, null!);

    /// <summary>The screen of an editor's window.</summary>
    public TilesScreen(Editor editor, EditorWindow window)
    {
        (_editor, _window) = (editor, window);
        _canvas = new PixelCanvas(this);
        AddThemeConstantOverride("separation", 0);
        _settings.AddThemeConstantOverride("separation", 14);
        var bar = new PanelContainer();
        bar.AddThemeStyleboxOverride("panel", Look.Box(Look.Window, null, 12, 8, 0));
        var middle = new VBoxContainer();
        middle.AddThemeConstantOverride("separation", 0);
        this.Tall().Holding(Look.SidePanel(236, Look.Scrolled(_tiles)),
            middle.Wide().Holding(bar.Holding(_tools), _canvas, new PanelContainer().Holding(_colours)), Look.SidePanel(300, Look.Scrolled(_settings)));
    }

    /// <summary>The tool in hand.</summary>
    public PixelTool Tool { get; private set; }

    /// <summary>The colour painted with.</summary>
    public Color Colour { get; private set; } = new("b97a55");

    /// <summary>The tile open; null where the mod has none.</summary>
    public CustomTile? Tile => _editor.Project.State.Tiles.GetValueOrDefault(_open) ?? _editor.Project.State.Tiles.Values.OrderBy(tile => tile.Name, StringComparer.CurrentCulture).FirstOrDefault();

    /// <summary>The pixels drawn on.</summary>
    public ImmutableArray<Color> Pixels => Tile!.Frames[Math.Min(_frame, Tile.Frames.Length - 1)];

    /// <summary>Changes the pixels drawn on.</summary>
    /// <param name="pixels">The picture's colours, row by row.</param>
    /// <param name="joins">Whether it goes on with the stroke before it.</param>
    public void Put(ImmutableArray<Color> pixels, bool joins)
    {
        int frame = Math.Min(_frame, Tile!.Frames.Length - 1);
        Change(tile => tile with { Frames = tile.Frames.SetItem(frame, pixels) }, joins);
    }

    /// <summary>Takes a colour to paint with.</summary>
    public void Take(Color colour)
    {
        (Colour, Tool) = (colour, Tool == PixelTool.Fill ? PixelTool.Fill : PixelTool.Pencil);
        Refresh();
    }

    /// <summary>Turns the picture drawn on.</summary>
    public void Spin(Spin spin)
    {
        if (Tile is null)
            return;
        const int size = MapEditor.Tile.Size;
        ImmutableArray<Color> now = Pixels;
        Put([.. Enumerable.Range(0, now.Length).Select(at => (X: at % size, Y: at / size)).Select(to => spin switch
        {
            MapEditor.Spin.Across => now[to.Y * size + size - 1 - to.X],
            MapEditor.Spin.Down => now[(size - 1 - to.Y) * size + to.X],
            // What is at a place after a quarter clockwise was as far down as it is across, and as far across as it is up.
            _ => now[(size - 1 - to.X) * size + to.Y],
        })], joins: false);
    }

    /// <summary>Changes the tile open, wherever it is painted being shown so: a tile painted behaves as it was told there.</summary>
    private void Change(Func<CustomTile, CustomTile> change, bool joins = false)
    {
        CustomTile now = Tile!, made = change(now);
        _editor.Project.Edit(state =>
        {
            state = state with { Tiles = state.Tiles.SetItem(now.Path, made) };
            // An item seen by the tile names the same of it as a layout does.
            if (made.Frames.Length != now.Frames.Length || made.Updates != now.Updates)
                state = MadeThings.ShownBy(_editor.Project, state, now.Path).Aggregate(state, (all, item) => MadeThings.WithPicture(_editor.Project, all, item, made));
            // A layout names a tile's pictures, how long each shows and whether it glows: those that show this one name what it has now.
            if (made.Painted == now.Painted || (made.Frames.Length == now.Frames.Length && made.Updates == now.Updates && made.Lights == now.Lights))
                return state;
            foreach (string layout in _editor.Project.Rooms.Where(room => _editor.Project.IsNew(room) || _editor.Project.IsChanged(room)).SelectMany(room => ModProject.LayoutsOf(_editor.Project.Room(room))).Distinct())
            {
                RoomLayout tiles = state.Layouts.GetValueOrDefault(layout) ?? _editor.Project.Layout(layout);
                (Vector2I At, Tile Tile)[] shown = [.. Stamp.Places(new Rect2I(0, 0, tiles.Columns, tiles.Rows)).Where(at => tiles[at.X, at.Y].Picture == now.Path)
                    .Select(at => (at, tiles[at.X, at.Y].With(data => (data.Picture, data.Pictures, data.Updates, data.Lights) = (made.Painted.Data.Picture, made.Painted.Data.Pictures, made.Painted.Data.Updates, made.Painted.Data.Lights))))];
                if (shown.Length > 0)
                    state = state with { Layouts = state.Layouts.SetItem(layout, tiles.With(shown)) };
            }

            return state;
        }, joins);
    }

    /// <summary>A path for a new tile of the mod, which none has.</summary>
    public static string PathFor(ModProject project, string name, IEnumerable<string> besides) =>
        JsonEdit.Free($"tiles/{(project.Manifest.Id.Length > 0 ? project.Manifest.Id : "mod")}/{(Words.FileNameOf(name) is { Length: > 0 } file ? file : "tile")}",
            path => project.State.Tiles.ContainsKey(path + ".png") || besides.Contains(path + ".png")) + ".png";

    /// <summary>Makes a new tile, clear, and opens it.</summary>
    public void Make()
    {
        string name = Words.Of("new_tile_name");
        string path = PathFor(_editor.Project, name, []);
        (_open, _frame) = (path, 0);
        _editor.Project.Edit(state => state with { Tiles = state.Tiles.Add(path, new CustomTile(path, name, [CustomTile.Clear], CustomTile.Solid, 8, InFront: false)) });
    }

    /// <summary>Opens a tile.</summary>
    public void Open(string path)
    {
        (_open, _frame) = (path, 0);
        Refresh();
    }

    /// <summary>Draws the screen again of what is so now.</summary>
    public void Refresh()
    {
        CustomTile? open = Tile;
        _open = open?.Path ?? "";
        _tiles.Clear();
        _tiles.Holding(Look.Button(Words.Of("new_tile"), Make), Look.Button(Words.Of("import_png"), () => _window.ChooseFile(Words.Of("import_png"), "*.png", saves: false, "", file => _window.Open(new ImportPngDialog(_editor, _window, file)))));
        foreach (CustomTile tile in _editor.Project.State.Tiles.Values.OrderBy(tile => tile.Name, StringComparer.CurrentCulture))
        {
            Button line = Look.Choice(tile.Name, tile.Path == _open, () => Open(tile.Path));
            line.Icon = ImageTexture.CreateFromImage(Large(tile.ImageOf(0), 2));
            line.Alignment = HorizontalAlignment.Left;
            _tiles.AddChild(line);
        }

        _tools.Clear();
        foreach (PixelTool tool in Enum.GetValues<PixelTool>())
        {
            _tools.AddChild(Look.Choice(Words.Of("pixels:" + tool), tool == Tool, () =>
            {
                Tool = tool;
                Refresh();
            }, strong: true));
        }

        _tools.AddChild(new VSeparator { CustomMinimumSize = new Vector2(12, 0) });
        foreach (Spin spin in Enum.GetValues<Spin>())
            _tools.AddChild(Look.Button(Words.Of("spin:" + spin), () => Spin(spin), EditorWindow.KeyOf(spin).ToString()));
        ShowColours();
        ShowSettings();
        _canvas.QueueRedraw();
    }

    /// <summary>An image with each pixel made a square of several.</summary>
    private static Image Large(Image image, int by)
    {
        image.Resize(image.GetWidth() * by, image.GetHeight() * by, Image.Interpolation.Nearest);
        return image;
    }

    /// <summary>Shows the colours there are to paint with: those of the tile, those added, and those the open room's graphics use most.</summary>
    private void ShowColours()
    {
        _colours.Clear();
        string graphics = _editor.Layout.Graphics;
        IEnumerable<Color> own = Tile?.Frames.SelectMany(frame => frame).Where(colour => colour.A > 0) ?? [];
        IEnumerable<Color> set = _editor.Sets.PicturesOf(graphics).Take(40).SelectMany(tile => _editor.Project.Content.DrawnWith(graphics).Palette(tile.Picture).Take(8));
        foreach (Color colour in own.Concat(_added).Append(Colour).Concat(set).Distinct().Take(48))
        {
            Button swatch = Look.Button("", () => Take(colour), "#" + colour.ToHtml(false));
            foreach (string state in new[] { "normal", "hover", "pressed" })
            {
                StyleBoxFlat box = Look.Box(colour, colour == Colour ? Colors.White : Look.Panel);
                box.SetBorderWidthAll(colour == Colour ? 3 : 1);
                swatch.AddThemeStyleboxOverride(state, box);
            }

            swatch.CustomMinimumSize = new Vector2(32, 32);
            _colours.AddChild(swatch);
        }

        var picker = new ColorPickerButton { Color = Colour, EditAlpha = false, CustomMinimumSize = new Vector2(48, 32) };
        picker.PopupClosed += () =>
        {
            _added.Add(picker.Color);
            Take(picker.Color);
        };
        _colours.AddChild(new HBoxContainer().Holding(Look.Label(Words.Of("add_colour"), Look.Quiet, 13), picker));
    }

    /// <summary>Shows what the tile open is told.</summary>
    private void ShowSettings()
    {
        _settings.Clear();
        if (Tile is not { } tile)
        {
            _settings.AddChild(Look.Label(Words.Of("no_tiles_yet"), Look.Quiet));
            return;
        }

        string behaviour = TileSets.BehaviourOf(tile.Behaves);
        _settings.Holding(
            Look.Named(Words.Of("name"), Look.Entry(tile.Name, words => Change(each => each with { Name = words }))),
            Look.Named(Words.Of("behaves_as"), RoomScreen.BehaviourList(_editor, behaviour, to => Change(each => each with { Behaves = Behaving(each, to) }))));
        if (tile.Behaves.Data.Kind == TileKind.Slope)
        {
            int[][] shapes = [[.. Enumerable.Range(1, 16)], [.. Enumerable.Range(0, 16).Select(at => 9 + at / 2)], [.. Enumerable.Range(0, 16).Select(at => 1 + at / 2)], [.. Enumerable.Repeat(8, 16)]];
            string[] names = ["slope_45", "slope_high", "slope_low", "slope_half"];
            // Each shape rises to the right as it is written, and to the left spun across; and hangs from the ceiling spun down.
            Tile[] slopes = [.. shapes.SelectMany(shape => new[] { false, true }.SelectMany(left => new[] { false, true }.Select(hangs => Shaped(tile.Behaves, shape, left, hangs))))];
            string[] called = [.. names.SelectMany(name => new[] { "rises_right", "rises_left" }.SelectMany(way => new[] { "slope_floor", "slope_ceiling" }.Select(on => Words.Of(name) + ", " + Words.Of(on) + (name == "slope_half" ? "" : ", " + Words.Of(way)))))];
            _settings.AddChild(Look.Named(Words.Of("shape"), Look.List(called, Array.FindIndex(slopes, slope => slope.Data.From == tile.Behaves.Data.From && slope.Data.Solid!.SequenceEqual(tile.Behaves.Data.Solid!)),
                at => Change(each => each with { Behaves = slopes[at] }))));
        }

        var many = new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(tile.ImageOf(Math.Min(_frame, tile.Frames.Length - 1))), StretchMode = TextureRect.StretchModeEnum.Tile, CustomMinimumSize = new Vector2(64, 64), Scale = new Vector2(3, 3),
        }.Pixelled();
        _settings.AddChild(Look.Named(Words.Of("repeated"), new Control { CustomMinimumSize = new Vector2(192, 192) }.Holding(many)));

        var frames = new HFlowContainer().Wide();
        for (int frame = 0; frame < tile.Frames.Length; frame++)
        {
            int at = frame;
            Button shown = Look.Button("", () =>
            {
                _frame = at;
                Refresh();
            }, Words.Of("frame", at + 1));
            shown.Icon = ImageTexture.CreateFromImage(Large(tile.ImageOf(at), 2));
            shown.AddThemeStyleboxOverride("normal", Look.Box(Look.Field, at == Math.Min(_frame, tile.Frames.Length - 1) ? Look.Accent : Look.Chosen, 5, 5));
            frames.AddChild(shown);
        }

        frames.AddChild(Look.Button("+", () =>
        {
            ImmutableArray<Color> last = Pixels;
            _frame = tile.Frames.Length;
            Change(each => each with { Frames = each.Frames.Add(last) });
        }, Words.Of("add_frame")));
        if (tile.Frames.Length > 1)
        {
            frames.AddChild(Look.Button("−", () =>
            {
                int gone = Math.Min(_frame, tile.Frames.Length - 1);
                _frame = Math.Max(0, gone - 1);
                Change(each => each with { Frames = each.Frames.RemoveAt(gone) });
            }, Words.Of("remove_frame")));
        }

        _settings.AddChild(Look.Named(Words.Of("frames"), frames));
        if (tile.Frames.Length > 1)
        {
            var updates = new SpinBox { MinValue = 1, MaxValue = 600, Value = tile.Updates };
            updates.ValueChanged += to => Change(each => each with { Updates = (int)to });
            _settings.AddChild(Look.Named(Words.Of("updates_a_frame"), updates));
        }

        _settings.Holding(
            Look.Tick(Words.Of("in_front"), tile.InFront, on => Change(each => each with { InFront = on })),
            Look.Tick(Words.Of("lights_room"), tile.Lights, on => Change(each => each with { Behaves = each.Behaves.With(data => data.Lights = on ? true : null) })),
            Look.Main(Words.Of("paint_with"), () =>
            {
                (_editor.Brush, _editor.Tool, _editor.Set) = (Stamp.Of(tile.Painted), MapEditor.Tool.Pencil, ":mine");
                _window.ShowRoom();
            }),
            Look.Button(Words.Of("delete_tile"), () => Delete(tile)));
    }

    /// <summary>Deletes a tile no room shows; one a room does is told of instead.</summary>
    private void Delete(CustomTile tile)
    {
        string? shown = _editor.Project.Rooms.Where(room => _editor.Project.IsNew(room) || _editor.Project.IsChanged(room)).FirstOrDefault(room => ModProject.LayoutsOf(_editor.Project.Room(room))
            .Select(_editor.Project.Layout).Any(layout => Stamp.Places(new Rect2I(0, 0, layout.Columns, layout.Rows)).Any(at => tile.Pictures.Contains(layout[at.X, at.Y].Picture))));
        shown ??= MadeThings.ShownBy(_editor.Project, _editor.Project.State, tile.Path).FirstOrDefault();
        if (shown is not null)
            _window.Tell(Words.Of("tile_in_use", Words.Named(shown)));
        else
            _editor.Project.Edit(state => state with { Tiles = state.Tiles.Remove(tile.Path) });
    }

    /// <summary>How a tile of the mod's own behaves once told: as a slope it is first a plain one.</summary>
    private Tile Behaving(CustomTile tile, string behaviour) => _editor.Sets.Behaving(tile.Behaves, behaviour, _editor.Layout.Graphics);

    /// <summary>A slope of a shape.</summary>
    /// <param name="of">The tile it is of, which is as it was beside.</param>
    /// <param name="solid">How many pixels are solid in each column, as it lies on a floor and rises to the right.</param>
    /// <param name="left">Whether it rises to the left.</param>
    /// <param name="hangs">Whether it hangs from the ceiling.</param>
    private Tile Shaped(Tile of, int[] solid, bool left, bool hangs) => _editor.Sets.AsTheGameHas(of.With(data =>
        (data.Kind, data.Solid, data.From) = (TileKind.Slope, [.. left ? solid.Reverse() : solid], hangs ? SlopeAnchor.Top : (SlopeAnchor?)null)));
}

/// <summary>A tile's pixels, each a large square, painted with the mouse.</summary>
internal sealed partial class PixelCanvas : Control
{
    /// <summary>The screen it is on, which has the tile, the tool and the colour.</summary>
    private readonly TilesScreen _screen;

    /// <summary>The pixel the mouse was last on with the button down; null while it is up.</summary>
    private Vector2I? _last;

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public PixelCanvas() => _screen = null!;

    /// <summary>The pixels of a screen's tile.</summary>
    public PixelCanvas(TilesScreen screen)
    {
        _screen = screen;
        CustomMinimumSize = new Vector2(320, 320);
        this.Wide().Tall();
    }

    /// <summary>How large a pixel is shown, and where the first is.</summary>
    private (float Pixel, Vector2 Corner) View()
    {
        float pixel = MathF.Floor((Math.Min(Size.X, Size.Y) - 40) / Tile.Size);
        return (pixel, ((Size - Vector2.One * pixel * Tile.Size) / 2).Round());
    }

    /// <inheritdoc/>
    public override void _GuiInput(InputEvent @event)
    {
        if (_screen.Tile is null)
            return;
        switch (@event)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press:
                Touch(press.Position, joins: false);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left }:
                _last = null;
                break;
            case InputEventMouseMotion motion when _last is not null && _screen.Tool is PixelTool.Pencil or PixelTool.Eraser && motion.ButtonMask.HasFlag(MouseButtonMask.Left):
                Touch(motion.Position, joins: true);
                break;
        }
    }

    /// <summary>Does what the tool does at a place, and between it and the last where a stroke goes on.</summary>
    private void Touch(Vector2 place, bool joins)
    {
        (float pixel, Vector2 corner) = View();
        Vector2I at = (Vector2I)((place - corner) / pixel).Floor();
        if (!new Rect2I(0, 0, Tile.Size, Tile.Size).HasPoint(at) || at == _last)
            return;
        ImmutableArray<Color> pixels = _screen.Pixels;
        Color now = pixels[at.Y * Tile.Size + at.X];
        switch (_screen.Tool)
        {
            case PixelTool.PickColour:
                if (now.A > 0)
                    _screen.Take(now);
                return;
            case PixelTool.Fill:
                _screen.Put(Filled(pixels, at, _screen.Colour), joins: false);
                return;
        }

        Color to = _screen.Tool == PixelTool.Eraser ? Colors.Transparent : _screen.Colour;
        ImmutableArray<Color>.Builder made = pixels.ToBuilder();
        Vector2I from = joins ? _last!.Value : at;
        int steps = Math.Max(1, Math.Max(Math.Abs(at.X - from.X), Math.Abs(at.Y - from.Y)));
        for (int step = 0; step <= steps; step++)
        {
            Vector2I on = from + (Vector2I)((Vector2)(at - from) * step / steps).Round();
            made[on.Y * Tile.Size + on.X] = to;
        }

        _last = at;
        _screen.Put(made.ToImmutable(), joins);
    }

    /// <summary>A picture with every pixel alike that touches one made another colour.</summary>
    private static ImmutableArray<Color> Filled(ImmutableArray<Color> pixels, Vector2I from, Color to)
    {
        Color was = pixels[from.Y * Tile.Size + from.X];
        if (was == to)
            return pixels;
        ImmutableArray<Color>.Builder made = pixels.ToBuilder();
        var next = new Stack<Vector2I>([from]);
        while (next.TryPop(out Vector2I at))
        {
            if (!new Rect2I(0, 0, Tile.Size, Tile.Size).HasPoint(at) || made[at.Y * Tile.Size + at.X] != was)
                continue;
            made[at.Y * Tile.Size + at.X] = to;
            foreach (Side side in Enum.GetValues<Side>())
                next.Push(at + Doors.Beyond(side));
        }

        return made.ToImmutable();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), Look.Stage);
        if (_screen.Tile is not { } tile)
            return;
        (float pixel, Vector2 corner) = View();
        DrawRect(new Rect2(corner, Vector2.One * pixel * Tile.Size), new Color("131a24"));
        ImmutableArray<Color> pixels = _screen.Pixels;
        for (int at = 0; at < pixels.Length; at++)
        {
            if (pixels[at].A > 0)
                DrawRect(new Rect2(corner + new Vector2(at % Tile.Size, at / Tile.Size) * pixel, pixel, pixel), pixels[at]);
        }

        for (int line = 0; line <= Tile.Size; line++)
        {
            DrawLine(corner + new Vector2(line * pixel, 0), corner + new Vector2(line * pixel, pixel * Tile.Size), new Color(1, 1, 1, 0.12f));
            DrawLine(corner + new Vector2(0, line * pixel), corner + new Vector2(pixel * Tile.Size, line * pixel), new Color(1, 1, 1, 0.12f));
        }

        if (tile.Behaves.Data is not { Kind: TileKind.Slope, Solid: { } solid } slope)
            return;
        var surface = new Vector2[Tile.Size * 2];
        for (int column = 0; column < Tile.Size; column++)
        {
            float height = slope.From == SlopeAnchor.Top ? solid[column] : Tile.Size - solid[column];
            (surface[column * 2], surface[column * 2 + 1]) = (corner + new Vector2(column, height) * pixel, corner + new Vector2(column + 1, height) * pixel);
        }

        DrawPolyline(surface, Colors.White, 3);
    }
}
