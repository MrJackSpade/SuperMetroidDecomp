using Engine.Core;
using Engine.Shared;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// What a setting is for, said at length beside the rows: what it does, what each of its choices is, and what else there is
/// to know. Stars go round the name of one of its own choices, and nothing else, to make it stand out.
/// </summary>
/// <remarks>
/// It is written in the words named <c>help_</c> and the name of the row's own: a line saying what it does; a line for each
/// choice, begun with a dash, its name as the row shows it, a colon and what it does; and lines of what else there is.
/// </remarks>
internal sealed record ModernHelp(string What, (string Choice, string Says)[] Choices, string? Note = null)
{
    private const string Prefix = "help_";

    private static (GameText Text, IReadOnlyDictionary<string, ModernHelp> Help)? s_read;

    /// <summary>Draws one of the choices, by its place among them, as large as <see cref="ModernHudPicture.Size"/>, in a colour for its light parts and one to frame the choice set; none for a setting told in words alone.</summary>
    public Action<Godot.CanvasItem, int, Godot.Vector2, Godot.Color, Godot.Color?>? Draws { get; init; }

    /// <summary>What is played under it, as the settings have it (<see cref="ModernLiveRoom"/>); none for a setting told in words alone.</summary>
    public LiveScene? Scene { get; init; }

    /// <summary>What the rows are for, by the names they are shown under in <paramref name="text"/>.</summary>
    public static IReadOnlyDictionary<string, ModernHelp> In(GameText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (s_read is { } read && read.Text == text)
            return read.Help;
        var fills = new Dictionary<string, string> { ["on"] = ModernWords.Cased(text, text.Get("menu_on")), ["off"] = ModernWords.Cased(text, text.Get("menu_off")) };
        var named = new Dictionary<string, ModernHelp>();
        foreach (string name in text.Names.Where(name => name.StartsWith("menu_", StringComparison.Ordinal) || name.StartsWith("mapping_", StringComparison.Ordinal) || name.StartsWith("glitch_", StringComparison.Ordinal)))
        {
            // Each of the glitch beams is told of in the same words.
            string words = Prefix + (name.StartsWith("glitch_", StringComparison.Ordinal) ? "glitch_beam" : name);
            if (!text.Has(words))
                continue;
            ModernHelp help = Of(text.Fill(words, fills));
            help = help with { Scene = LiveScenes.For(name) };
            named.TryAdd(text.Get(name), name switch
            {
                "menu_renderer" => help with { Choices = [.. help.Choices.Where(choice => IsOffered(text, choice.Choice))] },
                "menu_hud_style" => help with { Draws = static (on, choice, at, ink, frame) => ModernHudPicture.Draw(on, choice, at, ink, frame) },
                _ => help,
            });
        }

        s_read = (text, named);
        return named;
    }

    /// <summary>What <paramref name="row"/> of the settings is for; the HUD's styles with those the mods laid now give after the game's own.</summary>
    /// <param name="session">The game, whose words the help is in.</param>
    /// <param name="styles">The styles of the HUD.</param>
    /// <param name="row">The row's name.</param>
    public static ModernHelp? For(GameSession session, HudStyles styles, string row)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!In(session.Text).TryGetValue(row, out ModernHelp? help) || row != session.Text.Get("menu_hud_style"))
            return help;
        return help with { Choices = [.. help.Choices, .. styles.All(session).Skip(help.Choices.Length).Select(style => (style.Words, session.Text.Get("help_hud_style_of_mod")))] };
    }

    /// <summary>The help written as <paramref name="words"/>.</summary>
    internal static ModernHelp Of(string words)
    {
        string[] lines = words.Split('\n');
        var choices = new List<(string, string)>();
        foreach (string line in lines.Where(line => line.StartsWith("- ", StringComparison.Ordinal)))
        {
            int colon = line.IndexOf(": ", StringComparison.Ordinal);
            if (colon < 0)
                throw new FormatException($"A choice says nothing after its name: \"{line}\".");
            choices.Add((line[2..colon], line[(colon + 2)..]));
        }

        string note = string.Join('\n', lines.Skip(1).Where(line => !line.StartsWith("- ", StringComparison.Ordinal)));
        return new ModernHelp(lines[0], [.. choices], note.Length > 0 ? note : null);
    }

    /// <summary>Whether a renderer's words are of one this machine can start with.</summary>
    private static bool IsOffered(GameText text, string choice) => choice.Equals(text.Get("menu_renderer_auto"), StringComparison.OrdinalIgnoreCase)
        || Renderer.Offered.Any(renderer => Engine.Settings.StandardSettings.NameOf(renderer)?.Replace('_', ' ').Replace("D3D", "DIRECT3D ", StringComparison.Ordinal) == choice.ToUpperInvariant());
}
