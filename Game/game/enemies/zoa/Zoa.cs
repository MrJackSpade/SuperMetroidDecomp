using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Zoa: it lies hidden until Samus comes near across, rises until it is level with her, and then shoots across the
/// room the way she was, faster and faster. Once its middle has left the enemies' view it is back where it started,
/// hidden again.
/// Nothing in the room stops it.
/// </summary>
/// <remarks>
/// Its timelines are "rising_left", "rising_right", "shooting_left" and "shooting_right". A cue of the shooting
/// timeline, "speed:" and a number of pixels, sets how fast it shoots across from then on.
/// </remarks>
[ModOverridable]
public partial class Zoa : Enemy
{
    /// <inheritdoc/>
    public override ZoaValues Values => (ZoaValues)base.Values;

    /// <inheritdoc/>
    protected override ZoaValues NewValues() => new();

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It lies unseen where it was placed, until Samus is near across.</summary>
        Hidden,

        /// <summary>It rises until it is level with Samus.</summary>
        Rising,

        /// <summary>It shoots straight across, until it is out of view.</summary>
        Shooting,
    }

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>Where it was placed, which it is put back to once it is out of view.</summary>
    private PixelPosition _home;

    /// <summary>How fast it shoots across, in pixels an update, as its timeline's cue "speed:" last said.</summary>
    private Pixels _speed;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _home = Position;
        Facing = Facing.Left;
        Play("shooting_left");
        Visual?.SetShown(false);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue read = Cue.Of(cue);
        if (read.Name == "speed")
            _speed = Pixels.FromNumber(read.Number(1));
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Hidden:
                if (!PlayerWithinAcross(Values.Reach))
                    return;
                Facing = TowardPlayer;
                Play(Facing == Facing.Left ? "rising_left" : "rising_right");
                _doing = Doing.Rising;
                return;

            case Doing.Rising:
                Visual?.SetShown(true);
                if (Target.Y.Whole < Position.Y.Whole)
                {
                    Position -= new PixelOffset(Pixels.Zero, Pixels.FromNumber(Values.RiseSpeed));
                    return;
                }

                Play(Facing == Facing.Left ? "shooting_left" : "shooting_right");
                _doing = Doing.Shooting;
                return;

            case Doing.Shooting:
                Position += new PixelOffset(Facing.Toward(_speed), Pixels.Zero);
                if (Room.IsInView(Position.X.Whole, Position.Y.Whole))
                    return;
                // Back home it keeps where it lay within a pixel, the speed its timeline last gave it, and that timeline
                // if it shot left: it plays on unseen.
                Visual?.SetShown(false);
                Position = new PixelPosition(Pixels.FromParts(_home.X.Whole, Position.X.Fraction), Pixels.FromParts(_home.Y.Whole, Position.Y.Fraction));
                Facing = Facing.Left;
                Play("shooting_left");
                _doing = Doing.Hidden;
                return;

            default:
                throw new InvalidOperationException($"Undefined Zoa stage {_doing}.");
        }
    }
}
