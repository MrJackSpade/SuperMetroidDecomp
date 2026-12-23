namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// One spread bomb's fuse and launch velocity, in pixels per update: its horizontal velocity, negative leftward, and its
/// vertical velocity, negative upward, before any held-Down bonus (<c>SamusBombSpreadLaunches.Launch</c>).
/// </summary>
/// <param name="FuseTimer">The bomb's fuse, the time from its release to its explosion.</param>
/// <param name="HorizontalVelocity">Its horizontal speed as it leaves her, negative leftward.</param>
/// <param name="VerticalVelocity">Its vertical speed as it leaves her, negative upward, without the held-Down bonus.</param>
internal readonly partial record struct BombSpreadLaunchDefinition(
    int FuseTimer, SignedSixteenSixteen HorizontalVelocity, SignedSixteenSixteen VerticalVelocity);
