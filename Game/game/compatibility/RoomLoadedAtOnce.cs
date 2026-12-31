namespace Game.Compatibility;

/// <summary>The game's own pace: a room is loaded at once, its main loop's turn, its enemies and the rest of it with it.</summary>
public sealed class RoomLoadedAtOnce : IRoomLoadPace
{
    /// <summary>The one there is.</summary>
    public static RoomLoadedAtOnce Instance { get; } = new();

    /// <summary>Made once, as <see cref="Instance"/>: it keeps nothing, so one serves for all.</summary>
    private RoomLoadedAtOnce()
    {
    }

    /// <inheritdoc/>
    public int UpdatesBeforeTurn => 0;

    /// <inheritdoc/>
    public int UpdatesBeforeEnemies => 0;

    /// <inheritdoc/>
    public int UpdatesBeforeLoadEnds => 0;
}
