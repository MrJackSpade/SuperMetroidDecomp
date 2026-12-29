namespace Game.Compatibility;

/// <summary>The game's own load of a set of music: at once.</summary>
public sealed class MusicLoadedAtOnce : IMusicLoadTime
{
    /// <summary>The one there is.</summary>
    public static MusicLoadedAtOnce Instance { get; } = new();

    /// <summary>Made once, as <see cref="Instance"/>: it keeps nothing, so one serves for all.</summary>
    private MusicLoadedAtOnce()
    {
    }

    /// <inheritdoc/>
    public int UpdatesToLoad(string set) => 0;
}
