namespace Rebirth.Values.Game;

/// <summary>Something the controls can be armed with: what a shot with it armed fires.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class HandItemData
{
    /// <summary>The intent that uses it, by name: what its own button gives, and what the shot is with it armed. An item with none cannot be used.</summary>
    public string? UsedBy { get; set; }

    /// <summary>The weapon fired with it armed; empty for none, and the beam when not given.</summary>
    public string? Fires { get; set; }

    /// <summary>The weapon laid with it armed in the morph ball; empty for none, and the bomb when not given.</summary>
    public string? FiresInBall { get; set; }
}
