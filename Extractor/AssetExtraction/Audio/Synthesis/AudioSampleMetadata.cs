using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>One validated BRR directory entry and its canonical PCM sample alias.</summary>
/// <param name="Source">The entry's number in the bank's sample directory, which instruments name it by.</param>
/// <param name="StartAddress">Where its first BRR block lies in audio RAM.</param>
/// <param name="LoopAddress">Where the block it loops to lies in audio RAM; it means nothing for a sample that ends.</param>
/// <param name="SampleId">The decoded sample it plays (<see cref="AudioCanonicalSampleMetadata.Id"/>), which other entries may share.</param>
public sealed partial record AudioSampleMetadata(
    int Source,
    int StartAddress,
    int LoopAddress,
    string SampleId)
{
    /// <summary>The BRR directory source number, 0 through 255.</summary>
    public int Source { get; init; } = Ensure.BetweenInclusive(0, byte.MaxValue, Source);

    /// <summary>The sample's audio-RAM start address, 0 through 65535.</summary>
    public int StartAddress { get; init; } = Ensure.BetweenInclusive(0, ushort.MaxValue, StartAddress);

    /// <summary>The sample's audio-RAM loop address, 0 through 65535.</summary>
    public int LoopAddress { get; init; } = Ensure.BetweenInclusive(0, ushort.MaxValue, LoopAddress);
}
