namespace Rebirth.Values.Game;

/// <summary>What the data file of a glass tube gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GlassTubeValues : RoomObjectValues
{
    /// <summary>The picture of it whole.</summary>
    [Rebirth.Json.JsonName("intact")]
    public string IntactPicture { get; set; } = "";

    /// <summary>The picture of it cracking.</summary>
    [Rebirth.Json.JsonName("cracking")]
    public string CrackingPicture { get; set; } = "";

    /// <summary>The picture of it burst.</summary>
    [Rebirth.Json.JsonName("shattered")]
    public string ShatteredPicture { get; set; } = "";

    /// <summary>The effect of the crack, by the data file of its timeline.</summary>
    [Rebirth.Json.JsonName("crack")]
    public string CrackEffect { get; set; } = "";

    /// <summary>The effects of the shards the crack flies apart in to the left, from the top one down, by the data files of their timelines. Each starts with the crack.</summary>
    public List<string> FlyingShards { get; set; } = [];

    /// <summary>The effects of the shards it flies apart in to the right, which show the pictures of those to the left and are drawn mirrored about the crack.</summary>
    public List<string> MirroredFlyingShards { get; set; } = [];

    /// <summary>The timeline of a bubble of the air let out, by its data file.</summary>
    [Rebirth.Json.JsonName("bubble")]
    public string BubbleTimeline { get; set; } = "";

    /// <summary>The terrain patch that opens it.</summary>
    public string OpenPatch { get; set; } = "";

    /// <summary>The sound of it bursting, by name.</summary>
    public string BreakSound { get; set; } = "";

    /// <summary>The sound of a shot that does nothing to it.</summary>
    public string DudSound { get; set; } = "";
    /// <summary>The timelines of its shards, one for each.</summary>
    public List<string> Shards { get; set; } = [];
}
