namespace Rebirth.Values.Game;

/// <summary>What the data file of a glass tube gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class GlassTubeValues : RoomObjectValues
{
    /// <summary>The picture of it whole.</summary>
    [Engine.Json.JsonName("intact")]
    public string IntactPicture { get; set; } = "";

    /// <summary>The picture of it cracking.</summary>
    [Engine.Json.JsonName("cracking")]
    public string CrackingPicture { get; set; } = "";

    /// <summary>The picture of it burst.</summary>
    [Engine.Json.JsonName("shattered")]
    public string ShatteredPicture { get; set; } = "";

    /// <summary>The effect of the crack, by the data file of its timeline.</summary>
    [Engine.Json.JsonName("crack")]
    public string CrackEffect { get; set; } = "";

    /// <summary>The effects of the shards the crack flies apart in to the left, from the top one down, by the data files of their timelines. Each starts with the crack.</summary>
    public List<string> FlyingShards { get; set; } = [];

    /// <summary>The effects of the shards it flies apart in to the right, which show the pictures of those to the left and are drawn mirrored about the crack.</summary>
    public List<string> MirroredFlyingShards { get; set; } = [];

    /// <summary>The timeline of a bubble of the air let out, by its data file.</summary>
    [Engine.Json.JsonName("bubble")]
    public string BubbleTimeline { get; set; } = "";

    /// <summary>The terrain patch that opens it.</summary>
    public string OpenPatch { get; set; } = "";

    /// <summary>The sound of it bursting, by name.</summary>
    public string BreakSound { get; set; } = "";

    /// <summary>The sound of a shot that does nothing to it.</summary>
    public string DudSound { get; set; } = "";
    /// <summary>The timelines of its shards, one for each.</summary>
    public List<string> Shards { get; set; } = [];

    /// <summary>Where the crack starts, from where the tube stands, in pixels.</summary>
    public Point CrackAt { get; set; } = new();

    /// <summary>How each of its shards flies from the crack, in the order of their timelines.</summary>
    public List<GlassTubeShardData> ShardFlights { get; set; } = [];

    /// <summary>Where each bubble starts, from where the tube stands.</summary>
    public List<Point> Bubbles { get; set; } = [];

    /// <summary>How fast a bubble rises, the whole of its life, in pixels an update.</summary>
    public FinePoint BubbleSpeed { get; set; } = new();

    /// <summary>How fast a shard sinks once it sways, in pixels an update.</summary>
    public Pixels ShardSinkSpeed { get; set; }

    /// <summary>How many steps of a turn a shard's sway goes round each update.</summary>
    public int ShardSwaySteps { get; set; }

    /// <summary>How many steps of a turn a bubble's sway goes round each update.</summary>
    public int BubbleSwaySteps { get; set; }

    /// <summary>How long the burst tube stays before it is done and the water is in, in updates.</summary>
    public int ShatteredUpdates { get; set; }

    /// <summary>How far below the top of the view a shard is taken away, in pixels.</summary>
    public int ShardGoneBelowView { get; set; }
}
