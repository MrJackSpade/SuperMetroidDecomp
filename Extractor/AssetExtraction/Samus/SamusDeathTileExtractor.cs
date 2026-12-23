using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads Samus's death-explosion characters from the cartridge.</summary>
public static partial class SamusDeathTileExtractor
{
    /// <summary>The five 32-character death-explosion pages, four-bit planar, in atlas order.</summary>
    /// <param name="bus">The cartridge, which holds the characters at $9B:8000-$9B:93FF in the order the spritemaps name them.</param>
    /// <remarks>Animation timing and OAM placement are not read.</remarks>
    internal static SamusDeathTileAtlas Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var planar = new byte[SamusDeathTileAtlasFormat.TotalByteCount];
        for (int index = 0; index < planar.Length; index++)
            planar[index] = bus.ReadCartridgeByte(SamusSourceDefinitions.DeathExplosionCharacters.Value +
                SamusDeathTileAtlasFormat.ExplosionByte(index));
        return new SamusDeathTileAtlas(planar);
    }
}
