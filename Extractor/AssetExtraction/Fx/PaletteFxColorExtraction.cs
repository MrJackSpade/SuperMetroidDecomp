using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Reads a palette-FX colour family's colours from the cartridge, frame by frame.</summary>
internal static partial class PaletteFxColorExtraction
{
    /// <summary>Every colour of <paramref name="colorFrames"/>, read from its bank-$8D colour word.</summary>
    /// <param name="bus">The cartridge the BGR555 words are read from, one by one.</param>
    /// <param name="colorFrames">The family's records and how many colours each writes.</param>
    /// <returns>Each record's colours, record after record.</returns>
    internal static RgbColor[][] ReadFrames(ISnesAddressSpace bus, PaletteFxColorFrames colorFrames) =>
        [.. Enumerable.Range(0, colorFrames.FrameCount).Select(frame => Enumerable.Range(0, colorFrames.ColorsPerFrame)
            .Select(color => RgbColor.FromWordIgnoringTopBit(RomDataReader.ReadWordFixedBank(bus,
                RoomFxBankSourceDefinitions.PaletteFx | PaletteFxRecordSources.ColorAddress(colorFrames.Color(frame, color)))))
            .ToArray())];
}
