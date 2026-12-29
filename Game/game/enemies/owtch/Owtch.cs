using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An Owtch: a spiny shellfish that crawls back and forth along the sand, and now and then, by chance, burrows under
/// it for a while and comes up again heading either way. Its shell turns shots and bombs away except while it walks
/// left.
/// </summary>
/// <remarks>
/// Its timelines are "moving_left" and "moving_right", each of which starts with the cue "move:left" or "move:right"
/// that sets it walking that way.
/// </remarks>
[ModOverridable]
public partial class Owtch : Enemy
{
    /// <inheritdoc/>
    public override OwtchValues Values => (OwtchValues)base.Values;

    /// <inheritdoc/>
    protected override OwtchValues NewValues() => new();

    /// <summary>What an Owtch is doing.</summary>
    public enum Doing
    {
        /// <summary>Walking left.</summary>
        MovingLeft,

        /// <summary>Walking right.</summary>
        MovingRight,

        /// <summary>Waiting under the sand.</summary>
        Underground,

        /// <summary>Burrowing down.</summary>
        Sinking,

        /// <summary>Coming up.</summary>
        Rising,

        /// <summary>Turning round at the left end of its walk.</summary>
        TurningAtLeftEnd,
    }

    /// <summary>What it is doing when the room is entered: walking left or right, sinking, or underground.</summary>
    [Export]
    public virtual Doing StartsBy { get; set; }

    /// <summary>How many updates it stays under the sand.</summary>
    [Export]
    public virtual int UndergroundWait { get; set; } = 64;

    /// <summary>How far it walks each update, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 0.5;

    /// <summary>How far to either side of where it is placed it walks, in pixels.</summary>
    [Export]
    public virtual int TravelDistance { get; set; } = 32;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Owtch> _doing;

    /// <summary>An Owtch, walking left until its room says how it starts.</summary>
    public Owtch() => _doing = new StateMachine<Owtch>(this, new MovingLeft());

    /// <summary>The updates left of its stay under the sand.</summary>
    private Countdown _underground;

    /// <summary>The updates left of its burrowing down or coming up, a pixel each.</summary>
    private Countdown _burrow;

    /// <summary>Where across the room its walk left ends, in pixels.</summary>
    private int _leftEnd;

    /// <summary>Where across the room its walk right ends, in pixels.</summary>
    private int _rightEnd;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _underground = Countdown.Of(UndergroundWait);
        _leftEnd = Position.X.Whole - TravelDistance;
        _rightEnd = Position.X.Whole + TravelDistance;
        Play(StartsBy switch
        {
            Doing.MovingLeft or Doing.Underground => "moving_left",
            Doing.MovingRight or Doing.Sinking => "moving_right",
            _ => throw new InvalidOperationException($"The Owtch \"{Name}\" cannot start by {StartsBy}."),
        });
        _doing.ChangeTo(StartsBy switch
        {
            Doing.MovingLeft => new MovingLeft(),
            Doing.MovingRight => new MovingRight(),
            Doing.Underground => new Underground(),
            _ => new Sinking(),
        });
        if (StartsBy == Doing.Underground)
            Position += PixelOffset.FromWhole(0, Values.BurialDepth);
        else if (StartsBy == Doing.Sinking)
            _burrow = Countdown.Of(Values.BurialDepth);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "move:left")
            _doing.ChangeTo(new MovingLeft());
        else if (cue == "move:right")
            _doing.ChangeTo(new MovingRight());
        else
            base.OnCue(cue);
    }

    /// <summary>
    /// While it does anything but walk left or turn at the left end of its walk, its shell takes in a beam, a missile,
    /// a super missile or a bomb with no harm and nothing shown, though a plasma beam flies on through it. A power bomb
    /// or Samus's body meets no shell, and is answered as its reactions say whatever it is doing. The shell is the
    /// answer of that name in its data.
    /// </summary>
    protected override string ShieldedAs => _doing.Current is MovingLeft or TurningAtLeftEnd ? "" : "shell";

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>Has it burrow down from its next turn on.</summary>
    protected virtual void BeginSinking()
    {
        _doing.ChangeTo(new Sinking());
        _burrow = Countdown.Of(Values.BurialDepth);
    }

    /// <summary>Has it walk one way from its next turn on.</summary>
    /// <param name="way">The way it walks.</param>
    protected virtual void WalkOff(Facing way) => _doing.ChangeTo(way == Facing.Left ? new MovingLeft() : new MovingRight());

    /// <summary>Walking left.</summary>
    private sealed class MovingLeft : State<Owtch>
    {
        /// <inheritdoc/>
        public override State<Owtch> Step(Owtch owtch)
        {
            owtch.Position -= new PixelOffset(Pixels.FromNumber(owtch.Speed), Pixels.Zero);
            if (owtch.Position.X.Whole < owtch._leftEnd)
                owtch._doing.ChangeTo(new TurningAtLeftEnd());
            owtch.MaybeSink();
            return owtch._doing.Current;
        }
    }

    /// <summary>Walking right.</summary>
    private sealed class MovingRight : State<Owtch>
    {
        /// <inheritdoc/>
        public override State<Owtch> Step(Owtch owtch)
        {
            owtch.Position += new PixelOffset(Pixels.FromNumber(owtch.Speed), Pixels.Zero);

            // At the right end it heads back without turning its picture round.
            if (owtch.Position.X.Whole >= owtch._rightEnd)
                owtch._doing.ChangeTo(new MovingLeft());
            owtch.MaybeSink();
            return owtch._doing.Current;
        }
    }

    /// <summary>Waiting under the sand.</summary>
    private sealed class Underground : State<Owtch>
    {
        /// <inheritdoc/>
        public override State<Owtch> Step(Owtch owtch)
        {
            if (owtch._underground.IsOver)
                return this;
            owtch._underground = owtch._underground.Stepped();
            if (owtch._underground.IsRunning)
                return this;
            owtch._burrow = Countdown.Of(owtch.Values.BurialDepth);
            return new Rising();
        }
    }

    /// <summary>Burrowing down.</summary>
    private sealed class Sinking : State<Owtch>
    {
        /// <inheritdoc/>
        public override State<Owtch> Step(Owtch owtch)
        {
            owtch.Position += PixelOffset.FromWhole(0, 1);
            owtch._burrow = owtch._burrow.Stepped();
            if (owtch._burrow.IsRunning)
                return this;
            owtch._underground = Countdown.Of(owtch.UndergroundWait);
            return new Underground();
        }
    }

    /// <summary>Coming up.</summary>
    private sealed class Rising : State<Owtch>
    {
        /// <inheritdoc/>
        public override State<Owtch> Step(Owtch owtch)
        {
            owtch.Position -= PixelOffset.FromWhole(0, 1);
            owtch._burrow = owtch._burrow.Stepped();
            if (owtch._burrow.IsRunning)
                return this;

            // Which way it comes up heading is read from the number last drawn.
            return owtch.Random.Last.Part(8, 1) == 1 ? new MovingRight() : new MovingLeft();
        }
    }

    /// <summary>Turning round at the left end of its walk.</summary>
    private sealed class TurningAtLeftEnd : State<Owtch>
    {
        /// <inheritdoc/>
        public override State<Owtch> Step(Owtch owtch)
        {
            owtch.Play("moving_right", restart: true);
            return owtch._doing.Current;
        }
    }

    /// <summary>By chance, a fresh number each update of walking, starts it burrowing.</summary>
    protected virtual void MaybeSink()
    {
        if (((Random.Draw().Part(0, 8) + Updates) & 0xFF) >= Values.SinkChance)
            return;
        BeginSinking();
    }
}
