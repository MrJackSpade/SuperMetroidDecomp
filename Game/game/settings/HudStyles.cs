using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Looks;
using Engine.Values;

namespace Game.Settings;

/// <summary>
/// The styles of the HUD there are to choose from (<see cref="PlayerSettings.HudStyle"/>, #5311): the game's own, each by its
/// name, and beside them each the mods laid over the assets give, a look of the HUD (<see cref="LookOf.Hud"/>), by its data
/// file's path.
/// </summary>
public sealed class HudStyles : ISessionService
{
    /// <summary>The HUD as the cartridge has it, on its black strip.</summary>
    public const string Classic = "Classic";

    /// <summary>The HUD's pictures over the room, which fills the top of the screen, each part with a dark edge; the default (#5252).</summary>
    public const string Floating = "Floating";

    /// <summary>The mods' styles, as the assets were laid when they were read.</summary>
    private List<(string File, LookHudData Hud)> _ofMods = [];

    /// <summary>The count of the assets' layings when the mods' styles were last read; null before they first are.</summary>
    private int? _readAt;

    /// <summary>The service of <paramref name="session"/>.</summary>
    /// <param name="session">The game being played, which has one of its own.</param>
    public static HudStyles Of(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Service<HudStyles>();
    }

    /// <summary><paramref name="written"/> as a style is kept: one of the game's own by its name, however its letters were written, and any other as it is.</summary>
    /// <param name="written">The style as the player's settings file has it.</param>
    internal static string Kept(string written) => string.Equals(written, Classic, StringComparison.OrdinalIgnoreCase) ? Classic
        : string.Equals(written, Floating, StringComparison.OrdinalIgnoreCase) ? Floating : written;

    /// <summary>Whether a style a mod gives is shown whatever the player has chosen: in a game that shows what the mod does.</summary>
    internal bool ShowsMods { get; set; }

    /// <summary>The style the player has chosen and can be shown: FLOATING, the default, where the one chosen is a mod's that is not on.</summary>
    /// <param name="session">The game, for the player's settings and the mods laid.</param>
    /// <returns>One of the game's own names, or the path of a mod's data file.</returns>
    public string Chosen(GameSession session) => ShownBy(session, SetIn(session)).Name;

    /// <summary>What the look of the style chosen says of itself; none for one of the game's own.</summary>
    /// <param name="session">The game, for the player's settings and the mods laid.</param>
    public LookHudData? LookOf(GameSession session) => ShownBy(session, SetIn(session)).Look;

    /// <summary>The style shown where <paramref name="style"/> is the one chosen, as <see cref="Chosen"/> has it, and what its look says of itself, as <see cref="LookOf"/> has it. The HUD asks it each time it shows itself, and it makes nothing.</summary>
    /// <param name="session">The game, for the mods laid.</param>
    /// <param name="style">The style the player has set, which the asker has read already.</param>
    public (string Name, LookHudData? Look) ShownBy(GameSession session, string style)
    {
        ArgumentNullException.ThrowIfNull(style);
        Read(session);
        if (ShowsMods && _ofMods.Count > 0)
            return _ofMods[0];
        if (IsGamesOwn(style))
            return (style, null);
        return OfMod(style) is { } look ? (style, look) : (Floating, null);
    }

    /// <summary>The style the player has set.</summary>
    /// <param name="session">The game whose player's they are.</param>
    private static string SetIn(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new PlayerSettings(session.Configuration).HudStyle;
    }

    /// <summary>The styles, in the order they are stepped through, the game's own first, each with what the player knows it by.</summary>
    /// <param name="session">The game, for its mods and its words.</param>
    public IReadOnlyList<(string Name, string Words)> All(GameSession session)
    {
        Read(session);
        return [(Classic, session.Text.Get("menu_hud_style_classic")), (Floating, session.Text.Get("menu_hud_style_floating")),
            .. _ofMods.Select(style => (style.File, session.Text.Find(style.Hud.Name) ?? style.Hud.Name))];
    }

    /// <summary>Chooses the style <paramref name="by"/> steps on from the one chosen, round again past either end.</summary>
    /// <param name="session">The game, whose player's settings are changed.</param>
    /// <param name="by">How many styles on, less than nothing for back.</param>
    public void Step(GameSession session, int by)
    {
        ArgumentNullException.ThrowIfNull(session);
        string[] names = [.. All(session).Select(style => style.Name)];
        string chosen = names[(((Array.IndexOf(names, Chosen(session)) + by) % names.Length) + names.Length) % names.Length];
        var settings = new PlayerSettings(session.Configuration);
        settings.HudStyle = chosen;
    }

    /// <summary>Whether the look of the style chosen draws the page of words named <paramref name="page"/> (<see cref="StageOf"/>).</summary>
    /// <param name="session">The game, for the player's settings and the mods laid.</param>
    /// <param name="page">The page's name.</param>
    public bool Draws(GameSession session, string page)
    {
        HudStage? stage = StageOf(session, page);
        stage?.Free();
        return stage is not null;
    }

    /// <summary>The stage of the page of words named <paramref name="page"/> for the look of the style chosen to draw it on; none where the style is one of the game's own, or a mod's that draws no pages.</summary>
    /// <param name="session">The game, for the player's settings and the mods laid.</param>
    /// <param name="page">The page's name.</param>
    public HudStage? StageOf(GameSession session, string page) => LookOf(session) is null ? null : HudStage.ForPage(session, page, Chosen(session));

    /// <summary>What the mods' style whose data file is at <paramref name="file"/> says of itself; none where there is none.</summary>
    /// <param name="file">The file's path within the content, by which the style is kept.</param>
    private LookHudData? OfMod(string file)
    {
        foreach ((string each, LookHudData hud) in _ofMods)
        {
            if (each == file)
                return hud;
        }

        return null;
    }

    /// <summary>Whether a style is one of the game's own, and no mod's.</summary>
    /// <param name="name">The style as the settings keep it.</param>
    private static bool IsGamesOwn(string name) => name is Classic or Floating;

    /// <summary>Reads which styles the mods give, where others have been laid since it last did.</summary>
    /// <param name="session">The game, by how often its assets have been laid.</param>
    private void Read(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (_readAt == session.Content.Layings)
            return;
        _readAt = session.Content.Layings;
        _ofMods = StylesIn(session.Content);
    }

    /// <summary>The styles of the HUD the mods laid over <paramref name="content"/> give.</summary>
    /// <exception cref="ContentException">A look of the HUD says nothing of itself as a style of it.</exception>
    /// <param name="content">The game's content, with the mods laid over it.</param>
    private static List<(string File, LookHudData Hud)> StylesIn(ContentLibrary content) =>
        [.. LookFile.In(content).Select(file => (File: file, Data: content.Data<LookData>(file))).Where(look => look.Data.Of == Engine.Values.LookOf.Hud)
            .Select(look => (look.File, look.Data.Hud ?? throw new ContentException(look.File, "is a look of the HUD, and says nothing of itself as a style of it (\"hud\").")))];

    /// <inheritdoc/>
    public void BeginAgain()
    {
    }

    /// <summary>It has nothing to do in an update of play: the styles are read as they are asked for.</summary>
    /// <param name="session">Not used.</param>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
