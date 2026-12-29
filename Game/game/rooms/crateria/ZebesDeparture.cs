using Engine.Core;
using Engine.Ui;
using Engine.World;

namespace Game.Rooms.Crateria;

/// <summary>
/// Samus leaving Zebes: told to start once her gunship has left the planet, it lets the screen go dark over the
/// room, which is still shaking itself apart, and then the ending follows.
/// </summary>
/// <remarks>
/// The dark is the screen's own darkness, which it shows at its own fade's level on each of its updates, a level
/// darker each update: from fully lit, whatever it stood at before, to black, which it is left at. The update it is
/// told on is the gunship's last of play, as the cartridge leaves play for its departure as that update ends, and it
/// is still fully lit: the first level darker comes on the next.
/// </remarks>
public partial class ZebesDeparture : RoomSequence, Engine.Core.ITakes<Escape>
{
    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed)
    {
        ScreenDarkness darkness = room.Darkness;
        darkness.Show(elapsed);
        if (!darkness.IsBlack)
            return false;
        room.Sounds.RequestMusic("");
        room.Sounds.StopAll(SoundPriority.Essential);
        _escape.LeaveZebes();
        return true;
    }
}
