namespace Rebirth.Values;

/// <summary>What the data file of a room object gives it.</summary>
[Rebirth.Json.JsonSerializable]
public partial class RoomObjectValues
{
    /// <summary>The sizes of its colliders, each by its name; as its scene sizes them when not given.</summary>
    public Dictionary<string, Box>? Colliders { get; set; }

    /// <summary>Where its pictures lie from its place.</summary>
    public Point? PictureOffset { get; set; }
    /// <summary>Its timelines, each by its name.</summary>
    public Dictionary<string, TimelineData>? Timelines { get; set; }
}
