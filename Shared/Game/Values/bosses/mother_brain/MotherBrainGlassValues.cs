namespace Rebirth.Values.Game;

/// <summary>What the data file of a mother brain glass gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MotherBrainGlassValues : EnemyValues
{
    /// <summary>How far below its place shards fly from, in pixels.</summary>
    public int ShardDrop { get; set; } = 32;

    /// <summary>The sound of a pane bursting, by name.</summary>
    public string ShatterSound { get; set; } = "";

    /// <summary>How many updates pass between the two throws of shards of one burst.</summary>
    public int BurstUpdates { get; set; } = 4;

    /// <summary>How many updates the shattered tank shows before the glass is gone for good.</summary>
    public int ShatterUpdates { get; set; } = 48;

    /// <summary>How many arcs of the turn it has a shard's shot for.</summary>
    public int ShardArcs { get; set; } = 16;
    /// <summary>The stages of its breaking, in order; the last of them bursts.</summary>
    public List<GlassStageData> Stages { get; set; } = [];

    /// <summary>The most speed across a shard is thrown with, in 256ths of a pixel an update.</summary>
    public int ShardAcrossSpeed { get; set; } = 256;

    /// <summary>The most speed up or down a shard is thrown with, in 256ths of a pixel an update.</summary>
    public int ShardDownSpeed { get; set; } = 1024;

    /// <summary>How far left of and above the place it is thrown from a shard may start, in pixels: chance moves it right and down from there.</summary>
    public int ShardScatter { get; set; } = 8;
}
