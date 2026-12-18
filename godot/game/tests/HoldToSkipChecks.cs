using Engine.Tests;
using Game.Cinematics;

namespace Game.Tests;

/// <summary>The opening's hold to skip (#3034).</summary>
public sealed class HoldToSkipChecks
{
    [Check]
    public void FiveSecondsHeldInARowSkipsAndLettingGoStartsTheCountAgain()
    {
        var hold = new HoldToSkip();
        try
        {
            Expect.False(hold.Step(holding: false));
            Expect.False(hold.Visible);
            for (int update = 1; update < HoldToSkip.HeldUpdates; update++)
                Expect.False(hold.Step(holding: true));
            Expect.True(hold.Visible);

            // Let go one update short: the circle goes and the count begins again.
            Expect.False(hold.Step(holding: false));
            Expect.False(hold.Visible);
            Expect.Equal(0, hold.Held);
            for (int update = 1; update < HoldToSkip.HeldUpdates; update++)
                Expect.False(hold.Step(holding: true));
            Expect.True(hold.Step(holding: true));
        }
        finally
        {
            hold.Free();
        }
    }
}
