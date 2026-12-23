using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Polyp: a vent in the floor of a lava cave that lobs glowing rocks up into the air while Samus is near, each a
/// random height and drift, with a random wait between. The vent is the room's own; nothing of the Polyp is drawn, as
/// the cartridge places it hidden (#3709).
/// </summary>
/// <remarks>
/// Its shot is "rock". Its data lists the sixteen speeds across a rock may leave with
/// under "rock_drifts", and the eight waits between rocks under "cooldowns".
/// </remarks>
public partial class Polyp : Enemy
{
    /// <inheritdoc/>
    public override PolypValues Values => (PolypValues)base.Values;

    /// <inheritdoc/>
    protected override PolypValues NewValues() => new();

    private readonly StateMachine<Polyp> _doing;

    /// <summary>A Polyp, waiting for Samus.</summary>
    public Polyp() => _doing = new StateMachine<Polyp>(this, new WaitingForSamus());

    /// <summary>The sixteen speeds across a rock may leave with, in pixels an update, of which chance picks one.</summary>
    private readonly List<Pixels> _drifts = [];

    /// <summary>The eight waits there may be after a rock, in updates, of which chance picks one.</summary>
    private readonly List<int> _cooldowns = [];

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _drifts.Clear();
        _drifts.AddRange(Values.RockDrifts);
        _cooldowns.Clear();
        _cooldowns.AddRange(Values.Cooldowns);
        if (_drifts.Count != 16 || _cooldowns.Count != 8)
            throw new InvalidDataException("A Polyp must be given sixteen rock drifts and eight cooldowns.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Random.Restart(17);
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>Idle until Samus is near, which sets it to lob on its next update, wherever she is then.</summary>
    private sealed class WaitingForSamus : State<Polyp>
    {
        /// <inheritdoc/>
        public override State<Polyp> Step(Polyp polyp) =>
            polyp.PlayerWithin(polyp.Values.Reach, polyp.Values.Reach) ? new AboutToLob() : this;
    }

    /// <summary>Lobbing a rock, with three fresh numbers: the drift, the height, and the wait before the next rock.</summary>
    private sealed class AboutToLob : State<Polyp>
    {
        /// <inheritdoc/>
        public override State<Polyp> Step(Polyp polyp)
        {
            Pixels drift = polyp._drifts[polyp.Random.Draw().Part(1, 4)];
            int launchMark = polyp.Values.FirstLaunchMark + polyp.Random.Draw().Part(1, 4);
            var rock = (PolypRock)polyp.Fire("rock", polyp.Position, new PixelVelocity(drift, Pixels.Zero));
            rock.StartAt(launchMark);
            return new Cooling(Countdown.Of(polyp._cooldowns[polyp.Random.Draw().Part(1, 3)]));
        }
    }

    /// <summary>Waiting out the time before the next rock. One given no time to wait stays as it is.</summary>
    private sealed class Cooling(Countdown left) : State<Polyp>
    {
        private Countdown _left = left;

        /// <inheritdoc/>
        public override State<Polyp> Step(Polyp polyp)
        {
            if (_left.IsOver)
                return this;
            _left = _left.Stepped();
            return _left.IsOver ? new WaitingForSamus() : this;
        }
    }
}
