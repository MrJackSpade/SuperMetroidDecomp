using Engine.Actors;
using Engine.Actors.Components;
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

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Zoa> _doing;

    /// <summary>A Zoa, hidden.</summary>
    public Zoa() => _doing = new StateMachine<Zoa>(this, new LyingHidden());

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
    protected override void Behave() => _doing.Step();

    /// <summary>It lies unseen where it was placed, until Samus is near across.</summary>
    private sealed class LyingHidden : State<Zoa>
    {
        /// <inheritdoc/>
        public override State<Zoa> Step(Zoa zoa)
        {
            if (!zoa.PlayerWithinAcross(zoa.Values.Reach))
                return this;
            zoa.Facing = zoa.TowardPlayer;
            zoa.Play(zoa.Facing == Facing.Left ? "rising_left" : "rising_right");
            return new Rising();
        }
    }

    /// <summary>It rises until it is level with Samus.</summary>
    private sealed class Rising : State<Zoa>
    {
        /// <inheritdoc/>
        public override State<Zoa> Step(Zoa zoa)
        {
            zoa.Visual?.SetShown(true);
            if (zoa.Target.Y.Whole < zoa.Position.Y.Whole)
            {
                zoa.Position -= new PixelOffset(Pixels.Zero, Pixels.FromNumber(zoa.Values.RiseSpeed));
                return this;
            }

            zoa.Play(zoa.Facing == Facing.Left ? "shooting_left" : "shooting_right");
            return new Shooting();
        }
    }

    /// <summary>It shoots straight across, until it is out of view.</summary>
    private sealed class Shooting : State<Zoa>
    {
        /// <inheritdoc/>
        public override State<Zoa> Step(Zoa zoa)
        {
            zoa.Position += new PixelOffset(zoa.Facing.Toward(zoa._speed), Pixels.Zero);
            if (zoa.Room.IsInView(zoa.Position.X.Whole, zoa.Position.Y.Whole))
                return this;

            // Back home it keeps where it lay within a pixel, the speed its timeline last gave it, and that timeline
            // if it shot left: it plays on unseen.
            zoa.Visual?.SetShown(false);
            zoa.Position = new PixelPosition(
                Pixels.FromParts(zoa._home.X.Whole, zoa.Position.X.Fraction), Pixels.FromParts(zoa._home.Y.Whole, zoa.Position.Y.Fraction));
            zoa.Facing = Facing.Left;
            zoa.Play("shooting_left");
            return new LyingHidden();
        }
    }
}
