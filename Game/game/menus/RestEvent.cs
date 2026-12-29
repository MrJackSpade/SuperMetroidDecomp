namespace Game.Menus;

/// <summary>A happening at rest, of a <paramref name="Kind"/>, starting <paramref name="Start"/> seconds from the entrance's start.</summary>
/// <param name="Kind">What happens.</param>
/// <param name="Start">On the entrance's clock, not the rest's.</param>
public readonly record struct RestEvent(RestEventKind Kind, double Start);
