using Engine.Actors;
using Engine.Actors.Components;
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
public partial class Beetom : Enemy, Engine.Core.ITakes<Schemes.SamusSchemes>
{
    /// <summary>The session's control schemes, handed as this is made.</summary>
    private Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <inheritdoc/>
    public override BeetomValues Values => (BeetomValues)base.Values;

    /// <inheritdoc/>
    protected override BeetomValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Beetom> _doing;

    /// <summary>A Beetom, about to tell whether Samus is near.</summary>
    public Beetom() => _doing = new StateMachine<Beetom>(this, new Deciding());

    /// <summary>What <see cref="Curve"/> gives; null until it is in a room.</summary>
    private SpeedCurve? _curve;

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
        _struggle = _schemes.Held(Room.Session).Begin();
        Random.Restart(23);
        Play(TowardPlayer == Facing.Left ? "crawling_left" : "crawling_right");
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>Has it tell afresh, on its next turn, whether Samus is near enough to lunge at.</summary>
    protected virtual void DecideAfresh() => _doing.ChangeTo(new Deciding());

    /// <summary>Has it stay where it is for as long as its wait says.</summary>
    protected virtual void Idle() => _doing.ChangeTo(new Idling());

    /// <summary>Has it begin, on its next turn, to crawl the way it is heading.</summary>
    protected virtual void BeginCrawling() => _doing.ChangeTo(new StartCrawling());

    // The stages whose names begin with "Start" each take an update of their own, as the cartridge's do.

    /// <summary>It tells whether Samus is near enough to lunge at.</summary>
    private sealed class Deciding : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom._doing.ChangeTo(beetom.PlayerWithinAcross(beetom.Values.LungeDistance) ? new StartLeap(new Leap(LeapKind.Lunge)) : new ChoosingFarAway());
            return beetom._doing.Current;
        }
    }

    /// <summary>She is not: it picks what to do by chance.</summary>
    private sealed class ChoosingFarAway : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom.ChooseFarAway();
            return beetom._doing.Current;
        }
    }

    /// <summary>It begins to idle.</summary>
    private sealed class StartIdling : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom._wait = Countdown.Of(beetom.Values.IdleUpdates);
            beetom._doing.ChangeTo(new Idling());
            return beetom._doing.Current;
        }
    }

    /// <summary>It begins to crawl the way it is heading.</summary>
    private sealed class StartCrawling : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom._doing.ChangeTo(new Crawling());
            beetom.Play(beetom._heading == Facing.Left ? "crawling_left" : "crawling_right", restart: true);
            return beetom._doing.Current;
        }
    }

    /// <summary>It begins a leap the way it is heading: a short hop, a long hop, or, turning to Samus first, a lunge.</summary>
    /// <param name="leap">Which leap it is.</param>
    private sealed class StartLeap(Leap leap) : State<Beetom>
    {
        /// <inheritdoc/>
        public override string Name => "Start" + leap.Name;

        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            if (leap.TurnsToSamus)
            {
                beetom._heading = beetom.TowardPlayer;
                beetom.Facing = beetom._heading;
            }

            BeetomValues values = beetom.Values;
            (int height, int startMarks) = leap.Kind switch
            {
                LeapKind.ShortHop => (values.ShortHopHeight, values.ShortHopMarks),
                LeapKind.LongHop => (values.LongHopHeight, values.LongHopMarks),
                _ => (values.LungeHeight, values.LungeAimMarks),
            };
            beetom._place = beetom.Curve.PlaceForClimb(Pixels.FromWhole(height), startMarks * SpeedCurve.PartsPerMark);
            beetom.Play(beetom._heading == Facing.Left ? "hop_left" : "hop_right", restart: true);
            return new Rising(leap);
        }
    }

    /// <summary>Which of its leaps a leap is.</summary>
    private enum LeapKind
    {
        /// <summary>A short hop.</summary>
        ShortHop,

        /// <summary>A long hop.</summary>
        LongHop,

        /// <summary>A lunge at Samus.</summary>
        Lunge,
    }

    /// <summary>One of its leaps, with what is its own.</summary>
    /// <param name="Kind">Which leap it is.</param>
    private readonly record struct Leap(LeapKind Kind)
    {
        /// <summary>What the leap is called in its stages' names.</summary>
        public string Name => Kind == LeapKind.Lunge ? "Lunge" : Kind == LeapKind.ShortHop ? "ShortHop" : "LongHop";

        /// <summary>Whether it turns to Samus as the leap begins.</summary>
        public bool TurnsToSamus => Kind == LeapKind.Lunge;

        /// <summary>How many of the curve's marks slower it rises each update.</summary>
        /// <param name="values">The Beetom's values.</param>
        /// <returns>The marks.</returns>
        public int RisingMarks(BeetomValues values) =>
            Kind == LeapKind.Lunge ? values.LungeRisingMarks : Kind == LeapKind.ShortHop ? values.ShortHopMarks : values.LongHopMarks;

        /// <summary>How many of the curve's marks faster it falls each update.</summary>
        /// <param name="values">The Beetom's values.</param>
        /// <returns>The marks.</returns>
        public int FallingMarks(BeetomValues values) =>
            Kind == LeapKind.Lunge ? values.LungeFallingMarks : Kind == LeapKind.ShortHop ? values.ShortHopMarks : values.LongHopMarks;

        /// <summary>How fast it goes across, the way it is heading, in pixels an update.</summary>
        /// <param name="values">The Beetom's values.</param>
        /// <returns>The speed.</returns>
        public double Speed(BeetomValues values) => Kind == LeapKind.Lunge ? values.LungeSpeed : values.HopSpeed;
    }

    /// <summary>It rises in a leap; a ceiling drops it, and the top of the leap turns it to falling.</summary>
    /// <param name="leap">Which leap it is.</param>
    private sealed class Rising(Leap leap) : State<Beetom>
    {
        /// <inheritdoc/>
        public override string Name => leap.Name + "Rising";

        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            if (beetom.MoveDownBy(-beetom.Curve.SpeedAt(beetom._place)).Blocked)
            {
                beetom._doing.ChangeTo(new StartDropping());
            }
            else
            {
                beetom._place -= leap.RisingMarks(beetom.Values) * SpeedCurve.PartsPerMark;
                if (beetom._place < 0)
                {
                    beetom._place = 0;
                    beetom._doing.ChangeTo(new Falling(leap));
                }
            }

            beetom.LeapAcross(leap.Speed(beetom.Values));
            return beetom._doing.Current;
        }
    }

    /// <summary>It falls in a leap; the floor sets it deciding again.</summary>
    /// <param name="leap">Which leap it is.</param>
    private sealed class Falling(Leap leap) : State<Beetom>
    {
        /// <inheritdoc/>
        public override string Name => leap.Name + "Falling";

        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            if (beetom.MoveDownBy(beetom.Curve.SpeedAt(beetom._place)).Blocked)
                beetom._doing.ChangeTo(new Deciding());
            else
                beetom.SpeedUpFall(leap.FallingMarks(beetom.Values));
            beetom.LeapAcross(leap.Speed(beetom.Values));
            return beetom._doing.Current;
        }
    }

    /// <summary>It has reached her and takes hold.</summary>
    private sealed class StartClinging : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom.Play(beetom._heading == Facing.Left ? "draining_left" : "draining_right", restart: true);
            beetom._doing.ChangeTo(new Clinging());
            return beetom._doing.Current;
        }
    }

    /// <summary>It lets go of whatever it was at, and begins to drop.</summary>
    private sealed class StartDropping : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom.Play(beetom.Facing == Facing.Right ? "crawling_right" : "crawling_left", restart: true);
            beetom._doing.ChangeTo(new Dropping());
            return beetom._doing.Current;
        }
    }

    /// <summary>Shaken off, it begins to be flung.</summary>
    private sealed class StartFlung : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom._place = 0;
            beetom._doing.ChangeTo(new Flung());
            return beetom._doing.Current;
        }
    }

    /// <summary>It stays where it is for a while.</summary>
    private sealed class Idling : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom._wait = beetom._wait.Stepped();
            if (beetom._wait.IsOver)
                beetom._doing.ChangeTo(new Deciding());
            return beetom._doing.Current;
        }
    }

    /// <summary>It crawls along the floor.</summary>
    private sealed class Crawling : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom.Crawl();
            return beetom._doing.Current;
        }
    }

    /// <summary>It rides on Samus and saps her energy.</summary>
    private sealed class Clinging : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            beetom.Cling();
            return beetom._doing.Current;
        }
    }

    /// <summary>It drops straight down until it lands, then crawls.</summary>
    private sealed class Dropping : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            if (beetom.MoveDownBy(Pixels.FromNumber(beetom.Values.DropSpeed)).Blocked)
            {
                beetom._heading = beetom.Facing;
                beetom._doing.ChangeTo(new StartCrawling());
            }

            return beetom._doing.Current;
        }
    }

    /// <summary>Shaken off, it falls backward until it lands or meets a wall.</summary>
    private sealed class Flung : State<Beetom>
    {
        /// <inheritdoc/>
        public override State<Beetom> Step(Beetom beetom)
        {
            if (beetom.MoveDownBy(beetom.Curve.SpeedAt(beetom._place)).Blocked)
                beetom._doing.ChangeTo(new Deciding());
            else
                beetom.SpeedUpFall(beetom.Values.FlungMarks);
            if (beetom.MoveAcrossBy(beetom.Facing.Opposite().Toward(Pixels.FromNumber(beetom.Values.FlungSpeed))).Blocked)
            {
                beetom.Facing = beetom.Facing.Opposite();
                beetom._doing.ChangeTo(new StartDropping());
            }

            return beetom._doing.Current;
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
            _doing.ChangeTo(new StartClinging());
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
        if (status == Frozen && _doing.Current is Clinging)
            _doing.ChangeTo(new StartDropping());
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
                _doing.ChangeTo(new StartIdling());
                break;
            case 2 or 4:
                _heading = Facing.Left;
                _doing.ChangeTo(new StartLeap(new Leap(LeapKind.ShortHop)));
                break;
            case 5:
                _heading = Facing.Right;
                _doing.ChangeTo(new StartLeap(new Leap(LeapKind.ShortHop)));
                break;
            case 6:
                _heading = Facing.Left;
                _doing.ChangeTo(new StartLeap(new Leap(LeapKind.LongHop)));
                break;
            default:
                _heading = Facing.Right;
                _doing.ChangeTo(new StartLeap(new Leap(LeapKind.LongHop)));
                break;
        }

        Facing = draw.Part(0, 1) == 1 ? Facing.Right : Facing.Left;
    }

    /// <summary>Crawls one update the way it is heading, turning round at a ledge or a wall.</summary>
    protected virtual void Crawl()
    {
        _wait = _wait.Stepped();
        if (_wait.IsOver)
        {
            _wait = Countdown.Of(Values.CrawlUpdates);
            _doing.ChangeTo(new Deciding());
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
            _doing.ChangeTo(new StartCrawling());
            return;
        }

        if (!MoveAcrossBy(_heading.Toward(Pixels.FromNumber(Values.CrawlSpeed))).Blocked)
            return;
        _heading = _heading.Opposite();
        _doing.ChangeTo(new StartCrawling());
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
        _doing.ChangeTo(new StartDropping());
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
        _doing.ChangeTo(new StartFlung());
    }

    /// <summary>The speed curve its leaps follow.</summary>
    protected virtual SpeedCurve Curve => _curve ?? throw new InvalidOperationException($"The Beetom \"{Name}\" is not in a room.");
}
