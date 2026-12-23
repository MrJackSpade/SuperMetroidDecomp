using Rebirth.Values;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Which colouring of each thing every set of graphics shows, as the writers of those things say it.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colouring of each thing, by the set's name as the game's files write it and then by the thing's.</summary>
    private readonly SortedDictionary<string, SortedDictionary<string, string>> _colourings = new(StringComparer.Ordinal);

    /// <summary>
    /// Says which colouring of <paramref name="thing"/> the set of graphics <paramref name="graphics"/> shows: the folder its
    /// pictures are written in once for every set that draws it alike, which a path names as <c>{colouring:thing}</c>.
    /// </summary>
    /// <param name="graphics">The set's name as the game's files write it (<see cref="EngineRoomObjects.GraphicsName"/>).</param>
    /// <param name="thing">The thing's name, as paths name it.</param>
    /// <param name="colouring">The colouring's name: a folder's.</param>
    /// <exception cref="InvalidOperationException">The set was said to show another colouring of the thing.</exception>
    internal void SayColouring(string graphics, string thing, string colouring)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(graphics);
        ArgumentException.ThrowIfNullOrWhiteSpace(thing);
        ArgumentException.ThrowIfNullOrWhiteSpace(colouring);
        lock (_colourings)
        {
            if (!_colourings.TryGetValue(graphics, out SortedDictionary<string, string>? said))
                _colourings[graphics] = said = new SortedDictionary<string, string>(StringComparer.Ordinal);
            if (said.TryGetValue(thing, out string? before) && before != colouring)
                throw new InvalidOperationException($"The set {graphics} was said to show {thing} in the colouring {before}, and is now said to show it in {colouring}.");
            said[thing] = colouring;
        }
    }

    /// <summary>What stands in a path for the folder of <paramref name="thing"/>'s pictures in whichever colouring the room's set shows.</summary>
    /// <param name="thing">The thing's name, as <see cref="SayColouring"/> was given it.</param>
    internal static string ColouringOf(string thing) => $"{{colouring:{thing}}}";

    /// <summary>Writes each set's colourings, once every writer has said its own: <c>tiles/&lt;set&gt;/colourings.json</c>.</summary>
    private void WriteColourings()
    {
        foreach ((string graphics, SortedDictionary<string, string> said) in _colourings)
        {
            _tree.WriteData($"tiles/{graphics}/colourings.json", new GraphicsColouringsData { Colourings = new Dictionary<string, string>(said, StringComparer.Ordinal) }.Serialize());
        }
    }
}
