using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Engine.Values;

namespace Game;

/// <summary>
/// How Samus moves where a decision of how she does is answered otherwise than the cartridge's way
/// (<see cref="Decisions"/>), as Super Metroid Redux's physics answer them (#4291).
/// </summary>
public partial class Samus
{
    /// <summary>Her turn's pictures: her turn standing with her arm level has its own, and every other turn the turn's.</summary>
    /// <param name="turn">The turn she makes: on the ground, standing or crouched, or in the air.</param>
    /// <returns>How many updates each picture of it lasts, in order.</returns>
    public override int[] TurnPicturesFor(PlayerState turn) =>
        turn is TurningState { Crouched: false } && Aim == Aim.Forward ? Values.StandingTurnPictures : Values.TurnPictures;

    /// <summary>
    /// Ends her momentum as a spin turns her, and her boost with it, the dash added into her speed already; unless the
    /// rule keeps them. The cartridge ends both by the one call ($91:DE53) that Redux leaves out ($91:F66F), so there
    /// her boost ends where her momentum next does, as any run's: landing at rest, or in a turn on the ground.
    /// </summary>
    internal void EndMomentumTurningInSpin()
    {
        if (!Decides(Decisions.BoostOutlastsSpinTurn))
            EndMomentum();
    }

    /// <summary>
    /// The count of updates her damage boost has lifted her for, which the patch keeps at $05D5: begun at nought by
    /// her standing, and at one by a shinespark's crash.
    /// </summary>
    private int _backflipCount;

    /// <summary>Whether she went into a damage boost on this update by her input, which lifts her six pixels as it begins.</summary>
    private bool _backflipBegun;

    /// <summary>
    /// Lets her go as Draygon does: standing, or with the rule in a damage boost carrying her away from the way she faces
    /// ($90:E2E9), whose pose is set outright, not asked for, so that the boost lifts her only as it goes on.
    /// </summary>
    public void BeReleased() =>
        ChangeState(Decides(Decisions.DraygonLetsGoInDamageBoost) ? new DamageBoostState(Facing.Opposite(), knockbackLeft: 0) : new StandingState());

    /// <summary>Marks a shinespark's crash in the damage boost's count, as Redux's crash does on each of its updates ($90:D34C).</summary>
    internal void MarkCrashForBackflip() => _backflipCount = 1;

    /// <summary>
    /// Lifts her as a damage boost does with the rule, once her update has moved her ($A0:FF00): on the update she goes
    /// into it, six pixels, her way up or down turned down at the speed she had; on each update of it after, by its count
    /// (<see cref="SwitchedRules.BackflipLift"/>). Moving as she stands begins the count again.
    /// </summary>
    private void LiftInDamageBoost()
    {
        bool begun = _backflipBegun;
        _backflipBegun = false;
        if (!Decides(Decisions.DamageBoostLifts))
            return;
        if (MovedAs is StandingState)
            _backflipCount = 0;
        if (State is not DamageBoostState)
            return;
        if (begun)
        {
            HeadDown();
            MoveDownBy(Pixels.FromWhole(-SwitchedRules.BackflipFirstLift));
            return;
        }

        _backflipCount++;
        int lift = SwitchedRules.BackflipLift(_backflipCount);
        if (lift > 0)
            MoveDownBy(Pixels.FromWhole(-lift));
    }

    /// <summary>
    /// Turns a horizontal shinespark that a slope has lifted her onto, the way it flies held, into a run at full boost
    /// ($94:B1F0): a dash of nine pixels, her momentum and her boost's last stage, her body an attack of the boost's, and
    /// two pixels up.
    /// </summary>
    internal PlayerState RunOnFromSpark()
    {
        BeGivenDash(DashSpeed.WithWhole(SwitchedRules.SparkRestartDash));
        HasMomentum = true;
        BoostFully();
        _stridesLeft = Values.BoostStrideCounts[FullBoostStage];
        Velocity = Velocity.WithY(Pixels.Zero);
        MoveDownBy(Pixels.FromWhole(-SwitchedRules.SparkRestartLift));
        if (Power(HitKinds.SpeedBoost) is { } boost)
            boost.IsActive = true;
        return new RunningState();
    }

    /// <summary>
    /// What firing does by the rules: a bomb laid on the ground as an instant one goes off on the next update ($90:F750),
    /// and a Super Missile fired straight down in the air sends her up at three pixels an update, the part of a pixel of
    /// her speed kept ($90:FAA0).
    /// </summary>
    /// <param name="weapon">What was fired, known by its name in her arsenal.</param>
    /// <param name="shots">What the firing launched: the bomb, or bombs, whose fuse is cut short.</param>
    private void FireByRules(WeaponStats weapon, IReadOnlyList<Projectile> shots)
    {
        if (Decides(Decisions.InstantBomb) && weapon.Name == Arsenal.Bomb && IsOnGround)
        {
            foreach (Projectile bomb in shots)
                bomb.EndsWithin(SwitchedRules.InstantBombFuse);
        }
        else if (Decides(Decisions.SuperMissileRecoil) && weapon.Name == Arsenal.SuperMissile && !IsOnGround && Aim == Aim.Down)
        {
            Rise(Pixels.FromParts(SwitchedRules.SuperMissileRecoil, Velocity.Y.Abs().Fraction));
        }
    }

    /// <summary>The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.</summary>
    /// <remarks>
    /// Counted here and not by a <see cref="PictureCount"/>: the roll comes round again, each picture's length is taken
    /// from her speed as it begins, and the count is held, not stepped, while her speed has no part of a pixel.
    /// </remarks>
    private int _rollAt, _rollLeft = 1;

    /// <summary>Whether she began this update rolling on the ground in the spring ball where the roll counts as a run, counting the boost's stages.</summary>
    private bool _rolledFromStart;

    /// <summary>
    /// Moves the spring ball's roll on the ground on by one update where it counts as a run ($90:F6A0, $90:F6DA): each
    /// picture lasts three updates less her dash's whole pixels, seven under water without the gravity suit, at least
    /// one; it holds while her own speed across has no part of a pixel; and each roll completed counts as a stride of a
    /// run toward her boost.
    /// </summary>
    private void StepRoll()
    {
        if (Velocity.X.Abs().Fraction == 0)
        {
            _rollLeft = 1;
            return;
        }

        if (--_rollLeft > 0)
            return;
        _rollLeft = RollPictureLength;
        if (++_rollAt < SwitchedRules.RollPictures)
            return;
        _rollAt = 0;
        _ = CountCompletedStride();
    }

    /// <summary>How long a picture of the spring ball's roll lasts now.</summary>
    private int RollPictureLength => SwitchedRules.RollPictureLength(DashSpeed.Whole,
        Room.Liquid is { } liquid && liquid.Type.Name == WaterName && IsWhollyInLiquid && !Inventory.Can(Abilities.FreeInLiquid));
}
