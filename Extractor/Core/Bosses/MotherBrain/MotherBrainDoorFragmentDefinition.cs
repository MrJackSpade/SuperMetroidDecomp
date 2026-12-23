namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>Where one exploded escape-door fragment spawns and how fast it flies.</summary>
/// <param name="Offset">Where it starts from the door's own place, in room pixels right and down.</param>
/// <param name="Velocity">How far it flies right and down each update, in pixels and 256ths, as it starts.</param>
public readonly partial record struct MotherBrainDoorFragmentDefinition(
    Offset16<RoomPixels> Offset,
    PixelVelocity<RoomPixels> Velocity);
