using Godot;

namespace MapEditor;

/// <summary>How the editor looks: its colours and its theme, and the plain controls its screens are put together from.</summary>
internal static class Look
{
    /// <summary>The colours of the window, of a panel, of a field, of a line, and of what is chosen.</summary>
    public static readonly Color Window = new("16191d"), Panel = new("1f2328"), Field = new("16191d"), Line = new("3b434c"), Chosen = new("343b43"), Stage = new("0e1013");

    /// <summary>The colours of words, of quieter words, of what is to be done next, of the words on it, and of what is wrong.</summary>
    public static readonly Color Text = new("e6e9ec"), Quiet = new("a9b2bb"), Accent = new("ffb02e"), OnAccent = new("16191d"), Wrong = new("f79ab0"), Link = new("7cc4ff");

    /// <summary>The theme of the whole window.</summary>
    public static Theme Theme { get; } = Made();

    /// <summary>A box of a colour, with a line about it where one is given.</summary>
    public static StyleBoxFlat Box(Color fill, Color? line = null, int side = 10, int above = 6, int round = 4)
    {
        var box = new StyleBoxFlat { BgColor = fill, ContentMarginLeft = side, ContentMarginRight = side, ContentMarginTop = above, ContentMarginBottom = above };
        box.SetCornerRadiusAll(round);
        if (line is { } about)
        {
            box.BorderColor = about;
            box.SetBorderWidthAll(1);
        }

        return box;
    }

    /// <summary>The theme.</summary>
    private static Theme Made()
    {
        var theme = new Theme { DefaultFontSize = 14 };
        StyleBoxFlat focus = Box(Colors.Transparent, Accent);
        foreach (string type in new[] { "Button", "OptionButton", "MenuButton" })
        {
            theme.SetStylebox("normal", type, Box(Panel, Line));
            theme.SetStylebox("hover", type, Box(Chosen, Line));
            theme.SetStylebox("pressed", type, Box(Chosen, Accent));
            theme.SetStylebox("hover_pressed", type, Box(Chosen, Accent));
            theme.SetStylebox("disabled", type, Box(Panel, Chosen));
            theme.SetStylebox("focus", type, focus);
            foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color", "font_hover_pressed_color" })
                theme.SetColor(state, type, Text);
            theme.SetColor("font_disabled_color", type, new Color(Quiet, 0.5f));
        }

        foreach (string type in new[] { "LineEdit", "TextEdit" })
        {
            theme.SetStylebox("normal", type, Box(Field, Line, 8));
            theme.SetStylebox("focus", type, Box(Colors.Transparent, Accent, 8));
            theme.SetStylebox("read_only", type, Box(Panel, Line, 8));
            theme.SetColor("font_color", type, Text);
            theme.SetColor("font_placeholder_color", type, Quiet);
            theme.SetColor("caret_color", type, Accent);
        }

        theme.SetStylebox("panel", "PanelContainer", Box(Panel, null, 12, 12, 0));
        theme.SetStylebox("panel", "PopupMenu", Box(Panel, Line, 6, 6));
        theme.SetStylebox("hover", "PopupMenu", Box(Chosen));
        theme.SetStylebox("panel", "TooltipPanel", Box(Window, Line));
        theme.SetColor("font_color", "Label", Text);
        theme.SetColor("font_color", "CheckBox", Text);
        // A box to tick is no button: it is its words beside a square, marked where it is ticked.
        foreach (string state in new[] { "normal", "hover", "pressed", "hover_pressed", "disabled" })
            theme.SetStylebox(state, "CheckBox", Box(Colors.Transparent, null, 0, 3));
        theme.SetStylebox("focus", "CheckBox", focus);
        foreach (string state in new[] { "font_hover_color", "font_pressed_color", "font_focus_color", "font_hover_pressed_color" })
            theme.SetColor(state, "CheckBox", Text);
        theme.SetIcon("unchecked", "CheckBox", Square(ticked: false));
        theme.SetIcon("checked", "CheckBox", Square(ticked: true));
        theme.SetConstant("h_separation", "CheckBox", 8);
        theme.SetConstant("separation", "HBoxContainer", 6);
        theme.SetConstant("separation", "VBoxContainer", 6);
        foreach (string way in new[] { "h_separation", "v_separation" })
        {
            theme.SetConstant(way, "HFlowContainer", 4);
            theme.SetConstant(way, "GridContainer", 8);
        }

        return theme;
    }

    /// <summary>The square of a box to tick.</summary>
    private static ImageTexture Square(bool ticked)
    {
        const int size = 16;
        Image image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        image.FillRect(new Rect2I(0, 0, size, size), ticked ? Accent : Quiet);
        image.FillRect(new Rect2I(1, 1, size - 2, size - 2), ticked ? Accent : Field);
        for (int step = 0; ticked && step < 9; step++)
        {
            // Down to the right for a third of the way, and up again.
            var at = new Vector2I(3 + step, step < 3 ? 8 + step : 12 - step);
            image.FillRect(new Rect2I(at, new Vector2I(2, 2)), OnAccent);
        }

        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>Puts controls in a container, in order, and gives it back.</summary>
    public static T Holding<T>(this T container, params Control[] held)
        where T : Control
    {
        foreach (Control each in held)
            container.AddChild(each);
        return container;
    }

    /// <summary>The control as wide as it may be.</summary>
    public static T Wide<T>(this T control)
        where T : Control
    {
        control.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return control;
    }

    /// <summary>The control as tall as it may be.</summary>
    public static T Tall<T>(this T control)
        where T : Control
    {
        control.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        return control;
    }

    /// <summary>Takes everything out of a container.</summary>
    public static void Clear(this Node container)
    {
        foreach (Node child in container.GetChildren())
        {
            container.RemoveChild(child);
            child.QueueFree();
        }
    }

    /// <summary>Words.</summary>
    public static Label Label(string words, Color? colour = null, int? size = null)
    {
        var label = new Label { Text = words, VerticalAlignment = VerticalAlignment.Center };
        if (colour is { } given)
            label.AddThemeColorOverride("font_color", given);
        if (size is { } large)
            label.AddThemeFontSizeOverride("font_size", large);
        return label;
    }

    /// <summary>A button.</summary>
    /// <param name="words">What it says.</param>
    /// <param name="pressed">What pressing it does.</param>
    /// <param name="tip">What is told of it under the mouse; the key that does the same.</param>
    public static Button Button(string words, Action pressed, string tip = "")
    {
        var button = new Button { Text = words, TooltipText = tip, FocusMode = Control.FocusModeEnum.All };
        button.Pressed += pressed;
        return button;
    }

    /// <summary>A button for what there is to do next.</summary>
    public static Button Main(string words, Action pressed, string tip = "")
    {
        Button button = Button(words, pressed, tip);
        foreach (string state in new[] { "normal", "hover", "pressed" })
            button.AddThemeStyleboxOverride(state, Box(state == "normal" ? Accent : Accent.Lightened(0.15f), Accent, 14));
        foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color" })
            button.AddThemeColorOverride(state, OnAccent);
        return button;
    }

    /// <summary>A button that stays down while it is what is chosen.</summary>
    /// <param name="words">What it says.</param>
    /// <param name="chosen">Whether it is chosen now.</param>
    /// <param name="pressed">Chooses it.</param>
    /// <param name="strong">Whether it is shown in the colour of what is to be done, as a tool in hand is.</param>
    /// <param name="tip">What is told of it under the mouse.</param>
    public static Button Choice(string words, bool chosen, Action pressed, bool strong = false, string tip = "")
    {
        Button button = Button(words, pressed, tip);
        button.AddThemeStyleboxOverride("normal", Box(chosen ? strong ? Accent : Chosen : Colors.Transparent));
        button.AddThemeStyleboxOverride("hover", Box(chosen ? strong ? Accent : Chosen : new Color(Chosen, 0.6f)));
        if (chosen && strong)
        {
            foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color" })
                button.AddThemeColorOverride(state, OnAccent);
        }

        return button;
    }

    /// <summary>A box to tick.</summary>
    public static CheckBox Tick(string words, bool ticked, Action<bool> changed)
    {
        var box = new CheckBox { Text = words, ButtonPressed = ticked };
        box.Toggled += on => changed(on);
        return box;
    }

    /// <summary>A field of words, taken as it is left or Enter is pressed.</summary>
    public static LineEdit Entry(string words, Action<string> changed, string placeholder = "")
    {
        var entry = new LineEdit { Text = words, PlaceholderText = placeholder, CaretBlink = true };
        string taken = words;
        void Take()
        {
            if (entry.Text == taken)
                return;
            taken = entry.Text;
            changed(taken);
        }

        entry.TextSubmitted += _ => Take();
        entry.FocusExited += Take;
        return entry.Wide();
    }

    /// <summary>A list one of whose lines is chosen.</summary>
    /// <param name="lines">What each line says, in order.</param>
    /// <param name="chosen">Which is chosen now; -1 for none.</param>
    /// <param name="changed">Told which is chosen, by its place.</param>
    public static OptionButton List(IEnumerable<string> lines, int chosen, Action<int> changed)
    {
        var list = new OptionButton { FitToLongestItem = false, ClipText = true, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
        foreach (string line in lines)
            list.AddItem(line);
        list.Selected = chosen;
        list.ItemSelected += at => changed((int)at);
        return list.Wide();
    }

    /// <summary>A control with what it is called over it.</summary>
    public static Control Named(string name, Control control)
    {
        var box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 3);
        return box.Holding(Label(name, Quiet, 13), control).Wide();
    }

    /// <summary>What it holds, scrolled up and down where it is taller than its space.</summary>
    public static ScrollContainer Scrolled(Control held) =>
        new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled }.Holding(held.Wide()).Wide().Tall();

    /// <summary>A panel at a side of the window.</summary>
    public static PanelContainer SidePanel(int width, Control held) => new PanelContainer { CustomMinimumSize = new Vector2(width, 0) }.Holding(held);

    /// <summary>What draws a picture's pixels whole, however large it is shown.</summary>
    public static T Pixelled<T>(this T item)
        where T : CanvasItem
    {
        item.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        return item;
    }
}
