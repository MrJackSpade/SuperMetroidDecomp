using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Draygon: the great crustacean of Maridia. After its brood has danced it swoops down across its chamber from
/// either side, or swims slowly through spitting goop that sticks to Samus and slows her. A slowed Samus it seizes,
/// carries to the middle, and spirals upward with, lashing her with its tail, until she struggles free. Its wall
/// cannons fire all the while. Each hit makes its swoops steeper. If Samus grapples a broken cannon while it holds
/// her, the current runs through them both and it takes far more than she does. Dead, it drifts to the floor, its
/// brood gathers over it, and it sinks away.
/// </summary>
/// <remarks>
/// Its body plays "body_left", "body_right", "fire_goop_left", "fire_goop_right", "roar_left", "roar_right",
/// "dying_left", "dying_right" and "rest"; a step with no picture leaves it as it was shown. The cue "goop" of a
/// fire-goop timeline lets one go; of a dying timeline "dying_effect:" with an effect's data file leaves that effect
/// somewhere about it, "intangible" ends its touch and its being hit and "paralyse" stops its tail and arms where
/// they are. The visual "Tail" plays "tail_fake_whip_left", its feint as the fight opens, "tail_left", "tail_right", "tail_whip_left",
/// "tail_whip_right", "tail_final_whips_left" and "tail_final_whips_right", whose cue "whip_hit" lands a blow,
/// "release" lets Samus go, "shift:" with how far across and down moves the pictures of its body and eye that far for
/// the lash, and "sound:" with a sound's name asks for it; "Arms" plays "arms_left", "arms_right", "arms_reach_left",
/// "arms_reach_right", "arms_grab_left" and "arms_grab_right"; "Eye" plays "eye_idle_left" and "eye_idle_right", its
/// blink, "eye_left_looking_up" and the like for each side and each of the four ways, and "eye_dying_left",
/// "eye_dying_right", "eye_dead_left" and "eye_dead_right". The cue "track_eye:" with "left" or "right", of its body's
/// timelines or its eye's, sets its eye following Samus, looking out to that side. The names of the pictures of its body
/// and eye may hold "{health}", which stands for "_health_" and which of its "health_bands" its health is in, from
/// nothing up: the least health of each, highest first. Its hurtbox "Belly" is where it can be hurt, and its hitbox
/// "BellyTouch", tried before the shell's, is the belly met by Samus's touch, which harms her not at all; the rest of
/// its colliders are its shell, which stops shots and hurts to touch. "facing_colliders" gives every collider its place
/// when it faces "left" and when it faces "right". Its shot is "goop". Its data lists "intro_dance", the steps each
/// of its brood takes one after another, "intro_dancer_delays", how many updates into the dance each sets off, and
/// "burial_brood", where each of those that bury it starts ("x", "y"), the way it drifts ("heading", in turns of 256
/// from right through down) and the "effect" that shows it. "cannon_turns" lists, for each number its
/// "cannon_choice" draws ("from" which binary digit of a number drawn, and how many "digits"), the "cannon" that
/// fires, or none, and where its shot appears ("x", "y"). "scattered_drops" is the table of what it scatters when it
/// is gone, and "drop_scatter" where: a corner of the room ("x", "y") and, across and down, how many binary digits of
/// a number drawn are added and from which digit up. "dying_scatter" places the effects of its dying the same way,
/// from its own place. All its places are in the room's own pixels.
/// </remarks>
[ModOverridable]
public partial class Draygon : Boss, IDiesOfCurrent
{
    /// <inheritdoc/>
    public override DraygonValues Values => (DraygonValues)base.Values;

    /// <inheritdoc/>
    protected override DraygonValues NewValues() => new();

    /// <summary>The rectangle of each of its colliders by name, for each way it faces.</summary>
    private readonly Dictionary<Facing, Dictionary<string, PixelRect>> _boxes = [];
    /// <summary>The set of its pictures, by number, that each band of its health shows.</summary>
    private readonly HealthBands<int> _healthBands = new();

    /// <summary>For each number its choice of cannon can draw, the cannon that fires, empty for none, and where its shot appears.</summary>
    private readonly List<(string Cannon, PixelPosition From)> _cannonTurns = [];

    /// <summary>Which binary digits of a number drawn choose the cannon: the first of them, and how many.</summary>
    private (int From, int Digits) _cannonChoice;

    /// <summary>The last picture its body's timeline gave, which it goes on showing through steps with none.</summary>
    private string _shown = "";

    /// <summary>How far the pictures of its body and eye are moved from their place by a lash of its tail, in pixels.</summary>
    private Vector2I _bodyShift;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Draygon> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Draygon()
    {
        _phase = new StateMachine<Draygon>(this, new IntroDelay());
    }

    /// <summary>The way its swoop or its pass of goop goes across the chamber.</summary>
    private Facing _pass = Facing.Right;

    /// <summary>Where the room placed it, up and to the left of the chamber: where its swoops to the right begin.</summary>
    private PixelPosition _leftStart;

    /// <summary>The updates left before its brood dances, of a lash of its tail, or before it sinks away.</summary>
    private int _wait;

    /// <summary>Its speed across in a swoop or a pass of goop, signed.</summary>
    private Pixels _acrossSpeed;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _dance.Clear();
        _dance.AddRange(Values.IntroDance.Select(step => PixelOffset.FromWhole(step.X, step.Y)));
        _dancerDelays.Clear();
        _dancerDelays.AddRange(Values.IntroDancerDelays);
        _buriers.Clear();
        _buriers.AddRange(Values.BurialBrood.Select(one => new Burier(one.X, one.Y, one.Heading, one.Effect)));
        _boxes.Clear();
        foreach ((Facing way, Dictionary<string, Box> boxes) in new[] { (Facing.Left, Values.FacingColliders.Left), (Facing.Right, Values.FacingColliders.Right) })
        {
            _boxes[way] = boxes.ToDictionary(
                box => box.Key,
                box => new PixelRect(box.Value.Left, box.Value.Top, box.Value.Width, box.Value.Height),
                StringComparer.Ordinal);
        }

        _healthBands.Clear();
        foreach (int least in Values.HealthBands)
            _healthBands.Add(least, _healthBands.Count);
        if (_healthBands.Count == 0)
            throw new InvalidDataException("Draygon must be given at least one band of its health.");
        _cannonChoice = (Values.CannonChoice.From, Values.CannonChoice.Digits);
        _cannonTurns.Clear();
        _cannonTurns.AddRange(Values.CannonTurns.Select(turn => (turn.Cannon, PixelPosition.FromWhole(turn.X, turn.Y))));
        if (_cannonTurns.Count != 1 << _cannonChoice.Digits)
            throw new InvalidDataException("Draygon must be given a cannon's turn for every number its choice of cannon can draw.");
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        _dropScatter = Scatter.From(Values.DropScatter);
        _dyingScatter = Scatter.From(Values.DyingScatter);
    }

    /// <summary>Which band of its health it is in, from nothing up; its belly reddens from each to the next.</summary>
    protected virtual int HealthBand => _healthBands.At(Health.Current);

    /// <summary>A picture of its body or eye, in the colours of the health it has left.</summary>
    /// <param name="picture">The picture's path, which may hold "{health}".</param>
    /// <returns>The picture's path in those colours.</returns>
    protected virtual string Coloured(string picture) =>
        picture.Replace("{health}", "_health_" + HealthBand.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step)
    {
        // A step with no picture is a wait: it leaves the body as it was shown.
        if (step.Picture.Length > 0)
            _shown = step.Picture;
        return Coloured(_shown);
    }

    /// <summary>A place taken by chance: a corner and, added to it each way, some binary digits of a number drawn.</summary>
    /// <param name="scatter">The corner, and how many digits are added to it each way.</param>
    /// <returns>The place taken, as an offset in pixels.</returns>
    protected virtual PixelOffset Scattered(Scatter scatter) => scatter.Place(Random.Draw());

    /// <summary>
    /// Whether a hit can reach it: not from the moment it chases Samus until it lets her go or has flown off without
    /// her, a death begun meanwhile included, when her shots pass through it as her touch does; dying, it is hit still
    /// until its cry makes it intangible, and every such hit begins its death again (<see cref="BeginDeath"/>).
    /// </summary>
    /// <param name="side">The side the hit comes from.</param>
    public override bool IsHitBy(HitSide side) => !_intangible && !_passesThroughSamus && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        _wait = Values.IntroUpdates;
        _leftStart = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _quickening = Pixels.FromNumber(Values.SwoopQuickening);
        _eyeAim = Turns.PerTurn / 4;
        _eyeFollows = null;
        // It faces left until its first pass turns it, and its tail opens with a feint before it swings idly.
        Face(Facing.Left);
        PlayPart("Tail", "tail_fake_whip_left", restart: true);
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = base.ReactionTo(hit, part);
        return part.Name == "Belly" ? reaction : reaction.TakingNothing();
    }

    /// <summary>The shots and bombs that make its swoops steeper as they strike its eye.</summary>
    private static readonly HitKind[] Steepening =
        [new(HitKinds.Beam), new(HitKinds.Missile), new(HitKinds.SuperMissile), new(HitKinds.Bomb)];

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A shot or a bomb that strikes its eye while a hit can land on it makes its swoops steeper, up to a limit,
        // before and whatever its damage, as the cartridge's reactions to a shot's impact and a bomb's hit do. What
        // else strikes it, Samus's body as an attack, a power bomb, the grapple's shock through a cannon, leaves them.
        if (part.Name == "Belly" && !IsSafeFromHits && hit.CarriesAny(Steepening))
        {
            Pixels steeper = _quickening + Pixels.FromNumber(Values.SwoopQuickeningPerHit);
            if (steeper < Pixels.FromNumber(Values.SwoopQuickeningLimit))
                _quickening = steeper;
        }

        return base.TakeHit(hit, part);
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        BeginDeath();
        return false;
    }

    /// <summary>
    /// Touches Samus. A touch that reaches her, as one does while she is not safe from an earlier hurt, begins its
    /// death again once its health is gone, as a hit does.
    /// </summary>
    /// <param name="part">Its collider that touches her; its belly's hitbox does nothing to her.</param>
    protected override void Touch(Collider part)
    {
        // Her touch on its belly is met before its shell and does nothing, as the cartridge's eye box answers a touch.
        if (_intangible || _passesThroughSamus || part.Name == BellyTouch)
            return;
        bool reaches = !Room.Player.IsInvincible;
        base.Touch(part);
        if (reaches && Health.IsEmpty)
            BeginDeath();
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (Cue.Of(cue) is { Name: "dying_effect" } dying)
        {
            LeaveEffect(dying[1], Position + Scattered(_dyingScatter));
            return;
        }

        if (EyeFollowsFrom(cue))
            return;

        switch (cue)
        {
            case "goop":
                break;
            case "intangible":
                _intangible = true;
                return;
            case "paralyse":
                // Its tail and arms stop where they are, and stay as they were shown.
                StopPart("Tail");
                StopPart("Arms");
                return;
            default:
                throw new InvalidOperationException($"Draygon's body gives the cue \"{cue}\", which it does not know.");
        }

        // With no place free for a goop, none leaves and no number is drawn to spread it.
        if (!Room.HasFreePlace)
            return;

        // A goop leaves from by its tail, somewhere between straight down and straight ahead.
        PixelPosition from = PixelPosition.FromWhole(
            Position.X.Whole + (_pass == Facing.Right ? Values.GoopFromRight.X : Values.GoopFromLeft.X),
            Position.Y.Whole + (_pass == Facing.Right ? Values.GoopFromRight.Y : Values.GoopFromLeft.Y));
        // As the cartridge counts an angle: none right, a quarter turn up.
        int scatter = Random.Draw().Part(0, 6);
        int angle = (_pass == Facing.Right ? 3 * Turns.PerTurn / 4 : Turns.PerTurn / 2) + scatter;
        Fire("goop", from, CartridgeAngles.VelocityAlong(angle, WholePixels(Shot("goop").Speed)));
    }

    /// <summary>Whether its wall cannons fire during what it is doing now.</summary>
    protected virtual bool CannonsFire => _phase.Current switch
    {
        IntroDelay or IntroDance or SwoopSetupRight or SwoopSetupLeft or SwoopDown or
            SwoopApex or SwoopUp or GoopApproach or TryGrab or FlyUp => true,
        GoopSetup or GoopSpit => _pass == Facing.Right,
        _ => false,
    };

    /// <summary>Whether its breath bubbles up during what it is doing now.</summary>
    protected virtual bool Breathes => _phase.Current switch
    {
        SwoopDown or GoopApproach or GoopRecovery => true,
        SwoopUp => _pass == Facing.Left,
        _ => false,
    };

    /// <inheritdoc/>
    protected override void Behave()
    {
        long clock = Room.Clock.Updates;
        if (CannonsFire && clock % Values.CannonEvery == 0)
        {
            // One of its cannons, or none, picked by chance, fires at Samus if it is still whole.
            (string turn, PixelPosition from) = _cannonTurns[Random.Draw().Part(_cannonChoice.From, _cannonChoice.Digits)];
            if (turn.Length > 0)
                GroupMembers.OfType<DraygonCannon>().FirstOrDefault(cannon => cannon.Which == turn)?.FireAtSamusFrom(from);
        }

        if (Breathes && Updates % Values.BreathEvery == 0 && Values.BubbleEffect.Length > 0)
            LeaveEffect(Values.BubbleEffect, Position + PixelOffset.FromWhole(Values.BreathOffset.X, Values.BreathOffset.Y));

        _phase.Step();
    }

    /// <summary>What follows the step of a stage that does not end the update: its eye, its parts and its body's place.</summary>
    protected virtual void ShowAfterStage()
    {
        if (_eyeFollows is { } side)
            LookAt(Room.Player, side);
        StepParts();
        ShiftBody();
    }

    /// <summary>Whether its pass has carried it out of the chamber.</summary>
    /// <returns>True once it is out of the chamber on the side it was flying to.</returns>
    protected virtual bool HasLeftArena() => _pass == Facing.Right ? Position.X.Whole >= Values.RightSideDistance : Position.X.Whole < Values.LeftSideX;

    /// <summary>
    /// Puts it at a place by whole pixels, as the cartridge writes its place. The part of a pixel it lay at, across
    /// and down, stays: what its last move along a bearing left it, which goes on into the moves after.
    /// </summary>
    /// <param name="x">How far across the room, in whole pixels.</param>
    /// <param name="y">How far down the room, in whole pixels.</param>
    protected virtual void PutAt(int x, int y) => Position = new PixelPosition(Position.X.WithWhole(x), Position.Y.WithWhole(y));

    /// <summary>Moves it straight toward a place at a speed.</summary>
    /// <param name="target">The place, whose whole pixels alone are aimed at.</param>
    /// <param name="speed">How many pixels it moves this update.</param>
    protected virtual void MoveToward(PixelPosition target, int speed)
    {
        Drift(CartridgeAngles.AimAngle(target.X.Whole - Position.X.Whole, target.Y.Whole - Position.Y.Whole), speed);
    }

    /// <summary>Moves it along a bearing, as the cartridge counts an angle, at a whole number of pixels an update.</summary>
    /// <param name="bearing">The bearing: none right, a quarter turn up.</param>
    /// <param name="speed">How many pixels it moves this update.</param>
    protected virtual void Drift(int bearing, int speed) => Position += CartridgeAngles.VelocityAlong(bearing, speed).OverOneUpdate;

    /// <summary>A speed that is a whole number of pixels, as the cartridge splits one along an angle.</summary>
    /// <param name="speed">The speed; one with a part of a pixel throws.</param>
    /// <returns>The speed's whole pixels.</returns>
    protected virtual int WholePixels(Pixels speed) => speed.Fraction == 0
        ? speed.Whole
        : throw new InvalidOperationException($"Draygon's shot speed {speed} is not a whole number of pixels.");

    /// <summary>Where its mouth is.</summary>
    protected virtual PixelPosition Mouth => Position + PixelOffset.FromWhole(Facing == Facing.Right ? Values.MouthOffset.X : -Values.MouthOffset.X, Values.MouthOffset.Y);

    /// <summary>
    /// Hurt, by the current or by anything else, it takes the current's harm on every eighth update of its own while
    /// Samus's grapple beam is on a live wire, as the cartridge deals the shock in its hurt's own behaviour.
    /// </summary>
    protected override void WhileHurt()
    {
        if (Room.Player is not IGrapples { LineHolds: true } || Updates % Values.GrappleShockEvery != 0)
            return;
        Health.Take(Math.Min(Values.GrappleShockDamage, Health.Current));
        if (!Health.IsEmpty)
            return;
        DiedOfCurrent = true;
        BeginDeath();
    }

    /// <summary>Whether the current of a live wire, through Samus's grapple beam, emptied its health.</summary>
    public virtual bool DiedOfCurrent { get; protected set; }

    /// <summary>The ways its eye looks, clockwise from up, each the middle of its quarter of the turn.</summary>
    private static readonly string[] EyeWays = ["up", "right", "down", "left"];

    /// <summary>
    /// Turns it to face a way, and starts its body, eye, tail and arms over on their timelines for that way: its body's
    /// first step sets its eye following Samus, and its eye blinks until her aim from it changes.
    /// </summary>
    /// <param name="way">The way it turns to, which may be the way it faces already.</param>
    protected virtual void Face(Facing way)
    {
        Facing = way;
        // Its belly and its shell lie where the way it faces puts them.
        foreach (Collider collider in EntityNode.CollidersOf(this))
        {
            collider.Rect = _boxes[way].TryGetValue(collider.Name.ToString(), out PixelRect box)
                ? box
                : throw new InvalidOperationException($"Draygon's data gives its collider \"{collider.Name}\" no place when it faces {way}.");
        }

        string side = way.Word();
        Play($"body_{side}", restart: true);
        PlayPart("Eye", $"eye_idle_{side}", restart: true);
        PlayPart("Tail", $"tail_{side}", restart: true);
        PlayPart("Arms", $"arms_{side}", restart: true);
    }

    /// <summary>A lash cut short leaves its body where it belongs.</summary>
    protected override void OnPartPlayed(string part, string timeline)
    {
        if (part == "Tail")
            _bodyShift = Vector2I.Zero;
    }

    /// <summary>Acts on a cue of one of its parts.</summary>
    protected override void OnPartCue(string part, string cue)
    {
        // Its eye's blink ends with its eye set following Samus.
        if (EyeFollowsFrom(cue))
            return;
        if (cue == "whip_hit")
        {
            // Its tail lands: Samus is hurt where she hangs, the room shakes, and its swoops lose their edge.
            _quickening = Pixels.FromNumber(Values.SwoopQuickening);
            Room.Player.Sap(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Source = this });
            Room.Shake(Values.WhipShakeStrength, Values.WhipShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
            if (Values.DustEffect.Length > 0)
                LeaveEffect(Values.DustEffect, Room.Player.Position + PixelOffset.FromWhole(Values.WhipDustOffset.X, Values.WhipDustOffset.Y));
        }
        else if (cue == "release")
        {
            _phase.ChangeTo(new Release());
        }
        else if (Cue.Of(cue) is { Name: "shift" } by)
        {
            _bodyShift = new Vector2I(by.Whole(1), by.Whole(2));
        }
        else
        {
            throw new InvalidOperationException($"Draygon's part \"{part}\" gives the cue \"{cue}\", which it does not know.");
        }
    }

    /// <summary>
    /// Every part of it is shown in the colours of the health it has left, and tinted as its body is; its hurt flash's
    /// colours are shown on each part by the flash. Its parts are shown after all their cues, so that a lash's shift
    /// moves the body and eye in the same update.
    /// </summary>
    protected override void ShowPartOn(ActorVisual visual, string part, TimelineStep step)
    {
        visual.Show(step with { Picture = Coloured(step.Picture) });
        if (Visual is { } body)
            visual.Tint(body.Modulate);
    }

    /// <summary>Puts its body and eye where a lash of its tail has shifted them.</summary>
    protected virtual void ShiftBody()
    {
        foreach (string layer in new[] { "Visual", "Eye" })
        {
            if (GetNodeOrNull<ActorVisual>(layer) is { } shifted)
                shifted.Position = _bodyShift;
        }
    }
}
