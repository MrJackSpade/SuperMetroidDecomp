using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Enemies.Bang;

/// <summary>How a Bang gathers speed, waits, aims again and is knocked away by a shot ($A3:BCA5 to $A3:BF37).</summary>
internal static partial class BangMovementDefinitions
{
    /// <summary>How much each gain or loss of speed itself changes by: 22 parts in 256 of a pixel.</summary>
    internal static readonly SignedEightEight AccelerationStep = SignedEightEight.FromPixelFraction(11, 128);

    /// <summary>The loss of speed a shot's knock starts with: a pixel an update.</summary>
    internal static readonly SignedEightEight ShotKickAcceleration = SignedEightEight.FromPixels(1);

    /// <summary>The speed a shot knocks it away at: six pixels an update, of which it goes nearly half.</summary>
    internal static readonly SignedEightEight ShotKickSpeed = SignedEightEight.FromPixels(6);

    /// <summary>How long it waits before it aims at Samus, in updates.</summary>
    internal const int MovementDelay = 16;

    /// <summary>The turn from its line to Samus's bearing from which it is off target and stops: 48 steps of 256.</summary>
    internal static TrigonometryAngle OffTargetTurn { get; } = TrigonometryAngle.Zero.TurnedBySteps(48);
}
