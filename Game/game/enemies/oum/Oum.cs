using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An Oum: a great snail in a boulder of a shell. Dropped into the room it bounces to rest, and when Samus comes close
/// it rolls, back and forth between walls. She can stand on it and ride its bounces, lean on it to stop it, or be
/// pushed along ahead of it. Now and then, when she is near, it turns to her and lunges out of its shell on a jet, which is
/// the only time its touch hurts.
/// </summary>
/// <remarks>
/// Its timelines are "idle_left", "idle_right", "roll_forward_left", "roll_forward_right", "roll_backward_left",
/// "roll_backward_right", "attack_left" and "attack_right". The attack's cue "attack_done" ends it, and the cues
/// "can_attack" and "cannot_attack" mark the parts of a roll from which it may lunge. Its bounces follow the speed
/// curve its data names.
/// <para>What shots and Samus meet of it are the boxes of the picture it shows: its data's "poses"
/// (<see cref="ColliderPoses"/>) place its hurtboxes "Part1" to "Part3" and its hitboxes "Part1Touch" to "Part3Touch"
/// by picture, and each step of its timelines begins with the cue "pose:" and the picture's name. A pose says what
/// each part does: under "shots", "shell" for one that swallows a shot and "soft" for one its reactions answer, which are answers of its data ("answers"); under
/// "touches", "hurts" for one that hurts Samus and shoves her, and "shoves" for one that only shoves her.</para>
/// </remarks>
[ModOverridable]
public partial class Oum : Enemy
{
    /// <inheritdoc/>
    public override OumValues Values => (OumValues)base.Values;

    /// <inheritdoc/>
    protected override OumValues NewValues() => new();

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It bounces to rest where it was placed, then sits until Samus comes close across.</summary>
        Idle,

        /// <summary>It rolls back and forth, and lunges when it may.</summary>
        Rolling,

        /// <summary>It lunges, until its timeline's cue "attack_done".</summary>
        Attacking,

        /// <summary>Its lunge is over, and it rolls again from its next turn.</summary>
        AttackDone,
    }

    /// <summary>The curve its bounces fall and rise by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>The way it rolls across, which may be backward from the way it faces.</summary>
    private Facing _heading = Facing.Right;

    /// <summary>The updates of rolling left before it may lunge; those on which Samus's lean held it do not count.</summary>
    private Countdown _cooldown;

    /// <summary>How many more times it lands before it is at rest; none when it is.</summary>
    private int _bouncesLeft;

    /// <summary>Where on its curve its bounce is, in 256ths of a mark: the speed there is how far it moves.</summary>
    private int _place;

    /// <summary>Whether its bounce is on its way up.</summary>
    private bool _rising;

    /// <summary>Whether it rolls backward, turned round by a wall without turning its picture.</summary>
    private bool _rollsBackward;

    /// <summary>Whether its roll is in a part it may lunge from, as its timeline's cues "can_attack" and "cannot_attack" last said.</summary>
    private bool _mayAttack;

    /// <summary>Whether Samus's lean stopped it on the last update, which holds its roll on this one.</summary>
    private bool _stopped;

    /// <summary>
    /// Whether it still shows the left-facing idle it is placed with, which counts as its right-facing one: as on the
    /// cartridge, asking for the right-facing idle then changes nothing, and the first other timeline it starts, the
    /// left-facing idle too, starts from the beginning.
    /// </summary>
    private bool _showsPlacedIdle;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        PoseColliders = ColliderPoses.From(Values.Poses, this);
        foreach ((string name, ColliderPoseData pose) in Values.Poses)
        {
            // A picture the cartridge gives no boxes is a pose with no parts, and says nothing of them.
            if (pose.Shots is not { } shots)
                continue;
            foreach ((string part, string shot) in shots)
            {
                if (pose.Touches is not { } touches || !touches.TryGetValue(part, out string? touch))
                    throw new InvalidDataException($"The pose \"{name}\" says nothing of how its part \"{part}\" answers a touch.");
                if (shot is not ("shell" or "soft"))
                    throw new InvalidDataException($"The part \"{part}\" of the pose \"{name}\" answers shots as \"{shot}\", which is not \"shell\" or \"soft\".");
                if (touch is not ("hurts" or "shoves"))
                    throw new InvalidDataException($"The part \"{part}\" of the pose \"{name}\" answers touches as \"{touch}\", which is not \"hurts\" or \"shoves\".");
            }
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        Facing = Facing.Right;
        _cooldown = Countdown.Of(Values.AttackCooldown);
        _bouncesLeft = Values.SettlingBounces;
        Play("idle_left");
        _showsPlacedIdle = true;
    }

    /// <summary>Starts the timeline named <paramref name="name"/> unless it is the one showing, or its placed idle stands for it.</summary>
    /// <param name="name">The timeline, by its name among the definition's <c>timelines</c>.</param>
    protected virtual void Start(string name)
    {
        if (!_showsPlacedIdle)
        {
            Play(name);
            return;
        }

        if (name == "idle_right")
            return;
        _showsPlacedIdle = false;
        Play(name, restart: true);
    }

    /// <summary>What the part of it Samus has met does at her touch, in the pose it is in.</summary>
    /// <param name="part">The part Samus met.</param>
    /// <returns>What it does at her touch, in the pose's own words.</returns>
    protected virtual string TouchOf(Collider part) =>
        TouchAnswer(part) is { Length: > 0 } touch
            ? touch
            : throw new InvalidOperationException($"The Oum \"{Name}\"'s pose \"{PoseName}\" does not say what its part \"{part.Name}\" does.");

    /// <summary>A beam, missile, super missile or bomb its soft part takes no harm from is answered with a dud's sound of its own besides.</summary>
    /// <param name="hit">The harmless hit, whose kinds say whether it is heard.</param>
    /// <param name="part">The hurtbox it met, which makes no difference here.</param>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile), new HitKind(HitKinds.Bomb)]))
            Sound(Sounds.ShotDeflected);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "attack_done":
                if (_doing != Doing.Attacking)
                    throw new InvalidOperationException($"The Oum \"{Name}\" finished lunging while it was {_doing}.");
                _doing = Doing.AttackDone;
                break;
            case "can_attack":
                _mayAttack = true;
                break;
            case "cannot_attack":
                _mayAttack = false;
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // The boxes of its jet hurt her and then shove her, as every other box only does.
        if (TouchOf(part) == "hurts")
            base.Touch(part);
        if (!IsRiddenByPlayer(Riding.FeetAbove))
            ShiftPlayer(PixelOffset.FromWhole(Target.X.Whole < Position.X.Whole ? -Values.ShoveDistance : Values.ShoveDistance, 0));
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Facing samusSide = TowardPlayer;
        bool near = PlayerWithin(Values.PushingReachAcross, Values.PushingReachDown);
        int beforeX = Position.X.Whole;
        bool wasStopped = _stopped;
        _stopped = false;
        switch (_doing)
        {
            case Doing.Idle:
                if (_bouncesLeft != 0)
                {
                    Bounce();
                    break;
                }

                Facing = samusSide;
                if (Facing == Facing.Left)
                    _heading = Facing.Left;
                Start(Facing == Facing.Left ? "idle_left" : "idle_right");
                if (!PlayerWithinAcross(Values.PushingReachAcross))
                    break;
                StartRolling();
                break;

            case Doing.Rolling:
                if (_bouncesLeft != 0)
                {
                    Bounce();
                }
                else if (!MoveDownWithRider(Pixels.FromWhole(1)))
                {
                    // The floor has gone from under it: it drops, and bounces to rest again.
                    _place = 0;
                    _rising = false;
                    _bouncesLeft = Values.SettlingBounces;
                }

                if (wasStopped)
                    break;
                _cooldown = _cooldown.Stepped();
                if (_cooldown.IsOver && PlayerWithinAcross(Values.AttackReach) && _mayAttack && _bouncesLeft == 0)
                {
                    _heading = samusSide;
                    _cooldown = Countdown.Of(Values.AttackCooldown);
                    Facing = _heading;
                    Start(Facing == Facing.Left ? "attack_left" : "attack_right");
                    _doing = Doing.Attacking;
                    break;
                }

                if (Roll(near ? samusSide : default(Facing?)))
                {
                    _heading = _heading.Opposite();
                    _rollsBackward = !_rollsBackward;
                    Start(RollTimeline);
                }

                break;

            case Doing.Attacking:
                break;

            case Doing.AttackDone:
                StartRolling();
                break;

            default:
                throw new InvalidOperationException($"Undefined Oum stage {_doing}.");
        }

        if (!near)
            return;

        // Samus near it on the side it moved toward is pushed along as far as it moved; one standing on it is too
        // high to be pushed so, and is not carried across.
        int moved = Position.X.Whole - beforeX;
        if (moved != 0 && (moved < 0) == (samusSide == Facing.Left))
            ShiftPlayer(PixelOffset.FromWhole(moved, 0));

        // Samus leaning against the way it rolls stops it for the next update, and puts it back where it was, though
        // she stays where it pushed her.
        GameInput input = Room.Player.Input;
        bool leans = moved == 0
            ? samusSide == _heading && input.IsHeld(_heading == Facing.Left ? GameAction.Right : GameAction.Left)
            : input.IsHeld(moved < 0 ? GameAction.Right : GameAction.Left);
        if (!leans)
            return;
        _stopped = true;
        Position -= PixelOffset.FromWhole(moved, 0);
    }

    /// <summary>The name of its rolling timeline for the way it faces and rolls.</summary>
    protected virtual string RollTimeline => $"roll_{(_rollsBackward ? "backward" : "forward")}_{Facing.Word()}";

    /// <summary>Sets it rolling forward.</summary>
    protected virtual void StartRolling()
    {
        _rollsBackward = false;
        Start(RollTimeline);
        _doing = Doing.Rolling;
    }

    /// <summary>
    /// Rolls one update the way it heads, carrying no one, and returns whether a wall stopped it, which leaves it
    /// against the wall. Rolling toward Samus near it, it feels for a wall as much further ahead as its push reach and
    /// draws back by as much after, as the cartridge does: a wall that near turns it, and it ends that far short of it.
    /// </summary>
    /// <param name="pushSide">The side of it Samus is on, when she is near enough to be pushed; null when she is not.</param>
    /// <returns>True where a wall stopped it.</returns>
    protected virtual bool Roll(Facing? pushSide)
    {
        Pixels reach = Pixels.FromWhole(_heading == pushSide ? Values.PushReach : 0);
        bool blocked = MoveAcrossBy(_heading.Toward(Pixels.FromWhole(Values.RollSpeed) + reach), RollsAcross).Blocked;
        Position -= new PixelOffset(_heading.Toward(reach), Pixels.Zero);
        return blocked;
    }

    /// <summary>Moves one update of a bounce: falling until it lands, each landing weaker, and rising between.</summary>
    protected virtual void Bounce()
    {
        SpeedCurve curve = _curve ?? throw new InvalidOperationException($"The Oum \"{Name}\" is not in a room.");
        if (!_rising)
        {
            _place = Math.Min(_place + Values.BounceStep, Values.FastestFallMark * SpeedCurve.PartsPerMark);
            if (!MoveDownWithRider(curve.SpeedAt(_place)))
                return;

            _bouncesLeft--;
            _place -= Values.ImpactLossMarks * SpeedCurve.PartsPerMark;
            if (_place < 0)
                _bouncesLeft = 0;
            _rising = true;
            return;
        }

        _place -= Values.BounceStep;
        if (_place < 0)
        {
            _place = 0;
            _rising = false;
            return;
        }

        MoveDownWithRider(-curve.SpeedAt(_place));
    }

    /// <summary>
    /// How its roll is tried: as its other moves, but such sloped ground in the column it rolls into is a whole wall
    /// to it, whatever the slope's shape, as the cartridge's Oum alone takes slopes for walls.
    /// </summary>
    private static readonly MoveOptions RollsAcross = Compatibility.CartridgeMoves.Enemy with { Slopes = SlopeTreatment.WallMiddleHeld };

    /// <summary>Moves it down, or up, as far as terrain lets it, takes whoever stands on it along, and returns whether something stopped it.</summary>
    /// <param name="distance">How far down, in pixels; up when less than nothing.</param>
    /// <returns>True where something stopped it.</returns>
    protected virtual bool MoveDownWithRider(Pixels distance)
    {
        bool stopped = false;
        MoveWithRider(Riding.FeetAbove, () => stopped = MoveDownBy(distance).Blocked);
        return stopped;
    }
}
