namespace Rebirth.Values.Game;

/// <summary>One place on the way Mother Brain's baby takes to Samus.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MotherBrainBabyLegData
{
    /// <summary>How far across the room the place is, in pixels.</summary>
    public int X { get; set; }

    /// <summary>How far down the room the place is, in pixels.</summary>
    public int Y { get; set; }

    /// <summary>What turns it about when it strays out of view on the way there, in pixels an update.</summary>
    public Pixels Kick { get; set; }
}
