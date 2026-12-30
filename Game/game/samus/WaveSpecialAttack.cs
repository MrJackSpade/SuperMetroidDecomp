using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game;

/// <summary>A light of the wave beam's special attack: the four swing to and fro through her like weights on springs, for their lifetime.</summary>
[ModOverridable]
public partial class WaveSpecialAttack : SpecialAttack
{
    /// <summary>Where each wave light starts, from her, as her values gave them when it was set going.</summary>
    private IReadOnlyList<Engine.Values.Point> _starts = [];

    /// <summary>The sound of the wave lights swinging back through her.</summary>
    [Export]
    public virtual string PulseSound { get; set; } = "";

    /// <summary>The speed it swings at, which it moves by itself.</summary>
    private PixelVelocity _swing;

    /// <inheritdoc/>
    protected override string BeamShots => Data.Abilities.WaveShots;

    /// <inheritdoc/>
    protected override void BeginOwn(bool facingRight, IReadOnlyList<SpecialAttack> lights, SamusValues values)
    {
        _swing = PixelVelocity.Zero;
        _starts = values.WaveSpecialAttackStarts;
    }

    /// <inheritdoc/>
    protected override void BeforeFirstStep(Player samus)
    {
        // A wave light starts at whole pixels from hers: the part of a pixel she is at is not its own.
        if (OutFor == 0)
            Position = PixelPosition.FromWhole(samus.Position.X.Whole + _starts[Part].X, samus.Position.Y.Whole + _starts[Part].Y);
    }

    /// <summary>
    /// Plays one update of a wave light, which swings through her and back for its lifetime. The last of the four is
    /// heard each time its swing across turns about.
    /// </summary>
    /// <param name="room">The room it is heard in and leaves.</param>
    /// <param name="samus">Samus, toward whose whole pixel it is drawn.</param>
    protected override void StepLight(Room room, Player samus)
    {
        if (OutFor >= Lifetime)
        {
            Sound(room, EndSound);
            Leave(room);
            return;
        }

        // Each is drawn toward her along each axis, and so swings through her and back.
        Pixels before = _swing.X;
        _swing = _swing.WithX(Drawn(_swing.X, samus.Position.X.Whole - Position.X.Whole));
        Position = new PixelPosition(Position.X + _swing.X, Position.Y);
        _swing = _swing.WithY(Drawn(_swing.Y, samus.Position.Y.Whole - Position.Y.Whole));
        Position = new PixelPosition(Position.X, Position.Y + _swing.Y);
        if (Part == 3 && before.IsNegative != _swing.X.IsNegative)
            Sound(room, PulseSound);
    }

    /// <summary>A speed drawn a little further toward where she is, up to its limit.</summary>
    /// <param name="speed">The speed along one axis, less than nothing for left or up.</param>
    /// <param name="toward">How far she is along it, in whole pixels: less than nothing for left or up of it.</param>
    /// <returns>The speed after the pull.</returns>
    protected virtual Pixels Drawn(Pixels speed, int toward)
    {
        Pixels limit = Pixels.FromWhole(8), gain = Pixels.FromNumber(0.25);
        if (toward < 0)
            return speed > -limit ? speed - gain : speed;
        return speed < limit ? speed + gain : speed;
    }

    /// <summary>A wave light that is spent is heard going as it is when its time is up.</summary>
    /// <param name="room">The room it was spent in.</param>
    protected override void OnEnded(Room room) => Sound(room, EndSound);
}
