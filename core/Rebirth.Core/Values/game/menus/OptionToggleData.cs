namespace Rebirth.Values;

/// <summary>A special setting's toggle, as it shows on and off.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionToggleData
{
    /// <summary>It on.</summary>
    public PlacedPictureData On { get; set; } = new();

    /// <summary>It off.</summary>
    public PlacedPictureData Off { get; set; } = new();
}
