using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Beetom: a small leech. Far from Samus it idles, crawls and hops about by chance; near her it lunges. One that
/// reaches her clings on and saps her energy, riding with her until she has shaken it off by changing what she holds
/// down often enough, or has frozen it. She keeps full control all the while.
/// </summary>
/// <remarks>
/// Its timelines are "crawling_left" and "crawling_right", "hop_left" and "hop_right", and "draining_left" and
/// "draining_right". Its leaps follow the speed curve its data names.
/// </remarks>
[ModOverridable]
public partial class Beetom : Enemy
{
    /// <inheritdoc/>
    public override BeetomValues Values => (BeetomValues)base.Values;

    /// <inheritdoc/>
    protected override BeetomValues NewValues() => new();

    // The stages whose names begin with "Start" each take an update of their own, as the cartridge's do.
    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It tells whether Samus is near enough to lunge at.</summary>
        Deciding,

        /// <summary>She is not: it picks what to do by chance.</summary>
        ChoosingFarAway,

        /// <summary>It begins to idle.</summary>
        StartIdling,

        /// <summary>It begins to crawl the way it is heading.</summary>
        StartCrawling,

        /// <summary>It begins a short hop.</summary>
        StartShortHop,

        /// <summary>It begins a long hop.</summary>
        StartLongHop,

        /// <summary>It turns to Samus and begins to lunge.</summary>
        StartLunge,

        /// <summary>It has reached her and takes hold.</summary>
        StartClinging,

        /// <summary>It lets go of whatever it was at, and begins to drop.</summary>
        StartDropping,

        /// <summary>Shaken off, it begins to be flung.</summary>
        StartFlung,

        /// <summary>It stays where it is for a while.</summary>
        Idling,

        /// <summary>It crawls along the floor.</summary>
        Crawling,

        /// <summary>It rises in a short hop.</summary>
        ShortHopRising,

        /// <summary>It falls in one.</summary>
        ShortHopFalling,

        /// <summary>It rises in a long hop.</summary>
        LongHopRising,

        /// <summary>It falls in one.</summary>
        LongHopFalling,

        /// <summary>It rises in a lunge.</summary>
        LungeRising,

        /// <summary>It falls in one.</summary>
        LungeFalling,

        /// <summary>It rides on Samus and saps her energy.</summary>
        Clinging,

        /// <summary>It drops straight down until it lands, then crawls.</summary>
        Dropping,

        /// <summary>Shaken off, it falls backward until it lands or meets a wall.</summary>
        Flung,
    }

    /// <summary>What <see cref="Curve"/> gives; null until it is in a room.</summary>
    private SpeedCurve? _curve;

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>The way it crawls or leaps, which may not be the way it faces.</summary>
    private Facing _heading;

    /// <summary>The updates it goes on idling or crawling.</summary>
    private Countdown _wait;

    /// <summary>How far along the speed curve its leap or fall is, in the curve's parts of a mark.</summary>
    private int _place;

    /// <summary>How many more times Samus must change what she holds down to shake it off.</summary>
    private int _shakesLeft;

    /// <summary>Whether it has hold of her: its next touch is then no fresh taking hold.</summary>
    private bool _clings;

    /// <summary>Her struggle against it, counted from what was held as it came into the room; null before it did.</summary>
    private Schemes.HeldTogether.Struggle? _struggle;

    /// <summary>
    /// The way the Beetom whose place it takes last faced; null for the first of its place, which faces left. The
    /// cartridge's setup does not write a Beetom's facing, so a new one touched before it first moves clings facing
    /// as the last one did.
    /// </summary>
    private Facing? _facingLeftToIt;

    /// <inheritdoc/>
    protected override void OnReplacedBy(Enemy replacement) => ((Beetom)replacement)._facingLeftToIt = Facing;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        Facing = _facingLeftToIt ?? Facing.Left;
        _shakesLeft = Values.ShakeOffCount;
        _struggle = Room.Session.Service<Schemes.SamusSchemes>().Held(Room.Session).Begin();
        Random.Restart(23);
        Play(TowardPlayer == Facing.Left ? "crawling_left" : "crawling_right");
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Deciding:
                _doing = PlayerWithinAcross(Values.LungeDistance) ? Doing.StartLunge : Doing.ChoosingFarAway;
                return;

            case Doing.ChoosingFarAway:
                ChooseFarAway();
                return;

            case Doing.StartIdling:
                _wait = Countdown.Of(Values.IdleUpdates);
                _doing = Doing.Idling;
                return;

            case Doing.StartCrawling:
                _doing = Doing.Crawling;
                Play(_heading == Facing.Left ? "crawling_left" : "crawling_right", restart: true);
                return;

            case Doing.StartShortHop:
                StartLeap(Doing.ShortHopRising, Values.ShortHopHeight, Values.ShortHopMarks);
                return;

            case Doing.StartLongHop:
                StartLeap(Doing.LongHopRising, Values.LongHopHeight, Values.LongHopMarks);
                return;

            case Doing.StartLunge:
                _heading = TowardPlayer;
                Facing = _heading;
                StartLeap(Doing.LungeRising, Values.LungeHeight, Values.LungeAimMarks);
                return;

            case Doing.StartClinging:
                Play(_heading == Facing.Left ? "draining_left" : "draining_right", restart: true);
                _doing = Doing.Clinging;
                return;

            case Doing.StartDropping:
                Play(Facing == Facing.Right ? "crawling_right" : "crawling_left", restart: true);
                _doing = Doing.Dropping;
                return;

            case Doing.StartFlung:
                _place = 0;
                _doing = Doing.Flung;
                return;

            case Doing.Idling:
                _wait = _wait.Stepped();
                if (_wait.IsOver)
                    _doing = Doing.Deciding;
                return;

            case Doing.Crawling:
                Crawl();
                return;

            case Doing.ShortHopRising:
                Rise(Values.ShortHopMarks, Doing.ShortHopFalling);
                LeapAcross(Values.HopSpeed);
                return;

            case Doing.ShortHopFalling:
                Fall(Values.ShortHopMarks);
                LeapAcross(Values.HopSpeed);
                return;

            case Doing.LongHopRising:
                Rise(Values.LongHopMarks, Doing.LongHopFalling);
                LeapAcross(Values.HopSpeed);
                return;

            case Doing.LongHopFalling:
                Fall(Values.LongHopMarks);
                LeapAcross(Values.HopSpeed);
                return;

            case Doing.LungeRising:
                Rise(Values.LungeRisingMarks, Doing.LungeFalling);
                LeapAcross(Values.LungeSpeed);
                return;

            case Doing.LungeFalling:
                Fall(Values.LungeFallingMarks);
                LeapAcross(Values.LungeSpeed);
                return;

            case Doing.Clinging:
                Cling();
                return;

            case Doing.Dropping:
                if (!MoveDownBy(Pixels.FromNumber(Values.DropSpeed)).Blocked)
                    return;
                _heading = Facing;
                _doing = Doing.StartCrawling;
                return;

            case Doing.Flung:
                if (MoveDownBy(Curve.SpeedAt(_place)).Blocked)
                    _doing = Doing.Deciding;
                else
                    SpeedUpFall(Values.FlungMarks);
                if (!MoveAcrossBy(Facing.Opposite().Toward(Pixels.FromNumber(Values.FlungSpeed))).Blocked)
                    return;
                Facing = Facing.Opposite();
                _doing = Doing.StartDropping;
                return;

            default:
                throw new InvalidOperationException($"Undefined Beetom stage {_doing}.");
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // As every enemy's touch on the cartridge, it meets a Samus still safe from her last hurt only while her body is
        // a weapon, and that meeting ends her safety.
        if (PlayerIsSafeFromBeingTaken())
            return;
        if (!_clings)
        {
            _heading = Facing;
            _doing = Doing.StartClinging;
            _clings = true;
            _shakesLeft = Values.ShakeOffCount;

            // Once it has latched on it stands in front of her, and goes on standing so after it is flung off.
            Standing = Standing.InFront;
        }

        // A power that makes Samus's body a weapon meets it as it would any enemy.
        if (Room.Player.BodyPowers.Any(power => power.IsActive))
        {
            base.Touch(part);
            Room.Player.BeInvincibleFor(0);
            return;
        }

        if (Feeding.SoundIsDue(Room, Values.FeedingSoundEvery, Values.FeedingSoundLeastEnergy))
            Sound(Values.FeedingSound);
        if (Updates % Values.BiteEvery == Values.BiteEvery - 1)
            Room.Player.Sap(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Source = this });
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => Struck();

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part) => Struck();

    /// <inheritdoc/>
    protected override void OnStatusBegan(string status)
    {
        // Frozen while it clings, it drops; a hit that gives it a status lets go of her as any other hit does.
        if (status == Frozen && _doing == Doing.Clinging)
            _doing = Doing.StartDropping;
        Struck();
    }

    /// <summary>Answers anything that lands on it: its next touch counts as taking hold afresh.</summary>
    protected virtual void Struck() => _clings = false;

    /// <summary>Picks what to do far from Samus, by one fresh random number: idle, or a short or long hop either way.</summary>
    protected virtual void ChooseFarAway()
    {
        RandomDraw draw = Random.Draw();
        switch (draw.Part(0, 3))
        {
            case 0 or 1:
                _doing = Doing.StartIdling;
                break;
            case 2 or 4:
                (_doing, _heading) = (Doing.StartShortHop, Facing.Left);
                break;
            case 5:
                (_doing, _heading) = (Doing.StartShortHop, Facing.Right);
                break;
            case 6:
                (_doing, _heading) = (Doing.StartLongHop, Facing.Left);
                break;
            default:
                (_doing, _heading) = (Doing.StartLongHop, Facing.Right);
                break;
        }

        Facing = draw.Part(0, 1) == 1 ? Facing.Right : Facing.Left;
    }

    /// <summary>Starts a leap the way it is heading: one that climbs <paramref name="height"/> pixels.</summary>
    /// <param name="rising">What it is then doing: which leap it rises in.</param>
    /// <param name="height">How high it climbs, in pixels.</param>
    /// <param name="marks">How many marks an update the climb goes back along the curve, by which its start on it is found.</param>
    protected virtual void StartLeap(Doing rising, int height, int marks)
    {
        _place = Curve.PlaceForClimb(Pixels.FromWhole(height), marks * SpeedCurve.PartsPerMark);
        _doing = rising;
        Play(_heading == Facing.Left ? "hop_left" : "hop_right", restart: true);
    }

    /// <summary>Crawls one update the way it is heading, turning round at a ledge or a wall.</summary>
    protected virtual void Crawl()
    {
        _wait = _wait.Stepped();
        if (_wait.IsOver)
        {
            _wait = Countdown.Of(Values.CrawlUpdates);
            _doing = Doing.Deciding;
            return;
        }

        // It feels for floor a little ahead of itself, by a real move down: with none there, it turns back where it
        // was. What part of a pixel the move leaves it at stays.
        PixelOffset reach = PixelOffset.FromWhole(_heading == Facing.Left ? -Values.LedgeReach : Values.LedgeReach, 0);
        Position += reach;
        bool floorAhead = MoveDownBy(Pixels.FromWhole(1)).Blocked;
        Position -= reach;
        if (!floorAhead)
        {
            Position -= PixelOffset.FromWhole(0, 1);
            _heading = _heading.Opposite();
            _doing = Doing.StartCrawling;
            return;
        }

        if (!MoveAcrossBy(_heading.Toward(Pixels.FromNumber(Values.CrawlSpeed))).Blocked)
            return;
        _heading = _heading.Opposite();
        _doing = Doing.StartCrawling;
    }

    /// <summary>Rises one update of a leap; a ceiling drops it, and the top of the leap turns it to falling.</summary>
    /// <param name="marks">How many of the curve's marks slower it rises each update.</param>
    /// <param name="falling">What it does from the leap's top on.</param>
    protected virtual void Rise(int marks, Doing falling)
    {
        if (MoveDownBy(-Curve.SpeedAt(_place)).Blocked)
        {
            _doing = Doing.StartDropping;
            return;
        }

        _place -= marks * SpeedCurve.PartsPerMark;
        if (_place >= 0)
            return;
        _place = 0;
        _doing = falling;
    }

    /// <summary>Falls one update of a leap; the floor sets it deciding again.</summary>
    /// <param name="marks">How many of the curve's marks faster it falls each update.</param>
    protected virtual void Fall(int marks)
    {
        if (MoveDownBy(Curve.SpeedAt(_place)).Blocked)
        {
            _doing = Doing.Deciding;
            return;
        }

        SpeedUpFall(marks);
    }

    /// <summary>Moves a fall on along the curve, as far as its fastest mark.</summary>
    /// <param name="marks">How many marks it moves on by.</param>
    protected virtual void SpeedUpFall(int marks) =>
        _place = Math.Min(Values.FastestMark * SpeedCurve.PartsPerMark, _place + marks * SpeedCurve.PartsPerMark);

    /// <summary>Moves across one update of a leap; a wall turns it round and drops it.</summary>
    /// <param name="speed">How fast it goes the way it is heading, in pixels an update.</param>
    protected virtual void LeapAcross(double speed)
    {
        if (!MoveAcrossBy(_heading.Toward(Pixels.FromNumber(speed))).Blocked)
            return;
        Facing = Facing.Opposite();
        _doing = Doing.StartDropping;
    }

    /// <summary>Rides on Samus until she has shaken it off, and is then thrown clear.</summary>
    protected virtual void Cling()
    {
        if (_shakesLeft != 0)
        {
            // Only its whole pixels follow her: the part of a pixel it is at stays.
            Position = new PixelPosition(Position.X.WithWhole(Target.X.Whole), Position.Y.WithWhole(Target.Y.Whole - Values.ClingAbove));
            if (_struggle!.Shakes())
                _shakesLeft--;

            return;
        }

        // Thrown against a wall, it comes back off it twice as far.
        if (MoveAcrossBy(_heading.Opposite().Toward(Pixels.FromWhole(Values.ThrownDistance))).Blocked)
        {
            Facing = _heading.Opposite();
            MoveAcrossBy(_heading.Toward(Pixels.FromWhole(2 * Values.ThrownDistance)));
        }

        _clings = false;
        _doing = Doing.StartFlung;
    }

    /// <summary>The speed curve its leaps follow.</summary>
    protected virtual SpeedCurve Curve => _curve ?? throw new InvalidOperationException($"The Beetom \"{Name}\" is not in a room.");
}
