namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Static SFX routing metadata used by the managed SPC driver.</summary>
/// <param name="Library">The driver's number for the library, 1 through 3.</param>
/// <param name="Effects">Its effects in command order, those the game never requests among them.</param>
public sealed partial record AudioSoundLibraryMetadata(
    int Library,
    IReadOnlyList<AudioSoundEffectMetadata> Effects);
