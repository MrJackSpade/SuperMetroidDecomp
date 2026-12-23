using System.Collections.Frozen;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The arm cannon's twelve 8×8 cover characters as the extractor reads them from its cartridge data (#1636), bound to the
/// extracted arm cannon whose tile selections name them (#1638). The overlay sheet is composed from them; the assets
/// never holds them, and gameplay reads only the layout (<see cref="SamusArmCannonLayout"/>).
/// </summary>
public sealed partial class SamusArmCannonCoverCharacters
{
    /// <summary>Each cover picture's character.</summary>
    private readonly FrozenDictionary<SamusArmCannonCoverTile, ReadOnlyMemory<byte>> tiles;

    /// <summary>Cover characters already built, by cover picture.</summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<CoverVariant, SpriteArtwork> coverCharacters = new();

    /// <summary>A cover's characters, distinguished by the cover picture they show: its orientation and how far open it is.</summary>
    /// <param name="Tile">The cover picture.</param>
    private sealed partial record CoverVariant(SamusArmCannonCoverTile Tile) : SpriteArtworkVariant;

    /// <summary>Binds the cover characters <paramref name="tiles"/> to the extracted arm cannon <paramref name="cannon"/>.</summary>
    /// <param name="cannon">The decoded arm cannon, kept to say which picture each aim and frame shows.</param>
    /// <param name="tiles">One page of characters in the order the cartridge keeps the cover pictures, split into one each.</param>
    /// <exception cref="InvalidDataException">The characters are not the twelve cover tiles.</exception>
    public SamusArmCannonCoverCharacters(SamusArmCannonSourceArtwork cannon, RoomCharacterAtlas tiles)
    {
        Cannon = Ensure.NotNull(cannon);
        this.tiles = ArmCannonTileSources.SplitPage(Ensure.NotNull(tiles).Characters);
    }

    /// <summary>The extracted descriptors, appearances and tile selections the characters are bound to.</summary>
    public SamusArmCannonSourceArtwork Cannon { get; }

    /// <summary>The character of cover picture <paramref name="tile"/>.</summary>
    /// <param name="tile">An orientation and how far open the cover is in it.</param>
    /// <returns>The character's 32 planar bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tile"/> is no cover picture.</exception>
    internal ReadOnlyMemory<byte> TileCharacters(SamusArmCannonCoverTile tile) => tiles.TryGetValue(tile, out ReadOnlyMemory<byte> characters)
        ? characters
        : throw new ArgumentOutOfRangeException(nameof(tile), tile, "No cover picture is held for it.");

    /// <summary>The cover character aim <paramref name="direction"/> shows at opening frame <paramref name="frame"/>, as owned artwork.</summary>
    /// <param name="direction">The aim, which selects the orientation of the cover; several aims may share one.</param>
    /// <param name="frame">How far the cover is open; there is none for a closed cover, which shows no picture.</param>
    public SpriteArtwork CoverTile(SamusProjectileDirection direction, SamusArmCannonCoverFrame frame) =>
        coverCharacters.GetOrAdd(new CoverVariant(Cannon.CoverTile(direction, frame)), key => new SpriteArtwork(
            new SpriteArtworkId(SpriteArtworkKind.SamusArmCannonCover, key), TileCharacters(key.Tile).Span));
}
