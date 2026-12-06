namespace Game.Tools;

/// <summary>
/// How the game the recorder plays is drawn: with the lights or without them (ENABLE LIGHTS), and with the 3D effects
/// or without them (3D EFFECTS), so that the same play can be shown in each look the player can choose.
/// </summary>
public sealed record RecordedLook(bool Lights, bool Effects3D);
