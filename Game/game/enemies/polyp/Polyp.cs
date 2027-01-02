using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Mods;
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
[ModOverridable]
public partial class Polyp : Enemy, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override PolypValues Values => (PolypValues)base.Values;

    /// <inheritdoc/>
    protected override PolypValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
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

    /// <summary>
    /// What a picture of its room shows of it: nothing of the vent is drawn, so a rock it lobs, at its mouth and seen through, to
    /// say where it is.
    /// </summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The rock.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        string rock = Values.Shots?.GetValueOrDefault("rock")?.Projectile?.Timeline
            ?? throw new InvalidDataException($"{DataFile} gives a Polyp no rock with a timeline (\"shots\").");
        var visual = new ActorVisual();
        try
        {
            return [Rooms.RestPicture.Of(content, visual, FrameTimeline.Read(content, rock).Steps[0], strength: 0.5f)];
        }
        finally
        {
            visual.Free();
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Random.Restart(17);
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>Whether Samus is near enough for it to lob a rock.</summary>
    /// <returns>True while she is.</returns>
    protected virtual bool SamusIsNear() => PlayerWithin(Values.Reach, Values.Reach);

    /// <summary>Lobs a rock, with two fresh numbers: its drift, and then its height.</summary>
    protected virtual void Lob()
    {
        Pixels drift = _drifts[Random.Draw().Part(1, 4)];
        int launchMark = Values.FirstLaunchMark + Random.Draw().Part(1, 4);
        var rock = (PolypRock)Fire("rock", Position, new PixelVelocity(drift, Pixels.Zero));
        rock.StartAt(launchMark);
    }

    /// <summary>The wait before the next rock, by a fresh number.</summary>
    /// <returns>How many updates it waits.</returns>
    protected virtual int DrawCooldown() => _cooldowns[Random.Draw().Part(1, 3)];

    /// <summary>Idle until Samus is near, which sets it to lob on its next update, wherever she is then.</summary>
    protected internal sealed class WaitingForSamus : State<Polyp>
    {
        /// <inheritdoc/>
        public override State<Polyp> Step(Polyp polyp) =>
            polyp.SamusIsNear() ? new AboutToLob() : this;
    }

    /// <summary>Lobbing a rock, with three fresh numbers: the drift, the height, and the wait before the next rock.</summary>
    protected internal sealed class AboutToLob : State<Polyp>
    {
        /// <inheritdoc/>
        public override State<Polyp> Step(Polyp polyp)
        {
            polyp.Lob();
            return new Cooling(Countdown.Of(polyp.DrawCooldown()));
        }
    }

    /// <summary>Waiting out the time before the next rock. One given no time to wait stays as it is.</summary>
    protected internal sealed class Cooling(Countdown left) : State<Polyp>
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
