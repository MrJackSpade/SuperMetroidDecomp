using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Ridley's fight aboard Ceres station, the baby Metroid's capsule in its claws. It hovers, then
/// breathes fire, lunges at Samus or swoops across the room, and hovers again. After enough hits it makes as if to
/// leave, drops the capsule, snatches it back up and flies off; if Samus's energy runs low it simply goes. Once it is
/// gone the station's self-destruct begins, which is for others to run: it tells them so.
/// Where play is not held to the cartridge's (<see cref="Settings.CartridgePlay"/>) hits kill it instead (#5052), more of
/// them (<see cref="HitsToEndFight"/>):
/// it blows apart, the capsule falls to the floor and stays there, and the self-destruct begins.
/// </summary>
/// <remarks>
/// As well as what both fights share it plays "ceres_lunge_left", "ceres_lunge_right", "retrieve_baby_left",
/// "retrieve_baby_right", "fireballing_end_left" and "fireballing_end_right"; the first four have the cue "claws:"
/// and "standing", "half" or "extended", which says how its claws hang. Its visual "Baby" is the capsule,
/// the first of its visuals and so drawn behind all the rest of it: while it is unseen the capsule shows alone, and
/// once it has faded in it holds the capsule in front of itself no more than its claws do. The capsule
/// plays "baby_idle" and "baby_expressive"; their cue "reacts" livens it when it is falling, and "cries" has it cry
/// or, as often as not when it is still, settle. Under its data's "colours", "own" is the change of its own pictures' colours it shows once it has shown itself. Its "health_bands" each give the
/// fewest "hits" in a band and the "colours" it shows from then on, while it fights, in place of its own.
/// </remarks>
[ModOverridable]
public partial class CeresRidley : Ridley
{
    /// <summary>Ridley as he is aboard Ceres station, the capsule in his claws.</summary>
    public CeresRidley()
    {
        _ceresPhase = new StateMachine<CeresRidley>(this, new LiftoffAccelerating());
        _baby = new StateMachine<CeresRidley>(this, new InArms());
    }

    /// <summary>Aboard Ceres the cartridge's own answer to his shots lets a plasma beam fly on through him.</summary>
    /// <param name="hit">The shot's hit, which makes no difference.</param>
    /// <param name="part">The part of him the shot met, which makes no difference.</param>
    public override bool Stops(Hit hit, Collider part) => false;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part) => CeresTakeHit(hit, part);

    /// <inheritdoc/>
    protected override void ReadFightValues()
    {
        _ownColours = ColourChange.From(Values.Colours.Own ?? throw new InvalidDataException("Ridley aboard Ceres must be given colours of his own."));
        ReadCeresBands();
    }

    /// <inheritdoc/>
    protected override ColourChange FightColours => _ceresBandColours ?? _ownColours;

    /// <inheritdoc/>
    protected override void EnterFight() => EnterCeres();

    /// <inheritdoc/>
    protected override void BehaveFight(bool hurt) => BehaveOnCeres();

    /// <inheritdoc/>
    protected override void OnOpeningRoar() => _roarHold = Values.RoarHoldUpdates;

    /// <inheritdoc/>
    protected override bool MayTakeOff() => --_roarHold <= 0;

    /// <inheritdoc/>
    protected override void OnLiftOff() => _ceresPhase.ChangeTo(new LiftoffAccelerating());

    /// <inheritdoc/>
    protected override string? CutFireballingShort() => CeresCutFireballingShort();

    /// <inheritdoc/>
    protected override void OnMoving(PixelPosition proposed) => ShakeOnHittingWall(proposed);

    /// <summary>Acts on the cue that is its alone: how its claws hang, which its lunge and its reach for the capsule say.</summary>
    /// <param name="cue">The cue, its name and what follows it.</param>
    protected override void OnOwnCue(Cue cue)
    {
        switch (cue[0])
        {
            case "claws":
                ClawHeight = cue[1] switch
                {
                    "standing" => Claws.Standing,
                    "half" => Claws.Half,
                    "extended" => Claws.Extended,
                    _ => throw new InvalidOperationException($"Ridley's claws have no height \"{cue[1]}\"."),
                };
                break;

            default:
                base.OnOwnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override bool TailMayWhip => _fighting;

    /// <summary>The things told once it has flown off, so that the station's last moments may begin.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenGone { get; set; } = [];

    /// <summary>What is told "killed" once it has been killed and its capsule lies on the floor, before those that wait for it to be gone are told: what records that it was killed here.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenKilled { get; set; } = [];

    /// <summary>What they are told.</summary>
    [Export]
    public virtual string GoneMessage { get; set; } = "";

    /// <summary>Its own colours, once it has shown itself.</summary>
    private ColourChange _ownColours = ColourChange.None;

    /// <summary>The bands of hits taken that show a look of its health, most hits first.</summary>
    private readonly List<CeresBand> _ceresBands = [];

    /// <summary>The colours of the band of hits it shows, or none before the first.</summary>
    private ColourChange? _ceresBandColours;

    /// <summary>A band of the hits it has taken, and the look it has in it.</summary>
    /// <param name="Hits">The fewest hits in the band, where its fight takes as many as on the cartridge.</param>
    /// <param name="Colours">The colours it shows from then on.</param>
    protected internal sealed record CeresBand(int Hits, ColourChange Colours);

    /// <summary>The name of the visual that is the capsule.</summary>
    private const string CapsuleVisual = "Baby";

    /// <summary>Where it hovers between its attacks aboard Ceres.</summary>
    protected virtual PixelPosition HoverPoint => PixelPosition.FromWhole(Values.HoverPoint.X, Values.HoverPoint.Y);

    /// <summary>Where it makes for as it leaves Ceres, above the room.</summary>
    protected virtual PixelPosition RetreatPoint => PixelPosition.FromWhole(Values.RetreatPoint.X, Values.RetreatPoint.Y);

    /// <summary>What it is doing in its fight aboard Ceres, each stage of it a state of its own.</summary>
    private readonly StateMachine<CeresRidley> _ceresPhase;

    /// <summary>Whether its fight aboard Ceres is on, from its leaving the ground until it is beaten or leaves: its tail may lash and its look goes by its hits.</summary>
    private bool _fighting;

    /// <summary>How many more updates it goes on with what it is doing aboard Ceres, where that has a length.</summary>
    private int _ceresTimer;

    /// <summary>How many more updates it hovers, unless it comes to its hovering place first.</summary>
    private int _hoverWait;

    /// <summary>How many more updates it may spend too high to breathe fire before it swoops instead.</summary>
    private int _fireballWait;

    /// <summary>How many more updates it holds its opening roar aboard Ceres before it takes off.</summary>
    private int _roarHold;

    /// <summary>How many hits it has taken aboard Ceres.</summary>
    private int _hits;

    /// <summary>How many times the hits its data gives it takes now: once where play is held to the cartridge's (#5394).</summary>
    protected virtual int HitsTimes => Settings.CartridgePlay.Holds(Room.Session) ? 1 : Values.OwnPlayHitsTimes;

    /// <summary>How many hits end its fight aboard Ceres now, driving it off or killing it.</summary>
    public virtual int HitsToEndFight => Values.HitsToDriveOff * HitsTimes;

    /// <summary>Where it was as it began to breathe fire, which it wavers about.</summary>
    private PixelPosition _fireballBase;

    /// <summary>Where the capsule is, each stage of it a state of its own.</summary>
    private readonly StateMachine<CeresRidley> _baby;

    /// <summary>The capsule's place in the room.</summary>
    private PixelPosition _babyPosition;

    /// <summary>How fast the capsule falls; none while it is held or lies.</summary>
    private Pixels _babyFall;

    /// <summary>What the capsule plays; null until he has come into his room.</summary>
    private TimelinePlayer? _babyTimeline;

    /// <summary>What a hit does to it aboard Ceres.</summary>
    /// <param name="hit">The hit, any of which counts as one, whatever its harm.</param>
    /// <param name="part">The part of it the hit met; its tail stops none.</param>
    /// <returns>What became of the hit.</returns>
    protected virtual HitResult CeresTakeHit(Hit hit, Collider part)
    {
        // Aboard Ceres his tail stops nothing: the cartridge resolves the tail's armour against her shots only in
        // Norfair, so here a shot passes the tail and may go on to strike him.
        if (IsTailArmour(part))
            return HitResult.Ignored;
        // Its health is not touched here; each hit only counts toward driving it off, or killing it.
        FlashFor(Values.HitFlashUpdates);
        _hits++;
        // The look of its health shows at once.
        ShowCeresBand();
        ShowColours();
        return HitResult.Hurt;
    }

    /// <summary>Reads the bands of the hits he takes aboard Ceres.</summary>
    protected virtual void ReadCeresBands()
    {
        _ceresBands.Clear();
        _ceresBands.AddRange(Values.HealthBands.Select(band => new CeresBand(
            band.Hits ?? throw new InvalidDataException("A band of Ridley's aboard Ceres must give the hits it holds from."),
            ColourChange.From(band.Colours))).OrderByDescending(band => band.Hits));
        if (_ceresBands.Count == 0)
            throw new InvalidDataException("Ridley must be given the bands of hits taken that show a look of his health.");
    }

    /// <summary>While it fights, takes the colours of the band its hits have reached; before the first its own stay.</summary>
    protected virtual void ShowCeresBand()
    {
        if (!_fighting)
            return;
        int times = HitsTimes;
        if (_ceresBands.FirstOrDefault(band => _hits >= band.Hits * times) is { } reached)
            _ceresBandColours = reached.Colours;
    }

    /// <summary>Sets it up for its fight aboard Ceres.</summary>
    protected virtual void EnterCeres()
    {
        Position = PixelPosition.FromWhole(Values.StartPlace.X, Values.StartPlace.Y);
        Facing = Facing.Left;
        PlayFacing("standing");
        Tail.WhipWhenIdle(true);
        _baby.ChangeTo(new InArms());
        _babyPosition = Position + PixelOffset.FromWhole(Values.BabyInArms.X, Values.BabyInArms.Y);
        _babyTimeline = new TimelinePlayer(Timelines.Get("baby_idle"));
        Room.Sounds.RequestMusic("");
    }

    /// <summary>Aboard Ceres its fireballing may be cut short: the timeline to play instead, or none.</summary>
    /// <returns>The timeline's name; none to go on breathing fire.</returns>
    protected virtual string? CeresCutFireballingShort()
    {
        // With Samus nearly spent it stops breathing fire.
        if (Room.Player.Inventory.Amount(Inventory.Energy) >= Values.SamusLowEnergy)
            return null;
        _ceresTimer = Values.FireCutShortUpdates;
        return $"fireballing_end_{Side}";
    }

    /// <summary>Aboard Ceres, flying hard into the left wall shakes the room.</summary>
    /// <param name="proposed">Where its speed would take it, were nothing to stop it.</param>
    protected virtual void ShakeOnHittingWall(PixelPosition proposed)
    {
        // Flying hard into the left wall shakes the room.
        Pixels fastest = Velocity.X.Abs() > Velocity.Y.Abs() ? Velocity.X.Abs() : Velocity.Y.Abs();
        if (proposed.X.Whole < FlightBounds.Position.X && fastest >= Values.WallShakeSpeed)
            Room.Shake(Values.WallShakeStrength, Values.WallShakeUpdates, ShakeWay.Across, ShakeReach.BackdropsAndThings);
    }

    /// <summary>One update of it aboard Ceres.</summary>
    protected virtual void BehaveOnCeres()
    {
        Player samus = Room.Player;
        StepPieces();
        if (!HasLiftedOff)
            StepReveal();
        else
            StepCeresFight(samus);
        if (_ceresPhase.Current is Gone)
            return;
        if (IsInMotion)
        {
            StepBody();
            // Now and then its tail curls tighter or looser: when the upper half of the number last drawn is as
            // great as it can be, by as much as its lowest digits say.
            RandomDraw chance = Random.Last;
            if (chance.Part(8, 8) == 255)
                Tail.LinkSpacing = Values.CurlLeastSpacing + chance.Part(0, 4);
            ShowCeresBand();
        }

        StepBaby();
    }

    /// <summary>One update of its fight.</summary>
    /// <param name="samus">The player it lunges at, whose low energy sends it off.</param>
    protected virtual void StepCeresFight(Player samus)
    {
        _ceresPhase.Step();
    }

    /// <summary>It rises faster and faster from the floor.</summary>
    private sealed class LiftoffAccelerating : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            int y = ridley.Position.Y.Whole;
            ridley.Velocity = ridley.Velocity.WithY(ridley.Velocity.Y - ridley.Values.LiftOffGain);
            if (y >= ridley.Values.LiftOffSlowsAbove)
                return ridley._ceresPhase.Current;
            ridley._ceresPhase.ChangeTo(new LiftoffDecelerating());
            return new LiftoffDecelerating().Step(ridley);
        }
    }

    /// <summary>Its rise slows, and its fight begins at the end of it.</summary>
    private sealed class LiftoffDecelerating : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            int y = ridley.Position.Y.Whole;
            ridley.Velocity = ridley.Velocity.WithY(ridley.Velocity.Y + ridley.Values.LiftOffSlowing);
            if (y >= ridley.Values.LiftOffEndsAbove)
                return ridley._ceresPhase.Current;
            ridley.BeginHover();
            ridley._fighting = true;
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It hovers before chance picks what it does next, or its fight is over.</summary>
    private sealed class Hovering : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            Player samus = ridley.Room.Player;
            if (ridley._hits >= ridley.HitsToEndFight)
            {
                ridley._fighting = false;
                if (!Settings.CartridgePlay.Holds(ridley.Room.Session))
                {
                    ridley.IsIntangible = true;
                    ridley.PlayFacing("death_roar");
                    ridley._ceresTimer = ridley.Values.DeathRoarUpdates;
                    ridley._ceresPhase.ChangeTo(new CeresPhaseDeathRoar());
                    return new CeresPhaseDeathRoar().Step(ridley);
                }

                ridley._ceresPhase.ChangeTo(new FakeRetreatMove());
                return new FakeRetreatMove().Step(ridley);
            }

            if (samus.Inventory.Amount(Inventory.Energy) < ridley.Values.SamusLowEnergy)
            {
                ridley._fighting = false;
                ridley.BeginRetreat();
                return new Retreat().Step(ridley);
            }

            RidleyValues values = ridley.Values;
            ridley.FlyPlainlyToward(ridley.HoverPoint, values.CeresHoverDivisor);
            if (!ridley.IsNear(ridley.HoverPoint, values.ArrivalReach, values.ArrivalReach) && --ridley._hoverWait > 0)
                return ridley._ceresPhase.Current;
            // Of sixteen chances six are to breathe fire, five to lunge and five to swoop, as its data has them.
            int roll = ridley.Random.Last.Part(0, 4);
            ridley._ceresPhase.ChangeTo(roll >= values.LungeRollFrom && roll < values.LungeRollBelow ? new LungeSetup()
                : roll >= values.SwoopRollFrom && roll < values.SwoopRollBelow ? new CeresPhaseSwoopSetup() : new FireballMove());
            ridley._fireballWait = values.FireballWaitUpdates;
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It goes to the height it breathes fire from.</summary>
    private sealed class FireballMove : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            int y = ridley.Position.Y.Whole;
            Pixels least = ridley.Values.FireballLeastSpeed;
            ridley.Velocity = ridley.Velocity.WithY(ridley.Velocity.Y.IsNegative
                ? (ridley.Velocity.Y < -least ? ridley.Velocity.Y : -least)
                : (ridley.Velocity.Y > least ? ridley.Velocity.Y : least));
            ridley.FlyPlainlyToward(PixelPosition.FromWhole(ridley.Position.X.Whole, ridley.Values.FireballHeight), ridley.Values.FireballDivisor);
            if (y < ridley.Values.FireballTooHigh)
            {
                if (--ridley._fireballWait <= 0)
                    ridley._ceresPhase.ChangeTo(new CeresPhaseSwoopSetup());
                return ridley._ceresPhase.Current;
            }

            if (y >= ridley.Values.FireballTooLow)
                return ridley._ceresPhase.Current;
            ridley._fireballBase = PixelPosition.FromWhole(ridley.Position.X.Whole, y);
            ridley.PlayFacing("fireballing");
            ridley._ceresTimer = ridley.Values.FireballUpdates;
            ridley._ceresPhase.ChangeTo(new FireballShooting());
            return new FireballShooting().Step(ridley);
        }
    }

    /// <summary>It wavers there breathing fire.</summary>
    private sealed class FireballShooting : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            // It wavers about where it began to breathe fire.
            RandomDraw draw = ridley.Random.Last;
            int waver = draw.Part(15, 1) == 1 ? -draw.Part(0, 3) : draw.Part(0, 3);
            ridley.FlyPlainlyToward(ridley._fireballBase + PixelOffset.FromWhole(waver, waver + (waver < 0 ? 1 : 0)), ridley.Values.FireballDivisor);
            if (--ridley._ceresTimer <= 0)
                ridley.BeginHover();
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It begins a lunge.</summary>
    private sealed class LungeSetup : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.PlayFacing("ceres_lunge");
            ridley._ceresTimer = ridley.Values.LungeUpdates;
            ridley._ceresPhase.ChangeTo(new Lunge());
            return new Lunge().Step(ridley);
        }
    }

    /// <summary>It lunges to just over Samus.</summary>
    private sealed class Lunge : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            Player samus = ridley.Room.Player;
            PixelPosition over = samus.Position.Y.Whole < ridley.Values.LungeHighSamus
                ? PixelPosition.FromWhole(samus.Position.X.Whole, ridley.Values.LungeHighest)
                : PixelPosition.FromWhole(samus.Position.X.Whole, samus.Position.Y.Whole - ridley.Values.LungeAboveSamus);
            ridley.FlyPlainlyToward(over, ridley.Values.LungeDivisor);
            bool reached = ridley.IsNear(over, ridley.Values.LungeReach, ridley.Values.LungeReach);
            if (--ridley._ceresTimer <= 0 || reached)
                ridley.BeginHover();
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It begins a swoop.</summary>
    private sealed class CeresPhaseSwoopSetup : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override string Name => "SwoopSetup";

        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.SwoopHeading = 0;
            ridley._ceresPhase.ChangeTo(new SwoopMove());
            ridley.Tail.WhipWhenIdle(false);
            return new SwoopMove().Step(ridley);
        }
    }

    /// <summary>It goes to where its swoop starts.</summary>
    private sealed class SwoopMove : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.FlyPlainlyToward(PixelPosition.FromWhole(ridley.Values.SwoopStartPoint.X, ridley.Values.SwoopStartPoint.Y), ridley.Values.SwoopStartDivisor);
            if (ridley.Position.Y.Whole < ridley.Values.SwoopBeginsAbove)
            {
                (ridley._ceresTimer, ridley.SwoopHeading) = (ridley.Values.CeresSwoopDive.Updates, 0);
                ridley._ceresPhase.ChangeTo(new SwoopDive());
            }
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It dives from there, its heading turned a little leftward.</summary>
    private sealed class SwoopDive : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            if (ridley.CeresSwoop(ridley.Values.CeresSwoopDive.Turn, ridley.Values.CeresSwoopDive.Heading, ridley.Values.CeresSwoopSweep.Updates))
                ridley._ceresPhase.ChangeTo(new SwoopSweep());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It sweeps leftward across the room.</summary>
    private sealed class SwoopSweep : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            if (ridley.CeresSwoop(ridley.Values.CeresSwoopSweep.Turn, ridley.Values.CeresSwoopSweep.Heading, ridley.Values.CeresSwoopClimb.Updates))
                ridley._ceresPhase.ChangeTo(new CeresPhaseSwoopClimb());
            if (ridley._ceresPhase.Current is CeresPhaseSwoopClimb)
                ridley.Tail.OrderWhip();
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It turns upward, its tail lashing.</summary>
    private sealed class CeresPhaseSwoopClimb : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override string Name => "SwoopClimb";

        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            if (ridley.CeresSwoop(ridley.Values.CeresSwoopClimb.Turn, ridley.Values.CeresSwoopClimb.Heading, ridley.Values.CeresSwoopFinalClimb.Updates))
                ridley._ceresPhase.ChangeTo(new SwoopFinalClimb());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It turns the last of the way up, and hovers again.</summary>
    private sealed class SwoopFinalClimb : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.SetSwoopSpeed(ridley.Values.CeresSwoopFinalClimb.Turn, true, ridley.Values.CeresSwoopFinalClimb.Heading, ridley.Values.CeresSwoopSpeed);
            if (--ridley._ceresTimer > 0)
                return ridley._ceresPhase.Current;
            ridley.BeginHover();
            ridley.Tail.WhipWhenIdle(true);
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>Beaten, it makes for the right side as if to leave.</summary>
    private sealed class FakeRetreatMove : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.FlyPlainlyToward(PixelPosition.FromWhole(ridley.Values.FakeRetreatPoint.X, ridley.Values.FakeRetreatPoint.Y), ridley.Values.RetreatDivisor);
            if (ridley.Position.X.Whole >= ridley.Values.FakeRetreatAcross)
                ridley._ceresPhase.ChangeTo(new FakeRetreatRising());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It rises, and lets the capsule drop.</summary>
    private sealed class FakeRetreatRising : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.RaiseCeiling();
            ridley.FlyPlainlyToward(ridley.RetreatPoint, ridley.Values.RetreatDivisor);
            if (ridley.Position.Y.Whole >= ridley.Values.DropsBabyAbove)
                return ridley._ceresPhase.Current;
            ridley._baby.ChangeTo(new Dropping());
            ridley._ceresTimer = ridley.Values.BeforeRetrievingUpdates;
            ridley._ceresPhase.ChangeTo(new WaitBeforeRetrieving());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It hangs a moment without the capsule.</summary>
    private sealed class WaitBeforeRetrieving : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            if (--ridley._ceresTimer > 0)
                return ridley._ceresPhase.Current;
            ridley.PlayFacing("retrieve_baby");
            ridley._ceresPhase.ChangeTo(new RetrieveBaby());
            return new RetrieveBaby().Step(ridley);
        }
    }

    /// <summary>It goes down after the capsule and takes it in its feet.</summary>
    private sealed class RetrieveBaby : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            RidleyValues values = ridley.Values;
            ridley.FlyPlainlyToward(ridley._babyPosition - PixelOffset.FromWhole(values.RetrieveFrom.X, values.RetrieveFrom.Y), values.RetrieveDivisor);
            PixelOffset fromFeet = ridley._babyPosition - (ridley.Position + PixelOffset.FromWhole(values.BabyInFeet.X, values.BabyInFeet.Y));
            if (Math.Abs(fromFeet.X.Whole) >= values.RetrieveReach || Math.Abs(fromFeet.Y.Whole) >= values.RetrieveReach)
                return ridley._ceresPhase.Current;
            ridley._baby.ChangeTo(new InFeet());
            ridley.Velocity = ridley.Velocity.WithY(values.RetrieveVelocity);
            ridley.BeginRetreat();
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It flies up out of the room.</summary>
    private sealed class Retreat : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.FlyPlainlyToward(ridley.RetreatPoint, ridley.Values.RetreatDivisor);
            if (ridley.Position.Y.Whole >= ridley.Values.GoneAbove)
                return ridley._ceresPhase.Current;
            ridley._ceresTimer = ridley.Values.GoneDelayUpdates;
            ridley._ceresPhase.ChangeTo(new RetreatDelay());
            return new RetreatDelay().Step(ridley);
        }
    }

    /// <summary>It is out of the room, for a while before it is gone.</summary>
    private sealed class RetreatDelay : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            if (ridley._ceresTimer > 0 && --ridley._ceresTimer > 0)
                return ridley._ceresPhase.Current;
            ridley.Velocity = PixelVelocity.Zero;
            ridley.Tail.Do(RidleyTail.Doing.None);
            ridley._ceresPhase.ChangeTo(new HandingOver());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>On its next update it is gone, and says so.</summary>
    private sealed class HandingOver : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            // The update after its delay ends it is gone, and says so: what it tells begins on this update.
            ridley._ceresPhase.ChangeTo(new Gone());
            ridley.TellGone();
            ridley.Vanish();
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It has flown off.</summary>
    private sealed class Gone : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>Killed, it roars as it is drawn back to where it hovers.</summary>
    private sealed class CeresPhaseDeathRoar : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override string Name => "DeathRoar";

        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.FlyPlainlyToward(ridley.HoverPoint, ridley.Values.DeathDivisor);
            if (--ridley._ceresTimer > 0)
                return ridley._ceresPhase.Current;
            ridley.Velocity = PixelVelocity.Zero;
            ridley.BeginExploding();
            ridley._ceresTimer = ridley.Values.DeathExplosionsUpdates;
            ridley._ceresPhase.ChangeTo(new CeresPhaseDeathExplosions());
            return new CeresPhaseDeathExplosions().Step(ridley);
        }
    }

    /// <summary>Blasts break out over it.</summary>
    private sealed class CeresPhaseDeathExplosions : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override string Name => "DeathExplosions";

        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley.Explode();
            if (--ridley._ceresTimer > 0)
                return ridley._ceresPhase.Current;
            ridley.BreakUp();
            ridley._ceresPhase.ChangeTo(new CeresPhaseDeathBreakup());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It is in pieces, and lets the capsule go.</summary>
    private sealed class CeresPhaseDeathBreakup : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override string Name => "DeathBreakup";

        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            // Its pieces show from this update on, in its place, and the capsule falls from where it held it.
            // It is left on a whole pixel, so that the capsule, which is shown from its place, lies where it lands.
            ridley.Explode();
            ridley.IsInMotion = false;
            ridley.Position = PixelPosition.FromWhole(ridley.Position.X.Whole, ridley.Position.Y.Whole);
            ridley.HideAllButCapsule();
            ridley._baby.ChangeTo(new Dropping());
            ridley._ceresPhase.ChangeTo(new CapsuleFalling());
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>The capsule and its pieces fall.</summary>
    private sealed class CapsuleFalling : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            if (ridley._baby.Current is not Lying || ridley.PiecesStillFall)
                return ridley._ceresPhase.Current;
            // It stays in the room for the capsule's sake, which is one of its visuals.
            ridley._ceresPhase.ChangeTo(new Dead());
            ridley.Tell(ridley.ToldWhenKilled, "killed");
            ridley.TellGone();
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>It is dead, and stays only for the capsule that lies there.</summary>
    private sealed class Dead : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            return ridley._ceresPhase.Current;
        }
    }

    /// <summary>Tells those that wait for it that it is gone.</summary>
    protected virtual void TellGone()
    {
        this.Tell(ToldWhenGone, GoneMessage);
    }

    /// <summary>Hides all of it but the capsule, as it breaks up.</summary>
    protected virtual void HideAllButCapsule()
    {
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>().Where(visual => visual.Name != CapsuleVisual))
            visual.SetShown(false);
    }

    /// <summary>One update of a leg of its swoop, turning leftward toward a heading. Says when its time is up, and whoever asked goes on to the next leg.</summary>
    /// <param name="turn">How far its heading turns an update, in 256ths of a 256th of a turn.</param>
    /// <param name="heading">The heading it turns no further than, in the same, from straight down toward the right.</param>
    /// <param name="nextUpdates">How many updates the leg that follows lasts.</param>
    /// <returns>True once the leg is over.</returns>
    protected virtual bool CeresSwoop(int turn, int heading, int nextUpdates)
    {
        SetSwoopSpeed(turn, true, heading, Values.CeresSwoopSpeed);
        if (--_ceresTimer > 0)
            return false;
        _ceresTimer = nextUpdates;
        return true;
    }

    /// <summary>Has it hover, before chance picks its next attack.</summary>
    protected virtual void BeginHover()
    {
        _hoverWait = Values.HoverWaitUpdates;
        _ceresPhase.ChangeTo(new Hovering());
    }

    /// <summary>Has it leave Ceres for good, up out of the room.</summary>
    protected virtual void BeginRetreat()
    {
        _ceresPhase.ChangeTo(new Retreat());
        RaiseCeiling();
    }

    /// <summary>Lets it fly up out of the room.</summary>
    protected virtual void RaiseCeiling()
    {
        Rect2I bounds = FlightBounds;
        FlightBounds = new Rect2I(bounds.Position.X, -Values.RetreatCeiling, bounds.Size.X, bounds.End.Y + Values.RetreatCeiling);
    }

    /// <summary>Moves the capsule: in its arms or its feet, or falling to the floor.</summary>
    protected virtual void StepBaby()
    {
        _baby.Step();

        if (_babyTimeline is not { } timeline)
            return;
        foreach (string cue in timeline.Step())
        {
            if (cue == "reacts")
            {
                // It reacts only once it is falling.
                if (_babyFall.IsZero)
                    continue;
                _babyTimeline = new TimelinePlayer(Timelines.Get("baby_expressive"));
                break;
            }

            if (cue != "cries")
                throw Cue.Unknown(cue, "The capsule's baby");
            if (_babyFall.IsZero && Random.Last.Part(0, 1) == 1)
            {
                _babyTimeline = new TimelinePlayer(Timelines.Get("baby_idle"));
                break;
            }

            Sound(Values.BabyCrySound);
        }

        if (GetNodeOrNull<ActorVisual>(CapsuleVisual) is not { } visual)
            return;
        PixelOffset from = _babyPosition - Position;
        visual.Position = new Vector2(from.X.Whole, from.Y.Whole);
        visual.Show(_babyTimeline.Shown);
    }

    /// <summary>In its arms.</summary>
    private sealed class InArms : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley._babyPosition = ridley.Position + PixelOffset.FromWhole(ridley.Values.BabyInArms.X, ridley.Values.BabyInArms.Y);
            return ridley._baby.Current;
        }
    }

    /// <summary>In its feet, once it has snatched it back up.</summary>
    private sealed class InFeet : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley._babyPosition = ridley.Position + PixelOffset.FromWhole(ridley.Values.BabyInFeet.X, ridley.Values.BabyInFeet.Y);
            return ridley._baby.Current;
        }
    }

    /// <summary>Just let go of, to fall from this update.</summary>
    private sealed class Dropping : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley._babyPosition = PixelPosition.FromWhole(ridley._babyPosition.X.Whole, ridley._babyPosition.Y.Whole);
            ridley._babyFall = Pixels.Zero;
            ridley._baby.ChangeTo(new Dropped());
            return ridley._baby.Current.Step(ridley);
        }
    }

    /// <summary>On its way to the floor.</summary>
    private sealed class Dropped : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            ridley._babyFall += ridley.Values.BabyFallGain;
            ridley._babyPosition += new PixelOffset(Pixels.Zero, ridley._babyFall);
            if (ridley._babyPosition.Y.Whole < ridley.Values.BabyFloor)
                return ridley._baby.Current;
            ridley._babyPosition = PixelPosition.FromWhole(ridley._babyPosition.X.Whole, ridley.Values.BabyFloor);
            ridley._babyFall = Pixels.Zero;
            ridley._baby.ChangeTo(new Lying());
            return ridley._baby.Current;
        }
    }

    /// <summary>On the floor.</summary>
    private sealed class Lying : State<CeresRidley>
    {
        /// <inheritdoc/>
        public override State<CeresRidley> Step(CeresRidley ridley)
        {
            return ridley._baby.Current;
        }
    }
}
