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

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Hopper> _doing;

    /// <summary>A hopper, about to choose its first hop.</summary>
    public Hopper() => _doing = new StateMachine<Hopper>(this, new ChoosingHop());

    // Its moves are tried only where they end, as the cartridge's are: it passes what is thinner than its step.
    /// <summary>Its hopping: when it leaps, how high and which way, and where it is in the leap.</summary>
    private readonly Hop _hop = new() { WaitUpdates = 0, Tries = WayTried.WhereItEnds };

    /// <summary>Whether the hop chosen last is a big one.</summary>
    private bool _big;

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
        if (cue != "ready")
            base.OnCue(cue);
        else if (_doing.Current is Waiting waiting)
            waiting.BeReady();
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    // Each step of settling on a hop takes an update of its own.

    /// <summary>It settles by a number drawn whether its next hop is a small one or a big one.</summary>
    private sealed class ChoosingHop : State<Hopper>
    {
        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper)
        {
            hopper._big = hopper.Random.Draw().Part(0, 1) == 1;
            return new Preparing();
        }
    }

    /// <summary>It takes the pace along its speed curve of the hop chosen.</summary>
    private sealed class Preparing : State<Hopper>
    {
        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper)
        {
            hopper._hop.CurveStep = hopper._big ? hopper.Values.BigHopStep : hopper.Values.SmallHopStep;
            return new ChoosingDirection();
        }
    }

    /// <summary>It turns toward Samus.</summary>
    private sealed class ChoosingDirection : State<Hopper>
    {
        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper)
        {
            hopper.Facing = hopper.TowardPlayer;
            return new Starting();
        }
    }

    /// <summary>It starts the hop chosen, the way it has turned, and shows itself leaping.</summary>
    private sealed class Starting : State<Hopper>
    {
        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper)
        {
            hopper.Play(hopper.OnCeiling ? "jumping_ceiling" : "jumping", restart: true);
            hopper._hop.Launch(hopper, Pixels.FromWhole(hopper._big ? hopper.Values.BigHopHeight : hopper.Values.SmallHopHeight));
            return new Hopping();
        }
    }

    /// <summary>It is away from its floor or ceiling, until the hop brings it back.</summary>
    private sealed class Hopping : State<Hopper>
    {
        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper) => hopper._hop.Step(hopper).Finished ? new Landed() : this;
    }

    /// <summary>It has come back to its surface, and starts to settle.</summary>
    private sealed class Landed : State<Hopper>
    {
        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper)
        {
            hopper.Play(hopper.OnCeiling ? "landed_ceiling" : "landed", restart: true);
            return new Waiting();
        }
    }

    /// <summary>It settles, until its timeline's cue "ready".</summary>
    private sealed class Waiting : State<Hopper>
    {
        /// <summary>Whether its timeline has given the cue "ready" since it landed, so that it may hop again.</summary>
        private bool _ready;

        /// <summary>Takes its timeline's cue "ready".</summary>
        public void BeReady() => _ready = true;

        /// <inheritdoc/>
        public override State<Hopper> Step(Hopper hopper) => _ready ? new ChoosingHop() : this;
    }
}
