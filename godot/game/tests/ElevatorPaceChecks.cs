using Engine.Tests;

namespace Game.Tests;

/// <summary>The pace of an elevator's ride, the cartridge's and VARIA's fast elevators (#3027).</summary>
public sealed class ElevatorPaceChecks
{
    [Check]
    public void TheCartridgesPaceIsItsOwnSpeedEveryWay()
    {
        Expect.Equal(1.5, ElevatorPace.Leaving(1.5, fast: false, goesDown: true, updatesIntoDoor: 0));
        Expect.Equal(1.5, ElevatorPace.Leaving(1.5, fast: false, goesDown: true, updatesIntoDoor: 40));
        Expect.Equal(-1.5, ElevatorPace.Leaving(1.5, fast: false, goesDown: false, updatesIntoDoor: 0));
        Expect.Equal(1.5, ElevatorPace.Arriving(1.5, fast: false));
    }

    [Check]
    public void FastElevatorsGoUpAndArriveAtThreeAndAHalfAndDownAtThreeFor24UpdatesIntoTheDoor()
    {
        Expect.Equal(-3.5, ElevatorPace.Leaving(1.5, fast: true, goesDown: false, updatesIntoDoor: 0));
        Expect.Equal(3.5, ElevatorPace.Arriving(1.5, fast: true));
        Expect.Equal(3.0, ElevatorPace.Leaving(1.5, fast: true, goesDown: true, updatesIntoDoor: 0));
        Expect.Equal(3.0, ElevatorPace.Leaving(1.5, fast: true, goesDown: true, updatesIntoDoor: 24));
        Expect.Equal(0.0, ElevatorPace.Leaving(1.5, fast: true, goesDown: true, updatesIntoDoor: 25));
    }
}
