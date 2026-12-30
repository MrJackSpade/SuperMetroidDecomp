using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Ki-Hunter: a wasp. With its wings it patrols back and forth, bobbing, and swoops down in an arc through where
/// Samus stands. Hurt badly enough it loses its wings, which flutter to the ground, and from then on it hops after
/// her and spits acid when she is near. Some are placed without wings.
/// </summary>
/// <remarks>
/// Its timelines are "flying_left" and "flying_right"; "swoop_left" and "swoop_right", whose cue "return_to_flying"
/// puts it back to flying; "jump_left" and "jump_right", whose cue "hop" launches it; "land_left" and "land_right",
/// whose cue "think" sets it choosing what to do next; "spit_left" and "spit_right", whose cue "spit" lets the acid
/// go and whose "think" follows it; and "wings_left", "wings_right" and "detached_wings" for the visual named
/// "Wings". Its shot is "acid". Its loose wings turn by the speed curve its data names.
/// </remarks>
[ModOverridable]
public partial class KiHunter : Enemy
{
    /// <inheritdoc/>
    public override KiHunterValues Values => (KiHunterValues)base.Values;

    /// <inheritdoc/>
    protected override KiHunterValues NewValues() => new();

    /// <summary>Whether it is placed already without its wings.</summary>
    [Export]
    public virtual bool Wingless { get; set; }

    /// <summary>The health at or below which it loses its wings.</summary>
    [Export]
    public virtual int WingsLostAtHealth { get; set; }

    /// <summary>Half a turn, in 256ths of a turn.</summary>
    private const int HalfTurn = Turns.PerTurn / 2;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<KiHunter> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public KiHunter()
    {
        _doing = new StateMachine<KiHunter>(this, new Patrolling());
        _wings = new StateMachine<KiHunter>(this, new Attached());
    }

    /// <summary>The way it flies, swoops or hops across, which its pictures show.</summary>
    private Facing _heading;

    /// <summary>How fast it flies or hops across, in whole pixels an update, the way it heads.</summary>
    private int _acrossSpeed;

    /// <summary>Its speed down in its patrol, its climb back, its fall and its hops; less than nothing for up.</summary>
    private Pixels _downSpeed;

    /// <summary>The height in the room it bobs up past before it turns down, in pixels.</summary>
    private int _upperY;

    /// <summary>The height in the room at which its bobbing turns up again, in pixels.</summary>
    private int _lowerY;

    /// <summary>The height in the room it was placed at, in pixels, above which a climb out of a broken-off swoop ends.</summary>
    private int _placedY;

    /// <summary>
    /// Where on its swoop's half oval it is, in 256ths of a turn: the lower half turn, which it goes through downward
    /// from either end; out of it, the swoop is over.
    /// </summary>
    private int _swoopAngle;

    /// <summary>How far its swoop turns an update, in 256ths of an angle step, less than nothing heading left; it quickens as it goes.</summary>
    private int _swoopTurn;

    /// <summary>Half the width of its swoop's oval, in pixels: how far off Samus was across as it began.</summary>
    private int _swoopAcross;

    /// <summary>The depth of its swoop's oval, in pixels: how far below it Samus was as it began.</summary>
    private int _swoopDown;

    /// <summary>Where Samus was across the room as its swoop began, in pixels: the middle of the oval.</summary>
    private int _swoopTargetX;

    /// <summary>The height in the room its swoop began at, in pixels, which its depth is measured from.</summary>
    private int _swoopOriginY;

    /// <summary>The updates left of its wait to choose what to do next, after a landing or a spit.</summary>
    private Countdown _wait;

    /// <summary>The way it spits, settled as it starts to.</summary>
    private Facing _spits;

    /// <summary>The curve its loose wings turn by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>What steps its wings' timeline; null for one placed without wings.</summary>
    private TimelinePlayer? _wingsPlayer;

    /// <summary>What has become of its wings, each a state of its own.</summary>
    private readonly StateMachine<KiHunter> _wings;

    /// <summary>Where on their arc its loose wings are, in 256ths of a turn.</summary>
    private int _wingAngle;

    /// <summary>How far its loose wings have turned since their arc began, in 256ths of an angle step, less than nothing on the outward arc.</summary>
    private int _wingAngleParts;

    /// <summary>Where on their speed curve its loose wings are, in 256ths of a mark: the speed there is how far they next turn.</summary>
    private int _wingPlace;

    /// <summary>Where in the room its loose wings are, in pixels.</summary>
    private (int X, int Y) _wingAt;

    /// <summary>Where in the room the arc its loose wings are on began, in pixels, which the arc is measured from.</summary>
    private (int X, int Y) _wingCentre;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        Play("flying_left");
        _heading = Facing.Left;
        _acrossSpeed = Values.PatrolSpeed;
        _downSpeed = Pixels.FromWhole(Values.PatrolSpeed);
        _upperY = Position.Y.Whole - Values.PatrolRise;
        _lowerY = _upperY + Values.PatrolDepth;
        _placedY = Position.Y.Whole;
        if (Wingless)
        {
            _wings.ChangeTo(new Gone());
            _doing.ChangeTo(new Falling());
            _downSpeed = Pixels.FromWhole(Values.WinglessFallSpeed);
            WingsVisual?.SetShown(false);
        }
        else
        {
            _wingsPlayer = new TimelinePlayer(Timelines.Get("wings_left"));
        }
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "return_to_flying":
                Play(_heading == Facing.Right ? "flying_right" : "flying_left", restart: true);
                if (_wings.Current is Attached)
                    _wingsPlayer = new TimelinePlayer(Timelines.Get(_heading == Facing.Right ? "wings_right" : "wings_left"));
                break;
            case "hop":
                _doing.ChangeTo(new Hopping());
                break;
            case "think":
                _doing.ChangeTo(new Thinking());
                break;
            case "spit":
                PixelPosition mouth = PixelPosition.FromWhole(Position.X.Whole + (_spits == Facing.Left ? -Values.SpitReach : Values.SpitReach), Position.Y.Whole - Values.SpitHeight);
                Sound(Values.SpitSound);
                Fire("acid", mouth, new PixelVelocity(_spits.Toward(Shot("acid").Speed), Pixels.Zero));
                _wait = Countdown.Of(Values.SpitWait);
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();

        StepWings();
    }

    /// <summary>It flies back and forth, bobbing, until Samus is near enough below.</summary>
    private sealed class Patrolling : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            kiHunter.Patrol();
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It is at the start of its swoop, still shown flying.</summary>
    private sealed class Swooping : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            // A sixteenth of a turn into its arc, it strikes.
            if (kiHunter._heading == Facing.Left ? kiHunter._swoopAngle < Turns.PerTurn - kiHunter.Values.StrikeAfterSteps : kiHunter._swoopAngle >= HalfTurn + kiHunter.Values.StrikeAfterSteps)
            {
                kiHunter._doing.ChangeTo(new Striking());
                kiHunter.Play(kiHunter._heading == Facing.Left ? "swoop_left" : "swoop_right", restart: true);
            }

            kiHunter.Swoop();
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It is far enough into its swoop to be shown striking, and swoops on.</summary>
    private sealed class Striking : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            kiHunter.Swoop();
            return kiHunter._doing.Current;
        }
    }

    /// <summary>Its swoop met something, and it climbs back to the height it was placed at.</summary>
    private sealed class Recovering : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            if (kiHunter.MoveAcrossBy(kiHunter._heading.Toward(Pixels.FromWhole(kiHunter._acrossSpeed))).Blocked)
            {
                kiHunter._doing.ChangeTo(new Patrolling());
                return kiHunter._doing.Current;
            }

            kiHunter.Align();
            if (kiHunter.MoveDownBy(kiHunter._downSpeed).Blocked || kiHunter.Position.Y.Whole < kiHunter._placedY)
                kiHunter._doing.ChangeTo(new Patrolling());
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It falls until it lands: just now wingless, or placed so.</summary>
    private sealed class Falling : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            if (kiHunter.MoveDownBy(kiHunter._downSpeed).Blocked)
                kiHunter._doing.ChangeTo(new StartHop());
            else
                kiHunter._downSpeed += Pixels.FromNumber(kiHunter.Values.Gravity);
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It turns to Samus and sets itself to hop.</summary>
    private sealed class StartHop : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            kiHunter._doing.ChangeTo(new Posed());
            // Leftward with Samus in its own pixel, as the cartridge's hops.
            kiHunter._heading = kiHunter.Position.X.Whole >= kiHunter.Target.X.Whole ? Facing.Left : Facing.Right;
            kiHunter._acrossSpeed = kiHunter.Values.HopAcrossSpeed;
            // The number last drawn decides whether this hop starts a pixel slower.
            kiHunter._downSpeed = Pixels.FromWhole(kiHunter.Random.Last.Part(0, 1) - kiHunter.Values.HopUpSpeed);
            kiHunter.Play(kiHunter._heading == Facing.Left ? "jump_left" : "jump_right", restart: true);
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It stands while a timeline plays, a hop's start, a landing or a spit, whose cue says what comes next.</summary>
    private sealed class Posed : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It is in the air of a hop.</summary>
    private sealed class Hopping : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            kiHunter.Hop();
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It waits, and then spits if Samus is near across, or hops.</summary>
    private sealed class Thinking : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            if (kiHunter._wait.IsOver)
                return kiHunter._doing.Current;
            kiHunter._wait = kiHunter._wait.Stepped();
            if (kiHunter._wait.IsRunning)
                return kiHunter._doing.Current;
            kiHunter._doing.ChangeTo(kiHunter.PlayerWithinAcross(kiHunter.Values.SpitRange) ? new ChoosingSpit() : new StartHop());
            return kiHunter._doing.Current;
        }
    }

    /// <summary>It turns to Samus and starts to spit.</summary>
    private sealed class ChoosingSpit : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter kiHunter)
        {
            // Leftward with Samus in its own pixel, as the cartridge's spits.
            kiHunter._spits =kiHunter.Position.X.Whole < kiHunter.Target.X.Whole ? Facing.Right : Facing.Left;
            kiHunter.Play(kiHunter._spits == Facing.Right ? "spit_right" : "spit_left", restart: true);
            kiHunter._doing.ChangeTo(new Posed());
            return kiHunter._doing.Current;
        }
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part)
    {
        if (_wings.Current is Gone || Health.Current > WingsLostAtHealth || !Flies)
            return;
        _doing.ChangeTo(new Falling());
        _downSpeed = Pixels.FromWhole(Values.WinglessFallSpeed);
        if (_wings.Current is Attached)
            LoseWings();
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Its wings go on while a hurt holds its body still: on it they beat on, and loose they flutter down, as they begin
    /// to on the very hurt that took them off.
    /// </remarks>
    protected override void WhileHurt() => StepWings();

    /// <inheritdoc/>
    /// <remarks>
    /// Loose, its wings are no longer part of it and flutter on down while its body is frozen; on it they are frozen
    /// with it.
    /// </remarks>
    protected override void WhileFrozen()
    {
        // Loose wings go on through the freeze. Wings still on it stand frozen with it, and take a step on the turn
        // the freeze ends, as the thawed body's pictures move on that turn on the cartridge.
        if (_wings.Current is Circling or Sinking || !IsFrozen)
            StepWings();
    }

    /// <summary>Whether it is doing one of the things it does on the wing.</summary>
    protected virtual bool Flies => _doing.Current is Patrolling or Swooping or Striking or Recovering;

    /// <summary>Flies one update of its patrol, and begins a swoop when Samus is near enough below.</summary>
    protected virtual void Patrol()
    {
        if (MoveDownBy(_downSpeed).Blocked)
            _downSpeed = -_downSpeed;
        else if (Position.Y.Whole < _upperY)
            _downSpeed = Pixels.FromWhole(Values.PatrolSpeed);
        else if (Position.Y.Whole >= _lowerY)
            _downSpeed = Pixels.FromWhole(-Values.PatrolSpeed);
        if (MoveAcrossBy(_heading.Toward(Pixels.FromWhole(_acrossSpeed))).Blocked)
        {
            _heading = _heading.Opposite();
            FaceAlong();
        }

        // Its patrol is put where sloped ground has it under its middle, wall or no wall.
        Align();

        int across = Target.X.Whole - Position.X.Whole;
        int depth = Target.Y.Whole - Position.Y.Whole;
        if (Math.Abs(across) >= Values.SwoopDistance || depth < Values.SwoopLeastDepth)
            return;
        // The swoop is half an oval: from where it is, down through where Samus stands, and up the far side.
        _swoopTurn = 0;
        _swoopAcross = Math.Abs(across);
        _swoopDown = depth;
        _swoopTargetX = Target.X.Whole;
        _swoopOriginY = Position.Y.Whole;
        _doing.ChangeTo(new Swooping());
        _heading = across < 0 ? Facing.Left : Facing.Right;
        _acrossSpeed = Values.PatrolSpeed;
        _swoopAngle = _heading == Facing.Left ? Turns.PerTurn - 1 : HalfTurn;
        FaceAlong();
    }

    /// <summary>Flies one update of its swoop: the turn quickens, and it moves to the next place on the oval.</summary>
    protected virtual void Swoop()
    {
        // The turn is kept in 256ths of a step; only its whole steps are taken, rounded down, and only they are capped.
        _swoopTurn += _heading == Facing.Left ? -Values.SwoopQuickening : Values.SwoopQuickening;
        int whole = FloorSteps(_swoopTurn);
        int cap = _heading == Facing.Left ? -Values.SwoopFastestTurn : Values.SwoopFastestTurn;
        if (_heading == Facing.Left ? whole < cap : whole > cap)
        {
            _swoopTurn = cap * 256 + (_swoopTurn - whole * 256);
            whole = cap;
        }

        _swoopAngle = Turns.Wrap(_swoopAngle + whole);
        if (_swoopAngle < HalfTurn)
        {
            _doing.ChangeTo(new Patrolling());
            return;
        }

        int x = _swoopTargetX + CircleAcross(_swoopAngle, _swoopAcross);
        if (MoveAcrossBy(Pixels.FromWhole(x - Position.X.Whole)).Blocked)
        {
            _heading = _heading.Opposite();
            _acrossSpeed = Values.PatrolSpeed;
            Recover();
            return;
        }

        Align();
        int y = _swoopOriginY + CircleDown(_swoopAngle, _swoopDown);
        if (MoveDownBy(Pixels.FromWhole(y - Position.Y.Whole)).Blocked)
            Recover();
    }

    /// <summary>Breaks off a swoop that met something: it climbs back toward its patrol.</summary>
    protected virtual void Recover()
    {
        _doing.ChangeTo(new Recovering());
        _downSpeed = Pixels.FromWhole(-Values.RecoverClimbSpeed);
    }

    /// <summary>Moves one update of a hop.</summary>
    protected virtual void Hop()
    {
        if (MoveDownBy(_downSpeed).Blocked)
        {
            if (_downSpeed.IsNegative)
            {
                // Its head met something: it starts back down.
                _downSpeed = _downSpeed.WithWhole(Values.HeadBumpFallSpeed);
                return;
            }

            _downSpeed = Pixels.FromWhole(-Values.LandedUpSpeed);
            _doing.ChangeTo(new Posed());
            _wait = Countdown.Of(Values.LandingWait);
            Play(_heading == Facing.Left ? "land_left" : "land_right", restart: true);
            return;
        }

        if (MoveAcrossBy(_heading.Toward(Pixels.FromWhole(_acrossSpeed))).Blocked)
        {
            _heading = _heading.Opposite();
            return;
        }

        Align();
        _downSpeed += Pixels.FromNumber(Values.Gravity);
    }

    /// <summary>Puts it where sloped ground has it under its middle: a move across of no distance, which meets nothing.</summary>
    protected virtual void Align() => MoveAcrossBy(Pixels.Zero, Moves);

    /// <summary>Shows it and its wings flying the way it is heading.</summary>
    protected virtual void FaceAlong()
    {
        Play(_heading == Facing.Right ? "flying_right" : "flying_left", restart: true);
        if (_wings.Current is Attached)
            _wingsPlayer = new TimelinePlayer(Timelines.Get(_heading == Facing.Right ? "wings_right" : "wings_left"));
    }

    /// <summary>Lets its wings go: they begin to flutter down from where it is.</summary>
    protected virtual void LoseWings()
    {
        _wingAt = (Position.X.Whole, Position.Y.Whole);
        _wingsPlayer = new TimelinePlayer(Timelines.Get("detached_wings"));
        BeginWingCircle();
    }

    /// <summary>Starts its loose wings on an arc that swings them out and down.</summary>
    protected virtual void BeginWingCircle()
    {
        _wings.ChangeTo(new Circling());
        _wingPlace = Curve.PlaceForClimb(Pixels.FromWhole(Values.WingArcClimb), Values.WingArcStep);
        _wingAngle = Values.WingOutwardArcStart;
        _wingAngleParts = 0;
        _wingCentre = _wingAt;
    }

    /// <summary>Moves its wings on by one update: with it while they are on, and fluttering down once they are loose.</summary>
    protected virtual void StepWings()
    {
        if (_wings.Current is Gone || WingsVisual is not { } visual || _wingsPlayer is null)
            return;
        _wingsPlayer.Step();
        visual.Show(_wingsPlayer.Shown);
        _wings.Step();
    }

    /// <summary>How far the loose wings' arc turns this update, in 256ths of a step: the speed along the curve at the place they are on it.</summary>
    protected virtual int WingTurn
    {
        get
        {
            Pixels speed = Curve.SpeedAt(_wingPlace);
            return (int)((long)speed.Whole * 256 + (speed.Fraction >> 8));
        }
    }

    /// <summary>Puts the loose wings' picture where they are.</summary>
    protected virtual void PlaceLooseWings()
    {
        if (WingsVisual is { } visual)
            visual.Position = new Vector2(_wingAt.X - Position.X.Whole, _wingAt.Y - Position.Y.Whole);
    }

    /// <summary>They are on it, and beat.</summary>
    private sealed class Attached : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter hunter)
        {
            if (hunter.WingsVisual is { } visual)
                visual.Position = Vector2.Zero;
            return hunter._wings.Current;
        }
    }

    /// <summary>Loose, they swing along the outward arc of their flutter.</summary>
    private sealed class Circling : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter hunter)
        {
            int turn = hunter.WingTurn;
            int start = hunter.Values.WingOutwardArcStart;
            hunter._wingAngleParts -= turn;
            hunter._wingAngle = Turns.Wrap(start + hunter.FloorSteps(hunter._wingAngleParts));
            hunter._wingAt = (
                hunter._wingCentre.X + hunter.CircleAcross(hunter._wingAngle, hunter.Values.WingArcRadius) - hunter.CircleAcross(start, hunter.Values.WingArcRadius),
                hunter._wingCentre.Y + hunter.CircleDown(hunter._wingAngle, hunter.Values.WingArcRadius) - hunter.CircleDown(start, hunter.Values.WingArcRadius));
            if (hunter.IsInMiddleHalfTurn(hunter._wingAngle))
            {
                hunter._wings.ChangeTo(new Sinking());
                hunter._wingPlace = hunter.Curve.PlaceForClimb(Pixels.FromWhole(hunter.Values.WingArcClimb), hunter.Values.WingArcStep);
                hunter._wingAngleParts = 0;
                hunter._wingCentre = hunter._wingAt;
            }
            else
            {
                hunter.SlowWings();
            }

            hunter.PlaceLooseWings();
            return hunter._wings.Current;
        }
    }

    /// <summary>Loose, they swing back along the other arc, on which the ground can stop them.</summary>
    private sealed class Sinking : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter hunter)
        {
            int turn = hunter.WingTurn;
            int start = hunter.Values.WingBackArcStart;
            hunter._wingAngleParts += turn;
            hunter._wingAngle = Turns.Wrap(start + hunter.FloorSteps(hunter._wingAngleParts));
            int y = hunter._wingCentre.Y + hunter.CircleDown(hunter._wingAngle, hunter.Values.WingArcRadius) - hunter.CircleDown(start, hunter.Values.WingArcRadius);
            var body = new PixelRect(hunter._wingAt.X - hunter.Values.WingHalfWidth, y - hunter.Values.WingHalfHeight, hunter.Values.WingHalfWidth * 2, hunter.Values.WingHalfHeight * 2);
            if (y > hunter._wingAt.Y && hunter.Room.Terrain.IsSolidIn(body, SlopeTreatment.Wall))
            {
                // They have reached the ground, and are gone.
                hunter.WingsVisual?.SetShown(false);
                return new Gone();
            }

            hunter._wingAt = (hunter._wingCentre.X + hunter.CircleAcross(hunter._wingAngle, hunter.Values.WingArcRadius) - hunter.CircleAcross(start, hunter.Values.WingArcRadius), y);
            if (!hunter.IsInMiddleHalfTurn(hunter._wingAngle))
                hunter.BeginWingCircle();
            else
                hunter.SlowWings();
            hunter.PlaceLooseWings();
            return hunter._wings.Current;
        }
    }

    /// <summary>They have reached the ground, or it was placed without any.</summary>
    private sealed class Gone : State<KiHunter>
    {
        /// <inheritdoc/>
        public override State<KiHunter> Step(KiHunter hunter) => this;
    }

    /// <summary>Slows its loose wings along the curve, never quite to a stop.</summary>
    protected virtual void SlowWings()
    {
        int next = _wingPlace - Values.WingArcStep;
        _wingPlace = next < 0 ? SpeedCurve.PartsPerMark : next;
    }

    /// <summary>Whether an angle lies in the half turn from a quarter turn to three quarters.</summary>
    /// <param name="angle">Where on their arc its loose wings are, in 256ths of a turn.</param>
    /// <returns>True for an angle in it.</returns>
    protected virtual bool IsInMiddleHalfTurn(int angle) => Turns.Wrap(angle + Turns.PerTurn / 4) >= HalfTurn;

    /// <summary>The whole angle steps in a turn counted in 256ths of a step, rounded down.</summary>
    /// <param name="parts">How far it turns, in 256ths of a step; a backward turn, less than nothing, rounds to the further step.</param>
    /// <returns>The whole steps.</returns>
    protected virtual int FloorSteps(int parts) => (int)Math.Floor(parts / 256.0);

    /// <summary>How far across a point at <paramref name="angle"/> on a circle of <paramref name="radius"/> lies, in whole pixels, by the cartridge's short product.</summary>
    /// <param name="angle">The angle, in 256ths of a turn, none pointing right.</param>
    /// <param name="radius">How far from the middle the point is, in pixels.</param>
    /// <returns>How far across, less than nothing for left.</returns>
    protected virtual int CircleAcross(int angle, int radius) => CartridgeAngles.CircleCosine(angle, radius).Whole;

    /// <summary>How far down a point at <paramref name="angle"/> on a circle of <paramref name="radius"/> lies, in whole pixels, by the cartridge's short product; angles turn upward.</summary>
    /// <param name="angle">The angle, in 256ths of a turn, none pointing right and a quarter turn up.</param>
    /// <param name="radius">How far from the middle the point is, in pixels.</param>
    /// <returns>How far down, less than nothing for up.</returns>
    protected virtual int CircleDown(int angle, int radius) => CartridgeAngles.CircleSine(angle + HalfTurn, radius).Whole;

    /// <summary>The visual of its wings.</summary>
    protected virtual ActorVisual? WingsVisual => GetNodeOrNull<ActorVisual>("Wings");

    /// <summary>The speed curve its loose wings turn by.</summary>
    protected virtual SpeedCurve Curve => _curve ?? throw new InvalidOperationException($"The Ki-Hunter \"{Name}\" is not in a room.");
}
