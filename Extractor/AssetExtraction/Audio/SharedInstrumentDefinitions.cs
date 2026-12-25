namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// The instruments of the bank the cartridge's sets of music are laid over that hold a note, by their numbers in the sound
/// driver's table. A set may lay instruments of its own over some of them, which are not here. The
/// rest of the table is drums, noise and the parts of sound effects, which have no pitch.
/// </summary>
internal static class SharedInstrumentDefinitions
{
    /// <summary>An instrument that holds a note.</summary>
    /// <param name="Number">Its place in the table.</param>
    /// <param name="Name">What it is written as, and a piece written as its notes calls it (<c>Game.Data.Instruments</c>).</param>
    /// <param name="Waves">
    /// How many waves of its note, brought within half an octave of A4, its sample's loop holds. The cartridge keeps no such
    /// number: its songs tune each instrument for themselves. It is measured of the samples, and is no whole number where the
    /// sample is of several players a little apart.
    /// </param>
    internal readonly record struct SharedInstrument(int Number, string Name, double Waves);

    /// <summary>The instruments.</summary>
    internal static readonly IReadOnlyList<SharedInstrument> Held =
    [
        new(0x0a, "brass", 60.8),
        new(0x0c, "whistle", 2),
        new(0x17, "bass", 1),
        new(0x19, "flute", 26),
        new(0x1d, "choir", 155.7),
    ];
}
