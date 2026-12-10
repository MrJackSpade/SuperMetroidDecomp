namespace Rebirth.Values;

/// <summary>A card of the opening: letters typed one after another on the backdrop.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleCardData
{
    /// <summary>How many updates pass before its first letter.</summary>
    public int OpeningUpdates { get; set; }

    /// <summary>How long its last letter stays.</summary>
    public int HoldUpdates { get; set; }

    /// <summary>Its letters.</summary>
    public List<PlacedPictureData> Letters { get; set; } = [];
}
