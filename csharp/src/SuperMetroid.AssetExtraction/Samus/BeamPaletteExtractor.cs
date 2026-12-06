using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts the beam colour selections from the supported cartridge, not charge animation rules.</summary>
public static partial class BeamPaletteExtractor
{
    /// <summary>Where the ROM begins in a bank's addresses: what lies below it answers no read of the ROM.</summary>
    private const int RomStart = 0x8000;

    /// <summary>The bits of a word colour memory keeps: blue, green and red, five each.</summary>
    private const int ColourBits = 0x7FFF;

    /// <summary>
    /// Follows each beam selection's palette pointer (<see cref="BeamPaletteFile.Selections"/>) and serializes its complete
    /// RGB5 color row without charge-animation rules. The Chainsaw's ($0D) is read as the cartridge reads it, through the
    /// word past the pointer table's end: $7FFF, so its colours 1 to 15 are the words from $90:8001 on, Samus_Animate's
    /// code. Its colour 0's low byte lies at $90:7FFF, which no ROM answers, so the bus keeps the last byte it carried, the
    /// read's bank, $90; colour 0 is transparent for sprites, so nothing shows it.
    /// </summary>
    /// <param name="bus">Supported-cartridge address space containing the beam palette pointer table and color words.</param>
    /// <returns>UTF-8 JSON bytes keyed by the compiled beam-selection identities.</returns>
    public static byte[] Extract(ISnesAddressSpace bus)
    {
        var palettes = new Dictionary<string, PaletteRgb5[]>();
        foreach (SamusBeamCombination selection in BeamPaletteFile.Selections)
        {
            int pointer = RomDataReader.ReadWordFixedBank(bus, SamusSourceDefinitions.PalettePointers.Value + selection.TableIndex * 2);
            var colors = new PaletteRgb5[BeamPaletteDefinitions.ColorCount];
            for (int i = 0; i < colors.Length; i++)
            {
                int address = pointer + i * 2;
                int bank = SamusSourceDefinitions.MovementBank.Value;
                ushort word = address == RomStart - 1
                    ? (ushort)((RomDataReader.ReadFixedBank(bus, bank | RomStart, 1)[0] << 8) | (bank >> 16))
                    : RomDataReader.ReadWordFixedBank(bus, bank | address);
                // Colour memory keeps fifteen bits of a word and drops the top one, which the Chainsaw's code-as-colours sets.
                colors[i] = PaletteRgb5.From(RgbColor.FromWord((ushort)(word & ColourBits)));
            }
            palettes.Add(BeamPaletteFile.Key(selection), colors);
        }
        return BeamPaletteFile.Write(new() { Version = BeamPaletteFile.Version, Palettes = palettes });
    }
}
