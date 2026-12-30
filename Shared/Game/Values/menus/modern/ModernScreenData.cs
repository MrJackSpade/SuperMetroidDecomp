namespace Rebirth.Values.Game;

/// <summary>How a screen of the modern menus comes and goes, in updates, and how its sheet over a paused game stands.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernScreenData
{
    /// <summary>How many updates a page takes to come up and to go.</summary>
    public int Updates { get; set; }

    /// <summary>How many updates it takes to go dark as the game is left.</summary>
    public int EndUpdates { get; set; }

    /// <summary>How many updates it takes to go into a saved game, Zebes coming near.</summary>
    public int LandUpdates { get; set; }

    /// <summary>How many updates a sheet takes to drop from the display's top edge.</summary>
    public int DropUpdates { get; set; }

    /// <summary>How many updates a sheet takes to go back up.</summary>
    public int RiseUpdates { get; set; }

    /// <summary>How far a sheet stands in from the display's sides, in pixels: no further than the pause screen's own frame does.</summary>
    public float SheetSide { get; set; }

    /// <summary>How far a sheet stands in from the display's foot, in pixels: no further than the pause screen's own buttons do.</summary>
    public float SheetFoot { get; set; }
}
