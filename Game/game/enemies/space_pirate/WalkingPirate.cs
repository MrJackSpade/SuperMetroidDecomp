using Engine.Mods;
using System.Globalization;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A walking Space Pirate: it patrols a stretch of floor, turning at walls, ledges and the ends of its beat. When
/// Samus is level with it, it stops and fires three lasers at her, high, middle and low. Some flinch when a shot comes
/// near.
/// </summary>
/// <remarks>
/// Its timelines are "walking_left", "walking_right", "looking_left", "looking_right", "fire_lasers_left",
/// "fire_lasers_right", "flinch_left" and "flinch_right". Their cues are "walk:&lt;left|right&gt;", which sets it
/// walking that way; "still", which stops it; "fire:&lt;left|right&gt;:&lt;height&gt;", which fires a laser that far
/// above its middle; and "choose", which has it fire again if Samus is still level, or else walk on. Its shot is
/// "laser".
/// </remarks>
[ModOverridable]
public partial class WalkingPirate : SpacePirate
{
    /// <inheritdoc/>
    public override WalkingPirateValues Values => (WalkingPirateValues)base.Values;

    /// <inheritdoc/>
    protected override WalkingPirateValues NewValues() => new();

    /// <summary>How far to either side of where it is placed its beat reaches, in pixels.</summary>
    [Export]
    public virtual int PatrolReach { get; set; } = 64;

    /// <summary>How fast its lasers fly, in pixels an update.</summary>
    [Export]
    public virtual int LaserSpeed { get; set; } = 4;

    /// <summary>Whether it flinches when one of Samus's shots comes near.</summary>
    [Export]
    public virtual bool FlinchesFromShots { get; set; }

    /// <summary>Whether it walks on its turns, as its timelines' cues "walk" and "still" last said.</summary>
    private bool _walking;

    /// <summary>Where across the room its beat ends on the left, in pixels.</summary>
    private int _leftPost;

    /// <summary>Where across the room its beat ends on the right, in pixels.</summary>
    private int _rightPost;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _leftPost = Position.X.Whole - PatrolReach;
        _rightPost = Position.X.Whole + PatrolReach;
        Play(Facing == Facing.Right ? "walking_right" : "walking_left");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "still":
                _walking = false;
                break;
            case "walk":
                _walking = true;
                Facing = parts[1] == "left" ? Facing.Left : Facing.Right;
                break;
            case "fire":
                Facing way = parts[1] == "left" ? Facing.Left : Facing.Right;
                int height = parts.Whole(2);
                PixelPosition muzzle = PixelPosition.FromWhole(Position.X.Whole + (way == Facing.Left ? -Values.MuzzleAhead : Values.MuzzleAhead), Position.Y.Whole - height);
                Fire("laser", muzzle, new PixelVelocity(way.Toward(Pixels.FromWhole(LaserSpeed)), Pixels.Zero));
                break;
            case "choose":
                bool samusRight = Target.X.Whole >= Position.X.Whole;
                if (IsLevelWithSamus)
                    Play(samusRight ? "fire_lasers_right" : "fire_lasers_left", restart: true);
                else
                    Play(samusRight ? "walking_left" : "walking_right", restart: true);
                break;
            default:
                base.OnCue(cue);
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_walking)
            Walk();
        if (!FlinchesFromShots)
            return;
        // It watches one thing: what holds the highest of her shots' places that holds anything, a shot or what a
        // shot left, and nothing else when that is far off.
        if (((IShoots)Room.Player).HighestShotStands(flyingOnly: false) is not { } shot
            || Math.Abs(shot.X.Whole - Position.X.Whole) >= Values.FlinchReach || Math.Abs(shot.Y.Whole - Position.Y.Whole) >= Values.FlinchReach)
        {
            return;
        }

        // Leftward with Samus in its own pixel, as the cartridge's flinch.
        Play(Position.X.Whole < Target.X.Whole ? "flinch_right" : "flinch_left", restart: true);
    }

    /// <summary>Whether Samus is near enough its own height to be fired on.</summary>
    protected virtual bool IsLevelWithSamus => PlayerWithinDown(Values.FiringBand);

    /// <summary>Walks one update the way it faces; it stops to fire, and stops to look about where its beat ends.</summary>
    [ModName("walk_beat")]
    protected virtual void Walk()
    {
        if (IsLevelWithSamus)
        {
            Play(Target.X.Whole >= Position.X.Whole ? "fire_lasers_right" : "fire_lasers_left", restart: true);
            return;
        }

        // It settles a pixel toward the floor each update, and walks only once it stands on it.
        if (!MoveDownBy(Pixels.FromWhole(1)).Blocked)
            return;

        // Left and right are not mirrors in the old game: each way has its own reach for a ledge and its own step. It
        // feels for the floor ahead by moving a pixel down where it would stand there, and back across: with no floor
        // there, it keeps that pixel, as on the cartridge.
        bool left = Facing == Facing.Left;
        Pixels here = Position.X;
        Position = new PixelPosition(here + Pixels.FromWhole(left ? -Values.LedgeReachLeft : Values.LedgeReachRight), Position.Y);
        bool floorAhead = MoveDownBy(Pixels.FromWhole(1)).Blocked;
        Position = new PixelPosition(here, Position.Y);
        if (floorAhead && !MoveAcrossBy(left ? -Pixels.FromNumber(Values.WalkSpeedLeft) : Pixels.FromNumber(Values.WalkSpeedRight)).Blocked)
        {
            bool withinBeat = left ? Position.X.Whole >= _leftPost : Position.X.Whole < _rightPost;
            if (withinBeat)
                return;
        }

        Play(left ? "looking_left" : "looking_right", restart: true);
    }
}
