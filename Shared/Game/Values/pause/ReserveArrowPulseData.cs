namespace Rebirth.Values.Game;

/// <summary>The pulsing arrow of Samus's reserves.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ReserveArrowPulseData : PlacedPicturesData
{
    /// <summary>How many updates each picture shows.</summary>
    public int UpdatesEach { get; set; }
}
