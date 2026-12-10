using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Where each gameplay background set lies in the cartridge's background colours (#1464, #1512): the extractor's
/// private knowledge of the colour image a gameplay background sheet's colour groups are extracted from.
/// </summary>
internal static partial class BackgroundSetPositionDefinitions
{
    /// <summary>The background sets in the order the cartridge's colour image holds them, sixteen colours each.</summary>
    internal static readonly BackgroundSet[] InCartridgeOrder =
    [
        BackgroundSet.Hud,
        BackgroundSet.HudItemsAndEffects,
        BackgroundSet.DoorAndSandTiles,
        BackgroundSet.AnimatedLightTiles,
        BackgroundSet.MachineryTiles,
        BackgroundSet.BackgroundAndFloorTiles,
        BackgroundSet.BackdropAndStatueTiles,
        BackgroundSet.BackgroundBossTiles,
    ];
}
