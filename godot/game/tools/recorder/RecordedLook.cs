namespace Game.Tools;

/// <summary>
/// How a game the recorder plays with no one at it is drawn: with the lights or without them (ENABLE LIGHTS), and with
/// the 3D effects or without them (3D EFFECTS), so that one demo can be shown in each look the player can choose.
/// </summary>
public sealed record RecordedLook(bool Lights, bool Effects3D);
