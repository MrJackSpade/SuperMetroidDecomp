using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Tripper, or one of the plain platforms that behave like it: it glides back and forth between walls, and Samus
/// can ride it. Under her weight it sinks, faster and faster; when she steps off it climbs back to where it rides.
/// </summary>
/// <remarks>
/// Its timelines are "still_left", "still_right", "moving_left" and "moving_right": the way it is heading, and
/// whether it is rising or sinking. Its solid collider is what Samus stands on.
/// </remarks>
[ModOverridable]
public partial class Tripper : Enemy
{
    /// <inheritdoc/>
    public override TripperValues Values => (TripperValues)base.Values;

    /// <inheritdoc/>
    protected override TripperValues NewValues() => new();

    /// <summary>How far it glides each update, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 0.5;

    /// <summary>The mark of the speed curve its sinking and rising speed up to and stay at.</summary>
    [Export]
    public virtual int FastestMark { get; set; } = 16;

    /// <summary>The curve it sinks and climbs by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>The height in the room it rides at, in pixels: with no one on it, it climbs until it is above this.</summary>
    private int _restsAt;

    /// <summary>Where on its curve it is, in 256ths of a mark: the speed there is how far down or up it moves.</summary>
    private int _place;

    /// <summary>Whether Samus's weight was on it on the last update; a change starts its speed over.</summary>
    private bool _wasSinking;

    /// <summary>Whether it counts as showing its moving picture, and not its still one.</summary>
    private bool _showsMoving;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _restsAt = Position.Y.Whole + Values.RestingDepth;
        Play(Facing == Facing.Left ? "still_left" : "still_right");
    }

    /// <summary>Its touch does nothing: the cartridge's ignores hers, and it is only something to stand on.</summary>
    /// <param name="part">Its collider that meets her, which makes no difference.</param>
    protected override void Touch(Collider part)
    {
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        SpeedCurve curve = _curve ?? throw new InvalidOperationException($"The Tripper \"{Name}\" is not in a room.");
        bool sinking = IsRiddenByPlayer(Riding.FeetAbove);
        int beforeX = Position.X.Whole;
        if (GoAcross(Facing.Toward(Pixels.FromNumber(Speed))))
        {
            // A wall turns it and starts its still picture the other way, but it still counts as showing what it
            // showed: a rise under way goes on showing the still picture until it ends, as on the cartridge.
            Facing = Facing.Opposite();
            Play(Facing == Facing.Left ? "still_left" : "still_right", restart: true);
        }

        int top = FastestMark * SpeedCurve.PartsPerMark;
        if (sinking)
        {
            _place = Math.Min(_place + SpeedCurve.PartsPerMark, top);
            int beforeY = Position.Y.Whole;
            if (GoDown(curve.SpeedAt(_place)))
            {
                _place = 0;
                Show(moving: false);
            }

            // Its rider goes where it went, by whole pixels.
            ShiftPlayer(PixelOffset.FromWhole(Position.X.Whole - beforeX, Position.Y.Whole - beforeY));
        }
        else if (Position.Y.Whole < _restsAt)
        {
            _place = 0;
            Show(moving: false);
        }
        else
        {
            Show(moving: true);
            _place = Math.Min(_place + SpeedCurve.PartsPerMark, top);
            if (GoDown(-curve.SpeedAt(_place)))
            {
                _place = 0;
                Show(moving: false);
            }
        }

        if (sinking != _wasSinking)
            _place = 0;
        _wasSinking = sinking;
    }

    /// <summary>Shows it heading the way it faces, moving up or down or not, unless it already counts as showing that.</summary>
    /// <param name="moving">Whether it is to show its moving picture, and not its still one.</param>
    protected virtual void Show(bool moving)
    {
        if (moving == _showsMoving)
            return;
        _showsMoving = moving;
        Play($"{(moving ? "moving" : "still")}_{Facing.Word()}", restart: true);
    }

    /// <summary>Moves it across by <paramref name="distance"/>, sloped ground no part of the move; returns whether a wall stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>True where a wall stopped it.</returns>
    protected virtual bool GoAcross(Pixels distance) => MoveAcrossBy(distance).Blocked;

    /// <summary>Moves it down by <paramref name="distance"/>, upward when less than nothing; returns whether something stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <returns>True where something stopped it.</returns>
    protected virtual bool GoDown(Pixels distance) => MoveDownBy(distance).Blocked;
}
