using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// A bomb jump: one of her own bombs going off against her throws her upward, and to one side when the bomb was off
/// to the other. The morph ball is thrown as it is; upright, she is thrown in the pose of a jump with her arm level,
/// facing as she did. Its first update only sets the rise. Then she rises out of her control: thrown to a side she
/// takes up whatever speed across she had and gains by the throw's own move values; a wall stops that speed and not
/// the rise. The throw is over at the top of the rise, the update after gravity has slowed it past rest, or at a
/// ceiling, and she is her own again: the ball, or in the jump she was thrown in. Ended by a ceiling she is still
/// rising, at the speed the throw had.
/// </summary>
public sealed class BombJumpingState : PlayerState, ISamusLook
{
    /// <summary>The name of the move values a bomb jump thrown to one side goes by.</summary>
    public const string Moves = "bomb_jumping";

    /// <summary>The name, in each medium's speeds, of the upward speed a bomb jump starts with.</summary>
    public const string Speed = "bomb_jump";

    /// <summary>The way the ball is thrown across: -1 left, 1 right, 0 straight up.</summary>
    private readonly int _across;

    /// <summary>Whether the throw has yet to set the ball rising.</summary>
    private bool _starting = true;

    /// <summary>
    /// Whether her input is asked again: from the update after the one on which her rise, as it stood before that
    /// update's move, was slower than a pixel an update.
    /// </summary>
    private bool _inputBack;

    /// <summary>
    /// A bomb jump throwing her the given way across: the ball, or upright. <paramref name="ballWasAirborne"/> says
    /// the ball was moving as one in the air when it was thrown, which it goes on counting as: the cartridge throws
    /// the ball in the pose it had.
    /// </summary>
    /// <param name="ball">The low form the ball was in as it was thrown, which it goes back into where the top of its rise or a ceiling ends the throw of a ball thrown from the ground.</param>
    public BombJumpingState(int across, bool upright = false, bool ballWasAirborne = false, CrawlingState? ball = null) =>
        (_across, Upright, MovesAsAirborne, Ball) = (Math.Sign(across), upright, upright || ballWasAirborne, ball);

    /// <summary>The low form the ball was in as it was thrown; none for an upright throw.</summary>
    public CrawlingState? Ball { get; }

    /// <summary>Whether she is thrown upright, in a jump's pose, and not as the ball.</summary>
    public bool Upright { get; }

    /// <summary>
    /// Whether she counts as moving through the air while thrown (<see cref="Samus.MovesAsAirborne"/>): upright she
    /// does, being in a jump's pose; the ball does only if it did when it was thrown, so that a ball thrown from the
    /// ground counts as on it all the way up.
    /// </summary>
    public bool MovesAsAirborne { get; }

    /// <inheritdoc/>
    public string Look => Upright ? "jumping" : "morph_ball";

    /// <summary>
    /// An upright throw whose jump's body did not fit stays asked for, as the cartridge keeps the bomb's request until
    /// her pose handling takes it or turns it down: it is tried again each update, crouched under a low ceiling too,
    /// and is thrown late once the body fits.
    /// </summary>
    public override bool WaitsWhenItDoesNotFit => Upright;

    /// <summary>
    /// Each time it is tried, an upright throw is turned down for good if what she is doing by then refuses a bomb's
    /// throw, as a jump or a turn does (<see cref="Samus.TakesUprightBombJump"/>), or if that update's input asks
    /// her for another pose (<see cref="Samus.AsksAnotherPose"/>): the cartridge drops the bomb's request as her
    /// input names a pose that is not the one she is in, and that pose is hers. The ball's is never turned down.
    /// </summary>
    public override bool StillInterrupts(Player owner, int waited, PlayerState? asked) =>
        !Upright || (owner is Samus { TakesUprightBombJump: true } samus && !samus.AsksAnotherPose(asked));

    /// <summary>
    /// Upright she is thrown in the jump's body, fitted as the cartridge fits a larger pose: with no room for it she
    /// is not thrown, and with none above or below she is put in the crouch. The body is hers at once, as the
    /// cartridge sets the size of the jump pose it throws her in as it puts her in it. The ball is thrown as it is.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) =>
        Upright ? new FormAsked(owner.FormOr(Player.Jumping), AroundMiddle: true, AtOnce: true) : null;

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        if (Upright)
            owner.Aim = Aim.Forward;
    }

    /// <summary>
    /// Thrown upright, once her input is asked again she keeps the throw's pose only with the way behind her, up,
    /// down and both angle buttons let go, and either the way she faces held or neither the jump nor the attack: as
    /// the cartridge's jump pose with the arm level keeps itself. Anything else ends the throw, and she is in the
    /// jump she was thrown in. The ball's throw asks nothing here.
    /// </summary>
    public override PlayerState? Asked(Player owner)
    {
        if (!Upright || !_inputBack)
            return this;
        GameInput input = owner.Input;
        bool facesRight = owner.Facing == Facing.Right;
        bool ahead = input.IsHeld(facesRight ? GameAction.Right : GameAction.Left);
        bool behind = input.IsHeld(facesRight ? GameAction.Left : GameAction.Right);
        bool aims = input.IsHeld(GameAction.Up) || input.IsHeld(GameAction.Down) || input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AngleDown);
        bool keeps = !behind && !aims && (ahead || (!input.IsHeld(GameAction.Jump) && !input.IsHeld(GameAction.Attack)));
        return keeps ? this : Thrown();
    }

    /// <summary>
    /// The throw ends as her input is read, before the update's movement: on that update she moves as the jump she is
    /// then in, as the cartridge ends the throw in its input phase. Until her input is asked again nothing ends it so.
    /// </summary>
    public override bool GivesWayBeforeMoving(Player owner, PlayerState asked) => Upright && _inputBack;

    /// <summary>What she is once the throw is over: the ball, or the jump she was thrown in, falling.</summary>
    private PlayerState Thrown() => Upright ? new JumpingState(keepsSpeed: true) : new CrawlingState();

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        if (_starting)
        {
            // The start sets the rise and moves the ball nowhere.
            owner.Rise(owner.Medium.Speed(Speed));
            _starting = false;
            return null;
        }

        if (_across != 0)
        {
            Facing toward = _across > 0 ? Facing.Right : Facing.Left;
            owner.Steer(owner.Moves(Moves));
            owner.Velocity = owner.Velocity.WithX(toward.Toward(owner.Velocity.X.Abs()));
            owner.MoveAcross();
        }

        // At the top the rise becomes a fall from rest and the throw is over before the ball moves; thrown to a side,
        // it goes on unsteered.
        if (owner.TurnAtTop())
        {
            if (_across != 0)
                owner.Steering = Steering.Unsteered;
            return RiseEnded();
        }

        // Her input is asked again from the next update once her rise, before this update's move, is slower than a
        // pixel an update.
        if (owner.IsRising && owner.Velocity.Y.Abs().Whole == 0)
            _inputBack = true;
        if (!owner.IsRising)
            return Thrown();

        // A ceiling ends the throw and not the rise: she is her own again still rising at the speed it had, and
        // meets the ceiling once more on her next update, which is what sets her falling from rest.
        MoveResult up = owner.MoveDownUnderGravity(keepsSpeedWhenStopped: true);
        return up.Blocked ? RiseEnded() : null;
    }

    /// <summary>
    /// What she is once the top of the rise or a ceiling has ended the throw. The ball thrown from the ground has
    /// kept the ground's pose it was thrown in, rolling if it rolled, so its next update is the ground's: it rolls
    /// on by the ground's values, is not pressed down, and only then falls from rest in the air. So it goes back
    /// into the low form it was in, off the ground. Anything else is what any throw's end leaves.
    /// </summary>
    private PlayerState RiseEnded()
    {
        if (!MovesAsAirborne && Ball is { } ball)
        {
            ball.ComeBackOffGround();
            return ball;
        }

        return Thrown();
    }
}
