using Godot;

namespace Game.Menus;

/// <summary>
/// Every colour and lettering the modern look's menus draw with: Orbit, open rows beside a
/// planet.
/// </summary>
internal sealed record ModernTheme
{
    public required Font Light { get; init; }

    public required Font Regular { get; init; }

    public required Font Strong { get; init; }

    /// <summary>The capitals' height, as a share of the lettering's size.</summary>
    public required float Capitals { get; init; }

    public required Color Ink { get; init; }

    public required Color Muted { get; init; }

    public required Color Dim { get; init; }

    public required Color Track { get; init; }

    public required Color Accent { get; init; }

    /// <summary>A button's letter, on its ring; and the words the cursor's bar stands under.</summary>
    public required Color Key { get; init; }

    /// <summary>A warning's colour, over the look's ground.</summary>
    public Color Warning { get; init; } = new("ffc27a");

    /// <summary>The edge of a sheet over a paused game, against the game.</summary>
    public Color Edge { get; init; } = new("7a665c");

    private static ModernTheme? s_orbit;

    /// <summary>The look tried now.</summary>
    public static ModernTheme Now => s_orbit ??= MadeOrbit();

    private static ModernTheme MadeOrbit() => new()
    {
        Capitals = 0.7f,
        Light = Lettered("saira/saira.ttf", 600), Regular = Lettered("saira/saira.ttf", 450), Strong = Lettered("saira/saira.ttf", 600),
        Ink = new Color("f8f5f1"), Muted = new Color("cac1b9"), Dim = new Color("9d928a"), Track = new Color(1, 1, 1, 0.18f),
        Accent = new Color("ffce6b"), Warning = new Color("ff9a7a"),
        Key = new Color("17100b"),
    };

    private static FontVariation Lettered(string file, int weight)
    {
        TextServer server = TextServerManager.GetPrimaryInterface();
        return new FontVariation
        {
            BaseFont = ResourceLoader.Load<FontFile>($"res://game/fonts/{file}"),
            Fallbacks = [ResourceLoader.Load<FontFile>("res://game/fonts/noto-color-emoji-flags/noto-color-emoji-flags.ttf")],
            // Figures of one width, so a level's do not shift as it moves, and no letters joined, which read as others.
            OpentypeFeatures = new Godot.Collections.Dictionary { [server.NameToTag("tnum")] = 1, [server.NameToTag("liga")] = 0, [server.NameToTag("clig")] = 0 },
            VariationOpentype = new Godot.Collections.Dictionary { [server.NameToTag("wght")] = weight },
        };
    }
}
