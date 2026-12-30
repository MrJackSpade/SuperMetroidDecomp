using Engine.Core;

namespace Game.Menus;

/// <summary>
/// What one of the session's menus leaves for the one that follows it: whether its scene and the list of the menus stay,
/// how the scene was last seen, the title's theme left playing under the settings, and the tab the settings were last on.
/// It is the session's, so a game shown within a menu, a session of its own, carries its own.
/// </summary>
public sealed class MenusCarried : ISessionService
{
    /// <summary>Whether the last screen left its scene for the one that follows; the one that follows takes it and sets it back.</summary>
    internal bool SceneStays { get; set; }

    /// <summary>Whether the last screen left the list of the menus along its top for the one that follows.</summary>
    internal bool LinksStay { get; set; }

    /// <summary>How the scene is seen now, going on from one menu's scene into the next's.</summary>
    internal ModernScene.View SceneView { get; set; }

    /// <summary>The update of the look clock the scene was last shown so on (<see cref="GameSession.PlayedUpdates"/>).</summary>
    internal long SceneViewedAt { get; set; }

    /// <summary>
    /// The title's theme left playing under the settings or the page of mods: how far into it the music was, and the
    /// update of the look clock it was left on (<see cref="GameSession.PlayedUpdates"/>); null where none plays on.
    /// </summary>
    internal (double At, long LeftAt)? Theme { get; set; }

    /// <summary>The tab the CONFIGURATION page was last on in this game; the first before it was ever on one.</summary>
    internal int LastTab { get; set; }
}
