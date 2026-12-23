namespace SuperMetroid.Core.Enemies.MouthCreature;

/// <summary>
/// The numbers of the mouth creature (#5472), all of them made up for this game: the cartridge has only its pictures, and
/// no code. What is not here it takes from the Bang (<see cref="Bang.BangMovementDefinitions"/>), as which it drifts.
/// </summary>
internal static partial class MouthCreatureDefinitions
{
    /// <summary>How many updates pass between one gain of speed and the next: 5, as the game's Bang has it where nothing says otherwise.</summary>
    internal const int AccelerationInterval = 5;

    /// <summary>The speed at which it gathers no more: a 256th of a pixel short of 4, as the game's Bang has it where nothing says otherwise.</summary>
    internal static readonly SignedEightEight MaximumSpeed = SignedEightEight.FromPixelFraction(1023, 256);

    /// <summary>How near Samus must be, in pixels each way, for its mouth to be part open.</summary>
    internal const int PartOpenWithin = 96;

    /// <summary>How near Samus must be, in pixels each way, for its mouth to be wide open.</summary>
    internal const int WideOpenWithin = 48;

    /// <summary>The speed it draws back with once it has bitten her: three pixels an update, of which it goes nearly half.</summary>
    internal static readonly SignedEightEight DrawBackSpeed = SignedEightEight.FromPixels(3);

    /// <summary>How many updates it draws back for.</summary>
    internal const int DrawBackUpdates = 24;

    /// <summary>How many updates each picture of its mouth is shown for: with its mouth wide, how often its tongue moves.</summary>
    internal const int PictureUpdates = 8;
}
