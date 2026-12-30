using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Puyo: a blob that hops toward Samus, resting between hops. Near her it hops higher, and chance makes its next
/// hop small, big or long. A hop that meets a wall or a ceiling drops straight down, bounces once, and is followed by
/// one giant hop before it goes back to its ordinary ones.
/// </summary>
/// <remarks>
/// Its hops are listed in its data under "hops", each with its height, its speed across, the step it searches the
/// curve by for its launch, the step it moves along the curve by, and the speed it drops at. Its timelines are
/// "grounded_slow", "grounded_medium", "grounded_fast", "upright", "tilted_left", "tilted_right", "tilted_far_left"
/// and "tilted_far_right".
/// </remarks>
[ModOverridable]
public partial class Puyo : Enemy
{
    /// <inheritdoc/>
    public override PuyoValues Values => (PuyoValues)base.Values;

    /// <inheritdoc/>
    protected override PuyoValues NewValues() => new();

    /// <summary>How many updates it rests between hops.</summary>
    [Export]
    public virtual int HopCooldown { get; set; } = 32;

    /// <summary>How near across Samus must be, in pixels, for its ordinary hop to be the big one.</summary>
    [Export]
    public virtual int BigHopDistance { get; set; } = 96;

    /// <summary>
    /// The names of its hops, as its data lists them: its three ordinary ones, the one that follows a bounce, and the
    /// two sizes of the bounce after a drop.
    /// </summary>
    private const string Small = "small", Big = "big", Long = "long", Giant = "giant",
        DroppedSmall = "dropped_small", DroppedBig = "dropped_big";

    /// <summary>One of its hops, as its data gives it.</summary>
    /// <param name="Height">How far up it goes, in pixels.</param>
    /// <param name="Across">How far across it goes each update, in whole pixels.</param>
    /// <param name="SearchStep">The step the curve is gone along by to find where the hop starts on it, in 256ths of a mark.</param>
    /// <param name="CurveStep">How far along the curve the hop moves each update, in 256ths of a mark.</param>
    /// <param name="DropSpeed">How fast it drops once a wall or a ceiling has cut the hop short, in pixels an update.</param>
    protected internal sealed record HopValues(int Height, int Across, int SearchStep, int CurveStep, Pixels DropSpeed);

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Puyo> _doing;

    /// <summary>A Puyo, resting on the ground.</summary>
    public Puyo() => _doing = new StateMachine<Puyo>(this, new Grounded());

    /// <summary>The hops its data gives it, each by its name.</summary>
    private readonly Dictionary<string, HopValues> _hops = new(StringComparer.Ordinal);

    /// <summary>The curve its hops rise and fall by, read as it enters its room; null until then.</summary>
    private SpeedCurve? _curve;

    /// <summary>The updates left before its next hop.</summary>
    private Countdown _rest;

    /// <summary>The hop that comes next, by name; an ordinary one is settled anew as it begins.</summary>
    private string _next = Small;

    /// <summary>The hop it is making, or made last, by name.</summary>
    private string _hop = Small;

    /// <summary>Where on its curve its hop is, in 256ths of a mark: the speed there is how far up or down it moves.</summary>
    private int _place;

    /// <summary>Where on its curve its hop started, in 256ths of a mark, by which it is seen how far it leans.</summary>
    private int _launchPlace;

    /// <summary>The way its next hop goes, set by the wall or ceiling that cut its last one short; null to go toward Samus.</summary>
    private Facing? _turnBack;

    /// <summary>Whether a wall or a ceiling has cut its hop short, so that it drops at that hop's drop speed.</summary>
    private bool _dropping;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _hops.Clear();
        foreach ((string name, PuyoHopData hop) in Values.Hops)
            _hops[name] = new HopValues(hop.Height, hop.Across, hop.SearchStep, hop.CurveStep, hop.DropSpeed);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _rest = Countdown.Of(HopCooldown + 1);
        Facing = Facing.Right;
        Play("grounded_fast");
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It rests on the ground before its next hop.</summary>
    private sealed class Grounded : State<Puyo>
    {
        /// <inheritdoc/>
        public override State<Puyo> Step(Puyo puyo)
        {
            puyo._rest = puyo._rest.Stepped();
            if (puyo._rest.IsRunning)
                return this;
            puyo._doing.ChangeTo(new Rising());
            puyo._rest = Countdown.Of(puyo.HopCooldown + 1);
            puyo.BeginHop();
            return puyo._doing.Current;
        }
    }

    /// <summary>It is on its way up, or drops from a hop cut short there.</summary>
    private sealed class Rising : State<Puyo>
    {
        /// <inheritdoc/>
        public override State<Puyo> Step(Puyo puyo)
        {
            puyo.Fly(rising: true);
            return puyo._doing.Current;
        }
    }

    /// <summary>It is on its way down, or drops from a hop cut short there.</summary>
    private sealed class Falling : State<Puyo>
    {
        /// <inheritdoc/>
        public override State<Puyo> Step(Puyo puyo)
        {
            puyo.Fly(rising: false);
            return puyo._doing.Current;
        }
    }

    /// <summary>Settles which hop comes now and which follows, turns it toward Samus, and finds where on the curve the hop starts.</summary>
    protected virtual void BeginHop()
    {
        bool ordinary = _next is Small or Big or Long;
        if (ordinary)
            _next = PlayerWithinAcross(BigHopDistance) ? Big : Small;
        Facing = _turnBack ?? TowardPlayer;
        _turnBack = null;

        // One number is drawn for every hop, and settles an ordinary one together with how long the Puyo has lived.
        RandomDraw drawn = Random.Draw();
        if (ordinary)
        {
            if (_next == Small)
                _next = ((drawn.Part(0, 1) + Updates) & 1) == 0 ? Small : Big;
            else
                _next = ((drawn.Part(0, 3) + Updates) & 7) switch { 0 => Small, 1 => Big, _ => Long };
        }

        _hop = _next;
        _dropping = false;
        HopValues hop = _hops[_hop];
        SpeedCurve curve = Curve;
        Pixels height = Pixels.FromWhole(hop.Height), risen = Pixels.Zero;
        int place = 0;
        do
        {
            place += hop.SearchStep;
            Pixels speed = curve.SpeedAt(place);
            risen += speed.WithFraction(speed.Fraction & ~0xFF);
        }
        while (risen <= height);
        _place = place;
        _launchPlace = place;
    }

    /// <summary>Moves one update of a hop: up or down along the curve, and across.</summary>
    /// <param name="rising">Whether the hop is on its way up; no matter to a drop.</param>
    protected virtual void Fly(bool rising)
    {
        if (_dropping)
        {
            if (!MoveDownBy(_hops[_hop].DropSpeed).Blocked)
                return;
            // Landed from its drop, chance picks the size of the bounce that follows.
            _next = ((Random.Draw().Part(0, 1) + Updates) & 1) == 1 ? DroppedBig : DroppedSmall;
            _doing.ChangeTo(new Grounded());
            return;
        }

        // Its picture on the hop's end is the hop's own, whether it landed or a wall or a ceiling has just started its
        // drop; only the drop then goes on.
        if (!Move(rising))
            return;
        switch (_hop)
        {
            case Small:
                Play("grounded_slow", restart: true);
                break;
            case Big:
                Play("grounded_medium", restart: true);
                break;
            case Long:
                Play("grounded_fast", restart: true);
                break;
            case Giant:
                if (_turnBack is null)
                {
                    _next = Small;
                    _doing.ChangeTo(new Grounded());
                }

                Play("grounded_slow", restart: true);
                break;
            default:
                // A bounce after a drop is followed by the giant hop.
                _next = Giant;
                _doing.ChangeTo(new Grounded());
                Play("grounded_slow", restart: true);
                break;
        }
    }

    /// <summary>Moves the hop one update. Returns whether the hop is over: landed, or turned into a drop.</summary>
    /// <param name="rising">Whether the hop is on its way up, back along the curve, and not down, on along it.</param>
    /// <returns>True once the hop is over.</returns>
    protected virtual bool Move(bool rising)
    {
        HopValues hop = _hops[_hop];
        SpeedCurve curve = Curve;
        Pixels speed = curve.SpeedAt(Math.Min(_place, Values.FastestMark * SpeedCurve.PartsPerMark));
        if (MoveDownBy(rising ? -speed : speed).Blocked)
        {
            if (rising)
            {
                // Meeting a ceiling, it turns back for its next hop: on the cartridge that hangs on what was last
                // drawn, which in every update of play says to turn back.
                _turnBack = Facing.Opposite();
                BeginDrop();
            }
            else
            {
                _doing.ChangeTo(new Grounded());
            }

            return true;
        }

        ShowTilt(rising);
        if (rising)
        {
            _place -= hop.CurveStep;
            if (_place < 0)
            {
                _doing.ChangeTo(new Falling());
                _place = 0;
            }
        }
        else
        {
            _place += hop.CurveStep;
            if (_place >= Values.FallStartsOverAtMark * SpeedCurve.PartsPerMark)
                _place = 0;
        }

        if (!MoveAcrossBy(Facing.Toward(Pixels.FromWhole(hop.Across))).Blocked)
            return false;
        _turnBack = Facing.Opposite();
        BeginDrop();
        return true;
    }

    /// <summary>Turns the hop into a straight drop.</summary>
    protected virtual void BeginDrop() => _dropping = true;

    /// <summary>Shows it leaning into the hop: far over while it is fastest, less so as it slows, upright at the top.</summary>
    /// <param name="rising">Whether the hop is on its way up, when it leans the way it goes; on its way down it leans back.</param>
    protected virtual void ShowTilt(bool rising)
    {
        bool leansRight = rising == (Facing == Facing.Right);
        int half = _launchPlace / 2, threeQuarters = _launchPlace / 4 + half;
        Play(_place >= threeQuarters ? (leansRight ? "tilted_far_right" : "tilted_far_left")
            : _place >= half ? (leansRight ? "tilted_right" : "tilted_left")
            : "upright");
    }

    /// <summary>The speed curve, once the Puyo is in its room.</summary>
    protected virtual SpeedCurve Curve => _curve ?? throw new InvalidOperationException($"The Puyo \"{Name}\" is not in a room.");
}
