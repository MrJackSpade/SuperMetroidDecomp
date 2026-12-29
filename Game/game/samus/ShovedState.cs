using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.Shared;

namespace Game;

/// <summary>
/// Samus thrown aside by Ridley as he leaves Ceres, in the knockback's look: she is carried toward the nearer side of
/// the screen as a knockback carries her, falling fast, until a wall stops her, and is then set down as a knockback
/// sets her down. Only her movement is taken: she is still in control, and chooses what she has selected as ever.
/// </summary>
[ModOverridable]
public partial class ShovedState : PlayerState, IPlayerLook
{
    /// <summary>How fast she falls, in pixels each update.</summary>
    private const int FallSpeed = 5;

    /// <summary>How far the shove has got, each stage of it a state of its own.</summary>
    private readonly StateMachine<ShovedState> _stage;

    /// <summary>Samus, as the step of its stage is given her this update.</summary>
    private Player _shoved = null!;

    /// <summary>The state the step of its stage answered this update; none where she stays shoved.</summary>
    private PlayerState? _next;

    /// <summary>Makes it, in the first of its stages.</summary>
    public ShovedState()
    {
        _stage = new StateMachine<ShovedState>(this, new Starting());
    }

    /// <summary>The side of the screen she is carried toward, chosen on the first update; the way she faces is not changed.</summary>
    private Facing _toward;

    /// <summary>How far up taking the knockback's form moved her middle, to keep her feet where they were.</summary>
    private int _lift;

    /// <summary>Whether this update's movement was the first that carried her.</summary>
    private bool _firstPush;

    /// <summary>Whether this update's movement was the shove's first, which only sets it up.</summary>
    private bool _started;

    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => "knocked_back";

    /// <summary>She cannot attack, as the cartridge's knockback pose she is shoved in does not shoot.</summary>
    public override bool CanAttack => false;

    /// <summary>A knockback waits through the shove, as the cartridge's knockback pose she is shoved in refuses one.</summary>
    public override bool HoldsOffInterruptions => true;

    /// <summary>
    /// The knockback's form, the upright one, taken with no feeling for room, as the cartridge sets the knockback pose
    /// outright; her middle is then moved so her feet stay where they were.
    /// </summary>
    /// <param name="owner">Samus as Ridley passes her; the form asked for is the same whatever she is.</param>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Player.Standing, Unfitted: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        // Her body keeps the shape it had until her next update, so it still says how tall she was. She is lifted by it
        // on her first update in the shove, as the cartridge sets the knockback's pose in that update's movement.
        _lift = owner.HalfHeightOf(Player.Standing) - owner.Body.Rect.Height / 2;
    }

    /// <summary>Her input asks nothing of the shove: the knockback pose's one way out, the damage boost, is refused while it lasts.</summary>
    /// <param name="owner">Samus, whose input is not looked at.</param>
    /// <returns>Null: nothing was asked.</returns>
    public override PlayerState? Asked(Player owner) => null;

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        _shoved = owner;
        _started = _stage.Current is Starting;
        _stage.Step();
        return _next;
    }

    /// <summary>Its first update, which chooses its side and carries her nowhere.</summary>
    private sealed class Starting : State<ShovedState>
    {
        /// <inheritdoc/>
        public override State<ShovedState> Step(ShovedState shove)
        {
            Player owner = shove._shoved;
        // The first update takes the knockback's pose, her feet where they were, chooses the side, by where she
        // is on the screen, and starts her falling.
        owner.Position += PixelOffset.FromWhole(0, -shove._lift);
        int onScreen = owner.Position.X.Whole - owner.Room.Camera.Left;
        shove._toward = onScreen < owner.Room.Camera.View.Width / 2 ? Facing.Left : Facing.Right;
        owner.Velocity = new PixelVelocity(owner.Velocity.X, Pixels.FromWhole(FallSpeed));
        shove._firstPush = true;
        shove._stage.ChangeTo(new Pushing());
        shove._next = null;
        return shove._stage.Current;
        }
    }

    /// <summary>She is carried across, falling, until a wall stops her.</summary>
    private sealed class Pushing : State<ShovedState>
    {
        /// <inheritdoc/>
        public override State<ShovedState> Step(ShovedState shove)
        {
            Player owner = shove._shoved;
        // Carried across as a knockback carries her, toward the shove's side and not the way she faces: her
        // speed across goes on changing by the knockback's move values, and a dash she kept carries her on top.
        bool first = shove._firstPush;
        shove._firstPush = false;
        owner.Steer(owner.Moves(KnockedBackMoves));
        owner.Velocity = owner.Velocity.WithX(shove._toward.Toward(owner.Velocity.X.Abs()));
        if (owner.MoveAcross().Blocked)
        {
            // Met on the first update that carries her, the wall lines her feet up with the form she had
            // before the shove once more, as the cartridge's does by her pose before the knockback's.
            if (first && shove._lift != 0)
            {
                owner.Position += PixelOffset.FromWhole(0, -shove._lift);
                owner.Room.Camera.ShiftWherePlayerStoodDown(-shove._lift);
            }

            owner.Velocity = owner.Velocity.WithY(Pixels.Zero);
            shove._stage.ChangeTo(new SettingDown());
            shove._next = null;
            return shove._stage.Current;
        }

        owner.Velocity = owner.Velocity.WithY(Pixels.FromWhole(FallSpeed));
        owner.MoveDown();
        shove._next = null;
        return shove._stage.Current;
        }
    }

    /// <summary>Stopped, she is pressed to the ground and stands, or falls where there is none.</summary>
    private sealed class SettingDown : State<ShovedState>
    {
        /// <inheritdoc/>
        public override State<ShovedState> Step(ShovedState shove)
        {
            Player owner = shove._shoved;
            // Stopped, she is still in the knockback's pose, which sets her down as a knockback that has run out
            // does: pressed down once, and standing if that met ground, or falling.
            if (!owner.MoveDownBy(owner.SpeedAcross.Abs() + Pixels.FromWhole(1)).Blocked)
            {
                shove._next = FallingState.Of(owner, offFloor: true);
                return shove._stage.Current;
            }
            owner.Land(Pixels.Zero);
            shove._next = StandingState.Of(owner);
            return shove._stage.Current;
        }
    }

    /// <summary>
    /// After each update but the first she is steered again and her momentum ends, a dash's speed left, as the
    /// cartridge's knockback pose does when nothing is asked of it.
    /// </summary>
    /// <param name="owner">Samus, once the update has moved her.</param>
    /// <returns>Null: the shove goes on.</returns>
    public override PlayerState? Unasked(Player owner)
    {
        if (!_started)
        {
            owner.Steering = Steering.Steered;
            owner.EndMomentum();
        }

        return null;
    }
}
