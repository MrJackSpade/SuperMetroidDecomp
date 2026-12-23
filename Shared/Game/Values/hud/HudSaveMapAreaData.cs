namespace Rebirth.Values.Game;

/// <summary>Where an area's map lies among the others' on the planet of the map of a saved game shown in the style of the HUD, in cells: about where the ways between them meet, moved apart so that none lies over another.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudSaveMapAreaData
{
    /// <summary>The column the map's first lies in.</summary>
    public int X { get; set; }

    /// <summary>The row the map's first lies in.</summary>
    public int Y { get; set; }

    /// <summary>The column the middle of the area's name lies in.</summary>
    public int NameX { get; set; }

    /// <summary>The row the top of the area's name lies in.</summary>
    public int NameY { get; set; }
}
