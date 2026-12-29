namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The names of the pictures behind the rooms. A picture is named for the old game's background it is, or for the level
/// that draws it, with <c>level_</c> before the level's name. Where several of those are one picture, pixel for pixel
/// and with the same maps beside it, in every set of graphics that shows them, there is one picture, named here for what
/// it shows and not for any one of the rooms that show it (#5571). The writers hold every background and level given one
/// name to one picture, and fail where one shows another.
/// </summary>
internal static partial class EngineBackdropNames
{
    /// <summary>The ribbed columns behind the rooms of the stations: the save rooms, the map rooms and the refills, in each set's own colours.</summary>
    private const string StationColumns = "station_columns";

    /// <summary>Green rock with red light among it toward the bottom, behind the Cathedral and its entrance.</summary>
    private const string RocksRedBelow = "norfair_green_rocks_red_below";

    /// <summary>The sand's one colour, behind the two falls of sand under the Aqueduct.</summary>
    private const string FallingSand = "maridia_falling_sand";

    /// <summary>The panels and lights behind the elevators down from Crateria.</summary>
    private const string ElevatorPanels = "crateria_elevator";

    /// <summary>The sky down to the ocean's water, which drifts in bands, behind both oceans and the way to the Bowling Alley.</summary>
    private const string OceanSky = "scrolling_sky_ocean";

    /// <summary>The name of each picture several backgrounds or levels show, by the name each of them would have of its own.</summary>
    internal static IReadOnlyDictionary<string, string> Shared { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["level_energy_refill_room_door_on_left"] = StationColumns,
        ["level_energy_refill_room_door_on_right"] = StationColumns,
        ["level_maridia_missile_refill"] = StationColumns,
        ["level_upper_norfair_refill"] = StationColumns,
        ["level_green_brinstar_missile_refill"] = StationColumns,
        ["level_kraid_refill"] = StationColumns,
        ["level_tourian_recharge"] = StationColumns,
        ["level_map_station_room_door_on_left"] = StationColumns,
        ["level_map_station_room_door_on_right"] = StationColumns,
        ["level_save_room_door_on_left"] = StationColumns,
        ["level_save_room_door_on_right"] = StationColumns,
        ["level_save_room_doors_on_both_sides"] = StationColumns,
        ["level_cathedral"] = RocksRedBelow,
        ["level_cathedral_entrance"] = RocksRedBelow,
        ["level_east_aqueduct_quicksand"] = FallingSand,
        ["level_west_aqueduct_quicksand"] = FallingSand,
        ["level_elevator_to_blue_brinstar"] = ElevatorPanels,
        ["level_green_brinstar_elevator"] = ElevatorPanels,
        ["scrolling_sky_east_ocean"] = OceanSky,
        ["scrolling_sky_west_ocean"] = OceanSky,
        ["scrolling_sky_pre_bowling"] = OceanSky,

        // One room each, whose two levels, before and after what happens in it, draw one picture.
        ["level_glass_tunnel_default"] = "level_glass_tunnel",
        ["level_glass_tunnel_when_maridia_noob_tube_broken"] = "level_glass_tunnel",
        ["level_shaktool_default"] = "level_shaktool",
        ["level_shaktool_when_shaktool_cleared_path"] = "level_shaktool",
    };

    /// <summary>The name of the picture an old background or a level shows: its own, or the one of a picture others show too.</summary>
    /// <param name="own">The name it has of its own, as a file's name: the background's, or the level's after <c>level_</c>.</param>
    internal static string Of(string own) => Shared.GetValueOrDefault(own, own);

    /// <summary>
    /// Whether two maps of regions tell the same pixels apart; none, or one of the first region alone, which is not
    /// written, tells nothing apart.
    /// </summary>
    /// <param name="one">The region of each pixel of a picture, or null where it has none.</param>
    /// <param name="other">Another's, of a picture of the same size.</param>
    internal static bool SameRegions(int[]? one, int[]? other) => one is null || other is null
        ? (one ?? other ?? []).All(region => region == 0)
        : one.AsSpan().SequenceEqual(other);
}
