using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A gob of Draygon's goop. It flies straight; coming near Samus it sticks to her, and each one stuck halves her
/// speed across again. A stuck one wears off after a while, or is thrown off by anything her body alone can hurt
/// with. A power bomb's blast clears every one it reaches and frees her of them all. Its settings say what a shot
/// does to it in flight and what it may leave.
/// </summary>
[ModOverridable]
public partial class DraygonGoop : ValuedProjectile<DraygonGoopValues>
{
    /// <summary>Whether it has stuck to Samus.</summary>
    private bool _stuck;

    /// <summary>Which it is of those stuck to her, counted from one as it stuck, by which it sits lower down her.</summary>
    private int _place;

    /// <summary>How many more updates it stays stuck.</summary>
    private int _stuckFor;

    /// <summary>Whether its hit landed on Samus since its last turn, which sticks it to her on its next.</summary>
    private bool _touched;

    /// <inheritdoc/>
    protected override bool DeliversHitNow => !_stuck && base.DeliversHitNow;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part) =>
        // Shots pass through one that is stuck to her.
        _stuck ? HitResult.Ignored : base.TakeHit(hit, part);

    /// <summary>
    /// It moves itself, each update before it looks about it: the cartridge's gob flies and is then tried against
    /// Samus and against the chamber's edge where that move left it. One spat from just outside the chamber, as
    /// Draygon turns at its edge, is inside it by then.
    /// </summary>
    protected override bool MovesItself => true;

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        // It asks first whether a power bomb's blast has caught it, as the cartridge's goop does in its own turn:
        // caught, it frees her of every goop's slowing, and is gone once this turn is played, though it moves, and
        // may stick to her, on it.
        bool caught = PowerBombBlasts.Catch(room, Position);
        if (caught)
            room.Player.BeSlowed(0);
        PlayTurn(room);
        if (caught && !HasEnded)
            Leave(room);
    }

    /// <inheritdoc/>
    protected override void OnMetTarget(Room room, IHittable target, HitResult result)
    {
        base.OnMetTarget(room, target, result);
        if (!_stuck && result != HitResult.Ignored && ReferenceEquals(target, room?.Player))
            _touched = true;
    }

    /// <summary>Its own turn: following her while stuck, or flying on and sticking where it comes near her or has touched her.</summary>
    /// <param name="room">The room it is in, whose player it sticks to.</param>
    protected virtual void PlayTurn(Room room)
    {
        Player samus = room.Player;
        if (_stuck)
        {
            if (samus.BodyPowers.Any(power => power.IsActive) || --_stuckFor <= 0)
            {
                samus.BeSlowed(Math.Max(0, samus.SpeedHalvings - 1));
                Leave(room);
                return;
            }

            Position = PixelPosition.FromWhole(samus.Position.X.Whole, samus.Position.Y.Whole + _place * Values.StackSpacing + Values.StackTop);
            return;
        }

        // One a shot has burst has no speed left and stays where it is. It sticks where it comes near her, or where its
        // hit landed on her since its last turn: the cartridge's gob touched takes up the sticking the nearness takes
        // up, which it plays on its next turn once it has moved ($86:8C38, $86:8E39).
        Position += Velocity.OverOneUpdate;
        bool touched = _touched;
        _touched = false;
        if (touched || (Math.Abs(samus.Position.X.Whole - Position.X.Whole) < Values.ReachAcross && Math.Abs(samus.Position.Y.Whole - Position.Y.Whole) < Values.ReachDown))
        {
            if (samus.SpeedHalvings >= Values.MostStuck)
                return;
            samus.BeSlowed(samus.SpeedHalvings + 1);
            _place = samus.SpeedHalvings;
            _stuckFor = Values.StuckUpdates;
            _stuck = true;

            // Sticking ends what a hit left her of being safe from the next, as the cartridge's goop clears her hurt
            // timers: what touches her on the next update hurts her again. The knockback's timer is one of them, so a
            // knockback under way makes the one move it has begun and is over ($86:8DC3).
            samus.BeInvincibleFor(0);
            samus.EndKnockbackWithin(1);
            Velocity = PixelVelocity.Zero;
            PlayTimeline(Values.StuckTimeline);
            return;
        }

        if (Position.X.Whole < 0 || Position.X.Whole >= Values.ChamberSize || Position.Y.Whole < 0 || Position.Y.Whole >= Values.ChamberSize)
            Leave(room);
    }
}
