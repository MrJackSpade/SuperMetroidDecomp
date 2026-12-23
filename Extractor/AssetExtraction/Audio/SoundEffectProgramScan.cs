using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// What clip export needs from one sound-effect channel program (#1305): whether it repeats
/// forever, so its sound renders as looping per-channel layers, and which instruments its note
/// packets select, so a sound whose render context cannot play them fails its export.
/// </summary>
/// <param name="RepeatsForever">The program ends in a forever repeat and never ends by itself.</param>
/// <param name="Instruments">Every distinct instrument byte its note packets select.</param>
internal sealed partial record SoundEffectProgramScan(bool RepeatsForever, IReadOnlyList<byte> Instruments)
{
    /// <summary>Scans <paramref name="program"/>'s instructions.</summary>
    /// <param name="program">One channel's decoded program.</param>
    internal static SoundEffectProgramScan Scan(AudioSoundProgramMetadata program)
    {
        Ensure.NotNull(program);
        var instruments = new SortedSet<byte>();
        foreach (AudioSoundInstructionMetadata instruction in program.Instructions)
        {
            if (instruction.Operation == AudioSoundOperation.PlayNote)
                instruments.Add(instruction.Arguments[0]);
        }
        return new SoundEffectProgramScan(
            program.Instructions.Any(instruction => instruction.Operation == AudioSoundOperation.RepeatForever),
            [.. instruments]);
    }

    /// <summary>The instrument records this program keys, a percussion instrument at the power-on percussion base.</summary>
    internal IEnumerable<int> Records() => Instruments.Select(instrument => RecordOf(instrument));

    /// <summary>The record <paramref name="instrument"/> keys: its own, or for percussion its record past the percussion base.</summary>
    /// <param name="instrument">The instrument byte a note packet selects; bit seven set makes it percussion.</param>
    /// <returns>The record's index in the bank's instrument table.</returns>
    private static int RecordOf(int instrument) => SpcDriverBytes.IsPercussion(instrument)
        ? unchecked((byte)(instrument + SpcDriverDefinitions.Instruments.PercussionBias))
        : instrument;

    /// <summary>
    /// The instruments this program keys that a loaded bank cannot play, with percussion at the power-on percussion base:
    /// one whose record lies past the table or was left empty by the upload (#2603), whose zero pitch and envelope sound
    /// nothing, or whose sample the bank does not load. A noise instrument needs source zero loaded.
    /// </summary>
    /// <param name="table">The bank's instrument records, by index.</param>
    /// <param name="samples">The bank's samples, by source number.</param>
    /// <returns>Each such instrument with what is wrong with it, in words for an error; none where all can be played.</returns>
    internal IEnumerable<string> UnplayableInstruments(IReadOnlyList<AudioInstrumentMetadata> table, ManagedPcmSampleBank samples)
    {
        Ensure.NotNull(table);
        Ensure.NotNull(samples);
        foreach (int instrument in Instruments)
        {
            int index = RecordOf(instrument);
            if (index >= table.Count)
            {
                yield return $"instrument ${instrument:X2} past the {table.Count}-entry table";
                continue;
            }
            if (table[index] is { UsesNoise: false, SourceOrNoiseRate: 0, Adsr1: 0, Adsr2: 0, Gain: 0, PitchBase: 0 })
            {
                yield return $"instrument ${instrument:X2} left empty";
                continue;
            }
            int source = table[index].UsesNoise ? 0 : table[index].SourceOrNoiseRate;
            if (!samples.Samples.ContainsKey(source))
                yield return $"instrument ${instrument:X2} source ${source:X2}";
        }
    }
}
