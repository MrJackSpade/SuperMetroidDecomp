using Engine.Core;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>
/// The sound of the HUD's selected item changing: it listens, each time the HUD is shown, for what is shown as selected
/// having changed, and asks for the sound. It selects nothing.
/// </summary>
internal sealed class HudItemSounds
{
    /// <summary>What was shown as selected as it was last listened for, and what was then selected; null before the first time.</summary>
    private (string Shown, string Selected)? _heard;

    /// <summary>
    /// Sounds a change of what is shown as selected, however it came about, once an update <paramref name="room"/> was played on, as
    /// the cartridge's HUD does: silently in a spin or a wall jump, with the grapple's line out, or while the X-ray holds time still.
    /// Under a scheme that readies ammunition what is taken is sounded, though it was shown already, as Zero Mission sounds it, and
    /// what is put away again is not; under one that shows its own choice, the change of what is shown alone is, as Redux's HUD sounds it.
    /// </summary>
    /// <param name="session">The game, which the sound is asked of.</param>
    /// <param name="room">The room shown, with Samus in it. As it is only being entered nothing is listened for.</param>
    /// <param name="armed">What is armed.</param>
    public void Sound(GameSession session, Room room, Schemes.Armament armed)
    {
        if (_heard is not null && !room.WasPlayedOn(session.UpdateNumber))
            return;
        (string Shown, string Selected) now = (armed.Shown, armed.Selected);
        bool changed = _heard is { } last && (!armed.ShowsChoice && armed.Readies && now.Selected != last.Selected ? now.Selected.Length > 0 : now.Shown != last.Shown);
        _heard = now;
        if (changed && room.Player is IHearsItemsSelected { HearsItemSelected: true })
            session.Sounds.Request(Sounds.ItemSelect, channel: "hud");
    }
}
