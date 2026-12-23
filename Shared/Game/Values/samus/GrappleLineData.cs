namespace Rebirth.Values.Game;

/// <summary>The pictures of the grapple beam's line.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GrappleLineData
{
    /// <summary>How far apart its pictures lie.</summary>
    public int Spacing { get; set; }

    /// <summary>How many updates each picture is held.</summary>
    public int PictureUpdates { get; set; }

    /// <summary>How many updates the first picture is held.</summary>
    public int FirstPictureUpdates { get; set; }

    /// <summary>The ways the rope is shown.</summary>
    public List<GrappleRopeWayData> Rope { get; set; } = [];

    /// <summary>
    /// The way the rope is shown at each angle, by its place in the list of them from 0: 256 angles to a turn, clockwise from straight up.
    /// </summary>
    public List<int> RopeOfAngle { get; set; } = [];

    /// <summary>The pictures of its end.</summary>
    public List<string> End { get; set; } = [];

    /// <summary>How many updates each picture of its end is held.</summary>
    public int EndUpdates { get; set; }

    /// <summary>Where its pictures lie from its points, about which the rope's are turned.</summary>
    public Point Offset { get; set; } = new();
}
