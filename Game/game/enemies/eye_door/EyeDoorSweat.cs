using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A drop of the sweat of an eye door's eye. It is thrown out and falls, gaining speed downward each update. A wall
/// across only stops its way across and a ceiling its rise; it ends where it comes down onto terrain, leaving its
/// splash there. Ending on Samus it is simply gone.
/// </summary>
/// <remarks>
/// Its data names its "gravity", the speed it gains downward each update, and its "splash_effect", the data file of
/// the timeline its splash plays.
/// </remarks>
[ModOverridable]
public partial class EyeDoorSweat : ValuedProjectile<EyeDoorSweatValues>
{
    /// <summary>Its speed, which its fall adds to.</summary>
    private PixelVelocity _speed;

    /// <summary>It moves itself, across and then down, and meets terrain its own way: the speed it was thrown with is its own to keep.</summary>
    /// <param name="room">The room it is thrown in, whose content its values are read from.</param>
    protected override void OnLaunched(Room room)
    {
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        MoveAcrossMeetingTerrain(room, _speed.X);
        bool stopped = MoveDownMeetingTerrain(room, _speed.Y);
        if (stopped && !_speed.Y.IsNegative)
        {
            if (Values.SplashEffect.Length > 0)
                room.Spawn(Effect.Of(FrameTimeline.Read(room.Content, Values.SplashEffect), Position));
            Leave(room);
            return;
        }

        _speed = _speed.WithY(_speed.Y + Pixels.FromNumber(Values.Gravity));
    }
}
