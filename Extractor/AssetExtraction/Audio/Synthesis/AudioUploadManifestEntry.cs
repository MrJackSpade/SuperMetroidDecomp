namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Manifest identity and integrity information for one opaque upload stream.</summary>
/// <param name="SnesAddress">The cartridge address the stream was read from, which says which upload it is.</param>
/// <param name="StreamFile">The path the stream's bytes are known by among the extracted streams.</param>
public sealed partial record AudioUploadManifestEntry(
    int SnesAddress,
    string StreamFile);
