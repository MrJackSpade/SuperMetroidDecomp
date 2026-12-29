using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Baby Turtle: it crawls back and forth near where it was placed, over its mother's shell while she sleeps. Samus
/// can stand on it; stood on, it hides in its shell, and stood on again while hiding it spins away across the room.
/// Bumped from the side it turns round, and its mother wakes.
/// </summary>
/// <remarks>
/// Its timelines are "crawling_left" and "crawling_right", whose cue "crawl" takes one step and "loop" ends a stretch
/// of crawling; "hiding_left" and "hiding_right", whose cue "come_out" brings it out if Samus is still on it;
/// "leave_shell", whose cue "out" sets it crawling; and "spinning", whose cue "stoppable" lets Samus stop it by
/// standing on it. Its hurtbox reaches a pixel past its solid collider on either side, so that a bump is felt.
/// </remarks>
[ModOverridable]
public partial class BabyTurtle : Enemy
{
    /// <inheritdoc/>
    public override BabyTurtleValues Values => (BabyTurtleValues)base.Values;

    /// <inheritdoc/>
    protected override BabyTurtleValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<BabyTurtle> _doing;

    /// <summary>A baby turtle, crawling.</summary>
    public BabyTurtle() => _doing = new StateMachine<BabyTurtle>(this, new Crawling());

    /// <summary>The updates left before it comes out of its shell, no one standing on it.</summary>
    private Countdown _wait;

    /// <summary>The updates left before a Samus who has stepped off it while it hides counts as gone.</summary>
    private Countdown _riderGone;

    /// <summary>The top of where it was placed, at its middle across: what its crawl turns back toward, and the height each crawling step starts from.</summary>
    private PixelPosition _placedTop;

    /// <summary>How far it goes across in a crawling step or an update of its spin, in whole pixels.</summary>
    private int _speed;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        int halfHeight = Body is { } body ? body.Size.Y / 2 : 0;
        _placedTop = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole - halfHeight);
        _speed = Values.CrawlSpeed;
        Play(Crawl);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "crawl":
                CrawlStep();
                break;
            case "loop":
                int toPlace = _placedTop.X.Whole - Position.X.Whole;
                if (Math.Abs(toPlace) >= Values.TravelDistance)
                {
                    Facing = toPlace < 0 ? Facing.Left : Facing.Right;
                    _speed = Values.CrawlSpeed;
                }

                Play(Crawl, restart: true);
                break;
            case "come_out":
                if (IsRiddenByPlayer(Riding.FeetAbove))
                    Play("leave_shell", restart: true);
                break;
            case "out":
                _doing.ChangeTo(IsRiddenByPlayer(Riding.FeetAbove) ? new CrawlingRidden() : new Crawling());
                Play(Crawl, restart: true);
                break;
            case "stoppable":
                _doing.ChangeTo(new SpinningStoppable());
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // A bump turns it round, puts it clear of Samus, and wakes its mother: whatever else it is doing, and though
        // she stands higher than it, as the cartridge's touch looks only at whether it crawls with her riding it.
        if (_doing.Current is CrawlingRidden)
            return;
        Facing = Facing.Opposite();
        _speed = Values.CrawlSpeed;
        Play(Crawl, restart: true);
        PixelRect samus = Room.Player.BodyRect;
        int halfWidth = Body is { } body ? body.Size.X / 2 : 0;
        int x = Position.X.Whole >= Room.Player.Position.X.Whole ? samus.Right + halfWidth : samus.Left - halfWidth;
        Position = new PixelPosition(Position.X.WithWhole(x), Position.Y);
        _doing.ChangeTo(new Crawling());
        MoveAcrossBy(Facing.Toward(Pixels.FromWhole(_speed)));
        if (GroupMembers.OfType<MamaTurtle>().FirstOrDefault() is { } mother)
            mother.Rouse();
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It crawls with no one on it, and hides when Samus stands on it.</summary>
    private sealed class Crawling : State<BabyTurtle>
    {
        /// <inheritdoc/>
        public override State<BabyTurtle> Step(BabyTurtle turtle)
        {
            if (!turtle.IsRiddenByPlayer(Riding.FeetAbove))
                return this;
            turtle._doing.ChangeTo(new HidingRidden());
            turtle._riderGone = Countdown.Of(turtle.Values.RiderLeftDelay);
            turtle.Play(turtle.Facing == Facing.Left ? "hiding_left" : "hiding_right", restart: true);
            return turtle._doing.Current;
        }
    }

    /// <summary>It hides in its shell with Samus on it, or only just off.</summary>
    private sealed class HidingRidden : State<BabyTurtle>
    {
        /// <inheritdoc/>
        public override State<BabyTurtle> Step(BabyTurtle turtle)
        {
            if (turtle.IsRiddenByPlayer(Riding.FeetAbove))
            {
                turtle._riderGone = Countdown.Of(turtle.Values.RiderLeftDelay);
                return this;
            }

            turtle._riderGone = turtle._riderGone.Stepped();
            if (turtle._riderGone.IsRunning)
                return this;
            turtle._wait = Countdown.Of(turtle.Values.HideUpdates);
            return new Hiding();
        }
    }

    /// <summary>It hides with no one on it: it comes out after a while, or spins off if she stands on it again.</summary>
    private sealed class Hiding : State<BabyTurtle>
    {
        /// <inheritdoc/>
        public override State<BabyTurtle> Step(BabyTurtle turtle)
        {
            if (turtle.IsRiddenByPlayer(Riding.FeetAbove))
            {
                // Stood on again in its shell, it spins off the way Samus's pose faces, as the cartridge reads it: a
                // moonwalk's is the side she walks to.
                turtle._doing.ChangeTo(new SpinningFree());
                turtle.Play("spinning", restart: true);
                turtle.Facing = turtle.Room.Player.PoseFacing;
                turtle._speed = turtle.Values.SpinSpeed;
                return turtle._doing.Current;
            }

            turtle._wait = turtle._wait.Stepped();
            if (turtle._wait.IsRunning)
                return this;
            turtle.Play(turtle.Crawl, restart: true);
            turtle._doing.ChangeTo(new Crawling());
            return turtle._doing.Current;
        }
    }

    /// <summary>It spins away, and nothing stops it yet.</summary>
    private sealed class SpinningFree : State<BabyTurtle>
    {
        /// <inheritdoc/>
        public override State<BabyTurtle> Step(BabyTurtle turtle)
        {
            turtle.Spin();
            return turtle._doing.Current;
        }
    }

    /// <summary>It spins, and Samus can stop it by standing on it.</summary>
    private sealed class SpinningStoppable : State<BabyTurtle>
    {
        /// <inheritdoc/>
        public override State<BabyTurtle> Step(BabyTurtle turtle)
        {
            if (turtle.IsRiddenByPlayer(Riding.FeetAbove))
            {
                turtle.Play(turtle.Crawl, restart: true);
                turtle._doing.ChangeTo(new Crawling());
                return turtle._doing.Current;
            }

            turtle.Spin();
            return turtle._doing.Current;
        }
    }

    /// <summary>It came out of its shell with Samus on it, and crawls until she steps off.</summary>
    private sealed class CrawlingRidden : State<BabyTurtle>
    {
        /// <inheritdoc/>
        public override State<BabyTurtle> Step(BabyTurtle turtle)
        {
            return turtle.IsRiddenByPlayer(Riding.FeetAbove) ? this : new Crawling();
        }
    }

    /// <summary>The name of its crawling timeline for the way it faces.</summary>
    protected virtual string Crawl => Facing == Facing.Left ? "crawling_left" : "crawling_right";

    /// <summary>Spins one update across the room, turning at walls and sinking as it goes.</summary>
    protected virtual void Spin()
    {
        if (MoveAcrossBy(Facing.Toward(Pixels.FromWhole(_speed))).Blocked)
        {
            Facing = Facing.Opposite();
            return;
        }

        MoveDownBy(Pixels.FromWhole(Values.SpinFallSpeed));
    }

    /// <summary>
    /// Takes one crawling step, over its mother's shell if she lies in it. Samus standing on it is taken along as far
    /// across as the step asks, wall or not, and up or down as it went only while it walks the shell.
    /// </summary>
    protected virtual void CrawlStep()
    {
        bool ridden = IsRiddenByPlayer(Riding.FeetAbove);
        Pixels step = Facing.Toward(Pixels.FromWhole(_speed));
        if (ridden)
            ShiftPlayer(new PixelOffset(step, Pixels.Zero));
        int beforeY = Position.Y.Whole;
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(_placedTop.Y.Whole));
        MoveAcrossBy(step);
        if (GroupMembers.OfType<MamaTurtle>().FirstOrDefault() is not { LiesInShell: true } mother)
            return;
        MoveDownBy(Pixels.FromWhole(mother.ShellSurface(Position.X.Whole - mother.Position.X.Whole) ?? 1));
        if (ridden)
            ShiftPlayer(PixelOffset.FromWhole(0, Position.Y.Whole - beforeY));
    }
}
