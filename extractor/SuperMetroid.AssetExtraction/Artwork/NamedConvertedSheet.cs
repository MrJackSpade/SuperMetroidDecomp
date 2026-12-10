namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>A converted sheet and the name it is written under (#1635).</summary>
/// <param name="Name">The sheet's written name: its manifest's file name without extension.</param>
/// <param name="Sheet">What the assets hold of it.</param>
internal sealed partial record NamedConvertedSheet(string Name, ConvertedSheet Sheet);
