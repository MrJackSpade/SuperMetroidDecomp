using Engine.Configuration;
using Engine.Core;
using Engine.World;
using Engine.Filters;
using Godot;

namespace Game.Settings;

/// <summary>
/// What the game's own settings do that is not one line where they are asked: the session's looks shown as they set
/// them, every update of play and at once as the options menu changes them, and the filter the picture is drawn through,
/// which is the tube's of old while the mode in control is shown on one (<see cref="IShownOnCrt"/>), and none over
/// the start screen and the menus (<see cref="IShownUnfiltered"/>). It keeps the filters
/// it makes, and frees one it makes no more. A preset whose filter lost Godot's rendering context is not made again on
/// this device (<see cref="UndrawablePresets"/>, #4934).
/// </summary>
/// <param name="undrawable">The presets this device cannot draw, kept from one run of the game to the next.</param>
public sealed class ShownSettings(UndrawablePresets undrawable) : ISessionService
{
    /// <summary>The preset the filter was last made for, and the filter made, if it could be.</summary>
    private string? _preset;

    /// <summary>The filter made of that preset; null for no preset, or one that cannot be read or drawn.</summary>
    private RetroArchFilter? _filter;

    /// <summary>The tube's filter while a mode is shown on it.</summary>
    private CrtFilter? _crt;

    /// <summary>The preset whose filter the picture was last given to be drawn through; none for none or the tube's.</summary>
    private string? _drawn;

    /// <summary>The filter tried in place of the one chosen, and its preset (<see cref="IShownUnfiltered.FilterTried"/>); none while none is.</summary>
    private RetroArchFilter? _tried;
    private string? _triedPreset;

    /// <summary>The preset whose filter a scene of the menus is being shown through (<c>ModernLiveRoom</c>), which would be what lost the rendering context; null for none.</summary>
    public string? Previewed { get; set; }

    /// <summary>Why the preset the settings name cannot be drawn through, if it cannot; the picture is then shown as it is.</summary>
    public string? FilterFailure { get; private set; }

    /// <summary>The frames a second the cartridge's console shows, which a filter is told the game's picture comes at.</summary>
    private const float CartridgeFramesPerSecond = 60.0988f;

    /// <summary>
    /// The filter the picture is drawn through now: the preset the settings name (<see cref="Chosen"/>), in the game alone. The
    /// start screen and the menus are shown as they are.
    /// </summary>
    /// <param name="session">The game, by its player's settings and the mode in control.</param>
    /// <returns>The filter; null for the picture as it is.</returns>
    public PictureFilter? Filter(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (session.Mode is IShownOnCrt { ShownOnCrt: true } tube)
        {
            _crt ??= new CrtFilter { Name = "Crt" };
            _crt.Reflect(tube.Reflection);
            _drawn = null;
            return _crt;
        }

        // The tube's filter is let go as soon as nothing is shown on it, the picture setting it aside as it is asked.
        _crt?.QueueFree();
        _crt = null;
        RetroArchFilter? chosen = Chosen(session);
        string? tried = (session.Mode as IShownUnfiltered)?.FilterTried;
        if (tried is not null && tried != _preset)
        {
            RetroArchFilter? trying = Tried(session, tried);
            _drawn = trying is null ? null : tried;
            return trying;
        }

        _tried?.QueueFree();
        (_tried, _triedPreset) = (null, null);

        // The looks' shaders are drawn only as the menu of mods is left.
        bool unfiltered = tried is null && session.Mode is IShownUnfiltered or Engine.Looks.LookShadersMode;
        _drawn = unfiltered || chosen is null ? null : _preset;
        return unfiltered ? null : chosen;
    }

    /// <summary>The filter tried over the whole picture, of <paramref name="preset"/>, made once as it is first asked for; null for one that cannot be used.</summary>
    private RetroArchFilter? Tried(GameSession session, string preset)
    {
        if (preset == _triedPreset)
            return _tried;
        _tried?.QueueFree();
        (_tried, _triedPreset) = (Read(session, preset, out _), preset);
        return _tried;
    }

    /// <summary>
    /// The filter of the preset the settings name, whether or not the picture is drawn through it now: made once as it is chosen. A
    /// preset that cannot be read or drawn has none, its reason logged and kept (<see cref="FilterFailure"/>).
    /// </summary>
    /// <param name="session">The game, by its player's settings.</param>
    /// <returns>The filter; null for none chosen, or one that cannot be used.</returns>
    public RetroArchFilter? Chosen(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        string? preset = new PlayerSettings(session.Configuration).Filter;
        if (preset != _preset)
            Make(session, preset);
        return _filter;
    }

    /// <summary>Makes the filter of <paramref name="preset"/>, or none for none, in place of the one made before.</summary>
    /// <param name="session">The game, for the content the preset is in.</param>
    /// <param name="preset">The preset's name; null for no filter.</param>
    private void Make(GameSession session, string? preset)
    {
        _preset = preset;
        _filter?.QueueFree();
        _filter = null;
        FilterFailure = null;
        if (preset is null)
            return;
        _filter = Read(session, preset, out string? failure);
        FilterFailure = failure;
    }

    /// <summary>A filter of <paramref name="preset"/>, which whoever asks for it keeps and frees.</summary>
    /// <param name="session">The game, for the content the preset is in.</param>
    /// <param name="preset">The preset's name.</param>
    /// <param name="failure">Why it cannot be used, which is logged; null where it can be.</param>
    /// <returns>The filter; null for one that cannot be read, or not drawn on this device.</returns>
    public RetroArchFilter? Read(GameSession session, string preset, out string? failure)
    {
        ArgumentNullException.ThrowIfNull(session);
        failure = null;
        if (undrawable.Has(preset))
        {
            failure = $"Godot's rendering context was lost drawing it on this device ({undrawable.File}).";
            GD.PushError($"The filter \"{preset}\" cannot be used: {failure}");
            return null;
        }

        try
        {
            return RetroArchFilter.Load(FilterPresets.PathOf(session.Content, preset), CartridgeFramesPerSecond);
        }
        catch (Exception exception) when (exception is GlslException or FormatException or IOException or Engine.Content.ContentException)
        {
            failure = exception.Message;
            GD.PushError($"The filter \"{preset}\" cannot be used: {exception}");
            return null;
        }
    }

    /// <summary>
    /// Godot's rendering context was lost drawing the picture (#4934): a preset's filter drawing it was work the device
    /// could not do, and it is kept among those this device cannot draw.
    /// </summary>
    public void ContextLost()
    {
        foreach (string drawn in new[] { _drawn, Previewed }.OfType<string>().Distinct())
        {
            undrawable.Add(drawn);
            GD.PrintErr($"The filter \"{drawn}\" was drawing a picture as the rendering context was lost: it is not drawn on this device again.");
        }
    }

    /// <summary>
    /// Shows the session's looks as the settings have them, the lighting and the effects in depth each on or off, the
    /// darkness at its share and flashes softened or not (SOFT FLASHES), reads the controller while the window is not in focus only as BACKGROUND INPUT has it
    /// (#4720), reads the controllers by the DEADZONE and the DIAGONAL (#4747) as the options say (Options.Stick):
    /// the sticks, and every axis read as a button, and lays the mods switched on over the assets (#4860), those that
    /// change play set aside while it is held to the cartridge's (<see cref="TakeUpMods"/>).
    /// </summary>
    /// <param name="session">The game, whose player's settings are shown.</param>
    public static void Apply(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Engine.Settings.StandardSettings.Apply(session);
        session.LayMods();
    }

    /// <summary>
    /// Shows and sounds the game from the mods now laid over the assets, as others were before: the sounds go by what they
    /// give, the filter is made again from the mod that now gives its preset, and Samus takes up her pictures again at once
    /// where she is in play.
    /// </summary>
    /// <param name="session">The game, whose content the mods are laid over.</param>
    public static void TakeUpMods(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Compatibility.CartridgeSounds.Of(session).TakeUp(session.Content);
        session.Service<ShownSettings>().ForgetFilter();
        if (session.RoomInPlay is not null && session.Player is IWearsASprite wearer)
            wearer.TakeUpSprite();
    }

    /// <summary>Lets go of the filter made, so that it is made again as next asked for, from the mods laid now.</summary>
    private void ForgetFilter()
    {
        _preset = null;
        _filter?.QueueFree();
        _filter = null;
        _drawn = null;
        FilterFailure = null;
    }

    /// <summary>The looks are shown as the game begun again has them set.</summary>
    public void BeginAgain()
    {
    }

    /// <summary>Shows the looks as they are set.</summary>
    /// <param name="session">The game, whose player's settings are shown.</param>
    public void Step(GameSession session) => Apply(session);
}
