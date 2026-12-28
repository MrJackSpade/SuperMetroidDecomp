using Engine.Content;
using Engine.Core;

namespace Game.Menus;

/// <summary>
/// The library the settings' scenes are played from while any mod is played with. A library keeps the state of the code of the
/// mods laid over it, so the game's own would have a scene change what the game's mods remember. It is kept from one scene to
/// the next, as laying the mods anew takes long enough to see.
/// </summary>
internal sealed class SceneLibrary : ISessionService
{
    private ContentLibrary? _library;
    private int _layings;

    /// <summary>The library for a setting's scene begun now over <paramref name="session"/>: the game's own with no mod on.</summary>
    public ContentLibrary For(GameSession session)
    {
        if (!session.Mods.All.Any(session.Mods.IsPlayedWith))
            return session.Content;
        if (_library is null || _layings != session.Content.Layings)
            (_library, _layings) = (session.Content.WithNothingLaid(), session.Content.Layings);
        return _library;
    }
}
