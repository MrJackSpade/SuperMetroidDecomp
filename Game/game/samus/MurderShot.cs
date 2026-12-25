using Engine.Actors;
using Engine.Mods;
using Engine.World;

namespace Game;

/// <summary>
/// The charged shot of the Murder Beam (every beam switched on together): a shot as any other, whose look
/// (<see cref="Effects.MurderBeamLook"/>, #4622) is made as it is launched.
/// </summary>
[ModOverridable]
public partial class MurderShot : Projectile
{
    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.OnLaunched(room);
        GetNode<Effects.MurderBeamLook>("Look").Launched(this, room);
    }
}
