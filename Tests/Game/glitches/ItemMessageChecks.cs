using Engine.Tests;

namespace Game.Tests.Glitches;

/// <summary>An item's message stays up until a press closes it, as the cartridge's does (#5230).</summary>
public sealed class ItemMessageChecks
{
    /// <summary>#5230: the Morph Ball's message stays up with the game's own controls.</summary>
    [Check]
    public void AnItemsMessageStaysUpWithNothingPressed() => ItemMessageRuns.StaysUpUntilAPress(null);
}
