using Engine.Shared;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// The view for the enemies: the cartridge's, a square of <see cref="Extent"/> pixels each way from the camera's corner,
/// so reaching further below the screen than the screen shows; and, where play goes by all the display shows (TAS SYNC
/// off, <see cref="Engine.Core.GameSession.PlayView"/>), that besides, so an enemy the wide display shows is in it as
/// one on the standard screen is (#4516). Some enemies count as on screen by it and some sound only inside it: they
/// ask their room (<see cref="Room.IsInView(int, int, int)"/>), which goes by this through the game's definition.
/// </summary>
public static class EnemyView
{
    /// <summary>The cartridge's view's width and height, in pixels.</summary>
    public const int Extent = 256;

    /// <summary>
    /// The view: the cartridge's square, and all play goes by besides, the display too without TAS SYNC
    /// (<see cref="Engine.Core.GameSession.PlayView"/>). It is the game's answer to what is in view
    /// (<see cref="Engine.Core.GameSession.ThingsView"/>), which a room is asked.
    /// </summary>
    public static PixelRect Of(Engine.Core.GameSession session)
    {
        Camera camera = session.Camera;
        PixelRect play = session.PlayView;
        int left = Math.Min(camera.Left, play.Left), top = Math.Min(camera.Top, play.Top);
        int right = Math.Max(camera.Left + Extent, play.Right), bottom = Math.Max(camera.Top + Extent, play.Bottom);
        return new PixelRect(left, top, right - left, bottom - top);
    }
}
