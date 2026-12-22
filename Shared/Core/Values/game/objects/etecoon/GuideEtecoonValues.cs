namespace Rebirth.Values;

/// <summary>What the data file of the guide etecoon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GuideEtecoonValues : EtecoonValues
{
    /// <summary>The colours of the etecoons' pictures it is shown in others, each as six hexadecimal digits, with what it is shown in.</summary>
    public Dictionary<string, string> Colours { get; set; } = [];
}
