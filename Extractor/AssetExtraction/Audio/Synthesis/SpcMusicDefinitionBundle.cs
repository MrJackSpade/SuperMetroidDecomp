namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Tracks and the distinct phrase and channel programs reachable from them.</summary>
/// <param name="Tracks">The top-level program of each song the bank's track table points at, in the table's order.</param>
/// <param name="Phrases">Every phrase a track plays, once each, in address order.</param>
/// <param name="Programs">Every program a phrase or another program plays, once each, in address order.</param>
internal sealed partial record SpcMusicDefinitionBundle(
    IReadOnlyList<AudioMusicTrackMetadata> Tracks,
    IReadOnlyList<AudioMusicPhraseMetadata> Phrases,
    IReadOnlyList<AudioMusicProgramMetadata> Programs);
