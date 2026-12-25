using Engine.Actors;
using Engine.Mods;
using Engine.World;

namespace Game;

/// <summary>
/// A shot of the VAR Beam (Spazer and Plasma switched on together): a shot as any other, whose look
/// (<see cref="Effects.VarBeamLook"/>, #4624) is made as it is launched.
/// </summary>
[ModOverridable]
public partial class VarBeamShot : Projectile
{
    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.OnLaunched(room);
        GetNode<Effects.VarBeamLook>("Look").Launched(this, room);
    }
}
