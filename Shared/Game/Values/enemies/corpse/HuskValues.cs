namespace Rebirth.Values.Game;

/// <summary>What the data file of a husk the giant Metroid has drained gives it, whatever it was.</summary>
[Engine.Json.JsonSerializable]
public partial class HuskValues : EnemyValues
{
    /// <summary>How many rows of it there are to crumble: the height of its picture.</summary>
    public int Rows { get; set; } = 16;

    /// <summary>How many updates after Samus comes to rest against it that it starts to crumble.</summary>
    public int DisturbedUpdates { get; set; } = 16;

    /// <summary>The effect of the dust it crumbles into, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The sound of it crumbling, by name.</summary>
    public string DustSound { get; set; } = "";
}
