using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Video;

/// <summary>Names the owned artwork a background binding shows: a catalog entry, an extracted asset or a source (#1350).</summary>
/// <param name="Name">The artwork's identity.</param>
public readonly partial record struct BgArtworkIdentity(string Name)
{
    /// <summary>The extracted VRAM asset <paramref name="asset"/>, as the VRAM queue binds it.</summary>
    /// <param name="asset">The asset, whose name follows the word "asset" in the identity.</param>
    public static BgArtworkIdentity Asset(ArtworkId asset) => new($"asset {asset}");

    /// <summary>Animation frame <paramref name="frame"/>, which extraction pictures its characters under (#1406).</summary>
    /// <param name="frame">The frame, whose own text is the identity.</param>
    public static BgArtworkIdentity Frame(ArtworkFrame frame) => new(frame.ToString());
}
