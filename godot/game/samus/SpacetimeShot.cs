using Engine.Actors;
using Engine.World;

namespace Game;

/// <summary>
/// A shot of the Spacetime Beam (Ice, Spazer and Plasma switched on together): as it is launched, on the press, it asks
/// for the beam's travel (<see cref="SpacetimeTravel"/>). It looks and flies as the shot it stands in for until it has
/// its own (#4370).
/// </summary>
public partial class SpacetimeShot : Projectile
{
    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.OnLaunched(room);
        SpacetimeTravel.Of(room.Session).Ask();
    }
}
