using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>A bounded, address-stable resident SPC sound-effect channel program.</summary>
/// <param name="Id">The program's identity, by its place among the programs in address order; effects name it by this.</param>
/// <param name="Address">Where it lies in audio RAM.</param>
/// <param name="ByteCapacity">The bytes its slot holds, which its instructions fill exactly when encoded.</param>
/// <param name="Instructions">Its notes and commands, in order.</param>
public sealed partial record AudioSoundProgramMetadata(
    string Id,
    int Address,
    int ByteCapacity,
    IReadOnlyList<AudioSoundInstructionMetadata> Instructions)
{
    /// <summary>The program's audio-RAM address, 0 through 65535.</summary>
    public int Address { get; init; } = Ensure.BetweenInclusive(0, ushort.MaxValue, Address);
}
