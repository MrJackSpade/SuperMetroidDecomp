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
public partial class Draygon : Boss
{
    /// <inheritdoc/>
    public override DraygonValues Values => (DraygonValues)base.Values;

    /// <inheritdoc/>
    protected override DraygonValues NewValues() => new();

    /// <summary>One of its brood that comes to bury it.</summary>
    /// <param name="X">How far across the room it starts, in pixels.</param>
    /// <param name="Y">How far down the room it starts, in pixels.</param>
    /// <param name="Heading">The way it drifts, a pixel an update, in turns of 256 from right through down.</param>
    /// <param name="Effect">The effect that shows it, by the data file of its timeline.</param>
    protected internal sealed record Burier(int X, int Y, int Heading, string Effect);

    /// <summary>The steps of its brood's dance, one an update, which each dancer takes in turn from where it waits.</summary>
    private readonly List<PixelOffset> _dance = [];

    /// <summary>How many updates into the dance each dancer sets off, one for each dancer there is.</summary>
    private readonly List<int> _dancerDelays = [];

    /// <summary>Those of its brood that come to bury it, as its data gives them.</summary>
    private readonly List<Burier> _buriers = [];

    /// <summary>The dancers still in the room, each with when it sets off and the number of the step it takes next.</summary>
    private readonly List<(Effect Sprite, int Delay, int Step)> _dancers = [];

    /// <summary>Its brood come to bury it, each with how far it drifts an update; empty until it lies on the floor.</summary>
    private readonly List<(Effect Sprite, PixelOffset Drift)> _burying = [];

    /// <summary>The heights in the room its swoops go through, in pixels, from the swim line up: worked out anew before each swoop to the right.</summary>
    private readonly List<int> _swoopHeights = [];

    /// <summary>The rectangle of each of its colliders by name, for each way it faces.</summary>
    private readonly Dictionary<Facing, Dictionary<string, PixelRect>> _boxes = [];
    /// <summary>The set of its pictures, by number, that each band of its health shows.</summary>
    private readonly HealthBands<int> _healthBands = new();

    /// <summary>For each number its choice of cannon can draw, the cannon that fires, empty for none, and where its shot appears.</summary>
    private readonly List<(string Cannon, PixelPosition From)> _cannonTurns = [];

    /// <summary>Which binary digits of a number drawn choose the cannon: the first of them, and how many.</summary>
    private (int From, int Digits) _cannonChoice;

    /// <summary>What it scatters once it has sunk away.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;
    /// <summary>Where about it its drops are scattered, and where about it the blasts of its death are.</summary>
    private Scatter _dropScatter, _dyingScatter;

    /// <summary>The last picture its body's timeline gave, which it goes on showing through steps with none.</summary>
    private string _shown = "";

    /// <summary>How far the pictures of its body and eye are moved from their place by a lash of its tail, in pixels.</summary>
    private Vector2I _bodyShift;

    /// <summary>Whether its dying cry has put it out of reach of every hit and touch.</summary>
    private bool _intangible;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Draygon> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Draygon()
    {
        _phase = new StateMachine<Draygon>(this, new IntroDelay());
    }

    /// <summary>The swoop it sets up once the pass of goop under way has left the chamber.</summary>
    private bool _swoopsRightAfterGoop;

    /// <summary>The way its swoop or its pass of goop goes across the chamber.</summary>
    private Facing _pass = Facing.Right;

    /// <summary>Where the room placed it, up and to the left of the chamber: where its swoops to the right begin.</summary>
    private PixelPosition _leftStart;

    /// <summary>The updates left before its brood dances, of a lash of its tail, or before it sinks away.</summary>
    private int _wait;

    /// <summary>How many updates its brood has danced.</summary>
    private int _danced;

    /// <summary>The place in <see cref="_swoopHeights"/> its swoop is at, counted down on its way down and up again on its way up.</summary>
    private int _swoopLeft;

    /// <summary>The height it was at as its swoop to the right was worked out, in pixels, which both ways' swoops begin at.</summary>
    private int _swoopStartY;

    /// <summary>Its speed across in a swoop or a pass of goop, signed.</summary>
    private Pixels _acrossSpeed;

    /// <summary>How much speed down a swoop gains each update: more for each hit to its eye, and back to its least as its tail lands.</summary>
    private Pixels _quickening;

    /// <summary>How many spits are left in this pass of goop, counted down before each: as it comes to none the spitting is over in its place.</summary>
    private int _goopsLeft;

    /// <summary>How far its bobbing about the swim line has turned, as an angle.</summary>
    private int _goopAngle;

    /// <summary>Whether it has Samus in its claws.</summary>
    private bool _holds;

    /// <summary>The grip it holds Samus in, from its grab until she breaks free or it lets her go; none while it holds her not.</summary>
    private Grip? _grip;

    /// <summary>Whether its touch and her shots pass each other by, from its chase after her until it has let her go or flown off.</summary>
    private bool _passesThroughSamus;

    /// <summary>The name of its hitbox that is its belly met by Samus's touch.</summary>
    private const string BellyTouch = "BellyTouch";

    /// <summary>How far across its spiral reaches from the chamber's middle, which grows as it winds.</summary>
    private Pixels _spiralRadius;

    /// <summary>How far round its spiral it is, as an angle.</summary>
    private int _spiralAngle;

    /// <summary>How far it turns along its spiral each update, in 256ths of an angle's step, which slowly lessens.</summary>
    private int _spiralTurn;

    /// <summary>The height in the room its spiral winds about, which rises as it winds.</summary>
    private Pixels _spiralY;

    /// <summary>The aim its eye last looked along, the cartridge's angle: straight up before its first look.</summary>
    private int _eyeAim;

    /// <summary>
    /// The side its eye looks out to as it follows Samus, which its timelines name; null while it does not follow her,
    /// before its body's first step and once it is dying.
    /// </summary>
    private Facing? _eyeFollows;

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
        const string dyingEffect = "dying_effect:";
        if (cue.StartsWith(dyingEffect, StringComparison.Ordinal))
        {
            LeaveEffect(cue[dyingEffect.Length..], Position + Scattered(_dyingScatter));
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
        PixelPosition from = PixelPosition.FromWhole(Position.X.Whole + (_pass == Facing.Right ? 24 : -28), Position.Y.Whole - 16);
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
        if (CannonsFire && clock % 64 == 0)
        {
            // One of its cannons, or none, picked by chance, fires at Samus if it is still whole.
            (string turn, PixelPosition from) = _cannonTurns[Random.Draw().Part(_cannonChoice.From, _cannonChoice.Digits)];
            if (turn.Length > 0)
                GroupMembers.OfType<DraygonCannon>().FirstOrDefault(cannon => cannon.Which == turn)?.FireAtSamusFrom(from);
        }

        if (Breathes && Updates % 128 == 0 && Values.BubbleEffect.Length > 0)
            LeaveEffect(Values.BubbleEffect, Position + PixelOffset.FromWhole(-16, -16));

        _phase.Step();
    }

    /// <summary>It waits out of sight, its brood waiting to dance.</summary>
    private sealed class IntroDelay : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._wait == draygon.Values.IntroUpdates)
            {
                // Its brood waits at the left of the swim line until each sets off. They are creatures, and glow
                // faintly as every enemy does (#4601).
                foreach (int delay in draygon._dancerDelays)
                {
                    Effect dancer = draygon.LeaveEffect(draygon.Values.DancerEffect, PixelPosition.FromWhole(16, draygon.Values.SwimLineY));
                    dancer.GlowFaintly(draygon.Room.Definition.EnemyGlow);
                    draygon._dancers.Add((dancer, delay, 0));
                }
            }

            // The delay is counted out over its updates, and the dance begins on the one after.
            if (draygon._wait > 0)
            {
                draygon._wait--;
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon._phase.ChangeTo(new IntroDance());
            draygon._danced = 0;
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Its brood dances.</summary>
    private sealed class IntroDance : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._danced >= draygon.Values.IntroDanceUpdates)
            {
                draygon._phase.ChangeTo(new SwoopSetupRight());
                draygon._pass = Facing.Right;
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.StepDancers();
            draygon._danced++;
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It works out a swoop from the left to the right.</summary>
    private sealed class SwoopSetupRight : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.BuildSwoop();
            draygon.SetSwoopSpeed(Math.Abs(samus.Position.X.Whole - draygon._leftStart.X.Whole), Facing.Right);
            draygon._swoopLeft = draygon._swoopHeights.Count;
            draygon._phase.ChangeTo(new SwoopDown());
            draygon.Face(Facing.Right);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It works out a swoop from the right back to the left.</summary>
    private sealed class SwoopSetupLeft : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.SetSwoopSpeed(Math.Abs(draygon._leftStart.X.Whole + draygon.Values.RightSideDistance - samus.Position.X.Whole), Facing.Left);
            draygon._swoopLeft = draygon._swoopHeights.Count;
            draygon._phase.ChangeTo(new SwoopDown());
            draygon.Face(Facing.Left);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swoops down to the swim line, across toward where Samus was as the swoop began.</summary>
    private sealed class SwoopDown : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._swoopLeft == 26)
                draygon.PlayPart("Arms", draygon._pass == Facing.Right ? "arms_reach_right" : "arms_reach_left");
            draygon.Position = new PixelPosition(draygon.Position.X, draygon.Position.Y.WithWhole(draygon.HeightAt(draygon._swoopLeft)));
            if (--draygon._swoopLeft == 0)
                draygon._phase.ChangeTo(new SwoopApex());
            else
                draygon.Position += new PixelOffset(draygon._acrossSpeed, Pixels.Zero);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It is at the bottom of its swoop, where its speed across is set anew for the way up.</summary>
    private sealed class SwoopApex : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.SetSwoopSpeed(draygon._pass == Facing.Right ? draygon.Values.RightSideDistance - draygon.Position.X.Whole : Math.Abs(draygon.Position.X.Whole - draygon._leftStart.X.Whole), draygon._pass);
            draygon._swoopLeft = 0;
            draygon._phase.ChangeTo(new SwoopUp());
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swoops up to the far side, at the end of which it swoops back or swims through spitting.</summary>
    private sealed class SwoopUp : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._swoopLeft == 26)
                draygon.PlayPart("Arms", draygon._pass == Facing.Right ? "arms_right" : "arms_left");
            draygon.Position = new PixelPosition(draygon.Position.X, draygon.Position.Y.WithWhole(draygon.HeightAt(draygon._swoopLeft)));
            if (++draygon._swoopLeft < draygon._swoopHeights.Count)
            {
                draygon.Position += new PixelOffset(draygon._acrossSpeed, Pixels.Zero);
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            // At the end of a pass it swoops back, or as likely swims through spitting goop.
            bool swoops = draygon.Random.Last.Part(0, 1) == 1;
            if (draygon._pass == Facing.Right)
            {
                draygon._pass = Facing.Left;
                draygon._phase.ChangeTo(swoops ? new SwoopSetupLeft() : new GoopSetup());
                draygon._swoopsRightAfterGoop = true;
            }
            else
            {
                draygon.PutAt(draygon._leftStart.X.Whole, swoops ? draygon._leftStart.Y.Whole : draygon.Position.Y.Whole);
                draygon._pass = Facing.Right;
                draygon._phase.ChangeTo(swoops ? new SwoopSetupRight() : new GoopSetup());
                draygon._swoopsRightAfterGoop = false;
            }

            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It is put beyond the chamber's side on the swim line, for a pass of goop.</summary>
    private sealed class GoopSetup : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.PutAt(draygon._pass == Facing.Right ? -80 : draygon._leftStart.X.Whole + draygon.Values.RightSideDistance, draygon.Values.SwimLineY);
            draygon._acrossSpeed = draygon._pass.Toward(Pixels.FromWhole(1));
            draygon._goopAngle = 0;
            draygon._phase.ChangeTo(new GoopApproach());
            draygon.Face(draygon._pass);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swims in until Samus is near enough to spit at.</summary>
    private sealed class GoopApproach : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (Math.Abs(draygon.Position.X.Whole - samus.Position.X.Whole) < draygon.Values.GoopRange)
            {
                draygon._phase.ChangeTo(new GoopSpit());
                draygon._goopsLeft = draygon.Values.GoopsPerPass;
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.SwimAlong();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It swims on, spitting goop now and then.</summary>
    private sealed class GoopSpit : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (samus.SpeedHalvings != 0)
            {
                draygon._phase.ChangeTo(new TryGrab());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            if (draygon.Random.Last.Part(0, 4) == 0)
            {
                if (--draygon._goopsLeft <= 0)
                {
                    draygon.EndGoopSpitting();
                    draygon.ShowAfterStage();
                    return draygon._phase.Current;
                }

                draygon.Play(draygon._pass == Facing.Right ? "fire_goop_right" : "fire_goop_left", restart: true);
            }

            draygon.SwimAlong();
            if (draygon.HasLeftArena())
                draygon.EndGoopSpitting();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It has done spitting and swims on out of the chamber.</summary>
    private sealed class GoopRecovery : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (draygon._pass == Facing.Left && samus.SpeedHalvings != 0)
            {
                draygon._phase.ChangeTo(new TryGrab());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.SwimAlong();
            if (!draygon.HasLeftArena())
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            draygon._phase.ChangeTo(draygon._swoopsRightAfterGoop ? new SwoopSetupRight() : new SwoopSetupLeft());
            draygon.PutAt(draygon._pass == Facing.Right ? 592 : -80, -80);
            draygon._pass = draygon._pass.Opposite();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It chases a Samus slowed by goop, to close its claws on her.</summary>
    private sealed class TryGrab : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (samus.SpeedHalvings == 0)
            {
                draygon._phase.ChangeTo(new FlyUp());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon._passesThroughSamus = true;
            int claw = draygon.Position.X.Whole + (draygon.Facing == Facing.Right ? 8 : -8);
            if (Math.Abs(claw - samus.Position.X.Whole) >= 8 || Math.Abs(draygon.Position.Y.Whole - samus.Position.Y.Whole) >= 8)
            {
                draygon.MoveToward(samus.Position, draygon.Values.ChaseSpeed);
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.PlayPart("Arms", draygon.Facing == Facing.Right ? "arms_grab_right" : "arms_grab_left");
            if (samus is IGrapples { LineIsOut: true })
            {
                // Her grapple beam, out as its claws close, wards it off.
                draygon._phase.ChangeTo(new RepelGrapple());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            samus.BeTurnedToFace(draygon.Facing);
            draygon._grip = new Grip(draygon.Values.EscapePresses);
            ((ICanBeSeized)samus).Seize(draygon._grip);
            draygon._holds = true;
            // A grab sets the whole pixels of the height its spiral winds about and leaves the part of a pixel the
            // fight's last spiral lifted it to, so that part decides on which updates this one rises a pixel.
            (draygon._spiralRadius, draygon._spiralAngle, draygon._spiralTurn, draygon._spiralY) = (Pixels.Zero, 3 * Turns.PerTurn / 4, 8 * 256, draygon._spiralY.WithWhole(384));
            draygon._phase.ChangeTo(new Carry());
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Her grapple beam was out as its claws closed, and wards it off.</summary>
    private sealed class RepelGrapple : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            // Her line drops her: on her next update it ends and stands her where she is, as the cartridge sets
            // the line to its dropped step as her line repels it.
            ((IGrapples)samus).DropFromLine();
            draygon._phase.ChangeTo(new Release());
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It carries her to the middle of the chamber.</summary>
    private sealed class Carry : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (draygon.TakesCurrent(samus))
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            if (Math.Abs(draygon.Position.X.Whole - 256) < 2 && Math.Abs(draygon.Position.Y.Whole - 384) < 2)
            {
                draygon._phase.ChangeTo(new Flail());
                draygon.Play(draygon.Facing == Facing.Right ? "roar_right" : "roar_left", restart: true);
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.MoveToward(PixelPosition.FromWhole(256, 384), draygon.Values.ChaseSpeed);
            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It winds upward with her in a widening spiral.</summary>
    private sealed class Flail : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (draygon.TakesCurrent(samus))
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            if (draygon.Random.Last.Part(0, 8) == 0)
            {
                draygon._phase.ChangeTo(new BeginTailWhip());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            // It winds upward in a widening spiral, four times as wide as it is tall.
            draygon.PutAt(
                256 + CartridgeAngles.CircleCosine(draygon._spiralAngle, draygon._spiralRadius.Whole).Whole,
                draygon._spiralY.Whole + CartridgeAngles.CircleSine(draygon._spiralAngle + Turns.PerTurn / 2, draygon._spiralRadius.Whole / 4).Whole);
            if (draygon.Updates % 8 == 0 && draygon.Values.FoamEffect.Length > 0)
                draygon.LeaveEffect(draygon.Values.FoamEffect, draygon.Mouth);
            draygon._spiralRadius += Pixels.FromNumber(0.125);
            if (draygon._spiralRadius.Whole >= 160)
            {
                draygon._phase.ChangeTo(new FinalWhips());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            // Its turning slows by a little each update; only whole steps of it count.
            draygon._spiralTurn--;
            draygon._spiralAngle = Turns.Wrap(draygon._spiralAngle + (draygon._spiralTurn >> 8));
            draygon._spiralY -= Pixels.FromNumber(0.25);
            if (draygon._spiralY.Whole < 64)
            {
                draygon._phase.ChangeTo(new FinalWhips());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It begins a lash of its tail in the midst of the spiral.</summary>
    private sealed class BeginTailWhip : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon._wait = 64;
            draygon._phase.ChangeTo(new TailWhip());
            draygon.StepTailWhip(samus);
            draygon.PlayPart("Tail", draygon.Facing == Facing.Right ? "tail_whip_right" : "tail_whip_left", restart: true);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It hangs where it is while its tail lashes her.</summary>
    private sealed class TailWhip : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.StepTailWhip(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>The spiral is over, and it begins its last lashes.</summary>
    private sealed class FinalWhips : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.PlayPart("Tail", draygon.Facing == Facing.Right ? "tail_final_whips_right" : "tail_final_whips_left", restart: true);
            draygon._phase.ChangeTo(new FinalWhipsWait());
            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It lashes her until its tail's timeline says to let her go.</summary>
    private sealed class FinalWhipsWait : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It lets her go.</summary>
    private sealed class Release : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.LetSamusGo();
            draygon._phase.ChangeTo(new FlyUp());
            draygon._passesThroughSamus = false;
            draygon.PlayPart("Tail", draygon.Facing == Facing.Right ? "tail_right" : "tail_left");
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It flies up out of the chamber, to begin its swoops again from the left.</summary>
    private sealed class FlyUp : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.Position -= PixelOffset.FromWhole(0, 4);
            if (draygon.Position.Y.Whole >= 0)
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            draygon._passesThroughSamus = false;
            draygon._phase.ChangeTo(new SwoopSetupRight());
            draygon._pass = Facing.Right;
            draygon.PutAt(draygon._leftStart.X.Whole, draygon._leftStart.Y.Whole);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Dead, it drifts to where it will lie.</summary>
    private sealed class Dying : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon.Updates % 16 == 0 && draygon.Values.FoamEffect.Length > 0)
                draygon.LeaveEffect(draygon.Values.FoamEffect, draygon.Mouth);
            // It drifts toward where it will lie, aiming by quarters of a block.
            draygon.Drift(CartridgeAngles.AimAngle(256 / 4 - draygon.Position.X.Whole / 4, 480 / 4 - draygon.Position.Y.Whole / 4), 1);
            if (Math.Abs(draygon.Position.X.Whole - 256) >= 4 || Math.Abs(draygon.Position.Y.Whole - 480) >= 4)
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            foreach (Burier one in draygon._buriers)
            {
                // Its heading is the way it drifts, from the right through down; the cartridge drifts it back along
                // the opposite heading, counted from the right through up.
                PixelOffset drift = -CartridgeAngles.VelocityAlong(Turns.PerTurn / 2 - one.Heading, 1).OverOneUpdate;
                draygon._burying.Add((draygon.LeaveEffect(one.Effect, PixelPosition.FromWhole(one.X, one.Y)), drift));
            }

            draygon._phase.ChangeTo(new DyingWait());
            draygon.AskVictoryMusic();
            draygon._wait = 416;
            draygon.Play("rest", restart: true);
            foreach (string part in new[] { "Tail", "Arms" })
            {
                draygon.StopPart(part);
                draygon.GetNodeOrNull<ActorVisual>(part)?.SetShown(false);
            }

            draygon.PlayPart("Eye", draygon.Facing == Facing.Right ? "eye_dead_right" : "eye_dead_left");
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It lies on the floor while its brood gathers over it.</summary>
    private sealed class DyingWait : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            long clock = draygon.Room.Clock.Updates;
            draygon.Smoke(clock);
            if (--draygon._wait <= 0)
                draygon._phase.ChangeTo(new DyingSink());
            else
                draygon.MoveBurialBrood();
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It sinks away into the floor, and is gone once it has.</summary>
    private sealed class DyingSink : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            long clock = draygon.Room.Clock.Updates;
            draygon.Smoke(clock);
            draygon.MoveBurialBrood();
            draygon.Position += PixelOffset.FromWhole(0, 1);
            if (draygon.Position.Y.Whole < 576)
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            for (int drop = 0; drop < draygon.Values.DeathDrops; drop++)
                draygon.Drop(draygon._scatteredDrops, PixelPosition.Origin + draygon.Scattered(draygon._dropScatter));

            foreach ((Effect sprite, _) in draygon._burying)
                draygon.Room.Remove(sprite);
            draygon._burying.Clear();
            draygon.Die();
            return draygon._phase.Current;
        }
    }

    /// <summary>What follows the step of a stage that does not end the update: its eye, its parts and its body's place.</summary>
    protected virtual void ShowAfterStage()
    {
        if (_eyeFollows is { } side)
            LookAt(Room.Player, side);
        StepParts();
        ShiftBody();
    }

    /// <summary>Moves each of its brood that has set off one step along the dance; one that has finished is gone.</summary>
    protected virtual void StepDancers()
    {
        for (int index = _dancers.Count - 1; index >= 0; index--)
        {
            (Effect sprite, int delay, int step) = _dancers[index];
            if (_danced < delay)
                continue;
            if (step >= _dance.Count)
            {
                Room.Remove(sprite);
                _dancers.RemoveAt(index);
                continue;
            }

            sprite.Position += _dance[step];
            _dancers[index] = (sprite, delay, step + 1);
        }
    }

    /// <summary>Moves the brood that buries it one update on their way.</summary>
    protected virtual void MoveBurialBrood()
    {
        foreach ((Effect sprite, PixelOffset drift) in _burying)
            sprite.Position += drift;
    }

    /// <summary>
    /// Works out the heights of a swoop: up from the swim line faster and faster, as far as the height it started the
    /// fight at. A swoop goes down through them and then back up.
    /// </summary>
    protected virtual void BuildSwoop()
    {
        _swoopHeights.Clear();
        _swoopStartY = Position.Y.Whole;
        int y = Values.SwimLineY;
        Pixels speed = Pixels.Zero;
        while (true)
        {
            speed += _quickening;
            int next = y - speed.Whole;
            if (next < _leftStart.Y.Whole)
                break;
            y = next;
            _swoopHeights.Add(next);
        }

        if (_swoopHeights.Count == 0)
            throw new InvalidOperationException("Draygon starts below its swim line and has no swoop to make.");
    }

    /// <summary>The height of a swoop at one of its places; the place past the last is the height the swoop began at.</summary>
    /// <param name="place">The place among <see cref="_swoopHeights"/>, counted from the swim line, or their number for the one past the last.</param>
    /// <returns>How far down the room it is, in pixels.</returns>
    protected virtual int HeightAt(int place) => place == _swoopHeights.Count ? _swoopStartY : _swoopHeights[place];

    /// <summary>Sets its speed across to cover a distance in the time half a swoop takes.</summary>
    /// <param name="distance">How far across it is to get in that time, in pixels, whichever way.</param>
    /// <param name="way">The way it goes, which its pass is then said to go.</param>
    protected virtual void SetSwoopSpeed(int distance, Facing way)
    {
        _acrossSpeed = way.Toward(Pixels.FromWhole(distance).Share(1, _swoopHeights.Count));
        _pass = way;
    }

    /// <summary>Swims one update along its goop pass, bobbing about the swim line: its height's whole pixels are set, its part of a pixel kept.</summary>
    protected virtual void SwimAlong()
    {
        Position = new PixelPosition(
            Position.X + _acrossSpeed,
            Position.Y.WithWhole(Values.SwimLineY + CartridgeAngles.CircleCosine(_goopAngle, 32).Whole));
        _goopAngle = Turns.Wrap(_goopAngle + 1);
    }

    /// <summary>Stops its spitting for this pass: it swims on out of the chamber.</summary>
    protected virtual void EndGoopSpitting()
    {
        PlayPart("Arms", _pass == Facing.Right ? "arms_right" : "arms_left");
        _phase.ChangeTo(new GoopRecovery());
    }

    /// <summary>Whether its pass has carried it out of the chamber.</summary>
    /// <returns>True once it is out of the chamber on the side it was flying to.</returns>
    protected virtual bool HasLeftArena() => _pass == Facing.Right ? Position.X.Whole >= Values.RightSideDistance : Position.X.Whole < -80;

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
    protected virtual PixelPosition Mouth => Position + PixelOffset.FromWhole(Facing == Facing.Right ? 32 : -32, -16);

    /// <summary>
    /// Keeps Samus in its claws. Once she has struggled free it lets her be and flies off, but only after it has put
    /// her in its claws once more: it sees that she is free as it carries her, so the first carry after she breaks
    /// free still drags her.
    /// </summary>
    /// <param name="samus">The player, put in its claws while it holds them and left alone otherwise.</param>
    protected virtual void CarrySamus(Player samus)
    {
        if (!_holds)
            return;

        // She is put there by whole pixels, and keeps the part of a pixel she lay at.
        samus.BeMovedTo(new PixelPosition(
            samus.Position.X.WithWhole(Position.X.Whole + (Facing == Facing.Right ? 8 : -8)), samus.Position.Y.WithWhole(Position.Y.Whole + 40)));

        // The view follows where he carries her by twelve pixels and one more at most. Whatever she does in his grip, a
        // crystal flash too, he carries her until she has broken free of it.
        ((ICanBeSeized)samus).CapViewAsHeld();
        if (_grip is not { IsBroken: true })
            return;
        (_holds, _grip) = (false, null);
        _phase.ChangeTo(new FlyUp());
    }

    /// <summary>Holds Samus through one update of a lash of its tail, and goes back to its spiral when the lash is over.</summary>
    /// <param name="samus">The player it holds, who may struggle free meanwhile.</param>
    protected virtual void StepTailWhip(Player samus)
    {
        CarrySamus(samus);
        if (_phase.Current is TailWhip && --_wait <= 0)
            _phase.ChangeTo(new Flail());
    }

    /// <summary>Lets Samus go, if it holds her: she stands, on the ground or not, as the cartridge lets her go.</summary>
    protected virtual void LetSamusGo()
    {
        if (!_holds)
            return;
        _holds = false;
        if (_grip is { } grip)
            ((ICanBeSeized)Room.Player).LetGoOf(grip);
        _grip = null;
    }

    /// <summary>
    /// While it carries Samus or winds upward with her and she has her grapple beam on a live wire, the current runs
    /// through it: it is made hurt, flashing as long as a shot makes it (its own flash and eight updates more, on the
    /// cartridge as here), and does nothing else on that update. The current's harm is done while it is hurt (<see cref="WhileHurt"/>). Returns whether that is so.
    /// </summary>
    /// <param name="samus">The player it holds, whose grapple's line is asked whether it holds onto something.</param>
    /// <returns>True on an update the current runs through it.</returns>
    protected virtual bool TakesCurrent(Player samus)
    {
        if (samus is not IGrapples { LineHolds: true })
            return false;
        BeHurtFor(HurtFlashUpdates);
        return true;
    }

    /// <summary>
    /// Hurt, by the current or by anything else, it takes the current's harm on every eighth update of its own while
    /// Samus's grapple beam is on a live wire, as the cartridge deals the shock in its hurt's own behaviour.
    /// </summary>
    protected override void WhileHurt()
    {
        if (Room.Player is not IGrapples { LineHolds: true } || Updates % 8 != 0)
            return;
        Health.Take(Math.Min(Values.GrappleShockDamage, Health.Current));
        if (Health.IsEmpty)
            BeginDeath();
    }

    /// <summary>
    /// Lets Samus go as its death does, whether it holds her or not: the cartridge's release stands her up wherever
    /// she is and whatever she was doing, a shinespark among it, with no speed left but her dash's.
    /// </summary>
    protected virtual void StandSamusUp()
    {
        _holds = false;
        Player samus = Room.Player;
        samus.ComeToRest();
        samus.BeStopped();

        // The cartridge's release only sets her standing pose and its size, with no room felt for and no move: balled
        // under a low ceiling, she stands into it.
        samus.TakeFormOutright(Player.Standing, atOnce: true);

        ((ICanBeSeized)samus).BeReleased();

        // It stands her in the plain standing pose: whatever she aimed at is let go.
        samus.LetAimGo();
    }

    /// <summary>
    /// Starts its death: it lets Samus go and drifts down to where it will lie. A touch or hit on it with its health
    /// gone starts it over, however long it has been dying, until its cry makes it intangible. It has her grapple
    /// line drop her too, whether a line is out or none, as the cartridge's does: on her next update she is stood
    /// where she then is, so one its letting go left falling stands in the air once more and falls again from rest.
    /// </summary>
    protected virtual void BeginDeath()
    {
        StandSamusUp();
        ((IGrapples)Room.Player).DropFromLine();
        Play(Facing == Facing.Right ? "dying_right" : "dying_left", restart: true);
        PlayPart("Eye", Facing == Facing.Right ? "eye_dying_right" : "eye_dying_left", restart: true);
        _eyeFollows = null;
        _phase.ChangeTo(new Dying());
    }

    /// <summary>Leaves smoke over where it lies, at random places, every eighth update.</summary>
    /// <param name="clock">The session's count of updates, by which every eighth is told.</param>
    protected virtual void Smoke(long clock)
    {
        if (clock % 8 != 0 || Values.SmokeEffect.Length == 0)
            return;
        RandomDraw draw = Random.Draw();
        LeaveEffect(Values.SmokeEffect, PixelPosition.FromWhole(192 + draw.Part(0, 7), 400 + draw.Part(8, 6)));
    }

    /// <summary>
    /// Turns its eye toward Samus, looking out to <paramref name="side"/>: the cartridge's aim from its eye to her,
    /// between whole pixels. Only when that aim changes does the eye start over on a look, the one of up, right, down
    /// and left nearest the aim, an aim halfway between two taking the later clockwise; until then it goes on with what
    /// it shows, its blink among them.
    /// </summary>
    /// <param name="samus">The player it watches.</param>
    /// <param name="side">The side its eye looks out to, which says where the eye is and which of its looks are shown.</param>
    protected virtual void LookAt(Player samus, Facing side)
    {
        PixelPosition gaze = Position + PixelOffset.FromWhole(side == Facing.Right ? 24 : -24, -32);
        // Bubbles rise from by its eye all the while it watches her: one of the enemies' shots on the cartridge, which
        // holds one of the room's places while it rises and is not made with none free. It is of the cartridge's kind
        // for dust and explosions, which is gone as soon as it lies outside the view its enemies count: one breathed
        // while the eye is off the screen's edge holds its place for no time at all.
        if (Updates % 128 == 0 && Values.EyeBubbleEffect.Length > 0)
        {
            Compatibility.EnemyEffects.Leave(Room, Values.EyeBubbleEffect, gaze);
        }
        int aim = CartridgeAngles.AimAngle(samus.Position.X.Whole - gaze.X.Whole, samus.Position.Y.Whole - gaze.Y.Whole);
        if (aim == _eyeAim)
            return;
        _eyeAim = aim;
        int clockwiseFromUp = Turns.Wrap(Turns.PerTurn / 4 - aim + Turns.PerTurn / 8);
        string way = EyeWays[clockwiseFromUp / (Turns.PerTurn / 4)];
        PlayPart("Eye", $"eye_{side.Word()}_looking_{way}", restart: true);
    }

    /// <summary>
    /// Acts on a cue "track_eye:" with a side, which sets its eye following Samus looking out to that side: its body's
    /// as it turns, and always the left as its eye's blink ends, whichever way it faces, as on the cartridge. Returns
    /// whether the cue was one.
    /// </summary>
    /// <param name="cue">Any cue of its body's timelines or its parts'.</param>
    /// <returns>True for a cue that was one of those, which is acted on.</returns>
    protected virtual bool EyeFollowsFrom(string cue)
    {
        const string follows = "track_eye:";
        if (!cue.StartsWith(follows, StringComparison.Ordinal))
            return false;
        _eyeFollows = cue[follows.Length..] switch
        {
            "left" => Facing.Left,
            "right" => Facing.Right,
            var other => throw new InvalidOperationException($"Draygon's cue \"{cue}\" names the side \"{other}\", which is neither left nor right."),
        };
        return true;
    }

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
            Room.Shake(Values.WhipShakeStrength, 32, ShakeWay.Down, ShakeReach.Tiles);
            if (Values.DustEffect.Length > 0)
                LeaveEffect(Values.DustEffect, Room.Player.Position + PixelOffset.FromWhole(0, 16));
        }
        else if (cue == "release")
        {
            _phase.ChangeTo(new Release());
        }
        else if (cue.StartsWith("shift:", StringComparison.Ordinal))
        {
            Cue by = Cue.Of(cue);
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
