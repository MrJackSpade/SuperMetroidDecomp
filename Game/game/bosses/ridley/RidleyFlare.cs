using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The flare a fireball of Ridley's leaves where it strikes, or a bomb of Mother Brain's as it bursts: it stays where
/// it is, and its timeline's cue "flames" sends a flame racing away each way along the surface (<see cref="RidleyFlame"/>).
/// </summary>
[ModOverridable]
public partial class RidleyFlare : RidleyFire
{
    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue != "flames")
        {
            base.OnCue(room, cue);
            return;
        }

        Pixels speed = Pixels.FromWhole(Values.FlameSpeed);
        foreach (Pixels way in new[] { speed, -speed })
            LeaveFire(room, Values.Flame, RunsAcross ? new PixelVelocity(way, Pixels.Zero) : new PixelVelocity(Pixels.Zero, -way), Afterburns, RunsAcross);
    }

    /// <summary>It stays where it is.</summary>
    /// <param name="room">The room it burns in.</param>
    protected override void BeforeTravel(Room room)
    {
    }
}
