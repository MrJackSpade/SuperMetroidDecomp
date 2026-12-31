using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An Evir: a seahorse that bobs up and down in the water, facing Samus, and throws the spine ball it holds at her
/// when she comes near. The ball is an enemy of its own, which grows back in the Evir's grip once it has flown far
/// out of view. The Evir's arms are a second visual.
/// </summary>
/// <remarks>
/// Its timelines are "body_left" and "body_right", and "arms_left" and "arms_right" for the visual named "Arms".
/// </remarks>
[ModOverridable]
public partial class Evir : Enemy
{
    /// <inheritdoc/>
    public override EvirValues Values => (EvirValues)base.Values;

    /// <inheritdoc/>
    protected override EvirValues NewValues() => new();

    /// <summary>How far it bobs each update, as a number of pixels.</summary>
    [Export]
    public virtual double BobSpeed { get; set; } = 0.5;

    /// <summary>How many updates it bobs one way before turning back.</summary>
    [Export]
    public virtual int BobUpdates { get; set; } = 64;

    /// <summary>
    /// How many updates its first bob lasts. Below nothing, the plain half of <see cref="BobUpdates"/>; the cartridge
    /// reads a number that belongs to another of the room's enemies, which a room gives here.
    /// </summary>
    [Export]
    public virtual int FirstBobUpdates { get; set; } = -1;

    /// <summary>The definition of its spine ball, a data file of the assets.</summary>
    [Export]
    public virtual string Spit { get; set; } = "";

    /// <summary>Its spine ball; null until it is in a room, and where the room had no place free for one.</summary>
    private EvirSpit? _spit;

    /// <summary>What plays its arms' timeline; null until it is in a room.</summary>
    private TimelinePlayer? _arms;

    /// <summary>The updates until it turns back in its bobbing.</summary>
    private Countdown _bob;

    /// <summary>Whether it bobs down, or up as it does first.</summary>
    private bool _bobsDown;

    /// <summary>Where it holds its spine ball.</summary>
    public virtual PixelPosition Grip =>
        PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole) + PixelOffset.FromWhole(Facing == Facing.Left ? -Values.GripAcross : Values.GripAcross, Values.GripDown);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        // Its arms stand just behind Samus, in front of its body.
        if (GetNodeOrNull<ActorVisual>("Arms") is { } arms)
            RoomDepth.Stand(arms, Standing.JustBehind);
        FaceSamus(restart: true);
        _bob = Countdown.Of((FirstBobUpdates >= 0 ? FirstBobUpdates : BobUpdates / 2) + 1);
        _spit = (EvirSpit)Room.Content.MakeEnemy(Spit);
        _spit.BeHeldBy(this);

        // The two are a group of their own: the ball goes, with no death, when the Evir is destroyed.
        if (Group.Length == 0)
            Group = Name.ToString();
        _spit.Group = Group;
        _spit.WhenGroupMemberDies = GroupEnd.Vanishes;
        _spit.Position = Grip;
        if (!Room.Spawn(_spit, from: this))
            _spit = null;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // While its spine ball is growing back it keeps facing the way it was.
        if (_spit is not { IsGrowingBack: true })
            FaceSamus(restart: false);
        Pixels speed = Pixels.FromNumber(BobSpeed);
        Position += new PixelOffset(Pixels.Zero, _bobsDown ? speed : -speed);
        _bob = _bob.Stepped();
        if (_bob.IsOver)
        {
            _bob = Countdown.Of(BobUpdates + 1);
            _bobsDown = !_bobsDown;
        }

        StepArms();
    }

    /// <inheritdoc/>
    /// <remarks>Its arms move on while a hurt holds its body still: they are not hurt with it.</remarks>
    protected override void WhileHurt() => StepArms();

    /// <summary>Moves its arms on by one update, where they are for the way it faces.</summary>
    protected virtual void StepArms()
    {
        if (_arms is null || GetNodeOrNull<ActorVisual>("Arms") is not { } arms)
            return;
        _arms.Step();
        arms.Position = new Vector2(Facing == Facing.Left ? -Values.ArmsAcross : Values.ArmsAcross, Values.ArmsDown);
        arms.Show(_arms.Shown);
    }

    /// <inheritdoc/>
    protected override void OnStatusBegan(string status)
    {
        // Frozen, its spine ball freezes with it, unless the ball is already on its way.
        if (status == Frozen && _spit is { IsDead: false, IsFlying: false })
            _spit.BeginStatus(Frozen, StatusUpdatesLeft);
    }

    /// <summary>Turns to face Samus, body and arms.</summary>
    /// <param name="restart">Whether its body's timeline starts over though it plays already; its arms' starts over only as they turn.</param>
    protected virtual void FaceSamus(bool restart)
    {
        Facing = TowardPlayer;
        Play(Facing == Facing.Left ? "body_left" : "body_right", restart);
        FrameTimeline arms = Timelines.Get(Facing == Facing.Left ? "arms_left" : "arms_right");
        if (_arms is null || _arms.Timeline != arms)
            _arms = new TimelinePlayer(arms);
    }
}
