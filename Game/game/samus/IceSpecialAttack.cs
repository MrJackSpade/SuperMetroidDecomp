using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.World;

namespace Game;

/// <summary>A light of the ice beam's special attack: the four circle her for their lifetime, then fly outward until they leave the view.</summary>
[ModOverridable]
public partial class IceSpecialAttack : SpecialAttack
{
    /// <summary>How long it holds her from firing on each update it circles.</summary>
    private int _circleHold = HoldUpdates;

    /// <summary>What it is doing: circling her, or flying outward, each a state of its own.</summary>
    private readonly StateMachine<IceSpecialAttack> _stage;

    /// <summary>Makes it, circling.</summary>
    public IceSpecialAttack()
    {
        _stage = new StateMachine<IceSpecialAttack>(this, new Circling());
    }

    /// <inheritdoc/>
    protected override string BeamShots => Data.Abilities.IceShots;

    /// <summary>An ice attack starts nothing while an ice light holds the first place of her shots.</summary>
    /// <param name="first">The light that holds that place; null where a shot of another sort holds it, or nothing.</param>
    /// <returns>True where it is refused.</returns>
    public override bool RefusedBy(SpecialAttack? first) => first is IceSpecialAttack;

    /// <inheritdoc/>
    protected override int HoldNow => _stage.Current is Circling ? _circleHold : HoldUpdates;

    /// <inheritdoc/>
    protected override void BeginOwn(bool facingRight, IReadOnlyList<SpecialAttack> lights, SamusValues values)
    {
        _stage.ChangeTo(new Circling());
        (Angle, Radius, Turn) = (Part * 64, values.IceSpecialAttackCircleRadius, facingRight ? 4 : -4);
        _circleHold = values.IceSpecialAttackCircleHoldUpdates;
    }

    /// <summary>Plays one update of an ice light: it circles her for its lifetime, then flies outward until it leaves the view.</summary>
    /// <param name="room">The room, whose view it leaves.</param>
    /// <param name="samus">Samus, whom it stays about wherever she goes.</param>
    protected override void StepLight(Room room, Player samus)
    {
        Place(samus, 0);
        _stage.Step();
    }

    /// <summary>It circles her.</summary>
    private sealed class Circling : State<IceSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<IceSpecialAttack> Step(IceSpecialAttack light)
        {
            light.Angle += light.Turn;
            if (light.OutFor < Lifetime)
                return this;

            // Their circling done, they fly outward.
            light.Radius = 40;
            light.Sound(((Player)light.Launcher!).Room, light.EndSound);
            return new FlyingOut();
        }
    }

    /// <summary>It flies outward until it leaves the view.</summary>
    private sealed class FlyingOut : State<IceSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<IceSpecialAttack> Step(IceSpecialAttack light)
        {
            Room room = ((Player)light.Launcher!).Room;
            if (light.HasLeftView(room))
            {
                light.Leave(room);
                return this;
            }

            light.Angle += light.Turn;
            light.GrowRing(8);
            return this;
        }
    }

    /// <summary>An ice light spent while it still circles is heard going as it is when its time is up.</summary>
    /// <param name="room">The room it was spent in.</param>
    protected override void OnEnded(Room room)
    {
        if (_stage.Current is Circling)
            Sound(room, EndSound);
    }
}
