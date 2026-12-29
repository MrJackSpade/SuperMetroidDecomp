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
/// A Powamp: a little creature under a balloon. It rests, puffs its balloon up, drifts up a way, wobbling, lets the
/// air out and sinks back. The grapple beam can latch onto it, and while it is held it climbs further and stays up.
/// When it dies its balloon swells and it bursts into eight spikes.
/// </summary>
/// <remarks>
/// Its timelines are "body_slow" and "body_fast", and for the visual named "Balloon" the timelines "deflated",
/// "inflating", "inflating_from_halfway" and "sinking", whose cues "pose:deflated", "pose:halfway" and "pose:full"
/// say how full the balloon is. Its data gives how far above the body the balloon sits in each pose under
/// "balloon_heights", and its wobble under "wiggle". Its shot is "spike".
/// </remarks>
[ModOverridable]
public partial class Powamp : Enemy, ILatchable
{
    /// <inheritdoc/>
    public override PowampValues Values => (PowampValues)base.Values;

    /// <inheritdoc/>
    protected override PowampValues NewValues() => new();

    /// <summary>How far above where it rests it climbs while the grapple beam holds it, in pixels.</summary>
    [Export]
    public virtual int GrappleTravelDistance { get; set; } = 64;

    /// <summary>Whether nothing can touch it: neither Samus nor her shots.</summary>
    [Export]
    public virtual bool Untouchable { get; set; }

    /// <summary>How high its balloon stands above it on each timeline, in pixels, by the timeline's name.</summary>
    private readonly Dictionary<string, int> _balloonHeights = new(StringComparer.Ordinal);

    /// <summary>The steps of its wobble, each how far across from where it rests, in pixels; gone through in order and round again.</summary>
    private readonly List<int> _wiggle = [];

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Powamp> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Powamp()
    {
        _doing = new StateMachine<Powamp>(this, new Resting());
    }

    /// <summary>The updates left of its rest, its puffing up, its letting the air out, or its last moments.</summary>
    private Countdown _wait;

    /// <summary>The updates left before its wobble next takes a step.</summary>
    private Countdown _wiggleWait = Countdown.Of(1);

    /// <summary>The step of its wobble it takes next, by its place among <see cref="_wiggle"/>.</summary>
    private int _wiggleStep;

    /// <summary>Its speed down as it drifts up or sinks, in pixels an update; less than nothing for up.</summary>
    private Pixels _downSpeed;

    /// <summary>Where it was placed, on whole pixels: where it rests, and what its climb and its wobble are measured from.</summary>
    private PixelPosition _rest;

    /// <summary>What steps its balloon's timeline; null until it has entered its room.</summary>
    private TimelinePlayer? _balloon;

    /// <summary>How full its balloon is, "deflated", "halfway" or "full", as its timeline last said or as it was started in.</summary>
    private string _pose = "halfway";

    /// <summary>Whether its balloon is empty or emptying, and not filling: a fatal hit then has it swell again.</summary>
    private bool _balloonSinking = true;

    /// <summary>Whether the grapple beam holds it.</summary>
    private bool _latched;

    /// <summary>Whether Samus's own body killed it, so that it throws its spikes as it dies and not after its balloon swells.</summary>
    private bool _burstsAsItDies;

    /// <summary>Whether the grapple beam can take hold of it now: while it is alive, not dying, and can be touched.</summary>
    public virtual bool CanBeLatched => !IsDead && !IsDying && !Untouchable;

    /// <summary>Where the grapple beam holds it: at its middle.</summary>
    public virtual PixelPosition LatchPoint => Position;

    /// <summary>Called as the grapple beam takes hold of it.</summary>
    /// <param name="at">Where in the room the beam's end is.</param>
    public virtual void Latched(PixelPosition at) => _latched = true;

    /// <summary>Called as the grapple beam lets go of it.</summary>
    public virtual void Unlatched() => _latched = false;

    /// <summary>
    /// One untouchable, or on its way to bursting, lets every hit pass. It still counts as one that can be hit, as the
    /// cartridge's goes on heeding Samus then, so the time a hit left it unhittable for runs on.
    /// </summary>
    /// <param name="hit">What struck it, answered as its data's reactions say while it can be touched.</param>
    /// <param name="part">The collider it met: its body's or its balloon's.</param>
    public override HitResult TakeHit(Hit hit, Collider part) =>
        Untouchable || IsDying ? HitResult.Ignored : base.TakeHit(hit, part);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _balloonHeights.Clear();
        foreach ((string pose, int height) in Values.BalloonHeights)
            _balloonHeights[pose] = height;
        _wiggle.Clear();
        _wiggle.AddRange(Values.Wiggle);
        if (_wiggle.Count == 0)
            throw new InvalidDataException("A Powamp must be given at least one wiggle offset.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _rest = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _wait = Countdown.Of(Values.RestUpdates);
        Play("body_slow");
        StartBalloon("deflated", sinking: true, pose: "halfway");
        ShowBalloon();
    }

    /// <summary>
    /// Has it sinking back to rest by <paramref name="downSpeed"/> an update, its balloon emptied and its wobble on
    /// <paramref name="wiggleStep"/> with <paramref name="wiggleWait"/> updates of that step's wait left, as play begun
    /// where a Powamp is under way meets one sinking.
    /// </summary>
    /// <param name="downSpeed">How fast it sinks, in pixels an update.</param>
    /// <param name="wiggleStep">The step of its wobble it takes next, counted from nought among those its data lists.</param>
    /// <param name="wiggleWait">The updates left before it takes that step, at least 1.</param>
    internal virtual void SinkFrom(Pixels downSpeed, int wiggleStep, int wiggleWait)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(wiggleStep);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(wiggleStep, _wiggle.Count);
        ArgumentOutOfRangeException.ThrowIfLessThan(wiggleWait, 1);
        _downSpeed = downSpeed;
        _doing.ChangeTo(new Sinking());
        (_wiggleStep, _wiggleWait) = (wiggleStep, Countdown.Of(wiggleWait));
        Play("body_fast");
        StartBalloon("deflated", sinking: true, pose: "deflated");
        ShowBalloon();
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        // Killed by Samus's own body, it dies there and then and bursts as it goes; anything else swells its balloon
        // first. Her shots name her as their source as her body does, so it is the hit's kinds that tell the two apart.
        if (hit.CarriesAny(Game.Data.HitKinds.OfHerBody))
        {
            _burstsAsItDies = true;
            return true;
        }

        _doing.ChangeTo(new FatallyHit());
        return false;
    }

    /// <summary>
    /// Killed by Samus's body, it bursts once its remains are made, so that its explosion takes its place among the
    /// room's places before its spikes do, as the cartridge's touch kills it before the spikes are thrown.
    /// </summary>
    protected override void OnDied()
    {
        if (_burstsAsItDies)
            Burst();
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!Untouchable && !IsDying)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();
    }

    /// <summary>It rests where it was placed, its balloon empty.</summary>
    private sealed class Resting : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (Countdown.EndsOnStep(ref powamp._wait))
            {
                powamp.StartBalloon("inflating", sinking: false, pose: "deflated");
                powamp._doing.ChangeTo(new Inflating());
                powamp._wait = Countdown.Of(powamp.Values.InflationUpdates);
            }

            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>It puffs its balloon up.</summary>
    private sealed class Inflating : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (Countdown.EndsOnStep(ref powamp._wait))
            {
                powamp._doing.ChangeTo(new Rising());
                powamp._downSpeed = -Pixels.FromNumber(powamp.Values.RiseSpeed);
                powamp.Play("body_fast", restart: true);
            }

            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>It drifts up, wobbling.</summary>
    private sealed class Rising : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (powamp._latched)
            {
                powamp._doing.ChangeTo(new HeldRising());
                powamp.Rise(held: true);
            }
            else
            {
                powamp.Rise(held: false);
            }

            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>It is as high as it goes, and drifts on until its wobble is back in the middle.</summary>
    private sealed class FinishingWiggle : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            powamp.FinishWiggle(held: false);
            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>The grapple beam holds it, and it drifts up, wobbling, further than it would.</summary>
    private sealed class HeldRising : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (!powamp._latched)
                powamp._doing.ChangeTo(new FinishingWiggle());
            else
                powamp.Rise(held: true);
            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>Held, it is as high as it goes, and drifts on until its wobble is back in the middle.</summary>
    private sealed class HeldFinishingWiggle : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (!powamp._latched)
                powamp._doing.ChangeTo(new FinishingWiggle());
            else
                powamp.FinishWiggle(held: true);
            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>Held, it stays up until it is let go.</summary>
    private sealed class HeldResting : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (!powamp._latched)
                powamp.StartDeflating();
            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>It lets the air out of its balloon where it hangs.</summary>
    private sealed class Deflating : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (Countdown.EndsOnStep(ref powamp._wait))
            {
                powamp._doing.ChangeTo(new Sinking());
                powamp._downSpeed = Pixels.FromNumber(powamp.Values.SinkSpeed);
            }

            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>It sinks back to where it rests.</summary>
    private sealed class Sinking : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            powamp.MoveDownBy(powamp._downSpeed);
            if (powamp.Position.Y.Whole >= powamp._rest.Y.Whole)
            {
                powamp.Position = new PixelPosition(powamp.Position.X, powamp.Position.Y.WithWhole(powamp._rest.Y.Whole));
                powamp._doing.ChangeTo(new Resting());
                powamp._wait = Countdown.Of(powamp.Values.RestUpdates);
                powamp.Play("body_slow", restart: true);
            }

            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>A hit has emptied its health, and on its next turn its balloon begins to swell for the last time.</summary>
    private sealed class FatallyHit : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            // A balloon that was emptying swells again before the end.
            if (powamp._balloonSinking && powamp._pose == "halfway")
                powamp.StartBalloon("inflating_from_halfway", sinking: false, pose: "deflated");
            else if (powamp._balloonSinking && powamp._pose == "deflated")
                powamp.StartBalloon("inflating", sinking: false, pose: "deflated");
            powamp._doing.ChangeTo(new Dying());
            powamp._wait = Countdown.Of(powamp.Values.DeathDelay);
            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>It waits out its last moments, and then bursts.</summary>
    private sealed class Dying : State<Powamp>
    {
        /// <inheritdoc/>
        public override State<Powamp> Step(Powamp powamp)
        {
            if (Countdown.EndsOnStep(ref powamp._wait))
            {
                // It dies in the explosion the place its burst's last spike took names, as the cartridge reads
                // the number that spike's making left behind: the second and third places name two of their own,
                // and every other place, or a last spike the room had no place for, the first.
                powamp.Die(powamp.Burst() switch
                {
                    1 => powamp.Values.BurstDeathSecondPlace,
                    2 => powamp.Values.BurstDeathThirdPlace,
                    _ => powamp.Values.BurstDeath,
                });
                return powamp._doing.Current;
            }

            powamp.ShowBalloon();
            return powamp._doing.Current;
        }
    }

    /// <summary>Whether a fatal hit has landed and it is on its way to bursting.</summary>
    protected virtual bool IsDying => _doing.Current is FatallyHit or Dying;

    /// <summary>Climbs one update, wobbling, until it is as high as it goes or something stops it.</summary>
    /// <param name="held">Whether the grapple beam holds it, which has it climb the distance it is placed with and stay up after.</param>
    protected virtual void Rise(bool held)
    {
        Wiggle(stopWhenCentred: false);
        bool stopped = MoveDownBy(_downSpeed).Blocked;
        bool highEnough = _rest.Y.Whole - (held ? GrappleTravelDistance : Values.RiseDistance) >= Position.Y.Whole;
        if (!stopped && !highEnough)
            return;
        if (_wiggle[_wiggleStep] != 0)
            _doing.ChangeTo(held ? new HeldFinishingWiggle() : new FinishingWiggle());
        else if (held)
            _doing.ChangeTo(new HeldResting());
        else
            StartDeflating();
    }

    /// <summary>Carries on climbing until its wobble is back in the middle.</summary>
    /// <param name="held">Whether the grapple beam holds it, so that it then stays up and does not let its air out.</param>
    protected virtual void FinishWiggle(bool held)
    {
        if (!Wiggle(stopWhenCentred: true))
            MoveDownBy(_downSpeed);
        else if (held)
            _doing.ChangeTo(new HeldResting());
        else
            StartDeflating();
    }

    /// <summary>
    /// Moves its wobble on when the step it is on has lasted long enough. Asked to stop when centred, it returns true
    /// once it has come to a step in the middle, and stays there.
    /// </summary>
    /// <param name="stopWhenCentred">Whether it is to stop at a step in the middle; otherwise it wobbles on and false is returned.</param>
    /// <returns>True once it has come to rest in the middle.</returns>
    protected virtual bool Wiggle(bool stopWhenCentred)
    {
        if (_wiggleWait.IsOver)
            return false;
        _wiggleWait = _wiggleWait.Stepped();
        if (_wiggleWait.IsRunning)
            return false;
        _wiggleWait = Countdown.Of(Values.WiggleStepUpdates);
        Position = new PixelPosition(Position.X.WithWhole(_rest.X.Whole + _wiggle[_wiggleStep]), Position.Y);
        if (stopWhenCentred && _wiggle[_wiggleStep] == 0)
            return true;
        _wiggleStep = (_wiggleStep + 1) % _wiggle.Count;
        return false;
    }

    /// <summary>Starts letting the air out of its balloon.</summary>
    protected virtual void StartDeflating()
    {
        _doing.ChangeTo(new Deflating());
        _wait = Countdown.Of(Values.InflationUpdates);
        StartBalloon("sinking", sinking: true, pose: "full");
    }

    /// <summary>Starts the balloon on one of its timelines, in the pose it has until the timeline says otherwise.</summary>
    /// <param name="timeline">The timeline, by its name among the definition's <c>timelines</c>.</param>
    /// <param name="sinking">Whether the balloon is empty or emptying on it, and not filling.</param>
    /// <param name="pose">How full it is at first: "deflated", "halfway" or "full".</param>
    protected virtual void StartBalloon(string timeline, bool sinking, string pose)
    {
        _balloon = new TimelinePlayer(Timelines.Get(timeline));
        _balloonSinking = sinking;
        _pose = pose;
    }

    /// <summary>Moves the balloon on by one update and puts it above the body, as high as its pose says.</summary>
    protected virtual void ShowBalloon()
    {
        if (_balloon is null || GetNodeOrNull<ActorVisual>("Balloon") is not { } visual)
            return;
        foreach (string cue in _balloon.Step())
        {
            if (cue.StartsWith("pose:", StringComparison.Ordinal))
                _pose = cue["pose:".Length..];
            else
                throw Cue.Unknown(cue, $"The Powamp \"{Name}\"'s balloon");
        }

        if (!_balloonHeights.TryGetValue(_pose, out int height))
            throw new InvalidOperationException($"The Powamp \"{Name}\" has no balloon height for the pose \"{_pose}\".");
        visual.Position = new Vector2(0, height);
        visual.Show(_balloon.Shown);
        if (GetNodeOrNull<Collider>("BalloonHurtbox") is { } hurtbox)
            hurtbox.Rect = new PixelRect(-hurtbox.Size.X / 2, height - hurtbox.Size.Y / 2, hurtbox.Size.X, hurtbox.Size.Y);
    }

    /// <summary>
    /// Throws its eight spikes out, one each way, and returns the place the last of them took among the room's places
    /// for what the enemies launch, counted from none; null when the room had no place for it.
    /// </summary>
    /// <returns>The place's number; none where the room had no place for the last of them.</returns>
    protected virtual int? Burst()
    {
        GetNodeOrNull<ActorVisual>("Balloon")?.SetShown(false);
        Pixels push = Pixels.FromNumber(Values.SpikeQuickening);
        (int Across, int Down)[] ways = [(-1, -1), (-1, 0), (-1, 1), (0, 1), (1, 1), (1, 0), (1, -1), (0, -1)];
        PixelPosition from = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        int? last = null;
        foreach ((int across, int down) in ways)
            last = Compatibility.CartridgeEnemySlots.Of(Room).PlaceOf(Fire("spike", from, new PixelVelocity(push * across, push * down)));
        return last;
    }
}
