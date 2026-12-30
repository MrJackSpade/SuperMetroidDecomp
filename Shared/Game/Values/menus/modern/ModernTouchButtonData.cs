namespace Rebirth.Values.Game;

/// <summary>A button of the modern menus laid over the touch controls.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernTouchButtonData
{
    /// <summary>How tall it is.</summary>
    public int Tall { get; set; }

    /// <summary>The size its words are written at.</summary>
    public int Letters { get; set; }
}
