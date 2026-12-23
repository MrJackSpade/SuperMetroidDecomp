namespace SuperMetroid.Core.Enemies.Yard;

/// <summary>Facing-specific animations extracted while a Yard is airborne.</summary>
/// <param name="VisibleAnimation">The tumbling shell, shown while it flies.</param>
/// <param name="HidingAnimation">The closed shell on the floor, facing the same way, that it lands in.</param>
internal readonly partial record struct YardAirborneAnimationDefinition(
    YardSegment VisibleAnimation,
    YardSegment HidingAnimation);
