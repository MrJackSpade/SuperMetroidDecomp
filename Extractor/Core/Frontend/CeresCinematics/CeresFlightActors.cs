using static SuperMetroid.Core.Frontend.CeresCinematics.CeresFlightActorDefinitions;

namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>Selects each rear-view actor of Samus's flight toward Ceres (<see cref="CeresFlightActorDefinitions"/>) by role.</summary>
internal static partial class CeresFlightActors
{
    /// <summary>Selects the definition of the rear-view actor that shows <paramref name="role"/>.</summary>
    /// <param name="role">One of the view's five actors; the opening stars are not among them.</param>
    /// <remarks>
    /// Each actor type chooses its own: large debris, station, small debris, vortex and rear stars select their own
    /// motion. Where each starts is extracted from the cartridge, and is not kept here.</remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="role"/> is not a rear-view role.</exception>
    public static CeresFlightActorDefinition RearViewActor(CeresRearViewActorRole role) => role switch
    {
        CeresRearViewActorRole.LargeAsteroids => LargeAsteroids,
        CeresRearViewActorRole.StationUnderAttack => StationUnderAttack,
        CeresRearViewActorRole.SmallAsteroids => SmallAsteroids,
        CeresRearViewActorRole.Vortex => MovingVortex,
        CeresRearViewActorRole.RearStars => RearStars,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };
}
