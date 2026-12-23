namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// A music voice's cut-key setting (#2560): whether the pattern's cut-key effect suppresses the voice's notes, kept as
/// the value the driver stores, the effect's argument plus one wrapped to a byte, so an argument of $FF turns the cut
/// off and the driver-state snapshot records the exact stored byte.
/// </summary>
internal readonly partial record struct SpcMusicCutKey
{
    /// <summary>A setting holding <paramref name="stored"/>, the driver's wrapped value.</summary>
    /// <param name="stored">The effect's argument plus one, 0 through 255; zero is off.</param>
    private SpcMusicCutKey(int stored) => DriverByte = stored;

    /// <summary>The setting of a voice whose track has not run the effect: notes play.</summary>
    internal static SpcMusicCutKey Off => default;

    /// <summary>The setting the cut-key effect with <paramref name="argument"/> leaves.</summary>
    /// <param name="argument">The effect's argument, 0 through 255: 255 turns the cut off, any other turns it on.</param>
    internal static SpcMusicCutKey FromArgument(int argument) => new(SpcDriverWrap.Byte(argument + 1));

    /// <summary>Whether the cut holds, suppressing the voice's notes.</summary>
    internal bool Holds => DriverByte != 0;

    /// <summary>The byte the driver keeps for this setting, written into a driver-state snapshot.</summary>
    internal int DriverByte { get; }
}
