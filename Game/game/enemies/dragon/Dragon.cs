using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Dragon: a seahorse that lives in lava. It waits below the surface, rises facing Samus, spits three fireballs
/// that arc toward her side, waits, and sinks again. Its wings beat all the while, drawn as a second visual.
/// </summary>
/// <remarks>
/// Its timelines are "idle_left" and "idle_right"; "attack_left" and "attack_right", whose cue "spit" lets a fireball
/// go; and "wings_left" and "wings_right" for the visual named "Wings". Its shot is "fireball".
/// </remarks>
[ModOverridable]
public partial class Dragon : Enemy
{
    /// <inheritdoc/>
    public override DragonValues Values => (DragonValues)base.Values;

    /// <inheritdoc/>
    protected override DragonValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Dragon> _doing;

    /// <summary>A Dragon, waiting below the surface.</summary>
    public Dragon() => _doing = new StateMachine<Dragon>(this, new WaitingToRise());

    /// <summary>The updates it goes on waiting, rising or sinking.</summary>
    private Countdown _wait;

    /// <summary>How many more fireballs it spits before it sinks.</summary>
    private int _shotsLeft;

    /// <summary>What plays its wings' timeline; null until it is in a room.</summary>
    private TimelinePlayer? _wings;

    /// <summary>
    /// The enemy the room lists after its wing, written by the rooms' generator; empty where that place holds nothing
    /// the Godot room places. On the cartridge a hit on a part of a Dragon is carried onto the enemy listed right
    /// after that part: the body's onto its own wing, and the wing's onto this one.
    /// </summary>
    [Export]
    public virtual NodePath ListedAfterWing { get; set; } = new();

    /// <summary>The health its wing has left: the wing is a part with health of its own that only a power bomb's blast strikes.</summary>
    private int _wingHealth;

    /// <summary>
    /// Whether its wing is closed to a blast. A hit on its body, or her touch, leaves the wing the time its body then
    /// cannot be hit for, and the wing, which takes no notice of Samus, never counts that time down: so it stays
    /// closed until a later hit or touch finds the body's own time run out. The wing's own hit closes it the same way.
    /// </summary>
    private bool _wingClosed;

    /// <summary>
    /// A power bomb's blast strikes its wing before its body, as the blast sweeps the room's enemies last listed
    /// first; every hit that lands on its body then leaves the wing the body's time of not being hit.
    /// </summary>
    /// <param name="hit">The hit; a power bomb's alone strikes the wing.</param>
    /// <param name="part">The part of its body that was struck.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (!IsDead && !_wingClosed && hit.Carries(new HitKind(Data.HitKinds.PowerBomb)))
            StrikeWing(hit, part);
        HitResult result = base.TakeHit(hit, part);
        if (result != HitResult.Ignored)
            _wingClosed = IsSafeFromHits;
        return result;
    }

    /// <summary>Her touch on its body leaves the wing the body's time of not being hit too, which opens the wing again once that has run out.</summary>
    /// <param name="part">The part of its body she touched.</param>
    protected override void Touch(Collider part)
    {
        base.Touch(part);
        _wingClosed = IsSafeFromHits;
    }

    /// <summary>
    /// The blast's hit on the wing, which answers a hit as its body does: it loses the hit's damage, is closed from
    /// then, and carries the hit onto the enemy listed after it. A wing the hit leaves alive gives that enemy the
    /// time it cannot be hit, its hurt flash and the freeze the Dragon has, in place of that enemy's own; a wing the
    /// hit destroys takes that enemy out of the room outright. (The wing's own death, its burst and the Dragon going
    /// on without it, is not carried: it needs a second blast on a wing opened again by her touch.)
    /// </summary>
    /// <param name="hit">The blast's hit.</param>
    /// <param name="part">The part of its body the hit came on, whose answer to it the wing's is.</param>
    protected virtual void StrikeWing(Hit hit, Collider part)
    {
        Reaction reaction = ReactionTo(hit, part);
        int damage = DamageOf(reaction, hit);
        _wingHealth -= damage;
        _wingClosed = true;
        if (ListedAfterWing.IsEmpty || GetNodeOrNull<Enemy>(ListedAfterWing) is not { IsDead: false } next)
            return;
        if (_wingHealth <= 0)
        {
            next.BeTakenOut();
            return;
        }

        int flash = damage > 0 ? Math.Max(0, HurtFlashUpdates - hit.FlashFewer) : 0;
        next.TakeAftermath(new HitAftermath(0, damage > 0 ? reaction.UnhittableUpdates : 0, flash, Status, StatusUpdatesLeft));
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _wingHealth = Values.MaxHealth;
        _wingClosed = false;
        Facing = Facing.Left;
        Play("idle_left");
        _wings = new TimelinePlayer(Timelines.Get("wings_left"));
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue != "spit")
        {
            base.OnCue(cue);
            return;
        }

        if (_doing.Current is not Attacking)
            throw new InvalidOperationException($"The Dragon \"{Name}\" finished spitting while it was {_doing}.");
        _doing.ChangeTo(new Spat());
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();
        ShowWings();
    }

    /// <summary>Turns to face Samus, its wings with it, as it does on the update it begins to rise.</summary>
    protected virtual void TurnToSamus()
    {
        Facing = TowardPlayer;
        Play(Named("idle"));
        FrameTimeline wings = Timelines.Get(Named("wings"));
        if (_wings is null || _wings.Timeline != wings)
            _wings = new TimelinePlayer(wings);
    }

    /// <summary>Has it sink from its next turn on, a pixel an update.</summary>
    /// <param name="updates">How many updates it sinks for.</param>
    protected virtual void Sink(int updates)
    {
        _wait = Countdown.Of(updates);
        _doing.ChangeTo(new Sinking());
    }

    /// <summary>It waits below the surface.</summary>
    private sealed class WaitingToRise : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            dragon._wait = dragon._wait.Stepped();
            if (dragon._wait.IsRunning)
                return this;
            dragon._wait = Countdown.Of(dragon.Values.RiseUpdates);
            dragon.TurnToSamus();
            return new Rising();
        }
    }

    /// <summary>It rises, facing Samus.</summary>
    private sealed class Rising : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            dragon._wait = dragon._wait.Stepped();
            bool risen = dragon._wait.IsOver;
            if (risen)
                dragon._shotsLeft = dragon.Values.ShotsPerAttack;
            dragon.Position -= PixelOffset.FromWhole(0, 1);
            return risen ? new Attacking() : this;
        }
    }

    /// <summary>It rears to spit, until its timeline lets the fireball go.</summary>
    private sealed class Attacking : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            dragon.Play(dragon.Named("attack"));
            return dragon._doing.Current;
        }
    }

    /// <summary>The fireball leaves it.</summary>
    private sealed class Spat : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            DragonValues values = dragon.Values;
            PixelPosition muzzle = PixelPosition.FromWhole(dragon.Position.X.Whole, dragon.Position.Y.Whole)
                + PixelOffset.FromWhole(dragon.Facing == Facing.Left ? -values.MuzzleAcross : values.MuzzleAcross, -values.MuzzleUp);
            dragon.Fire("fireball", muzzle, new PixelVelocity(dragon.Facing.Toward(dragon.Shot("fireball").Speed), -Pixels.FromNumber(values.FireballRise)));
            dragon.Sound(values.SpitSound);
            if (--dragon._shotsLeft != 0)
                return new Reattacking();
            dragon._wait = Countdown.Of(values.WaitBeforeSinking);
            return new WaitingToSink();
        }
    }

    /// <summary>It begins to rear again for its next fireball.</summary>
    private sealed class Reattacking : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            dragon.Play(dragon.Named("attack"), restart: true);
            return dragon._doing.Current is Reattacking ? new Attacking() : dragon._doing.Current;
        }
    }

    /// <summary>It has spat its last, and waits above the surface.</summary>
    private sealed class WaitingToSink : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            dragon._wait = dragon._wait.Stepped();
            if (dragon._wait.IsRunning)
                return this;
            dragon.Sink(dragon.Values.RiseUpdates);
            dragon.Play(dragon.Named("idle"));
            return dragon._doing.Current;
        }
    }

    /// <summary>It sinks again.</summary>
    private sealed class Sinking : State<Dragon>
    {
        /// <inheritdoc/>
        public override State<Dragon> Step(Dragon dragon)
        {
            dragon._wait = dragon._wait.Stepped();
            bool sunk = dragon._wait.IsOver;
            if (sunk)
                dragon._wait = Countdown.Of(dragon.Values.WaitBeforeRising);
            dragon.Position += PixelOffset.FromWhole(0, 1);
            return sunk ? new WaitingToRise() : this;
        }
    }

    /// <inheritdoc/>
    /// <remarks>Its wings beat on while a hurt holds its body still, as they do while it acts.</remarks>
    protected override void WhileHurt() => ShowWings();

    /// <summary>The name of one of its timelines for the way it faces.</summary>
    /// <param name="timeline">The timeline's name, without the way it faces.</param>
    /// <returns>The name with the way it faces.</returns>
    protected virtual string Named(string timeline) => Facing.Sided(timeline);

    /// <summary>Moves its wings on by one update.</summary>
    protected virtual void ShowWings()
    {
        if (_wings is null || GetNodeOrNull<ActorVisual>("Wings") is not { } wings)
            return;
        _wings.Step();
        wings.Show(_wings.Shown);
    }
}
