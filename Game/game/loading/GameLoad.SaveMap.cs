using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.Loading;

/// <summary>The game's loads show the save map of where a game was saved (<see cref="SaveMapMode"/>), which then loads it.</summary>
public partial class GameLoad
{
    /// <summary>The map in the style of the HUD the game was chosen on, which stays up over the load and goes on into the arrival; null where there is none.</summary>
    private readonly VisorSaveMap? _map;

    /// <summary>The load of the game in the session's save slot, taken up from <paramref name="map"/>.</summary>
    /// <param name="map">The map, which the mode it was in has let go of.</param>
    private GameLoad(VisorSaveMap map)
        : this((load, session) => Loaded(load, session, appears: true, playing => new SaveMapArrival(playing, map))) =>
        _map = map;

    /// <summary>
    /// The game in the session's save slot, taken up from its map in the style of the HUD, as <see cref="OfSlot(bool)"/> has one
    /// taken up from the cartridge's: the map stays up, and no black is held.
    /// </summary>
    /// <param name="map">The map, which the mode it was in has let go of.</param>
    internal static GameLoad OfSlot(VisorSaveMap map) => new(map);

    /// <inheritdoc/>
    protected override void Enter() => _map?.GoTo(this);

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        GameMode made = base.Step(input);
        // The arrival takes the map on; whatever else follows, it goes with the load.
        if (_map is { } map && made is SaveMapArrival)
            RemoveChild(map);
        return made;
    }

    /// <summary>
    /// Where the game chosen on the file select starts: the map of where it was saved, which then loads it; a game saved
    /// at no place the map marks, loaded; or, with nothing in the slot, a new game as this game's begin.
    /// </summary>
    /// <param name="session">The game, whose save slot is the one chosen.</param>
    /// <param name="styles">The styles of the HUD, one of which may draw the map.</param>
    public static GameMode OfChosen(GameSession session, Game.Settings.HudStyles styles)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (SaveMapMode.Of(session, styles) is { } map)
            return map;
        return session.Saves.Has(session.Slot) ? OfSlot(appears: false) : session.Definition.CreateModeForNewGame(session);
    }

    /// <summary>A new game just saved shows the map of where it was saved, which then loads it.</summary>
    /// <param name="load">The load, for what it was handed.</param>
    /// <param name="session">The game, whose save slot has just been written; a place the map does not mark is an error.</param>
    private static partial GameMode SavedGameMap(GameLoad load, GameSession session) =>
        SaveMapMode.Of(session, load._hudStyles) ?? throw new InvalidOperationException("The game just saved has no map of where it was saved.");
}
