using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes the two authored direct small-OBJ atmospheric lists (#1638): their entries are packed sprite attributes only the
/// atmosphere sheet is composed from, so the assets hold the sheet's pictures and none of the lists.
/// </summary>
public static partial class SamusAtmosphericArtworkExtractor
{
    /// <summary>Checks the native atmospheric pointer bindings and decodes the two authored four-word direct small-OBJ attribute lists.</summary>
    /// <param name="bus">The cartridge, of which the pointers at $90:8BFF and the lists at $90:8C0F and $90:8C17 are read.</param>
    /// <remarks>Type two must keep its intentional zero pointer and mutable-memory path; it is not decoded. Packed words retain tile, palette, priority, and flips.</remarks>
    internal static SamusAtmosphericSourceArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        int table = SamusSourceDefinitions.AtmosphericSpriteAttributeListPointers.Value;
        // Only nonzero, authored pointers are decoded. Type two's zero pointer is an intentional mutable-memory read, not a
        // missing art record.
        AssertPointer(bus, table, 1, SamusSourceDefinitions.TypeOneAtmosphericAttributes);
        AssertPointer(bus, table, 2, 0);
        foreach (int type in new[] { 4, 6, 7 })
            AssertPointer(bus, table, type,
                SamusSourceDefinitions.SharedAtmosphericAttributes);
        return new SamusAtmosphericSourceArtwork(
            ReadList(bus, SamusSourceDefinitions.TypeOneAtmosphericAttributes),
            ReadList(bus, SamusSourceDefinitions.SharedAtmosphericAttributes));
    }

    /// <summary>Decodes one native atmospheric list's four attribute words into single small pieces at the sprite origin.</summary>
    /// <param name="bus">The cartridge, whose bank $90 holds the list.</param>
    /// <param name="pointer">The bank-local address of the list's first word.</param>
    private static SpritePart[] ReadList(ISnesAddressSpace bus, int pointer)
    {
        var parts = new SpritePart[SamusAtmosphericArtworkDefinitions.DirectAtmosphericFrameCount];
        for (int frame = 0; frame < parts.Length; frame++)
            parts[frame] = new SnesObjAttributeWord(bus.ReadCartridgeWord(
                SamusSourceDefinitions.MovementBank.Value | pointer + frame * 2)).ToSinglePart();
        return parts;
    }

    /// <summary>Checks that each atmospheric type still selects its expected authored or zero list pointer.</summary>
    /// <param name="bus">The cartridge the pointer word is read from.</param>
    /// <param name="table">The full address of the pointer table, a word for each effect type.</param>
    /// <param name="type">The effect type, which indexes the table.</param>
    /// <param name="expected">The bank-local pointer the type must have, 0 for one with no list; any other throws.</param>
    private static void AssertPointer(ISnesAddressSpace bus, int table, int type, int expected)
    {
        int actual = bus.ReadCartridgeWord((table + type * 2));
        if (actual != expected)
            throw new InvalidDataException(
                $"Atmospheric type {type} points to ${actual:X4}, expected ${expected:X4}.");
    }
}
