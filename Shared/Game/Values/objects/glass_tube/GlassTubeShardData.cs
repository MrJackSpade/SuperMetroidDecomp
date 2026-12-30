namespace Rebirth.Values.Game;

/// <summary>How one shard of the glass tube flies as the tube bursts.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class GlassTubeShardData
{
    /// <summary>Where it starts, from the crack, in pixels.</summary>
    public Point From { get; set; } = new();

    /// <summary>How it flies, in pixels an update.</summary>
    public FinePoint Speed { get; set; } = new();

    /// <summary>
    /// Twice the column of the room it is mirrored across, counted along the edges between the room's pixels; left out
    /// for one shown at its own column alone.
    /// </summary>
    public int? MirrorSpan { get; set; }
}
