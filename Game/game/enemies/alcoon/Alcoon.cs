using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An Alcoon: a fire-breather that hides below the floor. When Samus comes near, it leaps up out of its hiding place,
/// lands, and paces back and forth, stopping to breathe three fireballs at her when she is in front of it. Once it
/// has paced far enough from where it hides, it hops back down.
/// </summary>
/// <remarks>
/// Its timelines are "walking_left" and "walking_right", whose cue "move" takes one stride and "walk_cycle" counts a
/// cycle and takes one; "leap_left" and "leap_right" for its leap up, "airborne_left" and "airborne_right" for coming
/// down; and "fire_left" and "fire_right", whose cues "fire:up", "fire:level" and "fire:down" each breathe a fireball
/// and whose cue "start_walking" sets it pacing again. Its shot is "fireball".
/// </remarks>
[ModOverridable]
public partial class Alcoon : Enemy
{
    /// <inheritdoc/>
    public override AlcoonValues Values => (AlcoonValues)base.Values;

    /// <inheritdoc/>
    protected override AlcoonValues NewValues() => new();

    /// <summary>How a stride across is tried: as its other moves, and such sloped ground is no part of it.</summary>
    private static readonly MoveOptions StridesAcross = Compatibility.CartridgeMoves.Enemy with { Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Alcoon> _doing;

    /// <summary>An Alcoon, hidden.</summary>
    public Alcoon() => _doing = new StateMachine<Alcoon>(this, new Hiding());

    /// <summary>Where it hides across the room, in pixels.</summary>
    private int _hideX;

    /// <summary>Where it hides down the room, in pixels.</summary>
    private int _hideY;

    /// <summary>How far down the room its leap out lands, in pixels, by which it tells whether Samus is near.</summary>
    private int _landsAt;

    /// <summary>How many more cycles of its walk it paces before it may breathe fire.</summary>
    private int _cyclesLeft;

    /// <summary>Whether it strides at its walk's cues: from its landing until it hops back.</summary>
    private bool _walks;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_hideX, _hideY) = (Position.X.Whole, Position.Y.Whole);
        Play("walking_left");

        // Where its leap out will land is found once, by making the leap: up freely, then down until the floor.
        Pixels speed = -Pixels.FromNumber(Values.EmergeJumpSpeed), gravity = Pixels.FromNumber(Values.Gravity);
        while (speed.IsNegative)
        {
            Position += new PixelOffset(Pixels.Zero, speed);
            speed += gravity;
        }

        for (int step = 0; !MoveDownBy(speed).Blocked; step++)
        {
            if (step > 4096)
                throw new InvalidOperationException($"The Alcoon \"{Name}\" finds no floor to land on.");
            speed += gravity;
        }

        // Only its whole pixels go back: the part of a pixel its landing left it at stays, as on the cartridge.
        _landsAt = Position.Y.Whole;
        Position = Position with { Y = Position.Y.WithWhole(_hideY) };
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "move":
                TakeStride();
                break;
            case "walk_cycle":
                if (_cyclesLeft > 0)
                    _cyclesLeft--;
                TakeStride();
                break;
            case "start_walking":
                _doing.ChangeTo(new Pacing());
                // How many cycles it paces before its next volley is picked by the number last drawn.
                _cyclesLeft = Values.PacingCycles[Random.Last.Part(0, 2)];
                Play(Facing == Facing.Left ? "walking_left" : "walking_right", restart: true);
                break;
            case "fire:up" or "fire:level" or "fire:down":
                Pixels down = cue == "fire:up" ? Pixels.FromWhole(-Values.FireballSlantSpeed) : cue == "fire:down" ? Pixels.FromWhole(Values.FireballSlantSpeed) : Pixels.Zero;
                // A fireball leaves from whole pixels, whatever part of a pixel the Alcoon is at.
                PixelPosition muzzle = PixelPosition.FromWhole(
                    Position.X.Whole + (Facing == Facing.Left ? -Values.MuzzleAcross : Values.MuzzleAcross), Position.Y.Whole - Values.MuzzleUp);
                Fire("fireball", muzzle, new PixelVelocity(Facing.Toward(Shot("fireball").Speed), down));
                Sound(Values.FireSound);
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <summary>The speed down it gains each update in the air, in pixels an update.</summary>
    protected virtual Pixels Gravity => Pixels.FromNumber(Values.Gravity);

    /// <summary>The name of one of its timelines for the way it faces.</summary>
    /// <param name="timeline">The timeline's name without the way, as "walking".</param>
    /// <returns>The name with the way it faces.</returns>
    protected virtual string FacingNamed(string timeline) => Facing == Facing.Left ? timeline + "_left" : timeline + "_right";

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It hides below the floor until Samus comes near.</summary>
    private sealed class Hiding : State<Alcoon>
    {
        /// <inheritdoc/>
        public override string Name => "Hidden";

        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon)
        {
            if (Math.Abs(alcoon._landsAt - alcoon.Target.Y.Whole) >= alcoon.Values.EmergeDownDistance)
                return this;
            int across = alcoon.Target.X.Whole - alcoon.Position.X.Whole;
            if (Math.Abs(across) >= alcoon.Values.EmergeAcrossDistance)
                return this;
            alcoon.Velocity = new PixelVelocity(Pixels.Zero, -Pixels.FromNumber(alcoon.Values.EmergeJumpSpeed));
            alcoon.Facing = alcoon.TowardPlayer;
            alcoon._walks = false;
            alcoon.Play(alcoon.FacingNamed("leap"), restart: true);
            alcoon.Sound(alcoon.Values.EmergeSound);
            return new LeapingOut();
        }
    }

    /// <summary>It leaps up out of its hiding place, through whatever is there, to the top of its leap.</summary>
    private sealed class LeapingOut : State<Alcoon>
    {
        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon)
        {
            alcoon.Position += new PixelOffset(Pixels.Zero, alcoon.Velocity.Y);
            alcoon.Velocity = alcoon.Velocity.WithY(alcoon.Velocity.Y + alcoon.Gravity);
            if (alcoon.Velocity.Y.IsNegative)
                return this;
            alcoon.Play(alcoon.FacingNamed("airborne"), restart: true);
            return new ComingDown();
        }
    }

    /// <summary>It falls from there until it lands on the floor.</summary>
    private sealed class ComingDown : State<Alcoon>
    {
        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon)
        {
            if (!alcoon.MoveDownBy(alcoon.Velocity.Y).Blocked)
            {
                alcoon.Velocity = alcoon.Velocity.WithY(alcoon.Velocity.Y + alcoon.Gravity);
                return this;
            }

            alcoon.Facing = alcoon.TowardPlayer;
            alcoon._walks = true;
            alcoon.Play(alcoon.FacingNamed("walking"), restart: true);
            alcoon._cyclesLeft = alcoon.Values.FirstPacingCycles;
            return new Pacing();
        }
    }

    /// <summary>It paces back and forth.</summary>
    private sealed class Pacing : State<Alcoon>
    {
        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon)
        {
            alcoon.MoveDownBy(Pixels.FromWhole(alcoon.Values.PacingDrop));
            if (Math.Abs(alcoon._hideX - alcoon.Position.X.Whole) >= alcoon.Values.HideDistance)
            {
                alcoon._walks = false;
                alcoon.Velocity = new PixelVelocity(Pixels.Zero, -Pixels.FromNumber(alcoon.Values.HideJumpSpeed));
                alcoon.Play(alcoon.FacingNamed("airborne"), restart: true);
                return new HoppingBack();
            }

            // It breathes fire only once its cycles are paced out and Samus is on the side it faces.
            if (alcoon._cyclesLeft > 0 || alcoon.TowardPlayer != alcoon.Facing)
                return this;
            alcoon.Play(alcoon.FacingNamed("fire"), restart: true);
            return new Breathing();
        }
    }

    /// <summary>It stands and breathes its fireballs, until its timeline sets it pacing again.</summary>
    private sealed class Breathing : State<Alcoon>
    {
        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon) => this;
    }

    /// <summary>Far enough from where it hides, it hops up, to the top of its hop.</summary>
    private sealed class HoppingBack : State<Alcoon>
    {
        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon)
        {
            alcoon.Position += new PixelOffset(Pixels.Zero, alcoon.Velocity.Y);
            alcoon.Velocity = alcoon.Velocity.WithY(alcoon.Velocity.Y + alcoon.Gravity);
            return alcoon.Velocity.Y.IsNegative ? this : new DroppingBack();
        }
    }

    /// <summary>It drops through the floor to where it hides.</summary>
    private sealed class DroppingBack : State<Alcoon>
    {
        /// <inheritdoc/>
        public override State<Alcoon> Step(Alcoon alcoon)
        {
            alcoon.Position += new PixelOffset(Pixels.Zero, alcoon.Velocity.Y);
            if (alcoon.Position.Y.Whole < alcoon._hideY)
            {
                alcoon.Velocity = alcoon.Velocity.WithY(alcoon.Velocity.Y + alcoon.Gravity);
                return this;
            }

            // Its whole pixels go back to where it hides; the part of a pixel it is at stays.
            alcoon.Position = new PixelPosition(alcoon.Position.X.WithWhole(alcoon._hideX), alcoon.Position.Y.WithWhole(alcoon._hideY));
            return new Hiding();
        }
    }

    /// <summary>
    /// Takes one stride the way it faces, then is put where sloped ground has it under its middle; a wall turns it
    /// round and starts its pacing over. Before it has first come out it strides nowhere, and is only put so.
    /// </summary>
    protected virtual void TakeStride()
    {
        if (_walks && MoveAcrossBy(Facing.Toward(Pixels.FromWhole(Values.Stride)), StridesAcross).Blocked)
        {
            // The other walk is taken up at its first stride, past the cue that would stride again at once.
            Facing = Facing.Opposite();
            ResumeTimeline(new TimelineMark(Facing == Facing.Left ? "walking_left" : "walking_right", 0, 1));
            return;
        }

        // A move across of no distance meets nothing, and ends as every move across that climbs such ground does.
        MoveAcrossBy(Pixels.Zero, Moves);
    }
}
