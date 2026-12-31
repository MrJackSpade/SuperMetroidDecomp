namespace Game.Compatibility;

/// <summary>
/// How long the console took over the room a door leads to, which is the timing of the hardware it ran on. The
/// cartridge loads the next room while the door's scroll goes on by itself; its main loop turns again once the load
/// is done, and the room's enemies are set up some updates of the scroll after that, when their own loading is
/// done. The rest of the room's load follows, and only then does the door wait for its scroll's end ($82:E526): a
/// load that outlasts the scroll, as one does under a faster scroll, holds the door at the scroll's end until it is over. The game loads a room at once (<see cref="RoomLoadedAtOnce"/>). A host that knows how long a real console
/// took, as one playing a recording of the cartridge does, gives the door's passage its own, through the game's
/// definition (<see cref="SuperMetroid.RoomLoadPace"/>).
/// </summary>
public interface IRoomLoadPace
{
    /// <summary>How many of the scroll's updates pass, after the one the room is loaded on, before the main loop turns again.</summary>
    int UpdatesBeforeTurn { get; }

    /// <summary>How many of the scroll's updates pass, after the one the main loop turns on, before the room's enemies are set up.</summary>
    int UpdatesBeforeEnemies { get; }

    /// <summary>
    /// How many updates pass, after the one the main loop turns on, before the room's load is over: its enemies set up and
    /// the rest of it done. Never fewer than <see cref="UpdatesBeforeEnemies"/>. The door goes on once both its scroll and
    /// the load are over.
    /// </summary>
    int UpdatesBeforeLoadEnds { get; }
}
