using Engine.Core;
using Engine.World;
using Game.Filters;
using Godot;

namespace Game.Settings;

/// <summary>
/// What the game's own settings do that is not one line where they are asked: the session's looks shown as they set
/// them, every update of play and at once as the options menu changes them, and the filter the picture is drawn through.
/// </summary>
public sealed class ShownSettings : ISessionService
{
    /// <summary>The preset the filter was last made for, and the filter made, if it could be.</summary>
    private string? _preset;
    private RetroArchFilter? _filter;

    /// <summary>Why the preset the settings name cannot be drawn through, if it cannot; the picture is then shown as it is.</summary>
    public string? FilterFailure { get; private set; }

    /// <summary>
    /// The filter the picture is drawn through: the preset the settings name, made once as it is chosen. A preset that
    /// cannot be read or drawn leaves the picture as it is, its reason logged and kept (<see cref="FilterFailure"/>)
    /// for the options menu to show.
    /// </summary>
    public PictureFilter? Filter(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        string? preset = PlayerSettings.Filter.In(session.Settings);
        if (preset == _preset)
            return _filter;
        _preset = preset;
        _filter = null;
        FilterFailure = null;
        if (preset is null)
            return null;
        try
        {
            _filter = RetroArchFilter.Load(FilterPresets.PathOf(preset));
        }
        catch (Exception exception) when (exception is GlslException or FormatException or IOException)
        {
            FilterFailure = exception.Message;
            GD.PushError($"The filter \"{preset}\" cannot be used: {exception}");
        }

        return _filter;
    }

    /// <summary>Shows the session's looks as the settings have them: the lighting and the effects in depth each on or off, and the darkness at its share.</summary>
    public static void ShowLooks(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        LayeredSettings settings = session.Settings;
        session.Light.Switch(Look.Lighting, PlayerSettings.Lights.In(settings));
        session.Light.Switch(Look.InDepth, PlayerSettings.Effects3D.In(settings));
        session.Light.Darkness = PlayerSettings.DarknessShare(settings);
    }

    /// <summary>The looks are shown as the game begun again has them set.</summary>
    public void BeginAgain()
    {
    }

    /// <summary>Shows the looks as they are set.</summary>
    public void Step(GameSession session) => ShowLooks(session);

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
