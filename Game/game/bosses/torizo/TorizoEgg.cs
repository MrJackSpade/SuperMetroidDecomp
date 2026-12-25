using Engine.Actors;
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

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It bounces about as an egg, and hatches where it is.</summary>
        Bouncing,

        /// <summary>The hatchling charges level until a wall stops it.</summary>
        Charging,

        /// <summary>The hatchling drops to the floor.</summary>
        Dropping,
    }

    /// <summary>What it is doing.</summary>
    private Doing _doing;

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
                _doing = Doing.Charging;
                break;
            default:
                base.OnOwnCue(room, cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Move(Room room)
    {
        Pixels gain = Pixels.FromNumber(Values.Quickening);
        switch (_doing)
        {
            case Doing.Bouncing:
                if (++_age == Values.HatchUpdates)
                {
                    ShowTimeline(_laid == Facing.Right ? "hatching_right" : "hatching_left");
                    Speed = Speed.WithX(_facing.Toward(Pixels.FromWhole(1)));
                    return;
                }

                if (MoveAcrossMeetingTerrain(room, Speed.X))
                {
                    Speed = Speed.WithX(-Speed.X);
                    _facing = _facing.Opposite();
                }

                if (MoveDownMeetingTerrain(room, Speed.Y) && !Speed.Y.IsNegative)
                    Speed = new PixelVelocity(Dragged(Speed.X, Pixels.FromNumber(Values.BounceDrag)), -Speed.Y);
                Speed = Speed.WithY(Speed.Y + gain);
                if (IsRunaway(Speed.Y))
                    Leave(room);
                break;

            case Doing.Charging:
                if (MoveAcrossMeetingTerrain(room, Speed.X))
                {
                    _doing = Doing.Dropping;
                    Speed = Speed.WithY(Pixels.Zero);
                    break;
                }

                Speed = Speed.WithX(_facing == Facing.Right ? Speed.X + gain : Speed.X - gain);
                break;

            case Doing.Dropping:
                if (MoveDownMeetingTerrain(room, Speed.Y))
                {
                    Moving = false;
                    ShowTimeline(_facing == Facing.Right ? "break_right" : "break_left");
                    break;
                }

                Speed = Speed.WithY(Speed.Y + gain);
                break;

            default:
                throw new InvalidOperationException($"A Torizo's egg has nothing to do called {_doing}.");
        }
    }
}
