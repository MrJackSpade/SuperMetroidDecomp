using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An Sbug: a tiny harmless bug that sits still until Samus comes near and then scurries off through everything,
/// straight, or zigzagging, or in short dashes with a wait after each.
/// </summary>
/// <remarks>
/// Its timelines are named for the way it points: "facing_up", "facing_up_left", "facing_left", "facing_down_left",
/// "facing_down", "facing_down_right", "facing_right" and "facing_up_right".
/// </remarks>
[ModOverridable]
public partial class Sbug : Enemy
{
    /// <inheritdoc/>
    public override SbugValues Values => (SbugValues)base.Values;

    /// <inheritdoc/>
    protected override SbugValues NewValues() => new();

    /// <summary>How an Sbug runs once it is set off.</summary>
    public enum Run
    {
        /// <summary>Straight ahead, for good.</summary>
        Straight,

        /// <summary>Ahead in a zigzag, for good.</summary>
        ZigZag,

        /// <summary>Straight ahead for a short dash, and then it waits for Samus again.</summary>
        Dash,
    }

    /// <summary>How fast it runs, in pixels an update.</summary>
    [Export]
    public virtual int Speed { get; set; } = 1;

    /// <summary>The way it runs, in 256ths of a turn from straight right, turning upward.</summary>
    [Export]
    public virtual int Heading { get; set; }

    /// <summary>How near Samus must come, in pixels across and down, to set it off.</summary>
    [Export]
    public virtual int ActivationDistance { get; set; } = 64;

    /// <summary>How it runs once set off.</summary>
    [Export]
    public virtual Run Runs { get; set; }

    /// <summary>Its timelines from straight up on, an eighth of a turn between each and the next, in the order <see cref="FacingOf"/> counts them.</summary>
    private static readonly string[] Facings =
        ["facing_up", "facing_up_left", "facing_left", "facing_down_left", "facing_down", "facing_down_right", "facing_right", "facing_up_right"];

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Sbug> _doing;

    /// <summary>An Sbug, sitting still.</summary>
    public Sbug() => _doing = new StateMachine<Sbug>(this, new Waiting());

    /// <summary>No shot meets it.</summary>
    /// <param name="side">Whose shot it is, which makes no difference.</param>
    public override bool IsHitBy(HitSide side) => false;

    /// <summary>
    /// It touches nothing: the cartridge gives it a touch that does damage, and then places every one so that it
    /// passes through Samus.
    /// </summary>
    /// <param name="part">Its collider that meets her, which does nothing.</param>
    protected override void Touch(Collider part)
    {
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play(FacingOf(Heading));

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It sits still until Samus is near.</summary>
    private sealed class Waiting : State<Sbug>
    {
        /// <inheritdoc/>
        public override State<Sbug> Step(Sbug sbug) =>
            sbug.PlayerWithin(sbug.ActivationDistance, sbug.ActivationDistance) ? new SetOff() : this;
    }

    /// <summary>It sets off, and runs from its next turn.</summary>
    private sealed class SetOff : State<Sbug>
    {
        /// <inheritdoc/>
        public override State<Sbug> Step(Sbug sbug) => new Running(Countdown.Of(sbug.Values.DashUpdates));
    }

    /// <summary>It runs; one that dashes, only until its dash is over.</summary>
    /// <param name="dash">For one that dashes: the updates left of its dash.</param>
    private sealed class Running(Countdown dash) : State<Sbug>
    {
        /// <summary>For one that dashes: the updates left of its dash.</summary>
        private Countdown _dash = dash;

        /// <inheritdoc/>
        public override State<Sbug> Step(Sbug sbug)
        {
            int heading = sbug.Heading;
            if (sbug.Runs == Run.ZigZag)
            {
                heading += (sbug.Updates / sbug.Values.ZigZagLegUpdates) % 2 == 1 ? Turns.PerTurn / 8 : -Turns.PerTurn / 8;
                sbug.Play(sbug.FacingOf(heading));
            }
            else if (sbug.Runs == Run.Dash)
            {
                _dash = _dash.Stepped();
                if (_dash.IsOver)
                    return new Waiting();
            }

            // Its heading turns upward as it grows, so down is the sine a half turn on. As on the cartridge, a
            // zigzag leg moves by the short product and a straight run by the fine share of its speed.
            if (sbug.Runs == Run.ZigZag)
            {
                sbug.Position += new PixelOffset(
                    CartridgeAngles.CircleSine(heading + Turns.PerTurn / 4, sbug.Speed),
                    CartridgeAngles.CircleSine(heading + Turns.PerTurn / 2, sbug.Speed));
            }
            else
            {
                sbug.Position += CartridgeAngles.VelocityAlong(heading, sbug.Speed).OverOneUpdate;
            }

            return this;
        }
    }

    /// <summary>The name of the timeline for pointing along <paramref name="heading"/>: eight ways, each an eighth of a turn wide.</summary>
    /// <param name="heading">The way it runs, in 256ths of a turn, counted as <see cref="Heading"/> is and round past a whole turn.</param>
    /// <returns>The timeline's name.</returns>
    protected virtual string FacingOf(int heading) => Facings[Turns.Wrap(heading - 48) * Facings.Length / Turns.PerTurn];
}
