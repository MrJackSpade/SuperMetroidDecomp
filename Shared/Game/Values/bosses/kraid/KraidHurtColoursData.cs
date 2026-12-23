namespace Rebirth.Values.Game;

/// <summary>Kraid's colours as he is hit in the mouth.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class KraidHurtColoursData
{
    /// <summary>The colours of his body.</summary>
    public ColourChangeData Body { get; set; } = new();

    /// <summary>The colours of his parts.</summary>
    public ColourChangeData Parts { get; set; } = new();
}
