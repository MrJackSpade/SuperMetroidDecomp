namespace Rebirth.Values.Game;

/// <summary>What the data file of a kraid nail gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class KraidNailValues : EnemyValues
{
    /// <summary>How many updates one that follows another waits before it sets off.</summary>
    public int LaunchDelay { get; set; } = 64;

    /// <summary>How far below Kraid's arm it sets off from, in pixels.</summary>
    public int BelowArm { get; set; } = 128;

    /// <summary>
    /// How far left of Kraid's place it sets off from beside the body, in pixels, before it is put on a block's edge.
    /// </summary>
    public int LaunchReach { get; set; } = 64;

    /// <summary>
    /// The left edge of Kraid's body that turns back one above every ledge, from Kraid's place, in pixels.
    /// </summary>
    public int PastLedgesLeft { get; set; }

    /// <summary>How fast it flies each way, in pixels an update.</summary>
    public int FlightSpeed { get; set; } = 1;

    /// <summary>One that starts from the far left waits there until the top spike is at or right of here, in the room's pixels.</summary>
    public int SpikePassedX { get; set; } = 256;

    /// <summary>
    /// The effect of the second death the cartridge gives one a blow of Samus's own body has killed while another is to
    /// follow it.
    /// </summary>
    public string SecondDeathEffect { get; set; } = "";
    /// <summary>The ledges of Kraid's body it can land on; at least one.</summary>
    public List<KraidLedgeData> Ledges { get; set; } = [];
}
