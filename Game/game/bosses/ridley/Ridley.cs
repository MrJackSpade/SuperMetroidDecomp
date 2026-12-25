using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;
using static Game.Compatibility.SeekingSteps;

namespace Game.Enemies;

/// <summary>
/// Ridley. It fights twice, aboard Ceres station and in its lair in Norfair, and is one enemy set up for one or the
/// other. Both fights share what is here: a body that flies with a weight of its own, wings that beat faster the
/// faster it goes, a tail that sways and lashes, fireballs from its mouth, the way it first shows itself, eyes
/// in the dark and then the rest, and the way it dies, which has a file of its own. What it does with them in each fight
/// is told beside this, a file for each.
/// </summary>
/// <remarks>
/// <para>Its body plays "standing_left", "standing_right", "opening_roar_left", "opening_roar_right",
/// "turn_left_to_right", "turn_right_to_left", "fireballing_left", "fireballing_right",
/// "transition_to_flying_left" and "transition_to_flying_right", and what its fight adds. Their cues are "roar",
/// "stop_roaring", "face_forward", "flip:" and the side it now faces, "claws:" and "standing", "half" or "extended",
/// "move:" with pixels across and down, "aim", "fireball:afterburn", "fireball:plain", "cut_short" and "lift_off".</para>
/// <para>Its visual "Wings" shows the pictures its data lists as "wing_pictures", in turn. The visuals "Tail0" to
/// "Tail6" are its tail's links, with the pictures its data lists as "tail_pictures" and, for the tip, one of
/// "tail_tip_pictures" by the way it points: the turn is shared out evenly among them from the angle
/// "tail_tip_arc_start", in turn toward the right. Its hurtboxes "TailTip" and "TailJoint" stop shots. Its shot is
/// "fireball".</para>
/// <para>It has one set of pictures, and the colours it is in are changes of their colours, shown on all its
/// visuals at once. Its data's "colours" gives them: "hidden", in which none of it is seen, from the moment it is
/// set up; "eyes", each step of its eyes fading in alone; and "body", each step of the rest of it fading in but the
/// last, which is its own colours as its fight gives them. The fade is one of opacity: it stands where it always
/// stands among the room's things, unseen and then seen, and what is behind it shows through it until it is. Under
/// "pose_boxes" its data gives, for each picture of
/// its body, the parts of it that can be touched and shot in that pose, each from its place; they are its colliders
/// "Part1" and on, which shots meet, and "Part1Touch" and on, which hurt. "flight_bounds" gives the least and
/// greatest places its middle may be ("left", "top", "right", "bottom"), in the room's pixels.</para>
/// </remarks>
[ModOverridable]
public partial class Ridley : Boss
{
    /// <inheritdoc/>
    public override RidleyValues Values => (RidleyValues)base.Values;

    /// <inheritdoc/>
    protected override RidleyValues NewValues() => new();

    /// <summary>
    /// A plasma beam stops on it in Norfair, as the cartridge's does there: it is one of the few a beam does not pass
    /// through. Aboard Ceres the cartridge's own answer to its shots lets a plasma beam fly on.
    /// </summary>
    /// <param name="hit">The shot's hit, whose kinds tell a beam.</param>
    /// <param name="part">The part of it the shot met, which makes no difference.</param>
    public override bool Stops(Hit hit, Collider part) => !OnCeres && hit.Carries(new HitKind(Game.Data.HitKinds.Beam));

    /// <summary>Whether this is its fight aboard Ceres station, not the one in Norfair: his definition there gives him colours of his own.</summary>
    public virtual bool OnCeres => Values.Colours.Own is not null;

    /// <summary>The least and greatest places its middle may be, in the room's pixels.</summary>
    protected virtual Rect2I FlightBounds { get; set; }

    /// <summary>The steps of its showing itself.</summary>
    protected internal enum Reveal
    {
        /// <summary>It waits unseen in the dark, from when Samus has come through the door.</summary>
        Delay,

        /// <summary>Its eyes come out of the dark, and glow there alone a while.</summary>
        FadeInEyes,

        /// <summary>The rest of it comes out of the dark, and the fight's music begins at the end of it.</summary>
        FadeInBody,

        /// <summary>It stands a moment before it roars.</summary>
        WaitBeforeRoar,

        /// <summary>It has begun to roar, and waits until its fight lets it take off.</summary>
        WaitBeforeLiftoff,

        /// <summary>It plays its taking off, until its timeline lifts it from the ground.</summary>
        TakingOff,

        /// <summary>It is in the air, and its fight has begun.</summary>
        Done,
    }

    /// <summary>How its claws hang: they reach lower the further its legs are out.</summary>
    protected internal enum Claws
    {
        /// <summary>Its legs are drawn up under it, or it stands.</summary>
        Standing,

        /// <summary>Its legs are half out.</summary>
        Half,

        /// <summary>Its legs are all the way out.</summary>
        Extended,
    }

    /// <summary>How much its wings' count runs down an update as it climbs, for each quarter of a pixel an update it flies, the last for every speed beyond; half of it as it does not climb.</summary>
    private static readonly int[] WingPaces = [12, 14, 16, 18, 28, 32, 40, 48];

    /// <summary>The fastest it flies toward a place, each way.</summary>
    private static readonly Pixels MostSpeed = Pixels.FromWhole(5);

    /// <summary>The pictures its wings go through as they beat; "{side}" in a path stands for the way it faces.</summary>
    private readonly List<string> _wingPictures = [];

    /// <summary>The picture of each link of its tail but the tip, from the base.</summary>
    private readonly List<string> _tailPictures = [];

    /// <summary>The pictures of its tail's tip for the ways it may point, shared out evenly round the turn.</summary>
    private readonly List<string> _tailTipPictures = [];

    /// <summary>The parts of it that can be touched and shot in each picture of its body, by the picture's path, each from its place.</summary>
    private readonly Dictionary<string, List<PixelRect>> _poseBoxes = new(StringComparer.Ordinal);

    /// <summary>The name the colours it is in are changed under on its visuals.</summary>
    private const string OwnColours = "RidleyColours";

    /// <summary>Its colours in the dark it waits in, and at each step of its eyes' and then its body's coming out of it.</summary>
    private ColourChange _hiddenColours = ColourChange.None;

    /// <summary>Its colours at each step of its eyes' coming out of the dark, in order.</summary>
    private readonly List<ColourChange> _eyeColours = [];

    /// <summary>Its colours at each step of the rest of it coming out of the dark but the last, which is its own colours.</summary>
    private readonly List<ColourChange> _bodyColours = [];

    /// <summary>The colours of its showing itself, until it has shown itself.</summary>
    private ColourChange? _fadeColours;

    /// <summary>For each of its visuals, the colours last shown on it.</summary>
    private readonly Dictionary<ActorVisual, ColourChange> _shownColours = [];

    /// <summary>The picture its body shows.</summary>
    private string _pose = "";

    /// <summary>The picture its parts were last placed for (<see cref="PlacePose"/>).</summary>
    private string _posed = "";

    /// <summary>The number in <see cref="_wingPictures"/> of the picture its wings show.</summary>
    private int _wingPose;

    /// <summary>The count that runs down as it flies, at the end of which its wings go on to their next picture.</summary>
    private int _wingCount = 32;

    /// <summary>How many more updates it waits, before it comes out of the dark and before it roars.</summary>
    private int _wait;

    /// <summary>How many updates its eyes, or the rest of it, have been coming out of the dark.</summary>
    private int _fade;

    /// <summary>How fast its next fireball flies across and down, as it last aimed.</summary>
    private PixelVelocity _fireballSpeed;

    /// <summary>Its tail.</summary>
    protected virtual RidleyTail Tail { get; } = new();

    /// <summary>Where it has got to in showing itself.</summary>
    protected virtual Reveal Revealing { get; set; }

    /// <summary>Whether it has left the ground and its fight has begun.</summary>
    protected virtual bool HasLiftedOff => Revealing == Reveal.Done;

    /// <summary>Whether it is turning about, facing out of the screen.</summary>
    protected virtual bool IsTurning { get; set; }

    /// <summary>Whether it is in the middle of a roar.</summary>
    protected virtual bool IsRoaring { get; set; }

    /// <summary>How its claws hang.</summary>
    protected virtual Claws ClawHeight { get; set; }

    /// <summary>Whether its last move was stopped by the edge of where it may fly.</summary>
    protected virtual bool HitBounds { get; set; }

    /// <summary>Whether it flies and its tail moves; off while it is still unseen, and once it has broken up.</summary>
    protected virtual bool IsInMotion { get; set; }

    /// <summary>Whether its body and tail pass through Samus and her shots.</summary>
    protected virtual bool IsIntangible { get; set; } = true;

    /// <summary>Whether it carries Samus in its claws.</summary>
    protected virtual bool CarriesSamus => !OnCeres && _hold.Holds;

    /// <summary>The way it faces, as its timelines name it.</summary>
    protected virtual string Side => Facing.Word();

    /// <summary>Where its claws are.</summary>
    protected virtual PixelPosition ClawPosition => Position + PixelOffset.FromWhole(
        IsTurning ? 0 : Facing == Facing.Left ? 12 : -12,
        ClawHeight switch { Claws.Standing => 35, Claws.Half => 46, _ => 56 });

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        foreach ((List<string> pictures, List<string> given) in new[] { (_wingPictures, Values.WingPictures), (_tailPictures, Values.TailPictures), (_tailTipPictures, Values.TailTipPictures) })
        {
            pictures.Clear();
            pictures.AddRange(given);
        }

        if (_wingPictures.Count == 0 || _tailPictures.Count != Tail.Links.Count - 1 || _tailTipPictures.Count == 0)
            throw new InvalidDataException("Ridley must be given his wing pictures, a picture for each link of his tail but the tip, and the tip's pictures.");
        _poseBoxes.Clear();
        foreach ((string picture, List<Box> boxes) in Values.PoseBoxes)
            _poseBoxes[picture] = [.. boxes.Select(box => new PixelRect(box.Left, box.Top, box.Width, box.Height))];
        EdgesData bounds = Values.FlightBounds;
        FlightBounds = new Rect2I(bounds.Left, bounds.Top, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
        RidleyColoursData colours = Values.Colours;
        _hiddenColours = ColourChange.From(colours.Hidden);
        _eyeColours.Clear();
        _eyeColours.AddRange(colours.Eyes.Select(ColourChange.From));
        _bodyColours.Clear();
        _bodyColours.AddRange(colours.Body.Select(ColourChange.From));
        if (_eyeColours.Count != Values.FadeSteps || _bodyColours.Count != Values.FadeSteps - 1)
            throw new InvalidDataException("Ridley must be given his eyes' colours for each step of their showing, and his body's for each step of its showing but the last.");
        ReadDeathValues();
        if (colours.Own is { } own)
        {
            _ownColours = ColourChange.From(own);
            ReadCeresBands();
        }
        else
        {
            ReadNorfairValues();
        }
    }

    /// <summary>The colours it is in.</summary>
    protected virtual ColourChange Colours => _fadeColours ?? (OnCeres ? _ceresBandColours ?? _ownColours : _band.Colours);

    /// <summary>
    /// Shows the colours it is in on each of its visuals, at once. A change is worked out for a visual by the pictures it
    /// shows, so one that shows none yet is shown them once it does.
    /// </summary>
    [ModName("show_own_colours")]
    protected virtual void ShowColours()
    {
        ColourChange colours = Colours;
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
        {
            if (visual.Picture.Length == 0 || (_shownColours.TryGetValue(visual, out ColourChange? shown) && ReferenceEquals(shown, colours)))
                continue;
            colours.ShowOn(visual, OwnColours);
            _shownColours[visual] = colours;
        }
    }

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step)
    {
        _pose = step.Picture;
        return step.Picture;
    }

    /// <summary>
    /// Once its timeline has moved on, the parts of it that can be touched and shot are where the pose it now shows has
    /// them: its next turn's hits meet those, as the cartridge's meet the frame its last animation set.
    /// </summary>
    protected override void AfterTimeline() => PlacePose();

    /// <summary>Puts the parts of it that can be touched and shot where the pose it shows has them.</summary>
    protected virtual void PlacePose()
    {
        if (_pose == _posed)
            return;
        _posed = _pose;
        if (!_poseBoxes.TryGetValue(_pose, out List<PixelRect>? boxes))
            throw new InvalidOperationException($"Ridley's data gives no parts to touch and shoot for its picture \"{_pose}\".");
        foreach (Collider collider in EntityNode.CollidersOf(this))
        {
            string name = collider.Name.ToString();
            if (!name.StartsWith("Part", StringComparison.Ordinal))
                continue;
            string number = name["Part".Length..];
            bool touch = number.EndsWith("Touch", StringComparison.Ordinal);
            if (touch)
                number = number[..^"Touch".Length];
            int part = int.Parse(number, System.Globalization.CultureInfo.InvariantCulture) - 1;
            collider.Enabled = part < boxes.Count;

            // His data has each box as a shot meets it. Her touch meets the same box a pixel down and right of that,
            // as the cartridge meets the two on different edges.
            if (part < boxes.Count)
                collider.Rect = touch ? boxes[part].MovedBy(1, 1) : boxes[part];
        }
    }

    /// <summary>
    /// The armour of his tail and the rest of him answer her shots at different moments of his turn: the rest before
    /// he acts, as any enemy does, and the armour once his tail has moved (<see cref="MeetShotsWithTailArmour"/>),
    /// where it stops one shot a turn.
    /// </summary>
    /// <param name="hit">What struck him: its kinds and its damage.</param>
    /// <param name="part">The part of him it met, which says at which of the two moments it is answered.</param>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (OnCeres)
            return CeresTakeHit(hit, part);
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
    public override bool IsHitBy(HitSide side) => !IsIntangible && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = base.ReactionTo(hit, part);
        // The tip of its tail and the joint behind it are armoured: they stop what hits them.
        return IsTailArmour(part) ? reaction.TakingNothing() : reaction;
    }

    /// <summary>Whether a part of it is one of the armoured places of its tail.</summary>
    /// <param name="part">Any collider of its own, told by its name.</param>
    /// <returns>True for an armoured place.</returns>
    protected virtual bool IsTailArmour(Collider part) => part.Name == "TailTip" || part.Name == "TailJoint";

    /// <summary>
    /// Its body hurts Samus by touch whenever it is not intangible, while it carries her too, as the cartridge's body
    /// contact asks only her safety and the overlap; only the tip of its tail spares her while it carries her.
    /// </summary>
    /// <param name="part">The part of it that touches her; the armour of its tail does nothing here.</param>
    protected override void Touch(Collider part)
    {
        if (!IsIntangible && !IsTailArmour(part))
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        BindTail();
        AlwaysActive = true;
        Revealing = Reveal.Delay;
        _wait = Values.RevealDelay;
        Play($"standing_{Side}", restart: true);
        if (OnCeres)
            EnterCeres();
        else
            EnterNorfair();

        // It arrives unseen: every colour of it shown wholly see-through, and nothing of it catches the light until it shows
        // itself, aboard Ceres (#5335) and in Norfair (#5379), the owner's, 2026-12-20; its outline caught the light
        // before (#4550).
        _fadeColours = _hiddenColours;
        ShowColours();
    }

    /// <summary>It glows faintly only once it has come out of the dark: unseen, or its eyes alone seen, it gives off none (#4527).</summary>
    protected override bool GlowsFaintly => false;

    /// <inheritdoc/>
    protected override void Behave() => BehaveAs(hurt: false);

    /// <summary>
    /// Hurt, it is not held still: the cartridge runs its own hurt behaviour in place of its behaviour, which in
    /// Norfair is the same at half the pace, its tail and its colours on every update.
    /// </summary>
    protected override void WhileHurt() => BehaveAs(hurt: true);

    /// <summary>One update of it, in its hurt or out of it.</summary>
    /// <param name="hurt">Whether it is in its hurt, which tells in Norfair alone.</param>
    protected virtual void BehaveAs(bool hurt)
    {
        if (OnCeres)
            BehaveOnCeres();
        else
            BehaveInNorfair(hurt);
        ShowColours();
    }

    /// <summary>Called as its roar begins, before it takes off.</summary>
    protected virtual void OnOpeningRoar()
    {
        if (OnCeres)
            _roarHold = Values.RoarHoldUpdates;
        else
            _revealLeft = Values.ArenaRevealUpdates;
    }

    /// <summary>Whether it may take off yet, asked each update once its roar has begun.</summary>
    /// <returns>True once it may.</returns>
    protected virtual bool MayTakeOff() => OnCeres ? --_roarHold <= 0 : NorfairMayTakeOff();

    /// <summary>Called as it leaves the ground.</summary>
    protected virtual void OnLiftOff()
    {
        if (OnCeres)
            _ceresPhase = CeresPhase.LiftoffAccelerating;
        else
            _phase = Phase.EnterArena;
    }

    /// <summary>Asked at the points where its fireballing may be cut short: the timeline to play instead, or none.</summary>
    /// <returns>The timeline's name; none to go on breathing fire.</returns>
    protected virtual string? CutFireballingShort() => OnCeres ? CeresCutFireballingShort() : null;

    /// <summary>Its showing itself, one update of it. Its fight calls this until it has lifted off.</summary>
    protected virtual void StepReveal()
    {
        switch (Revealing)
        {
            case Reveal.Delay:
                // Its wait begins once Samus has come through the door: while the room still fades in round her its
                // behaviour runs, as every enemy's does, and it holds.
                if (Room.Session.Mode is DoorTransitionMode)
                    break;
                if (--_wait <= 0)
                    (Revealing, _fade) = (Reveal.FadeInEyes, 0);
                break;

            case Reveal.FadeInEyes:
                // Its eyes fade in a step at a time, and then glow alone a while; the fade is over on the update
                // after the last of those.
                _fadeColours = _eyeColours[Math.Min(Values.FadeSteps - 1, _fade / Values.EyeFadeStepUpdates)];
                if (++_fade <= Values.FadeSteps * Values.EyeFadeStepUpdates + Values.EyeHoldUpdates)
                    break;
                (Revealing, _fade) = (Reveal.FadeInBody, 0);
                IsInMotion = true;
                break;

            case Reveal.FadeInBody:
                // The rest of it fades in a step at a time; its last step is its own colours. Each step, the first
                // too, shows on the last of its updates, as the old game's fade starts a step's length late.
                if (++_fade % Values.BodyFadeStepUpdates != 0)
                    break;
                int bodyStep = _fade / Values.BodyFadeStepUpdates - 1;
                if (bodyStep < Values.FadeSteps - 1)
                {
                    _fadeColours = _bodyColours[bodyStep];
                    break;
                }

                _fadeColours = null;
                GlowFaintly();
                IsIntangible = false;
                Revealing = Reveal.WaitBeforeRoar;
                _wait = Values.BeforeRoarUpdates;
                AskFightMusic();
                break;

            case Reveal.WaitBeforeRoar:
                if (--_wait > 0)
                    break;
                Play($"opening_roar_{Side}", restart: true);
                OnOpeningRoar();
                Revealing = Reveal.WaitBeforeLiftoff;
                break;

            case Reveal.WaitBeforeLiftoff:
                if (!MayTakeOff())
                    break;
                Play($"transition_to_flying_{Side}", restart: true);
                _wingCount = 8;
                Tail.ActivateAll();
                Tail.Action = RidleyTail.Doing.Neutral;
                Revealing = Reveal.TakingOff;
                break;

            case Reveal.TakingOff:
            case Reveal.Done:
                Velocity = PixelVelocity.Zero;
                break;

            default:
                throw new InvalidOperationException($"Ridley's showing itself has no step {Revealing}.");
        }
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "roar":
                IsRoaring = true;
                Sound(Values.RoarSound);
                break;

            case "stop_roaring":
                IsRoaring = false;
                break;

            case "face_forward":
                IsTurning = true;
                break;

            case "flip":
                Tail.Mirror();
                IsTurning = false;
                Facing = parts[1] == "right" ? Facing.Right : Facing.Left;
                break;

            case "claws":
                ClawHeight = parts[1] switch
                {
                    "standing" => Claws.Standing,
                    "half" => Claws.Half,
                    "extended" => Claws.Extended,
                    _ => throw new InvalidOperationException($"Ridley's claws have no height \"{parts[1]}\"."),
                };
                break;

            case "move":
                Position += PixelOffset.FromWhole(
                    parts.Whole(1),
                    parts.Whole(2));
                break;

            case "aim":
                AimFireball();
                break;

            case "fireball":
                var fireball = (RidleyFireball)Fire("fireball", Muzzle, _fireballSpeed);
                fireball.Afterburns = parts[1] == "afterburn" ? 3 : 0;
                break;

            case "cut_short":
                if (CutFireballingShort() is { } instead)
                    Play(instead, restart: true);
                break;

            case "lift_off":
                Revealing = Reveal.Done;
                OnLiftOff();
                Velocity = Velocity.WithY(Pixels.FromNumber(-1.375));
                break;

            default:
                OnOwnCue(parts);
                break;
        }
    }

    /// <summary>Called for a cue that is not one both fights share.</summary>
    /// <param name="cue">The cue, its name and what follows it.</param>
    protected virtual void OnOwnCue(Cue cue) =>
        throw new InvalidOperationException($"Ridley's timeline \"{Playing}\" gives it the cue \"{cue.Text}\", which it does not know.");

    /// <summary>Where its fireballs leave its mouth.</summary>
    protected virtual PixelPosition Muzzle => Position + PixelOffset.FromWhole(Facing == Facing.Left ? -25 : 25, -43);

    /// <summary>
    /// Aims its next fireball at Samus, within the arc ahead of and below it. Angles here are in 256ths of a turn from
    /// straight down, growing toward the right: the cartridge's aim a quarter turn on.
    /// </summary>
    protected virtual void AimFireball()
    {
        // The cartridge aims from whole pixels to whole pixels.
        PixelPosition samus = Room.Player.Position, muzzle = Muzzle;
        int angle = Turns.Wrap(CartridgeAngles.AimAngle(samus.X.Whole - muzzle.X.Whole, samus.Y.Whole - muzzle.Y.Whole) + Turns.PerTurn / 4);
        if (Facing == Facing.Left)
            angle = angle is < 64 or >= 235 ? 235 : Math.Max(angle, 176);
        else
            angle = angle is < 21 or >= 192 ? 21 : Math.Min(angle, 80);
        _fireballSpeed = AlongHeading(In256ths(Shot("fireball").Speed), angle);
    }

    /// <summary>
    /// A speed in 256ths of a pixel split along a heading from straight down toward the right, as the cartridge splits
    /// it: across by the heading's sine, down by the sine a quarter turn on.
    /// </summary>
    /// <param name="speedIn256ths">The speed, in 256ths of a pixel an update.</param>
    /// <param name="heading">The heading, in 256ths of a turn.</param>
    /// <returns>The speed across and down.</returns>
    protected virtual PixelVelocity AlongHeading(int speedIn256ths, int heading) => new(
        CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, heading)),
        CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, heading + Turns.PerTurn / 4)));

    /// <summary>A distance in the 256ths of a pixel the cartridge holds a speed in, what is finer dropped.</summary>
    /// <param name="distance">The distance, or a speed an update.</param>
    /// <returns>The distance in whole 256ths of a pixel.</returns>
    protected virtual int In256ths(Pixels distance) => distance.Whole * 256 + distance.Fraction / 256;

    /// <summary>Starts it on a timeline that has one for each way it faces.</summary>
    /// <param name="timeline">The timeline's name without its "_left" or "_right".</param>
    protected virtual void PlayFacing(string timeline) => Play($"{timeline}_{Side}", restart: true);

    /// <summary>
    /// Pulls its speed toward a place, each way by a step that grows with the distance, the smaller the divisor the
    /// harder; a speed carrying it away from the place is checked first.
    /// </summary>
    /// <param name="target">The place in the room, whose whole pixels are asked.</param>
    /// <param name="divisor">What the distance is divided by, held between 1 and 16: the step is a 256th of a pixel for each pixel that gives.</param>
    /// <param name="reversalBoost">What more is taken off a speed carrying it away from the place; none unless given.</param>
    protected virtual void FlyToward(PixelPosition target, int divisor, Pixels reversalBoost = default)
    {
        divisor = Math.Clamp(divisor, 1, 16);
        Velocity = new PixelVelocity(
            Seek(Velocity.X, Position.X.Whole, target.X.Whole, divisor, reversalBoost),
            Seek(Velocity.Y, Position.Y.Whole, target.Y.Whole, divisor, reversalBoost));
    }

    /// <summary>
    /// Its speed one way after this update's pull toward a place: a step toward it, and for a speed carrying it away
    /// another, a check of a thirty-second of a pixel and the boost besides, up to its fastest.
    /// </summary>
    /// <param name="speed">Its speed that way now.</param>
    /// <param name="at">Where it is that way, in whole pixels.</param>
    /// <param name="target">Where the place is that way, in whole pixels; already there, its speed stays as it is.</param>
    /// <param name="divisor">What the distance is divided by to give the step, in 256ths of a pixel.</param>
    /// <param name="reversalBoost">What more is taken off a speed carrying it away.</param>
    /// <returns>Its speed after the pull.</returns>
    /// <remarks>
    /// The cartridge adds the steps one at a time (<see cref="SeekingSteps.Raise"/>, <see cref="SeekingSteps.Lower"/>); the reversal's boost and
    /// its check each start afresh, dropping any unit owed before them.
    /// </remarks>
    protected virtual Pixels Seek(Pixels speed, int at, int target, int divisor, Pixels reversalBoost)
    {
        int fromTarget = at - target;
        if (fromTarget == 0)
            return speed;
        Pixels step = Pixels.FromNumber(Math.Max(1, Math.Abs(fromTarget) / divisor) / 256.0);
        Pixels reversal = Pixels.FromNumber(0.03125);
        bool owed = WrapReversesOrder(at, target);
        if (fromTarget > 0)
        {
            if (!speed.IsNegative)
            {
                owed = false;
                Lower(ref speed, ref owed, reversalBoost);
                owed = false;
                Lower(ref speed, ref owed, reversal);
                Lower(ref speed, ref owed, step);
            }

            Lower(ref speed, ref owed, step);
            return speed < -MostSpeed ? -MostSpeed : speed;
        }

        if (speed.IsNegative)
        {
            owed = false;
            Raise(ref speed, ref owed, reversalBoost);
            owed = false;
            Raise(ref speed, ref owed, reversal);
            Raise(ref speed, ref owed, step);
        }

        Raise(ref speed, ref owed, step);
        return speed >= MostSpeed ? MostSpeed : speed;
    }

    /// <summary>
    /// Pulls its speed toward a place as <see cref="FlyToward"/> does, but more simply: a speed carrying it away from
    /// the place is checked by three steps and no more.
    /// </summary>
    /// <param name="target">The place in the room, whose whole pixels are asked.</param>
    /// <param name="divisor">What the distance is divided by, held between 1 and 16: the step is a 256th of a pixel for each pixel that gives.</param>
    protected virtual void FlyPlainlyToward(PixelPosition target, int divisor)
    {
        divisor = Math.Clamp(divisor, 1, 16);
        Velocity = new PixelVelocity(
            SeekPlainly(Velocity.X, Position.X.Whole, target.X.Whole, divisor),
            SeekPlainly(Velocity.Y, Position.Y.Whole, target.Y.Whole, divisor));
    }

    /// <summary>Its speed one way after this update's plain pull toward a place: a step toward it, or three where its speed carries it away, up to its fastest.</summary>
    /// <param name="speed">Its speed that way now.</param>
    /// <param name="at">Where it is that way, in whole pixels.</param>
    /// <param name="target">Where the place is that way, in whole pixels; already there, its speed stays as it is.</param>
    /// <param name="divisor">What the distance is divided by to give the step, in 256ths of a pixel.</param>
    /// <returns>Its speed after the pull.</returns>
    /// <remarks>The cartridge adds the steps one at a time, as <see cref="Seek"/> does, with nothing starting afresh.</remarks>
    protected virtual Pixels SeekPlainly(Pixels speed, int at, int target, int divisor)
    {
        int fromTarget = at - target;
        if (fromTarget == 0)
            return speed;
        Pixels step = Pixels.FromNumber(Math.Max(1, Math.Abs(fromTarget) / divisor) / 256.0);
        bool owed = WrapReversesOrder(at, target);
        if (fromTarget < 0)
        {
            if (speed.IsNegative)
            {
                Raise(ref speed, ref owed, step);
                Raise(ref speed, ref owed, step);
            }

            Raise(ref speed, ref owed, step);
            return speed > MostSpeed ? MostSpeed : speed;
        }

        if (!speed.IsNegative)
        {
            Lower(ref speed, ref owed, step);
            Lower(ref speed, ref owed, step);
        }

        Lower(ref speed, ref owed, step);
        return speed < -MostSpeed ? -MostSpeed : speed;
    }

    /// <summary>
    /// Sets its speed along a heading that turns toward a target and stops there, with its speed moving toward a speed.
    /// Headings are in 256ths of a 256th of a turn, from straight down toward the right.
    /// </summary>
    /// <param name="turn">How far its heading turns this update.</param>
    /// <param name="clockwise">Whether it turns from straight down toward the left, or toward the right.</param>
    /// <param name="target">The heading it turns no further than.</param>
    /// <param name="speed">The speed it moves toward, by an eighth of a pixel an update.</param>
    protected virtual void SetSwoopSpeed(int turn, bool clockwise, int target, Pixels speed)
    {
        Pixels step = Pixels.FromNumber(0.125);
        _swoopSpeed = _swoopSpeed < speed
            ? (_swoopSpeed + step > speed ? speed : _swoopSpeed + step)
            : (_swoopSpeed - step < speed ? speed : _swoopSpeed - step);
        int full = Turns.PerTurn * 256;
        int heading = SwoopHeading + (clockwise ? -turn : turn);
        int difference = ((heading - target) % full + full + full / 2) % full - full / 2;
        if (clockwise ? difference < 0 : difference >= 0)
            heading = target;
        SwoopHeading = heading;
        Velocity = AlongHeading(In256ths(_swoopSpeed), Turns.Wrap(heading >> 8));
    }

    /// <summary>The heading of its swoop.</summary>
    protected virtual int SwoopHeading { get; set; }

    /// <summary>How fast it goes along its swoop's heading, kept from one swoop to the next.</summary>
    private Pixels _swoopSpeed;

    /// <summary>Whether its middle is within a reach of a place, allowing for its own size.</summary>
    /// <param name="place">The place in the room.</param>
    /// <param name="reachAcross">How far past half its body's width the place may lie across, in pixels.</param>
    /// <param name="reachDown">How far past half its body's height the place may lie up or down, in pixels.</param>
    /// <returns>True while it is within the reach.</returns>
    protected virtual bool IsNear(PixelPosition place, int reachAcross, int reachDown)
    {
        PixelRect body = Body?.Rect ?? default;
        return Math.Abs(Position.X.Whole - place.X.Whole) < body.Width / 2 + reachAcross + 1 &&
            Math.Abs(Position.Y.Whole - place.Y.Whole) < body.Height / 2 + reachDown + 1;
    }

    /// <summary>
    /// Moves it by its speed, stopping it dead at the edges of where it may fly, beats its wings, and moves its tail.
    /// Its fight calls this each update that it is in motion.
    /// </summary>
    protected virtual void StepBody()
    {
        Rect2I bounds = FlightBounds;
        PixelPosition proposed = Position + Velocity.OverOneUpdate;
        bool outAcross = proposed.X.Whole < bounds.Position.X || proposed.X.Whole >= bounds.End.X;
        bool outDown = proposed.Y.Whole < bounds.Position.Y || proposed.Y.Whole >= bounds.End.Y;
        HitBounds = outAcross || outDown;
        OnMoving(proposed);
        Pixels x = proposed.X, y = proposed.Y;
        if (outAcross)
        {
            x = x.WithWhole(proposed.X.Whole < bounds.Position.X ? bounds.Position.X : bounds.End.X);
            Velocity = Velocity.WithX(Pixels.Zero);
        }

        if (outDown)
        {
            y = y.WithWhole(proposed.Y.Whole < bounds.Position.Y ? bounds.Position.Y : bounds.End.Y);
            Velocity = Velocity.WithY(Pixels.Zero);
        }

        Position = new PixelPosition(x, y);
        BeatWings();
        StepTail();
        if (!OnCeres)
            MeetShotsWithTailArmour();
    }

    /// <summary>Called as it is about to move to a place, before the edges of where it may fly have stopped it.</summary>
    /// <param name="proposed">Where its speed would take it, were nothing to stop it.</param>
    protected virtual void OnMoving(PixelPosition proposed)
    {
        if (OnCeres)
            ShakeOnHittingWall(proposed);
    }

    /// <summary>Its wings beat by a count that runs down faster the faster it flies, and faster still when it climbs.</summary>
    protected virtual void BeatWings()
    {
        Pixels fastest = Velocity.X.Abs() > Velocity.Y.Abs() ? Velocity.X.Abs() : Velocity.Y.Abs();
        if (!fastest.IsZero)
        {
            int pace = WingPaces[Math.Min(WingPaces.Length - 1, (int)(fastest.Whole * 4L + fastest.Fraction / (Pixels.FractionsPerPixel / 4)))];
            _wingCount -= Velocity.Y.IsNegative ? pace : pace / 2;
            if (_wingCount <= 0)
            {
                _wingCount = 32;
                _wingPose = (_wingPose + 1) % _wingPictures.Count;
            }
        }

        if (GetNodeOrNull<ActorVisual>("Wings") is { } wings)
        {
            wings.Show(_wingPictures[_wingPose].Replace("{side}", Side, StringComparison.Ordinal));
            wings.SetShown(!IsTurning);
            // Its wings flash with its body.
            if (Visual is { } body)
                wings.Tint(body.Modulate);
        }
    }

    /// <summary>Steers the tail by what it is doing: as it sways and lashes, or through its part in the pogo.</summary>
    protected virtual void SteerTail()
    {
        if (OnCeres || Tail.Action is RidleyTail.Doing.None or RidleyTail.Doing.Neutral)
            SteerTailPlainly();
        else
            StepPogoTail();
    }

    /// <summary>Steers the tail as it sways and lashes.</summary>
    protected virtual void SteerTailPlainly()
    {
        if (Tail.Action != RidleyTail.Doing.Neutral)
            return;
        Tail.SetLimits(Facing == Facing.Right && !IsTurning);
        Player samus = Room.Player;
        if (Tail.IsAllMoving)
        {
            bool idle = Tail.LeftwardTarget is null && Tail.RightwardTarget is null;
            bool ordered = Tail.WhipOrdered;
            Tail.WhipOrdered = false;
            if (ordered && idle)
            {
                AimTailWhip(0);
            }
            else if (Tail.WhipsWhenIdle)
            {
                // Now and then it lashes out a whole turn round; with Samus near it lashes straight at her.
                if (Random.Last.Part(0, 8) >= 240)
                    AimTailWhip(ordered ? 0 : -1);
                else if (Math.Abs(samus.Position.X.Whole - Position.X.Whole) < 128)
                    AimTailWhip(0);
            }
        }

        if (Tail.IsAtRest)
        {
            Tail.Base.Activate();
            (Tail.LeftwardTarget, Tail.RightwardTarget) = (null, null);
            Tail.SwingStep = samus.Position.X.Whole < 112 ? RidleyTail.SlowSwing : RidleyTail.FastSwing;
        }

        Tail.SwingLinks();
    }

    /// <summary>Whether it is fighting, so that its tail may lash out.</summary>
    protected virtual bool TailMayWhip => OnCeres ? _fighting : _mode != Mode.NotFighting;

    /// <summary>Aims a lash of its tail at Samus, or at a missile of hers that is close to its tip.</summary>
    /// <param name="turnsBeyond">How many whole turns the lash goes round beyond the way straight to its aim: none, or -1 for one less.</param>
    protected virtual void AimTailWhip(int turnsBeyond)
    {
        if (IsTurning || !TailMayWhip)
            return;
        PixelPosition aim = Room.Player.Position + PixelOffset.FromWhole(0, 24);
        PixelPosition tip = Tail.Tip.Position;
        Projectile? missile = Room.Projectiles.FirstOrDefault(shot =>
            shot.Side == HitSide.Player && !shot.HasEnded &&
            shot.Hit.CarriesAny([new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]) &&
            Math.Abs(shot.Position.X.Whole - tip.X.Whole) - shot.Area.Width / 2 < 64 &&
            Math.Abs(shot.Position.Y.Whole - tip.Y.Whole) - shot.Area.Height / 2 < 64);
        if (missile is not null)
            aim = missile.Position;
        // The cartridge aims from whole pixels to whole pixels, a quarter turn on so as to count from straight down.
        PixelPosition root = Tail.Base.Position;
        int toward = CartridgeAngles.AimAngle(aim.X.Whole - root.X.Whole, aim.Y.Whole - root.Y.Whole);
        Tail.AimWhip(Turns.Wrap(toward + Turns.PerTurn / 4), Facing == Facing.Right, turnsBeyond);
    }

    /// <summary>Steers the tail, hangs it from the body, shows it, and lets its tip hurt Samus.</summary>
    protected virtual void StepTail()
    {
        SteerTail();
        PixelPosition hip = Position + PixelOffset.FromWhole(IsTurning ? 0 : Facing == Facing.Left ? 32 : -32, 16);
        Tail.Place(hip, IsTurning, Position.X.Whole);
        Tail.Chain.Settle(Position);
        foreach (ChainLink link in Tail.Chain.Links)
            link.Visual?.Show(link.Index < _tailPictures.Count ? _tailPictures[link.Index] : _tailTipPictures[TailTipPicture]);
        // Its tail flashes with its body.
        if (Visual is { } shown)
            Tail.Chain.Tint(shown.Modulate);
        Player samus = Room.Player;
        if (CarriesSamus || samus.IsInvincible || IsIntangible || !IsInMotion)
            return;
        PixelRect body = samus.BodyRect;
        // The cartridge measures from the whole pixel the tip is on to the whole pixel she is on.
        PixelPosition tip = Tail.Tip.Position;
        if (Math.Abs(samus.Position.X.Whole - tip.X.Whole) >= body.Width / 2 + 14 || Math.Abs(samus.Position.Y.Whole - tip.Y.Whole) >= body.Height / 2 + 14)
            return;
        // The tip hurts her as a thing apart from its body, whatever her body is: no attack of her body answers it,
        // as the cartridge's tail lands its touch on her directly.
        var away = PixelOffset.FromWhole(samus.Position.X.Whole >= tip.X.Whole ? 1 : -1, 0);
        samus.TakeHit(new Hit(Values.TailDamage, HitSide.Enemies, HitKind.Contact) { Direction = away }, samus.Hurtbox);
    }

    /// <summary>Which of its tail tip's pictures shows, by the way the tip points.</summary>
    protected virtual int TailTipPicture => Turns.Wrap(Tail.Tip.Pointing - Values.TailTipArcStart) * _tailTipPictures.Count / Turns.PerTurn;

    /// <summary>
    /// Gives each link of its tail the visual that shows it, and its tip and the link before the tip the armoured
    /// places that stop shots there.
    /// </summary>
    protected virtual void BindTail()
    {
        foreach (ChainLink link in Tail.Chain.Links)
            link.Visual = GetNodeOrNull<ActorVisual>($"Tail{link.Index}");
        if (GetNodeOrNull<Collider>("TailTip") is { } tip)
            Tail.Chain.Links[^1].Meet(tip, 14);
        if (GetNodeOrNull<Collider>("TailJoint") is { } joint)
            Tail.Chain.Links[^2].Meet(joint, 10);
    }
}
