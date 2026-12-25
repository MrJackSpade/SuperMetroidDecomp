using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.Mods.Redux;

/// <summary>The play the checks of Super Metroid Redux begin from: standing in a plain room, or on the equipment page.</summary>
internal static class ReduxPlays
{
    /// <summary>Play in a plain room, with TAS SYNC off, with the project's mods <paramref name="profiles"/>.</summary>
    /// <param name="name">The room's name, which its layout's file has.</param>
    /// <param name="profiles">The mods, each with its options switched on; none for the game alone.</param>
    internal static GlitchPlay Play(string name, params ProjectMod[] profiles) => Play(GlitchRoom.Open(name, 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), profiles);

    /// <summary>Play in <paramref name="room"/>, Samus standing at <paramref name="at"/>, with TAS SYNC off, with the project's mods <paramref name="profiles"/>.</summary>
    /// <param name="room">The room she is put in.</param>
    /// <param name="at">Her middle, in the room's pixels.</param>
    /// <param name="profiles">The mods, each with its options switched on; none for the game alone.</param>
    internal static GlitchPlay Play(GlitchRoom room, PixelPosition at, params ProjectMod[] profiles) =>
        new(room, at, Facing.Right, projectMods: profiles, tasSync: false);

    /// <summary>
    /// Pauses in a room of floor alone with <paramref name="mods"/> laid and TAS SYNC off, the option being one that
    /// may change play, with the items of the first <paramref name="found"/> places found and <paramref name="playUpdates"/>
    /// updates played, and turns to the equipment page; <paramref name="setup"/> gives her what else the check needs
    /// before she pauses.
    /// </summary>
    /// <param name="mods">The project's mods, with the page's option on or off.</param>
    /// <param name="found">How many items count as found, the first by the names their places are remembered by.</param>
    /// <param name="playUpdates">The time played, in updates.</param>
    /// <param name="had">The equipment she has; null for none.</param>
    /// <param name="setup">What is done to her before she pauses; null for nothing.</param>
    /// <returns>The play, on the page, which the caller disposes of.</returns>
    internal static GlitchPlay Paused(
        ProjectMod[] mods, int found, long playUpdates = 0, string[]? had = null, Action<Samus>? setup = null)
    {
        GlitchRoom room = GlitchRoom.Open("redux_equipment_page", 16, 16, (_, row) => row == 12);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: mods, tasSync: false);
        foreach (string place in play.Session.Layout.Items.Keys.Order(StringComparer.Ordinal).Take(found))
            play.Session.Progress.Record(place);
        play.Session.Progress.RestorePlayUpdates(playUpdates);
        foreach (string equipment in had ?? [])
            play.Samus.Inventory.Grant(equipment);
        setup?.Invoke(play.Samus);
        play.PauseOnEquipment();
        return play;
    }
}
