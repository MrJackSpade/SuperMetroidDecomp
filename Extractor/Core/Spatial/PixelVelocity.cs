namespace SuperMetroid.Core.Spatial;

/// <summary>
/// A two-dimensional velocity, acceleration or running displacement: each axis is one
/// <see cref="SignedEightEight"/> value, added to a <c>FixedPosition&lt;TSpace&gt;</c> after
/// promotion to a displacement (<c>ToDisplacement</c>), or summed update by update with its fractions kept.
/// </summary>
/// <typeparam name="TSpace">The coordinate space the velocity is measured in.</typeparam>
/// <param name="X">The horizontal part in pixels and 256ths of a pixel, negative leftward.</param>
/// <param name="Y">The vertical part in pixels and 256ths of a pixel, negative upward.</param>
public readonly partial record struct PixelVelocity<TSpace>(SignedEightEight X, SignedEightEight Y)
    where TSpace : ISpatialSpace
{
}
