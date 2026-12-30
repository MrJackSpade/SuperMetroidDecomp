using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the two nails Kraid flicks off. It sets off a while after it is placed, even while Kraid is still rising,
/// and again a while after Kraid has grown to its full height. It drifts across the room on a slant,
/// turning back from the walls, the floor and ceiling, and Kraid's own body. As likely as not one starts from the far
/// left instead, waiting there unseen until the top spike has passed. It can be shot down, and breaks on Samus when
/// it hits her; another follows.
/// </summary>
/// <remarks>It plays "spinning". Its data gives "ledges": the left edge of Kraid's body it turns back from, for each height below "top".</remarks>
[ModOverridable]
public partial class KraidNail : Enemy, IKraidPart
{
    /// <inheritdoc/>
    public override KraidNailValues Values => (KraidNailValues)base.Values;

    /// <inheritdoc/>
    protected override KraidNailValues NewValues() => new();

    /// <summary>How many updates after Kraid has grown it sets off again.</summary>
    [Export]
    public virtual int FirstLaunchDelay { get; set; } = 64;

    /// <summary>Where one that starts from the far left waits, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I FarLeftStart { get; set; }

    /// <summary>
    /// The left edge of Kraid's body, from his place, that turns it back at heights below each "Top" from his place, in
    /// pixels: the first that holds is taken.
    /// </summary>
    private readonly List<(int Top, int Left)> _ledges = [];

    /// <summary>The Kraid it belongs to; null until its first turn finds him.</summary>
    private Kraid? _kraid;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<KraidNail> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public KraidNail()
    {
        _phase = new StateMachine<KraidNail>(this, new WaitBeforeLaunch());
    }

    /// <summary>How many more updates it waits before it sets off.</summary>
    private int _wait;

    /// <summary>Whether it is out of play, waiting unseen at the far left.</summary>
    private bool _away;

    /// <summary>Whether it has taken note that Kraid stands at his full height, as one made after he has grown has from the start.</summary>
    private bool _kraidHadGrown;

    /// <summary>The colours of Kraid's parts last shown on it.</summary>
    private ColourChange? _colours;

    /// <summary>Whether it started from the far left this time.</summary>
    public virtual bool StartedFarLeft { get; private set; }

    /// <summary>The speed it flies at.</summary>
    public virtual PixelVelocity Flight { get; private set; }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _ledges.Clear();
        _ledges.AddRange(Values.Ledges.Select(ledge => (ledge.Top, ledge.Left)));
        if (_ledges.Count == 0)
            throw new InvalidDataException("A nail of Kraid's must be given at least one ledge of his body.");
    }

    /// <summary>
    /// It can be hit except while it is out of play, waiting at the far left for the top spike: then nothing reaches
    /// it, and the time a hit left it unhittable for stands still.
    /// </summary>
    /// <param name="side">The side the hit comes from.</param>
    public override bool IsHitBy(HitSide side) => !_away && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        Play("spinning");
        // It is placed unseen but in play: until it first sets off, the cartridge's nail is only hidden, and is still
        // touched and shot where it was placed.
        Visual?.SetShown(false);
        // One that follows another is made in Kraid's parts' colours, as the old game's nail takes the shading its
        // place was left in. As the room is set up, Kraid shows them on the nails as he enters it.
        GroupMembers.OfType<Kraid>().FirstOrDefault()?.ShowPartColoursOn(this);
        // Its wait to set off starts as it is placed, whether or not Kraid has grown: as in the old game, it may fly
        // while Kraid is still rising, out of the view.
        _wait = Values.LaunchDelay;
        _phase.ChangeTo(new WaitBeforeLaunch());
    }

    /// <summary>A touch of Kraid's arm is nothing to a nail.</summary>
    public virtual void ArmTouched()
    {
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!_away)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void OnTouchedPlayer() => Die();

    /// <summary>Whether the hit that killed it was a blow of Samus's own body, which has its death run twice.</summary>
    private bool _killedByHerBody;

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        _killedByHerBody = hit.CarriesAny(Game.Data.HitKinds.OfHerBody);
        return true;
    }

    /// <inheritdoc/>
    protected override void OnDied()
    {
        // The cartridge's nail runs its death after its touch wherever the touch left its place taken. A blow of her
        // body that killed a nail another follows leaves the place waiting for that other, so the death runs again on
        // it: its explosion, the small one, stands at the room's corner and drops nothing. It is a death's remains
        // all the same: it is heard, and holds one of the room's places while it plays and for the pause a spent
        // drop keeps. (It counts a second kill too, which nothing in Kraid's room reads.)
        if (_killedByHerBody && RespawnsWhenKilled)
        {
            Sound(SoundOfDeath);
            Room.Spawn(Remains.Of(FrameTimeline.Read(Room.Content, Values.SecondDeathEffect), PixelPosition.Origin, DropTable.Nothing));
        }
    }

    /// <summary>
    /// Shows it in the colours of Kraid's parts at once, in place of those it showed before. A change is worked out for
    /// it by the picture it shows, so while it shows none it is shown none.
    /// </summary>
    /// <param name="colours">The change of colours Kraid's parts are in; nothing is done where it is the one last shown.</param>
    [ModName("take_kraids_colours")]
    public virtual void ShowColours(ColourChange colours)
    {
        ArgumentNullException.ThrowIfNull(colours);
        if (Visual is not { } visual || visual.Picture.Length == 0 || ReferenceEquals(_colours, colours))
            return;
        colours.ShowOn(visual, nameof(Kraid));
        _colours = colours;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_kraid is null)
        {
            // A nail comes back as a new one after it is shot, and Kraid may have gone meanwhile: its first turn then
            // finds none in the room, and it does as a nail whose Kraid has gone does. No more follow.
            if (GroupMembers.OfType<Kraid>().FirstOrDefault() is not { } found)
            {
                RespawnsWhenKilled = false;
                Die();
                return;
            }

            _kraid = found;
            _kraidHadGrown = found.HasGrown;
        }

        Kraid kraid = _kraid;
        if (!IsInstanceValid(kraid) || kraid.IsFinished)
        {
            // With Kraid gone no more follow.
            RespawnsWhenKilled = false;
            Die();
            return;
        }

        if (kraid.HasGrown && !_kraidHadGrown)
        {
            // As Kraid finishes growing, each nail stops where it is and waits its own time before it sets off again.
            _kraidHadGrown = true;
            _wait = FirstLaunchDelay;
            _phase.ChangeTo(new WaitBeforeLaunch());
        }

        _phase.Step();
    }

    /// <summary>It stands where it is until it is time to set off.</summary>
    private sealed class WaitBeforeLaunch : State<KraidNail>
    {
        /// <inheritdoc/>
        public override State<KraidNail> Step(KraidNail nail)
        {
            if (--nail._wait <= 0)
                nail._phase.ChangeTo(new LaunchStage());
            return nail._phase.Current;
        }
    }

    /// <summary>It sets off on its next turn, from beside Kraid or from the far left.</summary>
    private sealed class LaunchStage : State<KraidNail>
    {
        /// <inheritdoc/>
        public override string Name => "Launch";

        /// <inheritdoc/>
        public override State<KraidNail> Step(KraidNail nail)
        {
            Kraid kraid = nail._kraid!;
            nail.Launch(kraid);
            return nail._phase.Current;
        }
    }

    /// <summary>It waits unseen at the far left until the top spike is far enough right.</summary>
    private sealed class WaitForSpike : State<KraidNail>
    {
        /// <inheritdoc/>
        public override State<KraidNail> Step(KraidNail nail)
        {
            KraidLint? top = nail.GroupMembers.OfType<KraidLint>().MinBy(lint => lint.Height);
            if (top is not null && top.Position.X.Whole < nail.Values.SpikePassedX)
                return nail._phase.Current;
            nail._phase.ChangeTo(new Fly());
            nail.SetAway(false);
            return nail._phase.Current;
        }
    }

    /// <summary>It drifts across the room, turning back from what it meets.</summary>
    private sealed class Fly : State<KraidNail>
    {
        /// <inheritdoc/>
        public override State<KraidNail> Step(KraidNail nail)
        {
            Kraid kraid = nail._kraid!;
            bool turned = nail.MoveAcrossBy(nail.Flight.X, FliesAcross).Blocked;
            if (!turned && !nail.Flight.X.IsNegative && nail.Body is { } body)
                turned = nail.Position.X.Whole + body.Rect.Width / 2 >= kraid.Position.X.Whole + nail.LedgeLeft(nail.Position.Y.Whole - kraid.Position.Y.Whole);
            if (turned)
                nail.Flight = nail.Flight.WithX(-nail.Flight.X);
            if (nail.MoveDownBy(nail.Flight.Y, Flies).Blocked)
                nail.Flight = nail.Flight.WithY(-nail.Flight.Y);
            return nail._phase.Current;
        }
    }

    /// <summary>Sets it off: leftward, and up or down, whichever its fellow is not going.</summary>
    /// <param name="kraid">Its Kraid, beside whose body it sets off unless it starts from the far left.</param>
    protected virtual void Launch(Kraid kraid)
    {
        KraidNail? fellow = GroupMembers.OfType<KraidNail>().FirstOrDefault();
        bool fellowRising = fellow is not null && fellow.Flight.Y.IsNegative;
        Flight = new PixelVelocity(Pixels.FromWhole(-Values.FlightSpeed), Pixels.FromWhole(fellowRising ? Values.FlightSpeed : -Values.FlightSpeed));
        _phase.ChangeTo(new Fly());
        SetAway(false);
        if (Random.Last.Part(0, 1) != 1 || fellow is { StartedFarLeft: true })
        {
            // It starts beside Kraid's body, on a block's edge, below the arm.
            StartedFarLeft = false;
            int y = kraid.ArmPosition.Y.Whole + Values.BelowArm;
            int x = (kraid.Position.X.Whole - Values.LaunchReach) / 16 * 16;
            Position = PixelPosition.FromWhole(x, y);
            return;
        }

        StartedFarLeft = true;
        Position = PixelPosition.FromWhole(FarLeftStart.X, FarLeftStart.Y);
        Flight = new PixelVelocity(Pixels.FromWhole(Values.FlightSpeed), Pixels.Zero);
        _phase.ChangeTo(new WaitForSpike());
        SetAway(true);
    }

    /// <summary>The left edge of Kraid's body that turns it back, from Kraid's place, at a height from Kraid's place.</summary>
    /// <param name="relativeY">How far below Kraid's place the nail is, in pixels; above, where less than nothing.</param>
    /// <returns>How far across from Kraid's place the edge is, in pixels.</returns>
    protected virtual int LedgeLeft(int relativeY)
    {
        foreach ((int top, int left) in _ledges)
        {
            if (top < relativeY)
                return left;
        }

        return Values.PastLedgesLeft;
    }

    /// <summary>Puts it out of play, unseen and untouchable, or brings it back.</summary>
    /// <param name="away">Whether it is out of play from now on.</param>
    protected virtual void SetAway(bool away)
    {
        _away = away;
        Visual?.SetShown(!away);
    }

    /// <summary>
    /// How its flight is tried, as the cartridge moves an enemy: only where each move would end, and sloped ground that
    /// holds things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Flies =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>How its flight across is tried: as the rest of it, and such sloped ground is no part of it.</summary>
    private static readonly MoveOptions FliesAcross = Flies with { Slopes = SlopeTreatment.IgnoreMiddleHeld };
}
