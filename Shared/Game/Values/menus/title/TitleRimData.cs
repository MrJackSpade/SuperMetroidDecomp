namespace Rebirth.Values.Game;

/// <summary>The colour of the larva's rim in the lit title, each part from 0 to 1.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TitleRimData
{
    /// <summary>How red it is.</summary>
    public float Red { get; set; }

    /// <summary>How green it is.</summary>
    public float Green { get; set; }

    /// <summary>How blue it is.</summary>
    public float Blue { get; set; }

    /// <summary>How much of it shows while the larva is unlit.</summary>
    public float Shown { get; set; }
}
