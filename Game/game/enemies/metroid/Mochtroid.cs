using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Mochtroid: a failed copy of a Metroid. It homes in on Samus and, while it touches her, creeps along with her and
/// takes a bite of her energy every so often. It never clamps on, and shots hurt it as they would anything.
/// </summary>
/// <remarks>Its timelines are "free" and "attached".</remarks>
[ModOverridable]
public partial class Mochtroid : Enemy
{
    /// <inheritdoc/>
    public override MochtroidValues Values => (MochtroidValues)base.Values;

    /// <inheritdoc/>
    protected override MochtroidValues NewValues() => new();

    /// <summary>Whether it has touched Samus since it last acted: its touch says so, and its behaviour reads it and clears it.</summary>
    private bool _touching;

    /// <summary>How many more updates of touching her until it bites.</summary>
    private int _biteIn;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _biteIn = Values.BiteEvery;
        Standing = Standing.InFront;
        Play("free");
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        _touching = true;
        Play("attached");
        if (_biteIn > 0)
            _biteIn--;
        Player samus = Room.Player;
        if (samus.BodyPowers.Any(power => power.IsActive))
        {
            base.Touch(part);
            samus.BeInvincibleFor(0);
            return;
        }

        if (Feeding.SoundIsDue(Room, Values.FeedingSoundEvery, Values.FeedingSoundLeastEnergy))
            Sound(Values.FeedingSound);
        if (_biteIn > 0)
            return;
        _biteIn = Values.BiteEvery;
        samus.Sap(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Source = this });
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Whether it touches Samus is found afresh each update, by its touch.
        bool touching = _touching;
        _touching = false;
        if (!touching)
        {
            Pixels fastest = Pixels.FromWhole(Values.FastestFlight);
            Pixels down = MetroidPull.Limited(Velocity.Y - MetroidPull.Over(Position.Y.Whole - Target.Y.Whole), fastest);
            Velocity = Velocity.WithY(MoveDownBy(down).Blocked ? Pixels.Zero : down);
            Pixels across = MetroidPull.Limited(Velocity.X - MetroidPull.Over(Position.X.Whole - Target.X.Whole), fastest);
            Velocity = Velocity.WithX(MoveAcrossBy(across).Blocked ? Pixels.Zero : across);
            Play("free");
            return;
        }

        int toX = Target.X.Whole - Position.X.Whole;
        Pixels creepAcross = Pixels.FromWhole(Math.Sign(toX) * Values.AttachedSpeed);
        Velocity = Velocity.WithX(creepAcross);
        MoveAcrossBy(creepAcross);
        int toY = Target.Y.Whole - Position.Y.Whole;
        Pixels creepDown = Pixels.FromWhole(Math.Sign(toY) * Values.AttachedSpeed);
        Velocity = Velocity.WithY(creepDown);
        MoveDownBy(creepDown);
    }
}
