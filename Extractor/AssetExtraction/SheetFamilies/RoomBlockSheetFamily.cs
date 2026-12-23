using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Hud;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// The pre-coloured room artwork (#1392, #1466): each tileset's blocks, each library background's image with the cells of it
/// that change, the pictures written over the rooms, each tileset's message boxes, and the turning floor of each tileset whose
/// rooms show one (#1467, #1649).
/// </summary>
public static partial class RoomBlockSheetFamily
{
    /// <summary>
    /// Every tileset's block sheet and background image composed, what the Godot game's pictures are written from.
    /// </summary>
    /// <param name="Backgrounds">The blocks of each background that change, with what they change with.</param>
    /// <param name="BackgroundPalettes">The background palette, 0 to 7, that colours each 8x8 tile of each background, row by row.</param>
    /// <param name="Sheets">The sheets.</param>
    internal sealed partial record ComposedFamily(IReadOnlyDictionary<string, IReadOnlyList<RoomBackgroundCell>> Backgrounds,
        IReadOnlyDictionary<string, IReadOnlyList<int>> BackgroundPalettes, IReadOnlyList<NamedConvertedSheet> Sheets);

    /// <summary>Composes every tileset's block sheet and background image from the cartridge's decoded parts.</summary>
    /// <param name="cartridge">The decoded parts, whose room artwork is composed for the blocks its room block inventory lists.</param>
    internal static ComposedFamily Compose(DecodedCartridge cartridge)
    {
        RoomSheetComposition composition = RoomBlockSheetComposer.Compose(RoomBlockSheetInputs.Load(cartridge), cartridge.RoomBlockInventory);
        return new ComposedFamily(composition.Backgrounds.ToDictionary(entry => entry.Key, entry => entry.Value.Cells, StringComparer.Ordinal),
            composition.Backgrounds.ToDictionary(entry => entry.Key, entry => entry.Value.TilePalettes, StringComparer.Ordinal), ConvertedSheetFamily.Convert([
            .. composition.BlockSheets.Select(entry => new NamedComposedSheet(RoomBlockSheet.NameOf(entry.Key), entry.Value)),
            .. composition.Backgrounds.Select(entry => new NamedComposedSheet(entry.Key, entry.Value.Sheet)),
            .. WrittenSheets(composition).Select(written => new NamedComposedSheet(WrittenPictureSheet.NameOf(written.Layer, written.Tileset), written.Sheet)),
            .. composition.MessageBoxes.Select(entry => new NamedComposedSheet(MessageBoxSheet.NameOf(entry.Key), entry.Value)),
            .. composition.Floors.Select(entry => new NamedComposedSheet(RoomFloorSheet.NameOf(entry.Key), entry.Value)),
        ]));
    }

    /// <summary>The sheets of pictures written over a room's blocks: each tileset's, then each room effect's.</summary>
    /// <param name="composition">The composed room artwork, whose written pictures and room effects are joined.</param>
    internal static ComposedWrittenPictureSheet[] WrittenSheets(RoomSheetComposition composition) =>
        [.. composition.Written.Values, .. composition.RoomEffects.Values];
}
