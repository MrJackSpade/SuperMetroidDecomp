using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The corner's buttons (<see cref="CornerButtons"/>) in a modern look: each its
/// letter in a ring, or an arrow either way, then its words; the words alone where the game is played by touch, in a pill
/// a finger finds. It says where each lies, for the corner to take taps by.
/// </summary>
internal sealed partial class ModernCorner : Control
{
    private const float Ring = 9.5f, Shoulder = 13;

    private readonly ModernTheme _theme;
    private readonly bool _touch;
    private readonly List<(Rect2 Area, string[] Marks, string Words, Color? Colour)> _buttons = [];
    private readonly (string Words, Color Colour, Vector2 At)? _notice;

    public ModernCorner(GameSession session, ModernTheme theme, Rect2 display, TitleMark mark, IReadOnlyList<CornerButtons.Button> buttons,
        CornerButtons.Notice? notice, List<(string Control, Rect2 Area)> areas, List<(string Control, Rect2 Area)> marks)
    {
        (Name, MouseFilter, _theme, _touch) = ("Buttons", MouseFilterEnum.Ignore, theme, mark == TitleMark.None);
        Size = display.End;
        float edge = display.End.X - 14, y = display.End.Y - 13, apart = _touch ? 6 : 12;
        // They draw together a little before they reach past where a narrow page's words begin.
        if (!_touch && buttons.Count > 1)
            apart = Math.Clamp((edge - display.Position.X - 18 - buttons.Sum(button => WidthOf(session, button))) / (buttons.Count - 1), 8, apart);
        // Where they are wider than the display, the first ones go in a second line over the rest, near half in each.
        float all = buttons.Sum(button => WidthOf(session, button) + apart) - apart, first = edge;
        bool split = all > edge - display.Position.X - 6;
        foreach (CornerButtons.Button button in buttons)
        {
            if (split && first - edge >= all / 2)
                (edge, y, split) = (first, y - (_touch ? 22 : 14), false);
            string words = ModernWords.Cased(session.Text, button.Said ?? session.Text.Get(button.Words));
            string[] glyphs = GlyphsOf(session, button);
            float width = WidthOf(session, button), height = _touch ? 18 : 12;
            var area = new Rect2(edge - width, y - height / 2, width, height);
            _buttons.Add((area, glyphs, words, button.Colour));
            areas.Add((button.Control, area));
            float pen = area.Position.X;
            foreach ((string control, string glyph) in new[] { button.Control, button.Paired }.OfType<string>().Zip(glyphs))
            {
                marks.Add((control, new Rect2(pen, area.Position.Y, RingWidth(glyph), height)));
                pen += RingWidth(glyph) + 1.5f;
            }

            edge = area.Position.X - apart;
        }

        // The notice is cut short where it does not fit beside the buttons.
        if (notice is { } said)
        {
            float left = display.Position.X + (display.Size.X >= 360 ? 42 : 18);
            _notice = (ModernFit.Fit(theme.Regular, ModernWords.Cased(session.Text, said.Words), ModernPage.SmallSize, edge - left), said.Colour, new Vector2(left, y));
        }
    }

    private string[] GlyphsOf(GameSession session, CornerButtons.Button button) =>
        _touch ? [] : [.. new[] { button.Control, button.Paired }.OfType<string>().Select(each => Letter(session, each))];

    /// <summary>How wide <paramref name="button"/> is, its letters and its words.</summary>
    private float WidthOf(GameSession session, CornerButtons.Button button)
    {
        string[] glyphs = GlyphsOf(session, button);
        return glyphs.Sum(RingWidth) + Math.Max(0, glyphs.Length - 1) * 1.5f + (glyphs.Length > 0 ? 4 : 14)
            + ModernFit.Wide(_theme.Regular, ModernWords.Cased(session.Text, button.Said ?? session.Text.Get(button.Words)), ModernPage.SmallSize);
    }

    /// <summary>
    /// What a button is marked with: an arrow; what the controller held prints on it, a letter or one of the four shapes
    /// (<see cref="CornerButtons.PrintedOn"/>); or the cartridge's name for it.
    /// </summary>
    public static string Letter(GameSession session, string control) =>
        control == GameAction.Left.Name ? "‹" : control == GameAction.Right.Name ? "›" : control == GameAction.Pause.Name ? "START" : CornerButtons.PrintedOn(session, control) switch
        {
            null => Schemes.CartridgeControls.ControlOf(session.Options, control).ToUpperInvariant(),
            "cross" => "×",
            "circle" => "○",
            "square" => "□",
            "triangle" => "△",
            string letter => letter[^1..].ToUpperInvariant(),
        };

    /// <summary>Draws a button's letter or shape, its middle on <paramref name="centre"/>: the shapes in lines, as the typeface has none.</summary>
    private static void DrawMark(CanvasItem on, ModernTheme theme, string glyph, Vector2 centre, int size, Color colour)
    {
        float reach = size * 0.36f, line = size * 0.16f;
        Vector2 At(float x, float y) => centre + new Vector2(x, y) * reach;
        switch (glyph)
        {
            case "×":
                on.DrawLine(At(-1, -1), At(1, 1), colour, line, antialiased: true);
                on.DrawLine(At(-1, 1), At(1, -1), colour, line, antialiased: true);
                break;
            case "○":
                on.DrawArc(centre, reach * 1.15f, 0, MathF.Tau, 32, colour, line, antialiased: true);
                break;
            case "□":
                on.DrawPolyline([At(0, -1), At(1, -1), At(1, 1), At(-1, 1), At(-1, -1), At(0, -1)], colour, line, antialiased: true);
                break;
            case "△":
                on.DrawPolyline([At(0, 0.75f), At(1.15f, 0.75f), At(0, -1.2f), At(-1.15f, 0.75f), At(0, 0.75f)], colour, line, antialiased: true);
                break;
            default:
                on.DrawString(theme.Strong, new Vector2(centre.X - ModernFit.Wide(theme.Strong, glyph, size) / 2, centre.Y + size * theme.Capitals / 2), glyph, HorizontalAlignment.Left, -1, size, colour);
                break;
        }
    }

    /// <summary>What a controller's triggers are marked with.</summary>
    public const string LeftTrigger = "LT", RightTrigger = "RT";

    private float RingWidth(string glyph) => RingWidth(_theme, glyph);

    public static float RingWidth(ModernTheme theme, string glyph) => glyph is "L" or "R" ? Shoulder : glyph.Length <= 1 ? Ring : ModernFit.Wide(theme.Strong, glyph, 6) + 7;

    /// <summary>
    /// Lays the title's prompt, centred on (0, 0): Press and the button that begins, in its ring; Tap to start where the
    /// game is played by touch.
    /// </summary>
    public static Control Prompt(GameSession session, ModernTheme theme, TitleMark mark)
    {
        ModernCornerData look = session.Content.Data<ModernMenuData>(ModernPage.DataFile).Corner;
        int size = look.PromptSize, letterSize = look.PromptLetterSize, shadeReach = look.ShadeReach;
        float ring = look.PromptRing, gap = look.PromptGap;
        Color shade = new Color(look.Shade) with { A = look.ShadeShown };
        string? glyph = mark == TitleMark.None ? null : Letter(session, Data.Controls.A);
        string words = glyph is null ? ModernWords.Cased(session.Text, session.Text.Get("title_menu_tap")) : session.Text.Get("menus_press");
        float said = ModernFit.Wide(theme.Regular, words, size), letter = glyph is null ? 0 : ModernFit.Wide(theme.Strong, glyph, letterSize);
        float ringed = glyph is { Length: > 1 } ? letter + 9 : ring, left = -(said + (glyph is null ? 0 : gap + ringed)) / 2;
        var prompt = new Control { Name = "Words", MouseFilter = MouseFilterEnum.Ignore };
        prompt.Draw += () =>
        {
            var at = new Vector2(left, size * theme.Capitals / 2);
            Shaded(prompt, theme.Regular, at, words, size, theme.Ink, shade, shadeReach);
            if (glyph is null)
                return;
            var round = new Rect2(left + said + gap, -ring / 2, ringed, ring);
            for (float past = shadeReach; past > 0; past -= 0.5f)
                ModernPage.Round(prompt, round.Grow(past), shade, ring / 2 + past);
            ModernPage.Round(prompt, round, theme.Ink, ring / 2);
            DrawMark(prompt, theme, glyph, round.GetCenter(), letterSize, theme.Key);
        };
        return prompt;
    }

    /// <summary>The copyright under the prompt, its middle on (0, 0).</summary>
    public static Control Copyright(GameSession session, ModernTheme theme)
    {
        ModernCornerData look = session.Content.Data<ModernMenuData>(ModernPage.DataFile).Corner;
        int size = look.CopyrightSize, shadeReach = look.ShadeReach;
        Color shade = new Color(look.Shade) with { A = look.ShadeShown };
        string words = session.Text.Get("menus_copyright");
        var said = new Control { Name = "Copyright", MouseFilter = MouseFilterEnum.Ignore };
        said.Draw += () => Shaded(said, theme.Regular, new Vector2(-ModernFit.Wide(theme.Regular, words, size) / 2, size * theme.Capitals / 2), words, size, theme.Muted, shade, shadeReach);
        return said;
    }

    /// <summary>Words in a soft shade, to read over the lab: one layer of it laid over itself half a unit at a time, darkest at the letters and with no edge.</summary>
    /// <param name="shade">One layer of the shade, as the data has it.</param>
    /// <param name="reach">How many units past the words the shade reaches.</param>
    private static void Shaded(CanvasItem on, Font font, Vector2 at, string words, int size, Color colour, Color shade, int reach)
    {
        // An outline's size is both its sides'.
        for (int across = 2 * reach; across > 0; across--)
            on.DrawStringOutline(font, at, words, HorizontalAlignment.Left, -1, size, across, shade);
        on.DrawString(font, at, words, HorizontalAlignment.Left, -1, size, colour);
    }

    /// <summary>Draws a button's letter in its ring, from <paramref name="x"/> on, and says how wide it is.</summary>
    public static float DrawRing(CanvasItem on, ModernTheme theme, string glyph, float x, float y, bool quiet = false)
    {
        float wide = RingWidth(theme, glyph);
        Color ground = quiet ? theme.Track : theme.Ink, letter = quiet ? theme.Ink : theme.Key;
        // A quiet one lets through what it stands on, which is dark for it even on the planet.
        if (quiet)
            Plate(new Color(theme.Key, 0.7f));
        Plate(ground);
        if (glyph is "‹" or "›")
            ModernPage.Arrow(on, new Vector2(x + wide / 2, y), glyph == "›", letter);
        else
            DrawMark(on, theme, glyph, new Vector2(x + wide / 2, y), 6, letter);
        return wide;

        // L and R, and the triggers, as a controller's shoulders are: wide, squared, each rounded off at its outer end.
        void Plate(Color colour)
        {
            if (glyph is "L" or "R" or LeftTrigger or RightTrigger)
                ModernPage.Round(on, new Rect2(x, y - Ring / 2, wide, Ring), colour, 2, topLeft: glyph[0] == 'L' ? 5.5f : null, topRight: glyph[0] == 'R' ? 5.5f : null);
            else
                ModernPage.Round(on, new Rect2(x, y - Ring / 2, wide, Ring), colour, Ring / 2);
        }
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach ((Rect2 area, string[] glyphs, string words, Color? colour) in _buttons)
        {
            float x = area.Position.X, y = area.GetCenter().Y;
            if (_touch)
            {
                ModernPage.Round(this, area, _theme.Track, area.Size.Y / 2);
                x += 7;
            }

            foreach (string glyph in glyphs)
            {
                x += DrawRing(this, _theme, glyph, x, y, quiet: true) + 1.5f;
            }

            Say(_theme.Regular, words, ModernPage.SmallSize, colour ?? _theme.Ink, x + (glyphs.Length > 0 ? 2.5f : 0), y);
        }

        if (_notice is { } notice)
            Say(_theme.Regular, notice.Words, ModernPage.SmallSize, notice.Colour, notice.At.X, notice.At.Y);
    }

    private void Say(Font font, string words, int size, Color colour, float x, float y) =>
        DrawString(font, new Vector2(x, y + size * _theme.Capitals / 2), words, HorizontalAlignment.Left, -1, size, colour);
}
