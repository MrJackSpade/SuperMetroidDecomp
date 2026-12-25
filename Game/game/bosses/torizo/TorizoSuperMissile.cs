using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A super missile Golden Torizo has caught. It stays in the Torizo's raised hand until its timeline has it thrown:
/// the cue "aim:right" or "aim:left" points it at Samus, or straight away from her if she is not on that side, and
/// "throw" lets it go. It arcs down and blows up on the first wall or floor it meets.
/// </summary>
/// <remarks>Its timelines are "held_right", "held_left" and "impact".</remarks>
[ModOverridable]
public partial class TorizoSuperMissile : CuedProjectile
{
    /// <inheritdoc/>
    public override TorizoSuperMissileValues Values => (TorizoSuperMissileValues)base.Values;

    /// <inheritdoc/>
    protected override TorizoSuperMissileValues NewValues() => new();

    /// <summary>The Torizo in whose hand it is; null until it is told.</summary>
    private Torizo? _holder;

    /// <summary>Whether it has been thrown.</summary>
    private bool _thrown;

    /// <summary>Puts it in a Torizo's hand.</summary>
    /// <param name="torizo">The Torizo that caught it, with whose hand it goes until it is thrown.</param>
    public virtual void HeldBy(Torizo torizo)
    {
        _holder = torizo;
        ShowTimeline(torizo.FacesRight ? "held_right" : "held_left");
    }

    /// <inheritdoc/>
    protected override void OnOwnCue(Room room, Cue cue)
    {
        switch (cue[0])
        {
            case "aim":
                // The aim is kept to the half of the circle on the side named, by turning it right about if need be. As
                // the cartridge counts an angle: none right, a quarter turn up.
                int aim = CartridgeAngles.AimAngle(room.Player.Position.X.Whole - Position.X.Whole, room.Player.Position.Y.Whole - Position.Y.Whole);
                int fromUp = Turns.Wrap(Turns.PerTurn / 4 - aim) % (Turns.PerTurn / 2);
                int kept = Turns.PerTurn / 4 - (cue[1] == "left" ? fromUp + Turns.PerTurn / 2 : fromUp);
                int speedIn256ths = Values.ThrowSpeed * 256;
                Speed = new PixelVelocity(
                    CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, kept + Turns.PerTurn / 4)),
                    CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, kept + Turns.PerTurn / 2)));
                break;
            case "throw":
                _thrown = true;
                break;
            default:
                base.OnOwnCue(room, cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Move(Room room)
    {
        if (!_thrown)
        {
            if (_holder is { } holder && IsInstanceValid(holder))
                Position = holder.Position + holder.Ahead(PixelOffset.FromWhole(32, -52));
            return;
        }

        bool met = MoveAcrossMeetingTerrain(room, Speed.X);
        if (!met)
            met = MoveDownMeetingTerrain(room, Speed.Y) && !Speed.Y.IsNegative;
        if (met)
        {
            Moving = false;
            ShowTimeline("impact");
            return;
        }

        Speed = Speed.WithY(Speed.Y + Pixels.FromNumber(Values.Gravity));
        if (IsRunaway(Speed.Y))
            Leave(room);
    }
}
