namespace Rebirth.Values.Game;

/// <summary>Where the pictures of the charge flare's sparks facing right lie, for some beams.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FlareSparksData
{
    /// <summary>The folder of the pictures.</summary>
    public string Folder { get; set; } = "";

    /// <summary>How far across they lie.</summary>
    public int X { get; set; }

    /// <summary>How far down they lie.</summary>
    public int Y { get; set; }
}
