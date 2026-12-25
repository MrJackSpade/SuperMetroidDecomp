using Engine.Mods;
using System.Globalization;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A wall Space Pirate: it clings to one wall of a shaft, climbing up and down by chance. When Samus is level with it,
/// it fires a laser across at her and leaps in an arc to the wall opposite.
/// </summary>
/// <remarks>
/// Its timelines are "moving_up_left_wall", "moving_down_left_wall", "moving_up_right_wall" and
/// "moving_down_right_wall", "fire_and_jump_left" and "fire_and_jump_right", and "landed_on_left_wall" and
/// "landed_on_right_wall". Their cues are "on_wall:&lt;left|right&gt;", which sets it climbing that wall;
/// "climb:&lt;down&gt;", which climbs that many pixels and turns it back where its way is blocked; "choose_climb",
/// which picks up or down by chance; "attacking", which stops it; "fire:&lt;left|right&gt;", which fires across;
/// "prepare_jump:&lt;left|right&gt;", which sets up its leap; and "jump:&lt;left|right&gt;", which launches it toward
/// that wall. Its shot is "laser".
/// </remarks>
[ModOverridable]
public partial class WallPirate : SpacePirate
{
    /// <inheritdoc/>
    public override WallPirateValues Values => (WallPirateValues)base.Values;

    /// <inheritdoc/>
    protected override WallPirateValues NewValues() => new();

    /// <summary>The wall it starts on.</summary>
    [Export]
    public virtual Facing Wall { get; set; } = Facing.Left;

    /// <summary>How fast its lasers fly, in pixels an update.</summary>
    [Export]
    public virtual int LaserSpeed { get; set; } = 4;

    /// <summary>Whether its leap is the slower of the two.</summary>
    [Export]
    public virtual bool SlowJump { get; set; }

    /// <summary>How far across its leap carries it, in pixels: the width of its shaft.</summary>
    [Export]
    public virtual int JumpSpan { get; set; } = 96;

    /// <summary>What it is doing, as its timelines' cues set it.</summary>
    protected internal enum Doing
    {
        /// <summary>It climbs its wall, and attacks when Samus is level with it.</summary>
        Climbing,

        /// <summary>It holds to its wall while it fires and readies its leap.</summary>
        Attacking,

        /// <summary>It is in the air, on its way to the wall opposite.</summary>
        Leaping,
    }

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>Whether it climbs up its wall, and not down.</summary>
    private bool _climbsUp;

    /// <summary>The middle of the half oval its leap follows, in the room's pixels: halfway across its shaft, at the height it leaped from.</summary>
    private (int X, int Y) _arcCentre;

    /// <summary>
    /// Where on its leap it is, in 256ths of a turn: a quarter turn at the left wall and three quarters at the right,
    /// none between them at the top.
    /// </summary>
    private int _arcAngle;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play(Wall == Facing.Right ? "moving_down_right_wall" : "moving_down_left_wall");
        SnapToWall();
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        Facing side = parts.Length > 1 && parts[1] == "right" ? Facing.Right : Facing.Left;
        switch (parts[0])
        {
            case "on_wall":
                _doing = Doing.Climbing;
                Wall = side;
                break;
            case "climb":
                if (MoveDownBy(Pixels.FromWhole(parts.Whole(1))).Blocked)
                {
                    _climbsUp = !_climbsUp;
                    Play(ClimbTimeline, restart: true);
                }

                break;
            case "choose_climb":
                _climbsUp = Random.Draw().Part(0, 1) == 1;
                Play(ClimbTimeline, restart: true);
                break;
            case "attacking":
                _doing = Doing.Attacking;
                break;
            case "fire":
                PixelPosition muzzle = PixelPosition.FromWhole(Position.X.Whole + (side == Facing.Left ? -Values.MuzzleAhead : Values.MuzzleAhead), Position.Y.Whole - Values.MuzzleAbove);
                // A laser that takes a place asks for its sound a second time, as the cartridge's wall pirate does; one
                // with no place free in the room is not made, and is not heard.
                Projectile laser = Fire("laser", muzzle, new PixelVelocity(side.Toward(Pixels.FromWhole(LaserSpeed)), Pixels.Zero));
                if (Room.Launched.Has(laser))
                    Sound(Shot("laser").Sound);
                break;
            case "prepare_jump":
                _arcCentre = (Position.X.Whole + (side == Facing.Left ? -JumpSpan / 2 : JumpSpan / 2), Position.Y.Whole);
                _arcAngle = side == Facing.Right ? Turns.PerTurn / 4 : 3 * Turns.PerTurn / 4;
                break;
            case "jump":
                _doing = Doing.Leaping;
                Wall = side;
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_doing == Doing.Climbing)
        {
            if (PlayerWithinDown(Values.DetectionBand))
                Play(Wall == Facing.Left ? "fire_and_jump_right" : "fire_and_jump_left", restart: true);
            return;
        }

        if (_doing != Doing.Leaping)
            return;
        // The leap is half an oval, from one wall up and over to the other, its points the cartridge's short products.
        // The arc sets only its whole pixels; the parts of a pixel it had are kept, as the cartridge keeps them.
        Position = new PixelPosition(
            Position.X.WithWhole(_arcCentre.X + CartridgeAngles.CircleSine(_arcAngle + Turns.PerTurn / 2, JumpSpan / 2).Whole),
            Position.Y.WithWhole(_arcCentre.Y - CartridgeAngles.CircleCosine(_arcAngle, JumpSpan / 4).Whole));
        int turn = SlowJump ? Values.SlowJumpTurn : Values.FastJumpTurn;
        int shortBy = SlowJump ? Values.SlowJumpShortBy : 0;
        bool right = Wall == Facing.Right;
        _arcAngle = Turns.Wrap(_arcAngle + (right ? -turn : turn));
        if (_arcAngle != (right ? 3 * Turns.PerTurn / 4 - shortBy : Turns.PerTurn / 4 + shortBy))
            return;
        Play(right ? "landed_on_right_wall" : "landed_on_left_wall", restart: true);
        SnapToWall();
    }

    /// <summary>The name of its climbing timeline for its wall and the way it climbs.</summary>
    protected virtual string ClimbTimeline => $"moving_{(_climbsUp ? "up" : "down")}_{Wall.Word()}_wall";

    /// <summary>
    /// Puts it against the wall it has reached: less than eleven pixels into its block it goes back to the half
    /// block it is in, the block's start or its middle, and further in it goes on to the next block's start.
    /// </summary>
    protected virtual void SnapToWall()
    {
        int x = Position.X.Whole;
        int within = ((x % Values.BlockSize) + Values.BlockSize) % Values.BlockSize;
        int start = x - within;
        int half = Values.BlockSize / 2;
        Position = new PixelPosition(Position.X.WithWhole(within < Values.BlockSize * 11 / 16 ? start + within / half * half : start + Values.BlockSize), Position.Y);
    }
}
