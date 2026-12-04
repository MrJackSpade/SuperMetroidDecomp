using Engine.Tests;

namespace Game.Tests.Glitches;

/// <summary>The HUD's counts: VARIA's max ammo display (#3031) widens a two-digit count to three from a hundred.</summary>
public sealed class HudChecks
{
    [Check]
    public void MaxAmmoCountsWidenToThreeDigitsFromAHundred()
    {
        Expect.Equal(2, Hud.DigitsShown(0, 2, 3));
        Expect.Equal(2, Hud.DigitsShown(99, 2, 3));
        Expect.Equal(3, Hud.DigitsShown(100, 2, 3));
        Expect.Equal(3, Hud.DigitsShown(230, 3, 3));
        Expect.Equal(3, Hud.DigitsShown(1000, 2, 3));
    }
}
