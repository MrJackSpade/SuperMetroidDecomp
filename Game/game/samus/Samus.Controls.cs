using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game;

/// <summary>
/// Samus's part of how the player asks for things: she carries out the commands the control scheme gives (#5254), and settles
/// nothing of the controls. She tells the scheme how she stands (<see cref="SituationOf"/>), and the controls what happens to her
/// (<see cref="Followers"/>). What she is armed with is theirs, and she knows nothing of it (#5684).
/// </summary>
public partial class Samus
{
    /// <summary>The way she was launched away from a wall by the jump off it the scheme asked for, on this update; none otherwise.</summary>
    private Facing? _launchedAway;

    /// <summary>Whether her charge has been forgotten since the scheme was last told how she stands.</summary>
    private bool _chargeForgotten;

    /// <summary>Whether her weapons took the shot of her last update, held or let go.</summary>
    private bool _tookShot;

    /// <inheritdoc/>
    public override bool IsShotHeld(GameInput input) => new Shots(HandItems).AreHeld(input);

    /// <inheritdoc/>
    public override bool IsShotPressed(GameInput input) => new Shots(HandItems).ArePressedAfresh(input);

    /// <summary>The scheme says which shot a press of the update before comes to now, and marks it as kept.</summary>
    /// <inheritdoc/>
    public override bool IsShotKept(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.WasPressed(Commands.ShotKept);
    }

    /// <summary>
    /// Notes that the jump off a wall the scheme asked for launched her away from it, the way she now faces: the scheme holds that
    /// way for her for a while (#4854), from what it is told of her on the next update.
    /// </summary>
    internal virtual void HoldAwayFromWall() => _launchedAway = Facing;

    /// <summary>Whether her beam is the weapon she last fired by, charged as far as its special attack asks for.</summary>
    protected virtual bool IsChargedForSpecialAttack => Weapons.Selected?.Name == Arsenal.Beam && ChargedFor >= Values.SpecialAttackUpdates;

    /// <summary>Whether she can throw a spread of bombs: she can lay bombs and none of hers is out, a Power Bomb as much as a bomb.</summary>
    protected virtual bool CanThrowSpread => Inventory.Can(Abilities.LayBombs) && Weapons.PlacesHeld(Weapons.Named(Arsenal.Bomb).Pool) == 0;

    /// <summary>
    /// What the control schemes are given of her as she stands now (#5254), with play held to the cartridge's where
    /// <paramref name="heldToCartridge"/>: asked as each update's input is read, and as her update begins.
    /// </summary>
    /// <param name="heldToCartridge">Whether play is held to the cartridge's.</param>
    /// <returns>How she stands.</returns>
    internal virtual Schemes.SamusSituation SituationOf(bool heldToCartridge) => new()
    {
        State = State,
        Form = Form,
        Aim = Aim,
        Facing = Facing,
        OnGround = IsOnGround,
        InAnothersHands = State.InAnothersHands,
        Boosting = IsBoosting,
        MayCrawl = MayCrawl,
        Arm = State switch { JumpingState jump => jump.Arm, FallingState fall => fall.Arm, _ => AirArm.AtRest },
        SpinsTowardWall = State is SpinJumpingState && !heldToCartridge && FacesWallWithinReach(),
        LaunchedAway = _launchedAway,
        BothWaysReadAsOne = Decides(PlayerDecisions.BothAcrossReadAsOneWay),
        LineIsOut = Grapple is { IsOut: true },
        ScopeIsOpen = Xray is { IsOpen: true },
        ChargedForSpecialAttack = IsChargedForSpecialAttack,
        HasSpecialAttack = SpecialAttackBeam() is not null,
        // The spread asks for its own full charge, which need not be the beam's: a mod may charge the beam sooner.
        ChargedForSpread = Weapons.Selected is { Name: Arsenal.Beam, ChargeUpdates: > 0 } && ChargeReaches(Values.BombSpreadChargeUpdates),
        CanThrowSpread = Weapons.All.Any(weapon => weapon.Name == Arsenal.Bomb) && CanThrowSpread,
        ChargeWasForgotten = _chargeForgotten,
        TookShot = _tookShot,
        InputBefore = InputBefore,
        ShotIsHanded = _shotHanded,
        HeldToCartridge = heldToCartridge,
        Owns = HandItems.Keys.Where(item => Inventory.Capacity(item) > 0 || Inventory.IsOn(item)).ToHashSet(StringComparer.Ordinal),
        MayTake = HandItems.Keys.Where(new ItemInHand(Inventory).CanSelect).ToHashSet(StringComparer.Ordinal),
    };

    /// <summary>What the scheme was told of her last update is done with: it has settled this one by it, and what happens from here on it is told next.</summary>
    protected override void OnUpdateBegun() => (_launchedAway, _chargeForgotten, _tookShot) = (null, false, false);

    /// <summary>
    /// What the scheme tells her of her items is taken. In another's hands by now, or looking through her scope unless play is held
    /// to the cartridge's, she takes none of it, and the controls are told so.
    /// </summary>
    protected virtual void TakeItemCommands()
    {
        if (State.InAnothersHands || (State is XrayState && !CartridgePlay.Holds(Room.Session)))
        {
            foreach (ISamusFollower follower in Followers)
                follower.RefusedItems();
        }
        else if (Input.WasPressed(Commands.ForgetCharge))
        {
            // As the cartridge's HUD does, the charge is dropped with no sound, and with it the marks of a charge that a bomb
            // spread and the morph ball read: its sound is not hushed now or later. Her suit's colours are put back with it,
            // whatever glowed ($90:C545-$90:C5AE).
            ForgetCharge();
            ShowSuitColours();
        }
    }
}
