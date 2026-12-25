using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A claw thrown by a ninja Space Pirate: it flies out, slowing to a stop, and comes back the way it went, gathering
/// speed, sinking a pixel each update all the while. Its settings let it through terrain. Its flight begins with the
/// move after the cue "throw" of its timeline, which comes once it has moved; and it is gone once a move of its flight
/// leaves it outside the enemies' view, which only its flight asks, so one thrown from outside the view lasts the turn
/// after it is thrown.
/// </summary>
[ModOverridable]
public partial class PirateClaw : ValuedProjectile<PirateClawValues>
{
    /// <summary>The speeds a returning claw counts through before it starts again from rest.</summary>
    private static readonly Pixels SpeedSpan = Pixels.FromWhole(256);

    /// <summary>The way it was thrown.</summary>
    private Facing _thrown;

    /// <summary>How fast it goes across, out or back, in pixels an update, of which it moves only the whole ones.</summary>
    private Pixels _speed;

    /// <summary>Whether it has slowed to a stop and comes back.</summary>
    private bool _comingBack;

    /// <summary>Whether its timeline has thrown it: it flies from its next move.</summary>
    private bool _flying;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        _thrown = Velocity.X.IsNegative ? Facing.Left : Facing.Right;
        _speed = Velocity.X.Abs();
        // It moves itself, by whole pixels; its settings' own travel has nothing to add.
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "throw")
            _flying = true;
        else
            base.OnCue(room, cue);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
            return;

        int pixels = _comingBack ? -_speed.Whole : _speed.Whole;
        Pixels change = Pixels.FromNumber(Values.SpeedChange);
        if (_comingBack)
        {
            // The cartridge counts the speed within 256 pixels an update: one past that starts again from rest.
            _speed += change;
            if (_speed >= SpeedSpan)
                _speed -= SpeedSpan;
        }
        else
        {
            _speed -= change;
            if (_speed.IsZero || _speed.IsNegative)
            {
                _speed = Pixels.Zero;
                _comingBack = true;
            }
        }

        Position += PixelOffset.FromWhole(_thrown == Facing.Left ? -pixels : pixels, Values.Sink);
        if (!room.Session.ThingsView.Contains(Position.X.Whole, Position.Y.Whole))
            Leave(room);
    }
}
