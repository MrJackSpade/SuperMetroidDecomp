namespace Rebirth.Values.Game;

/// <summary>What the data file of a chozo statue gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ChozoStatueValues : EnemyValues
{
    /// <summary>
    /// The terrain patch that clears its hand, which what it tells lays as it wakes, and as its room is set up where its
    /// work was done before. Empty for a statue whose hand pulls no plug.
    /// </summary>
    public string HandPatch { get; set; } = "";

    /// <summary>
    /// The terrain patches of what its feet break through, one for each block that can be: this name, "_", the block's
    /// column, "_" and its row. A foot that comes down in a block with no such patch breaks nothing; where there is one,
    /// what it tells lays it. Empty for none.
    /// </summary>
    public string PlugPatches { get; set; } = "";

    /// <summary>How far below its middle its feet come down, in pixels.</summary>
    public int FootstepDepth { get; set; } = 28;

    /// <summary>The effect of a foot breaking through, by the data file of its timeline.</summary>
    public string FootstepEffect { get; set; } = "";

    /// <summary>The effect of a plug breaking up where it was, by the data file of its timeline.</summary>
    public string PlugCrumble { get; set; } = "";

    /// <summary>How many updates after it is told to that the liquid starts to go down.</summary>
    public int LoweringDelay { get; set; } = 32;
    /// <summary>Where the item in its hand is plugged, from its place; none for a statue with no plug.</summary>
    public Point? HandPlug { get; set; }

    /// <summary>The box its footsteps throw dust about in; none for a statue that does not walk.</summary>
    public ChozoFootstepScatterData? FootstepScatter { get; set; }
}
