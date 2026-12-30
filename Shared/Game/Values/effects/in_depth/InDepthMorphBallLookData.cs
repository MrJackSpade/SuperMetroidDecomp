namespace Rebirth.Values.Game;

/// <summary>The colours of one of the Morph Ball's looks, each written as a picture's colour is, "#" and six figures.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthMorphBallLookData
{
    /// <summary>The shell's colour at its edge.</summary>
    public string Rim { get; set; } = "";

    /// <summary>The shell's colour just within its rim.</summary>
    public string Band { get; set; } = "";

    /// <summary>The core's colour, and that of the light it throws.</summary>
    public string Core { get; set; } = "";
}
