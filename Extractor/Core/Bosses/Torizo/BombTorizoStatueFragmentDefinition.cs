namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// One physical fragment emitted when Bomb Torizo's statue hand breaks: its animation and place; every fragment falls alike
/// (<see cref="BombTorizoStatueFragmentDefinitions.InitialFallSpeed"/>, <c>BombTorizoStatueFragmentDefinitions.Acceleration</c>).
/// </summary>
/// <param name="Animation">The segment that shows this piece of the hand.</param>
/// <param name="Offset">Where it starts from the place the statue breaks at, in room pixels right and down.</param>
internal readonly partial record struct BombTorizoStatueFragmentDefinition(
    TorizoProjectileSegment Animation,
    Offset16<RoomPixels> Offset);
