namespace Rebirth.Values.Game;

/// <summary>One way the rope of the grapple beam's line is shown, by how the line lies.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GrappleRopeWayData
{
    /// <summary>Its pictures, in the order they are gone through, which other ways may show turned otherwise.</summary>
    public List<string> Pictures { get; set; } = [];

    /// <summary>The turn they are shown by, as the number of its flags; 0 as they lie.</summary>
    public int Turn { get; set; }
}
