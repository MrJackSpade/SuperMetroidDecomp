namespace Rebirth.Values;

/// <summary>One pickup a drop table offers, and its chance.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DropData
{
    /// <summary>The pickup, by its data file.</summary>
    public string Pickup { get; set; } = "";

    /// <summary>Its chance, out of the table's whole.</summary>
    public int Chance { get; set; }
}
