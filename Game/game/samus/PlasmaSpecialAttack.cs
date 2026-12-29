using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.World;

namespace Game;

/// <summary>A light of the plasma beam's special attack: the ring of four turns about her as it swells out, draws in and bursts away out of the view.</summary>
[ModOverridable]
public partial class PlasmaSpecialAttack : SpecialAttack
{
    /// <summary>What its ring is doing: swelling, drawing in, or bursting away, each a state of its own.</summary>
    private readonly StateMachine<PlasmaSpecialAttack> _stage;

    /// <summary>Makes it, its ring swelling.</summary>
    public PlasmaSpecialAttack()
    {
        _stage = new StateMachine<PlasmaSpecialAttack>(this, new Swelling());
    }

    /// <inheritdoc/>
    protected override string BeamShots => Data.Abilities.PlasmaShots;

    /// <summary>A plasma attack starts nothing while a plasma light holds the first place of her shots.</summary>
    /// <param name="first">The light that holds that place; null where a shot of another sort holds it, or nothing.</param>
    /// <returns>True where it is refused.</returns>
    public override bool RefusedBy(SpecialAttack? first) => first is PlasmaSpecialAttack;

    /// <summary>A plasma light holds her weapons and drops her charge before it is looked at whether it has gone.</summary>
    protected override bool HoldsAsItGoes => true;

    /// <inheritdoc/>
    protected override void BeginOwn(bool facingRight, IReadOnlyList<SpecialAttack> lights, SamusValues values)
    {
        _stage.ChangeTo(new Swelling());
        (Angle, Radius, Turn) = (Part * 64, 40, facingRight ? 4 : -4);
    }

    /// <summary>Plays one update of a plasma light, turning about her: its ring swells, draws in, and bursts away out of the view.</summary>
    /// <param name="room">The room, whose view it leaves.</param>
    /// <param name="samus">Samus, whom it stays about wherever she goes.</param>
    protected override void StepLight(Room room, Player samus)
    {
        Place(samus, 0);
        Angle += Turn;
        _stage.Step();
    }

    /// <summary>Its ring swells out.</summary>
    private sealed class Swelling : State<PlasmaSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<PlasmaSpecialAttack> Step(PlasmaSpecialAttack light)
        {
            light.GrowRing(4);
            return light.Radius >= 192 ? new DrawingIn() : this;
        }
    }

    /// <summary>Its ring draws in.</summary>
    private sealed class DrawingIn : State<PlasmaSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<PlasmaSpecialAttack> Step(PlasmaSpecialAttack light)
        {
            light.Radius -= 4;
            return light.Radius < 45 ? new BurstingAway() : this;
        }
    }

    /// <summary>Its ring bursts away, out of the view.</summary>
    private sealed class BurstingAway : State<PlasmaSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<PlasmaSpecialAttack> Step(PlasmaSpecialAttack light)
        {
            Room room = ((Player)light.Launcher!).Room;
            if (light.HasLeftView(room))
                light.Leave(room);
            else
                light.GrowRing(4);
            return this;
        }
    }
}
