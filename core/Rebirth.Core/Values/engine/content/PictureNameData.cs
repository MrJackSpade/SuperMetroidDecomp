namespace Rebirth.Values;

/// <summary>A name of a picture: the file that holds what it shows, how that is turned, and its size.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PictureNameData
{
    /// <summary>The id of the file, as sixteen hexadecimal digits.</summary>
    public string Id { get; set; } = "";

    /// <summary>The turn that makes what it shows from the file, as the number of its flags.</summary>
    public int Turn { get; set; }

    /// <summary>Its width and height in the game's pixels.</summary>
    public List<int> Size { get; set; } = [];
}
