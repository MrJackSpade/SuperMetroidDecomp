namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>The acceleration each projectile takes by its direction.</summary>
internal static partial class SamusProjectileAccelerations
{
    /// <summary>
    /// The accelerations of a projectile moving in <paramref name="direction"/>, one of the ten firing directions.
    /// </summary>
    /// <param name="direction">The way it was fired; straight up and down have an entry for each facing.</param>
    internal static SamusDirectionAccelerations For(SamusProjectileDirection direction) =>
        SamusProjectileMotionDefinitions.Accelerations[direction];
}
