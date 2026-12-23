using Engine.Content;
using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// The figures and words on the HUD's strip in the CLASSIC style (#5395), each a text node over the strip's pictures: her
/// energy, what she carries and the most she can carry, ENERGY, and AUTO between the arrows of the reserves' sign. The HUD
/// says what each shows and where each time it shows itself (<see cref="Hud"/>), and one it says nothing of is not shown.
/// </summary>
/// <param name="content">The game's content the letterings are read from, any mods laid over it.</param>
public sealed partial class StripWords(ContentLibrary content) : Node2D
{
    /// <summary>The lettering of her energy's figures and of the counts of what she carries, by its data file.</summary>
    public const string Figures = "hud/strip_figures.json";

    /// <summary>The lettering of the most she can carry of what she has not selected, and of what she has.</summary>
    public const string MostFigures = "hud/strip_most_figures.json", MostFiguresSelected = "hud/strip_most_figures_selected.json";

    /// <summary>The lettering of ENERGY.</summary>
    public const string EnergyLetters = "hud/strip_energy.json";

    /// <summary>The lettering of AUTO while her reserves hold energy, and while they hold none.</summary>
    public const string AutoFullLetters = "hud/strip_auto_full.json", AutoEmptyLetters = "hud/strip_auto_empty.json";

    /// <summary>Where ENERGY lies on the strip, and AUTO from the corner of the reserves' sign.</summary>
    public static readonly Vector2I EnergyAt = new(8, 24), AutoAt = new(1, 8);

    /// <summary>The letterings read so far, by their data files.</summary>
    private readonly Dictionary<string, LetterFont> _letterings = new(StringComparer.Ordinal);

    /// <summary>Each part written so far, shown now or not, by its name.</summary>
    private readonly Dictionary<string, PixelText> _parts = new(StringComparer.Ordinal);

    /// <summary>The parts written since the last <see cref="Begin"/>.</summary>
    private readonly HashSet<string> _written = new(StringComparer.Ordinal);

    /// <summary>The HUD shows itself afresh: it writes each part that shows, and then ends (<see cref="End"/>).</summary>
    public void Begin() => _written.Clear();

    /// <summary>Shows <paramref name="words"/> as the part <paramref name="part"/>, whose text node is laid out again only where they or their lettering changed.</summary>
    /// <param name="part">What is written, by a name of its own, which its node has.</param>
    /// <param name="lettering">The lettering, by its data file.</param>
    /// <param name="words">The figures or the word.</param>
    /// <param name="at">Where their top left goes.</param>
    public void Write(string part, string lettering, string words, Vector2I at)
    {
        if (!_letterings.TryGetValue(lettering, out LetterFont? font))
            _letterings[lettering] = font = LetterFont.Read(content, lettering);
        if (!_parts.TryGetValue(part, out PixelText? text))
        {
            _parts[part] = text = new PixelText { Name = part };
            AddChild(text);
        }

        if (text.Font != font)
            text.Font = font;
        if (text.Text != words)
            text.Text = words;
        text.Position = at;
        _written.Add(part);
    }

    /// <summary>Hides each part not written since <see cref="Begin"/>.</summary>
    public void End()
    {
        foreach ((string part, PixelText text) in _parts)
            text.Visible = _written.Contains(part);
    }
}
