using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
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
/// "retrieve_baby_right", "fireballing_end_left" and "fireballing_end_right". Its visual "Baby" is the capsule,
/// the first of its visuals and so drawn behind all the rest of it: while it is unseen the capsule shows alone, and
/// once it has faded in it holds the capsule in front of itself no more than its claws do. The capsule
/// plays "baby_idle" and "baby_expressive"; their cue "reacts" livens it when it is falling, and "cries" has it cry
/// or, as often as not when it is still, settle. Under its data's "colours", "own" is the change of its own pictures' colours it shows once it has shown itself. Its "health_bands" each give the
/// fewest "hits" in a band and the "colours" it shows from then on, while it fights, in place of its own.
/// </remarks>
public partial class Ridley
{
    /// <summary>The things told once it has flown off, so that the station's last moments may begin.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenGone { get; set; } = [];

    /// <summary>What they are told.</summary>
    [Export]
    public virtual string GoneMessage { get; set; } = "start";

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

    /// <summary>What it is doing in its fight aboard Ceres, once it has left the ground.</summary>
    protected internal enum CeresPhase
    {
        /// <summary>It rises faster and faster from the floor.</summary>
        LiftoffAccelerating,

        /// <summary>Its rise slows, and its fight begins at the end of it.</summary>
        LiftoffDecelerating,

        /// <summary>It hovers before chance picks what it does next, or its fight is over.</summary>
        Hovering,

        /// <summary>It goes to the height it breathes fire from.</summary>
        FireballMove,

        /// <summary>It wavers there breathing fire.</summary>
        FireballShooting,

        /// <summary>It begins a lunge.</summary>
        LungeSetup,

        /// <summary>It lunges to just over Samus.</summary>
        Lunge,

        /// <summary>It begins a swoop.</summary>
        SwoopSetup,

        /// <summary>It goes to where its swoop starts.</summary>
        SwoopMove,

        /// <summary>It dives from there for eleven updates, three pixels each, its heading turned a little leftward.</summary>
        SwoopDive,

        /// <summary>It sweeps leftward across the room.</summary>
        SwoopSweep,

        /// <summary>It turns upward, its tail lashing.</summary>
        SwoopClimb,

        /// <summary>It turns the last of the way up, and hovers again.</summary>
        SwoopFinalClimb,

        /// <summary>Beaten, it makes for the right side as if to leave.</summary>
        FakeRetreatMove,

        /// <summary>It rises, and lets the capsule drop.</summary>
        FakeRetreatRising,

        /// <summary>It hangs a moment without the capsule.</summary>
        WaitBeforeRetrieving,

        /// <summary>It goes down after the capsule and takes it in its feet.</summary>
        RetrieveBaby,

        /// <summary>It flies up out of the room.</summary>
        Retreat,

        /// <summary>It is out of the room, for a while before it is gone.</summary>
        RetreatDelay,

        /// <summary>On its next update it is gone, and says so.</summary>
        HandingOver,

        /// <summary>It has flown off.</summary>
        Gone,

        /// <summary>Killed, it roars as it is drawn back to where it hovers.</summary>
        DeathRoar,

        /// <summary>Blasts break out over it.</summary>
        DeathExplosions,

        /// <summary>It is in pieces, and lets the capsule go.</summary>
        DeathBreakup,

        /// <summary>The capsule and its pieces fall.</summary>
        CapsuleFalling,

        /// <summary>It is dead, and stays only for the capsule that lies there.</summary>
        Dead,
    }

    /// <summary>Where the baby Metroid's capsule is.</summary>
    protected internal enum Baby
    {
        /// <summary>In its arms.</summary>
        InArms,

        /// <summary>In its feet, once it has snatched it back up.</summary>
        InFeet,

        /// <summary>Just let go of, to fall from this update.</summary>
        Dropping,

        /// <summary>On its way to the floor.</summary>
        Dropped,

        /// <summary>On the floor.</summary>
        Lying,
    }

    /// <summary>The name of the visual that is the capsule.</summary>
    private const string CapsuleVisual = "Baby";

    /// <summary>Where it hovers between its attacks aboard Ceres.</summary>
    private static readonly PixelPosition HoverPoint = PixelPosition.FromWhole(192, 100);

    /// <summary>Where it makes for as it leaves Ceres, above the room.</summary>
    private static readonly PixelPosition RetreatPoint = PixelPosition.FromWhole(192, -128);

    /// <summary>What it is doing in its fight aboard Ceres.</summary>
    private CeresPhase _ceresPhase;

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

    /// <summary>Where the capsule is.</summary>
    private Baby _baby;

    /// <summary>The capsule's place in the room.</summary>
    private PixelPosition _babyPosition;

    /// <summary>How fast the capsule falls; none while it is held or lies.</summary>
    private Pixels _babyFall;

    /// <summary>What the capsule plays; null in Norfair, where there is none.</summary>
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
        Position = PixelPosition.FromWhole(186, 169);
        Facing = Facing.Left;
        PlayFacing("standing");
        Tail.WhipsWhenIdle = true;
        _baby = Baby.InArms;
        _babyPosition = Position + PixelOffset.FromWhole(-16, 22);
        _babyTimeline = new TimelinePlayer(Timelines.Get("baby_idle"));
        Room.Session.Sounds.RequestMusic("");
    }

    /// <summary>Aboard Ceres its fireballing may be cut short: the timeline to play instead, or none.</summary>
    /// <returns>The timeline's name; none to go on breathing fire.</returns>
    protected virtual string? CeresCutFireballingShort()
    {
        // With Samus nearly spent it stops breathing fire.
        if (Room.Player.Inventory.Amount(Inventory.Energy) >= Values.SamusLowEnergy)
            return null;
        _ceresTimer = 9;
        return $"fireballing_end_{Side}";
    }

    /// <summary>Aboard Ceres, flying hard into the left wall shakes the room.</summary>
    /// <param name="proposed">Where its speed would take it, were nothing to stop it.</param>
    protected virtual void ShakeOnHittingWall(PixelPosition proposed)
    {
        // Flying hard into the left wall shakes the room.
        Pixels fastest = Velocity.X.Abs() > Velocity.Y.Abs() ? Velocity.X.Abs() : Velocity.Y.Abs();
        if (proposed.X.Whole < FlightBounds.Position.X && fastest >= Pixels.FromNumber(2.5))
            Room.Shake(3, 12, ShakeWay.Across, ShakeReach.BackdropsAndThings);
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
        if (_ceresPhase == CeresPhase.Gone)
            return;
        if (IsInMotion)
        {
            StepBody();
            // Now and then its tail curls tighter or looser: when the upper half of the number last drawn is as
            // great as it can be, by as much as its lowest digits say.
            RandomDraw chance = Random.Last;
            if (chance.Part(8, 8) == 255)
                Tail.LinkSpacing = 8 + chance.Part(0, 4);
            ShowCeresBand();
        }

        StepBaby();
    }

    /// <summary>One update of its fight.</summary>
    /// <param name="samus">The player it lunges at, whose low energy sends it off.</param>
    protected virtual void StepCeresFight(Player samus)
    {
        int y = Position.Y.Whole;
        switch (_ceresPhase)
        {
            case CeresPhase.LiftoffAccelerating:
                Velocity = Velocity.WithY(Velocity.Y - Pixels.FromNumber(0.0625));
                if (y >= 112)
                    break;
                _ceresPhase = CeresPhase.LiftoffDecelerating;
                goto case CeresPhase.LiftoffDecelerating;

            case CeresPhase.LiftoffDecelerating:
                Velocity = Velocity.WithY(Velocity.Y + Pixels.FromNumber(0.078125));
                if (y >= 80)
                    break;
                BeginHover();
                _fighting = true;
                break;

            case CeresPhase.Hovering:
                if (_hits >= HitsToEndFight)
                {
                    _fighting = false;
                    if (!Settings.CartridgePlay.Holds(Room.Session))
                    {
                        IsIntangible = true;
                        PlayFacing("death_roar");
                        (_ceresPhase, _ceresTimer) = (CeresPhase.DeathRoar, DeathRoarUpdates);
                        goto case CeresPhase.DeathRoar;
                    }

                    _ceresPhase = CeresPhase.FakeRetreatMove;
                    goto case CeresPhase.FakeRetreatMove;
                }

                if (samus.Inventory.Amount(Inventory.Energy) < Values.SamusLowEnergy)
                {
                    _fighting = false;
                    BeginRetreat();
                    goto case CeresPhase.Retreat;
                }

                FlyPlainlyToward(HoverPoint, 16);
                if (!IsNear(HoverPoint, 8, 8) && --_hoverWait > 0)
                    break;
                // Of sixteen chances six are to breathe fire, five to lunge and five to swoop.
                int roll = Random.Last.Part(0, 4);
                _ceresPhase = roll is >= 4 and < 9 ? CeresPhase.LungeSetup : roll is >= 10 and < 15 ? CeresPhase.SwoopSetup : CeresPhase.FireballMove;
                _fireballWait = 48;
                break;

            case CeresPhase.FireballMove:
                Pixels least = Pixels.FromNumber(0.5);
                Velocity = Velocity.WithY(Velocity.Y.IsNegative
                    ? (Velocity.Y < -least ? Velocity.Y : -least)
                    : (Velocity.Y > least ? Velocity.Y : least));
                FlyPlainlyToward(PixelPosition.FromWhole(Position.X.Whole, 88), 16);
                if (y < 80)
                {
                    if (--_fireballWait <= 0)
                        _ceresPhase = CeresPhase.SwoopSetup;
                    break;
                }

                if (y >= 128)
                    break;
                _fireballBase = PixelPosition.FromWhole(Position.X.Whole, y);
                PlayFacing("fireballing");
                (_ceresPhase, _ceresTimer) = (CeresPhase.FireballShooting, 225);
                goto case CeresPhase.FireballShooting;

            case CeresPhase.FireballShooting:
                // It wavers about where it began to breathe fire.
                RandomDraw draw = Random.Last;
                int waver = draw.Part(15, 1) == 1 ? -draw.Part(0, 3) : draw.Part(0, 3);
                FlyPlainlyToward(_fireballBase + PixelOffset.FromWhole(waver, waver + (waver < 0 ? 1 : 0)), 16);
                if (--_ceresTimer <= 0)
                    BeginHover();
                break;

            case CeresPhase.LungeSetup:
                PlayFacing("ceres_lunge");
                (_ceresPhase, _ceresTimer) = (CeresPhase.Lunge, 65);
                goto case CeresPhase.Lunge;

            case CeresPhase.Lunge:
                PixelPosition over = samus.Position.Y.Whole < 132
                    ? PixelPosition.FromWhole(samus.Position.X.Whole, 64)
                    : PixelPosition.FromWhole(samus.Position.X.Whole, samus.Position.Y.Whole - 68);
                FlyPlainlyToward(over, 3);
                bool reached = IsNear(over, 2, 2);
                if (--_ceresTimer <= 0 || reached)
                    BeginHover();
                break;

            case CeresPhase.SwoopSetup:
                (_ceresPhase, SwoopHeading) = (CeresPhase.SwoopMove, 0);
                Tail.WhipsWhenIdle = false;
                goto case CeresPhase.SwoopMove;

            case CeresPhase.SwoopMove:
                FlyPlainlyToward(PixelPosition.FromWhole(192, 80), 15);
                if (Position.Y.Whole < 96)
                    (_ceresPhase, _ceresTimer, SwoopHeading) = (CeresPhase.SwoopDive, 11, 0);
                break;

            case CeresPhase.SwoopDive:
                CeresSwoop(32, -4 * 256, CeresPhase.SwoopSweep, 37);
                break;

            case CeresPhase.SwoopSweep:
                CeresSwoop(512, -64 * 256, CeresPhase.SwoopClimb, 29);
                if (_ceresPhase == CeresPhase.SwoopClimb)
                    Tail.WhipOrdered = true;
                break;

            case CeresPhase.SwoopClimb:
                CeresSwoop(512, -120 * 256, CeresPhase.SwoopFinalClimb, 2);
                break;

            case CeresPhase.SwoopFinalClimb:
                SetSwoopSpeed(768, true, -120 * 256, Pixels.FromWhole(3));
                if (--_ceresTimer > 0)
                    break;
                BeginHover();
                Tail.WhipsWhenIdle = true;
                break;

            case CeresPhase.FakeRetreatMove:
                FlyPlainlyToward(PixelPosition.FromWhole(192, 128), 15);
                if (Position.X.Whole >= 192)
                    _ceresPhase = CeresPhase.FakeRetreatRising;
                break;

            case CeresPhase.FakeRetreatRising:
                RaiseCeiling();
                FlyPlainlyToward(RetreatPoint, 15);
                if (Position.Y.Whole >= 32)
                    break;
                _baby = Baby.Dropping;
                (_ceresPhase, _ceresTimer) = (CeresPhase.WaitBeforeRetrieving, 22);
                break;

            case CeresPhase.WaitBeforeRetrieving:
                if (--_ceresTimer > 0)
                    break;
                PlayFacing("retrieve_baby");
                _ceresPhase = CeresPhase.RetrieveBaby;
                goto case CeresPhase.RetrieveBaby;

            case CeresPhase.RetrieveBaby:
                FlyPlainlyToward(_babyPosition - PixelOffset.FromWhole(10, 56), 4);
                PixelOffset fromFeet = _babyPosition - (Position + PixelOffset.FromWhole(14, 66));
                if (Math.Abs(fromFeet.X.Whole) >= 8 || Math.Abs(fromFeet.Y.Whole) >= 8)
                    break;
                _baby = Baby.InFeet;
                Velocity = Velocity.WithY(Pixels.FromWhole(-2));
                BeginRetreat();
                break;

            case CeresPhase.Retreat:
                FlyPlainlyToward(RetreatPoint, 15);
                if (Position.Y.Whole >= -128)
                    break;
                (_ceresPhase, _ceresTimer) = (CeresPhase.RetreatDelay, 65);
                goto case CeresPhase.RetreatDelay;

            case CeresPhase.RetreatDelay:
                if (_ceresTimer > 0 && --_ceresTimer > 0)
                    break;
                Velocity = PixelVelocity.Zero;
                Tail.Action = RidleyTail.Doing.None;
                _ceresPhase = CeresPhase.HandingOver;
                break;

            case CeresPhase.HandingOver:
                // The update after its delay ends it is gone, and says so: what it tells begins on this update.
                _ceresPhase = CeresPhase.Gone;
                TellGone();
                Vanish();
                break;

            case CeresPhase.DeathRoar:
                FlyPlainlyToward(HoverPoint, 16);
                if (--_ceresTimer > 0)
                    break;
                Velocity = PixelVelocity.Zero;
                BeginExploding();
                (_ceresPhase, _ceresTimer) = (CeresPhase.DeathExplosions, DeathExplosionsUpdates);
                goto case CeresPhase.DeathExplosions;

            case CeresPhase.DeathExplosions:
                Explode();
                if (--_ceresTimer > 0)
                    break;
                BreakUp();
                _ceresPhase = CeresPhase.DeathBreakup;
                break;

            case CeresPhase.DeathBreakup:
                // Its pieces show from this update on, in its place, and the capsule falls from where it held it.
                // It is left on a whole pixel, so that the capsule, which is shown from its place, lies where it lands.
                Explode();
                IsInMotion = false;
                Position = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
                HideAllButCapsule();
                _baby = Baby.Dropping;
                _ceresPhase = CeresPhase.CapsuleFalling;
                break;

            case CeresPhase.CapsuleFalling:
                if (_baby != Baby.Lying || _pieces.Count > 0)
                    break;
                // It stays in the room for the capsule's sake, which is one of its visuals.
                _ceresPhase = CeresPhase.Dead;
                Room.Session.Progress.Record(StoryEvents.CeresRidleyKilled);
                TellGone();
                break;

            case CeresPhase.Gone:
            case CeresPhase.Dead:
                break;

            default:
                throw new InvalidOperationException($"Ridley on Ceres has no phase {_ceresPhase}.");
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

    /// <summary>One update of a leg of its swoop, turning leftward toward a heading. Moves on to the next leg when its time is up.</summary>
    /// <param name="turn">How far its heading turns an update, in 256ths of a 256th of a turn.</param>
    /// <param name="heading">The heading it turns no further than, in the same, from straight down toward the right.</param>
    /// <param name="next">The leg that follows.</param>
    /// <param name="nextUpdates">How many updates that leg lasts.</param>
    protected virtual void CeresSwoop(int turn, int heading, CeresPhase next, int nextUpdates)
    {
        SetSwoopSpeed(turn, true, heading, Pixels.FromWhole(3));
        if (--_ceresTimer <= 0)
            (_ceresPhase, _ceresTimer) = (next, nextUpdates);
    }

    /// <summary>Has it hover, before chance picks its next attack.</summary>
    protected virtual void BeginHover() => (_ceresPhase, _hoverWait) = (CeresPhase.Hovering, 124);

    /// <summary>Has it leave Ceres for good, up out of the room.</summary>
    protected virtual void BeginRetreat()
    {
        _ceresPhase = CeresPhase.Retreat;
        RaiseCeiling();
    }

    /// <summary>Lets it fly up out of the room.</summary>
    protected virtual void RaiseCeiling()
    {
        Rect2I bounds = FlightBounds;
        FlightBounds = new Rect2I(bounds.Position.X, -192, bounds.Size.X, bounds.End.Y + 192);
    }

    /// <summary>Moves the capsule: in its arms or its feet, or falling to the floor.</summary>
    protected virtual void StepBaby()
    {
        switch (_baby)
        {
            case Baby.InArms:
                _babyPosition = Position + PixelOffset.FromWhole(-16, 22);
                break;

            case Baby.InFeet:
                _babyPosition = Position + PixelOffset.FromWhole(14, 66);
                break;

            case Baby.Dropping:
                _babyPosition = PixelPosition.FromWhole(_babyPosition.X.Whole, _babyPosition.Y.Whole);
                _babyFall = Pixels.Zero;
                _baby = Baby.Dropped;
                goto case Baby.Dropped;

            case Baby.Dropped:
                _babyFall += Pixels.FromNumber(0.03125);
                _babyPosition += new PixelOffset(Pixels.Zero, _babyFall);
                if (_babyPosition.Y.Whole < 192)
                    break;
                _babyPosition = PixelPosition.FromWhole(_babyPosition.X.Whole, 192);
                _babyFall = Pixels.Zero;
                _baby = Baby.Lying;
                break;

            case Baby.Lying:
                break;

            default:
                throw new InvalidOperationException($"The capsule has nothing to do called {_baby}.");
        }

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
}
