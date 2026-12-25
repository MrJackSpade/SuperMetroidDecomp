using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the rings Mother Brain breathes. It sits at her mouth a moment, harmless, and then flies straight. It
/// bursts on Samus, on the giant Metroid that shields her, and, with a jolt, where it leaves the fighting floor.
/// </summary>
[ModOverridable]
public partial class MotherBrainRing : ValuedProjectile<MotherBrainRingValues>
{
    /// <summary>The Mother Brain who breathed it, at whose mouth it sits before it flies; null for none.</summary>
    private MotherBrain? _owner;

    /// <summary>The velocity it was launched with, which it flies at once it leaves her mouth.</summary>
    private PixelVelocity _speed;

    /// <summary>How many more updates it sits at her mouth, harming no one.</summary>
    private int _held;

    /// <summary>Has the ring sit at <paramref name="owner"/>'s mouth before it flies.</summary>
    /// <param name="owner">The Mother Brain who breathed it.</param>
    public virtual void HeldBy(MotherBrain owner) => _owner = owner;

    /// <inheritdoc/>
    protected override bool DeliversHitNow => _held <= 0 && base.DeliversHitNow;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
        _held = Values.MouthUpdates;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_held > 0 && --_held > 0)
        {
            if (_owner is { } owner && IsInstanceValid(owner))
                Position = owner.HeadPosition + owner.MouthOffset;
            return;
        }

        Position += _speed.OverOneUpdate;
        if (room.Enemies.OfType<MotherBrainBaby>().FirstOrDefault(baby => !baby.IsDead && !room.IsLeaving(baby)) is { } shield)
        {
            // With the Metroid spent, her rings are spent too.
            if (shield.IsSpent)
            {
                Leave(room);
                return;
            }

            if (shield.Covers(Area))
            {
                shield.TakeRing(Hit.Damage);
                End(room);
                return;
            }
        }

        // The ring tests for Samus itself, as the cartridge's does: it does not ask whether a hit a moment ago has made
        // her safe, nor whether the room is trying shots against her at all, and lands on her all the same, knocking
        // her away from where it is.
        Player samus = room.Player;
        if (Area.Overlaps(samus.Hurtbox.RoomRect))
        {
            bool rightOfIt = samus.Position.X.Whole >= Position.X.Whole;
            ((ITakesHitsRegardless)samus).TakeHitRegardless(Hit with { Direction = PixelOffset.FromWhole(rightOfIt ? 1 : -1, 0) });
            End(room);
            return;
        }

        // The span across the view it may go, the display's too without TAS SYNC (GameSession.AboutPlay).
        int across = Position.X.Whole, down = Position.Y.Whole;
        PixelRect view = room.Session.Camera.View;
        PixelRect span = room.Session.AboutPlay(new PixelRect(view.Left, view.Top, Values.ViewRight, view.Height));
        if (down < Values.Top || down >= Values.Floor || across < 0 || across < span.Left || across >= span.Right)
        {
            room.Shake(2, 10, ShakeWay.Both, ShakeReach.Tiles);
            End(room);
        }
    }
}
