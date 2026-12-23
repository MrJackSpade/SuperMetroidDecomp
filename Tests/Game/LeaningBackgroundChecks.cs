using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>The menus' planet, moved clear of their rows on a wide display.</summary>
public sealed class LeaningBackgroundChecks
{
    /// <summary>The planet is not moved where the display shows no more to either side than the standard screen, nor where it shows less.</summary>
    [Check]
    public void ThePlanetStandsWhereTheCartridgeHasItOnTheStandardScreen()
    {
        Expect.Equal(0, LeaningBackground.LeanOf(0));
        Expect.Equal(0, LeaningBackground.LeanOf(-4));
    }

    /// <summary>The planet moves right by twice the pixels shown past each side of the standard screen, and by less than that on an ultrawide display, so that it stays 8 pixels within the right edge.</summary>
    [Check]
    public void ThePlanetMovesRightAsTheDisplayWidensAndStaysOnIt()
    {
        // 16:10, then 16:9 (the AYN Thor's and most monitors'), then ultrawide, at the standard screen's height.
        Expect.Equal(102, LeaningBackground.LeanOf(51));
        Expect.Equal(142, LeaningBackground.LeanOf(71));
        int ultrawide = LeaningBackground.LeanOf(170);
        Expect.True(ultrawide < 2 * 170);
        Expect.True(170 + ultrawide <= 256 + 170 - 8);
    }
}
