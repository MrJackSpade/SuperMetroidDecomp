namespace Rebirth.Values.Game;

/// <summary>The turn of a cannon a draw of Draygon's choice of cannon stands for.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonCannonTurnData
{
    /// <summary>The cannon, by name.</summary>
    public string Cannon { get; set; } = "";

    /// <summary>How far across the room the cannon's shot appears, in pixels.</summary>
    public int X { get; set; }

    /// <summary>How far down the room the cannon's shot appears, in pixels.</summary>
    public int Y { get; set; }
}
