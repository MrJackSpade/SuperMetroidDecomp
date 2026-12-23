using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Decoded, human-readable metadata derived from one common-plus-music APU image.</summary>
/// <param name="Name">The upload's asset name.</param>
/// <param name="DataIndex">The upload's byte offset into the cartridge's three-byte music pointer table, as a room header holds it.</param>
/// <param name="SnesAddress">The cartridge address its upload stream begins at.</param>
/// <param name="TrackPointers">
/// The track table at audio RAM $581E: each entry's audio-RAM address, zero for an entry with no track. Empty for the common
/// upload.
/// </param>
/// <param name="MusicTracks">The top-level program of each song.</param>
/// <param name="MusicPhrases">The phrases the tracks play, each routing the eight channels.</param>
/// <param name="MusicPrograms">The channel programs and subroutines the phrases route.</param>
/// <param name="Instruments">The instrument table at audio RAM $6C00, every record that fits it.</param>
/// <param name="Samples">The entries of the sample directory at audio RAM $6D00 that hold a whole sample.</param>
public sealed partial record AudioBankMetadata(
    string Name,
    int DataIndex,
    int SnesAddress,
    IReadOnlyList<ushort> TrackPointers,
    IReadOnlyList<AudioMusicTrackMetadata> MusicTracks,
    IReadOnlyList<AudioMusicPhraseMetadata> MusicPhrases,
    IReadOnlyList<AudioMusicProgramMetadata> MusicPrograms,
    IReadOnlyList<AudioInstrumentMetadata> Instruments,
    IReadOnlyList<AudioSampleMetadata> Samples)
{
    /// <summary>The bank's audio data index, 0 through 255.</summary>
    public int DataIndex { get; init; } = Ensure.BetweenInclusive(0, byte.MaxValue, DataIndex);
}
