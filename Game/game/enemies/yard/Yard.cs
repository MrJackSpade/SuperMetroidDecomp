using Engine.Actors;
using Engine.Actors.Components;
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
/// A Yard: a snail that crawls round whatever it clings to, stopping at each corner to turn. When Samus looks its way
/// it shuts itself in its shell. She can stand on it; running into it kicks it flying, and a shot knocks it into the
/// air too. Kicked, it bounces to rest and then comes after her in a temper, crawling fast, until it has touched her.
/// </summary>
/// <remarks>
/// A way of crawling is a surface and a way along it: "floor_left", "floor_right", "ceiling_left", "ceiling_right",
/// "left_wall_up", "left_wall_down", "right_wall_up" and "right_wall_down". Its timelines, for each:
/// "crawl_" and the way; "outside_turn_" and "inside_turn_" and the way, which lead into the crawl beyond the corner;
/// "hide_" and the way, its legs tucking, its shell shut and then coming out again; and "shell_" and the way, which is
/// the same from the shut shell on. "airborne_left" and "airborne_right" show it in the air, and "landed_left" and
/// "landed_right" its shell on the floor before it comes out. Its cues: "crawl" sets it crawling; "turn" holds it
/// still, unable to hide; "hide" stops it to hide; "shell_closed" is where it may shut its shell again;
/// "move:&lt;x&gt;:&lt;y&gt;" shifts it round a corner. Its solid collider is what Samus stands on.
/// </remarks>
[ModOverridable]
public partial class Yard : Enemy
{
    /// <inheritdoc/>
    public override YardValues Values => (YardValues)base.Values;

    /// <inheritdoc/>
    protected override YardValues NewValues() => new();

    /// <summary>The surface it starts on.</summary>
    [Export]
    public virtual SurfaceCrawl.Clings StartsOn { get; set; } = SurfaceCrawl.Clings.Below;

    /// <summary>Whether it crawls clockwise round what it clings to.</summary>
    [Export]
    public virtual bool Clockwise { get; set; } = true;

    /// <summary>How far it crawls each update, as a number of pixels.</summary>
    [Export]
    public virtual double CrawlSpeed { get; set; } = 0.5;

    /// <summary>What has been done to it, which decides how it answers Samus.</summary>
    protected internal enum Mood
    {
        /// <summary>It goes about its crawl, and hides when Samus looks its way.</summary>
        Calm,

        /// <summary>It has landed from a kick or a shot, and comes after Samus until it has touched her.</summary>
        Angry,

        /// <summary>It hides in its shell, because Samus looks its way.</summary>
        Hiding,

        /// <summary>It has come off what it clung to, and falls straight down.</summary>
        Dropped,

        /// <summary>Samus ran into it, and it flies.</summary>
        Kicked,

        /// <summary>A shot has knocked it into the air.</summary>
        Launched,
    }

    /// <summary>What moves it along the surface it clings to, and knows which that is.</summary>
    private readonly SurfaceCrawl _crawl = new();

    /// <summary>The speeds down a kick may give it, less than nothing for up, by the whole pixels an update Samus was moving across.</summary>
    private readonly List<Pixels> _kicks = [];

    /// <summary>What has been done to it.</summary>
    private Mood _mood;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Yard> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Yard()
    {
        _doing = new StateMachine<Yard>(this, new Still());
    }

    /// <summary>The speed it next takes up crawling at.</summary>
    private Pixels _speed;

    /// <summary>Its speed through the air.</summary>
    private PixelVelocity _flight;

    /// <summary>The way its shell faces: the way it is shown in the air, and the way it sets off on landing.</summary>
    private Facing _faces;

    /// <summary>The timeline it hides with; empty while it cannot hide.</summary>
    private string _hide = "";

    /// <summary>The timeline it lands with.</summary>
    private string _landing = "";

    /// <summary>
    /// Whether, hiding, it feels across for what it clings to rather than down. Until its first crawl has begun it
    /// feels across whatever it is on, as the original does, so one hidden as its room is set up may fall.
    /// </summary>
    private bool _feelsAcross = true;

    /// <summary>The updates left after a turn for which, along a floor or a ceiling, it goes round a corner without stopping to turn.</summary>
    private Countdown _turnRest;

    /// <summary>
    /// The crawl it takes up at its next "crawl" cue: the surface and the way round of a way it was turned round
    /// into and has begun by another's rule (<see cref="TurnRound"/>). Null when it crawls by its own.
    /// </summary>
    private (SurfaceCrawl.Clings Side, bool Clockwise)? _settlesAs;

    /// <summary>
    /// The way round its crawl last went, as a crawl's cue or a turn set it: what a turn as it lands turns from. Until
    /// its first crawl it is counter-clockwise, up a wall to its left, as the cartridge's Yard's direction is before
    /// its crawl first names one, wherever it was placed.
    /// </summary>
    private bool _crawledClockwise;

    /// <summary>
    /// The shake that shakes it off what it clings to, as its data gives it ("falls_with_shake": a super missile
    /// striking a wall). Only that shake does, and only as it begins.
    /// </summary>
    private RoomShake? _fallsWith;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _fallsWith = RoomShake.From(Values.FallsWithShake);
        // The speed down a kick gives it, which is upward and so below nought, by the whole pixels of the camera's last measure of Samus's movement across.
        _kicks.Clear();
        _kicks.AddRange(Values.KickSpeeds);
        if (_kicks.Count == 0)
            throw new InvalidDataException("A Yard must be given at least one kick speed.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _speed = Pixels.FromNumber(CrawlSpeed);
        _crawl.Speed = _speed;
        _crawl.Start(StartsOn, Clockwise);
        _faces = Clockwise ? Facing.Right : Facing.Left;
        _hide = $"hide_{Way}";
        Play($"crawl_{Way}");
    }

    /// <summary>The way it crawls: the surface it is on and the way along it.</summary>
    protected virtual string Way => WayOf(_crawl.Side, Clockwise);

    /// <summary>The name of crawling on a surface one way round.</summary>
    /// <param name="side">The side of it the surface is on.</param>
    /// <param name="clockwise">Whether it goes clockwise round what it clings to.</param>
    /// <returns>The way's name, as its timelines are named.</returns>
    protected virtual string WayOf(SurfaceCrawl.Clings side, bool clockwise) => side switch
    {
        SurfaceCrawl.Clings.Below => clockwise ? "floor_right" : "floor_left",
        SurfaceCrawl.Clings.Above => clockwise ? "ceiling_left" : "ceiling_right",
        SurfaceCrawl.Clings.Left => clockwise ? "left_wall_down" : "left_wall_up",
        SurfaceCrawl.Clings.Right => clockwise ? "right_wall_up" : "right_wall_down",
        _ => throw new InvalidOperationException($"Undefined side {side}."),
    };

    /// <summary>
    /// The surface by whose rule a crawl it is turned round into begins, where that is not its own. The original's
    /// table of ways gives two of them the other's: going up a wall on its left begins as going leftward under a
    /// ceiling, and that as this.
    /// </summary>
    /// <param name="side">The side of it the surface it is turned round on is on.</param>
    /// <param name="clockwise">Whether it goes clockwise once turned.</param>
    /// <returns>The other surface, or null for a way that begins by its own rule.</returns>
    protected virtual SurfaceCrawl.Clings? BegunAs(SurfaceCrawl.Clings side, bool clockwise) => (side, clockwise) switch
    {
        (SurfaceCrawl.Clings.Left, false) => SurfaceCrawl.Clings.Above,
        (SurfaceCrawl.Clings.Above, true) => SurfaceCrawl.Clings.Left,
        _ => null,
    };

    /// <summary>
    /// Whether a hit is a shot, which only knocks its shell into the air, striking it without an impact as the cartridge
    /// does, so that a plasma beam flies on: bombs alone do it harm.
    /// </summary>
    /// <param name="hit">The hit, told by its kinds.</param>
    /// <returns>True for a hit that does.</returns>
    protected virtual bool KnocksShell(Hit hit) =>
        hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]);

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part) =>
        KnocksShell(hit) ? Reaction.FullDamage with { DamageTimes = 0, Touches = true } : base.ReactionTo(hit, part);

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (KnocksShell(hit))
            KnockedByShot();
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "crawl":
                // A crawl begun by another's rule is its own from here.
                if (_settlesAs is { } own)
                {
                    (Clockwise, _settlesAs) = (own.Clockwise, null);
                    _crawl.Start(own.Side, own.Clockwise);
                }

                _doing.ChangeTo(new Crawling());
                _hide = $"hide_{Way}";
                _feelsAcross = _crawl.Side is SurfaceCrawl.Clings.Left or SurfaceCrawl.Clings.Right;
                _faces = Clockwise ? Facing.Right : Facing.Left;
                _crawledClockwise = Clockwise;
                break;
            case "turn":
                _doing.ChangeTo(new Still());
                _hide = "";
                break;
            case "hide":
                _doing.ChangeTo(new Hiding());
                break;
            case "shell_closed":
                // While Samus watches it stays shut; after that, by chance, an update at a time.
                if (_mood == Mood.Hiding || Random.Draw().Part(0, 1) != 0)
                    Play($"shell_{Way}", restart: true);
                break;
            case "move":
                Position += new PixelOffset(Pixels.FromWhole(parts.Whole(1)), Pixels.FromWhole(parts.Whole(2)));
                break;
            default:
                throw new InvalidOperationException($"The Yard \"{Name}\" does not know the cue \"{cue}\".");
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        Player samus = Room.Player;
        bool towardIt = samus.Input.IsHeld(GameAction.Right) && !samus.Input.IsHeld(GameAction.Left) ? _faces == Facing.Left : _faces == Facing.Right;
        bool shrugsOff = _mood == Mood.Angry && _doing.Current is not Still && towardIt;
        if (!shrugsOff && (_doing.Current is Airborne || samus.HasMomentum))
        {
            // Kicked: it flies off the way Samus faces. Its speed across is not hers but the camera's last measure of
            // how far she moved across, a pixel more, fraction and all, taken before this update's view follows her;
            // the whole pixels of that measure choose how high it flies.
            _mood = Mood.Kicked;
            TakeOff();
            Pixels across = Room.Camera.Speed.X;
            // It flies the way her pose faces, as the cartridge reads it: a moonwalk's is the side she walks to.
            _flight = new PixelVelocity(samus.PoseFacing == Facing.Left ? Reversed(across) : across, _kicks[Math.Min(across.Whole, _kicks.Count - 1)]);
            Sound(Values.BounceSound);
            return;
        }

        if (_doing.Current is Still || _mood is Mood.Dropped or Mood.Kicked)
            return;
        base.Touch(part);
        _speed = Pixels.FromNumber(CrawlSpeed);
        if (_mood != Mood.Calm)
            TurnShellRound();
        _mood = Mood.Calm;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Player samus = Room.Player;
        if (_doing.Current is not Airborne && Room.HasJustBegunShaking(_fallsWith!))
            Drop();
        WatchSamus(samus);
        if (Solid is { } shell)
        {
            shell.Enabled = _doing.Current is not Airborne && (_mood == Mood.Angry
                ? !samus.HasMomentum && _doing.Current is Still
                : !samus.HasMomentum && _mood is Mood.Calm or Mood.Hiding);
        }

        _doing.Step();
    }

    /// <summary>It stays where it is: turning at a corner, or in its shell where it landed.</summary>
    private sealed class Still : State<Yard>
    {
        /// <inheritdoc/>
        public override State<Yard> Step(Yard yard)
        {
            return yard._doing.Current;
        }
    }

    /// <summary>It stays where it is in its shell, and falls if what it clings to is gone.</summary>
    private sealed class Hiding : State<Yard>
    {
        /// <inheritdoc/>
        public override State<Yard> Step(Yard yard)
        {
            if (!yard.StillClings())
                yard.Drop();
            return yard._doing.Current;
        }
    }

    /// <summary>It goes along the surface it clings to, round its corners.</summary>
    private sealed class Crawling : State<Yard>
    {
        /// <inheritdoc/>
        public override State<Yard> Step(Yard yard)
        {
            yard.Crawl();
            return yard._doing.Current;
        }
    }

    /// <summary>It is in the air.</summary>
    private sealed class Airborne : State<Yard>
    {
        /// <inheritdoc/>
        public override State<Yard> Step(Yard yard)
        {
            yard.Fly();
            return yard._doing.Current;
        }
    }

    /// <summary>
    /// Crawls one update. At a corner it stops and plays its turn, which leads into the crawl beyond; along a floor or
    /// ceiling, soon after a turn, it does not feel ahead and goes round without stopping.
    /// </summary>
    protected virtual void Crawl()
    {
        bool alongWall = _crawl.Side is SurfaceCrawl.Clings.Left or SurfaceCrawl.Clings.Right;
        bool stopsToTurn = alongWall || _turnRest.IsOver;
        _crawl.Lookahead = stopsToTurn ? Values.TurnLookahead : 0;
        string before = Way;
        MoveReport report = _crawl.Step(this);
        if (_crawl.IsFalling)
        {
            Drop();
            return;
        }

        if (!report.ReachedEdge)
        {
            // An update that sloped ground moved it on starts the rest over; any other is one update of it.
            _turnRest = report.MovedBySlope ? Countdown.Of(Values.TurnRestUpdates) : _turnRest.Stepped();
            return;
        }

        // Round a corner it is on a surface of its own again, whatever rule brought it there.
        _settlesAs = null;

        // Something in its way is an inside corner; its surface ending is an outside one.
        bool inside = report.HitWall || report.HitFloor || report.HitCeiling;
        Play(stopsToTurn ? $"{(inside ? "inside" : "outside")}_turn_{before}" : $"crawl_{Way}", restart: true);
        _turnRest = Countdown.Of(Values.TurnRestUpdates);
    }

    /// <summary>
    /// Whether what it clings to is still there, a little beyond a crawling step away: whether a move that far toward
    /// it would end in solid ground. It does not move.
    /// </summary>
    /// <returns>True while it is there.</returns>
    protected virtual bool StillClings()
    {
        Pixels reach = _crawl.Speed + Pixels.FromWhole(Values.HidingProbeReach);
        return _feelsAcross
            ? Room.Mover.TryAcross(MovingBody(), reach * _crawl.PressesAcross, Feels, out _).Blocked
            : Room.Mover.TryDown(MovingBody(), reach * _crawl.PressesDown, Feels, out _).Blocked;
    }

    /// <summary>
    /// Shuts it in its shell while Samus is level with it, or below, and looking its way: by the side her pose is on,
    /// so that a moonwalk toward it, which looks away from it, is watching it, and one away from it is not.
    /// </summary>
    /// <param name="samus">The room's player, whose place and pose say whether it is watched.</param>
    protected virtual void WatchSamus(Player samus)
    {
        if (_mood is not (Mood.Calm or Mood.Hiding))
            return;
        bool level = Position.Y.Whole - samus.Position.Y.Whole >= -Values.HidingReachAbove;
        Facing faces = samus.PoseFacing;
        bool watched = Position.X.Whole < samus.Position.X.Whole ? faces == Facing.Left : faces == Facing.Right;
        if (level && watched)
        {
            if (_mood == Mood.Hiding)
                return;
            if (_hide.Length > 0)
            {
                Play(_hide, restart: true);
                _mood = Mood.Hiding;
                return;
            }
        }

        _mood = Mood.Calm;
    }

    /// <summary>
    /// Turns it to crawl the other way round. The picture showing stays out its time, and the new crawl's timeline
    /// begins where the next picture would have. It faces and hides the new way at once. Until that timeline's first
    /// cue, one turned into a way the original begins by another's rule (<see cref="BegunAs"/>) crawls by that rule:
    /// on the other's surface and the way round it went before, which presses just as the way turned to does; so
    /// it feels for a ceiling where its wall is, or for a wall where its ceiling is, and finding none turns as from
    /// there.
    /// </summary>
    protected virtual void TurnShellRound()
    {
        if (_mood == Mood.Hiding || _doing.Current is Still)
            return;
        (SurfaceCrawl.Clings side, bool was) = _settlesAs ?? (_crawl.Side, Clockwise);
        bool clockwise = !was;
        string way = WayOf(side, clockwise);
        _crawl.Speed = _speed;
        _faces = clockwise ? Facing.Right : Facing.Left;
        _crawledClockwise = clockwise;
        _hide = $"hide_{way}";
        _doing.ChangeTo(new Crawling());
        _turnRest = Countdown.Of(Values.TurnRestUpdates);
        PlayAfterStep($"crawl_{way}");
        if (BegunAs(side, clockwise) is { } other)
        {
            (Clockwise, _settlesAs) = (was, (side, clockwise));
            _crawl.Start(other, was);
            return;
        }

        (Clockwise, _settlesAs) = (clockwise, null);
        _crawl.Start(side, clockwise);
    }

    /// <summary>Lets it fall off what it clings to.</summary>
    [ModName("let_go")]
    protected virtual void Drop()
    {
        if (_mood == Mood.Dropped)
            return;
        _mood = Mood.Dropped;
        TakeOff();
        _flight = PixelVelocity.Zero;
    }

    /// <summary>Puts it in the air, shown the way its shell faces.</summary>
    protected virtual void TakeOff()
    {
        _doing.ChangeTo(new Airborne());
        _settlesAs = null;
        string side = _faces.Word();
        _landing = $"landed_{side}";
        _hide = _landing;
        Play($"airborne_{side}", restart: true);
    }

    /// <summary>Answers a shot: it is knocked into the air, the way Samus faces, unless it is falling or kicked already.</summary>
    protected virtual void KnockedByShot()
    {
        if (_mood is Mood.Calm or Mood.Angry or Mood.Hiding or Mood.Launched)
        {
            _mood = Mood.Launched;
            TakeOff();
            // Only the whole pixels of its speed are set; what fraction it had it keeps.
            _flight = new PixelVelocity(
                _flight.X.WithWhole(Room.Player.PoseFacing == Facing.Left ? -Values.ShotLaunchSpeed : Values.ShotLaunchSpeed),
                _flight.Y.WithWhole(-Values.ShotLaunchSpeed));
        }

        Sound(Values.BounceSound);
    }

    /// <summary>A speed turned back, as the original turns it: its whole pixels and its fraction each negated on their own.</summary>
    /// <param name="speed">The speed along one axis, in pixels an update.</param>
    /// <returns>The speed the other way.</returns>
    protected virtual Pixels Reversed(Pixels speed) =>
        Pixels.FromParts(-speed.Whole, (Pixels.FractionsPerPixel - speed.Fraction) % Pixels.FractionsPerPixel);

    /// <summary>
    /// Its speed across after an update of drag. The original never lets the whole pixels of it reach nought: there
    /// the drag changes only the fraction.
    /// </summary>
    /// <param name="speed">Its speed across, in pixels an update; less than nothing for left.</param>
    /// <returns>The speed after the drag.</returns>
    protected virtual Pixels Slowed(Pixels speed)
    {
        Pixels drag = Pixels.FromNumber(Values.AirDrag);
        Pixels slowed = speed.IsNegative ? speed + drag : speed - drag;
        return slowed.Whole != 0 ? slowed : speed.WithFraction(slowed.Fraction);
    }

    /// <summary>
    /// Its falling speed after an update of gravity. The original never lets the whole pixels of it reach the limit:
    /// there gravity changes only the fraction.
    /// </summary>
    /// <param name="speed">Its speed down, in pixels an update; less than nothing for up.</param>
    /// <returns>The speed after the fall.</returns>
    protected virtual Pixels Fallen(Pixels speed)
    {
        Pixels faster = speed + Pixels.FromNumber(Values.Gravity);
        return faster.Whole < Values.FallSpeedLimit ? faster : speed.WithFraction(faster.Fraction);
    }

    /// <summary>Moves it one update through the air: bouncing off walls, and off the floor until it lands gently enough.</summary>
    protected virtual void Fly()
    {
        if (_mood != Mood.Dropped)
        {
            if (MoveAcrossBy(_flight.X, FliesAcross).Blocked)
            {
                _flight = _flight.WithX(Reversed(_flight.X));
                Sound(Values.BounceSound);
            }
            else
            {
                _flight = _flight.WithX(Slowed(_flight.X));
            }
        }

        if (!MoveDownBy(_flight.Y, Flies).Blocked)
        {
            _flight = _flight.WithY(Fallen(_flight.Y));
            return;
        }

        int falling = _flight.Y.Whole;
        if (falling < 0 || falling >= Values.LandingSpeedLimit)
        {
            _flight = _flight.WithY(Reversed(_flight.Y));
            return;
        }

        Land();
    }

    /// <summary>
    /// Brings it to rest on the floor in its shut shell: after a plain fall it is calm; after a kick or a shot it is
    /// angry, and turns its shell to face Samus. It comes out crawling the way its shell faces.
    /// </summary>
    protected virtual void Land()
    {
        _flight = PixelVelocity.Zero;
        _turnRest = Countdown.Of(Values.TurnRestUpdates);
        if (_mood == Mood.Dropped)
        {
            _mood = Mood.Calm;
        }
        else
        {
            _mood = Mood.Angry;
            _speed = Pixels.FromNumber(Values.AggressiveCrawlSpeed);
            // It turns to face her as the cartridge's does: by crawling the other way round from the crawl it last had
            // (_crawledClockwise), and facing as that turned crawl does. So one that flew the other way from that
            // crawl still faces the way it flew.
            int x = Position.X.Whole, samusX = Room.Player.Position.X.Whole;
            if (_faces == Facing.Right ? x >= samusX : x < samusX)
            {
                _crawledClockwise = !_crawledClockwise;
                _faces = _crawledClockwise ? Facing.Right : Facing.Left;
            }
            string side = _faces.Word();
            _landing = $"landed_{side}";
            _hide = _landing;
        }

        Clockwise = _faces == Facing.Right;
        _crawl.Speed = _speed;
        _crawl.Start(SurfaceCrawl.Clings.Below, Clockwise);
        _doing.ChangeTo(new Still());
        Play(_landing, restart: true);
    }

    /// <summary>
    /// How its flight is tried, as the cartridge moves an enemy: only where each move would end, and sloped ground that
    /// holds things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Flies =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>How its flight across is tried: as the rest of it, and such sloped ground is no part of it.</summary>
    private static readonly MoveOptions FliesAcross = Flies with { Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>
    /// How it feels for what it clings to while hiding, as the cartridge does: only where the move would end, and only
    /// solid ground found there, no slope.
    /// </summary>
    private static readonly MoveOptions Feels = MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.Ignore };
}
