using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A hopper: it crouches on a floor or hangs from a ceiling, then hops toward Samus, a small hop or a big one by
/// chance, and settles before the next. The Sidehoppers and the Dessgeegas, large and small, are all this scene with
/// their own data files.
/// </summary>
/// <remarks>
/// Its timelines are "landed", whose cue "ready" lets the next hop begin, and "jumping"; one placed on a ceiling uses
/// "landed_ceiling" and "jumping_ceiling".
/// </remarks>
[ModOverridable]
public partial class Hopper : Enemy
{
    /// <inheritdoc/>
    public override HopperValues Values => (HopperValues)base.Values;

    /// <inheritdoc/>
    protected override HopperValues NewValues() => new();

    /// <summary>Whether it hangs from a ceiling and hops downward.</summary>
    [Export]
    public virtual bool OnCeiling { get; set; }

    /// <summary>What it is doing; the four steps before a hop take an update each.</summary>
    protected internal enum Doing
    {
        /// <summary>It settles by a number drawn whether its next hop is a small one or a big one.</summary>
        ChoosingHop,

        /// <summary>It takes the pace along its speed curve of the hop chosen.</summary>
        Preparing,

        /// <summary>It turns toward Samus.</summary>
        ChoosingDirection,

        /// <summary>It starts the hop chosen, the way it has turned, and shows itself leaping.</summary>
        Starting,

        /// <summary>It is away from its floor or ceiling, until the hop brings it back.</summary>
        Hopping,

        /// <summary>It has come back to its surface, and starts to settle.</summary>
        Landed,

        /// <summary>It settles, until its timeline's cue "ready".</summary>
        Waiting,
    }

    // Its moves are tried only where they end, as the cartridge's are: it passes what is thinner than its step.
    /// <summary>Its hopping: when it leaps, how high and which way, and where it is in the leap.</summary>
    private readonly Hop _hop = new() { WaitUpdates = 0, Tries = WayTried.WhereItEnds };

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>Whether the hop chosen last is a big one.</summary>
    private bool _big;

    /// <summary>Whether its timeline has given the cue "ready" since it last landed, so that it may hop again.</summary>
    private bool _ready;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        // Each hopper placed starts the random sequence again from the same number and draws one it does not use, as
        // the original's does.
        Random.Restart(37);
        Random.Next();
        _hop.Curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _hop.AcrossSpeed = Pixels.FromWhole(Values.AcrossSpeed);
        _hop.FastestPlace = Values.FastestMark * SpeedCurve.PartsPerMark;
        _hop.FromCeiling = OnCeiling;
        Play(OnCeiling ? "landed_ceiling" : "landed");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "ready")
            _ready = true;
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Each step of settling on a hop takes an update of its own.
        switch (_doing)
        {
            case Doing.ChoosingHop:
                _big = Random.Draw().Part(0, 1) == 1;
                _doing = Doing.Preparing;
                return;
            case Doing.Preparing:
                _hop.CurveStep = _big ? Values.BigHopStep : Values.SmallHopStep;
                _doing = Doing.ChoosingDirection;
                return;
            case Doing.ChoosingDirection:
                Facing = TowardPlayer;
                _doing = Doing.Starting;
                return;
            case Doing.Starting:
                Play(OnCeiling ? "jumping_ceiling" : "jumping", restart: true);
                _hop.Launch(this, Pixels.FromWhole(_big ? Values.BigHopHeight : Values.SmallHopHeight));
                _doing = Doing.Hopping;
                return;
            case Doing.Hopping:
                if (_hop.Step(this).Finished)
                    _doing = Doing.Landed;
                return;
            case Doing.Landed:
                _ready = false;
                Play(OnCeiling ? "landed_ceiling" : "landed", restart: true);
                _doing = Doing.Waiting;
                return;
            case Doing.Waiting:
                if (!_ready)
                    return;
                _ready = false;
                _doing = Doing.ChoosingHop;
                return;
            default:
                throw new InvalidOperationException($"Undefined hopper stage {_doing}.");
        }
    }
}
