using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An Evir's spine ball. It sits in the Evir's grip until Samus comes near across, flies straight at where she was,
/// and once far out of view grows back in the grip.
/// </summary>
/// <remarks>
/// Its timelines are "idle" and "regrowing". The cues of "regrowing" are "regrow_start", which puts it a little way
/// behind the grip, "regrow_step", which brings it a pixel nearer, and "regrown", which leaves it ready again.
/// </remarks>
[ModOverridable]
public partial class EvirSpit : Enemy
{
    /// <inheritdoc/>
    public override EvirSpitValues Values => (EvirSpitValues)base.Values;

    /// <inheritdoc/>
    protected override EvirSpitValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<EvirSpit> _doing;

    /// <summary>An Evir's spine ball, held.</summary>
    public EvirSpit() => _doing = new StateMachine<EvirSpit>(this, new Held());

    /// <summary>How far right of the grip it is as it grows back, in pixels, less than nothing for left.</summary>
    private int _regrowAcross;

    /// <summary>The Evir that holds it.</summary>
    public virtual Evir? Holder { get; private set; }

    /// <summary>Says whose spit it is.</summary>
    /// <param name="holder">The Evir that holds it.</param>
    public virtual void BeHeldBy(Evir holder) => Holder = holder;

    /// <summary>Whether it is on its way through the air.</summary>
    public virtual bool IsFlying => _doing.Current is Flying;

    /// <summary>Whether it is growing back in the Evir's grip.</summary>
    public virtual bool IsGrowingBack => _doing.Current is GrowingBack;

    /// <inheritdoc/>
    /// <remarks>
    /// It goes on acting however far from the view it is, as every room lists the cartridge's spine ball: so one thrown
    /// out of the view flies on until it is far enough off to grow back.
    /// </remarks>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        Play("idle");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Evir holder = TheHolder;
        switch (cue)
        {
            case "regrow_start":
                _regrowAcross = holder.Facing == Facing.Right ? -Values.RegrowDistance : Values.RegrowDistance;
                break;
            case "regrow_step":
                _regrowAcross += holder.Facing == Facing.Right ? 1 : -1;
                break;
            case "regrown":
                _doing.ChangeTo(new Held());
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It sits in the Evir's grip until Samus comes near across.</summary>
    private sealed class Held : State<EvirSpit>
    {
        /// <inheritdoc/>
        public override State<EvirSpit> Step(EvirSpit spit)
        {
            Evir holder = spit.TheHolder;

            // It is thrown from where it was put last update, before it is put in the grip again.
            if (Math.Abs(spit.Target.X.Whole - holder.Position.X.Whole) >= spit.Values.ThrowDistance)
            {
                spit.PutAt(holder.Grip);
                return this;
            }

            // As the cartridge has it: the aim between whole pixels, counting up from right, and its speed laid
            // along it by the short product, across by the cosine and down by the sine a half turn on.
            int aim = CartridgeAngles.AimAngle(spit.Target.X.Whole - spit.Position.X.Whole, spit.Target.Y.Whole - spit.Position.Y.Whole);
            spit.Velocity = new PixelVelocity(
                CartridgeAngles.CircleCosine(aim, spit.Values.Speed), CartridgeAngles.CircleSine(aim + Turns.PerTurn / 2, spit.Values.Speed));
            spit.Play("idle");
            spit.Position += new PixelOffset(spit.Velocity.X, spit.Velocity.Y);
            return new Flying();
        }
    }

    /// <summary>It flies straight on until it is far out of view.</summary>
    private sealed class Flying : State<EvirSpit>
    {
        /// <inheritdoc/>
        public override State<EvirSpit> Step(EvirSpit spit)
        {
            State<EvirSpit> next = this;
            spit.Play("idle");
            if (!spit.Room.IsInView(spit.Position.X.Whole, spit.Position.Y.Whole, spit.Values.RegrowMargin) && !spit.TheHolder.IsFrozen)
            {
                next = new GrowingBack();
                spit.Play("regrowing", restart: true);
            }

            spit.Position += new PixelOffset(spit.Velocity.X, spit.Velocity.Y);
            return next;
        }
    }

    /// <summary>It grows back in the grip.</summary>
    private sealed class GrowingBack : State<EvirSpit>
    {
        /// <inheritdoc/>
        public override State<EvirSpit> Step(EvirSpit spit)
        {
            Evir holder = spit.TheHolder;
            spit.Play("regrowing");
            if (!holder.IsFrozen)
                spit.PutAt(holder.Grip + PixelOffset.FromWhole(spit._regrowAcross, 0));
            return this;
        }
    }

    /// <summary>Puts its whole pixels at <paramref name="place"/>'s: the part of a pixel its last flight left it at stays.</summary>
    /// <param name="place">The place in the room.</param>
    protected virtual void PutAt(PixelPosition place) =>
        Position = new PixelPosition(Position.X.WithWhole(place.X.Whole), Position.Y.WithWhole(place.Y.Whole));

    /// <summary>The Evir that holds it.</summary>
    protected virtual Evir TheHolder => Holder ?? throw new InvalidOperationException($"The Evir spine ball \"{Name}\" has no Evir.");
}
