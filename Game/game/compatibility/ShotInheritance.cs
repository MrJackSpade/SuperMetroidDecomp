using Engine.Shared;

namespace Game.Compatibility;

/// <summary>
/// What a shot inherits of Samus's movement as the cartridge reckons it. Each move of her body records how far it
/// went, in the place of the way it set out: leftward, rightward, upward, downward, each replacing the last record
/// of its way. A shot fired a way inherits the whole pixels last recorded that way, counted within 256 and read as
/// -128 to 127, and for its part of a pixel the top part of the record before it in that order, the first taking
/// the view's own speed down instead. So a shot to the left takes part of how the view last moved down, and one to
/// the right part of her last move left. A shot upward takes a quarter of what it would inherit, and always as a
/// rise.
/// </summary>
/// <remarks>
/// The records are cleared once her shots have been fired, before she next moves; the view's speed is read as the
/// shot is fired. What an enemy turns into a shot of hers sets off with them cleared, and so takes nothing but the
/// view's part of a pixel, sent to the left (<see cref="Samus.ForgetMovesShotsTake"/>). The cartridge reads each way's speed from storage that runs one place into the record before it.
/// </remarks>
public sealed class ShotInheritance
{
    /// <summary>The place of each way's record, in the order the cartridge keeps them.</summary>
    private const int Left = 0, Right = 1, Up = 2, Down = 3;

    /// <summary>The parts of a pixel an inherited speed is counted in.</summary>
    private const int SpeedParts = 256;

    /// <summary>The whole pixels an inherited speed holds before they come round.</summary>
    private const int WholeCycle = 256;

    /// <summary>How far her last move each way went, by the way's place, less than nothing leftward and upward; nothing where cleared.</summary>
    private readonly Pixels[] _moved = new Pixels[4];

    /// <summary>Records a move across or down: how far it set out to go, negative leftward or upward, and how far it went.</summary>
    /// <param name="across">Whether the move is across, or up or down.</param>
    /// <param name="asked">How far it set out to go, whose sign says which way's record it is; nothing counts as rightward or downward.</param>
    /// <param name="moved">How far it went, which is what is recorded.</param>
    public void Record(bool across, Pixels asked, Pixels moved) =>
        _moved[across ? (asked.IsNegative ? Left : Right) : asked.IsNegative ? Up : Down] = moved;

    /// <summary>Clears the four records.</summary>
    public void Clear() => Array.Clear(_moved);

    /// <summary>
    /// The speed a shot leaves at, fired the way given (-1, 0 or 1 across and down) at <paramref name="own"/> along
    /// each axis it flies on, with <paramref name="viewSpeedDown"/> the view's speed down on its last update.
    /// </summary>
    /// <param name="across">Which way it flies across: 1 right, -1 left, 0 neither.</param>
    /// <param name="down">Which way it flies up or down: 1 down, -1 up, 0 neither.</param>
    /// <param name="own">The shot's own speed along each axis, given as its size.</param>
    /// <param name="viewSpeedDown">How far the view last moved down in an update; less than nothing for up.</param>
    public PixelVelocity Launch(int across, int down, Pixels own, Pixels viewSpeedDown)
    {
        Pixels x = across > 0 ? Inherited(Right, viewSpeedDown) + own : across < 0 ? Inherited(Left, viewSpeedDown) - own : Pixels.Zero;
        Pixels y = down > 0 ? Inherited(Down, viewSpeedDown) + own : down < 0 ? Rising(viewSpeedDown) - own : Pixels.Zero;
        return new PixelVelocity(x, y);
    }

    /// <summary>The parts of a pixel, 256 to the pixel, of what the record at <paramref name="place"/> gives a shot.</summary>
    /// <param name="place">The way's place among the records.</param>
    /// <param name="viewSpeedDown">The view's speed down, whose part of a pixel the first record is read with.</param>
    private int InheritedParts(int place, Pixels viewSpeedDown)
    {
        Pixels before = place == 0 ? viewSpeedDown : _moved[place - 1];
        return WholeInCycle(_moved[place]) * SpeedParts + before.Fraction / (Pixels.FractionsPerPixel / SpeedParts);
    }

    /// <summary>What a shot left, right or down takes of the record at <paramref name="place"/>, in pixels an update.</summary>
    /// <param name="place">The way's place among the records.</param>
    /// <param name="viewSpeedDown">The view's speed down, whose part of a pixel the first record is read with.</param>
    private Pixels Inherited(int place, Pixels viewSpeedDown) => FromParts(InheritedParts(place, viewSpeedDown));

    /// <summary>
    /// What a shot upward takes: nothing while the upward record has no whole pixel, otherwise a quarter of what it
    /// would inherit, rounded down, and taken as a rise: a quarter that reads as downward is moved a quarter of the
    /// speed's whole range further up.
    /// </summary>
    /// <param name="viewSpeedDown">The view's speed down, handed on to <see cref="InheritedParts"/>.</param>
    private Pixels Rising(Pixels viewSpeedDown)
    {
        if (WholeInCycle(_moved[Up]) == 0)
            return Pixels.Zero;
        int inherited = InheritedParts(Up, viewSpeedDown);
        int quarter = (int)Math.Floor(inherited / 4.0);
        return FromParts(inherited < 0 ? quarter : quarter - WholeCycle / 4 * SpeedParts);
    }

    /// <summary>The whole pixels of a record within their cycle of 256, read as -128 to 127.</summary>
    /// <param name="moved">The record: how far a move went.</param>
    private static int WholeInCycle(Pixels moved)
    {
        int place = ((moved.Whole % WholeCycle) + WholeCycle) % WholeCycle;
        return place >= WholeCycle / 2 ? place - WholeCycle : place;
    }

    /// <summary>A speed given in 256ths of a pixel, as pixels.</summary>
    /// <param name="parts">How many 256ths, less than nothing for left or up.</param>
    private static Pixels FromParts(int parts)
    {
        int whole = (int)Math.Floor(parts / (double)SpeedParts);
        return Pixels.FromParts(whole, (parts - whole * SpeedParts) * (Pixels.FractionsPerPixel / SpeedParts));
    }
}
