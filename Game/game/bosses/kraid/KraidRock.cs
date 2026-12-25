using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A rock of Kraid's: one spat from its mouth, one thrown up as it breaks through the floor, or one shaken loose
/// from the ceiling. It falls faster and faster, drifting across as it goes, and is gone when it meets terrain.
/// Its settings say whether a shot breaks it and what it may leave.
/// </summary>
/// <remarks>The cue "stop" of its timeline brings it to rest.</remarks>
[ModOverridable]
public partial class KraidRock : ValuedProjectile<KraidRockValues>
{
    /// <summary>Its speed, which its fall adds to.</summary>
    private PixelVelocity _speed;

    /// <summary>Whether its timeline has brought it to rest.</summary>
    private bool _stopped;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // It moves itself, and meets terrain its own way.
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
        room.Shows("kraid_rock_thrown", Position);
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "stop")
        {
            _stopped = true;
        }
        else if (cue == "end")
        {
            ShowShattered(room);
            Leave(room);
        }
        else
        {
            base.OnCue(room, cue);
        }
    }

    /// <inheritdoc/>
    protected override void OnEnded(Room room) => ShowShattered(room);

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_stopped)
            TravelOn(room);
        if (!HasEnded && room.TellsLooks)
            room.Shows("kraid_rock_flying", Position, LookFacts);
    }

    /// <summary>Shows its looks that it is gone where it is now.</summary>
    /// <param name="room">The room whose looks are told, where any of them answers a cue.</param>
    protected virtual void ShowShattered(Room room)
    {
        if (room.TellsLooks)
            room.Shows("kraid_rock_shattered", Position, LookFacts);
    }

    /// <summary>It as a look is told of it: what of the room it takes up and the colours of its picture, as they are now.</summary>
    protected virtual Engine.Looks.ThingFacts LookFacts => new(Engine.Looks.LookRect.Of(Area), Engine.Looks.LookColour.OfShown(EntityNode.ChildrenOf<ActorVisual>(this)));

    /// <summary>Moves one update along its way, and leaves where it meets the terrain.</summary>
    /// <param name="room">The room it moves through, whose terrain ends it.</param>
    protected virtual void TravelOn(Room room)
    {
        if (MoveAcrossMeetingTerrain(room, _speed.X) || MoveDownMeetingTerrain(room, _speed.Y))
        {
            ShowShattered(room);
            Leave(room);
            return;
        }

        Pixels across = _speed.X;
        if (Values.Drift != 0)
        {
            across += Pixels.FromNumber(Values.Drift);
            if (across >= Pixels.FromNumber(Values.DriftLimit))
                across = -Pixels.FromNumber(Values.DriftLimit);
        }

        _speed = new PixelVelocity(across, _speed.Y + Pixels.FromNumber(Values.Gravity));
    }
}
