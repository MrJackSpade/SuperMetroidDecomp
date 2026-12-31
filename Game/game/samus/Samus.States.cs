using Engine.Actors;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Schemes;

namespace Game;

/// <content>What several of her states, and what goes on beneath them, ask of her.</content>
public partial class Samus
{
    /// <summary>
    /// How many updates the cartridge's drained collapse, begun on its third picture as she is let fall, takes to bring
    /// her fall, facing left and facing right: what something else carrying her meanwhile has to end in for her to be
    /// taken back from it, and how long one let fall on her knees is held still (<see cref="LetFallDrained"/>).
    /// </summary>
    /// <returns>How many updates.</returns>
    protected virtual int LetFallUpdates() => Facing == Facing.Left ? 16 : 18;

    /// <summary>
    /// Gives her the hyper beam: her beam becomes it, with the charge, wave and plasma beams on and the others off. Her
    /// charge is kept as it stands, as the cartridge keeps it, until her flare, which the hyper beam counts back from
    /// where it stands, has counted its fast ring of sparks back onto its first picture (<see cref="SamusFlare"/>).
    /// </summary>
    public virtual void GiveHyperBeam()
    {
        // They are switched on, not collected: the cartridge's gift equips them and leaves what she has collected as it
        // was.
        foreach (string beam in new[] { Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.PlasmaBeam, Equipment.HyperBeam })
            Inventory.Lend(beam);

        foreach (string beam in new[] { Equipment.IceBeam, Equipment.Spazer })
        {
            if (Inventory.Owns(beam))
                Inventory.Switch(beam, false);
        }

        // The gift takes back the asking again of a charge's sound, as a beam shot does.
        ForgetChargingSoundResume();
    }

    /// <summary>The state she is left in as the scope lets go: crouched if she crouched, else at rest.</summary>
    /// <returns>The state.</returns>
    protected internal virtual PlayerState AtRestFromScope() => Form == Player.Crouching ? CrouchingState.Of(this) : StateAtRest();

    /// <summary>
    /// Whether a crystal flash can start, as a power bomb's blast ends where she lies: she is asked for one, she is moving neither up nor down, her
    /// energy is low, her reserves are empty, and she has enough of every ammunition. What she is doing does not matter.
    /// </summary>
    /// <returns>Whether it is so.</returns>
    protected virtual bool CrystalFlashStarts()
    {
        return Input.IsHeld(Actions.CrystalFlash) &&
            Velocity.Y.IsZero &&
            Inventory.Amount(Amounts.Energy) < Values.CrystalFlashEnergyBelow &&
            Inventory.Amount(Amounts.ReserveEnergy) == 0 &&
            CrystalFlashState.Ammunition.All(kind => Inventory.Amount(kind) >= Values.CrystalFlashAmmunition);
    }

    /// <summary>
    /// Moves her through one update of the flight, and says whether it is over: a rise gravity has slowed past rest
    /// becomes a fall from rest, and the flight is over, though this update of it is still played; her speed across
    /// always slows, and slowed past rest it is at rest; and only a free move upward keeps the flight for another update.
    /// A rise at rest is no move upward: the cartridge moves her down by nothing ($90:9127, $90:9440), which ends it.
    /// </summary>
    /// <returns>Whether it is so.</returns>
    protected internal virtual bool FlyFromLine()
    {
        bool over = TurnAtTop();
        Steering = Steering.Unsteered;
        Steer(Moves(GrappleReleasedState.Moves));
        MoveAcross();
        bool rising = IsRising && Velocity.Y < Pixels.Zero;
        MoveResult moved = MoveDownUnderGravity();
        return over || !rising || moved.Blocked;
    }

    /// <summary>
    /// Her aim in a moonwalk: diagonally as the angle actions ask, level with neither. With both held the one tested
    /// first wins: as the cartridge has it, angle-down as a moonwalk is taken up and while she faces left, angle-up
    /// while she faces right.
    /// </summary>
    /// <param name="angleDownFirst">Whether angle-down wins where both are held.</param>
    /// <returns>The aim.</returns>
    protected internal virtual Aim MoonwalkAim(bool angleDownFirst)
    {
        // Aiming up stands for both angles here, and is whichever of them is tested first: diagonally down as the moonwalk is taken
        // up and while she faces left, as the cartridge has it.
        bool aimUp = Input.IsHeld(Actions.AimUp);
        bool angleUp = aimUp || Input.IsHeld(Actions.AngleUp), angleDown = aimUp || Input.IsHeld(Actions.AngleDown);
        if (angleUp && angleDown)
            return angleDownFirst ? Aim.DiagonalDown : Aim.DiagonalUp;
        return angleUp ? Aim.DiagonalUp : angleDown ? Aim.DiagonalDown : Aim.Forward;
    }

    /// <summary>
    /// The spin she takes up now: the plain one wholly under a liquid that hinders her, else the screw attack's, else
    /// the space jump's, by what is switched on.
    /// </summary>
    /// <returns>"screw_attacking", "space_jumping" or "spin_jumping".</returns>
    protected internal virtual string SpinLook()
    {
        bool swamped = IsWhollyInLiquid;
        return !swamped && Inventory.Can(Abilities.ScrewAttack) ? "screw_attacking"
            : !swamped && Inventory.Can(Abilities.SpaceJump) ? "space_jumping"
            : "spin_jumping";
    }

    /// <summary>
    /// Whether she, spinning, faces a wall within reach of a jump off it, as a move across toward it
    /// would find, tried and not made: what a scheme commands the touch controls' wall jump by (#5254). Nothing of her is
    /// changed by it, as her own feel for the wall changes her, which finds the wall she jumps off.
    /// </summary>
    /// <returns>Whether it is so.</returns>
    protected virtual bool FacesWallWithinReach()
    {
        MoveResult tried = Room.Mover.TryAcross(Body, Facing.Toward(Pixels.FromWhole(Values.WallJumpReach)), BodyMoves, out _);
        return tried.Blocked && Math.Abs(tried.Moved.Whole) < Values.WallJumpReach;
    }

    /// <summary>
    /// Lets her fall from rest out of the front view, for a movement that goes on beneath it and finds no ground: she faces
    /// right, as the cartridge's fall faces left only out of a pose that does, and the front view faces neither way.
    /// </summary>
    /// <returns>The fall.</returns>
    protected internal virtual FallingState FallFromFrontView()
    {
        Facing = Facing.Right;
        FallFromRest();
        return FallingState.Of(this);
    }
}
