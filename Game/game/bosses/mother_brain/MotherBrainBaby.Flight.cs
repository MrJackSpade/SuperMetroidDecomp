using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// How it flies: drawn toward a place, closing on one, and swooping along a heading.
/// </content>
public partial class MotherBrainBaby
{
    /// <summary>Draws it toward a place.</summary>
    /// <param name="target">The place in the room.</param>
    /// <param name="divisor">How gently it is drawn, from 1, the hardest, to 16: its pull is its distance from the place over this.</param>
    /// <param name="wrongWayKick">What more turns it about each update it flies away from the place across, out of view.</param>
    protected virtual void FlyToward(PixelPosition target, int divisor, Pixels wrongWayKick) =>
        Velocity = GradualFlight.Toward(Position, Velocity, target, divisor, wrongWayKick, Room.Camera.View);

    /// <summary>Whether it is over a place, give or take <paramref name="reach"/> pixels beyond its own.</summary>
    /// <param name="place">The place in the room.</param>
    /// <param name="reach">How far past its own size the place may lie, across and down, in pixels.</param>
    /// <returns>True while it is over the place.</returns>
    protected virtual bool IsAt(PixelPosition place, int reach) =>
        GradualFlight.IsOver(Position, place, reach + Values.Reach, reach + Values.Reach);

    /// <summary>
    /// Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns
    /// whether it is there, across and down.
    /// </summary>
    /// <param name="target">The place in the room, whose whole pixels are asked.</param>
    /// <param name="gain">How much speed it gains toward the place each update, across and down apart, up to five pixels.</param>
    /// <returns>True once it is there.</returns>
    protected virtual bool CloseOn(PixelPosition target, Pixels gain)
    {
        (bool there, PixelVelocity speed) = GradualFlight.Closing(Position, Velocity, target, gain, stopsAcrossOnIt: false);
        Velocity = speed;
        return there;
    }

    /// <summary>
    /// Flies it along a heading that turns toward a heading and stops there, at a speed that moves toward a speed.
    /// Headings are in 256ths of a 256th of a turn, from straight down toward the right.
    /// </summary>
    /// <param name="turn">How much is taken off its heading this update, which turns it back toward straight down.</param>
    /// <param name="target">The heading it turns no further than.</param>
    /// <param name="speed">The speed it moves toward, by an eighth of a pixel an update.</param>
    protected virtual void Swoop(int turn, int target, Pixels speed)
    {
        Pixels step = Values.SwoopSpeedStep;
        if (_speed != speed)
            _speed = speed < _speed ? (_speed - step < speed ? speed : _speed - step) : (_speed + step > speed ? speed : _speed + step);
        int full = Turns.PerTurn * 256;
        int turned = _heading - turn;
        int ahead = ((turned - target) % full + full + full / 2) % full - full / 2;
        _heading = ahead >= 0 ? ((turned % full) + full) % full : target;
        // Each part is the speed in 256ths of a pixel along the heading's coarse sine, as the cartridge splits it.
        int angle = Turns.Wrap(_heading >> 8);
        Velocity = CartridgeAngles.AlongHeadingFromDown(CartridgeAngles.In256ths(_speed), angle);
    }
}
