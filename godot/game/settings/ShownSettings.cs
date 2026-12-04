using Engine.Core;
using Engine.World;

namespace Game.Settings;

/// <summary>
/// What the game's own settings do that is not one line where they are asked: the session's looks shown as they set
/// them, every update of play and at once as the options menu changes them.
/// </summary>
public sealed class ShownSettings : ISessionService
{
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
