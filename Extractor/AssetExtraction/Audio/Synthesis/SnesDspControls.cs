using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>The S-DSP's global and per-voice registers as typed controls (#631).</summary>
/// <param name="dsp">The DSP the controls write to.</param>
internal readonly partial struct SnesDspControls(ManagedSnesDsp dsp)
{
    /// <summary>The global (non-voice) registers.</summary>
    public SnesDspGlobalControls Global => new(dsp);

    /// <summary>Voice <paramref name="index"/> (0-7).</summary>
    /// <param name="index">The voice; one past the eight throws.</param>
    public SnesDspVoiceControls Voice(int index) => new(dsp, index);

    /// <summary>The EDL ($7D) echo delay steps a stored EDL byte selects (its low four bits).</summary>
    /// <param name="echoDelay">The whole byte written to the register.</param>
    public static int EchoDelayOf(int echoDelay) => echoDelay & SnesDspRegisterLayout.Fields.EchoDelayMask;
}
