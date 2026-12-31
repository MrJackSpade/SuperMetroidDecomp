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
/// One of the bugs a Kago lets out, which is one of the enemies' shots, as the cartridge's is: it waits on the ground
/// for a moment, jumps, a random height and usually back toward its hive, falls, and waits again. Until it has got
/// clear of its hive Samus's shots pass it by; after that any shot of hers that comes to stand in its square of the
/// room shoots it down: it bursts where it is, still hurting to the touch, and as the burst ends it leaves its drop
/// and is gone, as its settings have it. Touching Samus hurts her and is the end of it.
/// </summary>
/// <remarks>
/// Its settings name the timeline it comes out on, curled up before its first jump, and the burst a shot makes of
/// it. Its own data names the others: "jump_start_timeline", whose cue "jump" launches it; "falling_timeline"; and
/// "landed_timeline", whose cue "wait" sets it waiting again, standing as it landed.
/// </remarks>
[ModOverridable]
public partial class KagoBug : ValuedProjectile<KagoBugValues>
{
    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<KagoBug> _doing;

    /// <summary>A Kago's bug, waiting where it came out.</summary>
    public KagoBug() => _doing = new StateMachine<KagoBug>(this, new Waiting());

    /// <summary>The updates left of its wait before it sets itself to jump.</summary>
    private Countdown _wait;

    /// <summary>The updates left before it makes its sound, the one time it does.</summary>
    private Countdown _untilSound;

    /// <summary>Whether it has been far enough from its hive for shots to land on it; once it has, they always may.</summary>
    private bool _clear;

    /// <summary>
    /// Where its hive is, what it jumps back toward and is clear of, read as the cartridge reads its hive's place on each
    /// jump ($86:D1EA): the hive's own while it stands; once it has died, the room's corner, which its emptied place holds.
    /// </summary>
    protected virtual PixelPosition HiveAt =>
        Launcher is Enemy hive && GodotObject.IsInstanceValid(hive) && !hive.IsDead ? hive.Position : PixelPosition.FromWhole(0, 0);

    /// <summary>It moves itself against the blocks; its speed is what it leaves its place with.</summary>
    protected override bool MovesItself => true;

    /// <summary>Shots pass it by until it has got clear of its hive.</summary>
    /// <param name="side">Whose shot it is: the player's, or the enemies' own, which never meet it.</param>
    public override bool IsHitBy(HitSide side) => _clear && base.IsHitBy(side);

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // Shot down, it moves no more: it plays its burst out where it is, as its settings have it.
        HitResult result = base.TakeHit(hit, part);
        if (result == HitResult.Destroyed)
            _doing.ChangeTo(new ShotDown());
        return result;
    }

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // Its first wait is a few updates longer by chance, read from the number last drawn rather than a fresh one.
        _wait = Countdown.Of(Values.ShortestWait + room.Random.Last.Part(0, 3));
        _untilSound = Countdown.Of(_wait.Remaining + Values.FirstSoundAfter);
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        switch (cue)
        {
            case "jump":
                Jump(room);
                break;
            case "wait":
                // It waits standing, as it landed, a few updates longer by the number last drawn.
                _wait = Countdown.Of(Values.ShortestWait + room.Random.Last.Part(0, 5));
                _doing.ChangeTo(new Waiting());
                break;
            default:
                throw new InvalidOperationException($"A Kago's bug does not know the cue \"{cue}\".");
        }
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room) => Behave(room);

    /// <summary>Plays its turn: it waits, sets itself, jumps or falls.</summary>
    /// <param name="room">The room it is in, whose blocks stop it.</param>
    protected virtual void Behave(Room room) => _doing.Step();

    /// <summary>It waits, where it came out or where it landed, before it jumps.</summary>
    private sealed class Waiting : State<KagoBug>
    {
        /// <inheritdoc/>
        public override State<KagoBug> Step(KagoBug bug)
        {
            bug.StepSound(bug.Room);
            bug.CheckClear();
            bug._wait = bug._wait.Stepped();
            if (bug._wait.IsRunning)
                return this;
            bug.PlayTimeline(bug.Values.JumpStartTimeline);
            return new Poised();
        }
    }

    /// <summary>It sets itself to jump, until its timeline's cue "jump".</summary>
    private sealed class Poised : State<KagoBug>
    {
        /// <inheritdoc/>
        public override State<KagoBug> Step(KagoBug bug)
        {
            return this;
        }
    }

    /// <summary>It rises, until its speed is spent or it meets a block.</summary>
    private sealed class Jumping : State<KagoBug>
    {
        /// <inheritdoc/>
        public override State<KagoBug> Step(KagoBug bug)
        {
            Room room = bug.Room;
            bug.StepSound(room);
            bug.CheckClear();
            if (bug.MoveAgainstTerrain(room, bug.Velocity.X, across: true))
            {
                bug.Velocity = new PixelVelocity(Pixels.Zero, Pixels.FromNumber(bug.Values.FallStartSpeed));
                bug.BeginFall();
                return bug._doing.Current;
            }

            if (bug.MoveAgainstTerrain(room, bug.Velocity.Y, across: false))
            {
                bug.Velocity = bug.Velocity.WithY(Pixels.FromNumber(bug.Values.FallStartSpeed));
                bug.BeginFall();
                return bug._doing.Current;
            }

            bug.Velocity = bug.Velocity.WithY(bug.Velocity.Y + Pixels.FromNumber(bug.Values.Gravity));
            if (!bug.Velocity.Y.IsNegative)
                bug.BeginFall();
            return bug._doing.Current;
        }
    }

    /// <summary>It falls until it lands.</summary>
    private sealed class Falling : State<KagoBug>
    {
        /// <inheritdoc/>
        public override State<KagoBug> Step(KagoBug bug)
        {
            Room room = bug.Room;
            bug.StepSound(room);
            bug.CheckClear();
            if (bug.MoveAgainstTerrain(room, bug.Velocity.X, across: true))
            {
                bug.Velocity = bug.Velocity.WithX(Pixels.Zero);
                return this;
            }

            if (bug.MoveAgainstTerrain(room, bug.Velocity.Y, across: false))
            {
                // It keeps the speed it landed with, which is what its place is left with if it goes now; its
                // next jump gives it another.
                bug.PlayTimeline(bug.Values.LandedTimeline);
                return new Landed();
            }

            bug.Velocity = bug.Velocity.WithY(bug.Velocity.Y + Pixels.FromNumber(bug.Values.Gravity));
            return this;
        }
    }

    /// <summary>It has landed, until its timeline's cue "wait".</summary>
    private sealed class Landed : State<KagoBug>
    {
        /// <inheritdoc/>
        public override State<KagoBug> Step(KagoBug bug)
        {
            return this;
        }
    }

    /// <summary>A shot has got it, and its burst plays out where it is.</summary>
    private sealed class ShotDown : State<KagoBug>
    {
        /// <inheritdoc/>
        public override State<KagoBug> Step(KagoBug bug)
        {
            return this;
        }
    }

    /// <summary>Counts one update toward its sound, which it makes as the count runs out. Only waiting, jumping and falling count.</summary>
    /// <param name="room">The room it is in, through whose session the sound is asked for.</param>
    protected virtual void StepSound(Room room)
    {
        if (_untilSound.IsOver)
            return;
        _untilSound = _untilSound.Stepped();
        if (_untilSound.IsOver && Values.BugSound.Length > 0)
            room.Sounds.Request(Values.BugSound, channel: "enemies", from: this);
    }

    /// <summary>Launches a jump: a random height, and back toward the hive when it has strayed, else either way by chance.</summary>
    /// <param name="room">The room it is in, whose number last drawn gives the jump its height and its side.</param>
    protected virtual void Jump(Room room)
    {
        StepSound(room);
        CheckClear();
        RandomDraw last = room.Random.Last;
        int up = Values.JumpSpeed + last.Part(8, 2);
        int toHive = HiveAt.X.Whole - Position.X.Whole;
        bool left = Math.Abs(toHive) >= Values.HomingDistance ? toHive < 0 : last.Part(8, 1) == 1;
        Pixels across = Pixels.FromNumber(Values.AcrossSpeed);
        Velocity = new PixelVelocity(left ? -across : across, -Pixels.FromWhole(up));
        _doing.ChangeTo(new Jumping());
    }

    /// <summary>
    /// Lets shots land on it from now on once it is far enough across from its hive, where it is before it moves: it
    /// looks only while it waits, jumps or falls and as it starts a jump, never while it sets itself or lands.
    /// </summary>
    protected virtual void CheckClear()
    {
        if (Math.Abs(HiveAt.X.Whole - Position.X.Whole) >= Values.ClearDistance)
            _clear = true;
    }

    /// <summary>Turns the jump into a fall.</summary>
    protected virtual void BeginFall()
    {
        _doing.ChangeTo(new Falling());
        PlayTimeline(Values.FallingTimeline);
    }
}
