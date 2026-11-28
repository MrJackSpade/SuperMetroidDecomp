using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A claw thrown by a ninja Space Pirate: it flies out, slowing to a stop, and comes back the way it went, gathering
/// speed, sinking a pixel each update all the while. Its settings let it through terrain. Its flight begins on the
/// turn after the cue "throw" of its timeline, as the cartridge moves a projectile and then plays its pictures, whose
/// throw only starts the flight; and it is gone once a move of its flight leaves it outside the enemies' view, which
/// only its flight asks, so one thrown from outside the view lasts the turn it is thrown on.
/// </summary>
public partial class PirateClaw : Projectile, IHasValues
{
    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The speed it loses each update going out, and gains coming back, as a number of pixels.</summary>
    [Export, DataValue("speed_change")]
    public double SpeedChange { get; set; } = 0.125;

    /// <summary>How far it sinks each update, in pixels.</summary>
    [Export, DataValue("sink")]
    public int Sink { get; set; } = 1;

    /// <summary>The speeds a returning claw counts through before it starts again from rest.</summary>
    private static readonly Pixels SpeedSpan = Pixels.FromWhole(256);

    private Facing _thrown;
    private Pixels _speed;
    private bool _comingBack;

    /// <summary>Whether its timeline has thrown it, and whether it has begun to fly: from the turn after the throw.</summary>
    private bool _throwCued, _flying;

    /// <inheritdoc/>
    public void ReadValues(DataNode data)
    {
    }

    /// <inheritdoc/>
    public override void _ValidateProperty(Godot.Collections.Dictionary property) => DataValues.Validate(this, property);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        DataValues.Fill(this, room.Content);
        _thrown = Velocity.X.IsNegative ? Facing.Left : Facing.Right;
        _speed = Velocity.X.Abs();
        // It moves itself, by whole pixels; its settings' own travel has nothing to add.
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "throw")
            _throwCued = true;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
        {
            // Thrown on this turn, it flies from the next.
            _flying = _throwCued;
            return;
        }

        int pixels = _comingBack ? -_speed.Whole : _speed.Whole;
        Pixels change = Pixels.FromNumber(SpeedChange);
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

        Position += PixelOffset.FromWhole(_thrown == Facing.Left ? -pixels : pixels, Sink);
        if (!Compatibility.EnemyView.ContainsBeforeFarEdges(room, Position.X.Whole, Position.Y.Whole))
            Leave(room);
    }
}
