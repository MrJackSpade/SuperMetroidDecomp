namespace Rebirth.Values.Game;

/// <summary>What the data file of a gate's switch gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GateSwitchValues : BarrierValues
{
    /// <summary>What sets off a switch of each colour, and what is heard as it turns a hit away, by the colour's name ("blue").</summary>
    public Dictionary<string, GateSwitchColourData> Colours { get; set; } = [];
}
