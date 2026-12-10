namespace Rebirth.Values;

/// <summary>The HUD's timer.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudTimerData
{
    /// <summary>The pictures of its ten digits.</summary>
    public List<string> Digits { get; set; } = [];

    /// <summary>The picture of its label.</summary>
    public string Label { get; set; } = "";

    /// <summary>Where its label lies.</summary>
    public Point LabelAt { get; set; } = new();

    /// <summary>How far apart its digits lie.</summary>
    public int DigitSpacing { get; set; }

    /// <summary>Where its minutes lie.</summary>
    public Point MinutesAt { get; set; } = new();

    /// <summary>Where its seconds lie.</summary>
    public Point SecondsAt { get; set; } = new();

    /// <summary>Where its hundredths lie.</summary>
    public Point HundredthsAt { get; set; } = new();
}
