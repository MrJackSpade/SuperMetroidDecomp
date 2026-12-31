using Engine.Configuration;
using Engine.Core;

namespace Game.Settings;

/// <summary>
/// When play is held to the cartridge's, frame for frame: with the player's TAS SYNC on (#4375), in a movie (#5102), and
/// while one of the title's demos or the opening is played, which play recordings of the cartridge. Then play goes by the cartridge's own view, not
/// the wider display, and every option that would change what happens in play is set aside.
/// </summary>
public static partial class CartridgePlay
{
    /// <summary>Whether play is held to the cartridge's now.</summary>
    /// <param name="session">The game, by its player's settings and the mode it is in.</param>
    public static bool Holds(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return HoldsThroughout(session) || PlaysRecording(session);
    }

    /// <summary>
    /// Whether the whole game is held to the cartridge's play, and not only the demo or the opening being played: the
    /// player has TAS SYNC on, or it is a movie. The opening and the ending are then not skipped by a button held.
    /// </summary>
    /// <param name="session">The game, by its player's settings.</param>
    public static bool HoldsThroughout(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new PlayerSettings(session.Configuration).TasSync || PlaysMovie(session);
    }

    /// <summary>
    /// Whether the game is played as a movie (#5102): begun by what plays a recording of the cartridge or renders one, never
    /// by a player, which no setting of the player's changes. Play is then held to the cartridge's whatever the player's
    /// TAS SYNC is, and the title offers no menu, as the cartridge's has none. Each build gives it: the movies are the
    /// checks' (Tests), and the game is never played as one.
    /// </summary>
    /// <param name="session">The game asked of.</param>
    public static partial bool PlaysMovie(GameSession session);

    /// <summary>
    /// Whether an option that changes what happens in play takes effect now: it is set on, and play is not held to the
    /// game's own (<see cref="GameDefinition.HoldsPlayToItsOwn"/>). In the game that is the cartridge's; a movie recorded on a
    /// mod's ROM is held to that ROM's play, and plays with the options its ROM has (#5894).
    /// </summary>
    /// <param name="session">The game, by whether its play is held to its own.</param>
    /// <param name="option">Whether the player has the option on.</param>
    public static bool Allows(GameSession session, bool option)
    {
        ArgumentNullException.ThrowIfNull(session);
        return option && !session.Definition.HoldsPlayToItsOwn(session);
    }

    /// <summary>
    /// Whether one of the title's demos or the opening is played now, which are recordings of the cartridge. A scene the
    /// menus show a setting by is none: it is there to show what the setting does.
    /// </summary>
    /// <param name="session">The game, by the mode it is in and those that one keeps beneath it.</param>
    public static bool PlaysRecording(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        for (GameMode? mode = session.Mode; mode is not null; mode = mode.Keeps)
        {
            if (mode is Demos.AttractDemoMode { IsPreview: false } or Cinematics.Intro)
                return true;
        }

        return false;
    }
}
