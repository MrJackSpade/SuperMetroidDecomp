namespace Rebirth.Values.Game;

/// <summary>One way Zebes is looked at behind the modern menus.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernSceneViewData
{
    /// <summary>Where it stands, in from the right edge and down, and how large, each in ninetieths of the display's height.</summary>
    public List<double> Place { get; set; } = [];

    /// <summary>Where its sun is: across, down and toward the player.</summary>
    public List<double> Sun { get; set; } = [];

    /// <summary>How far it leans.</summary>
    public double Lean { get; set; }
}
