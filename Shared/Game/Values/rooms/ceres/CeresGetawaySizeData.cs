namespace Rebirth.Values.Game;

/// <summary>One stretch of the size the floor is shown at as Ridley flies off, in 256ths of a floor pixel to each screen pixel.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CeresGetawaySizeData
{
    /// <summary>The size the stretch starts at.</summary>
    public int From { get; set; }

    /// <summary>How much the size loses each update of the stretch.</summary>
    public int LostEachUpdate { get; set; }

    /// <summary>How many updates the stretch lasts.</summary>
    public int Updates { get; set; }
}
