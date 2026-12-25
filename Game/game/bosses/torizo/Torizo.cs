using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Torizo: a Chozo statue that comes to life. Bomb Torizo sits holding the Bombs until its hand crumbles; Golden
/// Torizo drops from above when Samus walks under it. Both walk at her, turning when she gets behind them, and from
/// their timelines spew orbs, throw sonic booms and jump back when she comes close. Bomb Torizo swipes at her when
/// she is behind it, and loses its gut and then its face as its health runs down. Golden Torizo dodges missiles,
/// catches super missiles and throws them back, sits on her when she rolls behind it, leaps at her when she keeps
/// jumping, fires beams from its eyes, staggers when stunned, and near death lets eggs out of its chest.
/// </summary>
/// <remarks>
/// <para>Its timelines run it. Their cues, with parts after colons, are: "stage:" and a stage's name; "motion:" and
/// "still", "walking", "standing" or "leaping"; "stepped:" with the way it faces and the foot that leads; "walk:"
/// with the pixels it moves ahead, less than nothing for left; "shift:" with pixels across and down; "play:" and a
/// timeline; "turn:" with the timeline for when it faces right and the one for left; "land_in:" and the timeline it
/// lands with; "landed:" with the timelines for a faceless one and for a golden one, either of which may be empty;
/// "attack:" with the timelines for spewing and for sonic booms; "way_out:" and "jump_back", "sit" or "leap";
/// "interrupt:" with "swipe", "stagger", "eye_beam" or "eggs" and a timeline, which the engine's enemy acts on, asking
/// it whether the first holds; "look:" and a look; "fade:" and the
/// name of a colouring; "swipe:" with the hand's place when it faces left; "explosions:" and "gut" or "face"; "box:" with
/// the left, top, width and height of the part of it that can be shot, from its place (her touch meets the same
/// part a pixel down and right of that, as the cartridge meets the two), and 1 if that
/// part is one of its sitting and standing-up poses or 0 if not, or "box:off" for none at all; and by themselves
/// "advance_fade", "show", "hide", "lock", "unlock", "resume_walk",
/// "resume_interrupted", "blow_up_gut", "face_blown_up", "death_explosion", "finish_death", "landing_dust", "drool",
/// "turning_around", "rising", "dropping", "start_fight", "orbs", "sonic_boom", "egg", "chest_held_open",
/// "super_missile", "clear_caught", "eye_beam", "eye_beam_flames:on", "eye_beam_flames:off" and "unstun".</para>
/// <para>The names of its pictures may hold "{look}", which stands for the look its body has; a step with no
/// picture leaves it as it was shown. Its colours are changes of the colours of its pictures
/// (<see cref="ColourChange"/>): its data lists its "colourings" by name, for a golden one "health_colourings", each
/// with the least "health" it is for and its "colours", highest first; "glowing_bellies", the colours its belly's glow
/// changes as each colouring a fade runs toward shows them, by that colouring's name; and "belly_glow", the "steps" of
/// its belly's glow, each with its "updates" and "colours", and the step it "loops_to". "scattered_drops" is the table of what it scatters when it is gone, and "drop_scatter"
/// where: a corner of the room ("x", "y") and, across and down, how many binary digits of a number drawn are added
/// and from which digit up. "fight_body", where given, is the body it has from the start of the fight. Its shots are
/// "orb", "sonic_boom", "initial_drool", "drool_0" to "drool_2", "swipe", "low_health_explosion", "death_explosion",
/// "landing_dust_left" and "landing_dust_right", and for a golden one "egg", "super_missile" and "eye_beam".</para>
/// </remarks>
[ModOverridable]
public partial class Torizo : Boss
{
    /// <inheritdoc/>
    public override TorizoValues Values => (TorizoValues)base.Values;

    /// <inheritdoc/>
    protected override TorizoValues NewValues() => new();

    /// <summary>Whether it is the golden one.</summary>
    [Export]
    public virtual bool Golden { get; set; }

    /// <summary>The music as it wakes, by name.</summary>
    [Export]
    public virtual string AwakeningMusic { get; set; } = "";

    /// <summary>
    /// The last value of the fades' shared count at which a step of his body's fade counts as one: the step after
    /// completes a fade by that count, whatever his own steps show. His fade's colours move in as many parts, one
    /// for each of its own steps after its first.
    /// </summary>
    private const int SharedFadeLastStep = 13;

    /// <summary>The name its own colours are shown under.</summary>
    private const string OwnColours = nameof(Torizo);

    /// <summary>The colouring of its hurt flash, which hides its belly's glow while it shows.</summary>
    private const string WhiteColouring = "white";

    /// <summary>The colouring Bomb Torizo shows between the white of its hurt flash.</summary>
    private const string NormalColouring = "normal";

    /// <summary>The golden one wakes when Samus is right of here and below it, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I WakeCorner { get; set; } = new(368, 320);

    /// <summary>How far down the room the golden one comes to rest, in pixels.</summary>
    [Export]
    public virtual int FloorY { get; set; } = 375;

    /// <summary>The farthest down it ever feels for the ground as it walks, in pixels.</summary>
    private const int FarthestGroundReach = 15;

    /// <summary>What it does of itself each update beside its timeline, as the timeline's "stage:" cues say.</summary>
    protected internal enum Stage
    {
        /// <summary>Nothing: its timeline alone moves it.</summary>
        Idle,

        /// <summary>It falls, or presses down where it rests.</summary>
        Falling,

        /// <summary>Bomb Torizo sits, solid, until the hand that holds its item has crumbled away.</summary>
        WaitForHand,

        /// <summary>Bomb Torizo fights, losing its gut and then its face as its health runs down.</summary>
        Active,

        /// <summary>Golden Torizo waits above for Samus to walk under it.</summary>
        GoldenWait,

        /// <summary>Golden Torizo fights.</summary>
        GoldenActive,
    }

    /// <summary>How its body moves while it fights, as its timeline's "motion:" cues say.</summary>
    protected internal enum Motion
    {
        /// <summary>It does not move of itself.</summary>
        Still,

        /// <summary>It walks, feeling for the ground under its stride and turning about when Samus has got behind it.</summary>
        Walking,

        /// <summary>It stands, and falls where nothing holds it up.</summary>
        Standing,

        /// <summary>It leaps, forward or back, until it lands.</summary>
        Leaping,
    }

    /// <summary>How much of Bomb Torizo has blown up; a dying Torizo of either kind counts as having lost both.</summary>
    protected internal enum Breakage
    {
        /// <summary>Nothing of it has: it still has the health that keeps its gut in.</summary>
        Whole,

        /// <summary>Its gut has, its health having fallen below what its values set for it; its face is whole.</summary>
        GutBlownUp,

        /// <summary>Its gut and its face: it walks and turns about by its faceless timelines.</summary>
        GutAndFaceBlownUp,
    }

    /// <summary>Where its belly's glow stands.</summary>
    protected internal enum BellyGlow
    {
        /// <summary>Its fight has not lit it.</summary>
        Unlit,

        /// <summary>Its fight lit it this update: its first step shows from the next.</summary>
        Lit,

        /// <summary>It steps on, round and round.</summary>
        Glowing,

        /// <summary>It ended as the Torizo's health ran out: the step it was on stays shown.</summary>
        Out,
    }

    private static readonly Pixels RestingFall = Pixels.FromWhole(1);

    /// <summary>The speed down it gains each update as it falls.</summary>
    private static readonly Pixels StatueGravity = Pixels.FromNumber(0.15625);

    /// <summary>The speed down it gains each update of a leap.</summary>
    private static readonly Pixels LeapGravity = Pixels.FromNumber(0.15625);

    /// <summary>Its colourings by name, each a change of the colours of its pictures.</summary>
    private readonly Dictionary<string, ColourChange> _colourings = new(StringComparer.Ordinal);

    /// <summary>For a golden one, the colouring it has from each least health, the highest first; empty for Bomb Torizo.</summary>
    private readonly List<(int Health, ColourChange Colours)> _healthColourings = [];

    /// <summary>The colours its belly's glow changes as each colouring a fade runs toward shows them, by the colouring's name.</summary>
    private readonly Dictionary<string, ColourChange> _glowingBellies = new(StringComparer.Ordinal);

    /// <summary>The steps of its belly's glow, each with how many updates it shows for.</summary>
    private readonly List<(int Updates, ColourChange Colours)> _bellyGlowSteps = [];

    /// <summary>The number of the step its belly's glow goes on from after its last.</summary>
    private int _bellyGlowLoopsTo;

    /// <summary>The eggs it has laid, those gone left in until it next looks whether any are left.</summary>
    private readonly List<Projectile> _eggs = [];

    /// <summary>What it does of itself each update.</summary>
    private Stage _stage = Stage.Falling;

    /// <summary>How its body moves while it fights.</summary>
    private Motion _motion;

    /// <summary>How much of it has blown up.</summary>
    private Breakage _breakage;

    /// <summary>The foot that leads in the step it is in, its right or its left.</summary>
    private Facing _leadingFoot = Facing.Left;

    /// <summary>Whether it is turning about, facing out of the screen, until its next step.</summary>
    private bool _turning;

    /// <summary>Whether its timeline is in a part that shots do not break into.</summary>
    private bool _locked;

    /// <summary>Whether it is in one of its poses of sitting or standing up, in which it takes shots another way.</summary>
    private bool _sitting;

    /// <summary>Whether it has caught a super missile that its timeline is not yet done with: another shot stuns it meanwhile.</summary>
    private bool _caught;

    /// <summary>Whether a shot has stunned it, so that it staggers when its walk next allows.</summary>
    private bool _stunned;

    /// <summary>Whether its health is gone and it blows apart.</summary>
    private bool _dying;

    /// <summary>Whether its speed down is only its pressing on the ground at rest, so that meeting the ground is no landing.</summary>
    private bool _restingFall;

    /// <summary>How many steps it has taken since it last leapt, sat or opened its chest: with enough of them a golden one jumps back wherever Samus is.</summary>
    private int _decisions;

    /// <summary>
    /// How far down it feels for the ground as it walks, in pixels: one more than its stride, and as far as it ever
    /// feels from a leap until its next step, the speed of the leap being what the old game measures it by.
    /// </summary>
    private int _groundReach = 1;

    /// <summary>How many updates on end Samus has been space jumping, counted for a golden one alone.</summary>
    private int _spaceJumping;

    /// <summary>The updates left before it turns about after a Samus who has got behind it; null while it is not to.</summary>
    private Countdown? _turnTowardSamus;

    /// <summary>The speed down it gains each update of the leap it is in.</summary>
    private Pixels _jumpGravity;

    /// <summary>The name of the timeline its leap lands with, as its timeline last said.</summary>
    private string _landing = "";

    /// <summary>The look its body has, put into its pictures' names.</summary>
    private string _look = "";

    /// <summary>Where its timeline was as its gut blew up, for it to go on from.</summary>
    private TimelineMark _interrupted;

    /// <summary>The colouring last shown whole: the one it starts in, one its hurt shows, or one a fade reached.</summary>
    private ColourChange _settled = ColourChange.None;

    /// <summary>
    /// The colouring its fade runs toward, by name: the one it starts in until a timeline names another, so a fade
    /// before then runs toward the colours shown.
    /// </summary>
    private string _fadeGoal = "";

    /// <summary>How many parts of the way its fade has moved from <see cref="_settled"/>; null while none runs.</summary>
    private int? _fadeMoved;

    /// <summary>Where its belly's glow stands.</summary>
    private BellyGlow _bellyGlow;

    /// <summary>The step of its belly's glow that shows, once it has shown one.</summary>
    private int _glowStep;

    /// <summary>The updates the step of its belly's glow has left to show.</summary>
    private int _glowStepLeft;

    /// <summary>
    /// The parts its fade had moved when it first stepped over the step of the glow showing, or null for none: the glow
    /// going on to its next step starts the fade's part over it afresh.
    /// </summary>
    private int? _glowFadeFrom;

    /// <summary>Whether its colours have changed since they were last shown.</summary>
    private bool _coloursToShow;

    /// <summary>The last picture its timeline gave, which it goes on showing through steps with none; it may hold "{look}".</summary>
    private string _shown = "";

    /// <summary>What it scatters when it is gone.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;
    /// <summary>Where about it its drops are scattered.</summary>
    private Scatter _dropScatter;

    /// <summary>The body it moves by from the start of its fight, from its place; null for one that keeps the body its scene gives it.</summary>
    private PixelRect? _fightBody;

    /// <summary>Whether the flames its eye beams leave on the floor are let burn at the moment.</summary>
    public virtual bool EyeBeamFlames { get; private set; }

    /// <summary>Whether it faces right.</summary>
    public virtual bool FacesRight => Facing == Facing.Right;

    /// <summary>Gives its body a look.</summary>
    /// <param name="look">The look's name, which stands in its pictures' names from its next picture on.</param>
    [ModName("take_look")]
    public virtual void ShowLook(string look) => _look = look;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _colourings.Clear();
        foreach ((string name, ColourChangeData colours) in Values.Colourings)
            _colourings[name] = ColourChange.From(colours);
        _healthColourings.Clear();
        _healthColourings.AddRange((Values.HealthColourings ?? []).Select(band => (band.Health, ColourChange.From(band.Colours))));
        _glowingBellies.Clear();
        foreach ((string name, ColourChangeData colours) in Values.GlowingBellies)
            _glowingBellies[name] = ColourChange.From(colours);
        ColourStepsData glow = Values.BellyGlow;
        _bellyGlowSteps.Clear();
        _bellyGlowSteps.AddRange(glow.Steps.Select(step => (step.Updates, ColourChange.From(step.Colours))));
        _bellyGlowLoopsTo = glow.LoopsTo ?? throw new InvalidDataException("A Torizo's belly glow must give the step it loops to.");
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        ScatterData scatter = Values.DropScatter;
        _dropScatter = Scatter.From(scatter);
        _fightBody = Values.FightBody is { } body ? new PixelRect(body.Left, body.Top, body.Width, body.Height) : null;
    }

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => !_dying && base.IsHitBy(side);

    /// <inheritdoc/>
    /// <remarks>Its fight lights its belly as it stands upright from its seat ("start_fight").</remarks>
    public override bool HasRisenToFight => _bellyGlow != BellyGlow.Unlit;

    /// <summary>It shows no flash of every enemy's: its own white colouring is its flash (<see cref="WhileHurt"/>).</summary>
    protected override bool ShowsHurtFlash => false;

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step)
    {
        // A step with no picture is a wait: it leaves the Torizo as it was shown.
        if (step.Picture.Length > 0)
            _shown = step.Picture;
        return _shown.Replace("{look}", _look, StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        Facing = Facing.Left;
        _look = Values.StartLook;
        _shown = "";
        SetBox(null, sitting: false);
        _bellyGlow = BellyGlow.Unlit;
        _fadeGoal = Values.StartColouring;
        ShowColouring(Colouring(Values.StartColouring));
        _motion = Motion.Still;
        Velocity = PixelVelocity.Zero;
        FallAtRest();
        if (Solid is { } solid)
            solid.Enabled = false;
        Play(Values.StartTimeline, restart: true);
        // Its colours are seen from its first picture.
        ShowColours();
        if (Golden)
            GrantSecretCode();
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        bool bomb = hit.Carries(new HitKind(HitKinds.Bomb));
        bool shot = !bomb && IsProjectileHit(hit);
        // A shot it does not take only strikes it, as the cartridge marks it without an impact: a plasma beam flies on.
        if (shot && !Golden && (_sitting || IsFlashing || _locked))
            return HitResult.Touched;
        if (shot && Golden)
        {
            if (IsFlashing || (_sitting && _locked))
                return HitResult.Touched;
            if (!_sitting && !_locked)
            {
                if (_caught)
                {
                    _stunned = true;
                }
                else if (hit.Carries(new HitKind(HitKinds.Missile)))
                {
                    // A missile it sidesteps: the missile flies on.
                    _stage = Stage.Idle;
                    Play(FacesRight ? "golden_dodge_turning_right" : "golden_dodge_turning_left", restart: true);
                    return HitResult.Ignored;
                }
                else if (hit.Carries(new HitKind(HitKinds.SuperMissile)))
                {
                    if (FacesSamus())
                    {
                        // A super missile from in front it catches, to throw back.
                        _caught = true;
                        _stage = Stage.Idle;
                        string leg = (_leadingFoot != Facing) == FacesRight ? "left" : "right";
                        Play($"golden_facing_{Side}_catching_super_missile_{leg}_leg_forward", restart: true);
                        return HitResult.Absorbed;
                    }
                }
                else
                {
                    _stunned = true;
                }
            }
        }

        if (bomb)
        {
            if (IsFlashing || (!Golden && (_sitting || _locked)) || (Golden && _sitting && _locked))
                return HitResult.Ignored;
            if (Golden && !_sitting && !_locked)
                _stunned = true;
        }

        return base.TakeHit(hit, part);
    }

    /// <summary>Whether a hit is a shot's: a beam's, a missile's or a super missile's.</summary>
    /// <param name="hit">The hit, told by its kinds.</param>
    /// <returns>True for a shot's hit.</returns>
    protected virtual bool IsProjectileHit(Hit hit) => hit.CarriesAny(
    [
        new HitKind(HitKinds.Beam), new HitKind(HitKinds.Charged), new HitKind(HitKinds.Ice), new HitKind(HitKinds.Wave),
        new HitKind(HitKinds.Spazer), new HitKind(HitKinds.Plasma), new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile),
    ]);

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        BeginDeath();
        return false;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!_dying)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        StepBellyGlow();
        ShowColours();
        Player samus = Room.Player;
        // Only a spin that shows itself the space jump's counts: the screw attack's, with the space jump on too, does not.
        // The count rolls over from 65,535 to nothing, as the cartridge's does.
        if (Golden)
            _spaceJumping = samus.State is SpinJumpingState { ShownSound: Sounds.SpaceJump } ? (_spaceJumping + 1) & 0xFFFF : 0;

        switch (_stage)
        {
            case Stage.Idle:
                break;

            case Stage.Falling:
                MaybeDrool();
                ApplyGravity();
                break;

            case Stage.WaitForHand:
                if (Solid is { } solid)
                    solid.Enabled = true;
                if (Room.GetChildren().OfType<BombTorizoHand>().Any(hand => !Room.IsLeaving(hand)))
                    break;
                if (AwakeningMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(AwakeningMusic);
                if (Solid is { } body)
                    body.Enabled = false;
                Play(Values.AwakeningTimeline, restart: true);
                break;

            case Stage.Active:
                MaybeDrool();
                if (_breakage == Breakage.Whole && Health.Current < Values.GutHealth)
                {
                    _interrupted = MarkTimeline();
                    Play("bomb_torizo_gut_blowing_up", restart: true);
                    break;
                }

                if (_breakage != Breakage.GutAndFaceBlownUp && Health.Current < Values.FaceHealth)
                {
                    Play("bomb_torizo_face_blowing_up", restart: true);
                    break;
                }

                MoveBody();
                break;

            case Stage.GoldenWait:
                if (samus.Position.Y.Whole > WakeCorner.Y && samus.Position.X.Whole > WakeCorner.X)
                    Play(Values.AwakeningTimeline, restart: true);
                break;

            case Stage.GoldenActive:
                MaybeDrool();
                MoveBody();
                break;

            default:
                throw new InvalidOperationException($"A Torizo has no stage {_stage}.");
        }
    }

    /// <summary>Moves its body as what it is doing says.</summary>
    protected virtual void MoveBody()
    {
        switch (_motion)
        {
            case Motion.Still:
                break;

            case Motion.Walking:
                if (_turnTowardSamus is { } wait)
                {
                    wait = wait.Stepped();
                    _turnTowardSamus = wait;
                    if (wait.IsOver)
                    {
                        _turnTowardSamus = null;
                        Play(TurnAbout(), restart: true);
                        break;
                    }
                }

                // It feels for the ground under its stride; with none there it falls.
                if (!MoveDownBy(Pixels.FromWhole(_groundReach)).Blocked)
                {
                    Play($"facing_{Side}_falling", restart: true);
                    Velocity = PixelVelocity.Zero;
                    _groundReach = 1;
                    FallAtRest();
                }

                break;

            case Motion.Standing:
                ApplyGravity();
                break;

            case Motion.Leaping:
                MoveAcrossBy(Velocity.X);
                SettleOnSlope();
                if (MoveDownBy(Velocity.Y).Blocked)
                {
                    Play(_landing, restart: true);
                    FallAtRest();
                    Room.Shake(Values.LandingShakeStrength, 32, ShakeWay.Down, ShakeReach.Tiles);
                    break;
                }

                SetFall(Velocity.Y + _jumpGravity);
                break;

            default:
                throw new InvalidOperationException($"A Torizo has no motion {_motion}.");
        }
    }

    /// <summary>Lets it fall, faster and faster; landing from a real fall shakes the room.</summary>
    protected virtual void ApplyGravity()
    {
        if (MoveDownBy(Velocity.Y).Blocked)
        {
            if (!Velocity.Y.IsNegative && !_restingFall)
            {
                Room.Shake(Values.LandingShakeStrength, 32, ShakeWay.Down, ShakeReach.Tiles);
                FallAtRest();
            }

            return;
        }

        SetFall(Velocity.Y + StatueGravity);
    }

    /// <summary>Sets its speed down; any speed but the one it rests at means it is really falling.</summary>
    /// <param name="speed">Its speed down from now; up, where less than nothing.</param>
    protected virtual void SetFall(Pixels speed)
    {
        if (speed != Velocity.Y)
            _restingFall = false;
        Velocity = Velocity.WithY(speed);
    }

    /// <summary>Leaves it pressing down on the ground at rest.</summary>
    protected virtual void FallAtRest()
    {
        Velocity = Velocity.WithY(RestingFall);
        _restingFall = true;
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        Player samus = Room.Player;
        switch (parts[0])
        {
            case "stage":
                _stage = parts[1] switch
                {
                    "idle" => Stage.Idle,
                    "falling" => Stage.Falling,
                    "wait_for_hand" => Stage.WaitForHand,
                    "active" => Stage.Active,
                    "golden_wait" => Stage.GoldenWait,
                    "golden_active" => Stage.GoldenActive,
                    _ => throw new InvalidOperationException($"A Torizo has no stage \"{parts[1]}\"."),
                };
                break;

            case "motion":
                _motion = parts[1] switch
                {
                    "still" => Motion.Still,
                    "walking" => Motion.Walking,
                    "standing" => Motion.Standing,
                    "leaping" => Motion.Leaping,
                    _ => throw new InvalidOperationException($"A Torizo has no motion \"{parts[1]}\"."),
                };
                break;

            case "stepped":
                Facing = SideNamed(parts[1]);
                _leadingFoot = SideNamed(parts[2]);
                _turning = false;
                _decisions++;
                break;

            case "walk":
                int stride = parts.Whole(1);
                _groundReach = Math.Min(Math.Abs(stride) + 1, FarthestGroundReach);
                if (MoveAcrossBy(Pixels.FromWhole(stride)).Blocked)
                {
                    // A wall turns it about at once.
                    _turnTowardSamus = null;
                    Play(TurnAbout(), restart: true);
                    break;
                }

                SettleOnSlope();
                if (FacesAwayFromSamus())
                    _turnTowardSamus ??= Countdown.Of(Values.TurnDelay);
                break;

            case "shift":
                Position += PixelOffset.FromWhole(
                    parts.Whole(1),
                    parts.Whole(2));
                break;

            case "play":
                Play(parts[1], restart: true);
                break;

            case "turn":
                Play(FacesRight ? parts[1] : parts[2], restart: true);
                break;

            case "land_in":
                _landing = parts[1];
                break;

            case "landed":
                // A faceless one and a golden one each walk on their own way from a landing; the others carry on.
                if (_breakage == Breakage.GutAndFaceBlownUp)
                    Play(parts[1], restart: true);
                else if (Golden)
                    Play(parts[2], restart: true);
                break;

            case "attack":
                bool first = samus.Inventory.Amount(Amounts.Missiles) < Values.FirstAttackMissiles ||
                    ((Room.Session.Clock.Updates + (samus.Position.X.Whole + 1) / 2) & 8) != 0;
                Play(first ? parts[1] : parts[2], restart: true);
                break;

            case "way_out":
                Branch(parts[1], samus);
                break;

            case "look":
                _look = parts[1];
                break;

            case "fade":
                FadeToward(parts[1]);
                break;

            case "advance_fade":
                StepFade();
                break;

            case "show":
                Visual?.SetShown(true);
                break;

            case "hide":
                Visual?.SetShown(false);
                break;

            case "lock":
                _locked = true;
                break;

            case "unlock":
                _locked = false;
                break;

            case "box":
                if (parts[1] == "off")
                {
                    SetBox(null, sitting: false);
                    break;
                }

                SetBox(
                    new PixelRect(
                        parts.Whole(1), parts.Whole(2),
                        parts.Whole(3), parts.Whole(4)),
                    sitting: parts[5] == "1");
                break;

            case "resume_walk":
                ResumeInterrupted();
                break;

            case "resume_interrupted":
                ResumeTimeline(_interrupted);
                break;

            case "swipe":
                int across = parts.Whole(1), down = parts.Whole(2);
                Fire("swipe", Position + PixelOffset.FromWhole(FacesRight ? -across : across, down), PixelVelocity.Zero);
                break;

            case "explosions":
                PixelOffset site = parts[1] switch
                {
                    "gut" => PixelOffset.FromWhole(FacesRight ? 12 : -12, -8),
                    "face" => PixelOffset.FromWhole(FacesRight ? 16 : -16, -20),
                    _ => throw new InvalidOperationException($"A Torizo has nothing called \"{parts[1]}\" to blow up."),
                };
                for (int explosion = 0; explosion < 6; explosion++)
                    Fire("low_health_explosion", Position + site, PixelVelocity.Zero);
                FlashFor(40);
                break;

            case "blow_up_gut":
                if (_breakage == Breakage.Whole)
                    _breakage = Breakage.GutBlownUp;
                for (int piece = 0; piece < 6; piece++)
                    SpewDrool();
                break;

            case "face_blown_up":
                _breakage = Breakage.GutAndFaceBlownUp;
                break;

            case "death_explosion":
                Fire("death_explosion", Position, PixelVelocity.Zero);
                FlashFor(1);
                break;

            case "finish_death":
                FinishDeath();
                break;

            case "landing_dust":
                Fire("landing_dust_right", Position + PixelOffset.FromWhole(24, 48), PixelVelocity.Zero);
                Fire("landing_dust_left", Position + PixelOffset.FromWhole(-24, 48), PixelVelocity.Zero);
                break;

            case "drool":
                if (Health.Current < Values.GutHealth)
                    Drool();
                break;

            case "turning_around":
                _turning = true;
                break;

            case "rising":
                // Once it is past the top of its leap it shows itself falling.
                if (!Velocity.Y.IsNegative)
                    Play(_landing, restart: true);
                break;

            case "dropping":
                if (Position.Y.Whole == FloorY)
                    Play("golden_torizo_settling", restart: true);
                break;

            case "start_fight":
                // The fight lights its belly's glow, whose first step shows on the next update.
                if (_bellyGlow == BellyGlow.Unlit)
                    _bellyGlow = BellyGlow.Lit;
                if (_fightBody is { } fightBody && Body is { } body)
                    body.Rect = fightBody;
                AskFightMusic();
                break;

            case "orbs":
                for (int orb = 0; orb < Values.OrbsPerBurst; orb++)
                    SpewOrb("orb", PixelOffset.FromWhole(27, -40), Pixels.FromNumber(Values.OrbSpeedAcross), Pixels.FromNumber(Values.OrbSpeedUp));
                break;

            case "sonic_boom":
                // With no place free in the room there is no boom, and no number is drawn for its height.
                if (!Room.HasFreePlace)
                    break;
                PixelOffset from = Random.Draw().Part(0, 1) == 1 ? PixelOffset.FromWhole(32, -12) : PixelOffset.FromWhole(32, 20);
                Fire("sonic_boom", Position + Ahead(from), new PixelVelocity(Facing.Toward(Shot("sonic_boom").Speed), Pixels.Zero));
                break;

            case "egg":
                // An egg with no place free in the room is not laid, and is not waited for.
                if (SpewOrb("egg", PixelOffset.FromWhole(16, -1), Pixels.FromNumber(0.5), Pixels.FromNumber(1.5)) is not { } spewed)
                    break;
                var egg = (TorizoEgg)spewed;
                egg.Laid(Facing);
                _eggs.Add(egg);
                break;

            case "chest_held_open":
                _eggs.RemoveAll(laid => !IsInstanceValid(laid) || laid.HasEnded);
                if (_eggs.Count == 0)
                    Play("golden_chest_closing", restart: true);
                break;

            case "super_missile":
                // A missile with no place free in the room is not made, and is not held.
                var missile = (TorizoSuperMissile)Fire("super_missile", Position + Ahead(PixelOffset.FromWhole(30, -52)), PixelVelocity.Zero);
                if (missile.GetParent() == Room)
                    missile.HeldBy(this);
                break;

            case "clear_caught":
                _caught = false;
                break;

            case "eye_beam":
                // Two draws go by unused before the one that spreads the beam. With no place free in the room there is
                // no beam, and none of the three is drawn.
                if (!Room.HasFreePlace)
                    break;
                Random.Draw();
                Random.Draw();
                int heading = (FacesRight ? 96 : 160) + Random.Draw().Part(1, 4) - 8;
                var beam = (TorizoEyeBeam)Fire("eye_beam", Position + Ahead(PixelOffset.FromWhole(20, -30)), AlongHeading(Shot("eye_beam").Speed, heading));
                beam.FiredBy(this);
                break;

            case "eye_beam_flames":
                EyeBeamFlames = parts[1] == "on";
                break;

            case "unstun":
                _stunned = false;
                break;

            default:
                throw new InvalidOperationException($"A Torizo's timeline \"{Playing}\" gives it the cue \"{cue}\", which it does not know.");
        }
    }

    /// <summary>Takes one of the ways out of its walk that a timeline offers, if Samus is where that way calls for.</summary>
    /// <param name="which">The way out: "jump_back", "sit" or "leap".</param>
    /// <param name="samus">The player, asked where they are and what they are doing.</param>
    protected virtual void Branch(string which, Player samus)
    {
        int distance = Math.Abs(samus.Position.X.Whole - Position.X.Whole);
        string foot = _leadingFoot.Word();
        switch (which)
        {
            case "jump_back" when !Golden:
                if (distance >= Values.CloseInFront || !FacesSamus())
                    return;
                break;

            case "jump_back":
                if (_decisions < Values.RepeatedJumpSteps && (distance >= Values.CloseInFront || !FacesSamus()))
                    return;
                _decisions = 0;
                break;

            case "sit":
                // It sits on a Samus rolled up on the ground close behind it.
                bool rolledOnGround = samus.State is CrawlingState && samus.IsOnGround;
                if (FacesSamus() || distance < 4 || distance >= 40 || !rolledOnGround)
                    return;
                _decisions = 0;
                Play($"golden_facing_{Side}_sitting_down_attack", restart: true);
                return;

            case "leap":
                if (distance < 112 || !FacesSamus())
                    return;
                // It leaps at a Samus who has been space jumping a long while; otherwise only, as often as not, at one
                // who is steering.
                if (_spaceJumping <= Values.SpaceJumpUpdates)
                {
                    if (!samus.Input.IsHeld(GameAction.Left) && !samus.Input.IsHeld(GameAction.Right))
                        return;
                    RandomDraw chance = Random.Draw();
                    if (chance.Part(0, 1) == 0 && chance.Part(8, 1) == 0)
                        return;
                }

                _decisions = 0;
                Velocity = new PixelVelocity(Facing.Toward(Pixels.FromWhole(2)), Velocity.Y);
                _groundReach = FarthestGroundReach;
                SetFall(Pixels.FromNumber(-5.75));
                _jumpGravity = LeapGravity;
                Play($"facing_{Side}_jumping_forward", restart: true);
                return;

            default:
                throw new InvalidOperationException($"A Torizo has no way out of its walk called \"{which}\".");
        }

        // It jumps back, to land on the foot it leads with.
        Velocity = new PixelVelocity(Facing.Opposite().Toward(Pixels.FromWhole(3)), Velocity.Y);
        _groundReach = FarthestGroundReach;
        SetFall(Pixels.FromNumber(-4.5));
        _jumpGravity = LeapGravity;
        Play($"facing_{Side}_jumping_backward_to_{foot}_foot", restart: true);
    }

    /// <summary>
    /// Whether what its walk would break off for is called for now: its walk's timelines ask as they reach an
    /// "interrupt:" cue, and the engine's enemy breaks the walk off and picks it up again afterwards.
    /// </summary>
    protected override bool ConditionHolds(string condition)
    {
        Player samus = Room.Player;
        int distance = Math.Abs(samus.Position.X.Whole - Position.X.Whole);
        switch (condition)
        {
            case "swipe":
                return distance < Values.CloseBehind && !FacesAwayFromSamus();

            case "stagger":
                return Health.Current > Values.StaggerHealth && _stunned;

            case "eye_beam":
                if (!FacesSamus() || distance < 32 || distance >= 96)
                    return false;
                RandomDraw chance = Random.Draw();
                return chance.Part(4, 1) == 0 && chance.Part(8, 1) == 0;

            case "eggs":
                if (Health.Current > Values.EggsHealth)
                    return false;
                RandomDraw luck = Random.Draw();
                if (luck.Part(1, 1) != 0 || luck.Part(8, 1) != 0)
                    return false;
                _decisions = 0;
                return true;

            default:
                throw new InvalidOperationException($"A Torizo has nothing called \"{condition}\" to break off its walk for.");
        }
    }

    /// <summary>
    /// Gives it the part of it that can be touched and shot, which changes with its pose; none for a pose that has
    /// none. Its sitting and standing-up poses take shots another way from the rest.
    /// </summary>
    /// <param name="box">The part a shot meets, from its place in pixels, her touch meeting the same a pixel down and right; null for none.</param>
    /// <param name="sitting">Whether the pose is one of its sitting or standing-up ones.</param>
    protected virtual void SetBox(PixelRect? box, bool sitting)
    {
        _sitting = sitting;
        foreach (Collider part in EntityNode.CollidersOf(this).Where(collider => collider.Role is ColliderRole.Hitbox or ColliderRole.Hurtbox))
        {
            part.Enabled = box is not null;
            if (box is { } rect)
                part.Rect = part.Role == ColliderRole.Hitbox ? rect.MovedBy(1, 1) : rect;
        }
    }

    /// <summary>Starts its death: it blows apart where it stands.</summary>
    protected virtual void BeginDeath()
    {
        if (_dying)
            return;
        _dying = true;
        _stage = Stage.Idle;
        _breakage = Breakage.GutAndFaceBlownUp;
        Play("dying", restart: true);
    }

    /// <summary>Ends its death: it scatters what it drops and is gone.</summary>
    protected virtual void FinishDeath()
    {
        DropScattered(_scatteredDrops, Values.DeathDrops, _dropScatter, PixelPosition.Origin);

        AskVictoryMusic();
        Die();
    }

    /// <summary>
    /// Hurt, it does nothing of its own but drool as it does at low health, by the same chance, and show its own
    /// flash: white on each update its flash has an odd number of updates left, and on the others Bomb Torizo its
    /// normal colouring and the golden one the colouring of its health.
    /// </summary>
    protected override void WhileHurt()
    {
        StepBellyGlow();
        MaybeDrool();
        ShowColouring(HurtFlashLeft % 2 == 1 ? Colouring(WhiteColouring) : Golden ? HealthColouring() : Colouring(NormalColouring));
    }

    /// <summary>
    /// Shows <paramref name="colouring"/> at once: a fade running goes on from it on its next step, and its belly's
    /// glow shows over it unless it is the white of its flash.
    /// </summary>
    /// <param name="colouring">The change of its pictures' colours.</param>
    protected virtual void ShowColouring(ColourChange colouring)
    {
        _settled = colouring;
        _fadeMoved = null;
        _glowFadeFrom = null;
        _coloursToShow = true;
        ShowColours();
    }

    /// <summary>Names the colouring its fade runs toward; unless one has moved already, the fade starts from the colours shown.</summary>
    /// <param name="colouring">The colouring's name in its data.</param>
    protected virtual void FadeToward(string colouring)
    {
        if (_fadeMoved is not > 0)
        {
            _fadeMoved = null;
            _glowFadeFrom = null;
        }

        _fadeGoal = colouring;
        _coloursToShow = true;
        ShowColours();
    }

    /// <summary>
    /// Takes a step of its fade by the count every gradual fade shares, which his waking leaves at one. The step the
    /// count completes a fade on leaves it in the colouring faded toward, or in a colouring its hurt showed since its
    /// last step; on any other, its first step shows the colours it starts from and each one after moves a part more.
    /// </summary>
    protected virtual void StepFade()
    {
        if (Room.Session.Service<SharedFadeCount>().TakeStep(SharedFadeLastStep))
        {
            if (_fadeMoved is not null)
                _settled = Colouring(_fadeGoal);
            _fadeMoved = null;
            _glowFadeFrom = null;
        }
        else
        {
            int movedBefore = _fadeMoved ?? 0;
            _fadeMoved = _fadeMoved is { } moved ? Math.Min(moved + 1, SharedFadeLastStep) : 0;
            if (_bellyGlow is BellyGlow.Glowing or BellyGlow.Out)
                _glowFadeFrom ??= movedBefore;
        }

        _coloursToShow = true;
        ShowColours();
    }

    /// <summary>
    /// Moves its belly's glow on, as the update begins and before anything of its own: once lit, its first step shows,
    /// and each step after when the one before has had its updates, round and round; on the first update it has no
    /// health it ends, and the step it was on stays shown.
    /// </summary>
    protected virtual void StepBellyGlow()
    {
        switch (_bellyGlow)
        {
            case BellyGlow.Lit:
                _bellyGlow = BellyGlow.Glowing;
                ShowGlowStep(0);
                break;

            // Its health as the update began is gone when it has none and no hit of this turn hurt it: its death is
            // its last hurt, and nothing hits it after.
            case BellyGlow.Glowing when Health.Current == 0 && !WasJustHurt:
                _bellyGlow = BellyGlow.Out;
                break;

            case BellyGlow.Glowing:
                if (--_glowStepLeft == 0)
                    ShowGlowStep(_glowStep + 1 < _bellyGlowSteps.Count ? _glowStep + 1 : _bellyGlowLoopsTo);
                break;

            case BellyGlow.Unlit or BellyGlow.Out:
                break;

            default:
                throw new InvalidOperationException($"A Torizo's belly glow has no stage {_bellyGlow}.");
        }
    }

    /// <summary>Shows step <paramref name="step"/> of its belly's glow for that step's updates; a fade running goes on over it afresh.</summary>
    /// <param name="step">The step's number in <see cref="_bellyGlowSteps"/>.</param>
    protected virtual void ShowGlowStep(int step)
    {
        _glowStep = step;
        _glowStepLeft = _bellyGlowSteps[step].Updates;
        _glowFadeFrom = null;
        _coloursToShow = true;
    }

    /// <summary>Shows its colours on its visual, once they have changed and it shows a picture to change them on.</summary>
    [ModName("show_own_colours")]
    protected virtual void ShowColours()
    {
        if (!_coloursToShow || Visual is not { } visual || visual.Picture.Length == 0)
            return;
        visual.Recolour(OwnColours, ColoursOn(visual));
        _coloursToShow = false;
    }

    /// <summary>
    /// The colours it shows on <paramref name="visual"/> now: its colouring, or its fade's part of the way from it to the
    /// colouring faded toward; and over that, but for the white of its flash, its belly's glow, which a moving fade
    /// takes toward the glowing colours of the colouring faded toward, from the step of the glow showing, by the parts
    /// the fade has moved since it first stepped over that step.
    /// </summary>
    /// <param name="visual">What draws it, by whose picture the changes are worked out.</param>
    /// <returns>The colours, each with what it is shown as.</returns>
    protected virtual IReadOnlyList<ColourSwap> ColoursOn(IRecoloured visual)
    {
        ColourChange? goal = _fadeMoved is > 0 ? Colouring(_fadeGoal) : null;
        IReadOnlyList<ColourSwap> shown = goal is null
            ? _settled.On(visual)
            : CartridgeColours.PartWay(_settled.On(visual), goal.On(visual), _fadeMoved!.Value, SharedFadeLastStep);
        if (_bellyGlow is not (BellyGlow.Glowing or BellyGlow.Out) || ReferenceEquals(_settled, Colouring(WhiteColouring)))
            return shown;
        IReadOnlyList<ColourSwap> glowing = CartridgeColours.LaidOver(shown, _bellyGlowSteps[_glowStep].Colours.On(visual));
        if (goal is null)
            return glowing;
        ColourChange glowingGoal = _glowingBellies.TryGetValue(_fadeGoal, out ColourChange? belly)
            ? belly
            : throw new InvalidOperationException($"The Torizo \"{Name}\" has no glowing belly for the colouring \"{_fadeGoal}\".");
        (int moved, int parts) = _glowFadeFrom is not { } overGlowFrom ? (0, SharedFadeLastStep)
            : SharedFadeLastStep == overGlowFrom ? (1, 1)
            : (_fadeMoved!.Value - overGlowFrom, SharedFadeLastStep - overGlowFrom);
        return CartridgeColours.PartWay(glowing, CartridgeColours.LaidOver(shown, glowingGoal.On(visual)), moved, parts);
    }

    /// <summary>The colouring of the golden one's health: the first, highest first, whose least health it has.</summary>
    /// <returns>The change of colours.</returns>
    protected virtual ColourChange HealthColouring()
    {
        foreach ((int health, ColourChange colours) in _healthColourings)
        {
            if (Health.Current >= health)
                return colours;
        }

        throw new InvalidOperationException($"The Torizo \"{Name}\" has no colouring for its health of {Health.Current}.");
    }

    /// <summary>Now and then, when its health is low, a drop falls from it.</summary>
    protected virtual void MaybeDrool()
    {
        if (Health.Current == 0 || Health.Current >= Values.GutHealth)
            return;
        RandomDraw chance = Random.Last;
        if (chance.Part(1, 1) == 0 && chance.Part(6, 1) == 0 && chance.Part(8, 1) == 0 && chance.Part(15, 1) == 0)
            Drool();
    }

    /// <summary>Lets a drop fall from about its middle; with no place free in the room none falls, and no number is drawn for it.</summary>
    protected virtual void Drool()
    {
        if (!Room.HasFreePlace)
            return;
        RandomDraw draw = Random.Draw();
        int y = Position.Y.Whole + draw.Part(0, 2) - 5;
        Pixels fall = Pixels.FromNumber((49 + draw.Part(0, 5)) / 256.0);
        int x = Position.X.Whole + Random.Draw().Part(0, 2);
        if (!_turning)
            x += FacesRight ? 8 : -8;
        Fire("initial_drool", PixelPosition.FromWhole(x, y), new PixelVelocity(Pixels.Zero, fall));
    }

    /// <summary>Throws a gob out of its broken gut; with no place free in the room none is thrown, and no number is drawn for it.</summary>
    protected virtual void SpewDrool()
    {
        if (!Room.HasFreePlace)
            return;
        int form = Random.Draw().Part(2, 3) % 3;
        RandomDraw draw = Random.Draw();
        int heading = _turning ? draw.Part(1, 8) : (FacesRight ? 32 : 224) + draw.Part(0, 4) - 8;
        Fire($"drool_{form}", Position + Ahead(PixelOffset.FromWhole(8, -5)), AlongHeading(Pixels.FromWhole(1), heading));
    }

    /// <summary>
    /// A speed split along a heading that points up at nothing and turns clockwise, as the cartridge splits it: each way
    /// is the speed in 256ths of a pixel times the coarse sine, cut off toward nothing.
    /// </summary>
    /// <param name="speed">The speed, what is finer than a 256th of a pixel dropped.</param>
    /// <param name="heading">The heading, in 256ths of a turn.</param>
    /// <returns>The speed across and down.</returns>
    protected virtual PixelVelocity AlongHeading(Pixels speed, int heading)
    {
        int speedIn256ths = speed.Whole * 256 + speed.Fraction / 256;
        return new PixelVelocity(
            CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, heading)),
            CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, heading - Turns.PerTurn / 4)));
    }

    /// <summary>
    /// Spews something ahead of it, up and forward, with chance nudging its speed each way, and returns it. With no place
    /// free in the room nothing is spewed and no number is drawn for it, and this returns null.
    /// </summary>
    /// <param name="shot">The shot's name in its data: "orb" or "egg".</param>
    /// <param name="from">Where it leaves the Torizo, from its place, as when it faces right.</param>
    /// <param name="across">Its speed the way the Torizo faces, before chance's nudge of up to half a pixel.</param>
    /// <param name="up">Its speed up, before the same.</param>
    /// <returns>The shot; none where the room had no place for it.</returns>
    protected virtual Projectile? SpewOrb(string shot, PixelOffset from, Pixels across, Pixels up)
    {
        if (!Room.HasFreePlace)
            return null;
        Pixels nudgeAcross = Pixels.FromNumber((Random.Draw().Part(0, 8) - 128) / 256.0);
        Pixels nudgeDown = Pixels.FromNumber((Random.Draw().Part(0, 8) - 128) / 256.0);
        return Fire(shot, Position + Ahead(from), new PixelVelocity(Facing.Toward(across) + nudgeAcross, -up + nudgeDown));
    }

    /// <summary>A place given for when it faces right, turned to the way it faces.</summary>
    /// <param name="facingRight">How far the place lies from it when it faces right.</param>
    /// <returns>The place, for the way it faces.</returns>
    public virtual PixelOffset Ahead(PixelOffset facingRight) => FacesRight ? facingRight : new PixelOffset(-facingRight.X, facingRight.Y);

    /// <summary>Whether it faces Samus; one facing left faces her when she is level with it too.</summary>
    /// <returns>True while it does.</returns>
    protected virtual bool FacesSamus() => FacesRight == Position.X.Whole < Room.Player.Position.X.Whole;

    /// <summary>Whether Samus is behind it; behind one facing right is anywhere left of it, behind one facing left anywhere not left of it.</summary>
    /// <returns>True while she is behind it.</returns>
    protected virtual bool FacesAwayFromSamus() => FacesRight == Room.Player.Position.X.Whole < Position.X.Whole;

    /// <summary>The timeline that turns it about, for the kind of Torizo it is now.</summary>
    /// <returns>The timeline's name.</returns>
    protected virtual string TurnAbout()
    {
        string kind = _breakage == Breakage.GutAndFaceBlownUp ? "faceless_" : Golden ? "golden_" : "";
        return $"{kind}turning_{(FacesRight ? "left" : "right")}";
    }

    /// <summary>The way it faces, as its timelines name it.</summary>
    protected virtual string Side => FacesRight ? "right" : "left";

    /// <summary>The way a cue names.</summary>
    /// <param name="side">"left" or "right"; anything else throws.</param>
    /// <returns>The way.</returns>
    protected virtual Facing SideNamed(string side) => side switch
    {
        "left" => Facing.Left,
        "right" => Facing.Right,
        _ => throw new InvalidOperationException($"A Torizo's cue names the side \"{side}\", which is neither left nor right."),
    };

    /// <summary>The colouring of a name from its data.</summary>
    /// <param name="name">The name; one its data does not have throws.</param>
    /// <returns>The change of colours.</returns>
    protected virtual ColourChange Colouring(string name) => _colourings.TryGetValue(name, out ColourChange? colouring)
        ? colouring
        : throw new InvalidOperationException($"The Torizo \"{Name}\" has no colouring named \"{name}\".");

    /// <summary>
    /// The golden one's code held as its room begins (<see cref="Commands.GoldenTorizoCode"/>), jump, run, fire and item cancel and nothing else, fills Samus's energy and
    /// ammunition to set amounts and gives her most of her equipment, as the cartridge does.
    /// </summary>
    protected virtual void GrantSecretCode()
    {
        Player samus = Room.Player;
        if (!samus.Input.IsHeld(Commands.GoldenTorizoCode))
            return;
        Inventory inventory = samus.Inventory;
        foreach ((string amount, int quantity) in new[] { (Amounts.Energy, 700), (Amounts.ReserveEnergy, 300), (Amounts.Missiles, 100), (Amounts.SuperMissiles, 20), (Amounts.PowerBombs, 20) })
        {
            inventory.SetCapacity(amount, quantity);
            inventory.Fill(amount);
        }

        foreach (string equipment in new[]
                 {
                     Equipment.VariaSuit, Equipment.SpringBall, Equipment.MorphBall, Equipment.GravitySuit, Equipment.HiJumpBoots, Equipment.SpaceJump,
                     Equipment.Bombs, Equipment.SpeedBooster, Equipment.GrappleBeam, Equipment.XrayScope, Equipment.WaveBeam, Equipment.IceBeam,
                     Equipment.Spazer, Equipment.PlasmaBeam, Equipment.ChargeBeam,
                 })
        {
            inventory.Grant(equipment);
            inventory.Switch(equipment, true);
        }
    }
}
