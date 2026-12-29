using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A flame of Ridley's fire. It leaps one step along its surface as it appears and burns there; its timeline's cue
/// "next" leaves another behind it, a few times over, and it dies where it runs into terrain.
/// </summary>
[ModOverridable]
public partial class RidleyFlame : RidleyFire
{
    /// <summary>Whether it has made its one leap.</summary>
    private bool _leapt;

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue != "next")
        {
            base.OnCue(room, cue);
            return;
        }

        if (Afterburns > 0)
            LeaveFire(room, Values.Flame, Speed, Afterburns - 1, RunsAcross);
        Afterburns = Math.Max(0, Afterburns - 1);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        // It leaps one step along its surface as it appears, and dies there if that is inside terrain.
        if (_leapt)
            return;
        _leapt = true;
        Position += Speed.OverOneUpdate;
        if (room.Terrain.IsSolidIn(Area, Engine.Collision.SlopeTreatment.Wall))
            PlayTimeline(Values.FinalTimeline);
    }
}
