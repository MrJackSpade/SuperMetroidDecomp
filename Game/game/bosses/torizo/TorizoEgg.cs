using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// An egg from Golden Torizo's chest. It bounces about, turning at walls, until it hatches; the hatchling charges
/// level, faster and faster, the way the egg was last going, drops where a wall stops it, and breaks on the floor.
/// </summary>
/// <remarks>
/// Its timelines are "hatching_left", "hatching_right", "hatched_left", "hatched_right", "break_left" and
/// "break_right". The cue "hatch" of a hatching timeline brings the hatchling out, and "charge" sets it off.
/// </remarks>
[ModOverridable]
public partial class TorizoEgg : CuedProjectile
{
    /// <inheritdoc/>
    public override TorizoEggValues Values => (TorizoEggValues)base.Values;

    /// <inheritdoc/>
    protected override TorizoEggValues NewValues() => new();

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<TorizoEgg> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public TorizoEgg()
    {
        _doing = new StateMachine<TorizoEgg>(this, new Bouncing());
    }

    /// <summary>The way the Torizo faced as it was laid, which says the timeline it hatches by.</summary>
    private Facing _laid = Facing.Left;

    /// <summary>The way it goes across: turned about by each wall it bounces off.</summary>
    private Facing _facing = Facing.Left;

    /// <summary>How many updates it has bounced for.</summary>
    private int _age;

    /// <summary>Tells it which way the Torizo faced as it was laid.</summary>
    /// <param name="facing">The way it faced, and the egg first goes.</param>
    public virtual void Laid(Facing facing) => (_laid, _facing) = (facing, facing);

    /// <inheritdoc/>
    protected override void OnOwnCue(Room room, Cue cue)
    {
        switch (cue[0])
        {
            case "hatch":
                ShowTimeline(_facing == Facing.Right ? "hatched_right" : "hatched_left");
                break;
            case "charge":
                _doing.ChangeTo(new Charging());
                break;
            default:
                base.OnOwnCue(room, cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Move(Room room)
    {
        _doing.Step();
    }

    /// <summary>It bounces about as an egg, and hatches where it is.</summary>
    private sealed class Bouncing : State<TorizoEgg>
    {
        /// <inheritdoc/>
        public override State<TorizoEgg> Step(TorizoEgg egg)
        {
            Room room = egg.Room;
            Pixels gain = Pixels.FromNumber(egg.Values.Quickening);
            if (++egg._age == egg.Values.HatchUpdates)
            {
                egg.ShowTimeline(egg._laid == Facing.Right ? "hatching_right" : "hatching_left");
                egg.Speed = egg.Speed.WithX(egg._facing.Toward(Pixels.FromWhole(egg.Values.HatchSpeed)));
                return egg._doing.Current;
            }

            if (egg.MoveAcrossMeetingTerrain(room, egg.Speed.X))
            {
                egg.Speed = egg.Speed.WithX(-egg.Speed.X);
                egg._facing = egg._facing.Opposite();
            }

            if (egg.MoveDownMeetingTerrain(room, egg.Speed.Y) && !egg.Speed.Y.IsNegative)
                egg.Speed = new PixelVelocity(egg.Dragged(egg.Speed.X, Pixels.FromNumber(egg.Values.BounceDrag)), -egg.Speed.Y);
            egg.Speed = egg.Speed.WithY(egg.Speed.Y + gain);
            if (egg.IsRunaway(egg.Speed.Y))
                egg.Leave(room);
            return egg._doing.Current;
        }
    }

    /// <summary>The hatchling charges level until a wall stops it.</summary>
    private sealed class Charging : State<TorizoEgg>
    {
        /// <inheritdoc/>
        public override State<TorizoEgg> Step(TorizoEgg egg)
        {
            Room room = egg.Room;
            Pixels gain = Pixels.FromNumber(egg.Values.Quickening);
            if (egg.MoveAcrossMeetingTerrain(room, egg.Speed.X))
            {
                egg._doing.ChangeTo(new Dropping());
                egg.Speed = egg.Speed.WithY(Pixels.Zero);
                return egg._doing.Current;
            }

            egg.Speed = egg.Speed.WithX(egg._facing == Facing.Right ? egg.Speed.X + gain : egg.Speed.X - gain);
            return egg._doing.Current;
        }
    }

    /// <summary>The hatchling drops to the floor.</summary>
    private sealed class Dropping : State<TorizoEgg>
    {
        /// <inheritdoc/>
        public override State<TorizoEgg> Step(TorizoEgg egg)
        {
            Room room = egg.Room;
            Pixels gain = Pixels.FromNumber(egg.Values.Quickening);
            if (egg.MoveDownMeetingTerrain(room, egg.Speed.Y))
            {
                egg.Moving = false;
                egg.ShowTimeline(egg._facing == Facing.Right ? "break_right" : "break_left");
                return egg._doing.Current;
            }

            egg.Speed = egg.Speed.WithY(egg.Speed.Y + gain);
            return egg._doing.Current;
        }
    }
}
