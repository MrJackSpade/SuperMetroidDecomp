using Engine.Ui;
using Godot;
using Rebirth.Values;

namespace Game;

/// <summary>
/// A name on the HUD as it is drawn (<see cref="HudNames"/>): its lines, and a rule each side of it. Each letter has a dark edge a
/// pixel about it and a shadow down and to the right, so that it reads over a bright room.
/// </summary>
internal sealed partial class HudName : Node2D
{
    /// <summary>One line of it: its words as they are now, where they begin, and whether they are the line under the name.</summary>
    internal readonly record struct Line(string Text, Vector2I At, bool Under);

    /// <summary>Where each dark copy behind a line lies from it: a pixel about it all round, and a shadow two more down and right.</summary>
    private static readonly Vector2[] Backing =
    [
        new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1),
        new(2, 1), new(1, 2), new(2, 2), new(3, 2), new(2, 3), new(3, 3),
    ];

    private readonly LetterFont _letters, _small;

    /// <summary>How the text nodes of the dark behind a line draw it, in each of the letterings: one for each of its layers, the lowest first.</summary>
    private readonly LabelSettings[] _lettersDark, _smallDark;

    private readonly Color _under, _rule;
    private readonly Node2D _dark;
    private readonly List<PixelText> _written = [];

    /// <summary>Its lines as they are drawn now.</summary>
    internal IReadOnlyList<Line> Lines { get; private set; } = [];

    /// <summary>Its rules as they are drawn now: each a pixel high, none while they have not begun to draw outward.</summary>
    internal IReadOnlyList<Rect2> Rules { get; private set; } = [];

    /// <summary>A name in the letters <paramref name="letters"/> and the line under it in <paramref name="small"/>, coloured as <paramref name="data"/> says, its dark in <paramref name="shade"/>.</summary>
    public HudName(HudNamesData data, LetterFont letters, LetterFont small, Color shade)
    {
        (Name, TextureFilter) = ("AreaName", TextureFilterEnum.Nearest);
        (_letters, _small, _under, _rule) = (letters, small, new Color(data.UnderColour), new Color(data.RuleColour));
        (_lettersDark, _smallDark) = (DarkOf(letters), DarkOf(small));
        // A letter is drawn in its lettering's own colours, which the shade turns dark: every line's lies under them all.
        _dark = new Node2D { Name = "Dark", Modulate = shade };
        AddChild(_dark);
    }

    /// <summary>Draws <paramref name="lines"/> and <paramref name="rules"/> from now.</summary>
    public void Show(IReadOnlyList<Line> lines, IReadOnlyList<Rect2> rules)
    {
        if (!rules.SequenceEqual(Rules))
        {
            Rules = rules;
            QueueRedraw();
        }

        if (lines.SequenceEqual(Lines))
            return;
        Lines = lines;
        WriteDark();
        for (int at = 0; at < Math.Max(lines.Count, _written.Count); at++)
        {
            if (at == _written.Count)
            {
                _written.Add(new PixelText { Name = $"Words{at}" });
                AddChild(_written[at]);
            }

            PixelText words = _written[at];
            words.Visible = at < lines.Count;
            if (!words.Visible)
                continue;
            (string text, Vector2I place, bool under) = lines[at];
            LetterFont font = LetteringOf(under);
            if (words.Font != font)
                words.Font = font;
            if (words.Text != text)
                words.Text = text;
            (words.Position, words.Modulate) = (place, under ? _under : Colors.White);
        }
    }

    private LetterFont LetteringOf(bool under) => under ? _small : _letters;

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach (Rect2 rule in Rules)
            DrawRect(rule, _rule);
    }

    /// <summary>
    /// How the dark behind words in <paramref name="font"/> is drawn: every dark copy is a shadow of the words' own text node, in the
    /// lettering's colour, and the words themselves are clear, as they are written over it.
    /// </summary>
    private static LabelSettings[] DarkOf(LetterFont font) =>
    [
        .. font.Layers.Select(lettering =>
        {
            var dark = new LabelSettings { Font = lettering.Font, FontSize = lettering.FontSize, FontColor = Colors.Transparent, StackedShadowCount = Backing.Length };
            for (int copy = 0; copy < Backing.Length; copy++)
            {
                dark.SetStackedShadowOffset(copy, Backing[copy]);
                dark.SetStackedShadowColor(copy, lettering.FontColor);
            }

            return dark;
        }),
    ];

    /// <summary>Makes the text nodes of the dark behind each line, one for each layer of its lettering.</summary>
    private void WriteDark()
    {
        foreach (Node written in _dark.GetChildren())
        {
            _dark.RemoveChild(written);
            written.Free();
        }

        for (int at = 0; at < Lines.Count; at++)
        {
            (string text, Vector2I place, bool under) = Lines[at];
            LabelSettings[] layers = under ? _smallDark : _lettersDark;
            for (int layer = 0; layer < layers.Length; layer++)
                _dark.AddChild(new Label { Name = $"Line{at}Layer{layer}", Text = text, LabelSettings = layers[layer], Position = place, MouseFilter = Control.MouseFilterEnum.Ignore });
        }
    }
}
