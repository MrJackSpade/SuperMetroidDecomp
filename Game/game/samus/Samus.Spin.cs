using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// What play needs to know of how far a wall jump's pictures have got: the cartridge has it strike, and times her screw
/// attack's glow, by them. She counts it herself, once an update as her update ends. A spin jump's
/// own pictures are counted by its state (<see cref="SpinJumpingState.CountedPicture"/>), which her visual shows.
/// </summary>
public partial class Samus
{
    /// <summary>Which spin a wall jump goes into once its launch has been shown.</summary>
    private enum WallJumpSpin
    {
        /// <summary>None yet: it is still launching.</summary>
        None,

        /// <summary>The plain spin.</summary>
        Plain,

        /// <summary>The space jump's.</summary>
        Space,

        /// <summary>The screw attack's.</summary>
        Screw,
    }

    /// <summary>The wall jump last counted, to tell a new one from the one going on; null with none under way.</summary>
    private WallJumpingState? _wallJumpSeen;

    /// <summary>
    /// Whether her wall jump made her body the screw attack this update: it stays the wall jump's though she lands
    /// within the update, as the cartridge's pose did as she met the blocks in her way.
    /// </summary>
    private bool _wallJumpScrews;

    /// <summary>The pictures left of its launch, each held the longer in a liquid as any of hers is (#5060).</summary>
    private PictureCount _wallJumpLaunch;

    /// <summary>The spin her wall jump has gone into, chosen once as its launch runs out.</summary>
    private WallJumpSpin _wallJumpSpin;

    /// <summary>
    /// The look of the wall jump she is in, the spin it has gone into once its launch has been shown; null with no
    /// wall jump under way.
    /// </summary>
    public virtual string? WallJumpLook => _wallJumpSeen is null ? null : _wallJumpSpin switch
    {
        WallJumpSpin.Screw => "wall_jump_screw",
        WallJumpSpin.Space => "wall_jump_space",
        WallJumpSpin.Plain => "wall_jump_spinning",
        _ => "wall_jumping",
    };

    /// <summary>
    /// The sound of the spin she is in, as the cartridge picks it to ask for again; null when she is in none. A spin
    /// jump's is its look's. A wall jump's is the plain spin's through its launch, and from then on that of the spin
    /// it went into.
    /// </summary>
    public virtual string? SpinSound => State switch
    {
        WallJumpingState when _wallJumpSeen is not null => _wallJumpSpin switch
        {
            WallJumpSpin.Screw => Sounds.ScrewAttack,
            WallJumpSpin.Space => Sounds.SpaceJump,
            _ => Sounds.SpinJump,
        },
        SpinJumpingState spin => spin.ShownSound,
        _ => null,
    };

    /// <summary>
    /// A wall jump's body is an attack once its spin is shown, from the update after its launch has run out: the
    /// screw attack's where it went into that spin, else the charged spin's where her charge has reached it, whether
    /// it went into the plain spin or the space jump's. Its launch is harmless, charged or not. The cartridge's wall
    /// jump says so as its movement begins, by how far its pictures have got.
    /// </summary>
    protected virtual void StrikeInWallJump()
    {
        _wallJumpScrews = false;
        if (State is not WallJumpingState || _wallJumpSpin == WallJumpSpin.None)
            return;
        if (_wallJumpSpin == WallJumpSpin.Screw && Power(HitKinds.ScrewAttack) is { } screw)
            (screw.IsActive, _wallJumpScrews) = (true, true);
        else if (_wallJumpSpin != WallJumpSpin.Screw && ChargeReachesSpin && Power(HitKinds.ChargedSpin) is { } charged)
            charged.IsActive = true;
    }

    /// <summary>
    /// A block a bomb breaks is broken by her body only as the cartridge's bomb block allows ($84:CE83): at the speed
    /// booster's full count, in a shinespark, or in a spin jump's screw attack. A wall jump's screw attack is not one
    /// of its poses, so it does not break such a block, though it strikes enemies, nor does it as she lands out of it.
    /// Every other block her body's kinds break, it breaks.
    /// </summary>
    /// <param name="power">What makes her body an attack: the boost, a spark, or the screw attack.</param>
    /// <param name="type">The block's type, by the kinds of hit that break it.</param>
    protected override bool BodyBreaks(BodyPower power, BlockType type)
    {
        if (!type.BrokenBy.Contains(new HitKind(HitKinds.Bomb)))
            return true;
        return BodyBreaksBombBlock(power.Name, power.IsActive);
    }

    /// <summary>Whether her body breaks a block a bomb breaks (<see cref="BodyBreaks"/>).</summary>
    /// <param name="power">What makes her body an attack, by its name.</param>
    /// <param name="active">Whether it does now, as her movement left it.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool BodyBreaksBombBlock(string power, bool active) => !(power == HitKinds.ScrewAttack && _wallJumpScrews);

    /// <summary>
    /// Counts her wall jump on by one update, as her update ends. As its launch runs out the spin it goes into is chosen,
    /// once: the plain one with her head under a liquid and no gravity suit, else the screw attack's, else the space
    /// jump's, by what is switched on.
    /// </summary>
    protected virtual void CountWallJump()
    {
        if (State is not WallJumpingState jump)
        {
            (_wallJumpSeen, _wallJumpLaunch, _wallJumpSpin) = (null, PictureCount.Over, WallJumpSpin.None);
            return;
        }

        if (!ReferenceEquals(jump, _wallJumpSeen))
        {
            (_wallJumpSeen, _wallJumpLaunch, _wallJumpSpin) = (jump, PictureCount.Begin(this, Values.WallJumpLaunchPictures), WallJumpSpin.None);
            return;
        }

        _wallJumpLaunch = _wallJumpLaunch.Stepped(this);
        if (_wallJumpLaunch.IsOver && _wallJumpSpin == WallJumpSpin.None)
        {
            _wallJumpSpin = !Inventory.Can(Abilities.FreeInLiquid) && IsWhollyInLiquid ? WallJumpSpin.Plain
                : Inventory.Can(Abilities.ScrewAttack) ? WallJumpSpin.Screw
                : Inventory.Can(Abilities.SpaceJump) ? WallJumpSpin.Space
                : WallJumpSpin.Plain;
        }
    }

    /// <summary>
    /// Play resuming in a wall jump puts her in a spin from its first picture, as the cartridge's handler for a wall
    /// jump as play resumes sets her picture whatever it was ($91:E633, $91:E894): the screw attack's spin with the
    /// screw attack on (picture 23), else the plain spin (picture 3), whatever else is switched on or wherever she is.
    /// So a launch is cut short, a space jump's spin turns plain, and one switched on or off on the pause's pages
    /// follows it. The handler sets only her picture, so that picture is held for what the one showing had left. From
    /// her next update the spin strikes, glows and sounds as one gone into from the launch does ($90:A734).
    /// </summary>
    protected virtual void RestartWallJumpSpin()
    {
        // The wall jump is the one counted: its count ran at the end of each update, the last before the pause's too.
        if (State is not WallJumpingState)
            return;
        _wallJumpLaunch = PictureCount.Over;
        _wallJumpSpin = Inventory.Can(Abilities.ScrewAttack) ? WallJumpSpin.Screw : WallJumpSpin.Plain;
        Visual?.ShowFirstPictureForTimeLeft();
    }

    /// <summary>
    /// VARIA's speedkeep (#3029): out of a plain jump, a fall or a spin, a landing with speed across runs on at it, as
    /// the patch lands her in the running pose when she has momentum.
    /// </summary>
    /// <param name="from">What she lands out of; out of anything but these she lands as ever.</param>
    public override bool KeepsSpeedLanding(PlayerState from) =>
        from is JumpingState or FallingState or WallJumpingState or SpinJumpingState &&
        Game.Settings.CartridgePlay.Allows(Room.Session, Speedkeep);

    /// <summary>Where the game decides so, an angle held is read before the way behind in such a fall (<see cref="Decisions.FallTakesAngleBeforeBehind"/>).</summary>
    public override bool HoldsAimReadBeforeBehindFalling => IsAngleHeld(Input) && Decides(Decisions.FallTakesAngleBeforeBehind);

    /// <summary>A turn aimed diagonally is not kept by the way held where the game decides so (<see cref="Decisions.AimedTurnIsNotKept"/>).</summary>
    public override bool TurnIsKeptByTheWayHeld =>
        State is not TurningState { BegunAiming: Aim.DiagonalUp or Aim.DiagonalDown } || !Decides(Decisions.AimedTurnIsNotKept);

    /// <summary>With the player's TURN AIMING DOWN on (#5401), down held with the way behind turns her in a fall whatever her stance.</summary>
    public override bool TurnsFallingWithDownHeld =>
        Game.Settings.CartridgePlay.Allows(Room.Session, TurnAimingDown);

    /// <summary>VARIA's respin (#3028): a fresh press of jump in a plain jump or a fall starts a spin. Off by default.</summary>
    [Configuration("Gameplay:Respin", Key = "PlaySettings:Respin", Order = 80, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Gameplay:Respin", Layout = "Modern", Order = 80, Group = "menu_group_movement")]
    protected virtual partial bool Respin { get; }

    /// <summary>VARIA's speedkeep (#3029): a landing with speed across runs on at that speed. Off by default.</summary>
    [Configuration("Gameplay:Speedkeep", Key = "PlaySettings:Speedkeep", Order = 90, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Gameplay:Speedkeep", Layout = "Modern", Order = 90, Group = "menu_group_movement")]
    protected virtual partial bool Speedkeep { get; }

    /// <summary>VARIA's infinite Space Jump (#3030): no window of falling speed for the Space Jump. Off by default.</summary>
    [Configuration("Gameplay:InfiniteSpaceJump", Key = "PlaySettings:InfiniteSpaceJump", Order = 100, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Gameplay:InfiniteSpaceJump", Layout = "Modern", Order = 100, Group = "menu_group_movement")]
    internal virtual partial bool InfiniteSpaceJump { get; }

    /// <summary>
    /// Turning in the air with down held (#5401): falling aiming straight down, or with the arm out, down held with the way
    /// behind turns Samus, where the cartridge's falls on the way she faces. On by default.
    /// </summary>
    [Configuration("Gameplay:TurnAimingDown", Key = "PlaySettings:TurnAimingDown", Default = true, Order = 110, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Gameplay:TurnAimingDown", Layout = "Modern", Order = 110, Group = "menu_group_movement")]
    protected virtual partial bool TurnAimingDown { get; }
}
