namespace Rebirth.Values.Game;

/// <summary>
/// The pace of the passage through every door: how far its scroll moves the view an update, and how many parts its fades
/// out and in change the colours in. What it plays as is the cartridge's, at whatever pace this gives.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class DoorPassageData
{
    /// <summary>
    /// How far the view moves on each update of the scroll, in pixels: the cartridge's 4 ($80:AE9D). It divides 32, so
    /// that the scroll's steps fill a screen across and the play area down. The scroll takes as many updates as that
    /// many steps make, and Samus is carried through the doorway that much faster, each door's own step being written
    /// for the cartridge's 4.
    /// </summary>
    public int ScrollStep { get; set; } = 4;

    /// <summary>
    /// The parts a door's fade out and its fade in change the colours in: the cartridge's 12 ($82:D962). A fade takes a
    /// step an update through its parts and one more, and completes on the update after.
    /// </summary>
    public int FadeParts { get; set; } = 12;

    /// <summary>The cartridge's move of the view on each update of the scroll, in pixels, which each door's step for Samus is written for.</summary>
    public int CartridgeViewStep { get; set; } = 4;

    /// <summary>How many updates an elevator going down rides on before its door's passage begins.</summary>
    public int ElevatorDownWaitUpdates { get; set; } = 48;

    /// <summary>How many updates pass while the next room is taken to be setting up.</summary>
    public int SetupWaitUpdates { get; set; } = 2;

    /// <summary>How far down the scroll carries the view through a door up or down, in pixels: the play area's height below the HUD.</summary>
    public int ScrollDown { get; set; } = 224;

    /// <summary>How far below the next room's screen an upward door's scroll leaves the view, in pixels.</summary>
    public int UpwardViewSnap { get; set; } = 32;
}
