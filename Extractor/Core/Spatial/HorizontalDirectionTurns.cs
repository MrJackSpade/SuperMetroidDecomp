namespace SuperMetroid.Core.Spatial;

/// <summary>Turning a horizontal direction around (#2277).</summary>
public static partial class HorizontalDirectionTurns
{
    /// <summary>The direction opposite <paramref name="direction"/>: left for right and right for left.</summary>
    /// <param name="direction">The direction turned around; anything but left gives left.</param>
    public static HorizontalDirection Reversed(this HorizontalDirection direction) =>
        direction == HorizontalDirection.Left ? HorizontalDirection.Right : HorizontalDirection.Left;
}
