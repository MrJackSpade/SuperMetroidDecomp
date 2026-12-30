using Engine.Content;
using Godot;

namespace Game.Menus;

/// <summary>
/// Every colour and lettering the modern look's menus draw with: Orbit, open rows beside a
/// planet. They are the game's data's (<see cref="ModernThemeData"/>).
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
    public required Color Warning { get; init; }

    /// <summary>The edge of a sheet over a paused game, against the game.</summary>
    public required Color Edge { get; init; }

    /// <summary>
    /// The look, kept from the first time it is made of the data (<see cref="Of"/>). It is kept here, and not by each
    /// screen, only so that what draws with no screen or session at hand can read it (<see cref="Now"/>): it is set
    /// that once, from the data, and never again.
    /// </summary>
    private static ModernTheme? s_orbit;

    /// <summary>The look the modern menus are drawn in, where one of them has been made (<see cref="Of"/>).</summary>
    public static ModernTheme Now => s_orbit ?? throw new InvalidOperationException("No modern menu has been made, so their look has not been read.");

    /// <summary>
    /// The look the modern menus are drawn in, made of <paramref name="content"/>'s data the first time it is asked
    /// for, as a modern screen is made, and the same one from then on.
    /// </summary>
    public static ModernTheme Of(ContentLibrary content) => s_orbit ??= Made(content, content.Data<ModernMenuData>(ModernPage.DataFile).Theme);

    private static ModernTheme Made(ContentLibrary content, ModernThemeData data) => new()
    {
        Capitals = data.Capitals,
        Light = Lettered(content, data.Light), Regular = Lettered(content, data.Regular), Strong = Lettered(content, data.Strong),
        Ink = new Color(data.Ink), Muted = new Color(data.Muted), Dim = new Color(data.Dim), Track = new Color(data.Track) with { A = data.TrackShown },
        Accent = new Color(data.Accent), Warning = new Color(data.Warning),
        Key = new Color(data.Key), Edge = new Color(data.Edge),
    };

    /// <summary>The folder of the assets the modern menus' fonts lie in.</summary>
    private const string FontsFolder = "fonts";

    private static FontVariation Lettered(ContentLibrary content, ModernLetteringData lettering)
    {
        TextServer server = TextServerManager.GetPrimaryInterface();
        return new FontVariation
        {
            BaseFont = content.LoadFont($"{FontsFolder}/{lettering.File}", FontDrawing.Smooth),
            Fallbacks = [content.LoadFont(content.Data<MenuLetteringsData>(OptionsMenuLook.LetteringFile).Flags, FontDrawing.Pictures)],
            // Figures of one width, so a level's do not shift as it moves, and no letters joined, which read as others.
            OpentypeFeatures = new Godot.Collections.Dictionary { [server.NameToTag("tnum")] = 1, [server.NameToTag("liga")] = 0, [server.NameToTag("clig")] = 0 },
            VariationOpentype = new Godot.Collections.Dictionary { [server.NameToTag("wght")] = lettering.Weight },
        };
    }
}
