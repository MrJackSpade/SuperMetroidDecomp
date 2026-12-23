using System.Buffers.Binary;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Converts a <see cref="BackgroundTile"/> to and from the packed sixteen-bit tilemap entry the cartridge stores it as:
/// the extractor decodes cartridge tilemaps and block tables into tiles once, and encodes tiles back where an
/// extracted file or a content identity keeps the cartridge's words. Like the tiles themselves, it belongs to the extractor
/// pipeline (#1422, #1467).
/// </summary>
public static partial class BackgroundTileWords
{
    /// <summary>The tile a packed tilemap entry places.</summary>
    /// <param name="word">
    /// The entry, 0 through $FFFF: the character in bits 0-9, the palette in 10-12, priority in 13, and the horizontal and
    /// vertical flips in 14 and 15.
    /// </param>
    public static BackgroundTile ToTile(int word)
    {
        var entry = new SnesBgTilemapWord(checked((ushort)word));
        return new BackgroundTile(entry.CharacterIndex, entry.PaletteIndex, entry.FlipHorizontally, entry.FlipVertically, entry.HasPriority);
    }

    /// <summary>The packed tilemap entry that places <paramref name="tile"/>.</summary>
    /// <param name="tile">The tile; one whose character or colour variant does not fit its bits throws.</param>
    public static ushort ToWord(BackgroundTile tile) =>
        SnesBgTilemapWord.Create(tile.Tile, tile.ColourVariant, tile.HighPriority, tile.Flip).Raw;

    /// <summary>The tiles packed tilemap entries place, in order.</summary>
    /// <param name="words">The packed entries, as a tilemap holds them.</param>
    public static BackgroundTile[] ToTiles(ReadOnlySpan<ushort> words)
    {
        var tiles = new BackgroundTile[words.Length];
        for (int index = 0; index < tiles.Length; index++)
            tiles[index] = ToTile(words[index]);
        return tiles;
    }

    /// <summary>The tiles little-endian packed tilemap entries place, in order.</summary>
    /// <param name="littleEndianWords">The packed entries as the cartridge stores them, two bytes each, low byte first.</param>
    /// <exception cref="InvalidDataException">The bytes are not whole entries.</exception>
    public static BackgroundTile[] ToTiles(ReadOnlySpan<byte> littleEndianWords)
    {
        if (littleEndianWords.Length % sizeof(ushort) != 0)
            throw new InvalidDataException($"{littleEndianWords.Length} bytes are not whole tilemap entries.");
        var tiles = new BackgroundTile[littleEndianWords.Length / sizeof(ushort)];
        for (int index = 0; index < tiles.Length; index++)
            tiles[index] = ToTile(BinaryPrimitives.ReadUInt16LittleEndian(littleEndianWords[(index * sizeof(ushort))..]));
        return tiles;
    }

    /// <summary>Each tile's packed tilemap entry, in order.</summary>
    /// <param name="tiles">The tiles to pack.</param>
    public static ushort[] ToWords(ReadOnlySpan<BackgroundTile> tiles)
    {
        var words = new ushort[tiles.Length];
        for (int index = 0; index < tiles.Length; index++)
            words[index] = ToWord(tiles[index]);
        return words;
    }

    /// <summary>Each tile's packed tilemap entry, as little-endian bytes in order.</summary>
    /// <param name="tiles">The tiles to pack, two bytes each.</param>
    public static byte[] ToBytes(ReadOnlySpan<BackgroundTile> tiles)
    {
        var bytes = new byte[tiles.Length * sizeof(ushort)];
        for (int index = 0; index < tiles.Length; index++)
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(index * sizeof(ushort)), ToWord(tiles[index]));
        return bytes;
    }
}
