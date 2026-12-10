using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;

namespace Game;

/// <summary>
/// Super Metroid Redux, where Samus answers the REDUX page's three options: its physics (#4291), what she moves in,
/// how she lands, turns, falls, rolls and wall jumps, and the lift of Redux's backflip; its Heavy Physics (#4820),
/// what she moves in and her bombs' fuse; and its cooldowns (#4819), how long her beams and missiles wait between
/// shots. Each holds only while its option does (<see cref="ReduxPhysics.Holds"/>, <see cref="ReduxWeight.Holds"/>,
/// <see cref="ReduxCooldown.Holds"/>); otherwise she is the cartridge's.
/// </summary>
public partial class Samus
{
    /// <summary>Whether Redux's physics hold for her now.</summary>
    public bool IsOnReduxPhysics => ReduxPhysics.Holds(Room.Session);

    /// <summary>Whether Redux's Heavy Physics holds for her now.</summary>
    public bool IsOnReduxWeight => ReduxWeight.Holds(Room.Session);

    /// <summary>Whether Redux's cooldowns hold for her now.</summary>
    public bool IsOnReduxCooldown => ReduxCooldown.Holds(Room.Session);

    /// <summary>Her mediums under each of Redux's options that change them, by which hold, made from her own the first time they are needed.</summary>
    private readonly Dictionary<(bool Physics, bool Weight), PlayerMedium[]> _reduxMediums = [];

    /// <summary>
    /// Her own mediums, or with the changes of Redux's physics (<see cref="ReduxPhysics.MediumsFrom"/>), of its Heavy
    /// Physics (<see cref="ReduxWeight.MediumsFrom"/>), or of both, the Heavy Physics' written over the physics', as
    /// the patch is laid over Redux.
    /// </summary>
    protected override IReadOnlyList<PlayerMedium> MediumsInForce
    {
        get
        {
            (bool Physics, bool Weight) held = (IsOnReduxPhysics, IsOnReduxWeight);
            if (held is (false, false))
                return base.MediumsInForce;
            if (!_reduxMediums.TryGetValue(held, out PlayerMedium[]? mediums))
            {
                IEnumerable<PlayerMedium> physics = held.Physics ? ReduxPhysics.MediumsFrom(Mediums) : Mediums;
                _reduxMediums[held] = mediums = held.Weight ? [.. ReduxWeight.MediumsFrom(physics)] : [.. physics];
            }

            return mediums;
        }
    }

    /// <summary>The wait after a shot: under Redux's cooldowns, Redux's (<see cref="ReduxCooldown.WaitAfter"/>).</summary>
    protected internal override int CooldownAfter(WeaponStats weapon, bool charged) =>
        IsOnReduxCooldown ? ReduxCooldown.WaitAfter(weapon, Inventory, charged) : base.CooldownAfter(weapon, charged);

    /// <summary>The wait after a shot fired by holding: under Redux's cooldowns, Redux's (<see cref="ReduxCooldown.HeldWaitAfter"/>).</summary>
    protected internal override int HeldCooldownAfter(WeaponStats weapon) =>
        IsOnReduxCooldown ? ReduxCooldown.HeldWaitAfter(weapon, Inventory) : base.HeldCooldownAfter(weapon);

    /// <summary>
    /// Lays the fuse Redux's Heavy Physics gives the bombs and power bombs she lays ($90:BF9B): fifty updates, or less
    /// where another rule has left a bomb less (the instant bomb of Redux's physics).
    /// </summary>
    private void FuseHeavily(WeaponStats weapon, IReadOnlyList<Projectile> shots)
    {
        if (weapon.Name == Arsenal.Bomb)
        {
            foreach (Projectile bomb in shots)
                bomb.EndsWithin(ReduxWeight.BombFuse);
        }
        else if (weapon.Name == Arsenal.PowerBomb)
        {
            foreach (PowerBomb bomb in shots.Cast<PowerBomb>())
                bomb.ShortenFuse(ReduxWeight.BombFuse);
        }
    }

    /// <summary>
    /// Under Redux she holds still while she settles from a landing out of a spin, a wall jump, a jump aiming level
    /// with her arm out or steering ahead, or a fall aiming level ($90:FA00): the patch skips standing's movement
    /// while the pose before her landing's is one of those.
    /// </summary>
    public override bool HoldsStillLanding(PlayerState from) => IsOnReduxPhysics && from switch
    {
        SpinJumpingState or WallJumpingState => true,
        JumpingState jump => jump.Stance.Aim == Aim.Forward && jump.Stance.Arm != AirArm.AtRest,
        FallingState fall => (fall.Stance?.Aim ?? Aim) == Aim.Forward,
        _ => false,
    };

    /// <summary>
    /// Her turn's pictures: under Redux her turn standing with her arm level is two updates and two of one, and every
    /// other turn three of one ($91:B3BB-$91:B47F).
    /// </summary>
    public override int[] TurnPicturesFor(PlayerState turn) => !IsOnReduxPhysics ? Values.TurnPictures
        : turn is TurningState { Crouched: false } && Aim == Aim.Forward ? ReduxPhysics.StandingTurnPictures : ReduxPhysics.OtherTurnPictures;

    /// <summary>Under Redux a fall off a floor keeps the speed down she had ($91:EFFA).</summary>
    public override bool KeepsSpeedOffFloor => IsOnReduxPhysics;

    /// <summary>Under Redux the spring ball rolling on the ground counts as running for her dash and her boost ($90:854D, $90:9774).</summary>
    public override bool DashBuildsRolling => IsOnReduxPhysics && Inventory.IsOn(Equipment.SpringBall);

    /// <summary>Under Redux the spring ball falls as it moves in its own jump ($91:BA11, poses 7D and 7E).</summary>
    public override bool FallsInLowFormAsInJump => IsOnReduxPhysics && Inventory.IsOn(Equipment.SpringBall);

    /// <summary>Under Redux the jump's first pose has no list of its own: its gathering listens to nothing (poses 4B and 4C).</summary>
    public override bool JumpGatheringListens => !IsOnReduxPhysics;

    /// <summary>Under Redux a wall jump is steered as any jump is, with no push of its own away from the wall ($90:9005).</summary>
    public override bool WallJumpGoesOnUnsteered => !IsOnReduxPhysics;

    /// <summary>Under Redux the safety a hurt left her outlasts her body's attacks on what she touches ($A0:9A90, $A0:A096).</summary>
    public override bool AttackEndsSafety => !IsOnReduxPhysics;

    /// <summary>Under Redux quicksand and fast sandfalls pull her as the patch has them (<see cref="ReduxPhysics.SandPull"/>).</summary>
    protected override (Pixels Pull, Pixels RiseLimit) SandPull(BlockType sand, bool moving, bool eased, Pixels pull, Pixels riseLimit) =>
        IsOnReduxPhysics ? ReduxPhysics.SandPull(sand.File, moving, eased, pull, riseLimit) : (pull, riseLimit);

    /// <summary>The game's one rule a block hurts under: Redux's, under which the Wrecked Ship's heavy spikes hurt before Phantoon is beaten.</summary>
    protected internal override bool HoldsRule(string rule) => rule == ReduxPhysics.Rule
        ? IsOnReduxPhysics
        : throw new InvalidOperationException($"The game has no rule \"{rule}\" for a block to hurt under.");

    /// <summary>How near a wall must be for her to wall jump off it now.</summary>
    internal int WallJumpReachNow => IsOnReduxPhysics ? ReduxPhysics.WallJumpReach : Values.WallJumpReach;

    /// <summary>How long her shinespark's windup lasts now.</summary>
    internal int ShinesparkWindupNow => IsOnReduxPhysics ? ReduxPhysics.ShinesparkWindupUpdates : Values.ShinesparkWindupUpdates;

    /// <summary>How long a knockback from an enemy or its shot lasts now.</summary>
    private int HitKnockbackUpdates => IsOnReduxPhysics ? ReduxPhysics.EnemyKnockbackUpdates : Values.KnockbackUpdates;

    /// <summary>Whether she ends her momentum turning in a spin without losing her boost: under Redux ($91:F66F).</summary>
    private bool _boostOutlastsMomentum;

    /// <summary>
    /// Ends her momentum as a spin turns her: the dash is added into her speed, and her boost ends with it, except
    /// under Redux, which keeps the boost through the turn.
    /// </summary>
    internal void EndMomentumTurningInSpin()
    {
        _boostOutlastsMomentum = IsOnReduxPhysics;
        try
        {
            EndMomentum();
        }
        finally
        {
            _boostOutlastsMomentum = false;
        }
    }

    /// <summary>
    /// Whether her input asks for Redux's quick morph: the item cancel and down held together curl her up out of
    /// standing aiming level, a run aiming diagonally down, a jump aiming level with her arm out or aiming down, any
    /// fall, and a stop at a wall facing left aiming diagonally down, as Redux's lists have it (poses 01, 02, 11, 12,
    /// 13, 14, 17, 18, 6B, 6C, the falls and D2).
    /// </summary>
    private bool QuickMorphAsked(PlayerState current, Engine.Input.GameInput input) =>
        IsOnReduxPhysics && MayCrawl && input.IsHeld(Actions.ItemCancel) && input.IsHeld(Engine.Input.GameAction.Down) && current switch
        {
            StandingState => Aim == Aim.Forward,
            RunningState => Aim == Aim.DiagonalDown,
            JumpingState jump => Aim is Aim.Down or Aim.DiagonalDown || (Aim == Aim.Forward && jump.Arm == AirArm.Out),
            FallingState => true,
            WallStoppedState => Facing == Facing.Left && Aim == Aim.DiagonalDown,
            _ => false,
        };

    /// <summary>
    /// The count of updates her damage boost has lifted her for, which the patch keeps at $05D5: begun at nought by
    /// her standing, and at one by a shinespark's crash.
    /// </summary>
    private int _backflipCount;

    /// <summary>Whether she went into a damage boost on this update by her input, which lifts her six pixels as it begins.</summary>
    private bool _backflipBegun;

    /// <summary>
    /// Lets her go into a damage boost carrying her away from the way she faces, as Redux's release from Draygon does
    /// ($90:E2E9): the pose is set outright, not asked for, so the boost lifts her only as it goes on.
    /// </summary>
    internal void PutIntoDamageBoost() => ChangeState(new DamageBoostState(Facing.Opposite(), knockbackLeft: 0));

    /// <summary>Marks a shinespark's crash in the backflip's count, as Redux's crash does on each of its updates ($90:D34C).</summary>
    internal void MarkCrashForBackflip() => _backflipCount = 1;

    /// <summary>
    /// Lifts her as Redux's damage boost does, once her update has moved her ($A0:FF00): on the update she goes into
    /// it, six pixels, her way up or down turned down at the speed she had; on each update of it after, by its count
    /// (<see cref="ReduxPhysics.BackflipLift"/>). Moving as she stands begins the count again.
    /// </summary>
    private void LiftInDamageBoost()
    {
        bool begun = _backflipBegun;
        _backflipBegun = false;
        if (!IsOnReduxPhysics)
            return;
        if (MovedAs is StandingState)
            _backflipCount = 0;
        if (State is not DamageBoostState)
            return;
        if (begun)
        {
            HeadDown();
            MoveDownBy(Pixels.FromWhole(-ReduxPhysics.BackflipFirstLift));
            return;
        }

        _backflipCount++;
        int lift = ReduxPhysics.BackflipLift(_backflipCount);
        if (lift > 0)
            MoveDownBy(Pixels.FromWhole(-lift));
    }

    /// <summary>
    /// Turns a horizontal shinespark that a slope has lifted her onto, the way it flies held, into a run at full boost,
    /// as Redux's restart does ($94:B1F0): a dash of nine pixels, her momentum and her boost's last stage, her body an
    /// attack of the boost's, and two pixels up.
    /// </summary>
    internal PlayerState RunOnFromSpark()
    {
        BeGivenDash(DashSpeed.WithWhole(ReduxPhysics.SparkRestartDash));
        HasMomentum = true;
        BoostFully();
        _stridesLeft = Values.BoostStrideCounts[FullBoostStage];
        Velocity = Velocity.WithY(Pixels.Zero);
        MoveDownBy(Pixels.FromWhole(-ReduxPhysics.SparkRestartLift));
        if (Power(HitKinds.SpeedBoost) is { } boost)
            boost.IsActive = true;
        return new RunningState();
    }

    /// <summary>The picture of the spring ball's roll on the ground the boost's count is at under Redux, and the updates it has left.</summary>
    private int _rollAt, _rollLeft = 1;

    /// <summary>Whether she began this update rolling on the ground in the spring ball under Redux, whose roll counts the boost's stages.</summary>
    private bool _rolledFromStart;

    /// <summary>
    /// Moves the spring ball's roll on the ground on by one update under Redux ($90:F6A0, $90:F6DA): each picture lasts
    /// three updates less her dash's whole pixels, seven under water without the gravity suit, at least one; it holds
    /// while her own speed across has no part of a pixel; and each roll completed counts as a stride of a run toward
    /// her boost.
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
        if (++_rollAt < ReduxPhysics.RollPictures)
            return;
        _rollAt = 0;
        _ = CountCompletedStride();
    }

    /// <summary>How long a picture of the spring ball's roll lasts now under Redux.</summary>
    private int RollPictureLength => ReduxPhysics.RollPictureLength(DashSpeed.Whole,
        Room.Liquid is { } liquid && liquid.Type.Name == WaterName && IsWhollyInLiquid && !Inventory.IsOn(Equipment.GravitySuit));
}
