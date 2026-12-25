using Engine.Mods;
using System.Globalization;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A ninja Space Pirate: it holds one of two posts at either end of a room. Roused, it throws its claws at Samus,
/// kicks her if she comes close, somersaults to its other post when she stands between them, and from there dives
/// at her with a kick and runs back. A shot coming near makes it flinch out of the way.
/// </summary>
/// <remarks>
/// Its timelines, each ending "_left" or "_right", are "awaiting", "active", "flinch", "kick", "claw_attack",
/// "spin_jump", "divekick_jump", "divekick_dive", "walk_to_post" and "land". Their cues are
/// "state:&lt;still|awaiting|active|ready&gt;", which sets what it is doing; "state:&lt;spin_rising|dive_jump|dive|
/// walk_to_post&gt;:&lt;left|right&gt;", which sets it moving that way; "start_active", which turns it to face Samus;
/// "reset_spin" and "start_dive", which ready a somersault and a dive; and "claw:&lt;left|right&gt;:&lt;across&gt;:
/// &lt;down&gt;", which throws a claw from that far off its middle; and "shade:&lt;gold|own&gt;", which shows it in
/// the colours of "gold_colours", the gold wall pirates' its dive-kick flashes in, or in its own again. Its shot is "claw".
/// </remarks>
[ModOverridable]
public partial class NinjaPirate : SpacePirate, ITurnsShots
{
    /// <inheritdoc/>
    public override NinjaPirateValues Values => (NinjaPirateValues)base.Values;

    /// <inheritdoc/>
    protected override NinjaPirateValues NewValues() => new();

    /// <summary>The colours its dive-kick flashes it in ("gold_colours"), shown under <see cref="GoldColours"/>.</summary>
    private Engine.Ui.ColourChange _gold = Engine.Ui.ColourChange.None;

    /// <summary>The name its gold colours are shown under, which its gold glow glows with.</summary>
    private const string GoldColours = "Gold";

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _gold = Engine.Ui.ColourChange.From(Values.GoldColours);
    }

    /// <summary>
    /// The gold one answers a hit by the box of its picture it lands on, as its data's answers say ("plain",
    /// "vulnerable" and "armour"): a bomb's blast does nothing to it on any, and a beam, missile or super missile on
    /// its armour is turned away, as is one on a vulnerable box that would do it no harm. Having turned one, it cannot
    /// be hit for a few updates.
    /// </summary>
    protected override void OnTurnedBack(Hit hit, Collider part)
    {
        BeUnhittableFor(Values.ReflectUnhittableUpdates);
        Sound(Values.ReflectSound);
    }

    /// <summary>A shot fired level goes up and away from the way it came; any other goes straight down.</summary>
    /// <param name="hit">The hit of the shot it turned away, whose direction is the way the shot was going.</param>
    /// <returns>1 for right or down, -1 for left or up, and 0 for neither.</returns>
    public virtual (int Across, int Down) TurnedWay(Hit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        return hit.Direction.Y.IsZero && !hit.Direction.X.IsZero ? (hit.Direction.X.IsNegative ? 1 : -1, -1) : (0, 1);
    }

    /// <summary>Whether the post it starts at is the left one.</summary>
    [Export]
    public virtual bool StartsAtLeftPost { get; set; }

    /// <summary>How far apart its two posts are, in pixels.</summary>
    [Export]
    public virtual int PostDistance { get; set; } = 128;

    /// <inheritdoc/>
    protected override void OnDied()
    {
        // Each is placed by a fresh random number, as far as sixteen pixels off either way.
        DropScattered(Drops, Values.ScatteredDrops, new Engine.Shared.Scatter(PixelOffset.FromWhole(-16, -16), 0, 5, 8, 5), PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole));
    }

    /// <summary>What it is doing, mostly as its timelines' cues "state:" set it.</summary>
    protected internal enum Doing
    {
        /// <summary>It does nothing but play its timeline.</summary>
        Still,

        /// <summary>It waits at its post for Samus to come within reach across, flinching from shots.</summary>
        Awaiting,

        /// <summary>It fights from its post: it flinches, kicks, throws its claws, or somersaults to its other post.</summary>
        Active,

        /// <summary>It is in the first half of a somersault, climbing and gaining speed.</summary>
        SpinRising,

        /// <summary>It is in the second half, coming down and slowing, to land on its other post.</summary>
        SpinFalling,

        /// <summary>It is ready to dive: it flinches or kicks, or leaps when Samus is between its posts.</summary>
        Ready,

        /// <summary>It leaps straight up before its dive.</summary>
        DiveJump,

        /// <summary>It dives across and down, its kick out, until it lands.</summary>
        Dive,

        /// <summary>It runs on to the post it dived toward.</summary>
        WalkToPost,
    }

    /// <summary>
    /// How its fall through a dive is tried, as the cartridge moves an enemy down: only where it would end, and sloped
    /// ground that holds things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Falls =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>The way it somersaults, dives or runs, as the cue that set it off said.</summary>
    private Facing _heading;

    /// <summary>Where across the room its left post is, in pixels.</summary>
    private int _leftPost;

    /// <summary>Where across the room its right post is, in pixels.</summary>
    private int _rightPost;

    /// <summary>Where across the room the middle between its posts is, in pixels: the top of its somersault, and what Samus must be near for it to leap.</summary>
    private int _midpoint;

    /// <summary>The height in the room it was placed at, in pixels, which it is put back to as a dive lands.</summary>
    private int _floorY;

    /// <summary>How fast its somersault goes across, in pixels an update: from nothing up to the middle, and down to nothing at its end.</summary>
    private Pixels _spinSpeed;

    /// <summary>How fast it goes up in the leap before its dive, and then down in the dive, slowing in both.</summary>
    private Pixels _diveSpeed;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play(StartsAtLeftPost ? "awaiting_right" : "awaiting_left");
        int left = StartsAtLeftPost ? Position.X.Whole : Position.X.Whole - PostDistance;
        _midpoint = left + PostDistance / 2;
        // Its posts are moved to where a somersault, gaining speed to the middle, really carries it.
        Pixels wanted = Pixels.FromWhole(PostDistance / 2), speed = Pixels.Zero, covered = Pixels.Zero, change = Pixels.FromNumber(Values.SpinSpeedChange);
        do
        {
            speed += change;
            covered += speed;
        }
        while (covered < wanted);
        _rightPost = _midpoint + covered.Whole;
        _leftPost = _midpoint - covered.Whole;
        Position = PixelPosition.FromWhole(StartsAtLeftPost ? _leftPost : _rightPost, Position.Y.Whole);
        _floorY = Position.Y.Whole;
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "state":
                _doing = parts[1] switch
                {
                    "still" => Doing.Still,
                    "awaiting" => Doing.Awaiting,
                    "active" => Doing.Active,
                    "ready" => Doing.Ready,
                    "spin_rising" => Doing.SpinRising,
                    "dive_jump" => Doing.DiveJump,
                    "dive" => Doing.Dive,
                    "walk_to_post" => Doing.WalkToPost,
                    _ => throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no state named \"{parts[1]}\"."),
                };
                if (parts.Length > 2)
                    _heading = parts[2] == "left" ? Facing.Left : Facing.Right;
                break;
            case "start_active":
                Play(Sided("active", FacingSamus), restart: true);
                break;
            case "reset_spin":
                _spinSpeed = Pixels.Zero;
                break;
            case "start_dive":
                _diveSpeed = Pixels.FromWhole(Values.DiveStartSpeed);
                break;
            case "shade":
                ActorVisual visual = Visual ?? throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no visual to shade.");
                (parts[1] switch
                {
                    "gold" => _gold,
                    "own" => Engine.Ui.ColourChange.None,
                    _ => throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no shading named \"{parts[1]}\"."),
                }).ShowOn(visual, GoldColours);
                break;
            case "claw":
                Facing thrown = parts[1] == "left" ? Facing.Left : Facing.Right;
                PixelPosition from = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole)
                    + PixelOffset.FromWhole(parts.Whole(2), parts.Whole(3));
                Fire("claw", from, new PixelVelocity(thrown.Toward(Shot("claw").Speed), Pixels.Zero));
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Pixels spinChange = Pixels.FromNumber(Values.SpinSpeedChange), diveChange = Pixels.FromNumber(Values.DiveSpeedChange);
        bool right = _heading == Facing.Right;
        switch (_doing)
        {
            case Doing.Still:
                return;

            case Doing.Awaiting:
                if (!PlayerWithinAcross(Values.ActivationDistance))
                    Flinches();
                else
                    Play(Sided("active", FacingSamus), restart: true);
                return;

            case Doing.Active:
                if (Flinches() || Kicks())
                    return;
                if (Math.Abs(_midpoint - Target.X.Whole) < Values.MidpointDistance)
                {
                    Play(Position.X.Whole == _leftPost ? "spin_jump_right" : "spin_jump_left", restart: true);
                    return;
                }

                // Every so often it throws its claws, if Samus is on the side its post faces.
                if (Updates % Values.ClawAttackEvery != 0)
                    return;
                if (Position.X.Whole == _leftPost)
                {
                    if (Position.X.Whole >= Target.X.Whole)
                        Play("claw_attack_left", restart: true);
                }
                else if (Position.X.Whole < Target.X.Whole)
                {
                    Play("claw_attack_right", restart: true);
                }

                return;

            case Doing.SpinRising:
                Position += PixelOffset.FromWhole(right ? _spinSpeed.Whole : -_spinSpeed.Whole, -Values.SpinClimbStep);
                _spinSpeed += spinChange;
                if (right ? Position.X.Whole >= _midpoint : Position.X.Whole < _midpoint)
                    _doing = Doing.SpinFalling;
                return;

            case Doing.SpinFalling:
                Position += PixelOffset.FromWhole(right ? _spinSpeed.Whole : -_spinSpeed.Whole, Values.SpinClimbStep);
                _spinSpeed -= spinChange;
                if (!_spinSpeed.IsZero)
                    return;
                _doing = Doing.Still;
                Position = new PixelPosition(Position.X.WithWhole(right ? _rightPost : _leftPost), Position.Y);
                Play(Sided("land", _heading), restart: true);
                LeaveDust();
                return;

            case Doing.Ready:
                if (Flinches() || Kicks() || Math.Abs(_midpoint - Target.X.Whole) >= Values.MidpointDistance)
                    return;
                // It draws until a number lets it go: one time in four it draws again.
                while (Random.Draw().Part(0, 2) == 0)
                {
                }

                Play(Position.X.Whole == _leftPost ? "divekick_jump_right" : "divekick_jump_left", restart: true);
                return;

            case Doing.DiveJump:
                Position -= PixelOffset.FromWhole(0, _diveSpeed.Whole);
                _diveSpeed -= diveChange;
                if (!_diveSpeed.IsNegative)
                    return;
                _doing = Doing.Dive;
                Play(Sided("divekick_dive", _heading), restart: true);
                _diveSpeed = Pixels.FromWhole(Values.DiveStartSpeed);
                return;

            case Doing.Dive:
                Position += PixelOffset.FromWhole(right ? Values.DiveStep : -Values.DiveStep, 0);
                // The cartridge falls by the speed's whole pixels and counts its 256ths of a pixel only as 65536ths.
                bool landed = MoveDownBy(Pixels.FromParts(_diveSpeed.Whole, _diveSpeed.Fraction / 256), Falls).Blocked;
                if (!landed)
                {
                    _diveSpeed -= diveChange;
                    landed = _diveSpeed.IsNegative || _diveSpeed.Whole == 0;
                }

                if (!landed)
                    return;
                _doing = Doing.WalkToPost;
                Play(Sided("walk_to_post", _heading), restart: true);
                Position = new PixelPosition(Position.X, Position.Y.WithWhole(_floorY));
                LeaveDust();
                return;

            case Doing.WalkToPost:
                Position += PixelOffset.FromWhole(right ? Values.ReturnStep : -Values.ReturnStep, 0);
                if (right ? Position.X.Whole < _rightPost : Position.X.Whole >= _leftPost)
                    return;
                Position = new PixelPosition(Position.X.WithWhole(right ? _rightPost : _leftPost), Position.Y);
                Play(Sided("land", _heading), restart: true);
                _doing = Doing.Still;
                return;

            default:
                throw new InvalidOperationException($"Undefined ninja pirate stage {_doing}.");
        }
    }

    /// <summary>The name of one of its timelines for a side.</summary>
    /// <param name="timeline">The timeline's name, without a side.</param>
    /// <param name="side">The side.</param>
    /// <returns>The name with the side.</returns>
    protected virtual string Sided(string timeline, Facing side) => side.Sided(timeline);

    // Its own and not the engine's side of the player, which is right where the two stand in one pixel column.
    /// <summary>The way it turns to face Samus: right only while her whole pixel lies right of its own, as on the cartridge.</summary>
    protected virtual Facing FacingSamus => Position.X.Whole < Target.X.Whole ? Facing.Right : Facing.Left;

    /// <summary>
    /// Flinches, facing Samus, if the shot it watches has come near; returns whether it did. It watches one shot: the
    /// one still flying in the highest of her shots' places that holds one, and no other when that one is far off.
    /// </summary>
    /// <returns>True where it flinched.</returns>
    protected virtual bool Flinches()
    {
        if (((IShoots)Room.Player).HighestShotStands(flyingOnly: true) is not { } shot
            || Math.Abs(shot.X.Whole - Position.X.Whole) >= Values.FlinchDistance || Math.Abs(shot.Y.Whole - Position.Y.Whole) >= Values.FlinchDistance)
        {
            return false;
        }

        Play(Sided("flinch", FacingSamus), restart: true);
        return true;
    }

    /// <summary>Kicks, facing Samus, if she is close by whole pixels; returns whether it did.</summary>
    /// <returns>True where it kicked.</returns>
    protected virtual bool Kicks()
    {
        if (!PlayerWithin(Values.KickDistance, Values.KickDistance))
            return false;
        Play(Sided("kick", FacingSamus), restart: true);
        return true;
    }

    /// <summary>Leaves a puff of dust to either side of its feet.</summary>
    protected virtual void LeaveDust()
    {
        if (Values.LandingDustEffect.Length == 0)
            return;
        LeaveEffect(Values.LandingDustEffect, PixelPosition.FromWhole(Position.X.Whole - Values.LandingDustSpread, Position.Y.Whole + Values.LandingDustDrop));
        LeaveEffect(Values.LandingDustEffect, PixelPosition.FromWhole(Position.X.Whole + Values.LandingDustSpread, Position.Y.Whole + Values.LandingDustDrop));
    }
}
