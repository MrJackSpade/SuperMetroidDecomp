using Engine.Tests;
using Game.Sprites;

namespace Game.Tests;

/// <summary>
/// Checks of how an imported sprite sheet's rolling Morph Ball is shared out over the game's whole turn of it (#4830):
/// eight pictures that turn it once round, over the fifty steps of the game's turn.
/// </summary>
public sealed class SamusSpriteImportChecks
{
    /// <summary>How many steps the game's whole turn of the ball has, and how many pictures the sheet turns it once round with.</summary>
    private const int Steps = 50, Pictures = 8;

    /// <summary>Which of the sheet's pictures each step of the turn shows, the first picture being 0.</summary>
    /// <param name="facingLeft">Whether Samus faces left as she rolls.</param>
    private static int[] Shown(bool facingLeft) =>
        [.. Enumerable.Range(0, Steps).Select(step => SamusSpriteImport.RollingPicture(step, Steps, Pictures, facingLeft))];

    /// <summary>Facing right, each step shows the picture nearest its share of the turn, so the first picture is shown at both its ends, and no picture is passed over.</summary>
    [Check]
    public void FacingRightThePicturesAreTakenInTurnEachNearestItsShareOfTheTurn()
    {
        int[] shown = Shown(facingLeft: false);
        Expect.Equal(0, shown[0]);
        Expect.Equal(0, shown[3]);
        Expect.Equal(1, shown[4]);
        Expect.Equal(4, shown[25]);
        Expect.Equal(0, shown[Steps - 1]);
        Expect.True(shown.Zip(shown.Skip(1)).All(pair => pair.Second == pair.First || pair.Second == (pair.First + 1) % Pictures),
            "Facing right, each step shows the picture the last did or the next.");
    }

    /// <summary>Facing left, the pictures are gone through from the last back to the first, none passed over, beginning at the first as facing right does.</summary>
    [Check]
    public void FacingLeftThePicturesAreTakenBackwardsSoTheBallStillTurnsClockwise()
    {
        int[] shown = Shown(facingLeft: true);
        Expect.Equal(0, shown[0]);
        Expect.Equal(7, shown[4]);
        Expect.Equal(4, shown[25]);
        Expect.True(shown.Zip(shown.Skip(1)).All(pair => pair.Second == pair.First || pair.Second == (pair.First + Pictures - 1) % Pictures),
            "Facing left, each step shows the picture the last did or the one before it.");
    }

    /// <summary>All eight pictures are shown at some step of the turn, whichever way Samus faces.</summary>
    [Check]
    public void EveryPictureIsShownOverTheTurn()
    {
        Expect.Equal(Pictures, Shown(facingLeft: false).Distinct().Count());
        Expect.Equal(Pictures, Shown(facingLeft: true).Distinct().Count());
    }
}
