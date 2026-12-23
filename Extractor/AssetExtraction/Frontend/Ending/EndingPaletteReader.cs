using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core;
using System.Buffers.Binary;
using System.Collections.Immutable;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// Decodes the ending's colours from the cartridge (#1544), which the extractor pre-colours the ending's sheets in and takes
/// each scene's backdrop from. Nothing installs them as a colour table: the game draws the pre-coloured sheets and shows
/// the extracted backdrops.
/// </summary>
internal static partial class EndingPaletteReader
{
    /// <summary>Decodes all seven ending colour resources, recognising the logo's calculated crossfade.</summary>
    /// <param name="bus">Cartridge import source for the colour words and the logo crossfade's pointer-selected backward copies.</param>
    /// <exception cref="InvalidDataException">A colour has an unrepresentable high bit.</exception>
    internal static EndingPaletteSet Read(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        EndingPalette credits = ReadOne(bus, EndingPaletteId.Credits);
        return new EndingPaletteSet(ReadOne(bus, EndingPaletteId.Escape), PostCreditsOver(credits, ReadOne(bus, EndingPaletteId.PostCredits)),
            credits, ReadOne(bus, EndingPaletteId.Explosion), ReadOne(bus, EndingPaletteId.FinalGunship),
            ReadOne(bus, EndingPaletteId.LogoInitial), ReadOne(bus, EndingPaletteId.LogoCrossfade));
    }

    /// <summary>
    /// The screen's colours once the post-credits colours are loaded over the credits': $8B:F6FE copies them from colour
    /// <see cref="EndingPaletteSources.PostCreditsFirstLoadedColour"/> on, so the colours before it, the backdrop's and the
    /// credits' white letters', stay the credits' (#4307), where the post-credits resource holds white for them all.
    /// </summary>
    /// <param name="credits">The credits' colours, a whole screen's.</param>
    /// <param name="postCredits">The post-credits resource as stored, a whole screen's.</param>
    private static EndingPalette PostCreditsOver(EndingPalette credits, EndingPalette postCredits)
    {
        ImmutableArray<RgbColor> kept = credits.RequireScreen(), loaded = postCredits.RequireScreen();
        return EndingPaletteResources.FromScreen([.. kept.Take(EndingPaletteSources.PostCreditsFirstLoadedColour),
            .. loaded.Skip(EndingPaletteSources.PostCreditsFirstLoadedColour)]);
    }

    /// <summary>Decodes resource <paramref name="id"/>: a whole screen's, a run's or the logo crossfade's colours.</summary>
    /// <param name="bus">The cartridge the resource's colour words are read from.</param>
    /// <param name="id">The resource, whose definition says how many colours it has and of what kind it is.</param>
    /// <exception cref="InvalidDataException">A colour has an unrepresentable high bit.</exception>
    private static EndingPalette ReadOne(ISnesAddressSpace bus, EndingPaletteId id)
    {
        EndingPaletteDefinition definition = Ensure.Listed(EndingPaletteDefinitions.Palettes, id);
        int count = definition.ColorCount;
        byte[] native = ReadNativePalette(bus, id, count);
        var colours = new RgbColor[count];
        for (int index = 0; index < count; index++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(native.AsSpan(index * sizeof(ushort)));
            if (!RgbColor.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException($"Ending {id} palette color {index} has an unrepresentable high bit.");
            colours[index] = RgbColor.FromWord(checked((ushort)word));
        }
        return definition.Kind switch
        {
            EndingPaletteKind.WholeScreen => EndingPaletteResources.FromScreen(colours),
            EndingPaletteKind.Run => EndingPaletteResources.FromRun(colours),
            EndingPaletteKind.LogoCrossfade => EndingPaletteResources.FromCrossfade(EndingLogoCrossfadeImage.Decode(colours)),
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, $"Undefined {nameof(EndingPaletteKind)} {definition.Kind}."),
        };
    }

    /// <summary>The native colour words of resource <paramref name="id"/>, <paramref name="count"/> colours: the crossfade's in its destination order, any other resource's as stored.</summary>
    /// <param name="bus">The cartridge the words are copied from.</param>
    /// <param name="id">Which of the seven ending colour resources; only the crossfade is gathered from several places.</param>
    /// <param name="count">How many colours, two bytes each.</param>
    internal static byte[] ReadNativePalette(ISnesAddressSpace bus, EndingPaletteId id, int count) =>
        Ensure.Listed(EndingPaletteDefinitions.Palettes, id).Kind == EndingPaletteKind.LogoCrossfade
            ? ReadNativeCrossfade(bus, count)
            : RomDataReader.ReadFixedBank(bus, EndingPaletteSources.Source(id), count * sizeof(ushort));

    /// <summary>
    /// $8B:E58A copies each logo fade palette backwards from its selected $8C pointer.
    /// Flatten the native destination order as [step][BG or OBJ palette][color], keeping the
    /// pointer table and copy direction in code.
    /// </summary>
    /// <param name="bus">The cartridge, whose bank $8C holds the fade's palettes.</param>
    /// <param name="count">The colours of the whole crossfade, which sizes the result.</param>
    /// <returns>The BGR555 colour words, the low byte of each first.</returns>
    private static byte[] ReadNativeCrossfade(ISnesAddressSpace bus, int count)
    {
        var native = new byte[count * sizeof(ushort)];
        for (int step = 0; step < EndingLogoDefinitions.CrossfadeSteps; step++)
        for (int palette = 0; palette < EndingPaletteSources.CrossfadeLayers.Count; palette++)
        for (int color = 0; color < EndingLogoCrossfadeColours.ColoursPerLayer; color++)
        {
            SnesAddress source = EndingPaletteSources.LogoCrossfadeSource(step, EndingPaletteSources.CrossfadeLayers[palette])
                .AddWithinBank(-(15 - color) * sizeof(ushort));
            int index = EndingLogoCrossfadeImage.Position(step, EndingPaletteSources.CrossfadeLayers[palette], color);
            BinaryPrimitives.WriteUInt16LittleEndian(
                native.AsSpan(index * sizeof(ushort)),
                RomDataReader.ReadWordFixedBank(bus,
                    CartridgeBankWindow.At(EndingSourceDefinitions.LogoPaletteBank, source.Offset)));
        }
        return native;
    }
}
