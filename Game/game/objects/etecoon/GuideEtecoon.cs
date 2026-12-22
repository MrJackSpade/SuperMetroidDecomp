using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Engine.World.Objects;
using Godot;

namespace Game.Objects;

/// <summary>
/// The blue Etecoon that leads Samus up to the Long Beam. It waits at a shaft's foot until she has caught up, hops, and
/// climbs the shaft by wall jumps, at the very speeds hers have; then it drops to the next shaft's foot and waits again.
/// At the end it hops before the statue. It begins again as she comes back into the room.
/// </summary>
/// <remarks>Its timelines are the Etecoons' (<see cref="Etecoon"/>), in colours of its own.</remarks>
public partial class GuideEtecoon : Creature
{
    /// <inheritdoc/>
    public override GuideEtecoonValues Values => (GuideEtecoonValues)base.Values;

    /// <inheritdoc/>
    protected override GuideEtecoonValues NewValues() => new();

    private enum Doing
    {
        Coming,
        Waiting,
        Hopping,
        SettingOff,
        Climbing,
        Clinging,
        ToLeapAcross,
        ToTheDrop,
        Dropping,
        Arrived,
    }

    /// <summary>
    /// One leg of the way, which begins on a floor: from <paramref name="From"/> it leaps the way <paramref name="Way"/>
    /// says, and climbs until it stands on the floor it makes for.
    /// </summary>
    /// <param name="Floor">How far down its middle is as it stands where the leg begins.</param>
    /// <param name="Wait">Where across it waits for her first; null for a leg it goes straight on to.</param>
    /// <param name="From">Where across it leaps from.</param>
    /// <param name="Way">The way it leaps.</param>
    /// <param name="Top">How far down its middle is as it stands on the floor it makes for.</param>
    /// <param name="Stop">About where across it lands there.</param>
    /// <param name="Drop">Where across it then falls to the next leg's floor; null where that is the floor it lands on.</param>
    /// <param name="Across">Where across it leaps back over from, coming out on the shaft's other side; null for a shaft it cannot.</param>
    private sealed record Leg(int Floor, int? Wait, int From, Facing Way, int Top, int Stop, int? Drop = null, int? Across = null);

    /// <summary>The way up, a leg at a time, through the room of the Long Beam.</summary>
    private static readonly Leg[] Legs =
    [
        new(649, 992, 964, Facing.Left, 121, 856, Drop: 824),
        new(649, 796, 776, Facing.Left, 121, 648, Drop: 616),
        new(649, 588, 566, Facing.Left, 441, 446),
        new(441, null, 448, Facing.Right, 121, 424, Drop: 408),
        new(649, 380, 358, Facing.Left, 361, 236),
        new(361, 188, 170, Facing.Left, 121, 212, Across: 104),
    ];

    private static readonly Pixels Run = Pixels.FromWhole(2), Hop = Pixels.FromWhole(-3), FastestFall = Pixels.FromWhole(5);

    /// <summary>Samus's own: her jump, her wall jump, her speed across as she spins, and what draws her down.</summary>
    private static readonly Pixels Jump = Pixels.FromNumber(-4.875), WallJump = Pixels.FromNumber(-4.625), SpinAcross = Pixels.FromNumber(1.375),
        Gravity = Pixels.FromNumber(0.109375);

    /// <summary>How long it clings to a wall, and how long it stands between one hop and the next as it waits and at the end, in updates.</summary>
    private const int Cling = 8, IdleWaiting = 120, IdleArrived = 60;

    private Doing _doing, _afterHop;
    private int _leg, _timer;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        ColourSwap[] colours = ColourChange.SwapsFrom(Values.Colours);
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.Recolour(nameof(GuideEtecoon), colours);
        Velocity = PixelVelocity.Zero;
        Facing = Facing.Right;
        Play("hopping_right");
        Begin(0);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Coming:
                if (RunTo(Legs[_leg].Wait ?? throw new InvalidOperationException($"The guide waits nowhere on leg {_leg}.")))
                    (_doing, _timer) = (Doing.Waiting, IdleWaiting);
                break;

            case Doing.Waiting:
                Facing = Room.Player.Position.X < Position.X ? Facing.Left : Facing.Right;
                Play(Turned("hopping"));
                if (SheHasCaughtUp())
                    BeginHop(Doing.SettingOff);
                else if (--_timer <= 0 && SheIsNear())
                    BeginHop(Doing.Waiting);
                break;

            case Doing.Hopping:
                if (Fall() && !Velocity.Y.IsNegative)
                    (_doing, _timer) = (_afterHop, _afterHop == Doing.Arrived ? IdleArrived : IdleWaiting);
                break;

            case Doing.SettingOff:
                if (RunTo(Legs[_leg].From))
                    Leap(Legs[_leg].Way, Jump);
                break;

            case Doing.Climbing:
                Climb(Legs[_leg]);
                break;

            case Doing.Clinging:
                if (--_timer <= 0)
                    Leap(Facing.Opposite(), WallJump);
                break;

            case Doing.ToLeapAcross:
                int across = Legs[_leg].Across ?? throw new InvalidOperationException($"The guide leaps back over nowhere on leg {_leg}.");
                if (RunTo(across))
                    Leap(Legs[_leg].Stop < across ? Facing.Left : Facing.Right, Jump);
                break;

            case Doing.ToTheDrop:
                if (!RunTo(Legs[_leg].Drop ?? throw new InvalidOperationException($"The guide drops nowhere on leg {_leg}.")))
                    break;
                (_doing, Velocity) = (Doing.Dropping, PixelVelocity.Zero);
                Play(Turned("wall_jump"), restart: true);
                break;

            case Doing.Dropping:
                if (Fall())
                    Begin(_leg + 1);
                break;

            case Doing.Arrived:
                Facing = Facing.Right;
                Play("hopping_right");
                if (--_timer <= 0)
                    BeginHop(Doing.Arrived);
                break;

            default:
                throw new InvalidOperationException($"The guide has no step {_doing}.");
        }
    }

    /// <summary>Goes on to the leg numbered <paramref name="leg"/>: to where it waits for her, or straight up; past the last it has arrived.</summary>
    private void Begin(int leg)
    {
        (_leg, _timer) = (leg, IdleArrived);
        _doing = leg == Legs.Length ? Doing.Arrived : Legs[leg].Wait is null ? Doing.SettingOff : Doing.Coming;
    }

    private void BeginHop(Doing after)
    {
        (_doing, _afterHop, Velocity) = (Doing.Hopping, after, new PixelVelocity(Pixels.Zero, Hop));
        Play(Turned("continue_hopping"), restart: true);
        Heard(Values.JumpSound);
    }

    private void Leap(Facing way, Pixels up)
    {
        (_doing, Facing, Velocity) = (Doing.Climbing, way, new PixelVelocity(way == Facing.Left ? -SpinAcross : SpinAcross, up));
        Play(Turned("wall_jump"), restart: true);
    }

    private void Climb(Leg leg)
    {
        // Over the floor it makes for, it comes straight down on it.
        int fromStop = Position.X.Whole - leg.Stop;
        bool over = Position.Y.Whole < leg.Top && Math.Abs(fromStop) < 24 && (Facing == Facing.Left ? fromStop <= 0 : fromStop >= 0);
        if (!over && MoveAcrossBy(Velocity.X))
        {
            (_doing, _timer) = (Doing.Clinging, Cling);
            Play(Facing == Facing.Left ? "clinging_to_left_wall" : "clinging_to_right_wall");
            Heard(Values.WallSound);
            return;
        }

        if (!Fall())
            return;
        int stands = Position.Y.Whole;
        if (stands <= leg.Top + 2)
        {
            if (leg.Across is not null && Math.Abs(fromStop) >= 24)
                _doing = Doing.ToLeapAcross;
            else if (leg.Drop is not null)
                _doing = Doing.ToTheDrop;
            else
                Begin(_leg + 1);
            return;
        }

        // It fell short: it goes up again from the last leg that begins on the floor it is on.
        while (_leg > 0 && Legs[_leg].Floor < stands - 8)
            _leg--;
        _doing = Doing.SettingOff;
    }

    /// <summary>Moves it up or down at its speed, which what draws it down then adds to. Returns whether it has landed; striking its head, it comes down.</summary>
    private bool Fall()
    {
        Pixels by = Velocity.Y;
        if (by < FastestFall)
            Velocity = Velocity.WithY(by + Gravity);
        if (!MoveDownBy(by))
            return false;
        if (!by.IsNegative)
            return true;
        Velocity = Velocity.WithY(Pixels.Zero);
        return false;
    }

    /// <summary>Runs toward <paramref name="x"/> across the room, and returns whether it stands there, to the pixel.</summary>
    private bool RunTo(int x)
    {
        Pixels left = Pixels.FromWhole(x) - Position.X;
        if (left.Abs() <= Run)
        {
            MoveAcrossBy(left);
            return true;
        }

        Facing = left.IsNegative ? Facing.Left : Facing.Right;
        Play(Turned("running"));
        MoveAcrossBy(left.IsNegative ? -Run : Run);
        return false;
    }

    /// <summary>Whether she has come to where it waits, or gone past it: the way is ever leftward.</summary>
    private bool SheHasCaughtUp()
    {
        (int across, int down) = ToHer();
        return (Math.Abs(across) < 96 && Math.Abs(down) < 64) || across < -96;
    }

    private bool SheIsNear()
    {
        (int across, int down) = ToHer();
        return Math.Abs(across) < 280 && Math.Abs(down) < 200;
    }

    private (int Across, int Down) ToHer() => (Room.Player.Position.X.Whole - Position.X.Whole, Room.Player.Position.Y.Whole - Position.Y.Whole);

    private void Heard(string sound)
    {
        if (SheIsNear())
            Sound(sound);
    }

    /// <summary>The timeline named <paramref name="timeline"/>, the way it faces.</summary>
    private string Turned(string timeline) => $"{timeline}_{(Facing == Facing.Left ? "left" : "right")}";
}
