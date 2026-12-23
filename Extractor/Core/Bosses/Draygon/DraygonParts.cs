using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Bosses.Draygon;

/// <summary>Draygon's four parts, his body, eye, tail and arms: their setup, animations and cues.</summary>
internal sealed partial class DraygonParts
{
    /// <summary>
    /// <paramref name="facingRight"/>, an offset given for a Draygon facing right, toward <paramref name="facing"/>: as it
    /// is facing right, mirrored facing left.
    /// </summary>
    /// <param name="facingRight">Pixels right and down, as they are when he faces right.</param>
    /// <param name="facing">The way he faces now.</param>
    internal static Offset16<RoomPixels> TowardFacing(Offset16<RoomPixels> facingRight, HorizontalDirection facing) =>
        facing == HorizontalDirection.Right ? facingRight : facingRight.MirroredX();
}
