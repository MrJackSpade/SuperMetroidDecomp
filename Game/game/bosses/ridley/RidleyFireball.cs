using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of Ridley's fireballs. It flies straight until it meets terrain. The first of a burst then leaves a flare
/// where it struck (<see cref="RidleyFlare"/>), which sends a flame racing away each way along the surface.
/// </summary>
[ModOverridable]
public partial class RidleyFireball : RidleyFire
{
    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        base.OnLaunched(room);
        // Its flames do the harm it does.
        FlameDamage = Hit.Damage;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (IsStopped)
            return;
        bool struckWall = MoveAcrossMeetingTerrain(room, Speed.X);
        bool struckFloor = !struckWall && MoveDownMeetingTerrain(room, Speed.Y);
        if (!struckWall && !struckFloor)
            return;
        // Where it strikes a wall its flames run up and down; on a floor or ceiling, across. It goes on as
        // the flare: the flare holds the place the fireball held among what the enemies have launched, and
        // has its first turn here, within the fireball's, as the cartridge's fireball carries on where it is
        // with the flare's part to play. The flames it sends off then take places after its own, and each
        // has its first turn on the update it appears.
        if (Afterburns > 0)
        {
            RidleyFire flare = Fire(room, struckWall ? Values.FlareDown : Values.FlareAcross, PixelVelocity.Zero, Afterburns, !struckWall, null);
            room.SpawnInPlaceOf(this, flare);
            Leave(room);
            flare.Step();
            return;
        }

        Leave(room);
    }
}
