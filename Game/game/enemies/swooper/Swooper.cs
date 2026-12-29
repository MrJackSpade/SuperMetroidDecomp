using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A swooper with a tail of flame: it perches until Samus comes within reach across and chance lets it go, then
/// swoops down at her in an arc, and climbs back up until it meets the ceiling. The Geruta and the Holtz are both
/// this scene with their own data files. Its flames are a thing of the room in their own right, placed after it
/// (<see cref="SwooperFlames"/>): it only says which flames it shows and how far below it they lie.
/// </summary>
/// <remarks>
/// Its timelines are "idle", "takeoff", "dive", "climb_start", "climb" and, where its landing takes a moment,
/// "land". The cue "finished" marks the end of a timeline that leads on to the next thing; "flames_down" and
/// "flames_up" show the flames under a diving or climbing body and "flames_off" hides them, each cue's number after a
/// colon saying how far below the body they are. Its flames' timelines are "flames_down" and "flames_up", which
/// its flames play from its data file.
/// </remarks>
[ModOverridable]
public partial class Swooper : Enemy
{
    /// <inheritdoc/>
    public override SwooperValues Values => (SwooperValues)base.Values;

    /// <inheritdoc/>
    protected override SwooperValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Swooper> _doing;

    /// <summary>A swooper, perched.</summary>
    public Swooper() => _doing = new StateMachine<Swooper>(this, new Perched());

    /// <summary>Whether a timeline has given the cue "finished" that nothing has yet acted on.</summary>
    private bool _finished;

    /// <summary>The timeline of the flames its cues last asked for, "flames_down" or "flames_up"; null once they are put out.</summary>
    private string? _flames;

    /// <summary>The timeline of the flames it shows now, by name; null while it shows none, as while it idles.</summary>
    public virtual string? FlamesShown => Playing != "idle" ? _flames : null;

    /// <summary>How far below it its flames lie, in pixels.</summary>
    public virtual int FlamesBelow { get; private set; }

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("idle");

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "finished":
                _finished = true;
                break;
            case "flames_down" or "flames_up":
                FlamesBelow = parts.Length > 1 ? parts.Whole(1) : FlamesBelow;
                _flames = parts[0];
                break;
            case "flames_off":
                _flames = null;
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <summary>The number it drew on this update, as it draws one every update, whatever it is doing.</summary>
    private RandomDraw _drawn;

    /// <inheritdoc/>
    protected override void Behave()
    {
        // It draws a number every update, whatever it is doing.
        _drawn = Random.Draw();
        _doing.Step();
    }

    /// <summary>It perches until Samus is within reach across and chance lets it go.</summary>
    private sealed class Perched : State<Swooper>
    {
        /// <inheritdoc/>
        public override State<Swooper> Step(Swooper swooper)
        {
            // Chance holds it back when the lowest digit of each half of the number drawn is clear.
            RandomDraw drawn = swooper._drawn;
            bool heldBack = drawn.Part(0, 1) == 0 && drawn.Part(8, 1) == 0;
            if (heldBack || !swooper.PlayerWithinAcross(swooper.Values.Reach))
            {
                if (swooper._finished || swooper.Values.IdlesWheneverPerched)
                    swooper.Play("idle");
                swooper._finished = false;
                return this;
            }

            // The same number picks a fast or a slow swoop.
            double dive = drawn.Part(2, 1) == 1 ? swooper.Values.SlowDiveSpeed : swooper.Values.DiveSpeed;
            swooper.Velocity = new PixelVelocity(
                swooper.TowardPlayer.Toward(Pixels.FromNumber(swooper.Values.AcrossSpeed)), Pixels.FromNumber(dive));
            swooper.Play("takeoff");
            return new TakingOff();
        }
    }

    /// <summary>It sets itself to swoop, until its timeline's cue "finished".</summary>
    private sealed class TakingOff : State<Swooper>
    {
        /// <inheritdoc/>
        public override State<Swooper> Step(Swooper swooper)
        {
            if (!swooper._finished)
                return this;
            swooper._finished = false;
            swooper.Play("dive");
            swooper.Sound(swooper.Values.DiveSound);
            return new Diving();
        }
    }

    /// <summary>It swoops down, its fall slowing, until it bottoms out or meets a floor.</summary>
    private sealed class Diving : State<Swooper>
    {
        /// <inheritdoc/>
        public override State<Swooper> Step(Swooper swooper)
        {
            if (swooper.MoveAcross(swooper.MovesAcross).Blocked)
                swooper.Velocity = swooper.Velocity.WithX(-swooper.Velocity.X);
            if (swooper.MoveDown(swooper.Moves).Blocked)
            {
                swooper.BeginClimb();
                return swooper._doing.Current;
            }

            swooper.Velocity = swooper.Velocity.WithY(swooper.Velocity.Y - Pixels.FromNumber(swooper.Values.Lift));
            if (swooper.Velocity.Y.IsNegative)
                swooper.BeginClimb();
            return swooper._doing.Current;
        }
    }

    /// <summary>It climbs, faster and faster, until it meets the ceiling.</summary>
    private sealed class Climbing : State<Swooper>
    {
        /// <inheritdoc/>
        public override State<Swooper> Step(Swooper swooper)
        {
            if (swooper.MoveAcross(swooper.MovesAcross).Blocked)
                swooper.Velocity = swooper.Velocity.WithX(-swooper.Velocity.X);
            if (swooper.MoveDown(swooper.Moves).Blocked)
            {
                // An animation's finish is kept until it is taken, through the landing: one its climb's start gave
                // ends a landing at once.
                if (swooper.Timelines.Has("land"))
                    swooper.Play("land");
                return new Landing();
            }

            swooper.Velocity = swooper.Velocity.WithY(swooper.Velocity.Y - Pixels.FromNumber(swooper.Values.Lift));
            if (swooper._finished)
            {
                swooper._finished = false;
                swooper.Play("climb");
            }

            return this;
        }
    }

    /// <summary>It settles at the ceiling, for as long as its landing's timeline takes, or one update where it has none.</summary>
    private sealed class Landing : State<Swooper>
    {
        /// <inheritdoc/>
        public override State<Swooper> Step(Swooper swooper)
        {
            // With no timeline of its own the landing takes this one update and leaves the finish to the perch.
            if (!swooper.Timelines.Has("land"))
                return new Perched();
            if (!swooper._finished)
                return this;
            swooper._finished = false;
            return new Perched();
        }
    }

    /// <summary>Starts the climb back to the perch.</summary>
    protected virtual void BeginClimb()
    {
        Velocity = Velocity.WithY(-Pixels.FromNumber(Values.ReturnSpeed));
        Play("climb_start");
        _doing.ChangeTo(new Climbing());
        Sound(Values.ReturnSound);
    }
}
