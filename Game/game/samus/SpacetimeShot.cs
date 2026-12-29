using Engine.Actors;
using Engine.Mods;
using Engine.World;

namespace Game;

/// <summary>
/// A shot of the Spacetime Beam (Ice, Spazer and Plasma switched on together): as it is launched, on the press, it asks
/// for the beam's travel (<see cref="SpacetimeTravel"/>), whose gathering tears space about Samus
/// (<see cref="SpacetimeFold"/>, #4623).
/// </summary>
[ModOverridable]
public partial class SpacetimeShot : Projectile, Engine.Core.ITakes<SpacetimeTravel>
{
    /// <summary>The session's travel through spacetime, handed as this is made.</summary>
    private SpacetimeTravel _travel = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<SpacetimeTravel>.Take(SpacetimeTravel service) => _travel = service;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.OnLaunched(room);
        _travel.Ask();
    }
}
