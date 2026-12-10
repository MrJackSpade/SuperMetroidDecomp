using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// The written key of each <see cref="BackgroundSet"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class BackgroundSetKeys
{
    /// <summary>Each BackgroundSet member's written key.</summary>
    internal static WrittenKeys<BackgroundSet> Written { get; } = new(new Dictionary<BackgroundSet, string>
    {
        [BackgroundSet.Hud] = "Hud",
        [BackgroundSet.HudItemsAndEffects] = "HudItemsAndEffects",
        [BackgroundSet.DoorAndSandTiles] = "TilesFirst",
        [BackgroundSet.AnimatedLightTiles] = "TilesSecond",
        [BackgroundSet.MachineryTiles] = "TilesThird",
        [BackgroundSet.BackgroundAndFloorTiles] = "TilesFourth",
        [BackgroundSet.BackdropAndStatueTiles] = "TilesFifth",
        [BackgroundSet.BackgroundBossTiles] = "TilesSixth",
    });
}
