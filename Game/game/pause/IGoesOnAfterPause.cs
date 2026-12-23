namespace Game;

/// <summary>
/// An enemy with something to take up again as the pause screen gives play back, before play shows: the pause hushed
/// every sound, and one that was to sound on through it is asked for again, as the cartridge's unpause hooks of its
/// enemies ask. The pause screen tells each enemy of the room that has one (<see cref="PauseScreen"/>).
/// </summary>
public interface IGoesOnAfterPause
{
    /// <summary>Takes up again what the pause stopped.</summary>
    void GoOnAfterPause();
}
