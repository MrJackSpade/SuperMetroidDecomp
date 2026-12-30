using Engine.Core;
using Engine.Shared;

namespace Game.Compatibility;

/// <summary>The cartridge's ways with the small rules of play, which the game's definition gives the engine (<see cref="GameDefinition.PlayRules"/>).</summary>
internal static class CartridgeRules
{
    /// <summary>The cartridge's rules.</summary>
    public static PlayRules Rules { get; } = new()
    {
        // Its test of an enemy against the shots leaves at the first shot that meets it.
        EnemyAnswersOneShotATurn = true,

        // The view asks after the screen half a screen in from its corner, though it is less than a screen tall.
        ViewChecksScreensHalfAScreenIn = true,

        // The view's place cannot be below nothing: counted back from nothing, it reads as far past any boundary.
        ViewBelowNothingIsPastEveryBoundary = true,

        // An enemy has shown nothing on its first turn for a shot to land on or a touch to be made with.
        EnemyTakesNoHitsOnFirstTurn = true,

        // A door reads only the last hit told it.
        BarrierTakesOnlyLastHit = true,

        // A shot not yet moving is tried by the block collision of one going right and down.
        ShotAtLaunchTriedGoingRightAndDown = true,

        // A liquid's wait is counted down before it is asked whether it has run out, so a wait of none is 65,536 updates.
        LiquidWaitOfNone = 65536,

        // A liquid's surface begins half a pixel down its line.
        LiquidBeginsBelowItsLine = Pixels.FromParts(0, Pixels.FractionsPerPixel / 2),

        // The tide goes by the cartridge's table of sines.
        LiquidTideSine = CartridgeAngles.SignedSine,

        // A slope takes its share of a move counted as the cartridge counts speed, in 256ths of a pixel.
        SlopeSharesCountedIn256ths = true,

        // An enemy that shows no picture does not end the safety a hurt left a Samus whose body is an attack.
        UnseenEnemyLeavesSafety = true,

        // A door among the enemies was listed as solid when the update opened, and stops Samus once more.
        BarrierAmongEnemiesStandsOutItsUpdate = true,

        // A drop's roll of nothing is drawn again.
        DropRollOfNoneDrawnAgain = true,

        // An earthquake kept going has its length joined to what is asked bit by bit.
        ShakeSustainedInRounds = true,

        // The view's bottom comes to rest a pixel short of a screen's.
        ViewRestsShortBy = 1,

        // The view drifts two pixels more than its speed out of, and back from, a screen closed to it.
        ClosedScreenDrift = 2,

        // The clock's counts are sixteen bits and eight.
        ClockPeriod = 65536,
        ShortClockPeriod = 256,

        // An enemy's hurt lets go of its behaviour with eight updates of its flash still to come.
        EnemyHurtEndsAtFlashLeft = 8,

        // Her shots and the enemies' meet by squares of thirty-two pixels.
        ShotMeetingSquare = 32,

        // A spent drop holds its place for sixty-four updates.
        SpentDropUpdates = 64,

        // A hurt enemy flashes two updates in every four; a frozen one blinks so for its last ninety.
        EnemyFlashUpdatesEachWay = 2,
        FrozenLookSteadyUpdates = 90,
        FrozenLookBlinkUpdatesEachWay = 2,

        // A shake that throws what enemies launched shows each enemy shaken for two updates.
        ShakenEnemyShows = 2,
    };
}
