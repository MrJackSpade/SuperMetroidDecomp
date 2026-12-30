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
/// Ridley's fight in its lair in Norfair. Once it has shown itself and the lava has risen it picks its attacks by what Samus
/// is doing: a long swoop across the room; bouncing on its tail like a pogo stick, breathing fire every other
/// bounce; sweeping from wall to wall when she spin jumps; or lunging to seize her, carry her up and drop her. A
/// power bomb sends it lunging at once, or out of the blast's way. The more it is hurt the harder it flies. With its
/// health gone it fights on until a lunge takes hold of her or ten have missed; then it roars, blows apart, and the
/// lava drains away.
/// </summary>
/// <remarks>
/// As well as what both fights share it plays "turn_left_to_right" and "turn_right_to_left", whose cues are
/// "face_forward" and "flip:" with the side it now faces. Its data lists "arena_colours", the changes of colours of the room's own pictures:
/// "hidden", shown from the moment it is set up,
/// and the steps of the "reveal", the first shown on the first update of its roar's hold and each for
/// "arena_reveal_step_updates"; the last stays. It keeps them and shows none itself: what it tells of its arena
/// (<see cref="ToldOfArena"/>) shows the room's own file of them. What it tells (<see cref="ToldOfLiquid"/>) sends the room's liquid up as the
/// room comes out of the dark ("rise") and away as its death roar ends ("drain"). It lists
/// "health_bands", lowest first, each for health "below" a number, with how hard it flies when it hovers
/// ("hover_divisor") and lunges ("grab_divisor"), the "colours" of its pictures once it has shown itself, and its
/// four "pogo" launches, each with its speed "across" and "up" and the speed it gains each update rising ("rise_gain") and falling
/// ("fall_gain"); the last band, with no "below", is for when it is unhurt. "scattered_drops" is
/// the table of what it scatters when it is gone, and "drop_scatter" where: a corner of the room ("x", "y") and, across and down, how many binary digits of a number drawn are added and from
/// which digit up.
/// </remarks>
[ModOverridable]
public partial class NorfairRidley : Ridley, Engine.Core.ITakes<Compatibility.KeptExploredMaps>
{
    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private Compatibility.KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.KeptExploredMaps>.Take(Compatibility.KeptExploredMaps service) => _keptMaps = service;

    /// <summary>What is told "rise" as the room comes out of the dark and "drain" as his death roar ends: what sends the room's liquid up for the fight and away after it.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfLiquid { get; set; } = [];

    /// <summary>
    /// What shows the arena's colours for him. It is told "hidden" as he is set up: the arena's own pictures are hidden in
    /// black. It is told "reveal_" and a step's number, counted from none, as the room comes out of the dark a step at
    /// a time; the last stays.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfArena { get; set; } = [];

    /// <summary>The word that has his arena shown at each step of its coming out of the dark, by the step's number (<see cref="ToldOfArena"/>).</summary>
    private string[] _arenaRevealWords = [];

    /// <summary>The arena's own pictures hidden in black, and each step of their coming out of the dark.</summary>
    private ColourChange _arenaHidden = ColourChange.None;

    /// <summary>The arena's colours at each step of its coming out of the dark, in order; the last stays.</summary>
    private readonly List<ColourChange> _arenaReveal = [];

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
    protected virtual PixelPosition ArenaEntry => PixelPosition.FromWhole(Values.ArenaEntry.X, Values.ArenaEntry.Y);

    /// <summary>Where it dies, in the middle of the room.</summary>
    protected virtual PixelPosition DeathSpot => PixelPosition.FromWhole(Values.DeathSpot.X, Values.DeathSpot.Y);

    /// <summary>The bands of its health, lowest first: the first it is below holds.</summary>
    private readonly List<Band> _bands = [];

    /// <summary>Ridley as he is in Norfair, with the hold his claws have on Samus.</summary>
    public NorfairRidley()
    {
        _phase = new StateMachine<NorfairRidley>(this, new EnterArena());
        _hold = NewHold(new Hold());
    }

    /// <summary>
    /// A plasma beam stops on him in Norfair, as the cartridge's does there: he is one of the few a beam does not pass
    /// through.
    /// </summary>
    /// <param name="hit">The shot's hit, whose kinds tell a beam.</param>
    /// <param name="part">The part of him the shot met, which makes no difference.</param>
    public override bool Stops(Hit hit, Collider part) => hit.Carries(new HitKind(Game.Data.HitKinds.Beam));

    /// <inheritdoc/>
    protected override bool CarriesSamus => _hold.Holds;

    /// <summary>
    /// The armour of his tail and the rest of him answer her shots at different moments of his turn: the rest before
    /// he acts, as any enemy does, and the armour once his tail has moved (<see cref="MeetShotsWithTailArmour"/>),
    /// where it stops one shot a turn.
    /// </summary>
    /// <param name="hit">What struck him: its kinds and its damage.</param>
    /// <param name="part">The part of him it met, which says at which of the two moments it is answered.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (IsTailArmour(part) != _armourMeetsShots || _armourStopped)
            return HitResult.Ignored;
        HitResult result = base.TakeHit(hit, part);
        _armourStopped = _armourMeetsShots && result != HitResult.Ignored;
        return result;
    }

    /// <summary>Whether it is the armour of his tail that her shots are being tried against, and whether it has stopped one on this turn.</summary>
    private bool _armourMeetsShots, _armourStopped;

    /// <summary>
    /// Tries her shots against the armour of his tail where the tail now lies, as the cartridge does once his tail has
    /// moved, late in his own turn: the tip and the joint behind it stop the first shot that reaches them, unless he
    /// passes through her shots altogether just then.
    /// </summary>
    protected virtual void MeetShotsWithTailArmour()
    {
        (_armourMeetsShots, _armourStopped) = (true, false);
        TryPlayerShotsNow();
        (_armourMeetsShots, _armourStopped) = (false, false);
    }

    /// <inheritdoc/>
    protected override void AfterTailMoved() => MeetShotsWithTailArmour();

    /// <inheritdoc/>
    protected override void ReadFightValues() => ReadNorfairValues();

    /// <summary>Acts on the cues that are its alone, those of its turning about: facing out of the screen, and facing the other way.</summary>
    /// <param name="cue">The cue, its name and what follows it.</param>
    protected override void OnOwnCue(Cue cue)
    {
        switch (cue[0])
        {
            case "face_forward":
                IsTurning = true;
                break;

            case "flip":
                Tail.Mirror();
                IsTurning = false;
                Facing = cue[1] == "right" ? Facing.Right : Facing.Left;
                break;

            default:
                base.OnOwnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override ColourChange FightColours => _band.Colours;

    /// <inheritdoc/>
    protected override void EnterFight() => EnterNorfair();

    /// <inheritdoc/>
    protected override void BehaveFight(bool hurt) => BehaveInNorfair(hurt);

    /// <inheritdoc/>
    protected override void OnOpeningRoar() => _revealLeft = Values.ArenaRevealUpdates;

    /// <inheritdoc/>
    protected override bool MayTakeOff() => NorfairMayTakeOff();

    /// <inheritdoc/>
    protected override void OnLiftOff() => _phase.ChangeTo(new EnterArena());

    /// <summary>Steers the tail by what it is doing: as it sways and lashes, or through its part in the pogo.</summary>
    protected override void SteerTail()
    {
        if (Tail.Action is RidleyTail.Doing.None or RidleyTail.Doing.Neutral)
            SteerTailPlainly();
        else
            StepPogoTail();
    }

    /// <inheritdoc/>
    protected override bool TailMayWhip => _mode != Mode.NotFighting;


    /// <summary>What it is doing in Norfair, each stage of it a state of its own.</summary>
    private readonly StateMachine<NorfairRidley> _phase;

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
        _arenaReveal.Clear();
        _arenaReveal.AddRange(arena.Reveal.Select(ColourChange.From));
        _arenaRevealWords = [.. Enumerable.Range(0, arena.Reveal.Count).Select(step => $"reveal_{step}")];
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

    /// <summary>Sets it up for its fight in Norfair.</summary>
    protected virtual void EnterNorfair()
    {
        // His arena is marked explored as he begins, since the map explores nothing while he is there.
        RoomPlace place = Room.Place;
        for (int row = 0; row < Values.ArenaMapRows; row++)
        {
            Room.Progress.MarkExplored(place.Area, place.MapCell.X, place.MapCell.Y + row);
            _keptMaps.MarkLive(place.MapCell.X, place.MapCell.Y + row);
        }
        // In Norfair it stands behind Samus, where its data has it in front of her as aboard Ceres. The cartridge
        // draws it in front of the room's tiles as well, which one order of drawing cannot show together with its
        // standing behind her: here it is drawn among the room's things, behind her.
        InFrontOfTiles = false;
        Standing = Standing.Behind;

        Position = PixelPosition.FromWhole(Values.StartPlace.X, Values.StartPlace.Y);
        Facing = Facing.Right;
        PlayFacing("standing");
        _band = _bands[^1];

        // Its arena is hidden in black from the moment it is set up, so through the door's passage too: what it tells
        // of its arena stands in the room already, and hides it at once.
        this.Tell(ToldOfArena, "hidden");
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit) => false;

    /// <summary>Whether it may take off yet in Norfair: once the room has come out of the dark.</summary>
    /// <returns>True once it may.</returns>
    protected virtual bool NorfairMayTakeOff()
    {
        // A step of the room's colours shows on the first update of the hold and on every few after it.
        int held = Values.ArenaRevealUpdates - _revealLeft;
        if (held % Values.ArenaRevealStepUpdates == 0 && held / Values.ArenaRevealStepUpdates < _arenaRevealWords.Length)
            this.Tell(ToldOfArena, _arenaRevealWords[held / Values.ArenaRevealStepUpdates]);
        if (--_revealLeft > 0)
            return false;
        // The room's liquid rises as the room comes out of the dark.
        this.Tell(ToldOfLiquid, "rise");
        return true;
    }

    /// <summary>One update of it in Norfair; <paramref name="hurt"/> says its hurt holds, which is not as long as its flash.</summary>
    /// <param name="hurt">Whether its hurt holds: it then acts only every other update.</param>
    protected virtual void BehaveInNorfair(bool hurt)
    {
        Player samus = Room.Player;
        // Hurt, it acts only every other update, and loses its grip on how it carries Samus.
        bool acts = !hurt || Updates % Values.HurtActsEvery == 0;
        _hurtLag = hurt ? Math.Min(Values.HurtLagMost, _hurtLag + 1) : Math.Max(0, _hurtLag - Values.HurtLagEase);

        // Its pieces move before it acts, so those it breaks into this update first move on the next, as the
        // cartridge's enemies made in a turn first take theirs on the next update.
        StepPieces();
        if (acts)
        {
            UpdateIntangibility();
            if (_mode is Mode.Fighting && !_hold.Holds && PowerBombIsOut())
            {
                // A power bomb sends it straight at Samus.
                Tail.Do(RidleyTail.Doing.Neutral);
                Tail.SwingStep = Tail.SlowSwing;
                _phase.ChangeTo(new GrabApproach());
            }

            if (HasLiftedOff)
                StepFight(samus);
            else
                StepReveal();
            if (IsInMotion)
                StepBody();
        }

        if (_hold.Holds && (!hurt || _hurtLag >= Values.HurtLagMost))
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
        Camera camera = Room.Camera;
        PixelRect window = Room.AboutPlay(new PixelRect(camera.Left - Values.TouchMarginAcross, camera.Top - Values.TouchMarginDown, Values.TouchWindowWidth, Values.TouchWindowHeight));
        int x = Position.X.Whole, y = Position.Y.Whole;
        return x >= 0 && y >= 0 && x >= window.Left && x < window.Right && y >= window.Top && y < window.Bottom;
    }

    /// <summary>One update of its fight.</summary>
    /// <param name="samus">The player it fights.</param>
    protected virtual void StepFight(Player samus)
    {
        _phase.Step();
    }

    /// <summary>It makes for where its fight begins.</summary>
    private sealed class EnterArena : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            ridley.FlyToward(ridley.ArenaEntry, ridley.Values.ArenaEntryDivisor);
            if (!ridley.IsNear(ridley.ArenaEntry, ridley.Values.ArrivalReach, ridley.Values.ArrivalReach))
                return ridley._phase.Current;
            ridley._mode = Mode.Fighting;
            ridley.SelectAttack(samus);
            return ridley._phase.Current;
        }
    }

    /// <summary>It picks its next attack.</summary>
    private sealed class SelectAttackStage : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override string Name => "SelectAttack";

        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            ridley.SelectAttack(samus);
            return ridley._phase.Current;
        }
    }

    /// <summary>It begins to hover after a lunge that missed.</summary>
    private sealed class HoverSetup : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley._timer = ridley.Values.HoverUpdates;
            ridley._phase.ChangeTo(new Hover());
            return new Hover().Step(ridley);
        }
    }

    /// <summary>It makes for a hovering place, until it is there or has taken too long.</summary>
    private sealed class Hover : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (--ridley._timer <= 0)
            {
                ridley._phase.ChangeTo(new SelectAttackStage());
                return ridley._phase.Current;
            }

            RidleyAcrossData across = ridley.Values.HoverAcross;
            PixelPosition hover = PixelPosition.FromWhole(ridley.Across(across.FacingLeft, across.Turning, across.FacingRight), ridley.Values.HoverHeight);
            ridley.FlyToward(hover, ridley._band.HoverDivisor);
            if (ridley.IsNear(hover, ridley.Values.ArrivalReach, ridley.Values.ArrivalReach))
                ridley._phase.ChangeTo(new SelectAttackStage());
            return ridley._phase.Current;
        }
    }

    /// <summary>It begins a swoop.</summary>
    private sealed class SwoopSetup : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.SwoopHeading = 0;
            ridley._phase.ChangeTo(new SwoopMoveToStart());
            return new SwoopMoveToStart().Step(ridley);
        }
    }

    /// <summary>It makes for where its swoop starts, high at the side behind it.</summary>
    private sealed class SwoopMoveToStart : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            RidleyAcrossData across = ridley.Values.SwoopStartAcross;
            PixelPosition start = PixelPosition.FromWhole(ridley.Across(across.FacingLeft, across.Turning, across.FacingRight), ridley.Values.SwoopStartHeight);
            ridley.FlyToward(start, ridley.Values.SwoopStartDivisor);
            if (!ridley.IsNear(start, ridley.Values.ArrivalReach, ridley.Values.ArrivalReach))
                return ridley._phase.Current;
            (ridley._swoopTimer, ridley.SwoopHeading) = (ridley.Values.SwoopDrop.Updates, 0);
            ridley._phase.ChangeTo(new SwoopAimDown());
            return ridley._phase.Current;
        }
    }

    /// <summary>It drops from there, all but straight down.</summary>
    private sealed class SwoopAimDown : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (ridley.Swoop(ridley.Values.SwoopDrop.Turn, ridley.Values.SwoopDrop.Heading, ridley.Values.SwoopDropSpeed, ridley.Values.SwoopAcross.Updates))
                ridley._phase.ChangeTo(new SwoopAimSideways());
            return ridley._phase.Current;
        }
    }

    /// <summary>Its drop turns across the room, its tail lashing at the end of it.</summary>
    private sealed class SwoopAimSideways : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (ridley.Swoop(ridley.Values.SwoopAcross.Turn, ridley.Values.SwoopAcross.Heading, ridley.Values.SwoopAcrossSpeed, ridley.Values.SwoopTurnUp.Updates))
            {
                ridley._phase.ChangeTo(new SwoopAimUp());
                ridley.Tail.OrderWhip();
            }
            return ridley._phase.Current;
        }
    }

    /// <summary>It turns upward.</summary>
    private sealed class SwoopAimUp : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (ridley.Swoop(ridley.Values.SwoopTurnUp.Turn, ridley.Values.SwoopTurnUp.Heading, ridley.Values.SwoopTurnUpSpeed, ridley.Values.SwoopClimb.Updates))
                ridley._phase.ChangeTo(new SwoopClimb());
            return ridley._phase.Current;
        }
    }

    /// <summary>It climbs, and turns about at the end of it.</summary>
    private sealed class SwoopClimb : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (ridley.Swoop(ridley.Values.SwoopClimb.Turn, ridley.Values.SwoopClimb.Heading, ridley.Values.SwoopClimbSpeed, ridley.Values.SwoopRecover.Updates))
            {
                ridley._phase.ChangeTo(new SwoopRecover());
                ridley.TurnToFaceRoom();
            }
            return ridley._phase.Current;
        }
    }

    /// <summary>It slows as it climbs on, and then lunges at Samus if it can.</summary>
    private sealed class SwoopRecover : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            ridley.SetSwoopSpeed(ridley.Values.SwoopRecover.Turn, false, ridley.Values.SwoopRecover.Heading, Pixels.FromNumber(ridley.Values.SwoopRecoverSpeed));
            if (--ridley._swoopTimer > 0)
                return ridley._phase.Current;
            ridley._phase.ChangeTo(ridley.CanSeize(samus) ? new GrabApproach() : new SelectAttackStage());
            return ridley._phase.Current;
        }
    }

    /// <summary>Samus spin jumps, and it draws its tail in to sweep.</summary>
    private sealed class WallSweepSetup : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.Tail.LinkSpacing = ridley.Values.SweepTailSpacing;
            ridley.Tail.ExtensionSpeed = ridley.Values.SweepTailExtension;
            ridley._phase.ChangeTo(new SweepToWallBehind());
            ridley._timer = ridley.Random.Last.Part(0, 5) + ridley.Values.SweepFirstUpdates;
            return new SweepToWallBehind().Step(ridley);
        }
    }

    /// <summary>It sweeps to the wall at its back, lashing and breathing fire.</summary>
    private sealed class SweepToWallBehind : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            bool behind = ridley._phase.Current is SweepToWallBehind;
            RidleyAcrossData across = behind ? ridley.Values.SweepBehindAcross : ridley.Values.SweepAheadAcross;
            ridley.FlyToward(PixelPosition.FromWhole(ridley.Across(across.FacingLeft, across.Turning, across.FacingRight), Math.Min(samus.Position.Y.Whole, ridley.Values.SweepLowest)), ridley._band.HoverDivisor);
            ridley.Tail.OrderWhip();
            if (!((ISpinJumps)samus).IsSpinJumping)
            {
                ridley.BeginPogo();
                return ridley._phase.Current;
            }

            if (ridley.Random.Last.Part(0, 8) >= ridley.Values.SweepFireChance && !ridley.IsRoaring && !ridley.IsTurning)
                ridley.PlayFacing("fireballing");
            if (--ridley._timer > 0)
                return ridley._phase.Current;
            ridley._phase.ChangeTo(behind ? new SweepToWallAhead() : new SweepToWallBehind());
            ridley._timer = ridley.Values.SweepUpdates;
            ridley.TurnToFaceRoom();
            return ridley._phase.Current;
        }
    }

    /// <summary>It sweeps to the wall it faces, in the same way.</summary>
    private sealed class SweepToWallAhead : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            bool behind = ridley._phase.Current is SweepToWallBehind;
            RidleyAcrossData across = behind ? ridley.Values.SweepBehindAcross : ridley.Values.SweepAheadAcross;
            ridley.FlyToward(PixelPosition.FromWhole(ridley.Across(across.FacingLeft, across.Turning, across.FacingRight), Math.Min(samus.Position.Y.Whole, ridley.Values.SweepLowest)), ridley._band.HoverDivisor);
            ridley.Tail.OrderWhip();
            if (!((ISpinJumps)samus).IsSpinJumping)
            {
                ridley.BeginPogo();
                return ridley._phase.Current;
            }

            if (ridley.Random.Last.Part(0, 8) >= ridley.Values.SweepFireChance && !ridley.IsRoaring && !ridley.IsTurning)
                ridley.PlayFacing("fireballing");
            if (--ridley._timer > 0)
                return ridley._phase.Current;
            ridley._phase.ChangeTo(behind ? new SweepToWallAhead() : new SweepToWallBehind());
            ridley._timer = ridley.Values.SweepUpdates;
            ridley.TurnToFaceRoom();
            return ridley._phase.Current;
        }
    }

    /// <summary>It is to bounce on its tail, and makes for a place high enough.</summary>
    private sealed class PogoMoveToSide : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (ridley.Position.Y.Whole < ridley.Values.PogoHeight)
            {
                ridley.TurnToFaceRoom();
                ridley._timer = ridley.Values.PogoSettleUpdates;
                ridley._phase.ChangeTo(new PogoMoveToHeight());
                return new PogoMoveToHeight().Step(ridley);
            }

            RidleyAcrossData across = ridley.Values.PogoSideAcross;
            ridley.FlyToward(PixelPosition.FromWhole(ridley.Across(across.FacingLeft, across.Turning, across.FacingRight), ridley.Values.PogoHeight), ridley.Values.PogoDivisor);
            return ridley._phase.Current;
        }
    }

    /// <summary>It settles at the height it starts bouncing from.</summary>
    private sealed class PogoMoveToHeight : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.FlyToward(PixelPosition.FromWhole(ridley.Position.X.Whole, ridley.Values.PogoHeight), ridley.Values.PogoDivisor);
            if (--ridley._timer > 0)
                return ridley._phase.Current;
            ridley.Tail.Do(RidleyTail.Doing.PogoSetup);
            ridley.StepPogoTail();
            ridley._pogoWay = ridley.Velocity.X.IsNegative ? Facing.Left : Facing.Right;
            ridley.LaunchPogo();
            ridley._phase.ChangeTo(new PogoFall());
            ridley._timer = ridley.Random.Last.Part(0, 6) + ridley.Values.PogoUpdates;
            return ridley._phase.Current;
        }
    }

    /// <summary>It falls toward its tail's bounce, and snatches up Samus if she is under it.</summary>
    private sealed class PogoFall : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            if (ridley.CanSeize(samus) && ridley.ClawsReach(samus, ridley.Values.PogoSnatchReach.X, ridley.Values.PogoSnatchReach.Y))
            {
                // Samus under its claws as it comes down is snatched up.
                Pixels lift = ridley.Velocity.Y.Abs() > ridley.Values.SnatchLift ? ridley.Velocity.Y.Abs() : ridley.Values.SnatchLift;
                ridley.Velocity = ridley.Velocity.WithY(-lift);
                ridley.Tail.Do(RidleyTail.Doing.Neutral);
                ridley.Tail.SwingStep = ridley.Tail.SlowSwing;
                ridley.Seize(samus);
                return ridley._phase.Current;
            }

            Pixels fall = ridley.Velocity.Y + ridley._pogoFallGain;
            ridley.Velocity = ridley.Velocity.WithY(fall > ridley.Values.PogoMostFall ? ridley.Values.PogoMostFall : fall);
            if (!ridley.TailTouchesTerrain())
                return ridley._phase.Current;
            if (ridley.Values.DustEffect.Length > 0)
                ridley.LeaveHoldingPlace(ridley.Values.DustEffect, ridley.Tail.Tip.Position + PixelOffset.FromWhole(0, ridley.Values.PogoDustBelowTip));
            ridley.Sound(ridley.Values.BounceSound);
            ridley.Room.Shake(ridley.Values.PogoShakeStrength, ridley.Values.PogoShakeUpdates, ShakeWay.Down, ShakeReach.TilesAndBackdrops);
            ridley.ChoosePogoWay(samus);
            ridley.LaunchPogo();
            foreach (ChainSwing.Joint link in ridley.Tail.Links)
            {
                link.Distance = link.Rest;
                link.TargetDistance = ridley.Values.BounceLinkLength;
            }

            ridley.Tail.Do(RidleyTail.Doing.Bouncing);
            if (++ridley._pogoBounces >= ridley.Values.BouncesToFire)
            {
                ridley._pogoBounces = 0;
                if (!ridley.IsTurning)
                    ridley.PlayFacing("fireballing");
            }

            ridley._phase.ChangeTo(new PogoRise());
            return ridley._phase.Current;
        }
    }

    /// <summary>It rises from a bounce.</summary>
    private sealed class PogoRise : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            if (samus.Position.Y.Whole < ridley.Values.SamusLowInRoom || --ridley._timer <= 0)
            {
                ridley.Tail.Do(RidleyTail.Doing.Neutral);
                ridley.Tail.SwingStep = ridley.Tail.SlowSwing;
                ridley._phase.ChangeTo(new SelectAttackStage());
                return ridley._phase.Current;
            }

            Pixels rise = ridley.Velocity.Y + ridley._pogoRiseGain;
            if (rise.IsNegative)
            {
                ridley.Velocity = ridley.Velocity.WithY(rise);
                return ridley._phase.Current;
            }

            ridley.Velocity = ridley.Velocity.WithY(Pixels.Zero);
            ridley._phase.ChangeTo(new PogoFall());
            return ridley._phase.Current;
        }
    }

    /// <summary>It lunges to seize Samus.</summary>
    private sealed class GrabApproach : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            Player samus = ridley.Room.Player;
            bool right = ridley.Facing == Facing.Right && !ridley.IsTurning;
            if (!ridley.CanSeize(samus))
            {
                ridley.MissLunge();
                return ridley._phase.Current;
            }

            int past = ridley.Position.X.Whole - samus.Position.X.Whole;
            bool passed = right ? past >= 0 : past < 0;
            if (ridley.HitBounds || (passed && Math.Abs(past) >= ridley.Values.GrabPastSamus) || ridley.Position.Y.Whole + ridley.Values.GrabClawsDown >= samus.Position.Y.Whole)
            {
                ridley.MissLunge();
                return ridley._phase.Current;
            }

            ridley.FlyToward(samus.Position + PixelOffset.FromWhole(ridley.Facing == Facing.Left && !ridley.IsTurning ? -ridley.Values.GrabAim.X : ridley.Values.GrabAim.X, ridley.Values.GrabAim.Y), ridley._band.GrabDivisor);
            if (!ridley.ClawsReach(samus, ridley.Values.GrabClawReach.X, ridley.Values.GrabClawReach.Y))
                return ridley._phase.Current;
            ridley.Velocity = ridley.Velocity.WithY(-ridley.Velocity.Y);
            ridley.Seize(samus);
            return ridley._phase.Current;
        }
    }

    /// <summary>It keeps out of the way of a power bomb.</summary>
    private sealed class PowerBombDodge : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.Dodge();
            return ridley._phase.Current;
        }
    }

    /// <summary>It goes on carrying Samus after a power bomb.</summary>
    private sealed class CarrySetup : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.BeginCarry();
            return ridley._phase.Current;
        }
    }

    /// <summary>It carries her toward the side it faces.</summary>
    private sealed class CarryMoveToAnchor : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.FlyToward(ridley._target, ridley.Values.CarryDivisor);
            if (--ridley._timer <= 0)
            {
                ridley._timer = ridley.Values.CarryRiseUpdates;
                ridley._phase.ChangeTo(new CarryRise());
            }
            return ridley._phase.Current;
        }
    }

    /// <summary>It carries her up, and lets her go at the end of it.</summary>
    private sealed class CarryRise : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (--ridley._timer > 0)
            {
                ridley.FlyToward(new PixelPosition(ridley._target.X, Pixels.FromWhole(ridley.Values.CarryHeight)), ridley.Values.CarryDivisor);
                return ridley._phase.Current;
            }

            ridley.Tail.LinkSpacing = ridley.Values.ReleaseTailSpacing;
            ridley.Tail.ExtensionSpeed = ridley.Values.TailExtension;
            ridley.LetSamusGo();
            ridley._timer = ridley.Values.CarryReleaseUpdates;
            ridley._phase.ChangeTo(new CarryRelease());
            return ridley._phase.Current;
        }
    }

    /// <summary>It flies clear of her.</summary>
    private sealed class CarryRelease : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (--ridley._timer > 0)
            {
                RidleyAcrossData across = ridley.Values.ReleaseAcross;
                ridley.FlyToward(PixelPosition.FromWhole(ridley.Across(across.FacingLeft, across.Turning, across.FacingRight), ridley.Values.ReleaseHeight), ridley.Values.CarryDivisor);
                return ridley._phase.Current;
            }

            ridley.Tail.LinkSpacing = ridley.Values.TailSpacing;
            ridley.Tail.ExtensionSpeed = ridley.Values.TailExtension;
            ridley._phase.ChangeTo(new SelectAttackStage());
            return ridley._phase.Current;
        }
    }

    /// <summary>Dying, it makes for the middle of the room.</summary>
    private sealed class MoveToDeathSpot : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.StepToDeathSpot();
            return ridley._phase.Current;
        }
    }

    /// <summary>It roars its last.</summary>
    private sealed class DeathRoar : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.FlyToward(ridley.DeathSpot, ridley.Values.DeathDivisor, ridley.Values.DeathReversalBoost);
            if (--ridley._timer > 0)
                return ridley._phase.Current;
            ridley.Velocity = PixelVelocity.Zero;
            ridley.Tell(ridley.ToldOfLiquid, "drain");
            ridley.BeginExploding();
            ridley._timer = ridley.Values.DeathExplosionsUpdates;
            ridley._phase.ChangeTo(new DeathExplosions());
            return new DeathExplosions().Step(ridley);
        }
    }

    /// <summary>Blasts break out over it, and it breaks up at the end of them.</summary>
    private sealed class DeathExplosions : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.Explode();
            if (--ridley._timer > 0)
                return ridley._phase.Current;
            if (ridley._hold.Holds)
                ridley.LetSamusGo();
            ridley._phase.ChangeTo(new DeathBreakup());
            ridley.Velocity = PixelVelocity.Zero;
            ridley.BreakUp();
            return ridley._phase.Current;
        }
    }

    /// <summary>It is in pieces, itself no longer seen.</summary>
    private sealed class DeathBreakup : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            ridley.Explode();
            ridley.IsInMotion = false;
            ridley.Visible = false;
            ridley._timer = ridley.Values.PiecesFallUpdates;
            ridley._phase.ChangeTo(new DeathWait());
            return ridley._phase.Current;
        }
    }

    /// <summary>Its pieces fall.</summary>
    private sealed class DeathWait : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (--ridley._timer <= 0)
            {
                ridley._timer = ridley.Values.DeathStillUpdates;
                ridley._phase.ChangeTo(new DeathFinish());
            }
            return ridley._phase.Current;
        }
    }

    /// <summary>The room is still, until it scatters its drops and is gone.</summary>
    private sealed class DeathFinish : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            if (--ridley._timer > 0)
                return ridley._phase.Current;
            ridley.DropScattered(ridley._scatteredDrops, ridley.Values.DeathDrops, ridley._dropScatter, PixelPosition.Origin);

            ridley.AskVictoryMusic();
            ridley._phase.ChangeTo(new DeathComplete());
            ridley.Die();
            return ridley._phase.Current;
        }
    }

    /// <summary>Its drops are scattered, the music of its defeat is asked for, and nothing more is done.</summary>
    private sealed class DeathComplete : State<NorfairRidley>
    {
        /// <inheritdoc/>
        public override State<NorfairRidley> Step(NorfairRidley ridley)
        {
            return ridley._phase.Current;
        }
    }

    /// <summary>Picks its next attack by what Samus is doing, and begins it at once.</summary>
    /// <param name="samus">The player, asked what they are doing and how low they are.</param>
    protected virtual void SelectAttack(Player samus)
    {
        int roll = Random.Draw().Part(0, 3);
        if (((ISpinJumps)samus).IsSpinJumping)
        {
            _phase.ChangeTo(new WallSweepSetup());
        }
        else if (Health.IsEmpty)
        {
            _deathLungesMade++;
            _phase.ChangeTo(new GrabApproach());
        }
        else if (Health.Current < Values.WoundedHealth)
        {
            _phase.ChangeTo(roll < Values.WoundedPogoChances ? new PogoMoveToSide() : new SwoopSetup());
        }
        else if (samus.Position.Y.Whole >= Values.SamusLowInRoom)
        {
            _phase.ChangeTo(new PogoMoveToSide());
        }
        else if (CanSeize(samus))
        {
            _phase.ChangeTo(roll < Values.GrabChances ? new GrabApproach() : new PogoMoveToSide());
        }
        else
        {
            _phase.ChangeTo(roll < Values.PogoChances ? new PogoMoveToSide() : new SwoopSetup());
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
    /// right, and its speed moves toward a speed. Returns whether the leg is over, when whoever asked goes on to the next.
    /// </summary>
    /// <param name="turn">How far its heading turns an update, in 256ths of a 256th of a turn.</param>
    /// <param name="headingFacingRight">The heading it turns no further than when it faces right, in the same, from straight down toward the right; the other way about when it faces left.</param>
    /// <param name="speed">The speed it moves toward, in pixels an update.</param>
    /// <param name="nextUpdates">How many updates the leg that follows lasts.</param>
    /// <returns>True once the leg is over.</returns>
    protected virtual bool Swoop(int turn, int headingFacingRight, double speed, int nextUpdates)
    {
        bool right = Facing != Facing.Left || IsTurning;
        SetSwoopSpeed(turn, !right, right ? headingFacingRight : -headingFacingRight, Pixels.FromNumber(speed));
        if (--_swoopTimer > 0)
            return false;
        _swoopTimer = nextUpdates;
        return true;
    }

    /// <summary>
    /// Turns about, if it has its back to the middle of the room. The turn's pictures, and his facing out of the
    /// screen with them, begin an update later than any other of his timelines would: the cartridge starts the turn
    /// after two updates where it starts the rest after one, the picture he shows held meanwhile.
    /// </summary>
    protected virtual void TurnToFaceRoom()
    {
        if (IsTurning)
            return;
        bool rightHalf = Position.X.Whole >= Values.RoomMiddle;
        if (Facing == Facing.Left ? rightHalf : !rightHalf)
            return;
        PlayAfterHolding(Facing == Facing.Left ? "turn_left_to_right" : "turn_right_to_left", Values.TurnHeldUpdates);
    }

    /// <summary>Begins its bouncing on its tail.</summary>
    protected virtual void BeginPogo()
    {
        Tail.ExtensionSpeed = Values.TailExtension;
        Tail.LinkSpacing = Values.TailSpacing;
        Tail.Do(RidleyTail.Doing.Neutral);
        _phase.ChangeTo(new PogoMoveToSide());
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
            _pogoWay = x < Values.RoomMiddle ? Facing.Right : Facing.Left;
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
            bool away = (Random.Last.Number & 0xFFFF) < Values.PogoAwayChance;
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
            Tail.SwingStep = doing == RidleyTail.Doing.Stabbing ? Tail.StabSwing : Tail.WhipSwing;
            Tail.LeftwardTarget = right ? 0 : null;
            Tail.RightwardTarget = right ? null : 0;
        }

        bool restsFalling = false;
        if (Tail.IsAllMoving && Tail.LeftwardTarget is null && Tail.RightwardTarget is null &&
            (Random.Last.Part(0, 8) >= Values.TailWhipChance || Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole) < Values.TailWhipNearness))
        {
            // It lashes a whole turn round, to come down pointing at the floor.
            Tail.LeftwardTarget = -Turns.PerTurn;
            Tail.SwingStep = Tail.WhipSwing;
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
                    link.TargetDistance = Values.StabLinkLength;
                    link.Angle = 0;
                }

                Tail.Base.Activate();
            }

            (Tail.LeftwardTarget, Tail.RightwardTarget) = (null, null);
            Tail.SwingStep = 0;
        }

        Tail.SwingLinks();
        bool moving = !Tail.IsAtRest;
        Tail.Do(doing switch
        {
            RidleyTail.Doing.PogoSetup => RidleyTail.Doing.PointingDown,
            RidleyTail.Doing.PointingDown => moving ? RidleyTail.Doing.PointingDown : RidleyTail.Doing.Bouncing,
            RidleyTail.Doing.Bouncing => restsFalling ? RidleyTail.Doing.ReadyingStab : RidleyTail.Doing.Bouncing,
            RidleyTail.Doing.ReadyingStab => restsFalling ? RidleyTail.Doing.Stabbing : RidleyTail.Doing.ReadyingStab,
            RidleyTail.Doing.Stabbing => RidleyTail.Doing.Stabbing,
            _ => throw new InvalidOperationException($"Ridley's tail has no part in the pogo called {doing}."),
        });
    }

    /// <summary>Whether the end of its tail has reached the floor.</summary>
    /// <returns>True while it is against the floor.</returns>
    protected virtual bool TailTouchesTerrain()
    {
        if (Probe(Tail.Tip.Position + PixelOffset.FromWhole(0, Values.TailTipFloorReach)))
            return true;
        return Tail.Links.Skip(1).Take(Tail.Links.Count - 2).Reverse().Take(Values.TailLinksProbed).Any(link => Probe(link.Position + PixelOffset.FromWhole(0, Values.TailLinkFloorReach)));
    }

    /// <summary>Whether the pixel at a place is solid, a slope counting as a wall whole.</summary>
    /// <param name="at">The place in the room.</param>
    /// <returns>True for a solid pixel.</returns>
    protected virtual bool Probe(PixelPosition at) => Room.Terrain.IsSolidIn(new PixelRect(at.X.Whole, at.Y.Whole, 1, 1), SlopeTreatment.Wall);

    /// <summary>
    /// Whether Samus is doing anything it can take hold of her in: not spinning, on the grapple beam (swinging, held
    /// in place by it or against a wall by it), damage boosting, or seized by Draygon.
    /// </summary>
    /// <param name="samus">The player, asked whether they can be carried off.</param>
    /// <returns>True while it can take hold of her.</returns>
    protected virtual bool CanSeize(Player samus) => samus is ICanBeSeized { CanBeCarriedOff: true };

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
        FlyToward(DeathSpot, Values.DeathDivisor, Values.DeathReversalBoost);
        if (IsNear(DeathSpot, Values.DeathSpotReach, Values.DeathSpotReach))
            BeginDeathRoar();
    }

    /// <summary>Begins carrying Samus up toward a side of the room.</summary>
    protected virtual void BeginCarry()
    {
        RidleyAcrossData across = Values.CarryAcross;
        _target = PixelPosition.FromWhole(Across(across.FacingLeft, across.Turning, across.FacingRight), Position.Y.Whole < Values.CarryHighAbove ? Values.CarryHeight : Position.Y.Whole - Values.CarryLift);
        _timer = Values.CarryUpdates;
        _phase.ChangeTo(new CarryMoveToAnchor());
        FlyToward(_target, Values.CarryDivisor);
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
        int drawIn = Values.GripDrawIn;
        _grabOffset = PixelOffset.FromWhole(TowardNothing(_grabOffset.X.Whole, drawIn), TowardNothing(_grabOffset.Y.Whole, drawIn));
        PixelPosition claws = ClawPosition;
        samus.BeMovedTo(new PixelPosition(
            samus.Position.X.WithWhole(claws.X.Whole + _grabOffset.X.Whole),
            samus.Position.Y.WithWhole(claws.Y.Whole + _grabOffset.Y.Whole)));

        static int TowardNothing(int offset, int by) => offset > 0 ? Math.Max(0, offset - by) : Math.Min(0, offset + by);
    }

    /// <summary>Lets Samus go, with a lash of its tail after her.</summary>
    protected virtual void LetSamusGo()
    {
        Tail.OrderWhip();
        Tail.Do(RidleyTail.Doing.Neutral);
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
            _phase.ChangeTo(new PowerBombDodge());
            Dodge();
            return;
        }

        _phase.ChangeTo(new HoverSetup());
        Tail.OrderWhip();
    }

    /// <summary>Keeps to the corner of the room farthest from a power bomb until it is over.</summary>
    protected virtual void Dodge()
    {
        if (PowerBomb() is not { } bomb)
        {
            _mode = Mode.Fighting;
            _phase.ChangeTo(_hold.Holds ? new CarrySetup() : new SelectAttackStage());
            return;
        }

        _mode = Mode.PowerBombDodge;
        FlyToward(PixelPosition.FromWhole(
            bomb.Position.X.Whole >= Values.DodgeSplit.X ? Values.DodgeTopLeft.X : Values.DodgeBottomRight.X,
            bomb.Position.Y.Whole >= Values.DodgeSplit.Y ? Values.DodgeTopLeft.Y : Values.DodgeBottomRight.Y), _band.HoverDivisor);
    }

    /// <summary>Begins its death, if its health is gone: it makes for the middle of the room.</summary>
    protected virtual void BeginDying()
    {
        if (!Health.IsEmpty || _mode == Mode.Dying)
            return;
        _mode = Mode.Dying;
        IsIntangible = true;
        _phase.ChangeTo(new MoveToDeathSpot());
    }

    /// <summary>Begins its last roar, whether or not it has reached the middle of the room.</summary>
    protected virtual void BeginDeathRoar()
    {
        PlayFacing("death_roar");
        _timer = Values.DeathRoarUpdates;
        _phase.ChangeTo(new DeathRoar());
    }
}
