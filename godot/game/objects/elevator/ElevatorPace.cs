namespace Game;

/// <summary>
/// How far an elevator moves each update of a ride: the cartridge's own speed every way, or VARIA's fast elevators
/// (#3027, Lioran's <c>elevators_speed</c>): leaving upward and arriving either way at 3.5 pixels an update (the whole
/// part of the step 3 in place of 1, its half kept), and leaving downward a flat 3 pixels an update, which goes on for
/// 24 updates once the door's passage is under way and then stops, as the patch's own count has it.
/// </summary>
public static class ElevatorPace
{
    /// <summary>The fast elevators' speed leaving upward and arriving, in pixels an update.</summary>
    public const double FastSpeed = 3.5;

    /// <summary>The fast elevators' flat step leaving downward, in pixels an update.</summary>
    public const double FastDownStep = 3;

    /// <summary>How many updates a fast elevator going down still moves once the door's passage is under way.</summary>
    public const int FastDownUpdatesIntoDoor = 24;

    /// <summary>
    /// How far it moves on an update of leaving, downward as a positive number: at <paramref name="speed"/>, the
    /// cartridge's, or fast; <paramref name="updatesIntoDoor"/> counts the updates since the door's passage got under
    /// way, this one included, none before.
    /// </summary>
    public static double Leaving(double speed, bool fast, bool goesDown, int updatesIntoDoor)
    {
        if (!fast)
            return goesDown ? speed : -speed;
        if (!goesDown)
            return -FastSpeed;
        return updatesIntoDoor <= FastDownUpdatesIntoDoor ? FastDownStep : 0;
    }

    /// <summary>How far it moves on an update of coming to rest in the room reached, either way.</summary>
    public static double Arriving(double speed, bool fast) => fast ? FastSpeed : speed;
}
