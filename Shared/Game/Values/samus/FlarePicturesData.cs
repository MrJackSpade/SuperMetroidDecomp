namespace Rebirth.Values.Game;

/// <summary>Where the pictures of the charge flare of some beams lie.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FlarePicturesData
{
    /// <summary>The folder of the pictures of its glow and of its sparks facing left, which are in the beams' colours.</summary>
    public string Folder { get; set; } = "";

    /// <summary>How far across they lie.</summary>
    public int X { get; set; }

    /// <summary>How far down they lie.</summary>
    public int Y { get; set; }

    /// <summary>Where the pictures of its sparks facing right lie, which are in the same colours whatever the beams.</summary>
    public FlareSparksData SparksRight { get; set; } = new();
}
