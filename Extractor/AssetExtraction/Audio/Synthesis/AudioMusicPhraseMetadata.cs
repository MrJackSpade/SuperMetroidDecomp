using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Eight-channel routing table selected by a top-level track instruction.</summary>
/// <param name="Id">The phrase's identity in its bank, which tracks play it by.</param>
/// <param name="Address">Where its table of eight channel pointers lies in audio RAM.</param>
/// <param name="ChannelPrograms">The program each of the eight channels plays, by identity; null for a channel it leaves out.</param>
public sealed partial record AudioMusicPhraseMetadata(
    string Id,
    int Address,
    IReadOnlyList<string?> ChannelPrograms)
{
    /// <summary>The phrase table's audio-RAM address, 0 through 65535.</summary>
    public int Address { get; init; } = Ensure.BetweenInclusive(0, ushort.MaxValue, Address);
}
