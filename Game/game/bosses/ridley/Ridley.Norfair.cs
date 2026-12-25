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
/// Ridley's fight in its lair in Norfair. Once it has shown itself and the lava has risen it picks its attacks by what Samus
/// is doing: a long swoop across the room; bouncing on its tail like a pogo stick, breathing fire every other
/// bounce; sweeping from wall to wall when she spin jumps; or lunging to seize her, carry her up and drop her. A
/// power bomb sends it lunging at once, or out of the blast's way. The more it is hurt the harder it flies. With its
/// health gone it fights on until a lunge takes hold of her or ten have missed; then it roars, blows apart, and the
/// lava drains away.
/// </summary>
/// <remarks>
/// As well as what both fights share its data lists "arena_colours", the changes of colours of the room's own pictures:
/// "hidden", shown from the moment it is set up,
/// and the steps of the "reveal", the first shown on the first update of its roar's hold and each for
/// "arena_reveal_step_updates"; the last stays. Its "liquid" says where the room's liquid heads as the room comes out
/// of the dark ("rise") and as its death roar ends ("drain"): each a "height" in pixels down from the room's top, a
/// "speed" in pixels an update and a "delay" in updates. It lists
/// "health_bands", lowest first, each for health "below" a number, with how hard it flies when it hovers
/// ("hover_divisor") and lunges ("grab_divisor"), the "colours" of its pictures once it has shown itself, and its
/// four "pogo" launches, each with its speed "across" and "up" and the speed it gains each update rising ("rise_gain") and falling
/// ("fall_gain"); the last band, with no "below", is for when it is unhurt. "scattered_drops" is
/// the table of what it scatters when it is gone, and "drop_scatter" where: a corner of the room ("x", "y") and, across and down, how many binary digits of a number drawn are added and from
/// which digit up.
/// </remarks>
public partial class Ridley
{
    /// <summary>The name the arena's colours are changed under.</summary>
    private const string ArenaColours = "RidleyArena";

    /// <summary>
    /// Where the room's liquid heads as the room comes out of the dark, and as his death roar ends: the height, in
    /// pixels down from the room's top, how far it moves an update, and how many updates it waits first.
    /// </summary>
    private (int Height, double Speed, int Delay) _liquidRise, _liquidDrain;

    /// <summary>The arena's own pictures hidden in black, and each step of their coming out of the dark.</summary>
    private ColourChange _arenaHidden = ColourChange.None;

    /// <summary>The arena's colours at each step of its coming out of the dark, in order; the last stays.</summary>
    private readonly List<ColourChange> _arenaReveal = [];

    /// <summary>What it is doing in its fight in Norfair, once it has left the ground.</summary>
    protected internal enum Phase
    {
        /// <summary>It makes for where its fight begins.</summary>
        EnterArena,

        /// <summary>It picks its next attack.</summary>
        SelectAttack,

        /// <summary>It begins to hover after a lunge that missed.</summary>
        HoverSetup,

        /// <summary>It makes for a hovering place, until it is there or has taken too long.</summary>
        Hover,

        /// <summary>It begins a swoop.</summary>
        SwoopSetup,

        /// <summary>It makes for where its swoop starts, high at the side behind it.</summary>
        SwoopMoveToStart,

        /// <summary>It drops from there, all but straight down, for 33 updates.</summary>
        SwoopAimDown,

        /// <summary>Its drop turns across the room, its tail lashing at the end of it.</summary>
        SwoopAimSideways,

        /// <summary>It turns upward.</summary>
        SwoopAimUp,

        /// <summary>It climbs, and turns about at the end of it.</summary>
        SwoopClimb,

        /// <summary>It slows as it climbs on, and then lunges at Samus if it can.</summary>
        SwoopRecover,

        /// <summary>Samus spin jumps, and it draws its tail in to sweep.</summary>
        WallSweepSetup,

        /// <summary>It sweeps to the wall at its back, lashing and breathing fire.</summary>
        SweepToWallBehind,

        /// <summary>It sweeps to the wall it faces, in the same way.</summary>
        SweepToWallAhead,

        /// <summary>It is to bounce on its tail, and makes for a place high enough.</summary>
        PogoMoveToSide,

        /// <summary>It settles at the height it starts bouncing from.</summary>
        PogoMoveToHeight,

        /// <summary>It falls toward its tail's bounce, and snatches up Samus if she is under it.</summary>
        PogoFall,

        /// <summary>It rises from a bounce.</summary>
        PogoRise,

        /// <summary>It lunges to seize Samus.</summary>
        GrabApproach,

        /// <summary>It keeps out of the way of a power bomb.</summary>
        PowerBombDodge,

        /// <summary>It goes on carrying Samus after a power bomb.</summary>
        CarrySetup,

        /// <summary>It carries her toward the side it faces.</summary>
        CarryMoveToAnchor,

        /// <summary>It carries her up, and lets her go at the end of it.</summary>
        CarryRise,

        /// <summary>It flies clear of her.</summary>
        CarryRelease,

        /// <summary>Dying, it makes for the middle of the room.</summary>
        MoveToDeathSpot,

        /// <summary>It roars its last.</summary>
        DeathRoar,

        /// <summary>Blasts break out over it, and it breaks up at the end of them.</summary>
        DeathExplosions,

        /// <summary>It is in pieces, itself no longer seen.</summary>
        DeathBreakup,

        /// <summary>Its pieces fall.</summary>
        DeathWait,

        /// <summary>The room is still, until it scatters its drops and is gone.</summary>
        DeathFinish,

        /// <summary>Its drops are scattered, the music of its defeat is asked for, and nothing more is done.</summary>
        DeathComplete,
    }

    /// <summary>How its fight in Norfair stands as a whole, whatever it is doing.</summary>
    protected internal enum Mode
    {
        /// <summary>It has not come into its arena yet.</summary>
        NotFighting,

        /// <summary>It has reached its place in the arena, and picks one attack after another.</summary>
        Fighting,

        /// <summary>It keeps out of the way of a power bomb.</summary>
        PowerBombDodge,

        /// <summary>It is dying, and passes through Samus and her shots.</summary>
        Dying,
    }

    /// <summary>One of the launches it may bounce up by.</summary>
    /// <param name="Across">Its speed across, whichever way it goes.</param>
    /// <param name="Up">Its speed up.</param>
    /// <param name="RiseGain">The speed down it gains each update as it rises.</param>
    /// <param name="FallGain">The speed down it gains each update as it falls.</param>
    protected internal sealed record Pogo(Pixels Across, Pixels Up, Pixels RiseGain, Pixels FallGain);

    /// <summary>How it flies and looks while its health is in one band.</summary>
    /// <param name="Below">The health it must be below; more than any for the last band, when it is unhurt.</param>
    /// <param name="HoverDivisor">How gently it is pulled to where it hovers: its step is the distance over this.</param>
    /// <param name="GrabDivisor">How gently it is pulled to Samus as it lunges, in the same way.</param>
    /// <param name="Colours">The colours of its pictures.</param>
    /// <param name="Pogos">The four launches chance picks each bounce from.</param>
    protected internal sealed record Band(int Below, int HoverDivisor, int GrabDivisor, ColourChange Colours, IReadOnlyList<Pogo> Pogos);

    /// <summary>Where it makes for as it leaves the ground, and its fight begins.</summary>
    private static readonly PixelPosition ArenaEntry = PixelPosition.FromWhole(64, 256);

    /// <summary>Where it dies, in the middle of the room.</summary>
    private static readonly PixelPosition DeathSpot = PixelPosition.FromWhole(128, 328);

    /// <summary>The bands of its health, lowest first: the first it is below holds.</summary>
    private readonly List<Band> _bands = [];

    /// <summary>A Ridley, with the hold its claws have on Samus.</summary>
    public Ridley() => _hold = NewHold(new Hold());


    /// <summary>What it is doing in Norfair.</summary>
    private Phase _phase;

    /// <summary>How its fight in Norfair stands.</summary>
    private Mode _mode;

    /// <summary>The band its health is in; set as it comes into its room in Norfair, and not before.</summary>
    private Band _band = null!;

    /// <summary>How many more updates it goes on with what it is doing in Norfair, where that has a length and is no swoop.</summary>
    private int _timer;

    /// <summary>How many more updates the leg of its swoop lasts.</summary>
    private int _swoopTimer;

    /// <summary>How many more updates its arena takes to come out of the dark, before which it does not take off.</summary>
    private int _revealLeft;
    /// <summary>The hold its claws have on Samus while it carries her.</summary>
    private readonly Hold _hold;

    /// <summary>How far from its claws it holds Samus, which draws in to nothing.</summary>
    private PixelOffset _grabOffset;

    /// <summary>Where it carries Samus to before it rises with her.</summary>
    private PixelPosition _target;

    /// <summary>How many times it has bounced since it last breathed fire as it did.</summary>
    private int _pogoBounces;

    /// <summary>The way across its bounces go.</summary>
    private Facing _pogoWay;

    /// <summary>The speed down it gains each update as it rises from this bounce.</summary>
    private Pixels _pogoRiseGain;

    /// <summary>The speed down it gains each update as it falls to the next.</summary>
    private Pixels _pogoFallGain;

    /// <summary>How far its hurt has loosened its grip: up by one each update it is hurt, down by four each it is not, between 0 and 8. Hurt, it moves Samus with it only at 8.</summary>
    private int _hurtLag;

    /// <summary>How many lunges it has made with its health gone.</summary>
    private int _deathLungesMade;

    /// <summary>What it scatters when it is gone.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;
    /// <summary>Where about it its drops are scattered.</summary>
    private Scatter _dropScatter;

    /// <summary>Reads what he is given for his fight in Norfair.</summary>
    protected virtual void ReadNorfairValues()
    {
        RidleyArenaData arena = Values.ArenaColours ?? throw new InvalidDataException("Ridley in Norfair must be given the colours of his arena.");
        _arenaHidden = ColourChange.From(arena.Hidden);
        static (int, double, int) Motion(LiquidMotionData motion) => (motion.Height, motion.Speed.ToNumber(), motion.Delay);
        LiquidMotionsData liquid = Values.Liquid ?? throw new InvalidDataException("Ridley in Norfair must be given the motions of his arena's liquid.");
        (_liquidRise, _liquidDrain) = (Motion(liquid.Rise), Motion(liquid.Drain));
        _arenaReveal.Clear();
        _arenaReveal.AddRange(arena.Reveal.Select(ColourChange.From));
        _bands.Clear();
        foreach (RidleyBandData band in Values.HealthBands)
        {
            List<Pogo> pogos = [.. (band.Pogo ?? throw new InvalidDataException("Ridley in Norfair must be given the pogo launches of each band.")).Select(pogo => new Pogo(pogo.Across, pogo.Up, pogo.RiseGain, pogo.FallGain))];
            if (pogos.Count != 4)
                throw new InvalidDataException("A band of Ridley's must list four pogo launches.");
            _bands.Add(new Band(band.Below ?? int.MaxValue, band.HoverDivisor ?? throw new InvalidDataException("Ridley in Norfair must be given the hover divisor of each band."),
                band.GrabDivisor ?? throw new InvalidDataException("Ridley in Norfair must be given the grab divisor of each band."), ColourChange.From(band.Colours), pogos));
        }

        if (_bands.Count == 0 || _bands[^1].Below != int.MaxValue)
            throw new InvalidDataException("Ridley must be given his health bands, the last of them for when he is unhurt.");
        _scatteredDrops = DropTable.From(Values.ScatteredDrops ?? throw new InvalidDataException("Ridley in Norfair must be given what his death scatters."));
        ScatterData scatter = Values.DropScatter ?? throw new InvalidDataException("Ridley in Norfair must be given where what his death leaves is scattered.");
        _dropScatter = Scatter.From(scatter);
    }

    /// <summary>How many of the map's rows his arena takes, from his room's own cell down: the cartridge marks them explored as he begins.</summary>
    private const int ArenaMapRows = 2;

    /// <summary>Sets it up for its fight in Norfair.</summary>
    protected virtual void EnterNorfair()
    {
        // His arena is marked explored as he begins, since the map explores nothing while he is there.
        RoomPlace place = Room.Place;
        for (int row = 0; row < ArenaMapRows; row++)
        {
            Room.Session.Progress.MarkExplored(place.Area, place.MapCell.X, place.MapCell.Y + row);
            Room.Session.Service<Compatibility.KeptExploredMaps>().MarkLive(place.MapCell.X, place.MapCell.Y + row);
        }
        // In Norfair it stands behind Samus, where its data has it in front of her as aboard Ceres. The cartridge
        // draws it in front of the room's tiles as well, which one order of drawing cannot show together with its
        // standing behind her: here it is drawn among the room's things, behind her.
        InFrontOfTiles = false;
        Standing = Standing.Behind;

        // The capsule is only in its claws aboard Ceres.
        GetNodeOrNull<Engine.Actors.Components.ActorVisual>(CapsuleVisual)?.SetShown(false);
        Position = PixelPosition.FromWhole(96, 394);
        Facing = Facing.Right;
        PlayFacing("standing");
        _band = _bands[^1];

        // Its arena is hidden in black from the moment it is set up, so through the door's passage too.
        Room.Recolour(ArenaColours, _arenaHidden);
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit) => OnCeres && base.DiesAtOnce(hit);

    /// <summary>Whether it may take off yet in Norfair: once the room has come out of the dark.</summary>
    /// <returns>True once it may.</returns>
    protected virtual bool NorfairMayTakeOff()
    {
        // A step of the room's colours shows on the first update of the hold and on every few after it.
        int held = Values.ArenaRevealUpdates - _revealLeft;
        if (held % Values.ArenaRevealStepUpdates == 0 && held / Values.ArenaRevealStepUpdates < _arenaReveal.Count)
            Room.Recolour(ArenaColours, _arenaReveal[held / Values.ArenaRevealStepUpdates]);
        if (--_revealLeft > 0)
            return false;
        // The room's liquid rises as the room comes out of the dark.
        Room.Liquid?.HeadFor(_liquidRise.Height, _liquidRise.Speed, _liquidRise.Delay);
        return true;
    }

    /// <summary>One update of it in Norfair; <paramref name="hurt"/> says its hurt holds, which is not as long as its flash.</summary>
    /// <param name="hurt">Whether its hurt holds: it then acts only every other update.</param>
    protected virtual void BehaveInNorfair(bool hurt)
    {
        Player samus = Room.Player;
        // Hurt, it acts only every other update, and loses its grip on how it carries Samus.
        bool acts = !hurt || Updates % 2 == 0;
        _hurtLag = hurt ? Math.Min(8, _hurtLag + 1) : Math.Max(0, _hurtLag - 4);

        // Its pieces move before it acts, so those it breaks into this update first move on the next, as the
        // cartridge's enemies made in a turn first take theirs on the next update.
        StepPieces();
        if (acts)
        {
            UpdateIntangibility();
            if (_mode is Mode.Fighting && !_hold.Holds && PowerBombIsOut())
            {
                // A power bomb sends it straight at Samus.
                Tail.Action = RidleyTail.Doing.Neutral;
                Tail.SwingStep = RidleyTail.SlowSwing;
                _phase = Phase.GrabApproach;
            }

            if (HasLiftedOff)
                StepFight(samus);
            else
                StepReveal();
            if (IsInMotion)
                StepBody();
        }

        if (_hold.Holds && (!hurt || _hurtLag >= 8))
            CarrySamus(samus);
        _band = _bands.First(band => Health.Current < band.Below);
    }

    /// <summary>Whether a power bomb of Samus's lies waiting or is going off.</summary>
    /// <returns>True while there is one.</returns>
    protected virtual bool PowerBombIsOut() => PowerBomb() is not null;

    /// <summary>The power bomb of Samus's that lies waiting or is going off; null with none.</summary>
    /// <returns>The power bomb; none while there is none.</returns>
    protected virtual Projectile? PowerBomb() => Room.Projectiles.FirstOrDefault(shot =>
        shot.Side == HitSide.Player && !shot.HasEnded && shot.Hit.Carries(new HitKind(HitKinds.PowerBomb)));

    /// <summary>Out of the window in which it meets Samus it cannot touch or be touched.</summary>
    protected virtual void UpdateIntangibility()
    {
        if (_mode == Mode.Dying)
            return;
        if (_mode != Mode.NotFighting)
            IsIntangible = !IsInTouchWindow();
    }

    /// <summary>
    /// Whether it lies in the window in which it meets Samus: from its margins left of and above the view's corner, as
    /// wide and as tall as the window, the far edges outside, and nothing above or left of the room. The display's too
    /// without TAS SYNC (<see cref="Engine.Core.GameSession.AboutPlay"/>).
    /// </summary>
    /// <returns>True while it can meet her.</returns>
    protected virtual bool IsInTouchWindow()
    {
        Camera camera = Room.Session.Camera;
        PixelRect window = Room.Session.AboutPlay(new PixelRect(camera.Left - Values.TouchMarginAcross, camera.Top - Values.TouchMarginDown, Values.TouchWindowWidth, Values.TouchWindowHeight));
        int x = Position.X.Whole, y = Position.Y.Whole;
        return x >= 0 && y >= 0 && x >= window.Left && x < window.Right && y >= window.Top && y < window.Bottom;
    }

    /// <summary>One update of its fight.</summary>
    /// <param name="samus">The player it fights.</param>
    protected virtual void StepFight(Player samus)
    {
        bool right = Facing == Facing.Right && !IsTurning;
        switch (_phase)
        {
            case Phase.EnterArena:
                FlyToward(ArenaEntry, 2);
                if (!IsNear(ArenaEntry, 8, 8))
                    break;
                _mode = Mode.Fighting;
                SelectAttack(samus);
                break;

            case Phase.SelectAttack:
                SelectAttack(samus);
                break;

            case Phase.HoverSetup:
                (_phase, _timer) = (Phase.Hover, 129);
                goto case Phase.Hover;

            case Phase.Hover:
                if (--_timer <= 0)
                {
                    _phase = Phase.SelectAttack;
                    break;
                }

                PixelPosition hover = PixelPosition.FromWhole(Across(192, 96, 96), 256);
                FlyToward(hover, _band.HoverDivisor);
                if (IsNear(hover, 8, 8))
                    _phase = Phase.SelectAttack;
                break;

            case Phase.SwoopSetup:
                (_phase, SwoopHeading) = (Phase.SwoopMoveToStart, 0);
                goto case Phase.SwoopMoveToStart;

            case Phase.SwoopMoveToStart:
                PixelPosition start = PixelPosition.FromWhole(Across(192, 64, 64), 128);
                FlyToward(start, 15);
                if (!IsNear(start, 8, 8))
                    break;
                (_phase, _swoopTimer, SwoopHeading) = (Phase.SwoopAimDown, 33, 0);
                break;

            case Phase.SwoopAimDown:
                Swoop(32, 512, 4.5, Phase.SwoopAimSideways, 21);
                break;

            case Phase.SwoopAimSideways:
                if (Swoop(320, 64 * 256, 5, Phase.SwoopAimUp, 17))
                    Tail.WhipOrdered = true;
                break;

            case Phase.SwoopAimUp:
                Swoop(512, 120 * 256, 3, Phase.SwoopClimb, 33);
                break;

            case Phase.SwoopClimb:
                if (Swoop(1024, 120 * 256, 3, Phase.SwoopRecover, 33))
                    TurnToFaceRoom();
                break;

            case Phase.SwoopRecover:
                SetSwoopSpeed(0, false, 128 * 256, Pixels.FromNumber(1.75));
                if (--_swoopTimer > 0)
                    break;
                _phase = CanSeize(samus) ? Phase.GrabApproach : Phase.SelectAttack;
                break;

            case Phase.WallSweepSetup:
                Tail.LinkSpacing = 11;
                Tail.ExtensionSpeed = Pixels.FromNumber(1.5);
                _phase = Phase.SweepToWallBehind;
                _timer = Random.Last.Part(0, 5) + 33;
                goto case Phase.SweepToWallBehind;

            case Phase.SweepToWallBehind:
            case Phase.SweepToWallAhead:
                bool behind = _phase == Phase.SweepToWallBehind;
                FlyToward(PixelPosition.FromWhole(behind ? Across(192, 128, 64) : Across(64, 128, 192), Math.Min(samus.Position.Y.Whole, 352)), _band.HoverDivisor);
                Tail.WhipOrdered = true;
                if (samus.State is not SpinJumpingState)
                {
                    BeginPogo();
                    break;
                }

                if (Random.Last.Part(0, 8) >= 128 && !IsRoaring && !IsTurning)
                    PlayFacing("fireballing");
                if (--_timer > 0)
                    break;
                _phase = behind ? Phase.SweepToWallAhead : Phase.SweepToWallBehind;
                _timer = 129;
                TurnToFaceRoom();
                break;

            case Phase.PogoMoveToSide:
                if (Position.Y.Whole < 288)
                {
                    TurnToFaceRoom();
                    (_phase, _timer) = (Phase.PogoMoveToHeight, 33);
                    goto case Phase.PogoMoveToHeight;
                }

                FlyToward(PixelPosition.FromWhole(Across(176, 128, 96), 288), 16);
                break;

            case Phase.PogoMoveToHeight:
                FlyToward(PixelPosition.FromWhole(Position.X.Whole, 288), 16);
                if (--_timer > 0)
                    break;
                Tail.Action = RidleyTail.Doing.PogoSetup;
                StepPogoTail();
                _pogoWay = Velocity.X.IsNegative ? Facing.Left : Facing.Right;
                LaunchPogo();
                _phase = Phase.PogoFall;
                _timer = Random.Last.Part(0, 6) + 129;
                break;

            case Phase.PogoFall:
                if (CanSeize(samus) && ClawsReach(samus, 4, 4))
                {
                    // Samus under its claws as it comes down is snatched up.
                    Pixels lift = Velocity.Y.Abs() > Pixels.FromWhole(2) ? Velocity.Y.Abs() : Pixels.FromWhole(2);
                    Velocity = Velocity.WithY(-lift);
                    Tail.Action = RidleyTail.Doing.Neutral;
                    Tail.SwingStep = RidleyTail.SlowSwing;
                    Seize(samus);
                    break;
                }

                Pixels fall = Velocity.Y + _pogoFallGain;
                Velocity = Velocity.WithY(fall > Pixels.FromWhole(6) ? Pixels.FromWhole(6) : fall);
                if (!TailTouchesTerrain())
                    break;
                if (Values.DustEffect.Length > 0)
                    LeaveHoldingPlace(Values.DustEffect, Tail.Tip.Position + PixelOffset.FromWhole(0, 12));
                Sound(Values.BounceSound);
                Room.Shake(2, 4, ShakeWay.Down, ShakeReach.TilesAndBackdrops);
                ChoosePogoWay(samus);
                LaunchPogo();
                foreach (ChainSwing.Joint link in Tail.Links)
                {
                    link.Distance = link.Rest;
                    link.TargetDistance = Pixels.FromWhole(12);
                }

                Tail.Action = RidleyTail.Doing.Bouncing;
                if (++_pogoBounces >= 2)
                {
                    _pogoBounces = 0;
                    if (!IsTurning)
                        PlayFacing("fireballing");
                }

                _phase = Phase.PogoRise;
                break;

            case Phase.PogoRise:
                if (samus.Position.Y.Whole < 352 || --_timer <= 0)
                {
                    Tail.Action = RidleyTail.Doing.Neutral;
                    Tail.SwingStep = RidleyTail.SlowSwing;
                    _phase = Phase.SelectAttack;
                    break;
                }

                Pixels rise = Velocity.Y + _pogoRiseGain;
                if (rise.IsNegative)
                {
                    Velocity = Velocity.WithY(rise);
                    break;
                }

                Velocity = Velocity.WithY(Pixels.Zero);
                _phase = Phase.PogoFall;
                break;

            case Phase.GrabApproach:
                if (!CanSeize(samus))
                {
                    MissLunge();
                    break;
                }

                int past = Position.X.Whole - samus.Position.X.Whole;
                bool passed = right ? past >= 0 : past < 0;
                if (HitBounds || (passed && Math.Abs(past) >= 32) || Position.Y.Whole + 35 >= samus.Position.Y.Whole)
                {
                    MissLunge();
                    break;
                }

                FlyToward(samus.Position + PixelOffset.FromWhole(Facing == Facing.Left && !IsTurning ? -16 : 16, -4), _band.GrabDivisor);
                if (!ClawsReach(samus, 8, 12))
                    break;
                Velocity = Velocity.WithY(-Velocity.Y);
                Seize(samus);
                break;

            case Phase.PowerBombDodge:
                Dodge();
                break;

            case Phase.CarrySetup:
                BeginCarry();
                break;

            case Phase.CarryMoveToAnchor:
                FlyToward(_target, 16);
                if (--_timer <= 0)
                    (_phase, _timer) = (Phase.CarryRise, 33);
                break;

            case Phase.CarryRise:
                if (--_timer > 0)
                {
                    FlyToward(new PixelPosition(_target.X, Pixels.FromWhole(256)), 16);
                    break;
                }

                Tail.LinkSpacing = 8;
                Tail.ExtensionSpeed = Pixels.FromNumber(0.9375);
                LetSamusGo();
                (_phase, _timer) = (Phase.CarryRelease, 65);
                break;

            case Phase.CarryRelease:
                if (--_timer > 0)
                {
                    FlyToward(PixelPosition.FromWhole(Across(176, 0, 80), 224), 16);
                    break;
                }

                Tail.LinkSpacing = 16;
                Tail.ExtensionSpeed = Pixels.FromNumber(0.9375);
                _phase = Phase.SelectAttack;
                break;

            case Phase.MoveToDeathSpot:
                StepToDeathSpot();
                break;

            case Phase.DeathRoar:
                FlyToward(DeathSpot, 16, Pixels.FromNumber(0.0625));
                if (--_timer > 0)
                    break;
                Velocity = PixelVelocity.Zero;
                Room.Liquid?.HeadFor(_liquidDrain.Height, _liquidDrain.Speed, _liquidDrain.Delay);
                BeginExploding();
                (_phase, _timer) = (Phase.DeathExplosions, DeathExplosionsUpdates);
                goto case Phase.DeathExplosions;

            case Phase.DeathExplosions:
                Explode();
                if (--_timer > 0)
                    break;
                if (_hold.Holds)
                    LetSamusGo();
                _phase = Phase.DeathBreakup;
                Velocity = PixelVelocity.Zero;
                BreakUp();
                break;

            case Phase.DeathBreakup:
                Explode();
                IsInMotion = false;
                Visible = false;
                (_phase, _timer) = (Phase.DeathWait, 33);
                break;

            case Phase.DeathWait:
                if (--_timer <= 0)
                    (_phase, _timer) = (Phase.DeathFinish, 257);
                break;

            case Phase.DeathFinish:
                if (--_timer > 0)
                    break;
                DropScattered(_scatteredDrops, Values.DeathDrops, _dropScatter, PixelPosition.Origin);

                AskVictoryMusic();
                _phase = Phase.DeathComplete;
                Die();
                break;

            case Phase.DeathComplete:
                break;

            default:
                throw new InvalidOperationException($"Ridley has no phase {_phase}.");
        }
    }

    /// <summary>Picks its next attack by what Samus is doing, and begins it at once.</summary>
    /// <param name="samus">The player, asked what they are doing and how low they are.</param>
    protected virtual void SelectAttack(Player samus)
    {
        int roll = Random.Draw().Part(0, 3);
        if (samus.State is SpinJumpingState)
        {
            _phase = Phase.WallSweepSetup;
        }
        else if (Health.IsEmpty)
        {
            _deathLungesMade++;
            _phase = Phase.GrabApproach;
        }
        else if (Health.Current < Values.WoundedHealth)
        {
            _phase = roll < 4 ? Phase.PogoMoveToSide : Phase.SwoopSetup;
        }
        else if (samus.Position.Y.Whole >= 352)
        {
            _phase = Phase.PogoMoveToSide;
        }
        else if (CanSeize(samus))
        {
            _phase = roll < 6 ? Phase.GrabApproach : Phase.PogoMoveToSide;
        }
        else
        {
            _phase = roll < 4 ? Phase.PogoMoveToSide : Phase.SwoopSetup;
        }

        StepFight(samus);
    }

    /// <summary>A place across the room that depends on the way it faces: left, turning, or right.</summary>
    /// <param name="facingLeft">The place when it faces left, in pixels.</param>
    /// <param name="turning">The place while it turns about.</param>
    /// <param name="facingRight">The place when it faces right.</param>
    /// <returns>The place for the way it faces now.</returns>
    protected virtual int Across(int facingLeft, int turning, int facingRight) => IsTurning ? turning : Facing == Facing.Left ? facingLeft : facingRight;

    /// <summary>
    /// One update of a leg of its swoop: its heading turns, by 256ths of a step, toward an angle given for when it faces
    /// right, and its speed moves toward a speed. Returns whether the leg is over.
    /// </summary>
    /// <param name="turn">How far its heading turns an update, in 256ths of a 256th of a turn.</param>
    /// <param name="headingFacingRight">The heading it turns no further than when it faces right, in the same, from straight down toward the right; the other way about when it faces left.</param>
    /// <param name="speed">The speed it moves toward, in pixels an update.</param>
    /// <param name="next">The leg that follows.</param>
    /// <param name="nextUpdates">How many updates that leg lasts.</param>
    /// <returns>True once the leg is over.</returns>
    protected virtual bool Swoop(int turn, int headingFacingRight, double speed, Phase next, int nextUpdates)
    {
        bool right = Facing != Facing.Left || IsTurning;
        SetSwoopSpeed(turn, !right, right ? headingFacingRight : -headingFacingRight, Pixels.FromNumber(speed));
        if (--_swoopTimer > 0)
            return false;
        (_phase, _swoopTimer) = (next, nextUpdates);
        return true;
    }

    /// <summary>How many updates the picture he shows is held before his turn's own pictures begin.</summary>
    private const int TurnHeldUpdates = 1;

    /// <summary>
    /// Turns about, if it has its back to the middle of the room. The turn's pictures, and his facing out of the
    /// screen with them, begin an update later than any other of his timelines would: the cartridge starts the turn
    /// after two updates where it starts the rest after one, the picture he shows held meanwhile.
    /// </summary>
    protected virtual void TurnToFaceRoom()
    {
        if (IsTurning)
            return;
        bool rightHalf = Position.X.Whole >= 128;
        if (Facing == Facing.Left ? rightHalf : !rightHalf)
            return;
        PlayAfterHolding(Facing == Facing.Left ? "turn_left_to_right" : "turn_right_to_left", TurnHeldUpdates);
    }

    /// <summary>Begins its bouncing on its tail.</summary>
    protected virtual void BeginPogo()
    {
        Tail.ExtensionSpeed = Pixels.FromNumber(0.9375);
        Tail.LinkSpacing = 16;
        Tail.Action = RidleyTail.Doing.Neutral;
        _phase = Phase.PogoMoveToSide;
    }

    /// <summary>Throws it up from a bounce, by one of the four launches its health allows.</summary>
    protected virtual void LaunchPogo()
    {
        Pogo pogo = _band.Pogos[Random.Last.Part(0, 2)];
        (_pogoRiseGain, _pogoFallGain) = (pogo.RiseGain, pogo.FallGain);
        Velocity = new PixelVelocity(_pogoWay.Toward(pogo.Across), -pogo.Up);
    }

    /// <summary>Picks the way its next bounce goes: back from an edge, and otherwise nearly always toward Samus.</summary>
    /// <param name="samus">The player it bounces toward.</param>
    protected virtual void ChoosePogoWay(Player samus)
    {
        int x = Position.X.Whole;
        if (Velocity.X.IsZero)
            _pogoWay = x < 128 ? Facing.Right : Facing.Left;
        bool reverse;
        if (x < FlightBounds.Position.X)
        {
            reverse = _pogoWay == Facing.Left;
        }
        else if (x >= FlightBounds.End.X)
        {
            reverse = _pogoWay == Facing.Right;
        }
        else
        {
            Facing towardSamus = x < samus.Position.X.Whole ? Facing.Right : Facing.Left;
            bool away = (Random.Last.Number & 0xFFFF) < 1365;
            reverse = _pogoWay == towardSamus ? away : !away;
        }

        if (reverse)
            _pogoWay = _pogoWay.Opposite();
    }

    /// <summary>The tail's part in the pogo: it swings round to point down, bounces, draws up and stabs.</summary>
    protected virtual void StepPogoTail()
    {
        bool right = Facing == Facing.Right && !IsTurning;
        Tail.SetLimits(right);
        RidleyTail.Doing doing = Tail.Action;
        if (doing is RidleyTail.Doing.PogoSetup or RidleyTail.Doing.PointingDown or RidleyTail.Doing.Stabbing)
        {
            Tail.SwingStep = doing == RidleyTail.Doing.Stabbing ? RidleyTail.StabSwing : RidleyTail.WhipSwing;
            Tail.LeftwardTarget = right ? 0 : null;
            Tail.RightwardTarget = right ? null : 0;
        }

        bool restsFalling = false;
        if (Tail.IsAllMoving && Tail.LeftwardTarget is null && Tail.RightwardTarget is null &&
            (Random.Last.Part(0, 8) >= 240 || Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole) < 128))
        {
            // It lashes a whole turn round, to come down pointing at the floor.
            Tail.LeftwardTarget = -Turns.PerTurn;
            Tail.SwingStep = RidleyTail.WhipSwing;
        }
        else if (Tail.IsAtRest)
        {
            restsFalling = !Velocity.Y.IsNegative;
            if (restsFalling && doing == RidleyTail.Doing.ReadyingStab)
            {
                // The readied stab is drawn out straight down, and only then is the tail set swinging again, from its
                // base: at rest otherwise it stays at rest, which is what lets it be found resting while he falls.
                foreach (ChainSwing.Joint link in Tail.Links)
                {
                    link.TargetDistance = Pixels.FromWhole(10);
                    link.Angle = 0;
                }

                Tail.Base.Activate();
            }

            (Tail.LeftwardTarget, Tail.RightwardTarget) = (null, null);
            Tail.SwingStep = 0;
        }

        Tail.SwingLinks();
        bool moving = !Tail.IsAtRest;
        Tail.Action = doing switch
        {
            RidleyTail.Doing.PogoSetup => RidleyTail.Doing.PointingDown,
            RidleyTail.Doing.PointingDown => moving ? RidleyTail.Doing.PointingDown : RidleyTail.Doing.Bouncing,
            RidleyTail.Doing.Bouncing => restsFalling ? RidleyTail.Doing.ReadyingStab : RidleyTail.Doing.Bouncing,
            RidleyTail.Doing.ReadyingStab => restsFalling ? RidleyTail.Doing.Stabbing : RidleyTail.Doing.ReadyingStab,
            RidleyTail.Doing.Stabbing => RidleyTail.Doing.Stabbing,
            _ => throw new InvalidOperationException($"Ridley's tail has no part in the pogo called {doing}."),
        };
    }

    /// <summary>Whether the end of its tail has reached the floor.</summary>
    /// <returns>True while it is against the floor.</returns>
    protected virtual bool TailTouchesTerrain()
    {
        if (Probe(Tail.Tip.Position + PixelOffset.FromWhole(0, 16)))
            return true;
        return Tail.Links.Skip(1).Take(Tail.Links.Count - 2).Reverse().Take(4).Any(link => Probe(link.Position + PixelOffset.FromWhole(0, 18)));
    }

    /// <summary>Whether the pixel at a place is solid, a slope counting as a wall whole.</summary>
    /// <param name="at">The place in the room.</param>
    /// <returns>True for a solid pixel.</returns>
    protected virtual bool Probe(PixelPosition at) => Room.Terrain.IsSolidIn(new PixelRect(at.X.Whole, at.Y.Whole, 1, 1), SlopeTreatment.Wall);

    /// <summary>
    /// Whether Samus is doing anything it can take hold of her in: not spinning, on the grapple beam (swinging, held
    /// in place by it or against a wall by it), damage boosting, or seized by Draygon.
    /// </summary>
    /// <param name="samus">The player, asked what state they are in.</param>
    /// <returns>True while it can take hold of her.</returns>
    protected virtual bool CanSeize(Player samus) =>
        samus.State is not (SpinJumpingState or GrapplingState or GrappleLockedState or GrappleWallGrabState or DamageBoostState or GrabbedState);

    /// <summary>
    /// How far Samus is from its claws, by the whole pixels each is on: the cartridge measures between the two whole
    /// places, and what part of a pixel either is at takes no part.
    /// </summary>
    /// <param name="samus">Samus, whose middle is measured to.</param>
    /// <returns>How far across and how far down she is from them, in whole pixels.</returns>
    protected virtual (int Across, int Down) FromClaws(Player samus)
    {
        PixelPosition claws = ClawPosition;
        return (samus.Position.X.Whole - claws.X.Whole, samus.Position.Y.Whole - claws.Y.Whole);
    }

    /// <summary>Whether its claws are within a reach of Samus's body.</summary>
    /// <param name="samus">Samus, whom it would seize or strike, her body as large as her pose makes it.</param>
    /// <param name="across">How far beyond her body's side the claws may be, in pixels.</param>
    /// <param name="down">How far above or below her body they may be, in pixels.</param>
    /// <returns>True while she is within that reach.</returns>
    protected virtual bool ClawsReach(Player samus, int across, int down)
    {
        (int x, int y) = FromClaws(samus);
        PixelRect body = samus.BodyRect;
        return Math.Abs(x) < body.Width / 2 + across && Math.Abs(y) < body.Height / 2 + down;
    }

    /// <summary>Takes hold of Samus. With its health gone that is the end of it; otherwise it carries her off.</summary>
    /// <param name="samus">The player, held as she is from now until she is let go.</param>
    protected virtual void Seize(Player samus)
    {
        (int x, int y) = FromClaws(samus);
        _grabOffset = PixelOffset.FromWhole(x, y);
        // In its claws she is held as she is: her pose and speed kept, neither moving, animating nor acting.
        _hold.TakeAsTheyAre(samus, shownStill: true);
        // As on the cartridge, from the grab it passes through her shots until it next acts, so through those of its
        // next turn, which are tried before it acts.
        IsIntangible = true;
        if (Health.IsEmpty)
        {
            BeginDying();
            StepToDeathSpot();
            return;
        }

        BeginCarry();
    }

    /// <summary>Makes for the middle of the room, where it dies.</summary>
    protected virtual void StepToDeathSpot()
    {
        FlyToward(DeathSpot, 16, Pixels.FromNumber(0.0625));
        if (IsNear(DeathSpot, 4, 4))
            BeginDeathRoar();
    }

    /// <summary>Begins carrying Samus up toward a side of the room.</summary>
    protected virtual void BeginCarry()
    {
        _target = PixelPosition.FromWhole(Across(64, 0, 208), Position.Y.Whole < 320 ? 256 : Position.Y.Whole - 64);
        (_phase, _timer) = (Phase.CarryMoveToAnchor, 33);
        FlyToward(_target, 16);
        _timer--;
    }

    /// <summary>
    /// Keeps Samus in its claws, drawing her in to them a little each update. She is put on the whole pixel the claws'
    /// whole place and her hold give, and keeps what part of a pixel she was at, as the cartridge sets only the whole
    /// of her place.
    /// </summary>
    /// <param name="samus">The player it holds.</param>
    protected virtual void CarrySamus(Player samus)
    {
        _grabOffset = PixelOffset.FromWhole(TowardNothing(_grabOffset.X.Whole), TowardNothing(_grabOffset.Y.Whole));
        PixelPosition claws = ClawPosition;
        samus.Position = new PixelPosition(
            samus.Position.X.WithWhole(claws.X.Whole + _grabOffset.X.Whole),
            samus.Position.Y.WithWhole(claws.Y.Whole + _grabOffset.Y.Whole));

        static int TowardNothing(int offset) => offset > 0 ? Math.Max(0, offset - 4) : Math.Min(0, offset + 4);
    }

    /// <summary>Lets Samus go, with a lash of its tail after her.</summary>
    protected virtual void LetSamusGo()
    {
        Tail.WhipOrdered = true;
        Tail.Action = RidleyTail.Doing.Neutral;
        _hold.LetGo();
    }

    /// <summary>A lunge that did not take hold: with its health gone and its lunges spent it dies; otherwise it hovers, or gets out of a power bomb's way.</summary>
    protected virtual void MissLunge()
    {
        if (_deathLungesMade >= Values.DeathLunges)
        {
            BeginDying();
            BeginDeathRoar();
            return;
        }

        if (PowerBombIsOut())
        {
            _phase = Phase.PowerBombDodge;
            Dodge();
            return;
        }

        _phase = Phase.HoverSetup;
        Tail.WhipOrdered = true;
    }

    /// <summary>Keeps to the corner of the room farthest from a power bomb until it is over.</summary>
    protected virtual void Dodge()
    {
        if (PowerBomb() is not { } bomb)
        {
            _mode = Mode.Fighting;
            _phase = _hold.Holds ? Phase.CarrySetup : Phase.SelectAttack;
            return;
        }

        _mode = Mode.PowerBombDodge;
        FlyToward(PixelPosition.FromWhole(bomb.Position.X.Whole >= 128 ? 80 : 192, bomb.Position.Y.Whole >= 256 ? 192 : 384), _band.HoverDivisor);
    }

    /// <summary>Begins its death, if its health is gone: it makes for the middle of the room.</summary>
    protected virtual void BeginDying()
    {
        if (!Health.IsEmpty || _mode == Mode.Dying)
            return;
        _mode = Mode.Dying;
        IsIntangible = true;
        _phase = Phase.MoveToDeathSpot;
    }

    /// <summary>Begins its last roar, whether or not it has reached the middle of the room.</summary>
    protected virtual void BeginDeathRoar()
    {
        PlayFacing("death_roar");
        (_phase, _timer) = (Phase.DeathRoar, DeathRoarUpdates);
    }

    /// <summary>
    /// Leaves dust or a blast: on the cartridge each is one of the enemies' shots, which holds one of the room's places
    /// while it plays and is not made with none free, and is gone on an update of its own that finds it outside the
    /// view its enemies count.
    /// </summary>
    /// <param name="effect">The data file of the effect's timeline.</param>
    /// <param name="at">Where in the room it plays.</param>
    protected virtual void LeaveHoldingPlace(string effect, PixelPosition at) =>
        Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
}
