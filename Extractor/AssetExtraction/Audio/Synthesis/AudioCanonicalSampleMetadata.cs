namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>One canonical, replaceable PCM asset shared by every equivalent bank source.</summary>
/// <param name="Id">The sample's identity, named from the first bank and source it was met at.</param>
/// <param name="WavFile">The path its PCM is known by among the extracted samples.</param>
/// <param name="SampleRate">The samples a second it plays at its own pitch.</param>
/// <param name="SampleCount">How many samples it holds, on one channel.</param>
/// <param name="LoopSampleIndex">The sample its end goes back to, or null where it plays once.</param>
public sealed partial record AudioCanonicalSampleMetadata(
    string Id,
    string WavFile,
    int SampleRate,
    int SampleCount,
    int? LoopSampleIndex);
