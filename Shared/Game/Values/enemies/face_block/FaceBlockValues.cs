namespace Rebirth.Values.Game;

/// <summary>What the data file of a face block gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class FaceBlockValues : EnemyValues
{
    /// <summary>
    /// The equipment the world must have given Samus for it to wake: not what she carried over from another.
    /// </summary>
    public string WakesWith { get; set; } = "";

    /// <summary>How many updates each level of its glow lasts.</summary>
    public int GlowUpdates { get; set; } = 16;
    /// <summary>The levels of its glow, in order; at least one.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];

    /// <summary>How strongly its light falls about it at the glow's brightest level.</summary>
    public float LightStrength { get; set; } = 2.4f;

    /// <summary>
    /// How strongly its glowing pixels shine on its surface at the glow's brightest level, the world's dark undone, as a
    /// space pirate's eyes shine.
    /// </summary>
    public float ShineStrength { get; set; } = 1.1f;

    /// <summary>How far its light's softened shape is spread past its own size.</summary>
    public float LightReach { get; set; } = 2;
}
